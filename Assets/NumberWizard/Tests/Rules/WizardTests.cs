using NumberWizard;
using NUnit.Framework;

public class WizardTests
{
    /// <summary>Answers truthfully for a player who thought of <paramref name="number"/>.</summary>
    private static Wizard Find(int number)
    {
        var wizard = new Wizard();
        while (wizard.Guess != number && wizard.Tries < 100)
        {
            if (number > wizard.Guess) wizard.Higher();
            else wizard.Lower();
        }
        return wizard;
    }

    [Test]
    public void ItFindsEveryNumberInTenGuesses()
    {
        for (var number = 1; number <= 1000; number++)
        {
            var wizard = Find(number);
            Assert.That(wizard.Guess, Is.EqualTo(number));
            Assert.That(wizard.Tries, Is.LessThanOrEqualTo(10), $"for {number}");
        }
    }

    [Test]
    public void ItsFirstGuessIsInTheMiddle() => Assert.That(new Wizard().Guess, Is.EqualTo(500));
}
