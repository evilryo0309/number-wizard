using System;
using System.Collections.Generic;
using System.Linq;

namespace Kit
{
    /// <summary>Writes parts of a game as JSON, so tools/play.mjs can play it in a real browser.</summary>
    public static class Probe
    {
        public static string Quote(string text) =>
            "\"" + text.Replace("\\", "\\\\").Replace("\"", "\\\"").Replace("\n", "\\n") + "\"";

        /// <summary>Each button with its place as a share of the screen, counted from the top left.</summary>
        public static string Buttons<T>(IEnumerable<Button<T>> buttons, View view) where T : struct =>
            "[" + string.Join(",", buttons.Select(button => Describe(button, view))) + "]";

        public static string Size(in Field field) =>
            FormattableString.Invariant($"\"width\":{field.Width:0.0},\"height\":{field.Height:0.0}");

        private static string Describe<T>(in Button<T> button, in View view) where T : struct
        {
            var x = (button.Zone.X - view.Left) / (view.Right - view.Left);
            var y = (button.Zone.Y - view.Top) / (view.Bottom - view.Top);
            return FormattableString.Invariant($"{{\"choice\":{Quote(button.Choice.ToString())},\"label\":{Quote(button.Label)},\"x\":{x:0.0000},\"y\":{y:0.0000}}}");
        }
    }
}
