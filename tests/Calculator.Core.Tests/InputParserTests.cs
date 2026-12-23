using Calculator.Core;

namespace Calculator.Core.Tests;

public class InputParserIntegerTests
{
    [Fact]
    public void TryParseNumber_IntegerInput_ReturnsTrueWithValue()
    {
        Assert.True(InputParser.TryParseNumber("42", out var value));
        Assert.Equal(42m, value);
    }

    [Fact]
    public void TryParseNumber_NegativeInteger_ReturnsTrueWithValue()
    {
        Assert.True(InputParser.TryParseNumber("-7", out var value));
        Assert.Equal(-7m, value);
    }
}

public class InputParserDecimalTests
{
    [Fact]
    public void TryParseNumber_PointDecimal_ReturnsTrueWithValue()
    {
        Assert.True(InputParser.TryParseNumber("3.5", out var value));
        Assert.Equal(3.5m, value);
    }

    [Fact]
    public void TryParseNumber_CommaDecimal_ReturnsTrueWithValue()
    {
        Assert.True(InputParser.TryParseNumber("3,5", out var value));
        Assert.Equal(3.5m, value);
    }
}

public class InputParserInvalidInputTests
{
    [Theory]
    [InlineData("abc")]
    [InlineData("")]
    [InlineData("3.5.2")]
    [InlineData("1,2,3")]
    [InlineData("1,2.3")]
    public void TryParseNumber_InvalidInput_ReturnsFalse(string input)
    {
        Assert.False(InputParser.TryParseNumber(input, out _));
    }

    [Fact]
    public void TryParseNumber_NullInput_ReturnsFalse()
    {
        Assert.False(InputParser.TryParseNumber(null, out _));
    }
}

public class InputParserAmbiguousThousandsTests
{
    [Theory]
    [InlineData("1.000")]
    [InlineData("3.141")]
    [InlineData("12.500")]
    [InlineData("999.999")]
    [InlineData("01.000")]
    [InlineData("0001.000")]
    [InlineData("123.456")]
    [InlineData("-12.500")]
    public void TryParseNumber_AmbiguousThousandsLikeDotInput_ReturnsFalse(string input)
    {
        Assert.False(InputParser.TryParseNumber(input, out _));
    }

    [Theory]
    [InlineData("12,500-")]
    [InlineData("12,500+")]
    [InlineData("1.000-")]
    [InlineData("01.000-")]
    [InlineData("12-")]
    [InlineData("12+")]
    [InlineData("5-")]
    public void TryParseNumber_TrailingSignInput_ReturnsFalse(string input)
    {
        Assert.False(InputParser.TryParseNumber(input, out _));
    }

    [Fact]
    public void TryParseNumber_LeadingNegativeDecimal_RemainsAccepted()
    {
        Assert.True(InputParser.TryParseNumber("-12,5", out var value));
        Assert.Equal(-12.5m, value);
    }

    [Theory]
    [InlineData("0.001", "0.001")]
    [InlineData("000.001", "0.001")]
    [InlineData("1234.567", "1234.567")]
    [InlineData("01234.567", "1234.567")]
    [InlineData("50000.001", "50000.001")]
    [InlineData("1.0000", "1")]
    [InlineData("3,5", "3.5")]
    [InlineData("1,000", "1")]
    [InlineData("1,001", "1.001")]
    [InlineData("3,141", "3.141")]
    [InlineData("999,999", "999.999")]
    [InlineData("-12,500", "-12.5")]
    [InlineData("12,500", "12.5")]
    public void TryParseNumber_UnambiguousDecimalInput_ReturnsTrueWithValue(string input, string expected)
    {
        Assert.True(InputParser.TryParseNumber(input, out var value));
        Assert.Equal(decimal.Parse(expected, System.Globalization.CultureInfo.InvariantCulture), value);
    }
}

public class InputParserWhitespaceTests
{
    [Fact]
    public void TryParseNumber_SurroundingWhitespace_IsTrimmedAndAccepted()
    {
        Assert.True(InputParser.TryParseNumber(" 4 ", out var value));
        Assert.Equal(4m, value);
    }
}
