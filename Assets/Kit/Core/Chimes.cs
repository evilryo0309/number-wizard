namespace Kit
{
    /// <summary>The five sounds of a small game, written as notes. No sound file is needed.</summary>
    public static class Chimes
    {
        public static readonly Sound Tap = new Sound(0.14f,
            new Note(Timbre.Noise, 0f, 0.025f, 5200f, volume: 0.14f),
            new Note(Timbre.Triangle, 0f, 0.13f, 659.3f, volume: 0.18f));

        public static readonly Sound Up = new Sound(0.2f, new Note(Timbre.Triangle, 0f, 0.18f, 440f, 740f, 0.22f));

        public static readonly Sound Down = new Sound(0.2f, new Note(Timbre.Triangle, 0f, 0.18f, 440f, 262f, 0.22f));

        public static readonly Sound Won = new Sound(1.1f,
            new Note(Timbre.Triangle, 0f, 0.3f, 440f, volume: 0.2f),
            new Note(Timbre.Triangle, 0.1f, 0.3f, 523.3f, volume: 0.2f),
            new Note(Timbre.Triangle, 0.2f, 0.3f, 659.3f, volume: 0.2f),
            new Note(Timbre.Triangle, 0.3f, 0.8f, 880f, volume: 0.26f),
            new Note(Timbre.Sine, 0.3f, 0.8f, 440f, volume: 0.2f));

        public static readonly Sound Lost = new Sound(1f,
            new Note(Timbre.Triangle, 0f, 0.35f, 392f, volume: 0.2f),
            new Note(Timbre.Triangle, 0.2f, 0.35f, 329.6f, volume: 0.2f),
            new Note(Timbre.Triangle, 0.4f, 0.58f, 220f, volume: 0.26f));
    }
}
