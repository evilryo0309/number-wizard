using System;
using UnityEngine;

namespace Kit
{
    [Serializable]
    public sealed class DialFonts
    {
        [Tooltip("Anybody, 118% wide: numbers, names and English titles.")]
        public Font Wide;
        [Tooltip("Noto Serif TC: Chinese titles.")]
        public Font Serif;
        [Tooltip("Noto Sans TC: small text.")]
        public Font Sans;
    }

    /// <summary>Writes in the type of the dial look, and draws the sky, the buttons and the way in.</summary>
    public readonly struct DialPen
    {
        /// <summary>The smallest size for text that is read and not only glanced at, in pixels of the page.</summary>
        public const float Readable = 16f;

        private const float Leading = 1.625f;
        private const float MuteInset = 30f, MuteReach = 28f;

        private readonly DialFonts fonts;
        private readonly bool chinese, calm;
        public readonly Painter Painter;

        public Shapes Shapes => Painter.Shapes;

        public DialPen(Painter painter, DialFonts fonts, bool chinese, bool calm)
        {
            Painter = painter;
            this.fonts = fonts;
            this.chinese = chinese;
            this.calm = calm;
        }

        /// <summary>Night, a few slow stars, and faint orbits around the dial.</summary>
        public void Sky(float x, float y, float radius, float clock)
        {
            var (shapes, view) = (Shapes, Painter.View);
            // Edges fade out over a pixel, so the night reaches past the screen.
            const float past = 9f;
            shapes.Poly(DialInk.Night, view.Left - past, view.Top - past, view.Right + past, view.Top - past, view.Right + past, view.Bottom + past, view.Left - past, view.Bottom + past);
            for (var orbit = 1; orbit <= 4; orbit++) shapes.Ring(x, y, radius + orbit * 92f, 1f, DialInk.Orbit.Fade(1f - orbit * 0.18f));
            var time = calm ? 0f : clock;
            for (var i = 0; i < 34; i++)
            {
                var near = i % 3 == 0;
                var across = Mathf.Repeat(Curve.Scatter(i) + time / (near ? 160f : 320f), 1f);
                shapes.Disc(Mathf.Lerp(view.Left, view.Right, across), Mathf.Lerp(view.Top, view.Bottom, Curve.Scatter(i, 2)),
                    near ? 1.2f : 1.5f, near ? DialInk.Tick : DialInk.Orbit);
            }
        }

        public void Digits(Odometer number, float x, float y, float cap, float widest, Ink ink) =>
            Dial.Digits(Painter, fonts.Wide, number, x, y, cap, widest, ink);

        public void Name(string text, float x, float baseline, float size) => Painter.Text(fonts.Wide, text, x, baseline, size, DialInk.Light);

        /// <summary>
        /// Small text, never smaller than <see cref="Readable"/> pixels of the page. It is on one line where that fits
        /// <paramref name="widest"/>, and on more where it does not.
        /// </summary>
        /// <returns>The baseline for a line under it.</returns>
        public float Body(string text, float x, float baseline, float size, float widest, Ink ink)
        {
            var (painter, font) = (Painter, fonts.Sans);
            var smallest = painter.View.AtLeast(0f, Readable);
            var (fitted, lines) = Paragraph.Fit(text, Mathf.Max(size, smallest), smallest, widest, (part, of) => painter.Measure(font, part, of));
            foreach (var line in lines)
            {
                painter.Text(font, text.Substring(line.Start, line.Length), x, baseline, fitted, ink);
                baseline += fitted * Leading;
            }
            return baseline;
        }

        /// <summary>A headline that rises into place.</summary>
        public void Title(string text, float x, float baseline, float size, float widest, float age, Ink ink)
        {
            if (age <= 0f) return;
            var share = calm ? 1f : Curve.Out(age / 0.6f);
            Headline(text, x, baseline + (1f - share) * 26f, size, widest, ink.Fade(share * ink.A / 255f));
        }

        private void Headline(string text, float x, float baseline, float size, float widest, Ink ink)
        {
            var font = chinese ? fonts.Serif : fonts.Wide;
            if (!chinese) size *= 0.8f;
            size *= Mathf.Min(1f, widest / Painter.Measure(font, text, size));
            Painter.Text(font, text, x, baseline, size, ink);
        }

        /// <param name="share">0 for a button that is not there yet, 1 for one that is.</param>
        public void Button<T>(in Button<T> button, bool down, float share) where T : struct
        {
            if (share <= 0f) return;
            var zone = button.Zone;
            Shapes.Push(zone.X, zone.Y, 0f, down ? 0.96f : 1f);
            var reach = (zone.Width - zone.Height) / 2f;
            if (button.Main) Shapes.Pill(-reach, 0f, reach, 0f, zone.Height, (down ? DialInk.Light : DialInk.Now).Fade(share));
            else
            {
                Shapes.Pill(-reach, 0f, reach, 0f, zone.Height, (down ? DialInk.Then : DialInk.Tick).Fade(share));
                Shapes.Pill(-reach, 0f, reach, 0f, zone.Height - 3f, (down ? DialInk.ThenDark : DialInk.Disc).Fade(share));
            }
            Headline(button.Label, 0f, chinese ? 9f : 7f, 25f, zone.Width - zone.Height * 0.6f, (button.Main ? DialInk.OnNow : DialInk.Light).Fade(share));
            Shapes.Pop();
        }

        /// <summary>The way into a page of the site: night opens in a circle.</summary>
        public void Iris(float x, float y, float age)
        {
            if (!calm) Dial.Iris(Painter, x, y, age / Dial.IrisFor);
        }

        /// <summary>The sound button in the top right corner.</summary>
        public void Mute(bool muted)
        {
            var ink = DialInk.Light.Fade(0.75f);
            var (view, unit) = (Painter.View, Painter.View.Unit);
            Shapes.Push(view.Right - MuteInset * unit, view.Top + MuteInset * unit, 0f, unit);
            Shapes.Poly(ink, -10f, -4f, -5f, -4f, 1f, -9f, 1f, 9f, -5f, 4f, -10f, 4f);
            if (muted) Shapes.Line(-11f, 11f, 11f, -11f, 2f, ink);
            else
            {
                Shapes.Arc(1f, 0f, 6f, -0.8f, 0.8f, 2f, ink);
                Shapes.Arc(1f, 0f, 11f, -0.8f, 0.8f, 2f, ink);
            }
            Shapes.Pop();
        }

        public static bool MuteHolds(in View view, float x, float y)
        {
            float dx = x - (view.Right - MuteInset * view.Unit), dy = y - (view.Top + MuteInset * view.Unit), reach = MuteReach * view.Unit;
            return dx * dx + dy * dy < reach * reach;
        }
    }
}
