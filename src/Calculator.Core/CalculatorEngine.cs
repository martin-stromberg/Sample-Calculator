namespace Calculator.Core;

public static class CalculatorEngine
{
    public static decimal Calculate(decimal a, Operation operation, decimal b)
    {
        return operation switch
        {
            Operation.Add => a + b,
            Operation.Subtract => a - b,
            Operation.Multiply => a * b,
            Operation.Divide => Divide(a, b),
            _ => throw new ArgumentOutOfRangeException(nameof(operation), operation, null)
        };
    }

    private static decimal Divide(decimal a, decimal b)
    {
        if (b == 0m)
        {
            throw new DivideByZeroException("Division durch Null ist nicht möglich.");
        }

        return a / b;
    }
}
