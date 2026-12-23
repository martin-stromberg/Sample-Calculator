using System.Globalization;
using Calculator.Core;

Console.WriteLine("Taschenrechner. Eingabe 'ende' beendet das Programm.");

while (true)
{
    var first = PromptNumber("Erste Zahl: ");
    if (first is null)
    {
        return 0; // EOF oder 'ende' — reguläres Ende
    }

    var operation = PromptOperation("Operation (+, -, *, /): ");
    if (operation is null)
    {
        return 0;
    }

    var second = PromptNumber("Zweite Zahl: ");
    if (second is null)
    {
        return 0;
    }

    try
    {
        var result = CalculatorEngine.Calculate(first.Value, operation.Value, second.Value);
        var formatted = result.ToString("0.############################", CultureInfo.InvariantCulture).Replace('.', ',');
        Console.WriteLine($"Ergebnis: {formatted}");
    }
    catch (DivideByZeroException)
    {
        Console.Error.WriteLine("Fehler: Division durch Null ist nicht möglich.");
    }
    catch (OverflowException)
    {
        Console.Error.WriteLine("Fehler: Das Ergebnis liegt außerhalb des darstellbaren Zahlenbereichs.");
    }
}

static decimal? PromptNumber(string text)
{
    while (true)
    {
        var input = Prompt(text);
        if (input is null)
        {
            return null;
        }

        if (InputParser.TryParseNumber(input, out var value))
        {
            return value;
        }

        Console.Error.WriteLine("Fehler: Ungültige Zahl. Bitte eine Zahl ohne Tausendertrennzeichen eingeben (z. B. 12 oder 3,5). Dezimalzahlen können mit Komma eingegeben werden; tausenderähnliche Punktformen wie 1.000 werden abgelehnt.");
    }
}

static Operation? PromptOperation(string text)
{
    while (true)
    {
        var input = Prompt(text);
        if (input is null)
        {
            return null;
        }

        if (Operations.TryParseOperation(input, out var operation))
        {
            return operation;
        }

        Console.Error.WriteLine("Fehler: Ungültige Operation. Gültig sind +, -, *, / oder die Wörter plus, minus, mal, geteilt.");
    }
}

static string? Prompt(string text)
{
    Console.Write(text);
    var input = Console.ReadLine();
    if (input is null || string.Equals(input.Trim(), "ende", StringComparison.OrdinalIgnoreCase))
    {
        return null;
    }

    return input;
}
