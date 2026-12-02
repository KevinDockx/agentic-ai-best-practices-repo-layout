---
name: csharp-async
description: Apply safe asynchronous C# patterns in the Functions worker and core project.
license: MIT
---

# C# async in this repository

Adapted from the C# async skill in
[github/awesome-copilot](https://github.com/github/awesome-copilot/blob/248b8a4c2574212218cf6b219c9d8c6eca1eefca/skills/csharp-async/SKILL.md).
See [third-party notices](../../../THIRD-PARTY-NOTICES.md).

Use this when adding or reviewing asynchronous C# code in `src/` or `tests/`.

- Await asynchronous calls. Do not block with `.Wait()`, `.Result` or
  `.GetAwaiter().GetResult()`.
- Pass the `CancellationToken` through each asynchronous call. Keep it as the final parameter.
- Use `Task` or `Task<T>` for asynchronous APIs. Do not use `async void` for Functions or service
  methods.
- Don't wrap I/O in `Task.Run`. Use `Task.WhenAll` only when operations are independent and
  concurrency doesn't change ordering or error behavior.
- Don't swallow exceptions. In the Service Bus path, allow transient failures to propagate so the
  trigger can retry the message.
- Follow the existing naming and signatures in the project. Azure Function entry points may use the
  trigger method names already established in `src/Contoso.OrderIntake.Functions/`.
- Avoid adding `ValueTask` or `ConfigureAwait(false)` without a measured or framework-specific reason.

The always-on C# rules are in
[csharp.instructions.md](../../instructions/csharp.instructions.md).
