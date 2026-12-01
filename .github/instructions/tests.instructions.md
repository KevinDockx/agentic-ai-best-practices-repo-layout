---
applyTo: "tests/**"
---
- xUnit. A test that proves an acceptance criterion gets `[Trait("AC", "OI-AC-nn")]` with an ID that
  exists in `docs/functional/specs/`. `scripts/check-specs.ps1` fails on missing or unknown IDs.
- Use the fakes in `Fakes.cs` and the builders in `TestData.cs`. Extend them instead of adding
  mocking libraries. Use `FixedTime` for dates.
- No Azure, no network, no emulators. Test service classes directly, not through the Functions host.
- Test names are sentences in snake case that describe the behavior.
- Never delete, skip, or weaken a test to make something pass. If a test is wrong, say so and ask.
