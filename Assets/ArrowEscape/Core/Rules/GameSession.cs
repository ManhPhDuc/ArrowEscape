using System;
using System.Collections.Generic;

namespace ArrowEscape.Core
{
    public static class GameRules
    {
        public const int Hearts = 3;
        public const int Hints = 2;
        public const int Freezes = 1;
        public const int FreezeMs = 10000;
        /// <summary>How long a blocked arrow bounces. Taps on it during this time cost nothing.</summary>
        public const int RecoilMs = 450;
    }

    public enum SessionStatus
    {
        Playing,
        Paused,
        Won,
        OutOfHearts,
        OutOfTime
    }

    public enum TapOutcome
    {
        /// <summary>Not playing, arrow already gone, or arrow still bouncing back. Nothing changed.</summary>
        Ignored,
        Released,
        Blocked
    }

    public readonly struct TapResult
    {
        public readonly TapOutcome Outcome;
        /// <summary>Only meaningful when <see cref="Outcome"/> is Blocked.</summary>
        public readonly Blocker Blocker;

        public TapResult(TapOutcome outcome, Blocker blocker = default)
        {
            Outcome = outcome;
            Blocker = blocker;
        }
    }

    public enum HintOutcome
    {
        /// <summary>Not playing, or no hint left and none active.</summary>
        Unavailable,
        /// <summary>A hint was spent on ArrowId.</summary>
        Spent,
        /// <summary>ArrowId was already hinted and is still on the board. No hint was spent.</summary>
        Repeated
    }

    public readonly struct HintResult
    {
        public readonly HintOutcome Outcome;
        public readonly int ArrowId;

        public HintResult(HintOutcome outcome, int arrowId)
        {
            Outcome = outcome;
            ArrowId = arrowId;
        }
    }

    /// <summary>
    /// One attempt at a level. Owns hearts, clock, freeze and hints. Time only moves through <see cref="Tick"/>,
    /// in whole milliseconds, so a session is deterministic and can be tested without a real clock.
    /// </summary>
    public sealed class GameSession
    {
        public const int NoArrow = -1;

        private readonly int[] _recoilLeftMs;
        private int _hintedArrow = NoArrow;

        public Level Level => Board.Level;
        public Board Board { get; }
        public SessionStatus Status { get; private set; }
        public int Hearts { get; private set; }
        public int HintsLeft { get; private set; }
        public int FreezesLeft { get; private set; }
        public int TimeLeftMs { get; private set; }
        public int FreezeLeftMs { get; private set; }
        public bool IsFrozen => FreezeLeftMs > 0;
        /// <summary>The hinted arrow still on the board, or <see cref="NoArrow"/>.</summary>
        public int HintedArrow => _hintedArrow != NoArrow && Board.IsPresent(_hintedArrow) ? _hintedArrow : NoArrow;
        public bool IsOver => Status != SessionStatus.Playing && Status != SessionStatus.Paused;

        public GameSession(Level level)
        {
            Board = new Board(level);
            _recoilLeftMs = new int[level.Arrows.Count];
            Hearts = GameRules.Hearts;
            HintsLeft = GameRules.Hints;
            FreezesLeft = GameRules.Freezes;
            TimeLeftMs = level.TimeLimitSeconds * 1000;
        }

        public bool IsRecoiling(int arrowId) => _recoilLeftMs[arrowId] > 0;

        public TapResult Tap(int arrowId)
        {
            if (Status != SessionStatus.Playing || !Board.IsPresent(arrowId) || IsRecoiling(arrowId))
            {
                return new TapResult(TapOutcome.Ignored);
            }
            if (Board.TryFindBlocker(arrowId, out Blocker blocker))
            {
                _recoilLeftMs[arrowId] = GameRules.RecoilMs;
                Hearts--;
                if (Hearts == 0)
                {
                    Status = SessionStatus.OutOfHearts;
                }
                return new TapResult(TapOutcome.Blocked, blocker);
            }
            Board.Release(arrowId);
            if (Board.RemainingCount == 0)
            {
                Status = SessionStatus.Won;
            }
            return new TapResult(TapOutcome.Released);
        }

        /// <summary>Returns the active hint for free, otherwise spends one on the next solver step.</summary>
        public HintResult RequestHint()
        {
            if (Status != SessionStatus.Playing)
            {
                return new HintResult(HintOutcome.Unavailable, NoArrow);
            }
            // A free arrow stays free, so a hint never goes stale while its arrow is on the board.
            if (HintedArrow != NoArrow)
            {
                return new HintResult(HintOutcome.Repeated, HintedArrow);
            }
            Solution solution = LevelSolver.Solve(Board);
            if (HintsLeft == 0 || solution.Steps.Count == 0)
            {
                return new HintResult(HintOutcome.Unavailable, NoArrow);
            }
            HintsLeft--;
            _hintedArrow = solution.Steps[0];
            return new HintResult(HintOutcome.Spent, _hintedArrow);
        }

        /// <summary>Stops the clock for <see cref="GameRules.FreezeMs"/>. False if none is left, one is running, or not playing.</summary>
        public bool TryFreeze()
        {
            if (Status != SessionStatus.Playing || FreezesLeft == 0 || IsFrozen)
            {
                return false;
            }
            FreezesLeft--;
            FreezeLeftMs = GameRules.FreezeMs;
            return true;
        }

        /// <summary>Advances time. Freeze is consumed first and the rest of the interval runs the clock.</summary>
        public void Tick(int elapsedMs)
        {
            if (elapsedMs < 0)
            {
                throw new ArgumentOutOfRangeException(nameof(elapsedMs));
            }
            if (Status != SessionStatus.Playing)
            {
                return;
            }
            for (int i = 0; i < _recoilLeftMs.Length; i++)
            {
                _recoilLeftMs[i] = Math.Max(0, _recoilLeftMs[i] - elapsedMs);
            }
            int frozen = Math.Min(FreezeLeftMs, elapsedMs);
            FreezeLeftMs -= frozen;
            TimeLeftMs = Math.Max(0, TimeLeftMs - (elapsedMs - frozen));
            if (TimeLeftMs == 0)
            {
                Status = SessionStatus.OutOfTime;
            }
        }

        public void Pause()
        {
            if (Status == SessionStatus.Playing)
            {
                Status = SessionStatus.Paused;
            }
        }

        public void Resume()
        {
            if (Status == SessionStatus.Paused)
            {
                Status = SessionStatus.Playing;
            }
        }

        /// <summary>
        /// Captures an attempt in progress. Throws if the session is over. Bounces are left out: a restored board is
        /// drawn at rest, so every arrow can be tapped at once.
        /// </summary>
        public SessionSnapshot Capture()
        {
            if (IsOver)
            {
                throw new InvalidOperationException("A finished attempt cannot be saved.");
            }
            var snapshot = new SessionSnapshot
            {
                LevelId = Level.Id,
                LevelHash = LevelJson.Hash(Level),
                Hearts = Hearts,
                TimeLeftMs = TimeLeftMs,
                FreezeLeftMs = FreezeLeftMs,
                HintsLeft = HintsLeft,
                FreezesLeft = FreezesLeft,
                HintedArrow = HintedArrow
            };
            for (int arrowId = 0; arrowId < Level.Arrows.Count; arrowId++)
            {
                if (!Board.IsPresent(arrowId))
                {
                    snapshot.ReleasedArrows.Add(arrowId);
                }
            }
            return snapshot;
        }

        /// <summary>
        /// Rebuilds an attempt, in the Playing state. Returns false, with a reason, if the snapshot belongs to
        /// different level data, has values out of range, or lists released arrows that could not all have left.
        /// </summary>
        public static bool TryRestore(Level level, SessionSnapshot snapshot, out GameSession session, out string problem)
        {
            session = null;
            problem = FindProblem(level, snapshot);
            if (problem != null)
            {
                return false;
            }
            var restored = new GameSession(level)
            {
                Hearts = snapshot.Hearts,
                TimeLeftMs = snapshot.TimeLeftMs,
                FreezeLeftMs = snapshot.FreezeLeftMs,
                HintsLeft = snapshot.HintsLeft,
                FreezesLeft = snapshot.FreezesLeft,
                _hintedArrow = snapshot.HintedArrow
            };
            if (!TryReleaseAll(restored.Board, snapshot.ReleasedArrows))
            {
                problem = "The released arrows could not all have left the board.";
                return false;
            }
            if (restored.Board.RemainingCount == 0)
            {
                problem = "The attempt is already won.";
                return false;
            }
            if (snapshot.HintedArrow != NoArrow && !restored.Board.CanExit(snapshot.HintedArrow))
            {
                problem = "The hinted arrow is not free.";
                return false;
            }
            session = restored;
            return true;
        }

        private static string FindProblem(Level level, SessionSnapshot snapshot)
        {
            if (snapshot.LevelId != level.Id || snapshot.LevelHash != LevelJson.Hash(level))
            {
                return "The save belongs to different level data.";
            }
            bool inRange = IsWithin(snapshot.Hearts, 1, GameRules.Hearts)
                           && IsWithin(snapshot.TimeLeftMs, 1, level.TimeLimitSeconds * 1000)
                           && IsWithin(snapshot.FreezeLeftMs, 0, GameRules.FreezeMs)
                           && IsWithin(snapshot.HintsLeft, 0, GameRules.Hints)
                           && IsWithin(snapshot.FreezesLeft, 0, GameRules.Freezes)
                           && IsWithin(snapshot.HintedArrow, NoArrow, level.Arrows.Count - 1);
            if (!inRange)
            {
                return "A saved value is out of range.";
            }
            if ((snapshot.FreezeLeftMs > 0 && snapshot.FreezesLeft == GameRules.Freezes)
                || (snapshot.HintedArrow != NoArrow && snapshot.HintsLeft == GameRules.Hints))
            {
                return "A freeze or hint is active but was never spent.";
            }
            foreach (int arrowId in snapshot.ReleasedArrows)
            {
                if (!IsWithin(arrowId, 0, level.Arrows.Count - 1))
                {
                    return "The save names an arrow that does not exist.";
                }
            }
            return null;
        }

        /// <summary>The save does not keep the order of release, so this looks for any order that works.</summary>
        private static bool TryReleaseAll(Board board, List<int> arrowIds)
        {
            var waiting = new List<int>(arrowIds);
            while (waiting.Count > 0)
            {
                int before = waiting.Count;
                waiting.RemoveAll(arrowId =>
                {
                    if (!board.CanExit(arrowId))
                    {
                        return false;
                    }
                    board.Release(arrowId);
                    return true;
                });
                if (waiting.Count == before)
                {
                    return false;
                }
            }
            return true;
        }

        private static bool IsWithin(int value, int min, int max) => value >= min && value <= max;
    }

    /// <summary>Plain data for one attempt in progress.</summary>
    public sealed class SessionSnapshot
    {
        public string LevelId = "";
        /// <summary>SHA-256 of the level's JSON, so a save never loads onto an edited level.</summary>
        public string LevelHash = "";
        public List<int> ReleasedArrows = new List<int>();
        public int Hearts;
        public int TimeLeftMs;
        public int FreezeLeftMs;
        public int HintsLeft;
        public int FreezesLeft;
        public int HintedArrow = GameSession.NoArrow;
    }
}
