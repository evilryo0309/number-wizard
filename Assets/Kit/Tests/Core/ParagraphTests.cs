using System.Linq;
using Kit;
using NUnit.Framework;

public class ParagraphTests
{
    /// <summary>Chinese characters are two wide and all others one.</summary>
    private static string[] Lines(string text, float widest) =>
        Paragraph.Wrap(text, widest, part => part.Sum(letter => letter > '\u2E80' ? 2 : 1))
            .Select(line => text.Substring(line.Start, line.Length)).ToArray();

    [Test]
    public void AShortTextIsOneLine() => Assert.That(Lines("the door", 20f), Is.EqualTo(new[] { "the door" }));

    [Test]
    public void EnglishBreaksBetweenWordsAndDropsTheSpace() =>
        Assert.That(Lines("the door is locked", 9f), Is.EqualTo(new[] { "the door", "is locked" }));

    [Test]
    public void AWordThatIsTooLongIsCut() =>
        Assert.That(Lines("a fingerprint", 6f), Is.EqualTo(new[] { "a", "finger", "print" }));

    [Test]
    public void ChineseBreaksAnywhereButKeepsACommaAndABracketWithTheirWord()
    {
        Assert.That(Lines("半夜漲潮開船", 8f), Is.EqualTo(new[] { "半夜漲潮", "開船" }));
        Assert.That(Lines("半夜漲潮，開船", 8f), Is.EqualTo(new[] { "半夜漲", "潮，開船" }));
        Assert.That(Lines("兩個字〈越獄〉", 8f), Is.EqualTo(new[] { "兩個字", "〈越獄〉" }));
    }

    [Test]
    public void AnEmptyTextIsOneEmptyLine() => Assert.That(Lines("", 8f), Is.EqualTo(new[] { "" }));

    [TestCase(10f, 10f)]
    [TestCase(8f, 8f)]
    public void ALineThatIsALittleTooWideIsMadeSmaller(float widest, float size)
    {
        var fitted = Paragraph.Fit("0123456789", 10f, 7f, widest, Measure);

        Assert.That((fitted.Size, fitted.Lines.Count), Is.EqualTo((size, 1)));
    }

    [Test]
    public void ALineThatWouldBeTooSmallToReadKeepsItsSizeAndTakesMoreLines()
    {
        var (size, lines) = Paragraph.Fit("pick a number", 10f, 7f, 7f, Measure);

        Assert.That(size, Is.EqualTo(10f));
        Assert.That(lines.Select(line => (line.Start, line.Length)), Is.EqualTo(new[] { (0, 6), (7, 6) }));
    }

    [Test]
    public void ALineThatWrapsLeavesNoWordOnItsOwn()
    {
        var (_, lines) = Paragraph.Fit("aaaa bbbb cccc d", 10f, 9f, 14f, Measure);

        Assert.That(lines.Select(line => (line.Start, line.Length)), Is.EqualTo(new[] { (0, 9), (10, 6) }));
    }

    /// <summary>Every character is a tenth of the size of the font.</summary>
    private static float Measure(string text, float size) => text.Length * size / 10f;
}
