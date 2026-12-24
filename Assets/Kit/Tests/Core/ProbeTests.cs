using Kit;
using NUnit.Framework;

public class ProbeTests
{
    private enum Pick { Go }

    [Test]
    public void AButtonIsWrittenWithItsPlaceOnTheScreen()
    {
        var view = View.Fit(200f, 100f, 100f, 100f);
        var button = new Button<Pick>(Pick.Go, "say \"go\"", new Zone(0f, 25f, 10f, 10f));

        Assert.That(Probe.Buttons(new[] { button }, view), Is.EqualTo("[{\"choice\":\"Go\",\"label\":\"say \\\"go\\\"\",\"x\":0.2500,\"y\":0.2500}]"));
    }

    [Test]
    public void ALineBreakStaysInsideTheQuotes() => Assert.That(Probe.Quote("a\nb"), Is.EqualTo("\"a\\nb\""));

    [Test]
    public void TheFieldTellsItsSize() => Assert.That(Probe.Size(Field.Fit(865f, 346f)), Is.EqualTo("\"width\":865.0,\"height\":346.0"));
}
