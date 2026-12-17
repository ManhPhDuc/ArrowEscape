using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace ArrowEscape.Game
{
    /// <summary>The mute button in the pause popup.</summary>
    public sealed class SoundToggle : MonoBehaviour
    {
        [SerializeField] private Sfx sfx;
        [SerializeField] private PressButton button;
        [SerializeField] private Image icon;
        [SerializeField] private TMP_Text label;
        [SerializeField] private Sprite onSprite;
        [SerializeField] private Sprite offSprite;

        private void Awake() => button.onClick.AddListener(() =>
        {
            sfx.Muted = !sfx.Muted;
            sfx.Play(Sound.Tap);
            Refresh();
        });

        private void OnEnable() => Refresh();

        private void Refresh()
        {
            icon.sprite = sfx.Muted ? offSprite : onSprite;
            label.text = sfx.Muted ? "Sound Off" : "Sound On";
        }
    }
}
