using System.Collections.Generic;
using System.Linq;
using Kit;
using NumberWizard;
using NUnit.Framework;

public class StageTests
{
    private static readonly Words[] Languages = { Words.Zh, Words.En };

    private static Stage New(Words words = null) => new Stage(Field.Fit(390f, 844f), words ?? Words.En, calm: false);

    private static Stage Asking()
    {
        var stage = New();
        Choose(stage, Choice.Start);
        return stage;
    }

    private static void Choose(Stage stage, params Choice[] choices)
    {
        foreach (var choice in choices)
        {
            stage.Advance(1f);
            Assert.That(stage.Choose(choice), Is.True, $"{choice} on {stage.Step}");
        }
    }

    [TestCaseSource(nameof(Languages))]
    public void TheTitleNamesTheHighestNumberThatCanBeGuessed(Words words)
    {
        var stage = New(words);

        Assert.That(stage.Limits, Does.Contain("1000"));
    }

    [Test]
    public void AGameGoesFromTheTitleToTheRightNumberAndBack()
    {
        var stage = Asking();
        Assert.That((stage.Step, stage.Wizard.Guess), Is.EqualTo((Step.Asking, 500)));

        Choose(stage, Choice.Higher, Choice.Lower, Choice.Yes);
        Assert.That((stage.Step, stage.Wizard.Guess), Is.EqualTo((Step.Found, 625)));
        Assert.That(stage.Count, Is.EqualTo("Guesses: 3"));

        Choose(stage, Choice.Again, Choice.Start);
        Assert.That((stage.Step, stage.Wizard.Guess, stage.Wizard.Tries), Is.EqualTo((Step.Asking, 500, 1)));
    }

    [TestCase(Choice.Higher)]
    [TestCase(Choice.Lower)]
    public void ItNeverAsksForANumberThatWasTurnedDown(Choice always)
    {
        var stage = Asking();
        var asked = new HashSet<int>();
        while (stage.Step == Step.Asking)
        {
            Assert.That(asked.Add(stage.Wizard.Guess), Is.True, $"it asked for {stage.Wizard.Guess} twice");
            Choose(stage, always);
        }
        Assert.That(stage.Step, Is.EqualTo(Step.Stuck));
        Assert.That(ChoicesOn(stage), Is.EqualTo(new[] { Choice.Again }));
    }

    [Test]
    public void ASecondTapOnTheTitleDoesNotAnswerTheFirstGuess()
    {
        var stage = Asking();
        stage.Advance(0.1f);

        Assert.That(stage.Choose(Choice.Yes), Is.False);
        Assert.That(stage.Step, Is.EqualTo(Step.Asking));
    }

    [Test]
    public void AChoiceFromAnotherScreenDoesNothing()
    {
        var stage = Asking();
        stage.Advance(1f);

        Assert.That(stage.Choose(Choice.Again), Is.False);
        Assert.That(stage.Choose(Choice.Start), Is.False);
        Assert.That(stage.Wizard.Tries, Is.EqualTo(1));
    }

    [Test]
    public void EveryScreenShowsTheButtonsItAnswersTo()
    {
        Assert.That(ChoicesOn(New()), Is.EqualTo(new[] { Choice.Start }));
        var stage = Asking();
        Assert.That(ChoicesOn(stage), Is.EqualTo(new[] { Choice.Lower, Choice.Higher, Choice.Yes }));
        Choose(stage, Choice.Yes);
        Assert.That(ChoicesOn(stage), Is.EqualTo(new[] { Choice.Again }));
    }

    [Test]
    public void TheRingKeepsOnlyTheNumbersThatFitTheAnswers()
    {
        var stage = Asking();
        Choose(stage, Choice.Higher, Choice.Lower);
        stage.Advance(1f);

        // Above 500 and below 750.
        Assert.That(stage.Low, Is.EqualTo(0.5f).Within(0.001f));
        Assert.That(stage.High, Is.EqualTo(0.749f).Within(0.001f));

        Choose(stage, Choice.Yes);
        stage.Advance(1f);
        Assert.That((stage.Low, stage.High), Is.EqualTo((0.624f, 0.625f)));
    }

    private static IEnumerable<Choice> ChoicesOn(Stage stage) => stage.Buttons.Select(button => button.Choice);
}
