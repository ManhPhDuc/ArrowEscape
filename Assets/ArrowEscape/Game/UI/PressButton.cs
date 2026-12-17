using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace ArrowEscape.Game
{
    /// <summary>A button that shrinks a little while it is held.</summary>
    public sealed class PressButton : Button
    {
        private const float HeldScale = 0.94f;

        public override void OnPointerDown(PointerEventData data)
        {
            base.OnPointerDown(data);
            if (IsInteractable())
            {
                transform.localScale = Vector3.one * HeldScale;
            }
        }

        public override void OnPointerUp(PointerEventData data)
        {
            base.OnPointerUp(data);
            transform.localScale = Vector3.one;
        }

        protected override void OnDisable()
        {
            base.OnDisable();
            transform.localScale = Vector3.one;
        }
    }
}
