# Sample-Calculator

Testrepository für automatisierte Aufgabenbearbeitung.

Dieses Repository ist eine Sandbox: Die Anwendung (ein einfacher Taschenrechner) wird vollständig durch automatisierte Orchestrierung über Issues entstehen und wachsen. Infrastruktur (CI/Pre-Release) ist vorgegeben; der gesamte Anwendungscode entsteht ausschließlich durch die orchestrierte Bearbeitung von Issues.

## Workflow

- `main` — stabiler Stand (Promotion erfolgt manuell, niemals automatisiert)
- `staging` — Integrationsbranch; Pull Requests gehen gegen `staging`
- Push auf `staging` erzeugt nach erfolgreichen Tests automatisch ein Pre-Release
