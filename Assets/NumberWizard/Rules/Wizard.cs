namespace NumberWizard
{
    /// <summary>Looks for the player's number by halving what is left, the way the first version did.</summary>
    public sealed class Wizard
    {
        /// <summary>The numbers the player may pick from.</summary>
        public const int Lowest = 1, Highest = 1000;

        // Halving rounds down, so the highest number is never guessed unless the range ends one above it.
        private int min = Lowest, max = Highest + 1;

        /// <summary>The numbers that fit every answer so far.</summary>
        public int Low { get; private set; } = Lowest;
        public int High => max - 1;

        /// <summary>True when the answers leave no number, so at least one of them was wrong.</summary>
        public bool Stuck => Low > High;

        public int Guess { get; private set; } = 500;
        public int Tries { get; private set; } = 1;

        public void Higher()
        {
            min = Guess;
            Low = Guess + 1;
            NextGuess();
        }

        public void Lower()
        {
            max = Guess;
            NextGuess();
        }

        private void NextGuess()
        {
            if (Stuck) return;
            Guess = (min + max) / 2;
            Tries++;
        }
    }
}
