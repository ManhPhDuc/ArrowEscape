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
        const float LargestFittedCell = 150f;   // in canvas units, so a tiny board does not fill a tablet
        const float LargestCellDp = 72f;
        const float LeastZoomRange = 1.6f;
        const float ShakeSeconds = 0.28f;
        const float ShakeCells = 0.09f;

        [SerializeField] Camera view;
        [SerializeField] RectTransform playArea;
        [SerializeField] CanvasGroup barShade;

        readonly Vector3[] corners = new Vector3[4];
        Vector2 boardSize = Vector2.one;
        Vector2 focus;
        Vector2 shake;
        Rect area;
        float fittedPixelsPerUnit = 1f;
        float zoom = 1f;
        Coroutine glide;

        public float PixelsPerUnit => fittedPixelsPerUnit * zoom;

        /// <summary>World rectangle that the whole screen shows.</summary>
        public Rect VisibleWorld
        {
            get
            {
                Vector2 size = new Vector2(Screen.width, Screen.height) / PixelsPerUnit;
                return new Rect((Vector2)transform.position - size / 2f, size);
            }
        }

        public Vector2 ToWorld(Vector2 screenPoint) => focus + (screenPoint - area.center) / PixelsPerUnit;

        /// <summary>Shows the whole board, centred.</summary>
        public void Fit(Vector2 newBoardSize)
        {
            StopGlide();
            boardSize = newBoardSize;
            focus = Vector2.zero;
            zoom = 1f;
            Place();
        }

        public void Pan(Vector2 screenDelta)
        {
            StopGlide();
            focus = Clamp(focus - screenDelta / PixelsPerUnit);
        }

        /// <summary>Zooms so that the world point under the given screen point stays there.</summary>
        public void ZoomAt(Vector2 screenPoint, float factor)
        {
            StopGlide();
            Vector2 anchor = ToWorld(screenPoint);
            zoom = Mathf.Clamp(zoom * factor, 1f, MaxZoom());
            focus = Clamp(anchor - (screenPoint - area.center) / PixelsPerUnit);
        }

        /// <summary>Glides until the target is in the free area. Does nothing when it is already there.</summary>
        public void Reveal(Rect target)
        {
            Vector2 half = area.size / PixelsPerUnit / 2f;
            bool inside = target.xMin >= focus.x - half.x && target.xMax <= focus.x + half.x
                && target.yMin >= focus.y - half.y && target.yMax <= focus.y + half.y;
            if (!inside)
                GlideTo(target.center, zoom);
        }

        public void GlideToFit()
        {
            if (zoom > 1f)
                GlideTo(Vector2.zero, 1f);
        }

        public void Shake()
        {
            Tween.Run(this, ShakeSeconds, t =>
                shake = new Vector2(Mathf.Sin(t * 34f), Mathf.Cos(t * 27f)) * (ShakeCells * (1f - t) * (1f - t)));
        }

        void GlideTo(Vector2 targetFocus, float targetZoom)
        {
            StopGlide();
            Vector2 fromFocus = focus;
            float fromZoom = zoom;
            glide = Tween.Run(this, 0.4f, t =>
            {
                float eased = Tween.EaseInOut(t);
                zoom = Mathf.Lerp(fromZoom, targetZoom, eased);
                focus = Clamp(Vector2.Lerp(fromFocus, targetFocus, eased));
            });
        }

        void StopGlide()
        {
            if (glide != null)
                StopCoroutine(glide);
            glide = null;
        }

        void LateUpdate() => Place();

        void Place()
        {
            // An overlay canvas measures its corners in screen pixels. Reading them every frame covers rotation, resizing and safe area changes.
            playArea.GetWorldCorners(corners);
            area = Rect.MinMaxRect(corners[0].x, corners[0].y, corners[2].x, corners[2].y);
            fittedPixelsPerUnit = Mathf.Min(area.width / boardSize.x, area.height / boardSize.y);
            fittedPixelsPerUnit = Mathf.Min(fittedPixelsPerUnit, LargestFittedCell * playArea.lossyScale.x);
            zoom = Mathf.Clamp(zoom, 1f, MaxZoom());
            focus = Clamp(focus);

            Vector2 screen = new Vector2(Screen.width, Screen.height);
            Vector2 position = focus - (area.center - screen / 2f) / PixelsPerUnit + shake;
            view.orthographicSize = screen.y / 2f / PixelsPerUnit;
            transform.position = new Vector3(position.x, position.y, -10f);
            barShade.alpha = (zoom - 1f) * 8f; // hides the part of a zoomed board that runs under the HUD bars
        }

        float MaxZoom() => Mathf.Max(LeastZoomRange, ScreenDensity.ToPixels(LargestCellDp) / fittedPixelsPerUnit);

        /// <summary>The board may move only as far as its own edge, and stays centred on an axis where it fits.</summary>
        Vector2 Clamp(Vector2 point)
        {
            Vector2 slack = Vector2.Max(Vector2.zero, (boardSize - area.size / PixelsPerUnit) / 2f);
            return new Vector2(Mathf.Clamp(point.x, -slack.x, slack.x), Mathf.Clamp(point.y, -slack.y, slack.y));
        }
    }
}
