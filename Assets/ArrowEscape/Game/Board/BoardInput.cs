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
        private const float TapSlopDp = 12f;
        private const float ZoomPerScrollUnit = 0.025f; // the event system reports six units per wheel step
        private const int NoPointer = int.MinValue;

        private struct Finger
        {
            public int Id;
            public Vector2 Position;
        }

        [SerializeField] private BoardCamera boardCamera;

        private Finger _first = new Finger { Id = NoPointer };
        private Finger _second = new Finger { Id = NoPointer };
        private Vector2 _pressedAt;
        private bool _mayBeTap;

        /// <summary>Raised with the screen position of a short press that did not move and never had a second finger.</summary>
        public event Action<Vector2> Tapped;

        /// <summary>When false, every gesture is dropped, also one that is already under way.</summary>
        public bool Accepting { get; set; }

        private void OnApplicationFocus(bool focused) => Forget();

        private void Update()
        {
            if (!Accepting)
            {
                Forget();
            }
        }

        public void OnPointerDown(PointerEventData data)
        {
            if (!Accepting || data.button != PointerEventData.InputButton.Left)
            {
                return;
            }
            if (_first.Id == NoPointer)
            {
                _first = new Finger { Id = data.pointerId, Position = data.position };
                _pressedAt = data.position;
                _mayBeTap = true;
            }
            else if (_second.Id == NoPointer)
            {
                _second = new Finger { Id = data.pointerId, Position = data.position };
                _mayBeTap = false;
            }
        }

        // The event system has its own, larger drag threshold. This asks for every movement.
        public void OnInitializePotentialDrag(PointerEventData data) => data.useDragThreshold = false;

        public void OnDrag(PointerEventData data)
        {
            if (data.pointerId != _first.Id && data.pointerId != _second.Id)
            {
                return;
            }
            if (_mayBeTap && Vector2.Distance(_pressedAt, data.position) < ScreenDensity.ToPixels(TapSlopDp))
            {
                return;
            }
            _mayBeTap = false;

            Finger oldFirst = _first;
            Finger oldSecond = _second;
            if (data.pointerId == _first.Id)
            {
                _first.Position = data.position;
            }
            else
            {
                _second.Position = data.position;
            }
            if (_second.Id == NoPointer)
            {
                boardCamera.Pan(_first.Position - oldFirst.Position);
                return;
            }
            Vector2 oldMiddle = (oldFirst.Position + oldSecond.Position) / 2f;
            Vector2 middle = (_first.Position + _second.Position) / 2f;
            float oldSpread = Mathf.Max(1f, Vector2.Distance(oldFirst.Position, oldSecond.Position));
            float spread = Mathf.Max(1f, Vector2.Distance(_first.Position, _second.Position));
            boardCamera.Pan(middle - oldMiddle);
            boardCamera.ZoomAt(middle, spread / oldSpread);
        }

        public void OnPointerUp(PointerEventData data)
        {
            if (data.button != PointerEventData.InputButton.Left)
            {
                return;
            }
            if (data.pointerId == _second.Id)
            {
                _second.Id = NoPointer;
            }
            else if (data.pointerId == _first.Id)
            {
                // The remaining finger of a pinch goes on panning.
                _first = _second;
                _second.Id = NoPointer;
                if (_mayBeTap && Vector2.Distance(_pressedAt, data.position) < ScreenDensity.ToPixels(TapSlopDp))
                {
                    Tapped?.Invoke(_pressedAt);
                }
                _mayBeTap = false;
            }
        }

        public void OnScroll(PointerEventData data)
        {
            if (Accepting)
            {
                boardCamera.ZoomAt(data.position, Mathf.Exp(data.scrollDelta.y * ZoomPerScrollUnit));
            }
        }

        private void Forget()
        {
            _first.Id = NoPointer;
            _second.Id = NoPointer;
            _mayBeTap = false;
        }
    }
}
