# Anforderung: Konsolen-Taschenrechner mit den vier Grundrechenarten

**Quelle:** GitHub-Issue #1 „Initialanlage: Konsolen-Taschenrechner mit den vier Grundrechenarten"
**Aufgaben-ID:** 15441a8d-6adb-400d-aef2-a67e53b0436a
**Branch:** issue-1-console-calculator

## Anforderungstyp

Feature-Wunsch (neue Funktionalität / Initialanlage)

## Ausgangslage

- Das Repository ist bis auf die Infrastruktur (Workflows) leer; die Anwendung existiert noch nicht.
- Dies ist die erste fachliche Aufgabe in diesem Repository.
- Es gibt noch keine Anwendungsstruktur, keine Rechenlogik, keine Tests und keine Bedienoberfläche.

## Ziel

Ein einfacher Taschenrechner entsteht als Konsolenanwendung. Der Nutzer gibt zwei Zahlen und die gewünschte Rechenoperation ein; das Ergebnis wird in der Konsole ausgegeben. Der Grundaufbau ist so gestaltet, dass spätere Erweiterungen darauf aufsetzen können.

## Fachliche Anforderungen

1. **Rechenoperationen:** Die Anwendung unterstützt die vier Grundrechenarten für jeweils zwei Zahlen:
   - Addition
   - Subtraktion
   - Multiplikation
   - Division
2. **Eingabe über Konsole:** Der Nutzer gibt über die Konsole ein:
   - die erste Zahl,
   - die zweite Zahl,
   - die gewünschte Operation.
3. **Ausgabe:** Das Ergebnis der Berechnung wird in der Konsole ausgegeben.
4. **Erweiterbarkeit:** Der Aufbau der Anwendung dient als saubere Grundlage für spätere Erweiterungen, insbesondere:
   - weitere Rechenfunktionen,
   - Fehlerbehandlung,
   - verbesserte Bedienung.
5. **Tests:** Tests für die Rechenoperationen sind von Anfang an Bestandteil der Anforderung.

## Akzeptanzkriterien

1. Die Anwendung lässt sich über die Konsole bedienen: Eingabe von zwei Zahlen und einer Operation, Ausgabe des Ergebnisses.
2. Alle vier Grundrechenarten (Addition, Subtraktion, Multiplikation, Division) liefern für zwei eingegebene Zahlen das korrekte Ergebnis.
3. Für jede der vier Rechenoperationen existieren Tests, die die korrekte Berechnung prüfen.
4. Der Projektgrundaufbau ist so strukturiert, dass spätere Erweiterungen (neue Funktionen, Fehlerbehandlung, Bedienkomfort) ohne grundlegenden Umbau möglich sind.

## Nicht-funktionale Anforderungen

- **Wartbarkeit/Erweiterbarkeit:** Sauberer, übersichtlicher Grundaufbau als Basis für künftige Ausbaustufen.
- **Testbarkeit:** Rechenoperationen sind automatisiert testbar; Tests gehören von Beginn an zum Projekt.

## Annahmen / Offenes

- **Annahme:** „Zahlen" umfasst mindestens ganze Zahlen; ob und wie Gleitkommazahlen unterstützt werden, ist nicht explizit festgelegt.
- **Annahme:** Die Eingabereihenfolge (zwei Zahlen und Operation) kann in einem oder mehreren Schritten erfolgen; die genaue Dialogführung ist nicht spezifiziert.
- **Offen:** Wie die Operation eingegeben wird (z. B. Symbol `+`, `-`, `*`, `/` oder Auswahlmenü), ist nicht festgelegt.
- **Offen:** Verhalten bei Division durch Null und bei ungültigen Eingaben — eine Fehlerbehandlung ist ausdrücklich als spätere Erweiterung genannt und nicht Teil dieses ersten Schritts.
- **Offen:** Technologie/Programmiersprache ist in der Kundenanforderung nicht vorgegeben.
- **Offen:** Ob die Anwendung nach einem Ergebnis endet oder weitere Berechnungen in einer Schleife ermöglicht, ist nicht spezifiziert.
