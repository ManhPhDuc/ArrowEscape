using ArrowEscape.Core;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace ArrowEscape.Game
{
    /// <summary>Shows the session on the top and bottom bars. It reads the session every frame and keeps no rules of its own.</summary>
    public sealed class Hud : MonoBehaviour
    {
        const int LowTimeMs = 10000;

        [Header("Top bar")]
        [SerializeField] TMP_Text levelTitle;
        [SerializeField] Image difficultyChip;
        [SerializeField] TMP_Text difficultyText;
        [SerializeField] HeartIcon[] hearts;
        [SerializeField] PressButton pauseButton;

        [Header("Clock")]
        [SerializeField] RectTransform clock;
        [SerializeField] Image clockPill;
        [SerializeField] Image clockIcon;
        [SerializeField] TMP_Text clockText;
        [SerializeField] GameObject freezeBadge;
        [SerializeField] TMP_Text freezeText;
        [SerializeField] Sprite clockSprite;
        [SerializeField] Sprite snowflakeSprite;
        [SerializeField] Color pillColor;
        [SerializeField] Color timeColor;
        [SerializeField] Color frozenPillColor;
        [SerializeField] Color frozenTimeColor;

        [Header("Bottom bar")]
        [SerializeField] HelperButton hint;
        [SerializeField] HelperButton freeze;

        GameSession session;
        int shownSeconds;
        int shownFreezeSeconds;
        bool shownFrozen;

        public PressButton PauseButton => pauseButton;
        public PressButton HintButton => hint.Button;
        public PressButton FreezeButton => freeze.Button;

        public void Show(GameSession newSession, string title, DifficultyLabel label)
        {
            session = newSession;
            levelTitle.text = title;
            difficultyText.text = label == DifficultyLabel.SuperHard ? "Super Hard" : label.ToString();
            difficultyChip.color = Palette.For(label);
            for (int i = 0; i < hearts.Length; i++)
                hearts[i].Set(i < session.Hearts);
            shownSeconds = -1;
            shownFreezeSeconds = -1;
            ShowFrozen(session.IsFrozen);
            Refresh();
        }

        /// <summary>Breaks the heart that the session has just taken away.</summary>
        public void BreakHeart() => hearts[session.Hearts].Break();

        // Runs after GameFlow has moved the session on, so the bars never lag a frame behind.
        void LateUpdate()
        {
            if (session != null)
                Refresh();
        }

        void Refresh()
        {
            int seconds = CeilToSeconds(session.TimeLeftMs);
            if (seconds != shownSeconds)
            {
                shownSeconds = seconds;
                clockText.SetText("{0}:{1:00}", seconds / 60, seconds % 60);
            }

            if (session.IsFrozen != shownFrozen)
                ShowFrozen(session.IsFrozen);
            int freezeSeconds = CeilToSeconds(session.FreezeLeftMs);
            if (freezeSeconds != shownFreezeSeconds)
            {
                shownFreezeSeconds = freezeSeconds;
                freezeText.SetText("{0}s", freezeSeconds);
            }

            bool low = !session.IsFrozen && !session.IsOver && session.TimeLeftMs < LowTimeMs;
            float beat = low ? Mathf.Pow(Mathf.Sin(session.TimeLeftMs / 1000f * Mathf.PI), 4f) : 0f;
            clock.localScale = Vector3.one * (1f + 0.06f * beat);
            clockPill.color = session.IsFrozen ? frozenPillColor : Color.Lerp(pillColor, Palette.Alert, low ? 0.1f + 0.2f * beat : 0f);
            clockText.color = session.IsFrozen ? frozenTimeColor : low ? Palette.Alert : timeColor;

            bool hintActive = session.HintedArrow != GameSession.NoArrow;
            hint.Show(session.HintsLeft, session.HintsLeft > 0 || hintActive, hintActive);
            freeze.Show(session.FreezesLeft, session.FreezesLeft > 0 && !session.IsFrozen, session.IsFrozen);
        }

        void ShowFrozen(bool frozen)
        {
            shownFrozen = frozen;
            freezeBadge.SetActive(frozen);
            clockIcon.sprite = frozen ? snowflakeSprite : clockSprite;
        }

        static int CeilToSeconds(int ms) => (ms + 999) / 1000;
    }
}
