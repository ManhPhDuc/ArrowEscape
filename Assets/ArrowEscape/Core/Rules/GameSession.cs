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

        public Level Level => throw new NotImplementedException();
        public Board Board => throw new NotImplementedException();
        public SessionStatus Status => throw new NotImplementedException();
        public int Hearts => throw new NotImplementedException();
        public int HintsLeft => throw new NotImplementedException();
        public int FreezesLeft => throw new NotImplementedException();
        public int TimeLeftMs => throw new NotImplementedException();
        public int FreezeLeftMs => throw new NotImplementedException();
        public bool IsFrozen => FreezeLeftMs > 0;
        /// <summary>The hinted arrow still on the board, or <see cref="NoArrow"/>.</summary>
        public int HintedArrow => throw new NotImplementedException();
        public bool IsOver => Status != SessionStatus.Playing && Status != SessionStatus.Paused;

        public GameSession(Level level) => throw new NotImplementedException();

        public bool IsRecoiling(int arrowId) => throw new NotImplementedException();

        public TapResult Tap(int arrowId) => throw new NotImplementedException();

        /// <summary>Returns the active hint for free, otherwise spends one on the next solver step.</summary>
        public HintResult RequestHint() => throw new NotImplementedException();

        /// <summary>Stops the clock for <see cref="GameRules.FreezeMs"/>. False if none is left, one is running, or not playing.</summary>
        public bool TryFreeze() => throw new NotImplementedException();

        /// <summary>Advances time. Freeze is consumed first and the rest of the interval runs the clock.</summary>
        public void Tick(int elapsedMs) => throw new NotImplementedException();

        public void Pause() => throw new NotImplementedException();
        public void Resume() => throw new NotImplementedException();

        /// <summary>Captures an attempt in progress. Throws if the session is over.</summary>
        public SessionSnapshot Capture() => throw new NotImplementedException();

        /// <summary>
        /// Rebuilds an attempt, in the Playing state. Returns false, with a reason, if the snapshot belongs to
        /// different level data, has values out of range, or lists released arrows that could not all have left.
        /// </summary>
        public static bool TryRestore(Level level, SessionSnapshot snapshot, out GameSession session, out string problem) =>
            throw new NotImplementedException();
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
