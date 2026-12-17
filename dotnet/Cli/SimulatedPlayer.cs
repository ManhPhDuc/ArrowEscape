using ArrowEscape.Core;

namespace ArrowEscape.Cli
{
    /// <summary>
    /// Plays a level the way a person reads the board, and makes mistakes. It knows only what is on screen: it looks
    /// at an arrow, follows its exit path by eye and taps if the path seems clear. It may overlook an obstacle, more
    /// often when the obstacle is far away. It never reads the difficulty score, the waves or the solution, and it
    /// uses no hints and no freeze.
    /// </summary>
    internal sealed class SimulatedPlayer
    {
        public const int FindArrowMs = 400;
        public const int ScanCellMs = 60;
        public const int TapMs = 250;
        public const int OverlookBasePermille = 30;
        public const int OverlookPerCellPermille = 15;
        /// <summary>Chance to look next at the obstacle just seen. Otherwise any arrow left on the board.</summary>
        public const int FollowObstaclePercent = 60;

        private readonly Prng _random;
        private readonly GameSession _session;
        private readonly int[] _left;
        private int _leftCount;

        private SimulatedPlayer(Level level, uint seed, int game)
        {
            _random = new Prng(seed, (ulong)game);
            _session = new GameSession(level);
            _leftCount = level.Arrows.Count;
            _left = new int[_leftCount];
            for (int i = 0; i < _leftCount; i++)
            {
                _left[i] = i;
            }
        }

        public static SessionStatus Play(Level level, uint seed, int game) =>
            new SimulatedPlayer(level, seed, game).PlayToEnd();

        private SessionStatus PlayToEnd()
        {
            int arrow = AnyArrow();
            while (!_session.IsOver)
            {
                bool blocked = _session.Board.TryFindBlocker(arrow, out Blocker blocker);
                int cellsScanned = blocked ? blocker.FreeCells + 1 : CellsToEdge(arrow);
                _session.Tick(FindArrowMs + cellsScanned * ScanCellMs);

                int overlookChance = OverlookBasePermille + OverlookPerCellPermille * (cellsScanned - 1);
                if (blocked && _random.Below(1000) >= overlookChance)
                {
                    arrow = _random.Percent(FollowObstaclePercent) ? blocker.ArrowId : AnyArrow();
                    continue;
                }

                _session.Tick(TapMs);
                TapResult tap = _session.Tap(arrow);
                if (tap.Outcome == TapOutcome.Released)
                {
                    Forget(arrow);
                }
                else if (tap.Outcome == TapOutcome.Blocked)
                {
                    _session.Tick(GameRules.RecoilMs);
                }
                if (_leftCount > 0)
                {
                    arrow = AnyArrow();
                }
            }
            return _session.Status;
        }

        private int AnyArrow() => _left[_random.Below(_leftCount)];

        private void Forget(int arrow)
        {
            int index = System.Array.IndexOf(_left, arrow, 0, _leftCount);
            _left[index] = _left[--_leftCount];
        }

        private int CellsToEdge(int arrow)
        {
            Arrow shape = _session.Level.Arrows[arrow];
            int cells = 0;
            for (Cell cell = shape.Head.Step(shape.Exit); _session.Level.Contains(cell); cell = cell.Step(shape.Exit))
            {
                cells++;
            }
            return cells;
        }
    }
}
