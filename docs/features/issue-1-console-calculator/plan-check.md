# Planprüfung: Konsolen-Taschenrechner mit den vier Grundrechenarten

**Status: Plan vollständig**

**Prüfdatum:** 2026-12-22  
**Branch:** `issue-1-console-calculator`  
**Ergebnis:** Nach den in dieser Prüfung direkt vorgenommenen Präzisierungen enthält `plan.md` keine verbleibende fachliche, technische oder testbezogene Lücke. Es wurde keine Implementierung im Repository erzeugt.

---

## 1. Geprüfte Unterlagen und Stellen

- `requirement.md:23-37` — vier Grundrechenarten, Konsolen-Ein-/Ausgabe, Erweiterbarkeit, Tests.
- `requirement.md:41-44` — Akzeptanzkriterien.
- `requirement.md:53-58` — ausdrücklich offene Punkte: Zahlentyp/Dialogführung/Operationseingabe/Fehlerverhalten/Technologie/Programmende oder Schleife.
- `inventory.md:23-25` — noch kein Anwendungscode; automatische .NET-Erkennung der Workflows.
- `inventory.md:31-35` — `.gitignore` ohne `bin/`/`obj/`.
- `inventory.md:41-46` — lokales SDK 11.0.101 sowie Runtimes 10.0.16/11.0.1; `net10.0` lokal baubar.
- `inventory.md:50-55,59-63` — keine Technologievorgabe, Root-Solution als zuverlässiger CI-Auslöser, `.gitignore`- und Zielframework-Konsequenzen.
- `inventory/infrastruktur.md:9-17` — PR-CI auf `ubuntu-latest`, Erkennung über `*.sln`/`*.csproj`, `dotnet test --nologo`; nicht rekursiver Glob.
- `inventory/infrastruktur.md:34-40` — Staging-/Main-Modell und spätes Schließen von Issue #1.
- `inventory/infrastruktur.md:42-46` — kein `setup-dotnet`, keine Versionspinning-Infrastruktur.
- `.github/workflows/pr-ci.yml:27-35` — tatsächlicher CI-Erkennungs- und Testbefehl, deckt sich mit der Infrastruktur-Aufnahme.
- `issue.md:14-21` — Originalauftrag und leerer Ausgangszustand.
- `plan.md` vollständig, insbesondere Scope (`plan.md:10-54`), Architektur (`plan.md:58-108`), Implementierungsschritte (`plan.md:111-129`), Unit-Tests (`plan.md:132-158`), reale CLI-E2E-Abnahme (`plan.md:161-191`), Dokumentation (`plan.md:194-201`) und Risiken (`plan.md:205-214`).

## 2. Bewertung der Lifecycle-Anforderungen

| Prüfpunkt | Ergebnis | Nachweis |
|---|---|---|
| Vollständiger, überprüfbarer Happy Path | Erfüllt | A0 umfasst Start ohne Parameter, vollständige Eingabe, sichtbare Ausgabe, erneuten Schleifenbeginn, Beendigung und Exit-Code (`plan.md:168-171`). |
| Reale CLI-E2E-Abnahme | Erfüllt | Reale Ausführung mit stdin, stdout/stderr und Exit-Code ist vorgesehen; Ergebnisdokumentation ist eindeutig platziert (`plan.md:164`). A0–A9 enthalten konkrete Eingaben und Erwartungen (`plan.md:168-191`). |
| Alle vier Grundrechenarten fachlich abgedeckt | Erfüllt | Engine-Tests für Addition, Subtraktion, Multiplikation, Division und Division durch Null (`plan.md:134-140`); zusätzlich E2E A1–A4 (`plan.md:173-179`). |
| Unit-Testbedarf | Erfüllt | Tests für Berechnung, Zahlen-Parsing und Operationsauflösung (`plan.md:132-158`). |
| Scope-Klärung | Erfüllt | Verarbeitungseinheit, Auslöser, Wirkung, Fehlerverhalten und Ausschlüsse sind konkret (`plan.md:12-54`). |
| Keine unbestätigten riskanten Scope-Ausschlüsse | Erfüllt nach Korrektur | Der ursprüngliche Ausschluss der Wiederholschleife wurde entfernt; die Schleife ist nun Scope (`plan.md:14,18,23,35,123,189`). Die verbleibenden Ausschlüsse sind entweder ausdrücklich spätere Erweiterungen oder eindeutig nicht angefordert (`plan.md:48-52`). |
| Technische Konsistenz mit CI | Erfüllt nach Korrektur | Root-Solution als zuverlässiger Auslöser (`plan.md:65,115`); identischer lokaler und CI-Befehl `dotnet test --nologo` (`plan.md:125,214`). |
| Technische Konsistenz mit lokalem .NET | Erfüllt | `net10.0` passt zu lokaler Runtime 10.0.16 und SDK 11.0.101 (`inventory.md:41-46`; `plan.md:37`). |
| Dokumentations- und Abschlussbedarf | Erfüllt | `docs/help/`, README, Release Notes sowie `Closes #1` sind eingeplant (`plan.md:127-128,194-201`). |

## 3. Während der Prüfung direkt korrigierte Planlücken

1. **Unzulässiger Scope-Ausschluss „ein Durchlauf pro Start"**  
   `requirement.md:58` lässt Programmende oder Schleife ausdrücklich offen. Wiederholtes Rechnen ist bei einem Taschenrechner eine naheliegende Nutzererwartung; ein Ausschluss ohne Anwenderbestätigung wäre daher nicht zulässig gewesen. Da die Dialogführung in `requirement.md:54` ebenfalls offen ist, war keine fachliche Rückfrage nötig. Der Plan wurde auf eine einfache Wiederholschleife bis zur Beendigungseingabe `ende` umgestellt (`plan.md:14,18,23,35,74,86,102,123`). A9 prüft mehrere Berechnungen in einem Programmstart (`plan.md:189`).

2. **Inkonsistentes Fehler- und Exit-Verhalten**  
   Die ursprünglichen Exit-1-Szenarien passten nicht zur neuen Wiederholschleife. Der Plan legt nun fest: Fehler verwerfen nur den aktuellen Durchlauf, die Schleife beginnt erneut, reguläres Ende erfolgt mit Exit-Code 0 (`plan.md:23-25,41,104,123,181-185`).

3. **Falsche Darstellung von Plangestaltungen als Auftragsvorgaben**  
   `decimal` sowie Punkt/Komma waren nicht ausdrücklich im Auftrag vorgegeben, sondern zulässige Entscheidungen auf Basis offener Anforderungen (`requirement.md:53`). Die Begründungen sind nun korrekt als Plangestaltung markiert (`plan.md:38-39`).

4. **Solution-Erzeugung war technisch unzureichend**  
   Das lokale SDK 11 erzeugt bei `dotnet new sln` standardmäßig `.slnx`; außerdem würde ohne `-n` der GUID-artige Verzeichnisname verwendet. Beides wurde durch `dotnet new sln --format sln -n Softwareschmiede` präzisiert (`plan.md:115`). Die Korrektur wurde per SDK-Hilfe und temporärer Template-Probe verifiziert.

5. **Projekterzeugung ohne Ausgabepfade war nicht eindeutig ausführbar**  
   Die Template-Kommandos enthalten nun `-n` und `-o` für `src/Calculator.Core`, `src/Calculator.Console` und `tests/Calculator.Core.Tests` (`plan.md:116-118`).

6. **Dezimalausgabe war nicht mit den erwarteten Beispielen kompatibel**  
   Eine temporäre .NET-Probe zeigte: `12m * 3.5m` wird mit Standardformatierung als `42.0` ausgegeben, während die Abnahme `42` erwartet. Der Plan legt nun eine invariante benutzerdefinierte `decimal`-Formatierung ohne nicht-signifikante Nullen und ohne Exponentialschreibweise fest (`plan.md:103`).

7. **Komma-Parsing benötigte eine exakte Normalisierung**  
   Invariantes `decimal`-Parsing kann Komma als Tausendergruppierung interpretieren. Der Plan schreibt nun die Normalisierung von `,` zu `.`, den Ausschluss gemischter Trennzeichen und die konkrete `decimal.TryParse`-Form vor (`plan.md:121`). Ein gemischter Fehlerfall ist zusätzlich im Unit-Testplan enthalten (`plan.md:148`).

8. **Unklare stdout/stderr- und Akzeptanzformulierungen**  
   Fehler sind nun eindeutig auf stderr, Ergebnisse und Prompts auf stdout festgelegt (`plan.md:104`). A8 enthält keine Alternativformulierung mehr, sondern genau eine Berechnung mit beiden Dezimaltrennzeichen (`plan.md:187`).

9. **CI-Risiko war zu unscharf beschrieben**  
   Das aktuelle offizielle Ubuntu-26.04-Runner-Image `20261214.36.1` wurde extern geprüft (`actions/runner-images`, `Ubuntu2604-Readme.md`, Abschnitt „.NET Tools"); es enthält .NET SDK 10.x und 11.0.101. Das Risiko ist weiterhin wegen veränderlicher Runner-Images dokumentiert, aber mit konkretem Stand und korrekter `setup-dotnet`-Fallback-Maßnahme versehen (`plan.md:210`).

10. **Kleine Konsistenz- und Usability-Präzisierungen**  
    Beendigungshinweis im Interaktionsbeispiel (`plan.md:93`), klare Trennung von Operations-Parsing und Zahlen-Parsing (`plan.md:69-71,120-121`), Template-Abhängigkeit `coverlet.collector` (`plan.md:77`) und eindeutiger Ablageort für E2E-Ergebnisse (`plan.md:164`) wurden ergänzt.

## 4. Verbleibende Lücken

Keine.

## 5. Nicht blockierende Beobachtungen

- `inventory.md:4` nennt als Aufnahmedatum `2025-12-22`; `issue.md:5` und das Systemdatum der Prüfung nennen `2026-12-22`. Das ist eine Datumsinkonsistenz der Bestandsaufnahme, beeinflusst aber die Planungsentscheidungen nicht.
- `decimal`-Overflow bei extrem großen Werten bleibt als kleine, dokumentierte Grenze akzeptiert (`plan.md:212`). Das ist vertretbar, weil umfassende Fehlerbehandlung in `requirement.md:56` ausdrücklich späterer Ausbau ist; es ist kein versteckter Scope-Ausschluss.
- Die CI-.NET-Verfügbarkeit bleibt wegen veränderlicher `ubuntu-latest`-Images ein beobachtetes Restrisiko, aber aktuell nachgewiesen und mit konkreter Fallback-Maßnahme versehen (`plan.md:210`).
