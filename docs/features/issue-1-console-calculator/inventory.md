# Bestandsaufnahme: Konsolen-Taschenrechner (Issue #1)

**Branch:** `issue-1-console-calculator` (basiert auf `origin/staging`)
**Datum der Aufnahme:** 2026-12-22 (Repository-Zeitangaben: 22.12., Commit fb47164)
**Art:** Faktenbestand vor jeder Implementierung. Keine Bewertung, kein Plan.

## Detaildokumente

- [Infrastruktur: Workflows, Branches, Releases](inventory/infrastruktur.md)

## 1. Repository-Grundlagen (Fakten)

| Fakt | Beleg |
|------|-------|
| Genau **ein Commit** im gesamten Repository: `fb47164 chore: Infrastruktur-Basis — README und CI-/Pre-Release-Workflows (kein Anwendungscode)` | `git log` |
| Getrackte Dateien: nur `.github/workflows/pr-ci.yml`, `.github/workflows/staging-release.yml`, `README.md` | `git ls-files` |
| Lokal vorhandene Branches: `main`, `staging`, `issue-1-console-calculator`; Remote: `origin/main` (HEAD), `origin/staging` | `git branch -a` |
| Alle drei Branches stehen auf demselben einzigen Commit; es existiert keine Divergenz | `git log` |
| Tag `v0.1.0-pre.1` existiert (lokal und auf origin) — der Pre-Release-Workflow ist also bereits einmal durchgelaufen | `git tag`, `git ls-remote --tags` |

## 2. Anwendungscode (Fakt)

- **Es existiert kein Anwendungscode.** Keine `.sln`, keine `.csproj`, kein `src/`, kein `tests/`, keine `package.json`, keine Python-Projektdateien.
- Konsequenz: Die Testschritte beider Workflows fallen aktuell in den Bootstrap-Zweig („No recognizable project structure yet – nothing to test") und gelten als bestanden, ohne dass etwas getestet wird.
- Sobald eine `*.sln`/`*.csproj` im Repository liegt, schaltet die Erkennung in beiden Workflows auf `dotnet test --nologo` um — die CI-Infrastruktur für .NET ist damit bereits vorgesehen, ein zusätzliches Setup (`actions/setup-dotnet`) ist im Workflow **nicht** vorhanden; der Workflow verlässt sich auf das auf `ubuntu-latest` vorinstallierte .NET.

## 3. Untracked / nicht committete Dateien (Fakt, unverändert belassen)

| Datei/Verzeichnis | Zustand |
|---|---|
| `.gitignore` | untracked, Inhalt: exakt eine Zeile `issue.md` |
| `issue.md` | untracked (durch `.gitignore` ignoriert); enthält die Aufgabenbeschreibung inkl. Verweis auf Issue #1 und Branch `staging` |
| `docs/` | untracked; enthält ausschließlich `docs/features/issue-1-console-calculator/` mit `requirement.md`, `todo.md` und dieser Bestandsaufnahme |

Konsequenz: Die Workflow-Dokumente (`requirement.md` etc.) sind noch nicht versioniert; ein Planungs-/Arbeitscommit steht noch aus. `.gitignore` ignoriert nur `issue.md` — **keine** .NET-typischen Einträge (`bin/`, `obj/`). Bei .NET-Implementierung würden Build-Artefakte ungewollt als untracked auftauchen, sofern `.gitignore` nicht ergänzt wird.

## 4. Lokale .NET-Situation (schnell geprüft, Fakt)

| Komponente | Stand |
|---|---|
| .NET SDK | **11.0.101** (`C:\Program Files\dotnet\sdk`) — einziges installiertes SDK |
| Runtimes `Microsoft.NETCore.App` | **10.0.16** und **11.0.1** |
| Runtimes `Microsoft.AspNetCore.App` | 10.0.16, 11.0.1 (für eine Konsolenanwendung irrelevant) |
| Ältere LTS-Runtimes (z. B. .NET 8) | **nicht installiert** |

Konsequenz: Ein Projekt mit Zielframework `net10.0` oder `net11.0` ließe sich lokal direkt bauen und testen. Ein Zielframework `net8.0` wäre lokal nicht ohne Weiteres lauffähig (Runtime fehlt). Auf dem CI-Runner (`ubuntu-latest`) ist unabhängig davon ein eigenes .NET vorinstalliert; welche Version, steht nicht im Workflow und ist nicht Teil dieser Aufnahme.

## 5. Technologiebezogene Randbedingungen (Fakten aus den vorhandenen Artefakten)

- Die Kundenanforderung legt **keine Programmiersprache/Technologie fest** (`requirement.md`, Abschnitt „Annahmen / Offenes").
- Die Workflows sind technologiegenerisch (Node.js, .NET, Python) — sie schreiben keine Technologie vor, reagieren aber auf `.sln`/`.csproj` mit `dotnet test`.
- Implikation für .NET als Technologie: `dotnet test` ohne Pfadangabe erwartet die Projekt-/Solutiondatei im Repository-Root bzw. findet sie per Erkennung — die Workflow-Erkennung prüft `*.sln *.csproj **/*.csproj`; der Testlauf selbst (`dotnet test --nologo`) löst am besten eine **Solution-Datei im Root** auf. Bei mehreren Projekten ohne `.sln` im Root wäre das Verhalten nicht eindeutig.
- Der Pre-Release-Workflow erzeugt bei **jedem** Push auf `staging` nach erfolgreichem Testlauf ein Pre-Release mit Tag-Schema `v0.1.0-pre.<run_number>`; Tags `v0.1.0-pre.*` werden zur Ermittlung der Commit-Liste herangezogen.
- PRs gehen gemäß README gegen `staging`; Promotion nach `main` erfolgt manuell.
- Konsole als einzige Bedienoberfläche laut Anforderung; eine GUI-relevante Infrastruktur existiert nicht.

## 6. Kurzimplikationen (kein Plan, nur Konsequenzen der Fakten)

1. Es gibt nichts Bestehendes, das erweitert oder kompatibel gehalten werden müsste — der gesamte Anwendungscode entsteht neu.
2. Die Test-Infrastruktur greift automatisch, sobald .NET-Projektdateien existieren; eine Solution im Root ist der nahtloseste Weg.
3. `.gitignore` müsste für .NET-Build-Artefakte (`bin/`, `obj/`) ergänzt werden, sonst verschmutzt der Arbeitsstand.
4. Lokale SDK-/Runtime-Lage spricht für `net10.0`/`net11.0` als Zielframework; ältere Zielframeworks erfordern lokale Nachinstallation.
5. Fehlerbehandlung (z. B. Division durch Null) ist laut Anforderung ausdrücklich **nicht** Teil dieses ersten Schritts; der vorhandene Bestand enthält dazu nichts.
