using UnityEngine;

namespace ArrowEscape.Game
{
    /// <summary>
    /// Fits the board into the free area between the HUD bars and keeps pan and zoom inside it.
    /// The whole view is one focus point, shown at the middle of that area, and one zoom factor above the fitted size.
    /// </summary>
    [RequireComponent(typeof(Camera))]
    public sealed class BoardCamera : MonoBehaviour
    {
        private const float LargestFittedCell = 150f;   // in canvas units, so a tiny board does not fill a tablet
        private const float LargestCellDp = 72f;
        private const float LeastZoomRange = 1.6f;
        private const float ShakeSeconds = 0.28f;
        private const float ShakeCells = 0.09f;

        [SerializeField] private Camera view;
        [SerializeField] private RectTransform playArea;
        [SerializeField] private CanvasGroup barShade;

        private readonly Vector3[] _corners = new Vector3[4];
        private Vector2 _boardSize = Vector2.one;
        private Vector2 _focus;
        private Vector2 _shake;
        private Rect _area;
        private float _fittedPixelsPerUnit = 1f;
        private float _zoom = 1f;
        private Coroutine _glide;

        public float PixelsPerUnit => _fittedPixelsPerUnit * _zoom;

        /// <summary>World rectangle that the whole screen shows.</summary>
        public Rect VisibleWorld
        {
            get
            {
                Vector2 size = new Vector2(Screen.width, Screen.height) / PixelsPerUnit;
                return new Rect((Vector2)transform.position - size / 2f, size);
            }
        }

        public Vector2 ToWorld(Vector2 screenPoint) => _focus + (screenPoint - _area.center) / PixelsPerUnit;

        /// <summary>Shows the whole board, centred.</summary>
        public void Fit(Vector2 newBoardSize)
        {
            StopGlide();
            _boardSize = newBoardSize;
            _focus = Vector2.zero;
            _zoom = 1f;
            Place();
        }

        public void Pan(Vector2 screenDelta)
        {
            StopGlide();
            _focus = Clamp(_focus - screenDelta / PixelsPerUnit);
        }

        /// <summary>Zooms so that the world point under the given screen point stays there.</summary>
        public void ZoomAt(Vector2 screenPoint, float factor)
        {
            StopGlide();
            Vector2 anchor = ToWorld(screenPoint);
            _zoom = Mathf.Clamp(_zoom * factor, 1f, MaxZoom());
            _focus = Clamp(anchor - (screenPoint - _area.center) / PixelsPerUnit);
        }

        /// <summary>Glides until the target is in the free area. Does nothing when it is already there.</summary>
        public void Reveal(Rect target)
        {
            Vector2 half = _area.size / PixelsPerUnit / 2f;
            bool inside = target.xMin >= _focus.x - half.x && target.xMax <= _focus.x + half.x
                && target.yMin >= _focus.y - half.y && target.yMax <= _focus.y + half.y;
            if (!inside)
            {
                GlideTo(target.center, _zoom);
            }
        }

        public void GlideToFit()
        {
            if (_zoom > 1f)
            {
                GlideTo(Vector2.zero, 1f);
            }
        }

        public void Shake()
        {
            Tween.Run(this, ShakeSeconds, t =>
                _shake = new Vector2(Mathf.Sin(t * 34f), Mathf.Cos(t * 27f)) * (ShakeCells * (1f - t) * (1f - t)));
        }

        private void GlideTo(Vector2 targetFocus, float targetZoom)
        {
            StopGlide();
            Vector2 fromFocus = _focus;
            float fromZoom = _zoom;
            _glide = Tween.Run(this, 0.4f, t =>
            {
                float eased = Tween.EaseInOut(t);
                _zoom = Mathf.Lerp(fromZoom, targetZoom, eased);
                _focus = Clamp(Vector2.Lerp(fromFocus, targetFocus, eased));
            });
        }

        private void StopGlide()
        {
            if (_glide != null)
            {
                StopCoroutine(_glide);
            }
            _glide = null;
        }

        private void LateUpdate() => Place();

        private void Place()
        {
            // An overlay canvas measures its corners in screen pixels. Reading them every frame covers rotation, resizing and safe area changes.
            playArea.GetWorldCorners(_corners);
            _area = Rect.MinMaxRect(_corners[0].x, _corners[0].y, _corners[2].x, _corners[2].y);
            _fittedPixelsPerUnit = Mathf.Min(_area.width / _boardSize.x, _area.height / _boardSize.y);
            _fittedPixelsPerUnit = Mathf.Min(_fittedPixelsPerUnit, LargestFittedCell * playArea.lossyScale.x);
            _zoom = Mathf.Clamp(_zoom, 1f, MaxZoom());
            _focus = Clamp(_focus);

            Vector2 screen = new Vector2(Screen.width, Screen.height);
            Vector2 position = _focus - (_area.center - screen / 2f) / PixelsPerUnit + _shake;
            view.orthographicSize = screen.y / 2f / PixelsPerUnit;
            transform.position = new Vector3(position.x, position.y, -10f);
            barShade.alpha = (_zoom - 1f) * 8f; // hides the part of a zoomed board that runs under the HUD bars
        }

        private float MaxZoom() => Mathf.Max(LeastZoomRange, ScreenDensity.ToPixels(LargestCellDp) / _fittedPixelsPerUnit);

        /// <summary>The board may move only as far as its own edge, and stays centred on an axis where it fits.</summary>
        private Vector2 Clamp(Vector2 point)
        {
            Vector2 slack = Vector2.Max(Vector2.zero, (_boardSize - _area.size / PixelsPerUnit) / 2f);
            return new Vector2(Mathf.Clamp(point.x, -slack.x, slack.x), Mathf.Clamp(point.y, -slack.y, slack.y));
        }
    }
}
