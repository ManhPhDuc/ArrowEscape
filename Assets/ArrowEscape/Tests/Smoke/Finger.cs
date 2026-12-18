using System.Collections;
using System.Linq;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
using UnityEngine.UI;
using TouchPhase = UnityEngine.InputSystem.TouchPhase;

namespace ArrowEscape.Tests
{
    /// <summary>Virtual touchscreen. Its events take the same path through the Input System as a real finger.</summary>
    internal sealed class Finger
    {
        private readonly Touchscreen _screen;
        private readonly RectTransform _marker;
        private int _nextId = 1;

        public Finger()
        {
            Application.runInBackground = true;
            InputSystem.settings.backgroundBehavior = InputSettings.BackgroundBehavior.IgnoreFocus;
            // The test runs in the background, so a real mouse used in another window would reach it as a stuck finger.
            foreach (InputDevice device in InputSystem.devices.ToArray())
            {
                InputSystem.DisableDevice(device);
            }
            _screen = InputSystem.AddDevice<Touchscreen>();
            _marker = CreateMarker();
        }

        public IEnumerator Tap(Vector2 point)
        {
            int id = _nextId++;
            Send(id, TouchPhase.Began, point);
            yield return null;
            yield return null;
            Send(id, TouchPhase.Ended, point);
            yield return null;
            yield return null;
        }

        public IEnumerator Drag(Vector2 from, Vector2 to)
        {
            int id = _nextId++;
            Send(id, TouchPhase.Began, from);
            for (int i = 1; i <= 12; i++)
            {
                yield return null;
                Send(id, TouchPhase.Moved, Vector2.Lerp(from, to, i / 12f));
            }
            yield return null;
            Send(id, TouchPhase.Ended, to);
            yield return null;
            yield return null;
        }

        public IEnumerator Pinch(Vector2 centre, float fromSpread, float toSpread)
        {
            int left = _nextId++;
            int right = _nextId++;
            Vector2 half = Vector2.right * 0.5f;
            Send(left, TouchPhase.Began, centre - half * fromSpread);
            yield return null;
            Send(right, TouchPhase.Began, centre + half * fromSpread);
            for (int i = 1; i <= 20; i++)
            {
                yield return null;
                float spread = Mathf.Lerp(fromSpread, toSpread, i / 20f);
                Send(left, TouchPhase.Moved, centre - half * spread);
                Send(right, TouchPhase.Moved, centre + half * spread);
            }
            yield return null;
            Send(left, TouchPhase.Ended, centre - half * toSpread);
            yield return null;
            Send(right, TouchPhase.Ended, centre + half * toSpread);
            yield return null;
            yield return null;
        }

        private void Send(int id, TouchPhase phase, Vector2 position)
        {
            InputSystem.QueueStateEvent(_screen, new TouchState { touchId = id, phase = phase, position = position });
            _marker.position = position;
            _marker.gameObject.SetActive(phase != TouchPhase.Ended);
        }

        /// <summary>A translucent dot, so a recording shows where the finger is.</summary>
        private static RectTransform CreateMarker()
        {
            var canvas = new GameObject("Finger", typeof(Canvas)).GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 1000;
            Object.DontDestroyOnLoad(canvas.gameObject);

            const int size = 64;
            var texture = new Texture2D(size, size);
            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    float distance = Vector2.Distance(new Vector2(x, y), Vector2.one * (size - 1) / 2f);
                    texture.SetPixel(x, y, new Color(0.08f, 0.13f, 0.24f, 0.45f * Mathf.Clamp01(size / 2f - 1f - distance)));
                }
            }
            texture.Apply();
            var image = new GameObject("Dot", typeof(RawImage)).GetComponent<RawImage>();
            image.texture = texture;
            image.raycastTarget = false;
            image.transform.SetParent(canvas.transform, false);
            image.gameObject.SetActive(false);
            image.rectTransform.sizeDelta = Vector2.one * Screen.width * 0.09f;
            return image.rectTransform;
        }
    }
}
