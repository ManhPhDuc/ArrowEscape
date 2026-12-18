using System.Collections;
using System.IO;
using System.Linq;
using ArrowEscape.Core;
using ArrowEscape.Game;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using TouchPhase = UnityEngine.InputSystem.TouchPhase;

namespace ArrowEscape.Tests
{
    /// <summary>Plays the real scene through a virtual touchscreen, with a save file of its own.</summary>
    public sealed class PlayTests : InputTestFixture
    {
        private GameFlow _flow;

        private GameSession Session => _flow.Session;

        public override void Setup()
        {
            base.Setup();
            InputSystem.AddDevice<Touchscreen>();
            Application.runInBackground = true;
            SaveStore.FilePath = Path.Combine(Application.temporaryCachePath, "play-tests.json");
            File.Delete(SaveStore.FilePath);
        }

        public override void TearDown()
        {
            // The path stays on the test file: the scene is still open and saves once more when it closes.
            File.Delete(SaveStore.FilePath);
            base.TearDown();
        }

        [UnityTest]
        public IEnumerator A_tap_releases_a_free_arrow()
        {
            yield return OpenGame();
            int count = Session.Board.RemainingCount;
            yield return Tap(ScreenOf(FreeArrow()));
            Assert.AreEqual(count - 1, Session.Board.RemainingCount);
            Assert.AreEqual(GameRules.Hearts, Session.Hearts);
        }

        [UnityTest]
        public IEnumerator A_drag_is_not_a_tap()
        {
            yield return OpenGame();
            int count = Session.Board.RemainingCount;
            Vector2 at = ScreenOf(FreeArrow());
            yield return Touch(1, TouchPhase.Began, at);
            yield return Touch(1, TouchPhase.Moved, at + Vector2.up * 200f);
            yield return Touch(1, TouchPhase.Moved, at);
            yield return Touch(1, TouchPhase.Ended, at);
            AssertUntouched(count);
        }

        [UnityTest]
        public IEnumerator A_mouse_can_click_and_zoom()
        {
            Mouse mouse = InputSystem.AddDevice<Mouse>();
            yield return OpenGame();
            int count = Session.Board.RemainingCount;
            BoardCamera boardCamera = Object.FindFirstObjectByType<BoardCamera>();
            float before = boardCamera.PixelsPerUnit;
            Set(mouse.position, ScreenOf(FreeArrow()));
            Press(mouse.leftButton);
            yield return null;
            Release(mouse.leftButton);
            yield return null;
            Set(mouse.scroll, new Vector2(0f, 1f));
            yield return null;
            yield return null;
            Assert.AreEqual(count - 1, Session.Board.RemainingCount);
            Assert.Greater(boardCamera.PixelsPerUnit, before);
        }

        [UnityTest]
        public IEnumerator A_pinch_zooms_and_is_not_a_tap()
        {
            yield return OpenGame();
            int count = Session.Board.RemainingCount;
            BoardCamera boardCamera = Object.FindFirstObjectByType<BoardCamera>();
            float before = boardCamera.PixelsPerUnit;
            Vector2 at = ScreenOf(FreeArrow());
            Vector2 other = new Vector2(Screen.width, Screen.height) / 2f;
            yield return Touch(1, TouchPhase.Began, at);
            yield return Touch(2, TouchPhase.Began, other);
            yield return Touch(2, TouchPhase.Moved, other + (other - at) * 0.5f);
            yield return Touch(2, TouchPhase.Ended, other + (other - at) * 0.5f);
            yield return Touch(1, TouchPhase.Ended, at);
            AssertUntouched(count);
            Assert.Greater(boardCamera.PixelsPerUnit, before);
        }

        [UnityTest]
        public IEnumerator An_open_popup_blocks_the_board_and_stops_the_clock()
        {
            yield return OpenGame();
            int count = Session.Board.RemainingCount;
            yield return TapButton("Pause Button");
            Assert.AreEqual(SessionStatus.Paused, Session.Status);
            int time = Session.TimeLeftMs;
            yield return Tap(ScreenOf(FreeArrow()));
            yield return new WaitForSeconds(0.3f);
            AssertUntouched(count);
            Assert.AreEqual(time, Session.TimeLeftMs);

            yield return TapButton("Resume Button");
            Assert.AreEqual(SessionStatus.Playing, Session.Status);
        }

        [UnityTest]
        public IEnumerator Back_opens_pause_and_back_again_resumes()
        {
            // An Android phone can list several keyboards. Back may come from one that is not Keyboard.current yet.
            Keyboard keyboard = InputSystem.AddDevice<Keyboard>();
            InputSystem.AddDevice<Keyboard>();
            yield return OpenGame();
            PressAndRelease(keyboard.escapeKey);
            yield return null;
            Assert.AreEqual(SessionStatus.Paused, Session.Status);
            PressAndRelease(keyboard.escapeKey);
            yield return null;
            Assert.AreEqual(SessionStatus.Playing, Session.Status);
        }

        [UnityTest]
        public IEnumerator Nothing_counts_while_the_arrows_appear()
        {
            yield return LoadScene();
            Assert.IsFalse(_flow.IsPlaying);
            int count = Session.Board.RemainingCount;
            int time = Session.TimeLeftMs;
            yield return TapButton("Hint/Button");
            yield return Tap(ScreenOf(FreeArrow()));
            Assert.IsFalse(_flow.IsPlaying, "the start animation ended before the taps did");
            AssertUntouched(count);
            Assert.AreEqual(GameRules.Hints, Session.HintsLeft);
            Assert.AreEqual(time, Session.TimeLeftMs);
        }

        [UnityTest]
        public IEnumerator Asking_for_an_active_hint_again_is_free()
        {
            yield return OpenGame();
            yield return TapButton("Hint/Button");
            int hinted = Session.HintedArrow;
            yield return TapButton("Hint/Button");
            Assert.AreNotEqual(GameSession.NoArrow, hinted);
            Assert.AreEqual(hinted, Session.HintedArrow);
            Assert.AreEqual(GameRules.Hints - 1, Session.HintsLeft);
        }

        [UnityTest]
        public IEnumerator A_saved_attempt_is_restored()
        {
            yield return OpenGame();
            yield return Tap(ScreenOf(FreeArrow()));
            yield return Tap(ScreenOf(BlockedArrow()));
            yield return TapButton("Freeze/Button");
            yield return TapButton("Hint/Button");
            SessionSnapshot before = Session.Capture();

            yield return OpenGame();
            SessionSnapshot after = Session.Capture();
            CollectionAssert.AreEqual(before.ReleasedArrows, after.ReleasedArrows);
            Assert.AreEqual(GameRules.Hearts - 1, after.Hearts);
            Assert.AreEqual(GameRules.Hints - 1, after.HintsLeft);
            Assert.AreEqual(before.HintedArrow, after.HintedArrow);
            Assert.AreEqual(0, after.FreezesLeft);
            Assert.IsTrue(Session.IsFrozen);
        }

        [UnityTest]
        public IEnumerator A_broken_save_starts_from_the_first_level()
        {
            File.WriteAllText(SaveStore.FilePath, "{\"format\": 1, \"currentL");
            yield return OpenGame();
            Assert.AreEqual(Session.Level.Arrows.Count, Session.Board.RemainingCount);
            Assert.AreEqual("level-01", Session.Level.Id);
        }

        [UnityTest]
        public IEnumerator Winning_saves_progress_and_opens_the_next_level()
        {
            yield return OpenGame();
            foreach (int arrowId in LevelSolver.Solve(Session.Board).Steps.ToArray())
            {
                yield return Tap(ScreenOf(arrowId));
            }
            Assert.AreEqual(SessionStatus.Won, Session.Status);
            Assert.IsTrue(SaveJson.TryRead(File.ReadAllText(SaveStore.FilePath), out SaveData save));
            Assert.AreEqual(1, save.CurrentLevel);
            Assert.IsNull(save.Session);

            yield return new WaitForSeconds(2.2f);
            yield return TapButton("Primary Button");
            Assert.AreEqual("level-02", Session.Level.Id);
        }

#if UNITY_EDITOR
        [UnityTest]
        public IEnumerator A_lab_level_is_played_without_touching_the_save()
        {
            const string key = "ArrowEscape.LevelLab.Json"; // written by the Level Lab window
            UnityEditor.SessionState.SetString(key, Resources.Load<TextAsset>("Campaign/level-03").text);
            try
            {
                yield return OpenGame();
                Assert.AreEqual("level-03", Session.Level.Id);
                yield return Tap(ScreenOf(FreeArrow()));
                Assert.IsFalse(File.Exists(SaveStore.FilePath));
            }
            finally
            {
                UnityEditor.SessionState.EraseString(key);
            }
        }
#endif

        private void AssertUntouched(int arrowCount)
        {
            Assert.AreEqual(arrowCount, Session.Board.RemainingCount);
            Assert.AreEqual(GameRules.Hearts, Session.Hearts);
        }

        private IEnumerator LoadScene()
        {
            SceneManager.LoadScene("Main");
            yield return null;
            yield return null;
            _flow = Object.FindFirstObjectByType<GameFlow>();
        }

        private IEnumerator OpenGame()
        {
            yield return LoadScene();
            while (!_flow.IsPlaying)
            {
                yield return null;
            }
        }

        private int FreeArrow() => Session.Level.Arrows.First(arrow => Session.Board.CanExit(arrow.Id)).Id;

        private int BlockedArrow() => Session.Level.Arrows.First(arrow => Session.Board.TryFindBlocker(arrow.Id, out _)).Id;

        private Vector2 ScreenOf(int arrowId)
        {
            Cell head = Session.Level.Arrows[arrowId].Head;
            return Camera.main.WorldToScreenPoint(GameObject.Find("Cells").transform.TransformPoint(head.X, head.Y, 0f));
        }

        private static Vector2 ScreenOf(string button)
        {
            var rect = (RectTransform)GameObject.Find(button).transform;
            return rect.TransformPoint(rect.rect.center);
        }

        private IEnumerator TapButton(string button) => Tap(ScreenOf(button));

        private IEnumerator Tap(Vector2 position)
        {
            yield return Touch(1, TouchPhase.Began, position);
            yield return Touch(1, TouchPhase.Ended, position);
        }

        private IEnumerator Touch(int finger, TouchPhase phase, Vector2 position)
        {
            SetTouch(finger, phase, position);
            yield return null;
            yield return null;
        }
    }
}
