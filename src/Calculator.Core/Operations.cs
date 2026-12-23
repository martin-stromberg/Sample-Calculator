namespace Calculator.Core;

public enum Operation
{
    Add,
    Subtract,
    Multiply,
    Divide
}

public static class Operations
{
    /// <summary>
    /// Löst eine Operationseingabe auf: Symbole (+, -, *, /) und Aliasse
    /// (plus, minus, mal, geteilt), Groß-/Kleinschreibung irrelevant.
    /// </summary>
    public static bool TryParseOperation(string? input, out Operation operation)
    {
        operation = default;
        if (input is null)
        {
            return false;
        }

        switch (input.Trim().ToLowerInvariant())
        {
            case "+":
            case "plus":
                operation = Operation.Add;
                return true;
            case "-":
            case "minus":
                operation = Operation.Subtract;
                return true;
            case "*":
            case "mal":
                operation = Operation.Multiply;
                return true;
            case "/":
            case "geteilt":
                operation = Operation.Divide;
                return true;
            default:
                return false;
        }
    }
}
