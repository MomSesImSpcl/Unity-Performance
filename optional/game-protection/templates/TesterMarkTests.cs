using NUnit.Framework;

/// <summary>Edit Mode tests of <see cref="TesterMark"/>. Put them into an <c>Editor</c> folder.</summary>
public sealed class TesterMarkTests
{
    /// <summary>Only digits count, so that no name and no damaged file ends up on the screen.</summary>
    /// <param name="text">The text.</param>
    /// <returns>Whether it is a number.</returns>
    [TestCase("482915", ExpectedResult = true)]
    [TestCase("0042", ExpectedResult = true)]
    [TestCase("123456789", ExpectedResult = true)]
    [TestCase("123", ExpectedResult = false)]
    [TestCase("1234567890", ExpectedResult = false)]
    [TestCase("Anna", ExpectedResult = false)]
    [TestCase("4829 5", ExpectedResult = false)]
    [TestCase("<b>4829</b>", ExpectedResult = false)]
    [TestCase("٤٨٢٩", ExpectedResult = false)] // digits of another script
    [TestCase("", ExpectedResult = false)]
    [TestCase(null, ExpectedResult = false)]
    public bool IsNumber(string text) => TesterMark.IsNumber(text);

    /// <summary>Common screens, wide and narrow.</summary>
    private static readonly (int, int)[] Screens = { (1920, 1080), (3440, 1440), (1280, 800), (1080, 2400), (720, 1600), (1000, 1000) };

    /// <summary>The numbers repeat in both directions. So every cutout of half the picture contains a whole one if the distance and one number fit into it.</summary>
    /// <param name="screen">Size of the screen.</param>
    /// <param name="digits">Length of the number.</param>
    [Test]
    public void CutoutsKeepANumber([ValueSource(nameof(Screens))] (int width, int height) screen, [Values(4, 6, 7, 9)] int digits)
    {
        (int width, int height) = screen;
        int font = TesterMark.FontSize(width, height, digits);
        Assert.LessOrEqual(width / TesterMark.PerAxis + font * TesterMark.DigitWidth * digits, width / 2f);
        Assert.LessOrEqual(height / TesterMark.PerAxis + font * 1.3f, height / 2f);
    }
}
