using Calculator.Core;

namespace Calculator.Core.Tests;

public class OperationsSymbolTests
{
    [Theory]
    [InlineData("+", Operation.Add)]
    [InlineData("-", Operation.Subtract)]
    [InlineData("*", Operation.Multiply)]
    [InlineData("/", Operation.Divide)]
    public void TryParseOperation_Symbol_ResolvesOperation(string input, Operation expected)
    {
        Assert.True(Operations.TryParseOperation(input, out var operation));
        Assert.Equal(expected, operation);
    }
}

public class OperationsAliasTests
{
    [Theory]
    [InlineData("plus", Operation.Add)]
    [InlineData("minus", Operation.Subtract)]
    [InlineData("mal", Operation.Multiply)]
    [InlineData("geteilt", Operation.Divide)]
    public void TryParseOperation_Alias_ResolvesOperation(string input, Operation expected)
    {
        Assert.True(Operations.TryParseOperation(input, out var operation));
        Assert.Equal(expected, operation);
    }
}

public class OperationsCaseInsensitivityTests
{
    [Theory]
    [InlineData("PLUS", Operation.Add)]
    [InlineData("Mal", Operation.Multiply)]
    public void TryParseOperation_MixedCase_ResolvesOperation(string input, Operation expected)
    {
        Assert.True(Operations.TryParseOperation(input, out var operation));
        Assert.Equal(expected, operation);
    }
}

public class OperationsUnknownInputTests
{
    [Theory]
    [InlineData("^")]
    [InlineData("xyz")]
    [InlineData("")]
    public void TryParseOperation_UnknownInput_ReturnsFalse(string input)
    {
        Assert.False(Operations.TryParseOperation(input, out _));
    }

    [Fact]
    public void TryParseOperation_NullInput_ReturnsFalse()
    {
        Assert.False(Operations.TryParseOperation(null, out _));
    }
}
