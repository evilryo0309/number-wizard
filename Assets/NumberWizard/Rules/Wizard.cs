namespace NumberWizard
{
    /// <summary>Looks for the player's number by halving what is left, the way the first version did.</summary>
    public sealed class Wizard
    {
        private int min = 1, max = 1000;

        /// <summary>The numbers the player may pick from.</summary>
        public int Lowest { get; }
        public int Highest { get; }

        /// <summary>The numbers it still halves.</summary>
        public int Low => min;
        public int High => max - 1;

        public int Guess { get; private set; } = 500;
        public int Tries { get; private set; } = 1;

        public Wizard()
        {
            // Halving rounds down, so the top of the range is never guessed unless the range ends one above it.
            max = max + 1;
            Lowest = min;
            Highest = max;
        }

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
