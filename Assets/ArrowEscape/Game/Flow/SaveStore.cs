using System;
using System.IO;
using ArrowEscape.Core;
using UnityEngine;

namespace ArrowEscape.Game
{
    /// <summary>Reads and writes the save file. A failure here is logged and never stops the game.</summary>
    public static class SaveStore
    {
        private static string _path;

        /// <summary>Tests point this at a file of their own before the scene loads.</summary>
        public static string FilePath
        {
            get => _path ??= Path.Combine(Application.persistentDataPath, "save.json");
            set => _path = value;
        }

        /// <summary>The saved progress, or a new one when there is none or it cannot be read.</summary>
        public static SaveData Load()
        {
            try
            {
                if (File.Exists(FilePath) && SaveJson.TryRead(File.ReadAllText(FilePath), out SaveData data))
                {
                    return data;
                }
            }
            catch (Exception problem) when (problem is IOException || problem is UnauthorizedAccessException)
            {
                Debug.LogWarning("Could not read the save: " + problem.Message);
            }
            return new SaveData();
        }

        /// <summary>Writes a second file and swaps it in, so a crash half way leaves the old save whole.</summary>
        public static void Write(SaveData data)
        {
            string temporary = FilePath + ".tmp";
            try
            {
                File.WriteAllText(temporary, SaveJson.Write(data));
                if (File.Exists(FilePath))
                {
                    File.Replace(temporary, FilePath, null);
                }
                else
                {
                    File.Move(temporary, FilePath);
                }
            }
            catch (Exception problem) when (problem is IOException || problem is UnauthorizedAccessException)
            {
                Debug.LogWarning("Could not write the save: " + problem.Message);
            }
        }
    }
}
