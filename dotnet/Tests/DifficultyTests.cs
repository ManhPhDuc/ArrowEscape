using System;
using ArrowEscape.Cli;
using ArrowEscape.Core;
using NUnit.Framework;

namespace ArrowEscape.Tests
{
    public class DifficultyTests
    {
        /// <summary>
        /// Three waves of one arrow with 3, 2 and 1 left: openness (333 + 500 + 1000) / 3 = 611, depth 3/16 = 187,
        /// count 3/60 = 50, no bends. Score (35*187 + 35*389 + 20*50) / 1000 = 21. Time 30 s / 3 = 10 s per step.
        /// </summary>
        [Test]
        public void The_chain_scores_what_the_formula_says()
        {
            DifficultyReport report = DifficultyAnalyzer.Analyze(Boards.Chain());
            Assert.That(report.Depth, Is.EqualTo(3));
            Assert.That(report.OpennessPermille, Is.EqualTo(611));
            Assert.That(report.BendPermille, Is.Zero);
            Assert.That(report.StructuralScore, Is.EqualTo(21));
            Assert.That(report.MsPerStep, Is.EqualTo(10000));
            Assert.That(report.TimePressure, Is.Zero);
        }

        [Test]
        public void Bend_counts_corners_over_inner_cells()
        {
            Level level = Boards.Make(5, 5, "up 0,3 0,2 1,2 2,2 2,1");
            Assert.That(DifficultyAnalyzer.Analyze(level).BendPermille, Is.EqualTo(666));
        }

        [TestCase(44, DifficultyLabel.Normal)]
        [TestCase(45, DifficultyLabel.Hard)]
        [TestCase(59, DifficultyLabel.Hard)]
        [TestCase(60, DifficultyLabel.SuperHard)]
        public void Labels_change_at_their_limits(int score, DifficultyLabel label)
        {
            Assert.That(DifficultyAnalyzer.LabelFor(score), Is.EqualTo(label));
        }

        [TestCase(3, 100)]
        [TestCase(10, 53)]
        [TestCase(18, 0)]
        public void The_clock_changes_time_pressure_and_nothing_else(int seconds, int pressure)
        {
            LevelDefinition definition = Boards.Define(8, 2, "right 1,0 0,0", "right 4,0 3,0", "right 6,0 5,0");
            definition.TimeLimitSeconds = seconds;
            DifficultyReport report = DifficultyAnalyzer.Analyze(Level.Create(definition));
            Assert.That(report.TimePressure, Is.EqualTo(pressure));
            Assert.That(report.StructuralScore, Is.EqualTo(21));
        }

        [Test]
        public void Renumbering_the_arrows_does_not_change_the_score()
        {
            Level level = LevelGenerator.Generate(GeneratorConfig.For(3, DifficultyLabel.Hard)).Level;
            var reversed = new LevelDefinition
            {
                Id = level.Id, Width = level.Width, Height = level.Height, TimeLimitSeconds = level.TimeLimitSeconds
            };
            for (int i = level.Arrows.Count - 1; i >= 0; i--)
            {
                var arrow = new ArrowDefinition { Exit = level.Arrows[i].Exit };
                arrow.Cells.AddRange(level.Arrows[i].Cells);
                reversed.Arrows.Add(arrow);
            }
            DifficultyReport a = DifficultyAnalyzer.Analyze(level);
            DifficultyReport b = DifficultyAnalyzer.Analyze(Level.Create(reversed));
            Assert.That((b.Depth, b.OpennessPermille, b.StructuralScore), Is.EqualTo((a.Depth, a.OpennessPermille, a.StructuralScore)));
        }

        [Test]
        public void An_unsolvable_level_has_no_difficulty()
        {
            Assert.That(() => DifficultyAnalyzer.Analyze(Boards.Deadlock()), Throws.ArgumentException);
        }

        [Test]
        public void Spearman_ranks_ties_by_their_average()
        {
            Assert.That(Statistics.Spearman(new double[] { 1, 2, 3, 4 }, new double[] { 10, 20, 30, 99 }), Is.EqualTo(1).Within(1e-9));
            Assert.That(Statistics.Spearman(new double[] { 1, 2, 3, 4 }, new double[] { 9, 8, 2, 1 }), Is.EqualTo(-1).Within(1e-9));
            Assert.That(Statistics.Spearman(new double[] { 1, 2, 2, 3 }, new double[] { 1, 2, 3, 4 }), Is.EqualTo(0.9486833).Within(1e-6));
        }
    }
}
