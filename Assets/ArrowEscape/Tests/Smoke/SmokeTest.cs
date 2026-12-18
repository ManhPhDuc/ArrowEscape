using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using ArrowEscape.Core;
using ArrowEscape.Game;
using UnityEngine;
using Debug = UnityEngine.Debug;

namespace ArrowEscape.Tests
{
    /// <summary>
    /// Plays the built game through virtual touches and checks what happens. tools/smoke.sh (macOS) and
    /// tools/smoke-android.sh start it three times:
    ///   first   plays part of level 1, then kills its own process without a clean exit
    ///   second  checks that the attempt came back, then wins, loses both ways, restarts and finishes the campaign
    ///   demo    plays for the camera and saves every frame
    /// </summary>
    public sealed class SmokeTest : MonoBehaviour
    {
        private const float TimeLimitSeconds = 300f;

        private static string _folder;
        private static string _mode;

        private readonly List<string> _results = new List<string>();
        private Finger _finger;
        private GameFlow _flow;
        private Hud _hud;
        private Popup[] _popups;
        private int _failures;
        private int _frame;

        private GameSession Session => _flow.Session;
        private string SnapshotPath => Path.Combine(_folder, "before-kill.json");

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        private static void StartFromCommandLine()
        {
            string[] args = ReadArgs();
            int index = Array.IndexOf(args, "-smoke");
            if (index < 0)
            {
                return;
            }
            _mode = args[index + 1];
            _folder = Path.Combine(Application.persistentDataPath, args[index + 2]);
            Directory.CreateDirectory(_folder);
            SaveStore.FilePath = Path.Combine(_folder, "save.json");
            if (_mode == "demo")
            {
                Time.captureFramerate = 30;
                SaveStore.Write(new SaveData { CurrentLevel = 0 });
            }
            DontDestroyOnLoad(new GameObject("Smoke Test", typeof(SmokeTest)));
        }

        /// <summary>An Android app gets no command line, so there the arguments come from a file the script pushes, used once.</summary>
        private static string[] ReadArgs()
        {
            string file = Path.Combine(Application.persistentDataPath, "smoke-args.txt");
            if (Application.platform != RuntimePlatform.Android || !File.Exists(file))
            {
                return Environment.GetCommandLineArgs();
            }
            string[] args = File.ReadAllText(file).Split((char[])null, StringSplitOptions.RemoveEmptyEntries);
            File.Delete(file);
            return args;
        }

        private IEnumerator Start()
        {
            Application.logMessageReceived += StopOnError;
            StartCoroutine(StopWhenStuck());
            _finger = new Finger();
            _flow = FindFirstObjectByType<GameFlow>();
            _hud = FindFirstObjectByType<Hud>();
            _popups = FindObjectsByType<Popup>(FindObjectsInactive.Include, FindObjectsSortMode.None);
            yield return null;
            switch (_mode)
            {
                case "first": yield return First(); break;
                case "second": yield return Second(); break;
                default: yield return Demo(); break;
            }
        }

        private IEnumerator First()
        {
            yield return PressHint();
            Check("hint during the start animation is free", Session.HintsLeft == 2 && Session.HintedArrow < 0);
            yield return UntilPlaying();
            Check("a new player starts on level 1", Session.Level.Id == "level-01" && Session.Board.RemainingCount == Session.Level.Arrows.Count);

            int blocked = BlockedArrow();
            yield return TapArrow(blocked);
            Check("a blocked tap costs one heart", Session.Hearts == 2 && Session.Board.IsPresent(blocked));
            yield return TapArrow(blocked);
            Check("a tap during the bounce is free", Session.Hearts == 2);
            yield return Shot("blocked");
            yield return new WaitForSeconds(0.8f);

            int arrows = Session.Board.RemainingCount;
            Vector2 centre = new Vector2(Screen.width, Screen.height) / 2f;
            yield return _finger.Drag(ScreenOf(blocked), ScreenOf(blocked) + Vector2.one * Screen.width * 0.2f);
            Check("a drag is not a tap", Session.Hearts == 2 && Session.Board.RemainingCount == arrows);

            float size = Camera.main.orthographicSize;
            yield return _finger.Pinch(centre, Screen.width * 0.2f, Screen.width * 0.7f);
            Check("a pinch zooms in and is not a tap", Camera.main.orthographicSize < size * 0.8f
                && Session.Hearts == 2 && Session.Board.RemainingCount == arrows);
            Vector3 before = Camera.main.transform.position;
            yield return _finger.Drag(centre, centre + Vector2.right * Screen.width * 0.2f);
            Check("a drag pans the zoomed board", Vector3.Distance(before, Camera.main.transform.position) > 0.1f);

            int next = LevelSolver.Solve(Session.Board).Steps[0];
            Vector2 away = ScreenOf(next) - centre;
            for (int i = 0; i < 4; i++)
            {
                yield return _finger.Drag(centre, centre + away.normalized * Screen.width * 0.4f);
            }
            yield return PressHint();
            yield return new WaitForSeconds(0.6f);
            Check("a hint spends one and shows its arrow", Session.HintsLeft == 1 && Session.HintedArrow == next && IsOnScreen(next));
            yield return Shot("hint");
            yield return PressHint();
            Check("the same hint again is free", Session.HintsLeft == 1 && Session.HintedArrow == next);

            yield return Press(_hud.FreezeButton);
            int time = Session.TimeLeftMs;
            yield return new WaitForSeconds(1f);
            Check("freeze holds the clock", Session.IsFrozen && Session.TimeLeftMs == time && Session.FreezesLeft == 0);
            yield return Shot("freeze");

            yield return Press(_hud.PauseButton);
            int freezeLeft = Session.FreezeLeftMs;
            yield return new WaitForSeconds(0.5f);
            yield return Shot("pause");
            yield return _finger.Tap(new Vector2(0.5f * Screen.width, 0.745f * Screen.height));
            Check("pause stops time and blocks the board", Session.Status == SessionStatus.Paused
                && Session.FreezeLeftMs == freezeLeft && Session.Hearts == 2 && Session.Board.RemainingCount == arrows);
            yield return Press(OpenPopup().PrimaryButton);
            Check("resume continues the attempt", Session.Status == SessionStatus.Playing && OpenPopup() == null);

            yield return _finger.Pinch(centre, Screen.width * 0.8f, Screen.width * 0.1f);
            int other = Enumerable.Range(0, arrows).First(id => id != next && Session.Board.CanExit(id));
            yield return TapArrow(other);
            Check("a clear arrow is released once", !Session.Board.IsPresent(other) && Session.Hearts == 2);

            // The save written by that tap is all the next launch may rely on.
            File.WriteAllText(SnapshotPath, File.ReadAllText(SaveStore.FilePath));
            WriteResults();
            KillWithoutCleanExit();
        }

        private static void KillWithoutCleanExit()
        {
#if UNITY_ANDROID && !UNITY_EDITOR
            // Mono's Process.Kill is not supported on Android.
            using (var process = new AndroidJavaClass("android.os.Process"))
            {
                process.CallStatic("killProcess", process.CallStatic<int>("myPid"));
            }
#else
            Process.GetCurrentProcess().Kill();
#endif
        }

        private IEnumerator Second()
        {
            SaveJson.TryRead(File.ReadAllText(SnapshotPath), out SaveData saved);
            SessionSnapshot now = Session.Capture();
            Check("a killed attempt comes back: arrows", now.ReleasedArrows.SequenceEqual(saved.Session.ReleasedArrows) && now.ReleasedArrows.Count == 1);
            Check("a killed attempt comes back: hearts, hints and freeze", now.Hearts == 2 && now.HintsLeft == 1
                && now.FreezesLeft == 0 && now.HintedArrow == saved.Session.HintedArrow);
            Check("a killed attempt comes back: time", now.TimeLeftMs == saved.Session.TimeLeftMs
                && now.FreezeLeftMs == saved.Session.FreezeLeftMs && now.FreezeLeftMs > 0);
            CheckGeneratedHash();

            yield return UntilPlaying();
            yield return Shot("restored");
            yield return WinLevel();
            yield return Shot("win");
            yield return Press(OpenPopup().PrimaryButton);
            Check("next level opens level 2 with full hearts", Session.Level.Id == "level-02" && Session.Hearts == 3 && Session.HintsLeft == 2);

            yield return UntilPlaying();
            int blocked = BlockedArrow();
            for (int i = 0; i < 3; i++)
            {
                yield return TapArrow(blocked);
                yield return new WaitForSeconds(0.7f);
            }
            yield return UntilPopup();
            Check("three blocked taps lose the level", Session.Status == SessionStatus.OutOfHearts);
            yield return Shot("lose-hearts");
            yield return Press(OpenPopup().PrimaryButton);
            Check("retry starts level 2 again", Session.Level.Id == "level-02" && Session.Status == SessionStatus.Playing && Session.Hearts == 3);

            yield return UntilPlaying();
            Time.timeScale = 20f;
            yield return new WaitUntil(() => Session.TimeLeftMs < 8000);
            Time.timeScale = 1f;
            yield return Shot("low-time");
            Time.timeScale = 20f;
            yield return UntilPopup();
            Time.timeScale = 1f;
            yield return new WaitForSeconds(0.5f);
            Check("an empty clock loses the level", Session.Status == SessionStatus.OutOfTime);
            yield return Shot("lose-time");
            yield return Press(OpenPopup().PrimaryButton);

            yield return UntilPlaying();
            yield return TapArrow(LevelSolver.Solve(Session.Board).Steps[0]);
            yield return Press(_hud.PauseButton);
            yield return new WaitForSeconds(0.4f);
            yield return Press(OpenPopup().SecondaryButton);
            Check("restart puts every arrow back", Session.Level.Id == "level-02"
                && Session.Board.RemainingCount == Session.Level.Arrows.Count && OpenPopup() == null);

            for (int level = 2; level <= 12; level++)
            {
                yield return UntilPlaying();
                bool rightLevel = Session.Level.Id == "level-" + level.ToString("00");
                yield return Shot("level-" + level.ToString("00"));
                yield return WinLevel();
                Check("level " + level + " can be won by touch", rightLevel && Session.Status == SessionStatus.Won);
                if (level == 12)
                {
                    yield return Shot("campaign-complete");
                }
                yield return Press(OpenPopup().PrimaryButton);
            }
            Check("the campaign starts over after level 12", Session.Level.Id == "level-01");
            WriteResults();
            Application.Quit(_failures);
        }

        private IEnumerator Demo()
        {
            StartCoroutine(SaveFrames());
            yield return UntilPlaying();
            yield return new WaitForSeconds(0.5f);
            yield return PlaySteps(2, 0.45f);
            yield return TapArrow(BlockedArrow());
            yield return new WaitForSeconds(1.2f);
            yield return PlaySteps(int.MaxValue, 0.4f);
            yield return UntilPopup();
            yield return new WaitForSeconds(1.2f);

            SaveStore.Write(new SaveData { CurrentLevel = 6 });
            UnityEngine.SceneManagement.SceneManager.LoadScene(0);
            yield return null;
            yield return null;
            _flow = FindFirstObjectByType<GameFlow>();
            _hud = FindFirstObjectByType<Hud>();
            _popups = FindObjectsByType<Popup>(FindObjectsInactive.Include, FindObjectsSortMode.None);
            yield return UntilPlaying();
            yield return new WaitForSeconds(0.6f);
            yield return PlaySteps(4, 0.35f);
            Vector2 centre = new Vector2(Screen.width, Screen.height) / 2f;
            yield return _finger.Pinch(centre, Screen.width * 0.2f, Screen.width * 0.6f);
            yield return _finger.Drag(centre, centre + new Vector2(-0.3f, 0.3f) * Screen.width);
            yield return PressHint();
            yield return new WaitForSeconds(1.6f);
            yield return TapArrow(Session.HintedArrow);
            yield return new WaitForSeconds(0.5f);
            yield return _finger.Pinch(centre, Screen.width * 0.7f, Screen.width * 0.15f);
            yield return Press(_hud.FreezeButton);
            yield return new WaitForSeconds(1f);
            yield return PlaySteps(int.MaxValue, 0.22f);
            yield return UntilPopup();
            yield return new WaitForSeconds(1.5f);
            Application.Quit();
        }

        private IEnumerator PlaySteps(int count, float pause)
        {
            foreach (int arrow in LevelSolver.Solve(Session.Board).Steps.Take(count))
            {
                yield return TapArrow(arrow);
                yield return new WaitForSeconds(pause);
            }
        }

        private IEnumerator WinLevel()
        {
            yield return PlaySteps(int.MaxValue, 0.02f);
            yield return UntilPopup();
            yield return new WaitForSeconds(0.4f);
        }

        private IEnumerator UntilPlaying() => new WaitUntil(() => _flow.IsPlaying);

        private IEnumerator UntilPopup() => new WaitUntil(() => OpenPopup() != null);

        private IEnumerator PressHint() => Press(_hud.HintButton);

        private IEnumerator Press(Component button)
        {
            var rect = (RectTransform)button.transform;
            return _finger.Tap(rect.TransformPoint(rect.rect.center));
        }

        private IEnumerator TapArrow(int arrow) => _finger.Tap(ScreenOf(arrow));

        private Popup OpenPopup() => _popups.FirstOrDefault(popup => popup.IsOpen);

        private int BlockedArrow() =>
            Session.Level.Arrows.First(a => Session.Board.IsPresent(a.Id) && !Session.Board.CanExit(a.Id)).Id;

        /// <summary>Screen position of the arrow's head. The board is centred on the world origin.</summary>
        private Vector2 ScreenOf(int arrow)
        {
            Cell head = Session.Level.Arrows[arrow].Head;
            return Camera.main.WorldToScreenPoint(new Vector3(head.X + (1 - Session.Level.Width) / 2f,
                head.Y + (1 - Session.Level.Height) / 2f));
        }

        private bool IsOnScreen(int arrow)
        {
            Vector2 point = ScreenOf(arrow);
            return point.x > 0 && point.y > 0 && point.x < Screen.width && point.y < Screen.height;
        }

        /// <summary>Seed 7, Hard, from golden-hashes.txt: the player must build the same bytes as .NET and the Editor.</summary>
        private void CheckGeneratedHash()
        {
            Level level = LevelGenerator.Generate(GeneratorConfig.For(7, DifficultyLabel.Hard)).Level;
            Check("the built player generates the golden level",
                LevelJson.Hash(level) == "948d87ba3ffabb999bdc0a1f9fbd5793e7696e68810bc18f39ce6997a20e1e0d");
        }

        private IEnumerator Shot(string name)
        {
            yield return new WaitForEndOfFrame();
            Texture2D shot = ScreenCapture.CaptureScreenshotAsTexture();
            File.WriteAllBytes(Path.Combine(_folder, name + ".png"), shot.EncodeToPNG());
            Destroy(shot);
        }

        /// <summary>An exception ends the coroutine that plays, so there is nothing left to wait for.</summary>
        private void StopOnError(string message, string stack, LogType type)
        {
            if (type == LogType.Exception || type == LogType.Error)
            {
                Application.logMessageReceived -= StopOnError;
                Fail("no error in the log: " + message);
            }
        }

        private IEnumerator StopWhenStuck()
        {
            yield return new WaitForSecondsRealtime(TimeLimitSeconds);
            Fail("finished within " + TimeLimitSeconds + " seconds");
        }

        private void Fail(string name)
        {
            Check(name, false);
            WriteResults();
            Application.Quit(1);
        }

        private IEnumerator SaveFrames()
        {
            var endOfFrame = new WaitForEndOfFrame();
            while (true)
            {
                yield return endOfFrame;
                Texture2D frame = ScreenCapture.CaptureScreenshotAsTexture();
                File.WriteAllBytes(Path.Combine(_folder, "frame-" + (_frame++).ToString("00000") + ".jpg"), frame.EncodeToJPG(95));
                Destroy(frame);
            }
        }

        private void Check(string name, bool passed)
        {
            _failures += passed ? 0 : 1;
            _results.Add((passed ? "PASS  " : "FAIL  ") + name);
            Debug.Log(_results[_results.Count - 1]);
        }

        private void WriteResults() => File.WriteAllLines(Path.Combine(_folder, _mode + ".txt"), _results);
    }
}
