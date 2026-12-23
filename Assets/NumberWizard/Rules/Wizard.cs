namespace NumberWizard
{
    /// <summary>Looks for the player's number by halving what is left, the way the first version did.</summary>
    public sealed class Wizard
    {
        /// <summary>The numbers the player may pick from.</summary>
        public const int Lowest = 1, Highest = 1000;

        // Halving rounds down, so the highest number is never guessed unless the range ends one above it.
        private int min = Lowest, max = Highest + 1;

        /// <summary>The numbers it still halves.</summary>
        public int Low => min;
        public int High => max - 1;

        public int Guess { get; private set; } = 500;
        public int Tries { get; private set; } = 1;

        public void Higher()
        {
            min = Guess;
            NextGuess();
        }

        public void Lower()
        {
            max = Guess;
            NextGuess();
        }

        private void NextGuess()
        {
            Guess = (min + max) / 2;
            Tries++;
        }
    }
}
