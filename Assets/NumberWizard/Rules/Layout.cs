using System;
using Kit;

namespace NumberWizard
{
    /// <summary>Where everything stands: the dial above the buttons on a phone, beside them on a computer.</summary>
    public readonly struct Layout
    {
        private const float ButtonHeight = 68f, Gap = 14f, Margin = 24f;

        public readonly Field Field;
        public readonly float DialX, DialY, DialRadius;
        /// <summary>Middle of the words and the buttons.</summary>
        public readonly float TextX;
        /// <summary>Baselines: the headline, the two lines on the title, and the keys under the buttons.</summary>
        public readonly float Headline, Lines, Keys;
        /// <summary>The wide button, and the two that share the row above it.</summary>
        public readonly Zone Main, Left, Right;

        public Layout(in Field field)
        {
            Field = field;
            float width, bottom;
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
            Keys = bottom + 30f;
            var row = bottom - ButtonHeight * 1.5f - Gap;
            var half = (width - Gap) / 2f;
            Main = new Zone(TextX, bottom - ButtonHeight / 2f, width, ButtonHeight);
            Left = new Zone(TextX - (half + Gap) / 2f, row, half, ButtonHeight);
            Right = new Zone(TextX + (half + Gap) / 2f, row, half, ButtonHeight);
        }
    }
}
