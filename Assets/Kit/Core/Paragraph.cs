using System;
using System.Collections.Generic;

namespace Kit
{
    /// <summary>A part of a text that fits on one line.</summary>
    public readonly struct Line
    {
        public readonly int Start, Length;

        public Line(int start, int length)
        {
            Start = start;
            Length = length;
        }
    }

    /// <summary>Breaks text into lines: English between words, Chinese between any two characters.</summary>
    public static class Paragraph
    {
        private const string NeverFirst = "，。、；：？！）」』〉…．,.;:?!)", NeverLast = "（「『〈";

        /// <param name="measure">The width of a text on one line.</param>
        public static List<Line> Wrap(string text, float widest, Func<string, float> measure)
        {
            var lines = new List<Line>();
            int start = 0, end = 0, next = 0;
            for (var i = 1; i <= text.Length; i++)
            {
                if (measure(text.Substring(start, i - start).TrimEnd(' ')) > widest)
                {
                    if (end == start) end = next = i - 1;
                    lines.Add(new Line(start, end - start));
                    start = end = next;
                }
                if (i == text.Length) break;
                if (text[i] == ' ') (end, next) = (i, i + 1);
                else if (CanBreak(text[i - 1], text[i])) end = next = i;
            }
            lines.Add(new Line(start, text.Length - start));
            return lines;
        }

        /// <summary>
        /// Puts a text on one line and makes it smaller when it is too wide. Where that would make it hard to read, it
        /// keeps its size and takes more lines, of about the same length.
        /// </summary>
        /// <param name="smallest">The smallest size that is easy to read.</param>
        /// <param name="measure">The width of a text on one line, in a size.</param>
        public static (float Size, List<Line> Lines) Fit(string text, float size, float smallest, float widest, Func<string, float, float> measure)
        {
            var width = measure(text, size);
            var fitted = size * Math.Min(1f, widest / width);
            if (fitted >= smallest) return (fitted, new List<Line> { new Line(0, text.Length) });
            List<Line> Within(float most) => Wrap(text, most, part => measure(part, size));
            var lines = Within(widest);
            // Lines end between words, so an equal share is a little too narrow.
            var even = Within(Math.Min(widest, width / lines.Count * 1.15f));
            return (size, even.Count == lines.Count ? even : lines);
        }

        private static bool CanBreak(char before, char after) =>
            (IsChinese(before) || IsChinese(after)) && NeverLast.IndexOf(before) < 0 && NeverFirst.IndexOf(after) < 0;

        private static bool IsChinese(char letter) => letter >= '\u2E80';
    }
}
