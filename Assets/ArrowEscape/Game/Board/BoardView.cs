using System.Collections.Generic;
using ArrowEscape.Core;
using UnityEngine;

namespace ArrowEscape.Game
{
    /// <summary>Shows one session's board. The world origin is the centre of the board and one unit is one cell.</summary>
    public sealed class BoardView : MonoBehaviour
    {
        private const float CardMargin = 0.35f;
        private const float ShadowMargin = 0.8f;
        private const float AppearSeconds = 0.35f;
        private const float AppearSpread = 0.5f;
        private const float FrostPerSecond = 3f;

        private static readonly int SizeId = Shader.PropertyToID("_Size");
        private static readonly int FrostId = Shader.PropertyToID("_Frost");
        private static readonly int RippleId = Shader.PropertyToID("_Ripple");

        [SerializeField] private ArrowView arrowPrefab;
        [SerializeField] private Transform cells;
        [SerializeField] private MeshRenderer card;
        [SerializeField] private HintPath hintPath;
        [SerializeField] private SpriteRenderer impact;
        [SerializeField] private Confetti confetti;

        private readonly List<ArrowView> _arrows = new List<ArrowView>();
        private MaterialPropertyBlock _cardProperties;
        private GameSession _session;
        private int _shownHint = GameSession.NoArrow;
        private float _frost;
        private float _ripple;

        /// <summary>True while the arrows of a new level are still growing in.</summary>
        public bool IsAppearing { get; private set; }

        /// <summary>Size of the card in world units.</summary>
        public Vector2 CardSize => new Vector2(_session.Level.Width, _session.Level.Height) + Vector2.one * (2f * CardMargin);

        public void Show(GameSession newSession)
        {
            StopAllCoroutines();
            foreach (ArrowView arrow in _arrows)
            {
                if (arrow != null)
                {
                    Destroy(arrow.gameObject);
                }
            }
            _arrows.Clear();
            hintPath.Hide();
            impact.enabled = false;
            _shownHint = GameSession.NoArrow;
            _session = newSession;
            _frost = 0f;
            _ripple = -1f;

            Level level = _session.Level;
            cells.localPosition = new Vector3((1 - level.Width) / 2f, (1 - level.Height) / 2f);
            DrawCard();
            Vector3 cardScale = CardSize + Vector2.one * (2f * ShadowMargin);
            Tween.Run(this, AppearSeconds, t => card.transform.localScale = cardScale * Mathf.LerpUnclamped(0.92f, 1f, Tween.Pop(t)));

            foreach (Arrow arrow in level.Arrows)
            {
                ArrowView view = null;
                if (_session.Board.IsPresent(arrow.Id))
                {
                    view = Instantiate(arrowPrefab, cells);
                    view.Init(arrow);
                    float along = (arrow.Head.X + arrow.Head.Y) / (float)(level.Width + level.Height);
                    view.Appear(along * AppearSpread, AppearSeconds);
                }
                _arrows.Add(view);
            }
            IsAppearing = true;
            Tween.Run(this, AppearSpread + AppearSeconds, _ => { }, () => IsAppearing = false);
        }

        /// <summary>The closest arrow whose body is within the radius, or <see cref="GameSession.NoArrow"/>.</summary>
        public int PickArrow(Vector2 world, float radius)
        {
            Vector2 point = cells.InverseTransformPoint(world);
            int closest = GameSession.NoArrow;
            foreach (Arrow arrow in _session.Level.Arrows)
            {
                if (!_session.Board.IsPresent(arrow.Id))
                {
                    continue;
                }
                float distance = DistanceTo(arrow, point);
                if (distance > radius)
                {
                    continue;
                }
                radius = distance;
                closest = arrow.Id;
            }
            return closest;
        }

        /// <summary>World rectangle that covers an arrow's cells.</summary>
        public Rect BoundsOf(int arrowId)
        {
            Vector2 min = Vector2.positiveInfinity;
            Vector2 max = Vector2.negativeInfinity;
            foreach (Cell cell in _session.Level.Arrows[arrowId].Cells)
            {
                min = Vector2.Min(min, WorldOf(cell));
                max = Vector2.Max(max, WorldOf(cell));
            }
            return Rect.MinMaxRect(min.x - 0.5f, min.y - 0.5f, max.x + 0.5f, max.y + 0.5f);
        }

        /// <summary>Slides a released arrow out of the visible world rectangle.</summary>
        public void Release(int arrowId, Rect visible)
        {
            Arrow arrow = _session.Level.Arrows[arrowId];
            _arrows[arrowId].Leave(DistanceToEdge(WorldOf(arrow.Head), arrow.Exit, visible) + 1f);
        }

        public void Bounce(int arrowId, Blocker blocker)
        {
            // Stops where the tip meets the side of the blocking body.
            float reach = blocker.FreeCells + 1f - ArrowMesh.HeadTip - ArrowMesh.HalfWidth;
            _arrows[arrowId].Bounce(reach, () => FlashAt(blocker.Cell));
        }

        public void Celebrate(float viewHeight)
        {
            confetti.Burst(transform.position, viewHeight);
            float reach = CardSize.magnitude / 2f + 3f;
            Tween.Run(this, 0.9f, t =>
            {
                _ripple = t < 1f ? reach * t : -1f;
                DrawCard();
            });
        }

        private void Update()
        {
            if (_session == null)
            {
                return;
            }
            int hint = IsAppearing ? GameSession.NoArrow : _session.HintedArrow;
            if (hint != _shownHint)
            {
                ShowHint(hint);
            }
            float target = _session.IsFrozen && !_session.IsOver ? 1f : 0f;
            if (_frost != target)
            {
                _frost = Mathf.MoveTowards(_frost, target, FrostPerSecond * Time.deltaTime);
                DrawCard();
            }
        }

        private void ShowHint(int arrowId)
        {
            if (_shownHint != GameSession.NoArrow && _session.Board.IsPresent(_shownHint))
            {
                _arrows[_shownHint].SetHinted(false);
            }
            _shownHint = arrowId;
            if (arrowId == GameSession.NoArrow)
            {
                hintPath.Hide();
                return;
            }
            _arrows[arrowId].SetHinted(true);
            Arrow arrow = _session.Level.Arrows[arrowId];
            hintPath.Show(arrow, DistanceToEdge(WorldOf(arrow.Head), arrow.Exit, new Rect(-CardSize / 2f, CardSize)) + 0.9f);
        }

        private void FlashAt(Cell cell)
        {
            impact.transform.position = WorldOf(cell);
            impact.enabled = true;
            Tween.Run(this, 0.35f, t =>
            {
                impact.transform.localScale = Vector3.one * Mathf.Lerp(0.7f, 1.7f, Tween.EaseOut(t));
                impact.color = new Color(1f, 1f, 1f, 1f - t * t);
            }, () => impact.enabled = false);
        }

        private void DrawCard()
        {
            _cardProperties ??= new MaterialPropertyBlock();
            Vector2 half = CardSize / 2f;
            _cardProperties.SetVector(SizeId, new Vector4(_session.Level.Width, _session.Level.Height, half.x, half.y));
            _cardProperties.SetFloat(FrostId, _frost);
            _cardProperties.SetFloat(RippleId, _ripple);
            card.SetPropertyBlock(_cardProperties);
        }

        private Vector2 WorldOf(Cell cell) => cells.TransformPoint(new Vector3(cell.X, cell.Y));

        private static float DistanceToEdge(Vector2 from, Direction direction, Rect area)
        {
            switch (direction)
            {
                case Direction.Up: return area.yMax - from.y;
                case Direction.Right: return area.xMax - from.x;
                case Direction.Down: return from.y - area.yMin;
                default: return from.x - area.xMin;
            }
        }

        private static float DistanceTo(Arrow arrow, Vector2 point)
        {
            float best = float.MaxValue;
            for (int i = 1; i < arrow.Length; i++)
            {
                Vector2 a = new Vector2(arrow.Cells[i - 1].X, arrow.Cells[i - 1].Y);
                Vector2 b = new Vector2(arrow.Cells[i].X, arrow.Cells[i].Y);
                float t = Mathf.Clamp01(Vector2.Dot(point - a, b - a)); // neighbouring cells are one unit apart
                best = Mathf.Min(best, Vector2.Distance(point, a + (b - a) * t));
            }
            return best;
        }
    }
}
