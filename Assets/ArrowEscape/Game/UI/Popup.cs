using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace ArrowEscape.Game
{
    /// <summary>A card over a dimmed screen. The dimmer takes every press, so nothing behind an open popup can be touched.</summary>
    public sealed class Popup : MonoBehaviour
    {
        [SerializeField] private CanvasGroup group;
        [SerializeField] private RectTransform card;
        [SerializeField] private Image art;
        [SerializeField] private TMP_Text title;
        [SerializeField] private TMP_Text message;
        [SerializeField] private TMP_Text primaryLabel;
        [SerializeField] private PressButton primaryButton;
        [SerializeField] private PressButton secondaryButton;

        public bool IsOpen => gameObject.activeSelf;
        public PressButton PrimaryButton => primaryButton;
        public PressButton SecondaryButton => secondaryButton;

        public void Open()
        {
            gameObject.SetActive(true);
            Tween.Run(this, 0.28f, t =>
            {
                group.alpha = Mathf.Min(1f, t * 2.5f);
                card.localScale = Vector3.one * Mathf.LerpUnclamped(0.8f, 1f, Tween.Pop(t));
            });
        }

        public void Open(Sprite newArt, string newTitle, string newMessage, string button)
        {
            art.sprite = newArt;
            title.text = newTitle;
            message.text = newMessage;
            primaryLabel.text = button;
            Open();
        }

        public void Close() => gameObject.SetActive(false);
    }
}
