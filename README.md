# Sample-Calculator

Testrepository für automatisierte Aufgabenbearbeitung.

Dieses Repository ist eine Sandbox: Die Anwendung (ein einfacher Taschenrechner) wird vollständig durch automatisierte Orchestrierung über Issues entstehen und wachsen. Infrastruktur (CI/Pre-Release) ist vorgegeben; der gesamte Anwendungscode entsteht ausschließlich durch die orchestrierte Bearbeitung von Issues.

## Workflow

- `main` — stabiler Stand (Promotion erfolgt manuell, niemals automatisiert)
- `staging` — Integrationsbranch; Pull Requests gehen gegen `staging`
- Push auf `staging` erzeugt nach erfolgreichen Tests automatisch ein Pre-Release

## Projektstruktur

- `Softwareschmiede.sln` — Solution
- `src/Calculator.Core` — Rechenlogik der vier Grundrechenarten
- `src/Calculator.Console` — Konsolenanwendung (Dialogführung)
- `tests/Calculator.Core.Tests` — Tests der Rechenoperationen

## Voraussetzungen

- .NET 10 kompatibles SDK

## Build und Tests

```
dotnet build --nologo
dotnet test --nologo
```

## Start

```
dotnet run --project src/Calculator.Console
```

## Bedienung

Das Programm fragt nacheinander die erste Zahl, die Operation (`+`, `-`, `*`, `/` bzw. die Wort-Aliasse) und die zweite Zahl ab und gibt das Ergebnis aus. Danach beginnt automatisch eine neue Berechnung. Das Programm wird beendet, indem an einer beliebigen Eingabeaufforderung das Wort `ende` eingegeben wird.

Ausführliche Hilfe: [docs/help/calculator-console.md](docs/help/calculator-console.md)
