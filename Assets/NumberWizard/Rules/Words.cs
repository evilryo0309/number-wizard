using System.Collections.Generic;

namespace NumberWizard
{
    /// <summary>Every text on screen. After a change here, run tools/fonts.py so the fonts hold the new characters.</summary>
    public sealed class Words
    {
        public string Subtitle, Pick, Limits, Start;
        public string Question, Count, Lower, Higher, Yes, Keys;
        public string Found, FoundIn, Stuck, StuckWhy, Again;

        /// <summary>True when the words are Chinese and need the Chinese title font.</summary>
        public bool Chinese;

        public static readonly IReadOnlyList<string> Name = new[] { "NUMBER", "WIZARD" };

        public static readonly Words Zh = new Words
        {
            Chinese = true,
            Subtitle = "2017 年的練習作，2026 年重做",
            Pick = "在心裡選一個數字，別告訴我",
            Limits = "最大 {1}，最小 {0}",
            Start = "想好了",
            Question = "是這個數字嗎？",
            Count = "第 {0} 次猜",
            Lower = "比它小",
            Higher = "比它大",
            Yes = "就是它",
            Keys = "↓ 比它小　↑ 比它大　Enter 就是它",
            Found = "我猜到了",
            FoundIn = "猜了 {0} 次",
            Stuck = "對不上",
            StuckWhy = "照你的回答，沒有數字剩下了",
            Again = "再玩一次",
        };

        public static readonly Words En = new Words
        {
            Subtitle = "A 2017 exercise, remade in 2026",
            Pick = "Pick a number in your head, but don't tell me",
            Limits = "The highest is {1}, the lowest is {0}",
            Start = "GOT ONE",
            Question = "IS IT THIS ONE?",
            Count = "Guess {0}",
            Lower = "LOWER",
            Higher = "HIGHER",
            Yes = "THAT'S IT",
            Keys = "↓ lower, ↑ higher, Enter that's it",
            Found = "I WON!",
            FoundIn = "Guesses: {0}",
            Stuck = "NO MATCH",
            StuckWhy = "No number fits all of your answers",
            Again = "PLAY AGAIN",
        };
    }
}
