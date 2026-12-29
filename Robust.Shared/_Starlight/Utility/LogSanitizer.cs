using System;
using System.Linq;

// ReSharper disable once CheckNamespace
namespace Robust.Shared.Utility;

internal static class LogSanitizer
{
    public static string Clean(string text, int maxLength)
    {
        if (text.Length > maxLength)
            text = text[..maxLength];

        return text.Any(char.IsControl)
            ? string.Create(text.Length, text, static (span, source) =>
            {
                for (var i = 0; i < span.Length; i++)
                {
                    span[i] = char.IsControl(source[i]) ? ' ' : source[i];
                }
            })
            : text;
    }

    public static string StripEscapes(string text)
    {
        return text.Replace('\x1B', ' ').Replace('\x9B', ' ');
    }
}
