using System;
using Kit;

namespace NumberWizard
{
    /// <summary>Where everything stands: the dial above the buttons on a phone, beside them on a computer and on a phone held sideways.</summary>
    public readonly struct Layout
    {
        private const float ButtonHeight = 68f, LowButtonHeight = 52f, Gap = 14f, Margin = 24f;

        public readonly Field Field;
        public readonly float DialX, DialY, DialRadius;
        /// <summary>Middle of the words and the buttons.</summary>
        public readonly float TextX;
        /// <summary>Baselines: the name and the lines on the title, the headline, and the keys.</summary>
        public readonly float Name, Lines, Headline, Keys;
        /// <summary>The size of the name on the title.</summary>
        public readonly float NameSize;
        /// <summary>The wide button, and the two that share the row above it.</summary>
        public readonly Zone Main, Left, Right;

        public Layout(in Field field)
        {
            Field = field;
            float width, bottom, height = field.Low ? LowButtonHeight : ButtonHeight;
            NameSize = field.Low ? 40f : 50f;
            if (field.Tall)
            {
                DialX = TextX = field.Width / 2f;
                width = field.Width - Margin * 2f;
                bottom = field.Height - 44f;
                Headline = 104f;
                Lines = bottom - ButtonHeight * 2f - Gap - 50f;
                const float dialTop = 192f;
                DialY = (dialTop + Lines - 24f) / 2f;
                DialRadius = Math.Min(134f, (Lines - 24f - dialTop) / 2f - 28f);
            }
            else if (field.Low)
            {
                DialX = field.Width * 0.28f;
                DialY = field.Height / 2f;
                DialRadius = Math.Min(158f, field.Height / 2f - 30f);
                TextX = field.Width * 0.755f;
                width = Math.Min(360f, field.Width * 0.4f);
                bottom = field.Height - 20f;
                Headline = field.Height * 0.31f;
                Lines = field.Height - 170f;
            }
            else
            {
                DialX = field.Width * 0.32f;
                DialY = field.Height * 0.52f;
                DialRadius = 158f;
                TextX = field.Width * 0.755f;
                width = Math.Min(340f, field.Width * 0.36f);
                bottom = 428f;
                Headline = 136f;
                Lines = 278f;
            }
            Name = field.Low ? field.Height * 0.19f : Headline - 8f;
            var row = bottom - height * 1.5f - Gap;
            Keys = field.Low ? row - height / 2f - 14f : bottom + 30f;
            var half = (width - Gap) / 2f;
            Main = new Zone(TextX, bottom - height / 2f, width, height);
            Left = new Zone(TextX - (half + Gap) / 2f, row, half, height);
            Right = new Zone(TextX + (half + Gap) / 2f, row, half, height);
        }
    }
}
