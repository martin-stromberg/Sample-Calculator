# Taschenrechner (Konsole) — Benutzerhilfe

Ein einfacher Konsolen-Taschenrechner für die vier Grundrechenarten: Addition, Subtraktion,
Multiplikation und Division von je zwei Zahlen.

## Starten

- Mit dem .NET SDK aus dem Quellverzeichnis:

  ```
  dotnet run --project src/Calculator.Console
  ```

- Oder direkt über die kompilierte Anwendung `Calculator.Console.exe` (ohne Parameter).

Beim Start erscheint ein kurzer Begrüßungshinweis, danach beginnt der Dialog.

## Dialogablauf

Das Programm fragt der Reihe nach ab:

1. **Erste Zahl** — z. B. `12` oder `3,5`
2. **Operation** — z. B. `+` (siehe unten)
3. **Zweite Zahl**

Danach erscheint das Ergebnis, z. B.:

```
Ergebnis: 15,5
```

Anschließend beginnt automatisch eine **neue Berechnung** — Sie können beliebig viele
Rechnungen hintereinander ausführen, ohne das Programm neu zu starten.

## Beenden

- Geben Sie an **jeder beliebigen Eingabeaufforderung** das Wort `ende` ein
  (Groß-/Kleinschreibung egal, Leerzeichen drumherum werden ignoriert).
- Alternativ endet das Programm auch, wenn der Eingabestrom geschlossen wird
  (EOF, z. B. Strg+Z unter Windows bzw. Strg+D unter Linux) — praktisch bei
  automatisierten Aufrufen.

Das Programm endet dann regulär mit Exit-Code `0`.

## Rechenoperationen

| Rechnenart      | Symbol | Alias (Wort) |
|-----------------|--------|--------------|
| Addition        | `+`    | `plus`       |
| Subtraktion     | `-`    | `minus`      |
| Multiplikation  | `*`    | `mal`        |
| Division        | `/`    | `geteilt`    |

Symbole und Wörter können beliebig gemischt verwendet werden; Groß-/Kleinschreibung
ist egal.

## Zahlenformat

- Zahlen werden als **Dezimalzahlen** verarbeitet. Das **Komma** ist das eindeutige
  Dezimaltrennzeichen: `3,5`, aber auch `3,141` oder `1,000` sind gültige
  Dezimalzahlen und werden niemals abgelehnt. Der **Punkt** wird als technisch
  übliches Dezimaltrennzeichen zusätzlich akzeptiert: `3.5` bedeutet dasselbe wie `3,5`.
- Ein führendes Vorzeichen (`+`/`-`) ist erlaubt; Leerzeichen am Anfang und Ende werden
  ignoriert.
- **Keine Tausendertrennzeichen**: Bitte Zahlen ohne Tausenderpunkte eingeben
  (`1000` statt `1.000`).
- **Schutzregel bei mehrdeutigen Punkt-Eingaben:** Eine Zahl mit Punkt, genau drei
  Nachkommastellen und ein bis drei Vorkommastellen — z. B. `1.000` oder `12.500` —
  ist nicht von einer Tausendergruppierung unterscheidbar und wird daher **abgelehnt**,
  statt still falsch interpretiert zu werden. Verwenden Sie in diesem Fall entweder
  das **Dezimalkomma** (`1,000` meint eindeutig eins) oder lassen Sie den
  **Tausenderpunkt weg** (`1000` meint tausend). Eindeutige Punkt-Dezimalzahlen wie
  `0.001` oder `1.0000` (vier Nachkommastellen) bleiben gültig.
- Gemischte Trennzeichen in einer Zahl (`1.234,5`) sind ungültig.

## Fehlerverhalten

- **Ungültige Eingabe:** Erkennt das Programm eine Zahl oder Operation nicht, meldet es
  den Fehler verständlich und **fragt nur die fehlerhafte Eingabe erneut ab** — bereits
  korrekt eingegebene Werte bleiben erhalten, Sie müssen nicht von vorn beginnen.
- **Division durch Null** ist nicht möglich; es erscheint eine Fehlermeldung und danach
  beginnt eine neue Berechnung.
- **Zu große Ergebnisse (Überlauf):** Liegt ein Ergebnis außerhalb des darstellbaren
  Zahlenbereichs, erscheint eine entsprechende Fehlermeldung; danach beginnt eine neue
  Berechnung.
- In keinem dieser Fälle stürzt das Programm ab.

## Ausgabeformat

Das Ergebnis wird mit **Dezimalkomma** ausgegeben (z. B. `15,5`) und wird **nicht
gerundet**: Es werden bis zu 28 Nachkommastellen in voller Dezimalgenauigkeit gezeigt,
sofern die Division nicht aufgeht (z. B. `0,3333333333333333333333333333` für 1 ÷ 3).

## Grenzen

- Pro Berechnung genau zwei Zahlen und eine Operation — keine Klammern, keine
  Kettenrechnungen, keine Operatorpräzedenz.
- Zahlenbereich bis ca. ±7,9 × 10^28 (technisch: .NET `decimal`); Ergebnisse jenseits
  dieser Grenze (zu große bzw. betragsmäßig zu große negative Werte) führen zur
  Überlauf-Meldung. Sehr kleine Werte nahe null sind dagegen kein Problem — sie werden
  mit voller Dezimalgenauigkeit verarbeitet.
- Keine Tausendertrennzeichen, keine wissenschaftliche Schreibweise (z. B. `1e10`).
- Kein Speichern von Ergebnissen; jede Berechnung steht für sich.
