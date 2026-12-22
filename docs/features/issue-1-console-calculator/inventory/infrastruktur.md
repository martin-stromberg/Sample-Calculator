# Detailbestand: Infrastruktur (Workflows, Branches, Releases)

Rein faktische Aufnahme der vorhandenen Infrastruktur. Quelle: die einzigen getrackten Dateien `.github/workflows/pr-ci.yml`, `.github/workflows/staging-release.yml`, `README.md` sowie Git-Zustand.

## 1. Workflow `.github/workflows/pr-ci.yml` („PR CI")

| Aspekt | Fakt |
|---|---|
| Trigger | `pull_request` auf Branch `staging` |
| Permissions | `contents: read` |
| Job | `tests` auf `ubuntu-latest` |
| Schritte | Checkout (`actions/checkout@v4`), dann ein einziger generischer Shell-Schritt „Detect project type and run tests" |
| .NET-Erkennung | `ls *.sln *.csproj **/*.csproj` trifft zu → `dotnet test --nologo` (ohne `setup-dotnet`-Schritt, ohne Restore-/Build-Vorlauf — `dotnet test` macht das implizit) |
| Fallback | Ohne erkennbare Projektstruktur: `::notice::` und Erfolg — der Check gilt im Bootstrap-Zustand als bestanden |
| Node/Python | Ebenfalls erkannt (`package.json` → `npm test`; `pyproject.toml`/`requirements.txt`/`tests/` → `pytest`) — für dieses Issue nicht relevant |

Konsequenz für .NET-Tests: Sobald eine `.sln` oder `.csproj` committet wird, läuft `dotnet test` im PR-Check automatisch. Der Erkennungs-Glob `**/*.csproj` greift in Bash ohne `globstar` nicht rekursiv — faktisch zählen Dateien im Root und eine Ebene darunter; eine `.sln` im Root ist der zuverlässige Auslöser.

## 2. Workflow `.github/workflows/staging-release.yml` („Pre-Release")

| Aspekt | Fakt |
|---|---|
| Trigger | `push` auf `staging` |
| Concurrency | Gruppe `staging-release`, `cancel-in-progress: false` (läuft seriell, bricht nicht ab) |
| Permissions | `contents: write` |
| Jobs | `tests` (identischer generischer Erkennungsschritt wie in PR CI) → `prerelease` (`needs: tests`) |
| Release-Erzeugung | `gh release create` mit `GH_TOKEN: ${{ github.token }}`, `--prerelease`, `--target` = Push-Commit |
| Tag-Schema | `v0.1.0-pre.${{ github.run_number }}` |
| Release-Body | Commit-Liste seit dem letzten `v0.1.0-pre.*`-Tag (`git tag -l ... --sort=-creatordate`), sonst die letzten 10 Commits |
| Explizit nicht enthalten (Kommentar im Workflow) | kein semantic-release, kein Backmerge-Handling, kein Asset-Repair |

Konsequenz: Jeder Merge des Issue-Branches in `staging` erzeugt automatisch ein Pre-Release, sofern der Testlauf erfolgreich ist. Im Bootstrap-Zustand gilt der Test trivial als grün — auch dann wird ein Release erzeugt (ausdrücklich so kommentiert: „der Nachweis der Kette soll nicht vom Anwendungscode abhängen"). Der Tag `v0.1.0-pre.1` belegt, dass diese Kette bereits einmal funktioniert hat.

## 3. Branch- und Release-Modell (Fakten aus `README.md` und Git)

- `main` — stabiler Stand; Promotion erfolgt **manuell, niemals automatisiert** (README).
- `staging` — Integrationsbranch; Pull Requests gehen gegen `staging`.
- Arbeitsbranch für dieses Issue: `issue-1-console-calculator`, aktuell auf demselben Commit wie `staging` und `main` (`fb47164`).
- `issue.md` (untracked, git-ignoriert) nennt als Branch der Aufgabe `staging` — konsistent zum README-Modell: Der Feature-Branch wird nach `staging` gemergt.
- Laut globaler Commit-Regelung schließt ein `Closes #1` im Commit das Issue erst, wenn der Stand den Default-Branch (`main`) erreicht — bei diesem Staging-Modell also erst bei der manuellen Promotion.

## 4. Was die Infrastruktur nicht abdeckt (Fakten)

- Kein Linting/Formatting-Check (z. B. `dotnet format`), kein Coverage-Upload, kein Build-Artefakt-Upload.
- Kein `actions/setup-dotnet` — die .NET-Version auf dem Runner ist nicht gepinnt; eine `global.json` existiert nicht.
- Keine Branch-Protection-Regeln im Repository erkennbar (nicht Bestand der vorhandenen Dateien; nicht geprüft, da Servereinstellung).
