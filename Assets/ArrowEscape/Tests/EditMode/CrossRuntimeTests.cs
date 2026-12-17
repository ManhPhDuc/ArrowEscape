using System;
using System.IO;
using ArrowEscape.Core;
using NUnit.Framework;
using UnityEngine;

namespace ArrowEscape.Tests
{
    /// <summary>The .NET tests check the same hashes, so both runtimes must build the same bytes.</summary>
    public class CrossRuntimeTests
    {
        [Test]
        public void Levels_match_the_golden_hashes()
        {
            string path = Path.Combine(Application.dataPath, "ArrowEscape/Tests/EditMode/golden-hashes.txt");
            string[] lines = File.ReadAllLines(path);
            Assert.That(lines.Length, Is.GreaterThanOrEqualTo(12));
            foreach (string line in lines)
            {
                string[] parts = line.Split(' ');
                var target = (DifficultyLabel)Enum.Parse(typeof(DifficultyLabel), parts[1]);
                Level level = LevelGenerator.Generate(GeneratorConfig.For(uint.Parse(parts[0]), target)).Level;
                Assert.That(LevelJson.Hash(level), Is.EqualTo(parts[2]), line);
            }
        }

        [Test]
        public void Campaign_levels_load_and_can_be_won()
        {
            TextAsset[] files = Resources.LoadAll<TextAsset>("Campaign");
            Assert.That(files.Length, Is.EqualTo(12));
            foreach (TextAsset file in files)
            {
                Level level = LevelJson.Read(file.text);
                Assert.That(SolutionReplay.Wins(level, LevelSolver.Solve(level).Steps, out string problem), Is.True, problem);
            }
        }
    }
}
