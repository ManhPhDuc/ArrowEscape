using System.Collections.Generic;
using ArrowEscape.Core;
using UnityEngine;

namespace ArrowEscape.Game
{
    /// <summary>Shows one session's board. The world origin is the centre of the board and one unit is one cell.</summary>
    public sealed class BoardView : MonoBehaviour
    {
        const float CardMargin = 0.35f;
        const float ShadowMargin = 0.8f;
        const float AppearSeconds = 0.35f;
        const float AppearSpread = 0.5f;
        const float FrostPerSecond = 3f;

        static readonly int SizeId = Shader.PropertyToID("_Size");
        static readonly int FrostId = Shader.PropertyToID("_Frost");
        static readonly int RippleId = Shader.PropertyToID("_Ripple");

        [SerializeField] ArrowView arrowPrefab;
        [SerializeField] Transform cells;
        [SerializeField] MeshRenderer card;
        [SerializeField] HintPath hintPath;
        [SerializeField] SpriteRenderer impact;
        [SerializeField] Confetti confetti;

        readonly List<ArrowView> arrows = new List<ArrowView>();
        MaterialPropertyBlock cardProperties;
        GameSession session;
        int shownHint = GameSession.NoArrow;
        float frost;
        float ripple;

        /// <summary>True while the arrows of a new level are still growing in.</summary>
        public bool IsAppearing { get; private set; }

        /// <summary>Size of the card in world units.</summary>
        public Vector2 CardSize => new Vector2(session.Level.Width, session.Level.Height) + Vector2.one * (2f * CardMargin);

        public void Show(GameSession newSession)
        {
            StopAllCoroutines();
            foreach (ArrowView arrow in arrows)
                if (arrow != null)
                    Destroy(arrow.gameObject);
            arrows.Clear();
            hintPath.Hide();
            impact.enabled = false;
            shownHint = GameSession.NoArrow;
            session = newSession;
            frost = 0f;
            ripple = -1f;

            Level level = session.Level;
            cells.localPosition = new Vector3((1 - level.Width) / 2f, (1 - level.Height) / 2f);
            DrawCard();
            Vector3 cardScale = CardSize + Vector2.one * (2f * ShadowMargin);
            Tween.Run(this, AppearSeconds, t => card.transform.localScale = cardScale * Mathf.LerpUnclamped(0.92f, 1f, Tween.Pop(t)));

            foreach (Arrow arrow in level.Arrows)
            {
                ArrowView view = null;
                if (session.Board.IsPresent(arrow.Id))
                {
                    view = Instantiate(arrowPrefab, cells);
                    view.Init(arrow);
                    float along = (arrow.Head.X + arrow.Head.Y) / (float)(level.Width + level.Height);
                    view.Appear(along * AppearSpread, AppearSeconds);
                }
                arrows.Add(view);
            }
            IsAppearing = true;
            Tween.Run(this, AppearSpread + AppearSeconds, _ => { }, () => IsAppearing = false);
        }

        /// <summary>The closest arrow whose body is within the radius, or <see cref="GameSession.NoArrow"/>.</summary>
        public int PickArrow(Vector2 world, float radius)
        {
            Vector2 point = cells.InverseTransformPoint(world);
            int closest = GameSession.NoArrow;
            foreach (Arrow arrow in session.Level.Arrows)
            {
                if (!session.Board.IsPresent(arrow.Id))
                    continue;
                float distance = DistanceTo(arrow, point);
                if (distance > radius)
                    continue;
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
            foreach (Cell cell in session.Level.Arrows[arrowId].Cells)
            {
                min = Vector2.Min(min, WorldOf(cell));
                max = Vector2.Max(max, WorldOf(cell));
            }
            return Rect.MinMaxRect(min.x - 0.5f, min.y - 0.5f, max.x + 0.5f, max.y + 0.5f);
        }

        /// <summary>Slides a released arrow out of the visible world rectangle.</summary>
        public void Release(int arrowId, Rect visible)
        {
            Arrow arrow = session.Level.Arrows[arrowId];
            arrows[arrowId].Leave(DistanceToEdge(WorldOf(arrow.Head), arrow.Exit, visible) + 1f);
        }

        public void Bounce(int arrowId, Blocker blocker)
        {
            // Stops where the tip meets the side of the blocking body.
            float reach = blocker.FreeCells + 1f - ArrowMesh.HeadTip - ArrowMesh.HalfWidth;
            arrows[arrowId].Bounce(reach, () => FlashAt(blocker.Cell));
        }

        public void Celebrate(float viewHeight)
        {
            confetti.Burst(transform.position, viewHeight);
            float reach = CardSize.magnitude / 2f + 3f;
            Tween.Run(this, 0.9f, t =>
            {
                ripple = t < 1f ? reach * t : -1f;
                DrawCard();
            });
        }

        void Update()
        {
            if (session == null)
                return;

            int hint = IsAppearing ? GameSession.NoArrow : session.HintedArrow;
            if (hint != shownHint)
                ShowHint(hint);

            float target = session.IsFrozen && !session.IsOver ? 1f : 0f;
            if (frost != target)
            {
                frost = Mathf.MoveTowards(frost, target, FrostPerSecond * Time.deltaTime);
                DrawCard();
            }
        }

        void ShowHint(int arrowId)
        {
            if (shownHint != GameSession.NoArrow && session.Board.IsPresent(shownHint))
                arrows[shownHint].SetHinted(false);
            shownHint = arrowId;
            if (arrowId == GameSession.NoArrow)
            {
                hintPath.Hide();
                return;
            }
            arrows[arrowId].SetHinted(true);
            Arrow arrow = session.Level.Arrows[arrowId];
            hintPath.Show(arrow, DistanceToEdge(WorldOf(arrow.Head), arrow.Exit, new Rect(-CardSize / 2f, CardSize)) + 0.9f);
        }

        void FlashAt(Cell cell)
        {
            impact.transform.position = WorldOf(cell);
            impact.enabled = true;
            Tween.Run(this, 0.35f, t =>
            {
                impact.transform.localScale = Vector3.one * Mathf.Lerp(0.7f, 1.7f, Tween.EaseOut(t));
                impact.color = new Color(1f, 1f, 1f, 1f - t * t);
            }, () => impact.enabled = false);
        }

        void DrawCard()
        {
            cardProperties ??= new MaterialPropertyBlock();
            Vector2 half = CardSize / 2f;
            cardProperties.SetVector(SizeId, new Vector4(session.Level.Width, session.Level.Height, half.x, half.y));
            cardProperties.SetFloat(FrostId, frost);
            cardProperties.SetFloat(RippleId, ripple);
            card.SetPropertyBlock(cardProperties);
        }

        Vector2 WorldOf(Cell cell) => cells.TransformPoint(new Vector3(cell.X, cell.Y));

        static float DistanceToEdge(Vector2 from, Direction direction, Rect area)
        {
            switch (direction)
            {
                case Direction.Up: return area.yMax - from.y;
                case Direction.Right: return area.xMax - from.x;
                case Direction.Down: return from.y - area.yMin;
                default: return from.x - area.xMin;
            }
        }

        static float DistanceTo(Arrow arrow, Vector2 point)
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
