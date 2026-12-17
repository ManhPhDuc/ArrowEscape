using TMPro;
using UnityEngine;

namespace ArrowEscape.Game
{
    /// <summary>The Hint or Freeze button: how many are left, and whether it can be pressed.</summary>
    public sealed class HelperButton : MonoBehaviour
    {
        [SerializeField] private PressButton button;
        [SerializeField] private CanvasGroup group;
        [SerializeField] private TMP_Text count;
        [SerializeField] private GameObject activeRing;

        private int _shownCount = -1;

        public PressButton Button => button;

        /// <summary>Active means the helper is working right now, which stays readable even when none are left.</summary>
        public void Show(int left, bool pressable, bool active)
        {
            if (left != _shownCount)
            {
                _shownCount = left;
                count.SetText("{0}", left);
            }
            button.interactable = pressable;
            group.alpha = pressable || active ? 1f : 0.45f;
            activeRing.SetActive(active);
        }
    }
}
