# Release Notes

## Initialanlage: Konsolen-Taschenrechner

### Neu

- Vier Grundrechenarten: Addition, Subtraktion, Multiplikation und Division.
- Konsolen-Dialog mit Wiederholschleife für mehrere Berechnungen in einer Sitzung; `ende` beendet das Programm.
- Zahlen können mit Dezimalpunkt oder Dezimalkomma eingegeben werden.
- Grundlegende robuste Fehlerbehandlung bei ungültigen Zahlen oder Operationen, Division durch Null und Ergebnis-Überlauf — ohne unbehandelten Programmabsturz.

### Qualitätssicherung

- xUnit-Tests für Rechenlogik, Zahlen-Parsing und Operationsauflösung; lokaler Nachweis: 68/68 Tests erfolgreich.
- CI-Nachweis: PR-CI und Staging-Pre-Release führen `dotnet build --nologo` vor `dotnet test --nologo` aus; ein Fehler bricht den jeweiligen Lauf ab.
