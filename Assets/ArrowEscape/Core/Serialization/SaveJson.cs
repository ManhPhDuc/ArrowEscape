using System.Globalization;
using System.Text;

namespace ArrowEscape.Core
{
    /// <summary>Everything the game keeps between launches.</summary>
    public sealed class SaveData
    {
        /// <summary>Campaign index the player is on, from 0.</summary>
        public int CurrentLevel;
        /// <summary>Highest campaign index the player may open.</summary>
        public int HighestUnlocked;
        /// <summary>Attempt in progress, or null.</summary>
        public SessionSnapshot Session;
    }

    public static class SaveJson
    {
        public const int FormatVersion = 1;

        public static string Write(SaveData data)
        {
            var json = new StringBuilder("{");
            Append(json, "format", FormatVersion).Append(',');
            Append(json, "currentLevel", data.CurrentLevel).Append(',');
            Append(json, "highestUnlocked", data.HighestUnlocked).Append(",\"session\":");
            SessionSnapshot session = data.Session;
            if (session == null)
            {
                return json.Append("null}").ToString();
            }
            json.Append("{\"levelId\":\"").Append(session.LevelId).Append("\",\"levelHash\":\"")
                .Append(session.LevelHash).Append("\",");
            Append(json, "hearts", session.Hearts).Append(',');
            Append(json, "timeLeftMs", session.TimeLeftMs).Append(',');
            Append(json, "freezeLeftMs", session.FreezeLeftMs).Append(',');
            Append(json, "hintsLeft", session.HintsLeft).Append(',');
            Append(json, "freezesLeft", session.FreezesLeft).Append(',');
            Append(json, "hintedArrow", session.HintedArrow).Append(",\"releasedArrows\":[");
            for (int i = 0; i < session.ReleasedArrows.Count; i++)
            {
                json.Append(i == 0 ? "" : ",").Append(Text(session.ReleasedArrows[i]));
            }
            return json.Append("]}}").ToString();
        }

        /// <summary>False on anything malformed. A broken save must never stop the game from starting.</summary>
        public static bool TryRead(string json, out SaveData data)
        {
            try
            {
                JsonObject root = JsonReader.ReadObject(json);
                data = new SaveData
                {
                    CurrentLevel = root.Int("currentLevel"),
                    HighestUnlocked = root.Int("highestUnlocked"),
                    Session = ReadSession(root.ObjectOrNull("session"))
                };
                if (root.Int("format") == FormatVersion && data.CurrentLevel >= 0
                    && data.HighestUnlocked >= data.CurrentLevel)
                {
                    return true;
                }
            }
            catch (JsonException)
            {
                // Falls through to the same answer as a save with impossible values.
            }
            data = null;
            return false;
        }

        private static SessionSnapshot ReadSession(JsonObject source)
        {
            if (source == null)
            {
                return null;
            }
            var session = new SessionSnapshot
            {
                LevelId = source.String("levelId"),
                LevelHash = source.String("levelHash"),
                Hearts = source.Int("hearts"),
                TimeLeftMs = source.Int("timeLeftMs"),
                FreezeLeftMs = source.Int("freezeLeftMs"),
                HintsLeft = source.Int("hintsLeft"),
                FreezesLeft = source.Int("freezesLeft"),
                HintedArrow = source.Int("hintedArrow")
            };
            foreach (object arrowId in source.Array("releasedArrows"))
            {
                session.ReleasedArrows.Add(JsonObject.ToInt(arrowId, "releasedArrows"));
            }
            return session;
        }

        private static StringBuilder Append(StringBuilder json, string key, int value) =>
            json.Append('"').Append(key).Append("\":").Append(Text(value));

        private static string Text(int value) => value.ToString(CultureInfo.InvariantCulture);
    }
}
