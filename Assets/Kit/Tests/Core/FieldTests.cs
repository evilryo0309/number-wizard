using Kit;
using NUnit.Framework;

public class FieldTests
{
    [TestCase(960f, 540f, false, 960f, 540f)]
    [TestCase(1440f, 900f, false, 864f, 540f)]
    [TestCase(1024f, 768f, false, 760f, 540f)]
    [TestCase(3440f, 1080f, false, 1200f, 540f)]
    [TestCase(390f, 844f, true, 390f, 844f)]
    [TestCase(360f, 640f, true, 427.5f, 760f)]
    [TestCase(768f, 1024f, true, 570f, 760f)]
    public void TheFieldTakesTheShapeOfTheWindow(float width, float height, bool tall, float fieldWidth, float fieldHeight)
    {
        var field = Field.Fit(width, height);

        Assert.That((field.Tall, field.Width, field.Height), Is.EqualTo((tall, fieldWidth, fieldHeight)));
    }
}
