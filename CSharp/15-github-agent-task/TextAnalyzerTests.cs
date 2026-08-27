using System.Linq;
using Xunit;

public sealed class TextAnalyzerTests
{
    private readonly TextAnalyzer _analyzer = new();

    [Theory]
    [InlineData("", 0)]
    [InlineData("   ", 0)]
    [InlineData("One sentence without punctuation", 1)]
    [InlineData("First. Second! Third?", 3)]
    [InlineData("Really?!! Yes...", 2)]
    public void CountSentences_ReturnsExpected(string text, int expected)
    {
        Assert.Equal(expected, _analyzer.CountSentences(text));
    }

    [Theory]
    [InlineData("", 0d)]
    [InlineData("   ", 0d)]
    [InlineData("hello", 5d)]
    [InlineData("hi there", 3.5d)]
    [InlineData("Hello, world!", 5d)]
    [InlineData("a bb cccc", 2.33d)]
    [InlineData("123 456", 0d)]
    public void AverageWordLength_ReturnsExpected(string text, double expected)
    {
        Assert.Equal(expected, _analyzer.AverageWordLength(text));
    }

    [Theory]
    [InlineData("", 0)]
    [InlineData("   ", 0)]
    [InlineData("single", 1)]
    [InlineData("word word word", 1)]
    public void EstimateReadingTimeMinutes_HandlesShortText(string text, int expected)
    {
        Assert.Equal(expected, _analyzer.EstimateReadingTimeMinutes(text));
    }

    [Theory]
    [InlineData(200, 1)]
    [InlineData(201, 2)]
    [InlineData(400, 2)]
    [InlineData(401, 3)]
    public void EstimateReadingTimeMinutes_RoundsUp(int wordCount, int expected)
    {
        var text = string.Join(' ', Enumerable.Repeat("word", wordCount));

        Assert.Equal(expected, _analyzer.EstimateReadingTimeMinutes(text));
    }

    [Fact]
    public void TopWords_IsCaseInsensitive()
    {
        var result = _analyzer.TopWords("Copilot copilot COPILOT agent", 2);

        Assert.Equal(new[] { ("copilot", 3), ("agent", 1) }, result);
    }

    [Fact]
    public void TopWords_BreaksTiesAlphabetically()
    {
        var result = _analyzer.TopWords("beta alpha gamma beta alpha gamma", 3);

        Assert.Equal(new[] { ("alpha", 2), ("beta", 2), ("gamma", 2) }, result);
    }

    [Fact]
    public void TopWords_IgnoresPunctuation()
    {
        var result = _analyzer.TopWords("Hello, world! Hello... world? Agents.", 2);

        Assert.Equal(new[] { ("hello", 2), ("world", 2) }, result);
    }

    [Fact]
    public void TopWords_ReturnsAllWordsWhenNIsLargerThanVocabulary()
    {
        var result = _analyzer.TopWords("one two", 10);

        Assert.Equal(new[] { ("one", 1), ("two", 1) }, result);
    }

    [Theory]
    [InlineData("", 3)]
    [InlineData("   ", 3)]
    [InlineData("some text", 0)]
    [InlineData("some text", -1)]
    public void TopWords_ReturnsEmptyForEmptyTextOrNonPositiveN(string text, int n)
    {
        Assert.Empty(_analyzer.TopWords(text, n));
    }

    [Theory]
    [InlineData("", 0)]
    [InlineData("single", 1)]
    [InlineData("  two words  ", 2)]
    public void CountWords_ReturnsExpected(string text, int expected)
    {
        Assert.Equal(expected, _analyzer.CountWords(text));
    }

    [Fact]
    public void CountCharacters_HonoursWhitespaceFlag()
    {
        Assert.Equal(0, _analyzer.CountCharacters(""));
        Assert.Equal(9, _analyzer.CountCharacters("two words"));
        Assert.Equal(8, _analyzer.CountCharacters("two words", includeWhitespace: false));
    }
}

