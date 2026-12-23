using System.Globalization;
using Calculator.Core;

namespace Calculator.Core.Tests;

public class CalculatorEngineAdditionTests
{
    [Theory]
    [InlineData("2", "3", "5")]
    [InlineData("-2", "-3", "-5")]
    [InlineData("-5", "3", "-2")]
    [InlineData("0.1", "0.2", "0.3")]
    public void Calculate_Addition_ReturnsSum(string a, string b, string expected)
    {
        var result = CalculatorEngine.Calculate(Parse(a), Operation.Add, Parse(b));

        Assert.Equal(Parse(expected), result);
    }

    private static decimal Parse(string value) => decimal.Parse(value, CultureInfo.InvariantCulture);
}

public class CalculatorEngineSubtractionTests
{
    [Theory]
    [InlineData("10", "4", "6")]
    [InlineData("3", "5", "-2")]
    public void Calculate_Subtraction_ReturnsDifference(string a, string b, string expected)
    {
        var result = CalculatorEngine.Calculate(Parse(a), Operation.Subtract, Parse(b));

        Assert.Equal(Parse(expected), result);
    }

    private static decimal Parse(string value) => decimal.Parse(value, CultureInfo.InvariantCulture);
}

public class CalculatorEngineMultiplicationTests
{
    [Theory]
    [InlineData("6", "7", "42")]
    [InlineData("12", "3.5", "42")]
    public void Calculate_Multiplication_ReturnsProduct(string a, string b, string expected)
    {
        var result = CalculatorEngine.Calculate(Parse(a), Operation.Multiply, Parse(b));

        Assert.Equal(Parse(expected), result);
    }

    private static decimal Parse(string value) => decimal.Parse(value, CultureInfo.InvariantCulture);
}

public class CalculatorEngineDivisionTests
{
    [Theory]
    [InlineData("10", "4", "2.5")]
    [InlineData("1", "4", "0.25")]
    public void Calculate_Division_ReturnsQuotient(string a, string b, string expected)
    {
        var result = CalculatorEngine.Calculate(Parse(a), Operation.Divide, Parse(b));

        Assert.Equal(Parse(expected), result);
    }

    [Fact]
    public void Calculate_DivisionByZero_ThrowsDivideByZeroException()
    {
        Assert.Throws<DivideByZeroException>(() => CalculatorEngine.Calculate(5m, Operation.Divide, 0m));
    }

    private static decimal Parse(string value) => decimal.Parse(value, CultureInfo.InvariantCulture);
}

public class CalculatorEngineOverflowTests
{
    [Theory]
    [InlineData(Operation.Add)]
    [InlineData(Operation.Subtract)]
    [InlineData(Operation.Multiply)]
    public void Calculate_ResultBeyondDecimalRange_ThrowsOverflowException(Operation operation)
    {
        var second = operation == Operation.Subtract ? decimal.MinValue : decimal.MaxValue;

        Assert.Throws<OverflowException>(() => CalculatorEngine.Calculate(decimal.MaxValue, operation, second));
    }
}
