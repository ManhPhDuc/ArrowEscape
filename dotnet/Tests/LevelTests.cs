using System.Globalization;
using System.Linq;
using System.Text;
using ArrowEscape.Core;
using NUnit.Framework;

namespace ArrowEscape.Tests
{
    public class LevelTests
    {
        [TestCase("overlaps arrow 0", "up 0,1 0,0", "right 1,0 0,0")]
        [TestCase("uses cell (0,0) twice", "up 0,1 0,0 1,0 0,0")]
        [TestCase("has a gap", "up 0,1 0,0 2,0")]
        [TestCase("at least two cells", "up 0,0")]
        [TestCase("leaves the board at (-1,0)", "right 0,0 -1,0")]
        [TestCase("must exit in the direction its head points", "left 0,1 0,0")]
        [TestCase("blocks its own exit at (2,0)", "right 1,0 0,0 0,1 1,1 2,1 2,0")]
        [TestCase("has no arrows")]
        public void Illegal_arrows_are_rejected_with_the_reason(string reason, params string[] arrows)
        {
            LevelFormatException error = Assert.Throws<LevelFormatException>(() => Boards.Make(4, 4, arrows));
            Assert.That(error.Message, Does.Contain(reason));
        }

        [TestCase(0, 4, 30, "ok", "board must be")]
        [TestCase(4, 65, 30, "ok", "board must be")]
        [TestCase(int.MaxValue, int.MaxValue, 30, "ok", "board must be")]
        [TestCase(4, 4, 0, "ok", "time limit")]
        [TestCase(4, 4, 3601, "ok", "time limit")]
        [TestCase(4, 4, 30, "", "id must")]
        [TestCase(4, 4, 30, "bad\"id", "id must")]
        public void Illegal_level_values_are_rejected(int width, int height, int seconds, string id, string reason)
        {
            LevelDefinition definition = Boards.Define(width, height, "up 0,1 0,0");
            definition.TimeLimitSeconds = seconds;
            definition.Id = id;
            Assert.That(() => Level.Create(definition), Throws.TypeOf<LevelFormatException>().With.Message.Contains(reason));
        }

        [Test]
        public void Every_problem_is_reported_at_once()
        {
            LevelDefinition definition = Boards.Define(4, 4, "up 0,1 0,0", "right 1,0 0,0", "up 3,0");
            definition.TimeLimitSeconds = 0;
            Assert.That(LevelValidator.Validate(definition), Has.Count.EqualTo(3));
        }

        [Test]
        public void A_level_does_not_change_when_its_definition_does()
        {
            LevelDefinition definition = Boards.Define(4, 4, "up 0,1 0,0");
            Level level = Level.Create(definition);
            definition.Arrows[0].Cells.Clear();
            Assert.That(level.Arrows[0].Length, Is.EqualTo(2));
        }

        [Test]
        public void Json_is_canonical_text()
        {
            const string expected = "{\n  \"format\": 1,\n  \"id\": \"test\",\n  \"seed\": 0,\n  \"width\": 4,\n"
                + "  \"height\": 3,\n  \"timeLimitSeconds\": 30,\n  \"arrows\": [\n"
                + "    {\"exit\":\"up\",\"cells\":[[0,1],[0,0]]},\n    {\"exit\":\"left\",\"cells\":[[2,2],[3,2]]}\n  ]\n}\n";
            Assert.That(LevelJson.Write(Boards.Make(4, 3, "up 0,1 0,0", "left 2,2 3,2")), Is.EqualTo(expected));
        }

        [TestCase("tr-TR")]
        [TestCase("vi-VN")]
        [TestCase("ar-SA")]
        public void Json_round_trips_and_ignores_the_culture(string culture)
        {
            string before = LevelJson.Write(Boards.Chain());
            CultureInfo previous = CultureInfo.CurrentCulture;
            try
            {
                CultureInfo.CurrentCulture = new CultureInfo(culture) { NumberFormat = { NegativeSign = "~" } };
                Assert.That(LevelJson.Write(LevelJson.Read(before)), Is.EqualTo(before));
            }
            finally
            {
                CultureInfo.CurrentCulture = previous;
            }
        }

        private static readonly string[] BrokenJson =
        {
            null, "", "   ", "[]", "null", "{", "{}", "{\"format\":1}", "{\"format\":1,}",
            new string('[', 100000), "{\"format\":99999999999999999999999}"
        };

        [TestCaseSource(nameof(BrokenJson))]
        public void Broken_json_gives_a_format_error(string json)
        {
            Assert.That(() => LevelJson.Read(json), Throws.TypeOf<LevelFormatException>());
        }

        [TestCase("\"format\": 1", "\"format\": 2")]
        [TestCase("\"width\": 8", "\"width\": \"8\"")]
        [TestCase("\"width\": 8", "\"width\": 8.5")]
        [TestCase("\"width\": 8", "\"width\": 08")]
        [TestCase("\"width\": 8", "\"width\": 4294967295")]
        [TestCase("\"width\": 8", "\"width\": 8, \"width\": 8")]
        [TestCase("\"seed\": 0", "\"seed\": -1")]
        [TestCase("\"seed\": 0,", "")]
        [TestCase("\"right\"", "\"sideways\"")]
        [TestCase("[1,0]", "[1,0,0]")]
        [TestCase("[1,0]", "1")]
        public void Edited_json_gives_a_format_error(string from, string to)
        {
            string json = LevelJson.Write(Boards.Chain());
            Assert.That(json, Does.Contain(from));
            Assert.That(() => LevelJson.Read(json.Replace(from, to)), Throws.TypeOf<LevelFormatException>());
            Assert.That(() => LevelJson.Read(json + "x"), Throws.TypeOf<LevelFormatException>());
        }

        [Test]
        public void Json_is_plain_ascii_without_carriage_returns()
        {
            byte[] bytes = Encoding.UTF8.GetBytes(LevelJson.Write(Boards.Chain()));
            Assert.That(bytes.All(b => b == '\n' || (b >= ' ' && b < 127)), Is.True);
        }

        [Test]
        public void An_oversized_file_is_refused_before_it_is_parsed()
        {
            string json = LevelJson.Write(Boards.Chain());
            string atLimit = json + new string(' ', LevelJson.MaxCharacters - json.Length);
            Assert.That(() => LevelJson.Read(atLimit), Throws.Nothing);
            Assert.That(() => LevelJson.Read(atLimit + " "), Throws.TypeOf<LevelFormatException>());
            Assert.That(SaveJson.TryRead(new string('[', LevelJson.MaxCharacters + 1), out _), Is.False);
        }
    }
}
