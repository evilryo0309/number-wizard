using Kit;
using UnityEngine;

namespace NumberWizard
{
    /// <summary>
    /// Draws the game as the round date dial of the portfolio site. The rim holds the numbers from 1 to 1000. Amber is
    /// what the player's answers have left, and the hand is the guess.
    /// </summary>
    public sealed class DialLook
    {
        /// <summary>The band of numbers, as shares of the radius.</summary>
        private const float Inner = 0.72f, Middle = (1f + Inner) / 2f;
        /// <summary>Thinnest amber that can still be seen, in radians.</summary>
        private const float Sliver = 0.035f;

        private readonly Painter painter;
        private readonly DialFonts fonts;

        public DialLook(Painter painter, DialFonts fonts)
        {
            this.painter = painter;
            this.fonts = fonts;
        }

        public void Draw(Stage stage, Choice? down)
        {
            var pen = new DialPen(painter, fonts, stage.Words.Chinese, stage.Calm);
            var layout = stage.Layout;
            pen.Sky(layout.DialX, layout.DialY, layout.DialRadius, stage.Clock);
            if (stage.Step == Step.Found) Dial.Burst(pen.Shapes, layout.DialX, layout.DialY, stage.Age, layout.DialRadius / 44f, DialInk.Now);
            DrawDial(pen, stage);
            DrawWords(pen, stage);
            foreach (var button in stage.Buttons) pen.Button(button, Equals(button.Choice, down), stage.ButtonShare);
            if (stage.Step == Step.Found && !stage.Calm)
                Dial.Shards(pen.Shapes, layout.DialX, layout.DialY, stage.Age, stage.Wizard.Guess, 34f, layout.DialRadius / 74f, DialInk.Then);
            if (stage.Step == Step.Title) pen.Iris(layout.DialX, layout.DialY, stage.Age);
            pen.Mute(stage.Muted);
        }

        private static float Angle(float share) => Dial.Up + share * Dial.Turn;

        private static void DrawDial(in DialPen pen, Stage stage)
        {
            var (shapes, layout) = (pen.Shapes, stage.Layout);
            float x = layout.DialX, y = layout.DialY, radius = layout.DialRadius;
            shapes.Disc(x, y, radius, DialInk.Disc);
            shapes.Ring(x, y, radius * Middle, radius * (1f - Inner), DialInk.ThenDark);

            float from = Angle(stage.Low), to = Angle(stage.High), thin = Mathf.Max(0f, Sliver - (to - from)) / 2f;
            if (stage.Step != Step.Stuck) shapes.Arc(x, y, radius * Middle, from - thin, to + thin, radius * (1f - Inner), DialInk.Now);

            shapes.Ring(x, y, radius + 9f, 1.5f, DialInk.Tick);
            for (var i = 0; i < 40; i++)
                Dial.TickMark(shapes, x, y, Angle(i / 40f), radius + 9f, radius + (i % 10 == 0 ? 22f : 14f), 1.5f, DialInk.Tick);
            var found = stage.Step == Step.Found;
            var ink = found ? DialInk.Now : stage.Step == Step.Stuck ? DialInk.Tick : DialInk.Light;
            if (stage.Step != Step.Title) Dial.TickMark(shapes, x, y, Angle(stage.Hand), radius * Inner - 6f, radius + 22f, found ? 8f : 4f, ink);
            pen.Digits(stage.Digits, x, y, radius * 0.42f, radius * 1.16f, ink);
        }

        private static void DrawWords(in DialPen pen, Stage stage)
        {
            var (words, layout) = (stage.Words, stage.Layout);
            float x = layout.TextX, y = layout.Headline, widest = layout.Main.Width;
            var quiet = DialInk.Light.Fade(0.8f);
            switch (stage.Step)
            {
                case Step.Title:
                    for (var i = 0; i < Words.Name.Count; i++) pen.Name(Words.Name[i], x, layout.Name + i * layout.NameSize * 0.92f, layout.NameSize);
                    pen.Body(words.Subtitle, x, layout.Name + layout.NameSize * (layout.Field.Low ? 1.6f : 1.48f), 15f, widest, DialInk.Then);
                    var next = pen.Body(words.Pick, x, layout.Lines, 16f, widest, DialInk.Light);
                    pen.Body(stage.Limits, x, next, 16f, widest, quiet);
                    return;
                case Step.Asking:
                    pen.Title(words.Question, x, y, 40f, widest, stage.Age, DialInk.Light);
                    pen.Body(stage.Count, x, y + 34f, 16f, widest, DialInk.Now);
                    if (!stage.Touch) pen.Body(words.Keys, x, layout.Keys, 15f, widest, quiet);
                    return;
                case Step.Found:
                    pen.Title(words.Found, x, y, 52f, widest, stage.Age - 0.35f, DialInk.Now);
                    if (stage.Age > 0.8f) pen.Body(stage.Count, x, y + 38f, 16f, widest, quiet);
                    return;
                case Step.Stuck:
                    pen.Title(words.Stuck, x, y, 52f, widest, stage.Age, DialInk.Then);
                    pen.Body(words.StuckWhy, x, y + 38f, 16f, widest, quiet);
                    return;
            }
        }
    }
}
