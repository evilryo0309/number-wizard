using System;

namespace Kit
{
    /// <summary>
    /// The size a screen is laid out in, in the units of the style sheet: 960 x 540 on a desktop, 390 x 844 on a phone, and
    /// about 844 x 346 on a phone held sideways. Y points down.
    /// </summary>
    public readonly struct Field
    {
        private const float WideHeight = 540f, NarrowestWide = 760f, WidestWide = 1200f;
        private const float TallWidth = 390f, ShortestTall = 760f, TallestTall = 844f;
        // A unit of the low field is about one pixel. A window of less height than LowUnder gets it.
        private const float LowUnder = 480f, LowestLow = 320f, HighestLow = 400f, NarrowestLow = 620f;

        public readonly bool Tall;
        /// <summary>True for a phone held sideways, which is wide and has little height.</summary>
        public readonly bool Low;
        public readonly float Width, Height;

        private Field(float width, float height, bool tall = false, bool low = false)
        {
            Tall = tall;
            Low = low;
            Width = width;
            Height = height;
        }

        /// <summary>The field that fills a window of this size, or comes closest to it.</summary>
        /// <param name="width">In pixels of the page, not of the screen: a phone packs two or three of those into one.</param>
        public static Field Fit(float width, float height)
        {
            var shape = width / height;
            if (shape < 1f)
            {
                var tall = Math.Clamp(TallWidth / shape, ShortestTall, TallestTall);
                return new Field(Math.Max(TallWidth, tall * shape), tall, tall: true);
            }
            if (height >= LowUnder) return new Field(Math.Clamp(WideHeight * shape, NarrowestWide, WidestWide), WideHeight);
            var low = Math.Clamp(height, LowestLow, HighestLow);
            return new Field(Math.Clamp(low * shape, NarrowestLow, WidestWide), low, low: true);
        }
    }
}
