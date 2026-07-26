# Contributing to Foxhole Combat Lab

Thank you for helping improve the simulator.

## Good contributions

- corrections backed by current Foxhole 1.65 sources;
- new vehicle, weapon, or ammunition profiles;
- tests for penetration, armour wear, reload timing, and duel outcomes;
- UI and accessibility improvements;
- careful translations for Russian, English, or Simplified Chinese;
- documentation of assumptions and known model limitations.

## Before opening a pull request

1. Create a focused branch.
2. Keep game-data changes separate from simulation-engine changes when
   practical.
3. Add or update a deterministic test for every mechanics change.
4. Cite the relevant Official Foxhole Wiki page or another reproducible source.
5. Run:

   ```powershell
   dotnet build .\FoxholeCombatLab.sln -c Release
   dotnet run --project .\tests\FoxholeCombatSim.Tests -c Release
   dotnet run --project .\tests\FoxholeCombatSim.Desktop.Tests -c Release
   ```

## Data quality

Every tank profile should retain its source URL, game version, and verification
date. If a value is inferred rather than directly published, state that clearly
in code comments or the pull request.

## Style

- Target .NET 8.
- Treat warnings as errors.
- Prefer immutable domain records and deterministic calculations.
- Keep UI text in all three localization dictionaries.
- Do not commit `bin`, `obj`, local settings, generated reports, or credentials.

## Pull requests

Describe what changed, why it improves the model, which assumptions were made,
and which checks were run. Screenshots are welcome for visible WPF changes.
