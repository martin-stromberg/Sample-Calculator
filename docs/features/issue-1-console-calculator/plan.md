# Umsetzungsplan: Konsolen-Taschenrechner mit den vier Grundrechenarten

**Quelle:** GitHub-Issue #1, `requirement.md`
**Branch:** `issue-1-console-calculator`
**Basis:** `inventory.md`, `inventory/infrastruktur.md`
**Art:** Planung ohne Implementierung. Alle Entscheidungen sind getroffen; es gibt keine offenen Punkte.

---

## 1. Scope-Klärung

### Verarbeitungseinheit

**Eine Berechnung** besteht aus: erste Zahl, eine Operation, zweite Zahl → ein Ergebnis. Die Verarbeitungseinheit ist der einzelne Rechendurchlauf. Nach jedem Durchlauf startet die Anwendung eine neue Berechnung in derselben Sitzung; die Sitzung endet erst durch die Beendigungseingabe `ende` (oder durch Ende des Eingabestroms).

### Auslöser

Manueller Start der Konsolenanwendung (`dotnet run` bzw. Aufruf der kompilierten EXE). Keine Parameter, keine Dateien, keine externen Trigger. Die Anwendung führt den Nutzer per Eingabeaufforderungen (Prompts) in einer einfachen Wiederholschleife durch den Dialog.

### Wirkung

- Ausgabe des Rechenergebnisses in der Konsole (stdout); danach beginnt der nächste Rechendurchlauf.
- Die Beendigungseingabe `ende` ist an jeder Eingabeaufforderung zulässig (getrimmt, Groß-/Kleinschreibung irrelevant) und beendet das Programm mit Exit-Code `0`. Ende des Eingabestroms (EOF) wird ebenfalls als reguläres Ende gewertet, damit nicht-interaktive Aufrufe nicht hängen.
- Bei Division durch Null oder ungültiger Eingabe: verständliche Fehlermeldung in der Konsole, Abbruch nur des aktuellen Rechendurchlaufs und erneuter Beginn der Schleife — **kein unbehandelter Absturz** (keine Exception-Stacktraces für den Nutzer).
- Reguläre Beendigung endet mit Exit-Code `0`.

### Umgang mit nicht vorhandenen Objekten

Nicht relevant bzw. trivial geklärt: Die Anwendung hat keine persistenten Objekte, keine Dateien, keine Datenbank, keine externen Ressourcen. Es kann nichts „fehlen". Eingaben, die nicht als Zahl/Operation interpretierbar sind, werden als ungültige Eingabe behandelt (Fehlermeldung, neuer Rechendurchlauf) — nicht als Absturz.

### Scope-Entscheidungen (bewusst, begründet)

| # | Entscheidung | Begründung | Status |
|---|--------------|------------|--------|
| S1 | **Wiederholschleife bis zur Beendigungseingabe `ende`** | Die Anforderung lässt offen, ob das Programm nach einem Ergebnis endet. Da wiederholtes Rechnen eine naheliegende Nutzererwartung an einen Taschenrechner ist, wird sie nicht ohne Anwenderbestätigung ausgeschlossen. Die Schleife ist klein, bleibt vollständig in der Console-Schicht und berührt die fachliche Rechenlogik nicht. | Entschieden |
| S2 | **Technologie: .NET / C#** | Bestandsaufnahme: Workflows reagieren auf `.sln`/`.csproj` automatisch mit `dotnet test`; lokale SDK-/Runtime-Lage ist vollständig für .NET vorhanden; nichts spricht dagegen. | Entschieden |
| S3 | **Zielframework `net10.0`** (.NET 10, LTS) | .NET 10 ist das aktuelle LTS-Release. Lokal ist die Runtime 10.0.16 installiert und das SDK 11.0.101 baut `net10.0` ohne Nachinstallation. Ältere LTS-Runtimes (z. B. .NET 8) sind lokal nicht installiert. CI-Einordnung: Der Workflow hat kein `setup-dotnet`; `ubuntu-latest`-Runner bringen aktuelle .NET-SDKs vorinstalliert mit, die `net10.0` bauen können (neuere SDKs bauen ältere Zielframeworks). Kein `global.json`-Pinning, damit kein Konflikt mit der nicht gepinnten Runner-Version entsteht — Restrisiko siehe Risiken. | Entschieden |
| S4 | **Zahlentyp `decimal`** | Plangestaltung auf Basis der offenen Anforderung: „Zahlen" umfasst hier ganze Zahlen und Dezimalzahlen; `decimal` vermeidet binäre Gleitkomma-Artefakte bei typischen Taschenrechner-Eingaben (z. B. 0,1 + 0,2). | Entschieden |
| S5 | **Dezimaltrennzeichen: Punkt und Komma** werden beide akzeptiert | Plangestaltung auf Basis der offenen Anforderung; für deutschsprachige Nutzer ist Komma naheliegend, Punkt ist technisch üblich. Umsetzung kulturunabhängig über invariantes Parsing nach Normalisierung — unabhängig von der System-Locale des Nutzers. | Entschieden |
| S6 | **Operationseingabe: Symbol plus sprechende Aliasse** — `+`/`plus`, `-`/`minus`, `*`/`mal`, `/`/`geteilt` (Groß-/Kleinschreibung irrelevant) | Symbole allein sind für den ursprünglich offenen Punkt „Wie wird die Operation eingegeben?" die naheliegende Wahl; die deutschen Aliasse sind nahezu kostenlos (eine kleine Zuordnungstabelle) und verbessern die Bedienung, ohne die Architektur zu belasten. | Entschieden |
| S7 | **Minimale Fehlerbehandlung jetzt, keine Fehlerarchitektur** | Die Anforderung nennt umfassende Fehlerbehandlung als spätere Erweiterung; zugleich darf das Programm nicht unbehandelt abstürzen. Daher: genau zwei behandelte Fälle (ungültige Eingabe, Division durch Null) mit klarer Meldung; nur der aktuelle Rechendurchlauf wird verworfen und die Schleife beginnt erneut. Kein Fehlerbehandlungs-Framework, keine feldbasierte Retry-Logik innerhalb eines Durchlaufs, keine zentrale Exception-Hierarchie. | Entschieden |
| S8 | **Solution-Datei im Repository-Root** | Inventar: Die Workflow-Erkennung (`*.sln` im Root) und `dotnet test --nologo` ohne Pfadangabe lösen eine Solution im Root am zuverlässigsten auf. | Entschieden |

### Scope-Ausschlüsse

| Ausschluss | Status |
|---|---|
| Umfassende Fehlerbehandlungsarchitektur (feldbasierte Retry-Logik, Validierungsframework, Fehlerkatalog) | Ausgeschlossen, von der Anforderung ausdrücklich als spätere Erweiterung benannt |
| Weitere Rechenfunktionen (Potenz, Wurzel, Prozent etc.) | Ausgeschlossen, spätere Erweiterung |
| GUI, Web-UI, Parameter-/Batch-Modus | Ausgeschlossen, nicht angefordert |
| Lokalisierung der Ausgabetexte (Mehrsprachigkeit) | Ausgeschlossen; UI-Texte deutsch, einfach gehalten |
| Änderungen an den Workflows / CI-Anpassung | Ausgeschlossen — nicht nötig, die generische .NET-Erkennung greift automatisch |

**Kein Ausschluss und keine Scope-Frage ist offen.**

---

## 2. Architektur und Dateiliste

### Schichtenbild

Drei Projekte, eine Solution — Trennung von Rechenlogik, Bedienoberfläche und Tests:

```
Softwareschmiede.sln                  (Root — Solution, damit der Workflow .NET erkennt)
src/
  Calculator.Core/                    (Klassenbibliothek, net10.0 — fachliche Logik, keinerlei Konsolen-Abhängigkeit)
    Calculator.Core.csproj
    Operations.cs                     (Enum/Operationstyp + TryParseOperation inkl. Zuordnungstabelle Symbol/Alias → Operation)
    CalculatorEngine.cs               (Berechnung: Add, Subtract, Multiply, Divide; Divide wirft DivideByZeroException)
    InputParser.cs                    (Zahlen-Parsing mit Punkt/Komma)
  Calculator.Console/                 (Konsolenanwendung, net10.0 — einzige Schicht mit Console-I/O)
    Calculator.Console.csproj         (Projektverweis auf Calculator.Core)
    Program.cs                        (Dialogführung: Prompts, Wiederholschleife bis `ende`, Eingabe, Aufruf Engine, Ausgabe, Fehlerausgabe, Exit-Code)
tests/
  Calculator.Core.Tests/              (xUnit-Testprojekt, net10.0)
    Calculator.Core.Tests.csproj      (xunit, xunit.runner.visualstudio, Microsoft.NET.Test.Sdk, coverlet.collector aus dem Template; Projektverweis auf Core)
    CalculatorEngineTests.cs
    InputParserTests.cs
    OperationsTests.cs
```

Begründung der Aufteilung:

- **Core ohne Console-Abhängigkeit:** Rechenlogik und Parsing sind rein testbar — genau das verlangt die Anforderung („Tests von Anfang an") und die Erweiterbarkeit (spätere UIs, Fehlerbehandlung) ohne Umbau.
- **Console als dünne Schale:** Nur Ein-/Ausgabe und Dialogablauf inklusive Wiederholschleife; enthält keine Rechenlogik. Spätere Bedienkomfort-Erweiterungen (z. B. Menü) betreffen nur diese Schicht.
- **Tests nur gegen Core:** Die vier Operationen und das Parsing werden automatisiert geprüft; die Konsolen-Dialogführung wird über die reale CLI-End-to-End-Abnahme geprüft (siehe Abschnitt 5).

### Interaktionsdesign (festgelegt)

```
$ dotnet run --project src/Calculator.Console
Taschenrechner. Eingabe 'ende' beendet das Programm.
Erste Zahl: 12
Operation (+, -, *, /): *
Zweite Zahl: 3,5
Ergebnis: 42
Erste Zahl: ende
```

- Prompts auf `stdout`, Eingabe über `Console.ReadLine()`.
- Nach jeder Ergebnisausgabe beginnt die Schleife erneut mit `Erste Zahl:`. Die Beendigungseingabe `ende` ist an jeder Eingabeaufforderung zulässig; EOF wird als reguläres Ende gewertet.
- Ausgabeformat: `Ergebnis: <zahl>` — Dezimaldarstellung ohne erzwungene Nachkommastellen, ohne nicht-signifikante Nullen und ohne Exponentialschreibweise. Festlegung: `decimal.ToString("0.############################", CultureInfo.InvariantCulture)` (28 optionale Nachkommastellen, passend zur maximalen `decimal`-Skala); dadurch ist das Dezimaltrennzeichen der Punkt und z. B. `12 * 3,5` erscheint als `42` statt `42.0` — skriptbar/prüfbar und locale-unabhängig.
- Fehlerfälle: `Fehler: Ungültige Eingabe.` bzw. `Fehler: Division durch Null ist nicht möglich.` auf stderr; Ergebnisse und Prompts auf stdout. Nach der Fehlermeldung beginnt ein neuer Rechendurchlauf; es gibt keinen Exception-Stacktrace für den Nutzer.

### `.gitignore`

Ergänzung um die .NET-typischen Einträge `bin/`, `obj/` (sowie gängige Zusätze wie `TestResults/`), da laut Inventar sonst Build-Artefakte als untracked auftauchen. Die bestehende Zeile `issue.md` bleibt unverändert.

---

## 3. Implementierungsschritte

1. `.gitignore` um `bin/`/`obj/` (und `.vs/`, `TestResults/`) ergänzen.
2. Solution `Softwareschmiede.sln` im Root anlegen (`dotnet new sln --format sln -n Softwareschmiede`; `--format sln` ist nötig, weil das lokale SDK 11 sonst standardmäßig `.slnx` erzeugt, und `-n Softwareschmiede`, weil der Template-Standard sonst den GUID-artigen Verzeichnisnamen verwendet; die Workflow-Erkennung zählt `.slnx` nicht und findet die Projekte in `src/...` ohne Root-`.sln` nicht zuverlässig).
3. `Calculator.Core` anlegen (`dotnet new classlib -f net10.0 -n Calculator.Core -o src/Calculator.Core`, Template-Ballast entfernen) und zur Solution hinzufügen.
4. `Calculator.Console` anlegen (`dotnet new console -f net10.0 -n Calculator.Console -o src/Calculator.Console`), Projektverweis auf Core, zur Solution hinzufügen.
5. `Calculator.Core.Tests` anlegen (`dotnet new xunit -f net10.0 -n Calculator.Core.Tests -o tests/Calculator.Core.Tests`), Projektverweis auf Core, zur Solution hinzufügen.
6. Core implementieren:
   - `Operations.cs`: Operationstyp + `TryParseOperation` mit Zuordnung (`+`/`plus` → Add, `-`/`minus` → Subtract, `*`/`mal` → Multiply, `/`/`geteilt` → Divide), case-insensitiv, Trim.
   - `InputParser.cs`: `TryParseNumber` (Trim; akzeptiert `.` und `,` als Dezimaltrennzeichen, indem `,` vor dem Parsing zu `.` normalisiert wird; beide Trennzeichen gemischt sind ungültig; anschließend `decimal.TryParse(normalized, NumberStyles.Number, CultureInfo.InvariantCulture, out value)`; die Normalisierung ist nötig, weil invariantes Parsing Komma sonst als Tausendergruppierung interpretieren kann).
   - `CalculatorEngine.cs`: `Calculate(decimal a, Operation op, decimal b)`; Divide wirft bei `b == 0` `DivideByZeroException` (bewusst: die Console-Schicht fängt sie — die Engine selbst bleibt ehrlich und „schluckt" nichts).
7. `Program.cs` implementieren: Wiederholschleife mit drei Prompts je Rechendurchlauf; `ende` oder EOF → reguläres Programmende mit Exit-Code 0; bei ungültiger Zahl oder unbekannter Operation Fehlermeldung und Neubeginn der Schleife; `DivideByZeroException` fangen → Fehlermeldung und Neubeginn der Schleife; Erfolg → `Ergebnis: ...` und nächster Rechendurchlauf.
8. Unit-Tests gemäß Testplan (Abschnitt 4) schreiben.
9. Lokal bauen und testen: `dotnet test --nologo` im Root muss grün sein.
10. Reale CLI-End-to-End-Abnahme (Abschnitt 5) durchführen und Ergebnisse dokumentieren.
11. Dokumentation gemäß Abschnitt 6 erstellen.
12. Commits gemäß Repository-Regeln (Closing-Keyword `Closes #1` im Abschluss-Commit; schließt erst bei Promotion nach `main`, siehe Inventar).

---

## 4. Unit-Testplan (xUnit, nach Testklassen-Themen)

### `CalculatorEngineTests` — Rechenoperationen

- Addition: `2 + 3 = 5`; negative Zahlen; Kommazahlen (`0.1 + 0.2 = 0.3` — decimal-exakt).
- Subtraktion: `10 - 4 = 6`; Ergebnis negativ (`3 - 5 = -2`).
- Multiplikation: `6 * 7 = 42`; Multiplikation mit Kommazahl (`12 * 3.5 = 42`).
- Division: `10 / 4 = 2.5`; Division mit decimal-exaktem Ergebnis (`1 / 4 = 0.25`).
- Division durch Null: `Calculate(x, Divide, 0)` wirft `DivideByZeroException` (Assert.Throws).
- Theory-Tests (xUnit `[Theory]`/`[InlineData]`) für mehrere Operandenpaare pro Operation.

### `InputParserTests` — Zahlen- und Operations-Parsing

- Ganze Zahlen: `"42"` → 42m; negative: `"-7"` → -7m.
- Punkt-Dezimal: `"3.5"` → 3.5m.
- Komma-Dezimal: `"3,5"` → 3.5m.
- Ungültige Eingaben: `"abc"`, `""`, `"3.5.2"`, `"1,2,3"`, `"1,2.3"` (gemischte Trennzeichen) → Parsing schlägt fehl (Try-Pattern liefert `false`).
- Whitespace: `" 4 "` wird getrimmt akzeptiert.

### `OperationsTests` — Symbol- und Alias-Auflösung

- Symbole: `+`, `-`, `*`, `/` → korrekte Operation.
- Aliasse: `plus`, `minus`, `mal`, `geteilt` → korrekte Operation.
- Case-Insensitivität: `PLUS`, `Mal` → korrekte Operation.
- Unbekannt: `^`, `xyz`, `""` → Auflösung schlägt fehl.

**Abdeckung der Akzeptanzkriterien:** Jede der vier Operationen hat mindestens einen positiven Berechnungstest (Kriterium 3); alle Tests laufen automatisiert über `dotnet test` — lokal und in der PR-CI (Kriterium: Testbarkeit).

---

## 5. Reale CLI-End-to-End-Abnahme

Die Anwendung wird real gestartet (`dotnet run --project src/Calculator.Console` bzw. kompilierte EXE) und mit realer stdin-Eingabe gefüttert. Geprüft werden sichtbare Ausgabe (stdout und stderr getrennt oder kombiniert protokolliert) und Exit-Code. Ergebnisse werden in `docs/features/issue-1-console-calculator/test-results.md` dokumentiert.

### Akzeptanzszenarien (überprüfbar)

**A0 — Vollständiger Happy Path (Programmstart bis sichtbare Ausgabe und regulärem Ende):**
- Gegeben: kompilierte Anwendung, gestartet ohne Parameter.
- Eingabe: `12` ⏎ `*` ⏎ `3,5` ⏎ `ende` ⏎.
- Erwartet: Prompts erscheinen nacheinander; die Ausgabe enthält `Ergebnis: 42`; danach beginnt erkennbar ein neuer Durchlauf (`Erste Zahl:`); kein Fehler, kein Stacktrace; Exit-Code 0.

**A1 — Addition:** Eingabe `2` ⏎ `+` ⏎ `3` ⏎ `ende` ⏎ → Ausgabe enthält `Ergebnis: 5`, Exit-Code 0.

**A2 — Subtraktion:** Eingabe `10` ⏎ `-` ⏎ `4` ⏎ `ende` ⏎ → Ausgabe enthält `Ergebnis: 6`, Exit-Code 0.

**A3 — Multiplikation:** Eingabe `6` ⏎ `mal` ⏎ `7` ⏎ `ende` ⏎ (Alias statt Symbol) → Ausgabe enthält `Ergebnis: 42`, Exit-Code 0.

**A4 — Division:** Eingabe `10` ⏎ `/` ⏎ `4` ⏎ `ende` ⏎ → Ausgabe enthält `Ergebnis: 2.5`, Exit-Code 0.

**A5 — Division durch Null:** Eingabe `5` ⏎ `/` ⏎ `0` ⏎ `ende` ⏎ → Ausgabe enthält eine verständliche Fehlermeldung mit „Division durch Null", **kein** Exception-Stacktrace; danach beginnt ein neuer Durchlauf und `ende` beendet regulär mit Exit-Code 0.

**A6 — Ungültige Zahleneingabe:** Eingabe `abc` ⏎ `ende` ⏎ → Fehlermeldung zu ungültiger Eingabe, kein Stacktrace; danach beginnt ein neuer Durchlauf und `ende` beendet regulär mit Exit-Code 0.

**A7 — Ungültige Operation:** Eingabe `5` ⏎ `^` ⏎ `ende` ⏎ → Fehlermeldung zu ungültiger Operation, kein Stacktrace; danach beginnt ein neuer Durchlauf und `ende` beendet regulär mit Exit-Code 0.

**A8 — Komma- und Punkt-Eingabe gleichwertig:** Eingabe `1,5` ⏎ `+` ⏎ `1.5` ⏎ `ende` ⏎ → Ausgabe enthält `Ergebnis: 3`, Exit-Code 0 — Nachweis, dass beide Trennzeichen in ein und derselben Berechnung akzeptiert werden.

**A9 — Wiederholschleife:** Eingabe `2` ⏎ `+` ⏎ `3` ⏎ `10` ⏎ `-` ⏎ `4` ⏎ `ende` ⏎ → in einem einzigen Programmstart erscheinen zuerst `Ergebnis: 5` und danach `Ergebnis: 6`; reguläres Ende mit Exit-Code 0.

Hinweis zur Durchführung: Unter Windows-Bash stdin pro Szenario per Pipe (z. B. `printf` mit den Zeilen in der angegebenen Reihenfolge) oder interaktive Eingabe; die Szenarien A0–A9 werden einzeln ausgeführt und die reale Ausgabe protokolliert (Sichtprüfung).

---

## 6. Dokumentationsplan

Gemäß `todo.md` (Schritte 12–12c), in der Implementierungsphase:

1. **`docs/help/`**: Benutzerdokumentation der Konsolenanwendung — Start, Dialogablauf mit Wiederholschleife, Beendigungseingabe `ende`, akzeptierte Operatoren und Aliasse, Dezimaltrennzeichen, Fehlerfälle, Exit-Code.
2. **`README.md`** aktualisieren: Projektstruktur, Build- und Testanleitung (`dotnet test`), Nutzung der Anwendung.
3. **`docs/RELEASE_NOTES.md`**: Eintrag für die Initialanlage des Taschenrechners (vier Grundrechenarten, Konsolen-Dialog, Tests).
4. Keine separate Architektur-Doku — die Struktur ist klein genug und wird in README/`docs/help/` erklärt.

---

## 7. Risiken

| Risiko | Einordnung | Gegenmaßnahme |
|---|---|---|
| CI-Runner (`ubuntu-latest`) hat kein SDK, das `net10.0` bauen/ausführen kann | Gering: Das bei der Planprüfung aktuelle Ubuntu-26.04-Runner-Image `20261214.36.1` führt .NET SDK 10.0.x und 11.0.101 vorinstalliert. Ohne `setup-dotnet` ist die Version nicht gepinnt und das Image kann sich ändern — bewusst so belassen, um keinen Konflikt mit einer gepinnten `global.json` zu erzeugen. | Falls der PR-Check daran scheitert: in einem Folgeschritt den Workflow um `actions/setup-dotnet` mit `dotnet-version: 10.x` ergänzen (das installiert SDK und passende Runtime). Beobachtung über den ersten PR-Check. |
| Kulturabhängige Konsolen-/Parsing-Effekte (Locale des Nutzers) | Klein: Parsing ist invariant festgelegt, Prompts sind statische Texte. | Tests für Punkt- und Komma-Eingabe; Abnahme A8. |
| decimal-Overflow bei extrem großen Eingaben | Klein und akzeptiert: ein Overflow würde eine Exception werfen, die nicht in den zwei behandelten Fehlerfällen liegt. | Bewusst kein Ausbau (Scope-Entscheidung S7); als bekannte Grenze in `docs/help/` erwähnen. |
| Division mit nicht abbrechender Dezimaldarstellung (z. B. 1/3) | Kein Fehler: `decimal` rundet auf 28–29 Stellen; Ergebnis ist numerisch korrekt im decimal-Rahmen. | Keine Rundungslogik einbauen; Ausgabe ungerundet. |
| Erkennungs-Glob der Workflows greift nicht rekursiv | Entkräftet durch S8: Solution liegt im Root und ist der zuverlässige Auslöser. | Lokal `dotnet test --nologo` im Root verifizieren (identisch zum CI-Aufruf). |

---

## 8. Offene Punkte

Keine.
