using NUnit.Framework;
using Robust.Shared.Utility;

// ReSharper disable once CheckNamespace
namespace Robust.Shared.Tests.Utility;

[TestFixture]
[TestOf(typeof(LogSanitizer))]
internal sealed class LogSanitizerTest
{
    [Test]
    [TestCase("plain text", "plain text")]
    [TestCase("bye\r\n[ERRO] fake", "bye  [ERRO] fake")]
    [TestCase("\x1B[31mred", " [31mred")]
    [TestCase("0123456789abc", "0123456789")]
    public void Clean(string text, string expected)
    {
        Assert.That(LogSanitizer.Clean(text, 10 + (text.StartsWith("0") ? 0 : 20)), Is.EqualTo(expected));
    }

    [Test]
    public void StripEscapesKeepsLines()
    {
        Assert.That(LogSanitizer.StripEscapes("a\n\x1B[2Jb"), Is.EqualTo("a\n [2Jb"));
    }
}
