using System;
using System.Collections.Generic;
using ArrowEscape.Core;
using NUnit.Framework;

namespace ArrowEscape.Tests
{
    public class GameSessionTests
    {
        private GameSession _session;

        [SetUp]
        public void StartChain()
        {
            _session = new GameSession(Boards.Chain());
        }

        [Test]
        public void A_clear_arrow_is_released_once()
        {
            Assert.That(_session.Tap(2).Outcome, Is.EqualTo(TapOutcome.Released));
            Assert.That(_session.Tap(2).Outcome, Is.EqualTo(TapOutcome.Ignored));
            Assert.That(_session.Hearts, Is.EqualTo(3));
        }

        [Test]
        public void Releasing_the_last_arrow_wins()
        {
            _session.Tap(2);
            _session.Tap(1);
            Assert.That(_session.Status, Is.EqualTo(SessionStatus.Playing));
            _session.Tap(0);
            Assert.That(_session.Status, Is.EqualTo(SessionStatus.Won));
            _session.Tick(60000);
            Assert.That(_session.Status, Is.EqualTo(SessionStatus.Won));
        }

        [Test]
        public void A_blocked_tap_costs_a_heart_and_names_the_blocker()
        {
            TapResult tap = _session.Tap(0);
            Assert.That(tap.Outcome, Is.EqualTo(TapOutcome.Blocked));
            Assert.That(tap.Blocker.ArrowId, Is.EqualTo(1));
            Assert.That(_session.Hearts, Is.EqualTo(2));
            Assert.That(_session.Board.IsPresent(0), Is.True);
        }

        [Test]
        public void Tapping_an_arrow_that_is_still_bouncing_is_free()
        {
            _session.Tap(0);
            _session.Tick(GameRules.RecoilMs - 1);
            Assert.That(_session.Tap(0).Outcome, Is.EqualTo(TapOutcome.Ignored));
            Assert.That(_session.Tap(1).Outcome, Is.EqualTo(TapOutcome.Blocked), "Only the bouncing arrow is exempt.");
            _session.Tick(1);
            Assert.That(_session.Tap(0).Outcome, Is.EqualTo(TapOutcome.Blocked));
            Assert.That(_session.Status, Is.EqualTo(SessionStatus.OutOfHearts));
        }

        [Test]
        public void The_bounce_ends_while_the_clock_is_frozen()
        {
            _session.TryFreeze();
            _session.Tap(0);
            _session.Tick(GameRules.RecoilMs);
            Assert.That(_session.IsRecoiling(0), Is.False);
        }

        [Test]
        public void Nothing_works_after_a_loss()
        {
            for (int i = 0; i < 3; i++)
            {
                _session.Tap(0);
                _session.Tick(GameRules.RecoilMs);
            }
            int time = _session.TimeLeftMs;
            _session.Tick(1000);
            _session.Pause();
            Assert.That(_session.Tap(2).Outcome, Is.EqualTo(TapOutcome.Ignored));
            Assert.That(_session.RequestHint().Outcome, Is.EqualTo(HintOutcome.Unavailable));
            Assert.That(_session.TryFreeze(), Is.False);
            Assert.That(_session.TimeLeftMs, Is.EqualTo(time));
            Assert.That(_session.Status, Is.EqualTo(SessionStatus.OutOfHearts));
        }

        [Test]
        public void The_clock_runs_out()
        {
            _session.Tick(29999);
            Assert.That(_session.Status, Is.EqualTo(SessionStatus.Playing));
            _session.Tick(5000);
            Assert.That(_session.Status, Is.EqualTo(SessionStatus.OutOfTime));
            Assert.That(_session.TimeLeftMs, Is.Zero);
        }

        [Test]
        public void Freeze_holds_the_clock_for_ten_seconds_once()
        {
            Assert.That(_session.TryFreeze(), Is.True);
            Assert.That(_session.TryFreeze(), Is.False);
            _session.Tick(9000);
            Assert.That(_session.TimeLeftMs, Is.EqualTo(30000));
            _session.Tick(1500);
            Assert.That(_session.IsFrozen, Is.False);
            Assert.That(_session.TimeLeftMs, Is.EqualTo(29500), "The part of the tick after the freeze runs the clock.");
            Assert.That(_session.TryFreeze(), Is.False);
        }

        [Test]
        public void Pause_stops_everything_until_resume()
        {
            _session.TryFreeze();
            _session.Tap(0);
            _session.Pause();
            _session.Tick(60000);
            Assert.That(_session.FreezeLeftMs, Is.EqualTo(GameRules.FreezeMs));
            Assert.That(_session.IsRecoiling(0), Is.True);
            Assert.That(_session.Tap(2).Outcome, Is.EqualTo(TapOutcome.Ignored));
            Assert.That(_session.RequestHint().Outcome, Is.EqualTo(HintOutcome.Unavailable));
            _session.Resume();
            Assert.That(_session.Tap(2).Outcome, Is.EqualTo(TapOutcome.Released));
        }

        [Test]
        public void Asking_again_for_the_same_hint_is_free_even_with_none_left()
        {
            AssertHint(HintOutcome.Spent, 2, hintsLeft: 1);
            AssertHint(HintOutcome.Repeated, 2, hintsLeft: 1);
            _session.Tap(2);
            Assert.That(_session.HintedArrow, Is.EqualTo(GameSession.NoArrow));
            AssertHint(HintOutcome.Spent, 1, hintsLeft: 0);
            AssertHint(HintOutcome.Repeated, 1, hintsLeft: 0);
            _session.Tap(1);
            AssertHint(HintOutcome.Unavailable, GameSession.NoArrow, hintsLeft: 0);
        }

        [Test]
        public void A_saved_attempt_comes_back_as_it_was()
        {
            _session.Tap(2);
            _session.Tap(0);
            _session.Tick(1234);
            _session.RequestHint();
            _session.TryFreeze();
            _session.Tick(400);

            var save = new SaveData { CurrentLevel = 3, Session = _session.Capture() };
            Assert.That(SaveJson.TryRead(SaveJson.Write(save), out SaveData read), Is.True);
            Assert.That(read.CurrentLevel, Is.EqualTo(3));
            Assert.That(GameSession.TryRestore(Boards.Chain(), read.Session, out GameSession restored, out _), Is.True);

            Assert.That(restored.Status, Is.EqualTo(SessionStatus.Playing));
            Assert.That(restored.Board.IsPresent(2), Is.False);
            Assert.That(restored.Board.RemainingCount, Is.EqualTo(2));
            Assert.That(restored.Hearts, Is.EqualTo(2));
            Assert.That(restored.TimeLeftMs, Is.EqualTo(30000 - 1234));
            Assert.That(restored.FreezeLeftMs, Is.EqualTo(GameRules.FreezeMs - 400));
            Assert.That(restored.FreezesLeft, Is.Zero);
            Assert.That(restored.HintsLeft, Is.EqualTo(1));
            Assert.That(restored.HintedArrow, Is.EqualTo(1));
            Assert.That(restored.RequestHint().Outcome, Is.EqualTo(HintOutcome.Repeated));
        }

        [Test]
        public void A_restored_arrow_is_at_rest_and_can_be_tapped_at_once()
        {
            _session.Tap(0);
            Assert.That(GameSession.TryRestore(Boards.Chain(), _session.Capture(), out GameSession restored, out _), Is.True);
            Assert.That(restored.IsRecoiling(0), Is.False);
            Assert.That(restored.Tap(0).Outcome, Is.EqualTo(TapOutcome.Blocked));
        }

        private static readonly (string Name, Action<SessionSnapshot> Damage)[] BadSnapshots =
        {
            ("other level", s => s.LevelId = "other"),
            ("edited level", s => s.LevelHash = "0"),
            ("no hearts", s => s.Hearts = 0),
            ("extra hearts", s => s.Hearts = 4),
            ("no time", s => s.TimeLeftMs = 0),
            ("extra time", s => s.TimeLeftMs = 30001),
            ("long freeze", s => s.FreezeLeftMs = 10001),
            ("extra hints", s => s.HintsLeft = 3),
            ("extra freezes", s => s.FreezesLeft = 2),
            ("freeze running but unspent", s => s.FreezeLeftMs = 5000),
            ("hint active but unspent", s => s.HintedArrow = 2),
            ("unknown hinted arrow", s => (s.HintedArrow, s.HintsLeft) = (3, 1)),
            ("blocked hinted arrow", s => (s.HintedArrow, s.HintsLeft) = (0, 1)),
            ("unknown released arrow", s => s.ReleasedArrows.Add(3)),
            ("negative released arrow", s => s.ReleasedArrows.Add(-1)),
            ("released twice", s => s.ReleasedArrows.AddRange(new[] { 2, 2 })),
            ("released through a blocker", s => s.ReleasedArrows.Add(0)),
            ("already won", s => s.ReleasedArrows.AddRange(new[] { 0, 1, 2 }))
        };

        private static IEnumerable<TestCaseData> BadSnapshotCases()
        {
            foreach ((string name, Action<SessionSnapshot> damage) in BadSnapshots)
            {
                yield return new TestCaseData(damage).SetArgDisplayNames(name);
            }
        }

        [TestCaseSource(nameof(BadSnapshotCases))]
        public void A_damaged_snapshot_is_refused(Action<SessionSnapshot> damage)
        {
            SessionSnapshot snapshot = _session.Capture();
            Assert.That(GameSession.TryRestore(Boards.Chain(), snapshot, out _, out _), Is.True);
            damage(snapshot);
            Assert.That(GameSession.TryRestore(Boards.Chain(), snapshot, out GameSession restored, out string problem), Is.False);
            Assert.That(restored, Is.Null);
            Assert.That(problem, Is.Not.Empty);
        }

        [TestCase(null)]
        [TestCase("")]
        [TestCase("{\"format\":1")]
        [TestCase("{\"format\":2,\"currentLevel\":0,\"session\":null}")]
        [TestCase("{\"format\":1,\"currentLevel\":-1,\"session\":null}")]
        [TestCase("{\"format\":1,\"currentLevel\":0,\"session\":{}}")]
        [TestCase("{\"format\":1,\"currentLevel\":0,\"session\":7}")]
        public void A_broken_save_is_refused_without_an_exception(string json)
        {
            Assert.That(SaveJson.TryRead(json, out SaveData data), Is.False);
            Assert.That(data, Is.Null);
        }

        private void AssertHint(HintOutcome outcome, int arrowId, int hintsLeft)
        {
            HintResult hint = _session.RequestHint();
            Assert.That(hint.Outcome, Is.EqualTo(outcome));
            Assert.That(hint.ArrowId, Is.EqualTo(arrowId));
            Assert.That(_session.HintsLeft, Is.EqualTo(hintsLeft));
        }
    }
}
