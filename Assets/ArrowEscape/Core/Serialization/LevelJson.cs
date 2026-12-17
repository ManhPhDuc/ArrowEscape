using System;
using System.Collections.Generic;
using System.Globalization;
using System.Security.Cryptography;
using System.Text;

namespace ArrowEscape.Core
{
    /// <summary>
    /// Level file format. Writing is canonical: fixed key order, integers only, LF line ends, ASCII, one trailing
    /// newline. The same level always gives the same bytes on every runtime.
    /// </summary>
    public static class LevelJson
    {
        public const int FormatVersion = 1;
        /// <summary>Longest text the reader accepts. The fullest 64 by 64 board needs about a tenth of it.</summary>
        public const int MaxCharacters = 1000000;

        private static readonly string[] ExitNames = { "up", "right", "down", "left" };

        public static string Write(Level level)
        {
            var json = new StringBuilder();
            json.Append("{\n");
            json.Append("  \"format\": ").Append(Text(FormatVersion)).Append(",\n");
            json.Append("  \"id\": \"").Append(level.Id).Append("\",\n");
            json.Append("  \"seed\": ").Append(Text(level.Seed)).Append(",\n");
            json.Append("  \"width\": ").Append(Text(level.Width)).Append(",\n");
            json.Append("  \"height\": ").Append(Text(level.Height)).Append(",\n");
            json.Append("  \"timeLimitSeconds\": ").Append(Text(level.TimeLimitSeconds)).Append(",\n");
            json.Append("  \"arrows\": [\n");
            foreach (Arrow arrow in level.Arrows)
            {
                json.Append("    {\"exit\":\"").Append(ExitNames[(int)arrow.Exit]).Append("\",\"cells\":[");
                for (int i = 0; i < arrow.Length; i++)
                {
                    json.Append(i == 0 ? "[" : ",[").Append(Text(arrow.Cells[i].X)).Append(',')
                        .Append(Text(arrow.Cells[i].Y)).Append(']');
                }
                json.Append(arrow.Id == level.Arrows.Count - 1 ? "]}\n" : "]},\n");
            }
            json.Append("  ]\n}\n");
            return json.ToString();
        }

        /// <summary>Parses and validates. Throws <see cref="LevelFormatException"/> on bad JSON or an illegal level.</summary>
        public static Level Read(string json)
        {
            try
            {
                return Level.Create(ReadDefinition(JsonReader.ReadObject(json)));
            }
            catch (JsonException error)
            {
                throw new LevelFormatException(new[] { error.Message });
            }
        }

        /// <summary>Lower-case hex SHA-256 of the UTF-8 bytes of <see cref="Write"/>.</summary>
        public static string Hash(Level level)
        {
            using (SHA256 sha = SHA256.Create())
            {
                var hex = new StringBuilder(64);
                foreach (byte value in sha.ComputeHash(Encoding.UTF8.GetBytes(Write(level))))
                {
                    hex.Append(value.ToString("x2", CultureInfo.InvariantCulture));
                }
                return hex.ToString();
            }
        }

        private static LevelDefinition ReadDefinition(JsonObject root)
        {
            int format = root.Int("format");
            if (format != FormatVersion)
            {
                throw new JsonException("Unknown level format " + format + ".");
            }
            var definition = new LevelDefinition
            {
                Id = root.String("id"),
                Seed = root.UInt("seed"),
                Width = root.Int("width"),
                Height = root.Int("height"),
                TimeLimitSeconds = root.Int("timeLimitSeconds")
            };
            foreach (object item in root.Array("arrows"))
            {
                definition.Arrows.Add(ReadArrow(item as JsonObject ?? throw new JsonException("Each arrow must be an object.")));
            }
            return definition;
        }

        private static ArrowDefinition ReadArrow(JsonObject source)
        {
            int exit = Array.IndexOf(ExitNames, source.String("exit"));
            if (exit < 0)
            {
                throw new JsonException("'exit' must be up, right, down or left.");
            }
            var arrow = new ArrowDefinition { Exit = (Direction)exit };
            foreach (object item in source.Array("cells"))
            {
                if (!(item is List<object> pair) || pair.Count != 2)
                {
                    throw new JsonException("Each cell must be a pair of whole numbers.");
                }
                arrow.Cells.Add(new Cell(JsonObject.ToInt(pair[0], "cell x"), JsonObject.ToInt(pair[1], "cell y")));
            }
            return arrow;
        }

        private static string Text(long value) => value.ToString(CultureInfo.InvariantCulture);
    }
}
