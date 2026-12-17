using ArrowEscape.Core;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace ArrowEscape.Game
{
    /// <summary>Shows the session on the top and bottom bars. It reads the session every frame and keeps no rules of its own.</summary>
    public sealed class Hud : MonoBehaviour
    {
        private const int LowTimeMs = 10000;

        [Header("Top bar")]
        [SerializeField] private TMP_Text levelTitle;
        [SerializeField] private Image difficultyChip;
        [SerializeField] private TMP_Text difficultyText;
        [SerializeField] private HeartIcon[] hearts;
        [SerializeField] private PressButton pauseButton;

        [Header("Clock")]
        [SerializeField] private RectTransform clock;
        [SerializeField] private Image clockPill;
        [SerializeField] private Image clockIcon;
        [SerializeField] private TMP_Text clockText;
        [SerializeField] private GameObject freezeBadge;
        [SerializeField] private TMP_Text freezeText;
        [SerializeField] private Sprite clockSprite;
        [SerializeField] private Sprite snowflakeSprite;
        [SerializeField] private Color pillColor;
        [SerializeField] private Color timeColor;
        [SerializeField] private Color frozenPillColor;
        [SerializeField] private Color frozenTimeColor;

        [Header("Bottom bar")]
        [SerializeField] private HelperButton hint;
        [SerializeField] private HelperButton freeze;

        private GameSession _session;
        private int _shownSeconds;
        private int _shownFreezeSeconds;
        private bool _shownFrozen;

        public PressButton PauseButton => pauseButton;
        public PressButton HintButton => hint.Button;
        public PressButton FreezeButton => freeze.Button;

        public void Show(GameSession newSession, string title, DifficultyLabel label)
        {
            _session = newSession;
            levelTitle.text = title;
            difficultyText.text = label == DifficultyLabel.SuperHard ? "Super Hard" : label.ToString();
            difficultyChip.color = Palette.For(label);
            for (int i = 0; i < hearts.Length; i++)
            {
                hearts[i].Set(i < _session.Hearts);
            }
            _shownSeconds = -1;
            _shownFreezeSeconds = -1;
            ShowFrozen(_session.IsFrozen);
            Refresh();
        }

        /// <summary>Breaks the heart that the session has just taken away.</summary>
        public void BreakHeart() => hearts[_session.Hearts].Break();

        // Runs after GameFlow has moved the session on, so the bars never lag a frame behind.
        private void LateUpdate()
        {
            if (_session != null)
            {
                Refresh();
            }
        }

        private void Refresh()
        {
            int seconds = CeilToSeconds(_session.TimeLeftMs);
            if (seconds != _shownSeconds)
            {
                _shownSeconds = seconds;
                clockText.SetText("{0}:{1:00}", seconds / 60, seconds % 60);
            }
            bool frozen = _session.IsFrozen && !_session.IsOver;
            if (frozen != _shownFrozen)
            {
                ShowFrozen(frozen);
            }
            int freezeSeconds = CeilToSeconds(_session.FreezeLeftMs);
            if (freezeSeconds != _shownFreezeSeconds)
            {
                _shownFreezeSeconds = freezeSeconds;
                freezeText.SetText("{0}s", freezeSeconds);
            }
            bool low = !frozen && !_session.IsOver && _session.TimeLeftMs < LowTimeMs;
            float beat = low ? Mathf.Pow(Mathf.Sin(_session.TimeLeftMs / 1000f * Mathf.PI), 4f) : 0f;
            clock.localScale = Vector3.one * (1f + 0.06f * beat);
            clockPill.color = frozen ? frozenPillColor : Color.Lerp(pillColor, Palette.Alert, low ? 0.1f + 0.2f * beat : 0f);
            clockText.color = frozen ? frozenTimeColor : low ? Palette.Alert : timeColor;

            bool hintActive = _session.HintedArrow != GameSession.NoArrow;
            hint.Show(_session.HintsLeft, _session.HintsLeft > 0 || hintActive, hintActive);
            freeze.Show(_session.FreezesLeft, _session.FreezesLeft > 0 && !frozen, frozen);
        }

        private void ShowFrozen(bool frozen)
        {
            _shownFrozen = frozen;
            freezeBadge.SetActive(frozen);
            clockIcon.sprite = frozen ? snowflakeSprite : clockSprite;
        }

        private static int CeilToSeconds(int ms) => (ms + 999) / 1000;
    }
}
