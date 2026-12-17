using System;
using System.IO;
using System.Linq;
using ArrowEscape.Cli;
using ArrowEscape.Core;
using NUnit.Framework;

namespace ArrowEscape.Tests
{
    public class GeneratorTests
    {
        private static readonly string Repository = FindRepository();

        [Test]
        public void Prng_matches_the_reference_output()
        {
            // First values of the published PCG32 demo, seed 42 and stream 54.
            var random = new Prng(42, 54);
            uint[] expected = { 0xa15c02b7, 0x7b47f409, 0xba1d3330, 0x83d2f293, 0xbfa4784b, 0xcbed606e };
            Assert.That(expected.Select(_ => random.NextUInt()), Is.EqualTo(expected));
        }

        [Test]
        public void The_same_config_gives_the_same_bytes_and_another_seed_does_not()
        {
            string first = Generate(77, DifficultyLabel.Hard);
            Assert.That(Generate(77, DifficultyLabel.Hard), Is.EqualTo(first));
            Assert.That(Generate(78, DifficultyLabel.Hard), Is.Not.EqualTo(first));
        }

        /// <summary>The Unity EditMode tests check the same file, which is what ties the two runtimes together.</summary>
        [Test]
        public void Levels_match_the_golden_hashes()
        {
            string[] lines = File.ReadAllLines(Path.Combine(Repository, "Assets/ArrowEscape/Tests/EditMode/golden-hashes.txt"));
            Assert.That(lines, Has.Length.GreaterThanOrEqualTo(12));
            foreach (string line in lines)
            {
                string[] parts = line.Split(' ');
                GeneratorConfig config = GeneratorConfig.For(uint.Parse(parts[0]), Enum.Parse<DifficultyLabel>(parts[1]));
                Assert.That(LevelJson.Hash(LevelGenerator.Generate(config).Level), Is.EqualTo(parts[2]), line);
            }
        }

        [Test]
        public void Every_difficulty_can_be_generated_from_many_seeds()
        {
            foreach (DifficultyLabel target in Enum.GetValues<DifficultyLabel>())
            {
                for (uint seed = 1; seed <= 40; seed++)
                {
                    GeneratedLevel generated = LevelGenerator.Generate(GeneratorConfig.For(seed, target));
                    Assert.That(generated.Difficulty.Label, Is.EqualTo(target));
                }
            }
        }

        [Test]
        public void Unfiltered_levels_are_legal_winnable_and_nearly_full()
        {
            foreach (GeneratorConfig config in Boards.RandomConfigs(300))
            {
                Level level = LevelGenerator.GenerateUnfiltered(config).Level;
                Assert.That(LevelJson.Write(LevelJson.Read(LevelJson.Write(level))), Is.EqualTo(LevelJson.Write(level)));
                Solution solution = LevelSolver.Solve(level);
                Assert.That(solution.Steps, Has.Count.EqualTo(level.Arrows.Count));
                Assert.That(SolutionReplay.Wins(level, solution.Steps, out string problem), Is.True, problem);
                int covered = level.Arrows.Sum(a => a.Length);
                Assert.That(covered, Is.GreaterThan(level.Width * level.Height * 7 / 10), "Seed " + config.Seed);
            }
        }

        [Test]
        public void An_impossible_target_fails_with_the_details()
        {
            var config = new GeneratorConfig
            {
                Seed = 9, Target = DifficultyLabel.SuperHard, Width = 4, Height = 4, MaxLength = 4, MaxAttempts = 25
            };
            GenerationFailedException error = Assert.Throws<GenerationFailedException>(() => LevelGenerator.Generate(config));
            Assert.That(error.Message, Does.Contain("seed 9").And.Contain("25 attempts").And.Contain("SuperHard"));
        }

        [Test]
        public void A_bad_config_is_refused()
        {
            GeneratorConfig config = GeneratorConfig.For(1, DifficultyLabel.Normal);
            config.Width = 2;
            Assert.That(() => LevelGenerator.Generate(config), Throws.ArgumentException);
        }

        [Test]
        public void Committed_campaign_files_match_the_generator()
        {
            var levels = Campaign.Levels();
            Assert.That(levels, Has.Count.EqualTo(12));
            foreach (GeneratorConfig config in levels)
            {
                string path = Path.Combine(Repository, "Assets/ArrowEscape/Resources/Campaign", config.Id + ".json");
                GeneratedLevel generated = LevelGenerator.Generate(config);
                Assert.That(File.ReadAllText(path), Is.EqualTo(LevelJson.Write(generated.Level)), config.Id);
                int covered = generated.Level.Arrows.Sum(a => a.Length);
                Assert.That(covered * 100, Is.GreaterThanOrEqualTo(88 * config.Width * config.Height), config.Id);
            }
        }

        private static string Generate(uint seed, DifficultyLabel target) =>
            LevelJson.Write(LevelGenerator.Generate(GeneratorConfig.For(seed, target)).Level);

        private static string FindRepository()
        {
            DirectoryInfo directory = new DirectoryInfo(AppContext.BaseDirectory);
            while (!Directory.Exists(Path.Combine(directory.FullName, "ProjectSettings")))
            {
                directory = directory.Parent;
            }
            return directory.FullName;
        }
    }
}
