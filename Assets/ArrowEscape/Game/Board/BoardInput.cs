using System;
using UnityEngine;
using UnityEngine.EventSystems;

namespace ArrowEscape.Game
{
    /// <summary>
    /// Turns pointers on the board into taps, pans and zooms. It sits behind the HUD and the popups on the canvas,
    /// so the event system already keeps every press that began on UI away from it.
    /// </summary>
    public sealed class BoardInput : MonoBehaviour, IPointerDownHandler, IPointerUpHandler, IInitializePotentialDragHandler, IDragHandler, IScrollHandler
    {
        const float TapSlopDp = 12f;
        const float ZoomPerScrollUnit = 0.025f; // the event system reports six units per wheel step
        const int NoPointer = int.MinValue;

        struct Finger
        {
            public int Id;
            public Vector2 Position;
        }

        [SerializeField] BoardCamera boardCamera;

        Finger first = new Finger { Id = NoPointer };
        Finger second = new Finger { Id = NoPointer };
        Vector2 pressedAt;
        bool mayBeTap;

        /// <summary>Raised with the screen position of a short press that did not move and never had a second finger.</summary>
        public event Action<Vector2> Tapped;

        /// <summary>When false, every gesture is dropped, also one that is already under way.</summary>
        public bool Accepting { get; set; }

        void OnApplicationFocus(bool focused) => Forget();

        void Update()
        {
            if (!Accepting)
                Forget();
        }

        public void OnPointerDown(PointerEventData data)
        {
            if (!Accepting || data.button != PointerEventData.InputButton.Left)
                return;
            if (first.Id == NoPointer)
            {
                first = new Finger { Id = data.pointerId, Position = data.position };
                pressedAt = data.position;
                mayBeTap = true;
            }
            else if (second.Id == NoPointer)
            {
                second = new Finger { Id = data.pointerId, Position = data.position };
                mayBeTap = false;
            }
        }

        // The event system has its own, larger drag threshold. This asks for every movement.
        public void OnInitializePotentialDrag(PointerEventData data) => data.useDragThreshold = false;

        public void OnDrag(PointerEventData data)
        {
            if (data.pointerId != first.Id && data.pointerId != second.Id)
                return;
            if (mayBeTap && Vector2.Distance(pressedAt, data.position) < ScreenDensity.ToPixels(TapSlopDp))
                return;
            mayBeTap = false;

            Finger oldFirst = first;
            Finger oldSecond = second;
            if (data.pointerId == first.Id)
                first.Position = data.position;
            else
                second.Position = data.position;

            if (second.Id == NoPointer)
            {
                boardCamera.Pan(first.Position - oldFirst.Position);
                return;
            }
            Vector2 oldMiddle = (oldFirst.Position + oldSecond.Position) / 2f;
            Vector2 middle = (first.Position + second.Position) / 2f;
            float oldSpread = Mathf.Max(1f, Vector2.Distance(oldFirst.Position, oldSecond.Position));
            float spread = Mathf.Max(1f, Vector2.Distance(first.Position, second.Position));
            boardCamera.Pan(middle - oldMiddle);
            boardCamera.ZoomAt(middle, spread / oldSpread);
        }

        public void OnPointerUp(PointerEventData data)
        {
            if (data.button != PointerEventData.InputButton.Left)
                return;
            if (data.pointerId == second.Id)
            {
                second.Id = NoPointer;
            }
            else if (data.pointerId == first.Id)
            {
                // The remaining finger of a pinch goes on panning.
                first = second;
                second.Id = NoPointer;
                if (mayBeTap && Vector2.Distance(pressedAt, data.position) < ScreenDensity.ToPixels(TapSlopDp))
                    Tapped?.Invoke(pressedAt);
                mayBeTap = false;
            }
        }

        public void OnScroll(PointerEventData data)
        {
            if (Accepting)
                boardCamera.ZoomAt(data.position, Mathf.Exp(data.scrollDelta.y * ZoomPerScrollUnit));
        }

        void Forget()
        {
            first.Id = NoPointer;
            second.Id = NoPointer;
            mayBeTap = false;
        }
    }
}
