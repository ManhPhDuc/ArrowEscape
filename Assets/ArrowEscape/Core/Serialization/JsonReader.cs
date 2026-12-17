using System;
using System.Collections.Generic;
using System.Text;

namespace ArrowEscape.Core
{
    internal sealed class JsonException : Exception
    {
        public JsonException(string message) : base(message)
        {
        }
    }

    /// <summary>
    /// Strict reader for the subset of JSON the game writes: objects, arrays, strings, integers and null. Core cannot
    /// use Unity's JsonUtility, and System.Text.Json does not ship with Unity.
    /// </summary>
    internal sealed class JsonReader
    {
        private const int MaxDepth = 16;

        private readonly string _text;
        private int _position;

        private JsonReader(string text)
        {
            _text = text;
        }

        /// <summary>Parses a document whose root is an object.</summary>
        public static JsonObject ReadObject(string text)
        {
            if (text == null)
            {
                throw new JsonException("The file is empty.");
            }
            if (text.Length > LevelJson.MaxCharacters)
            {
                throw new JsonException("The file is too long.");
            }
            var reader = new JsonReader(text);
            object root = reader.ReadValue(0);
            reader.SkipSpace();
            if (reader._position != text.Length)
            {
                throw reader.Error("Unexpected text after the end");
            }
            return root as JsonObject ?? throw new JsonException("The file must contain a JSON object.");
        }

        private object ReadValue(int depth)
        {
            if (depth > MaxDepth)
            {
                throw Error("Too many nested levels");
            }
            char next = Peek();
            switch (next)
            {
                case '{': return ReadMembers(depth);
                case '[': return ReadItems(depth);
                case '"': return ReadString();
                case 'n':
                    foreach (char c in "null")
                    {
                        Expect(c);
                    }
                    return null;
                default: return ReadInteger();
            }
        }

        private JsonObject ReadMembers(int depth)
        {
            var members = new Dictionary<string, object>();
            Expect('{');
            if (!TryTake('}'))
            {
                do
                {
                    Peek();
                    string key = ReadString();
                    Peek();
                    Expect(':');
                    if (!members.TryAdd(key, ReadValue(depth + 1)))
                    {
                        throw Error("Duplicate key '" + key + "'");
                    }
                }
                while (TryTake(','));
                Expect('}');
            }
            return new JsonObject(members);
        }

        private List<object> ReadItems(int depth)
        {
            var items = new List<object>();
            Expect('[');
            if (!TryTake(']'))
            {
                do
                {
                    items.Add(ReadValue(depth + 1));
                }
                while (TryTake(','));
                Expect(']');
            }
            return items;
        }

        /// <summary>No escapes: nothing the game writes needs them.</summary>
        private string ReadString()
        {
            Expect('"');
            var value = new StringBuilder();
            while (_position < _text.Length && _text[_position] != '"')
            {
                char c = _text[_position++];
                if (c < ' ' || c == '\\')
                {
                    throw Error("Unsupported character in a string");
                }
                value.Append(c);
            }
            Expect('"');
            return value.ToString();
        }

        private object ReadInteger()
        {
            int start = _position;
            bool negative = _text[_position] == '-';
            if (negative)
            {
                _position++;
            }
            int firstDigit = _position;
            long value = 0;
            while (_position < _text.Length && _text[_position] >= '0' && _text[_position] <= '9')
            {
                value = value * 10 + (_text[_position++] - '0');
                if (value > uint.MaxValue)
                {
                    throw Error("Number out of range");
                }
            }
            int digits = _position - firstDigit;
            if (digits == 0 || (digits > 1 && _text[firstDigit] == '0'))
            {
                _position = start;
                throw Error("Expected a value");
            }
            return negative ? -value : value;
        }

        /// <summary>Skips space and returns the next character without taking it.</summary>
        private char Peek()
        {
            SkipSpace();
            return _position < _text.Length ? _text[_position] : throw Error("Unexpected end");
        }

        private bool TryTake(char c)
        {
            if (Peek() != c)
            {
                return false;
            }
            _position++;
            return true;
        }

        private void Expect(char c)
        {
            if (_position >= _text.Length || _text[_position] != c)
            {
                throw Error("Expected '" + c + "'");
            }
            _position++;
        }

        private void SkipSpace()
        {
            while (_position < _text.Length && " \t\r\n".IndexOf(_text[_position]) >= 0)
            {
                _position++;
            }
        }

        private JsonException Error(string message) => new JsonException(message + " at character " + _position + ".");
    }

    /// <summary>Typed access to a parsed object. A missing key or a wrong type throws <see cref="JsonException"/>.</summary>
    internal sealed class JsonObject
    {
        private readonly Dictionary<string, object> _members;

        public JsonObject(Dictionary<string, object> members)
        {
            _members = members;
        }

        public int Int(string key) => ToInt(Value(key), key);

        public uint UInt(string key) =>
            Value(key) is long number && number >= 0 ? (uint)number : throw WrongType(key, "a whole number");

        public string String(string key) => Value(key) as string ?? throw WrongType(key, "a string");

        public List<object> Array(string key) => Value(key) as List<object> ?? throw WrongType(key, "a list");

        public JsonObject ObjectOrNull(string key)
        {
            object value = Value(key);
            return value == null ? null : value as JsonObject ?? throw WrongType(key, "an object");
        }

        public static int ToInt(object value, string name) =>
            value is long number && number >= int.MinValue && number <= int.MaxValue
                ? (int)number
                : throw WrongType(name, "a whole number");

        private object Value(string key) =>
            _members.TryGetValue(key, out object value) ? value : throw new JsonException("Missing '" + key + "'.");

        private static JsonException WrongType(string key, string expected) =>
            new JsonException("'" + key + "' must be " + expected + ".");
    }
}
