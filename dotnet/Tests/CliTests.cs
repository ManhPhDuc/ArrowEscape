using System;
using System.IO;
using ArrowEscape.Cli;
using NUnit.Framework;

namespace ArrowEscape.Tests
{
    public sealed class CliTests
    {
        private const string Generate = "generate --seed 1 --difficulty normal";

        [TestCase("", 2, "Arrow Escape level tools")]
        [TestCase("help", 0, "")]
        [TestCase(Generate, 0, "")]
        [TestCase("fly", 1, "Unknown command 'fly'")]
        [TestCase(Generate + " --widht 9", 1, "Unknown option --widht")]
        [TestCase(Generate + " --seed 2", 1, "Option --seed is given twice")]
        [TestCase(Generate + " level.json", 1, "Unexpected argument 'level.json'")]
        [TestCase("solve a.json b.json", 1, "Unexpected argument 'b.json'")]
        [TestCase("solve", 1, "Name at least one level file")]
        public void Arguments_are_used_or_refused(string line, int exitCode, string error)
        {
            (int code, string message) = Run(line);
            Assert.That(message, error == "" ? Is.Empty : Does.Contain(error));
            Assert.That(code, Is.EqualTo(exitCode));
        }

        private static (int Code, string Error) Run(string line)
        {
            TextWriter output = Console.Out, errors = Console.Error;
            using var captured = new StringWriter();
            Console.SetOut(TextWriter.Null);
            Console.SetError(captured);
            try
            {
                object[] arguments = { line.Split(' ', StringSplitOptions.RemoveEmptyEntries) };
                return ((int)typeof(Campaign).Assembly.EntryPoint.Invoke(null, arguments), captured.ToString());
            }
            finally
            {
                Console.SetOut(output);
                Console.SetError(errors);
            }
        }
    }
}
