using System;
using System.Linq;
using ArrowEscape.Core;
using NUnit.Framework;

namespace ArrowEscape.Tests
{
    public class SolverTests
    {
        [Test]
        public void Blocker_is_the_first_arrow_in_the_way()
        {
            var board = new Board(Boards.Chain());
            Assert.That(board.TryFindBlocker(0, out Blocker blocker), Is.True);
            Assert.That(blocker.ArrowId, Is.EqualTo(1));
            Assert.That(blocker.Cell, Is.EqualTo(new Cell(3, 0)));
            Assert.That(blocker.FreeCells, Is.EqualTo(1));
            Assert.That(board.TryFindBlocker(2, out _), Is.False);
        }

        [Test]
        public void A_blocked_arrow_cannot_be_released()
        {
            var board = new Board(Boards.Chain());
            Assert.That(() => board.Release(0), Throws.TypeOf<InvalidOperationException>());
            board.Release(2);
            Assert.That(() => board.Release(2), Throws.TypeOf<InvalidOperationException>());
            Assert.That(board.ArrowAt(new Cell(6, 0)), Is.EqualTo(Board.Empty));
            Assert.That(board.RemainingCount, Is.EqualTo(2));
        }

        [Test]
        public void Waves_follow_the_blocking_chain()
        {
            Solution solution = LevelSolver.Solve(Boards.Chain());
            Assert.That(solution.IsSolvable, Is.True);
            Assert.That(solution.Steps, Is.EqualTo(new[] { 2, 1, 0 }));
            Assert.That(solution.Waves.Select(w => w.Count), Is.EqualTo(new[] { 1, 1, 1 }));
        }

        [Test]
        public void Two_arrows_facing_each_other_are_reported_as_stuck()
        {
            Solution solution = LevelSolver.Solve(Boards.Deadlock());
            Assert.That(solution.IsSolvable, Is.False);
            Assert.That(solution.Stuck, Is.EqualTo(new[] { 0, 1 }));
            Assert.That(solution.Steps, Is.EqualTo(new[] { 2 }));
        }

        [Test]
        public void A_ring_of_four_arrows_is_stuck()
        {
            Level ring = Boards.Make(4, 4, "right 1,0 0,0", "up 3,1 3,0", "left 2,3 3,3", "down 0,2 0,3");
            Assert.That(LevelSolver.Solve(ring).Stuck, Has.Count.EqualTo(4));
        }

        [Test]
        public void Solving_leaves_the_board_alone()
        {
            var board = new Board(Boards.Chain());
            LevelSolver.Solve(board);
            Assert.That(board.RemainingCount, Is.EqualTo(3));
        }

        [TestCase("is Blocked", 0)]
        [TestCase("is Ignored", 2, 2)]
        [TestCase("2 arrows are left", 2)]
        [TestCase("does not exist", 9)]
        public void Replay_explains_why_steps_do_not_win(string reason, params int[] steps)
        {
            Assert.That(SolutionReplay.Wins(Boards.Chain(), steps, out string problem), Is.False);
            Assert.That(problem, Does.Contain(reason));
        }

        /// <summary>The claim behind the greedy solver, checked by releasing arrows in many random orders.</summary>
        [Test]
        public void Releasing_arrows_never_blocks_a_free_one_and_any_order_wins()
        {
            foreach (GeneratorConfig config in Boards.RandomConfigs(40))
            {
                Level level = LevelGenerator.GenerateUnfiltered(config).Level;
                var board = new Board(level);
                var random = new Prng(config.Seed, 99);
                while (board.RemainingCount > 0)
                {
                    int[] free = level.Arrows.Select(a => a.Id).Where(board.CanExit).ToArray();
                    Assert.That(free, Is.Not.Empty, "A solvable level reached a dead end.");
                    int released = free[random.Below(free.Length)];
                    board.Release(released);
                    Assert.That(free.Where(id => id != released).All(board.CanExit), Is.True);
                }
            }
        }
    }
}
