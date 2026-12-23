using System.Globalization;
using System.Text.RegularExpressions;

namespace Calculator.Core;

public static class InputParser
{
    // Mehrdeutigkeitsschutz nur für Punkt-Eingaben: eine punktierte Zahl mit genau drei
    // Nachkommastellen und ein bis drei signifikanten Vorkommastellen (führende Nullen
    // bleiben unberücksichtigt; z. B. "1.000", "01.000", "-12.500") ist im deutschsprachigen
    // Kontext nicht von einer Tausendergruppierung unterscheidbar und wird abgelehnt, statt
    // still um den Faktor 1000 falsch interpretiert zu werden. Komma-Eingaben sind dagegen
    // eindeutig: Komma ist in dieser deutschen Anwendung immer das Dezimaltrennzeichen,
    // daher werden Komma-Dezimalzahlen wie "1,000" oder "3,141" niemals abgelehnt.
    // Die Prüfung erfolgt vor der Komma-Normalisierung nur gegen die Original-Eingabe.
    private static readonly Regex AmbiguousThousandsPattern = new(
        @"^[+-]?0*[1-9]\d{0,2}\.\d{3}$",
        RegexOptions.Compiled | RegexOptions.CultureInvariant);

    /// <summary>
    /// Parst eine Zahleneingabe. Komma ist eindeutig Dezimaltrennzeichen; Punkt wird
    /// zusätzlich als technisch übliches Dezimaltrennzeichen akzeptiert (invariantes
    /// Parsing nach Normalisierung); gemischte Trennzeichen sind ungültig.
    /// Umgebender Whitespace wird getrimmt. Tausendergruppierung wird nicht
    /// unterstützt; tausenderähnliche Punktformen wie "1.000" oder "-12.500" werden
    /// abgelehnt, eindeutige Punktdezimalzahlen wie "0.001" oder "1.0000" bleiben gültig.
    /// </summary>
    public static bool TryParseNumber(string? input, out decimal value)
    {
        value = 0m;
        if (string.IsNullOrWhiteSpace(input))
        {
            return false;
        }

        var trimmed = input.Trim();
        if (trimmed.Contains('.') && trimmed.Contains(','))
        {
            // Gemischte Dezimaltrennzeichen sind nicht eindeutig interpretierbar.
            return false;
        }

        if (trimmed.Contains('.') && AmbiguousThousandsPattern.IsMatch(trimmed))
        {
            return false;
        }

        var normalized = trimmed.Replace(',', '.');

        // Explizit enges NumberStyles-Set statt NumberStyles.Number: nur umgebender
        // Whitespace, ein führendes Vorzeichen und der Dezimalpunkt sind erlaubt.
        // Dadurch sind trailing signs (z. B. "12,500-"), Tausendergruppierung und
        // Exponenten ungültig und können den Mehrdeutigkeitsschutz nicht umgehen.
        const NumberStyles styles =
            NumberStyles.AllowLeadingWhite
            | NumberStyles.AllowTrailingWhite
            | NumberStyles.AllowLeadingSign
            | NumberStyles.AllowDecimalPoint;
        return decimal.TryParse(normalized, styles, CultureInfo.InvariantCulture, out value);
    }
}
