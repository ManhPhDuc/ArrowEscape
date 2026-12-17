using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace ArrowEscape.Game
{
    /// <summary>The mute button in the pause popup.</summary>
    public sealed class SoundToggle : MonoBehaviour
    {
        [SerializeField] Sfx sfx;
        [SerializeField] PressButton button;
        [SerializeField] Image icon;
        [SerializeField] TMP_Text label;
        [SerializeField] Sprite onSprite;
        [SerializeField] Sprite offSprite;

        void Awake() => button.onClick.AddListener(() =>
        {
            sfx.Muted = !sfx.Muted;
            sfx.Play(Sound.Tap);
            Refresh();
        });

        void OnEnable() => Refresh();

        void Refresh()
        {
            icon.sprite = sfx.Muted ? offSprite : onSprite;
            label.text = sfx.Muted ? "Sound Off" : "Sound On";
        }
    }
}
