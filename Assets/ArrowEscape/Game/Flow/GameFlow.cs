using System;
using System.Collections;
using ArrowEscape.Core;
using UnityEngine;

namespace ArrowEscape.Game
{
    /// <summary>
    /// Runs the game: loads the save, starts levels, passes taps and buttons to the session and plays the results.
    /// The session decides everything that counts. This class only connects it to the views.
    /// </summary>
    public sealed class GameFlow : MonoBehaviour
    {
        const float OutOfHeartsDelay = 0.75f;
        const float WinDelay = 0.45f;
        const float CelebrationSeconds = 1.1f;
        const float FingerRadiusDp = 24f;

        [SerializeField] BoardView board;
        [SerializeField] BoardCamera boardCamera;
        [SerializeField] BoardInput input;
        [SerializeField] Hud hud;
        [SerializeField] Popup pausePopup;
        [SerializeField] Popup winPopup;
        [SerializeField] Popup losePopup;
        [SerializeField] Sfx sfx;
        [SerializeField] Sprite winArt;
        [SerializeField] Sprite outOfHeartsArt;
        [SerializeField] Sprite outOfTimeArt;

        TextAsset[] campaign;
        SaveData save;
        GameSession session;
        Level labLevel;
        float unspentMs;

        public GameSession Session => session;

        /// <summary>The player may act and the clock runs. Popups need no check here, because each of them goes with a session status.</summary>
        public bool IsPlaying => session != null && session.Status == SessionStatus.Playing && !board.IsAppearing;

        void Awake()
        {
            Application.targetFrameRate = 60;
            pausePopup.Close();
            winPopup.Close();
            losePopup.Close();

            input.Tapped += OnTap;
            hud.HintButton.onClick.AddListener(OnHint);
            hud.FreezeButton.onClick.AddListener(OnFreeze);
            hud.PauseButton.onClick.AddListener(OnPause);
            pausePopup.PrimaryButton.onClick.AddListener(OnResume);
            pausePopup.SecondaryButton.onClick.AddListener(OnStartLevel);
            winPopup.PrimaryButton.onClick.AddListener(OnStartLevel);
            losePopup.PrimaryButton.onClick.AddListener(OnStartLevel);
        }

        void Start()
        {
            campaign = Resources.LoadAll<TextAsset>("Campaign");
            Array.Sort(campaign, (a, b) => string.CompareOrdinal(a.name, b.name));
            labLevel = ReadLabLevel();
            save = labLevel == null ? SaveStore.Load() : new SaveData();
            save.CurrentLevel = Mathf.Clamp(save.CurrentLevel, 0, campaign.Length - 1);
            StartLevel(save.Session);
        }

        static Level ReadLabLevel()
        {
#if UNITY_EDITOR
            string json = UnityEditor.SessionState.GetString("ArrowEscape.LevelLab.Json", "");
            if (json.Length > 0)
                return LevelJson.Read(json);
#endif
            return null;
        }

        /// <summary>Starts the current level, from the snapshot if it fits the level and from the beginning otherwise.</summary>
        void StartLevel(SessionSnapshot snapshot)
        {
            StopAllCoroutines();
            Level level = labLevel ?? LevelJson.Read(campaign[save.CurrentLevel].text);
            string problem = null;
            if (snapshot == null || !GameSession.TryRestore(level, snapshot, out session, out problem))
                session = new GameSession(level);
            if (problem != null)
                Debug.LogWarning("The saved attempt was dropped: " + problem);
            unspentMs = 0f;

            pausePopup.Close();
            winPopup.Close();
            losePopup.Close();
            board.Show(session);
            boardCamera.Fit(board.CardSize);
            hud.Show(session, labLevel != null ? "Lab" : "Level " + (save.CurrentLevel + 1), DifficultyAnalyzer.Analyze(level).Label);
            Save();
        }

        void Update()
        {
            if (!IsPlaying)
                return;

            unspentMs += Time.deltaTime * 1000f;
            int wholeMs = (int)unspentMs;
            unspentMs -= wholeMs;
            session.Tick(wholeMs);
            if (session.Status == SessionStatus.OutOfTime)
            {
                Save();
                StartCoroutine(ShowLose(outOfTimeArt, "Time's Up!", 0f));
            }
        }

        // After the coroutines, so the board takes input from the very frame the start animation ends.
        void LateUpdate() => input.Accepting = IsPlaying;

        void OnTap(Vector2 screenPoint)
        {
            if (!IsPlaying)
                return;
            float radius = Mathf.Max(0.5f, ScreenDensity.ToPixels(FingerRadiusDp) / boardCamera.PixelsPerUnit);
            int arrowId = board.PickArrow(boardCamera.ToWorld(screenPoint), radius);
            if (arrowId == GameSession.NoArrow)
                return;

            TapResult result = session.Tap(arrowId);
            switch (result.Outcome)
            {
                case TapOutcome.Released:
                    board.Release(arrowId, boardCamera.VisibleWorld);
                    sfx.Play(Sound.Release);
                    if (session.Status == SessionStatus.Won)
                        Win();
                    break;
                case TapOutcome.Blocked:
                    board.Bounce(arrowId, result.Blocker);
                    boardCamera.Shake();
                    hud.BreakHeart();
                    sfx.Play(Sound.Blocked);
                    Haptics.Tick();
                    if (session.Status == SessionStatus.OutOfHearts)
                        StartCoroutine(ShowLose(outOfHeartsArt, "Out of Hearts!", OutOfHeartsDelay));
                    break;
                default:
                    return;
            }
            Save();
        }

        void OnHint()
        {
            if (!IsPlaying)
                return;
            HintResult hint = session.RequestHint();
            if (hint.Outcome == HintOutcome.Unavailable)
                return;
            boardCamera.Reveal(board.BoundsOf(hint.ArrowId));
            sfx.Play(Sound.Hint);
            Save();
        }

        void OnFreeze()
        {
            if (!IsPlaying || !session.TryFreeze())
                return;
            sfx.Play(Sound.Freeze);
            Save();
        }

        void OnPause()
        {
            if (session.Status != SessionStatus.Playing)
                return;
            session.Pause();
            sfx.Play(Sound.Tap);
            pausePopup.Open();
        }

        void OnResume()
        {
            sfx.Play(Sound.Tap);
            pausePopup.Close();
            session.Resume();
        }

        void OnStartLevel()
        {
            sfx.Play(Sound.Tap);
            StartLevel(null);
        }

        void Win()
        {
            bool isLast = save.CurrentLevel == campaign.Length - 1;
            if (labLevel == null)
            {
                save.CurrentLevel = isLast ? 0 : save.CurrentLevel + 1;
                save.HighestUnlocked = Mathf.Max(save.HighestUnlocked, save.CurrentLevel);
            }
            StartCoroutine(ShowWin(isLast));
        }

        IEnumerator ShowWin(bool campaignComplete)
        {
            boardCamera.GlideToFit();
            yield return new WaitForSeconds(WinDelay);
            board.Celebrate(boardCamera.VisibleWorld.height);
            sfx.Play(Sound.Win);
            yield return new WaitForSeconds(CelebrationSeconds);
            if (campaignComplete)
                winPopup.Open(winArt, "Campaign Complete!", "You cleared every level.", "Play Again");
            else
                winPopup.Open(winArt, "Level Complete!", "Time left  " + FormatTime(session.TimeLeftMs), "Next Level");
        }

        IEnumerator ShowLose(Sprite art, string reason, float delay)
        {
            yield return new WaitForSeconds(delay);
            int left = session.Board.RemainingCount;
            sfx.Play(Sound.Lose);
            losePopup.Open(art, reason, left == 1 ? "Only 1 arrow was left." : left + " arrows were left.", "Retry");
        }

        static string FormatTime(int ms) => ms / 60000 + ":" + (ms / 1000 % 60).ToString("00");

        /// <summary>Writes progress and the attempt in progress. A finished attempt is not kept.</summary>
        void Save()
        {
            if (session == null || labLevel != null)
                return;
            save.Session = session.IsOver ? null : session.Capture();
            SaveStore.Write(save);
        }

        void OnApplicationFocus(bool focused)
        {
            if (!focused)
                Save();
        }

        void OnApplicationPause(bool paused)
        {
            if (!paused || session == null)
                return;
            Save();
            OnPause();
        }

        void OnApplicationQuit() => Save();
    }
}
