using System;
using System.Collections;
using ArrowEscape.Core;
using UnityEngine;
using UnityEngine.InputSystem;

namespace ArrowEscape.Game
{
    /// <summary>
    /// Runs the game: loads the save, starts levels, passes taps and buttons to the session and plays the results.
    /// The session decides everything that counts. This class only connects it to the views.
    /// </summary>
    public sealed class GameFlow : MonoBehaviour
    {
        private const float OutOfHeartsDelay = 0.75f;
        private const float WinDelay = 0.45f;
        private const float CelebrationSeconds = 1.1f;
        private const float FingerRadiusDp = 24f;

        [SerializeField] private BoardView board;
        [SerializeField] private BoardCamera boardCamera;
        [SerializeField] private BoardInput input;
        [SerializeField] private Hud hud;
        [SerializeField] private Popup pausePopup;
        [SerializeField] private Popup winPopup;
        [SerializeField] private Popup losePopup;
        [SerializeField] private Sfx sfx;
        [SerializeField] private Sprite winArt;
        [SerializeField] private Sprite outOfHeartsArt;
        [SerializeField] private Sprite outOfTimeArt;

        private TextAsset[] _campaign;
        private SaveData _save;
        private GameSession _session;
        private Level _labLevel;
        private float _unspentMs;
        // The Input System reports the Android back button as Escape. A phone can list several keyboards and Back may
        // come from one that is not Keyboard.current, so the action listens to all of them.
        private InputAction _back;

        public GameSession Session => _session;

        /// <summary>The player may act and the clock runs. Popups need no check here, because each of them goes with a session status.</summary>
        public bool IsPlaying => _session != null && _session.Status == SessionStatus.Playing && !board.IsAppearing;

        private void Awake()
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
            _back = new InputAction("Back", InputActionType.Button, "<Keyboard>/escape");
            _back.performed += _ => OnBack();
            _back.Enable();
        }

        private void OnDestroy() => _back.Dispose();

        private void Start()
        {
            _campaign = Resources.LoadAll<TextAsset>("Campaign");
            Array.Sort(_campaign, (a, b) => string.CompareOrdinal(a.name, b.name));
            _labLevel = ReadLabLevel();
            _save = _labLevel == null ? SaveStore.Load() : new SaveData();
            _save.CurrentLevel = Mathf.Clamp(_save.CurrentLevel, 0, _campaign.Length - 1);
            StartLevel(_save.Session);
        }

        private static Level ReadLabLevel()
        {
#if UNITY_EDITOR
            string json = UnityEditor.SessionState.GetString("ArrowEscape.LevelLab.Json", "");
            if (json.Length > 0)
            {
                return LevelJson.Read(json);
            }
#endif
            return null;
        }

        /// <summary>Starts the current level, from the snapshot if it fits the level and from the beginning otherwise.</summary>
        private void StartLevel(SessionSnapshot snapshot)
        {
            StopAllCoroutines();
            Level level = _labLevel ?? LevelJson.Read(_campaign[_save.CurrentLevel].text);
            string problem = null;
            if (snapshot == null || !GameSession.TryRestore(level, snapshot, out _session, out problem))
            {
                _session = new GameSession(level);
            }
            if (problem != null)
            {
                Debug.LogWarning("The saved attempt was dropped: " + problem);
            }
            _unspentMs = 0f;

            pausePopup.Close();
            winPopup.Close();
            losePopup.Close();
            board.Show(_session);
            boardCamera.Fit(board.CardSize);
            hud.Show(_session, _labLevel != null ? "Lab" : "Level " + (_save.CurrentLevel + 1), DifficultyAnalyzer.Analyze(level).Label);
            Save();
        }

        private void Update()
        {
            if (!IsPlaying)
            {
                return;
            }
            _unspentMs += Time.deltaTime * 1000f;
            int wholeMs = (int)_unspentMs;
            _unspentMs -= wholeMs;
            _session.Tick(wholeMs);
            if (_session.Status == SessionStatus.OutOfTime)
            {
                Save();
                StartCoroutine(ShowLose(outOfTimeArt, "Time's Up!", 0f));
            }
        }

        // After the coroutines, so the board takes input from the very frame the start animation ends.
        private void LateUpdate() => input.Accepting = IsPlaying;

        private void OnTap(Vector2 screenPoint)
        {
            if (!IsPlaying)
            {
                return;
            }
            float radius = Mathf.Max(0.5f, ScreenDensity.ToPixels(FingerRadiusDp) / boardCamera.PixelsPerUnit);
            int arrowId = board.PickArrow(boardCamera.ToWorld(screenPoint), radius);
            if (arrowId == GameSession.NoArrow)
            {
                return;
            }
            TapResult result = _session.Tap(arrowId);
            switch (result.Outcome)
            {
                case TapOutcome.Released:
                    board.Release(arrowId, boardCamera.VisibleWorld);
                    sfx.Play(Sound.Release);
                    if (_session.Status == SessionStatus.Won)
                    {
                        Win();
                    }
                    break;
                case TapOutcome.Blocked:
                    board.Bounce(arrowId, result.Blocker);
                    boardCamera.Shake();
                    hud.BreakHeart();
                    sfx.Play(Sound.Blocked);
                    Haptics.Tick();
                    if (_session.Status == SessionStatus.OutOfHearts)
                    {
                        StartCoroutine(ShowLose(outOfHeartsArt, "Out of Hearts!", OutOfHeartsDelay));
                    }
                    break;
                default:
                    return;
            }
            Save();
        }

        private void OnHint()
        {
            if (!IsPlaying)
            {
                return;
            }
            HintResult hint = _session.RequestHint();
            if (hint.Outcome == HintOutcome.Unavailable)
            {
                return;
            }
            boardCamera.Reveal(board.BoundsOf(hint.ArrowId));
            sfx.Play(Sound.Hint);
            Save();
        }

        private void OnFreeze()
        {
            if (!IsPlaying || !_session.TryFreeze())
            {
                return;
            }
            sfx.Play(Sound.Freeze);
            Save();
        }

        private void OnPause()
        {
            if (_session.Status != SessionStatus.Playing)
            {
                return;
            }
            _session.Pause();
            sfx.Play(Sound.Tap);
            pausePopup.Open();
        }

        private void OnBack()
        {
            if (_session == null)
            {
                return;
            }
            if (pausePopup.IsOpen)
            {
                OnResume();
            }
            else
            {
                OnPause();
            }
        }

        private void OnResume()
        {
            sfx.Play(Sound.Tap);
            pausePopup.Close();
            _session.Resume();
        }

        private void OnStartLevel()
        {
            sfx.Play(Sound.Tap);
            StartLevel(null);
        }

        private void Win()
        {
            bool isLast = _save.CurrentLevel == _campaign.Length - 1;
            if (_labLevel == null)
            {
                _save.CurrentLevel = isLast ? 0 : _save.CurrentLevel + 1;
            }
            StartCoroutine(ShowWin(isLast));
        }

        private IEnumerator ShowWin(bool campaignComplete)
        {
            boardCamera.GlideToFit();
            yield return new WaitForSeconds(WinDelay);
            board.Celebrate(boardCamera.VisibleWorld.height);
            sfx.Play(Sound.Win);
            yield return new WaitForSeconds(CelebrationSeconds);
            if (campaignComplete)
            {
                winPopup.Open(winArt, "Campaign Complete!", "You cleared every level.", "Play Again");
            }
            else
            {
                winPopup.Open(winArt, "Level Complete!", "Time left  " + FormatTime(_session.TimeLeftMs), "Next Level");
            }
        }

        private IEnumerator ShowLose(Sprite art, string reason, float delay)
        {
            yield return new WaitForSeconds(delay);
            int left = _session.Board.RemainingCount;
            sfx.Play(Sound.Lose);
            losePopup.Open(art, reason, left == 1 ? "Only 1 arrow was left." : left + " arrows were left.", "Retry");
        }

        private static string FormatTime(int ms) => ms / 60000 + ":" + (ms / 1000 % 60).ToString("00");

        /// <summary>Writes progress and the attempt in progress. A finished attempt is not kept.</summary>
        private void Save()
        {
            if (_session == null || _labLevel != null)
            {
                return;
            }
            _save.Session = _session.IsOver ? null : _session.Capture();
            SaveStore.Write(_save);
        }

        private void OnApplicationFocus(bool focused)
        {
            if (!focused)
            {
                Save();
            }
        }

        private void OnApplicationPause(bool paused)
        {
            if (!paused || _session == null)
            {
                return;
            }
            Save();
            OnPause();
        }

        private void OnApplicationQuit() => Save();
    }
}
