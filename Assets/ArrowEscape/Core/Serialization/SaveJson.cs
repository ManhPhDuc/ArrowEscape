using System;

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

        public static string Write(SaveData data) => throw new NotImplementedException();

        /// <summary>False on anything malformed. A broken save must never stop the game from starting.</summary>
        public static bool TryRead(string json, out SaveData data) => throw new NotImplementedException();
    }
}
