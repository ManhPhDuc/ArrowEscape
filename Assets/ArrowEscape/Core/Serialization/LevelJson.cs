using System;

namespace ArrowEscape.Core
{
    /// <summary>
    /// Level file format. Writing is canonical: fixed key order, integers only, LF line ends, ASCII, one trailing
    /// newline. The same level always gives the same bytes on every runtime.
    /// </summary>
    public static class LevelJson
    {
        public const int FormatVersion = 1;

        public static string Write(Level level) => throw new NotImplementedException();

        /// <summary>Parses and validates. Throws <see cref="LevelFormatException"/> on bad JSON or an illegal level.</summary>
        public static Level Read(string json) => throw new NotImplementedException();

        /// <summary>Lower-case hex SHA-256 of the UTF-8 bytes of <see cref="Write"/>.</summary>
        public static string Hash(Level level) => throw new NotImplementedException();
    }
}
