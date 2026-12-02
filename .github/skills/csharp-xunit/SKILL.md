---
name: csharp-xunit
description: Write focused xUnit tests that follow this repository's acceptance-criteria traceability rules.
license: MIT
---

# xUnit tests in this repository

Adapted from the xUnit skill in
[github/awesome-copilot](https://github.com/github/awesome-copilot/blob/248b8a4c2574212218cf6b219c9d8c6eca1eefca/skills/csharp-xunit/SKILL.md).
See [third-party notices](../../../THIRD-PARTY-NOTICES.md).

Use this when adding or changing tests in `tests/Contoso.OrderIntake.Tests/`.

- Keep each test focused on one behavior. Use `[Fact]` for one case and `[Theory]` with data for
  related cases.
- Every test that proves an acceptance criterion needs `[Trait("AC", "<id>")]` with an ID defined
  in `docs/functional/specs/`.
- Use `Fakes.cs`, `TestData.cs` and `FixedTime`. Do not add a mocking package or call Azure, the
  network or a Functions host from unit tests.
- Assert observable outcomes and failure behavior. A trait is not evidence by itself.
- Don't delete, skip or weaken a test to make a change pass. If a test seems wrong, explain why and
  ask before changing it.
- Run `powershell -File scripts/run-checks.ps1`.

The always-on test rules are in
[tests.instructions.md](../../instructions/tests.instructions.md).
