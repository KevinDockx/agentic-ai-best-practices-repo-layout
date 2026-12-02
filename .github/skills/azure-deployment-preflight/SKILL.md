---
name: azure-deployment-preflight
description: Validate this repository's Bicep locally and, only when explicitly requested, preview a deployment without applying it.
license: MIT
---

# Azure Bicep preflight

Adapted from the Azure deployment preflight skill in
[github/awesome-copilot](https://github.com/github/awesome-copilot/blob/248b8a4c2574212218cf6b219c9d8c6eca1eefca/skills/azure-deployment-preflight/SKILL.md).
See [third-party notices](../../../THIRD-PARTY-NOTICES.md).

Use this when someone asks to validate or preview changes to `infra/`. This skill does not deploy
resources. Follow the [access model](../../../docs/technical/operations/access-model.md): the agent
does not run Azure commands against `prd`.

1. Read the [Bicep instructions](../../instructions/bicep.instructions.md), the relevant
   [access model](../../../docs/technical/operations/access-model.md), and the target parameter
   file.
2. Always run the local syntax check:

   ```powershell
   az bicep build --file infra/main.bicep --stdout
   ```

3. Only run an Azure `what-if` preview in `dev`, and only when the user explicitly asks for it. Ask
   for the subscription and resource group. Run `az account show` and confirm the active
   subscription matches before proceeding. If it doesn't, stop and ask the user to select the right
   context. Do not activate PIM or work around missing permissions.
4. The repository currently has a dev parameter file. Use it for the dev preview:

   ```powershell
   az deployment group what-if --resource-group <resource-group> --template-file infra/main.bicep --parameters infra/main.bicepparam
   ```

5. For `tst`, `acc` or `prd`, do not run the preview. Give the human or deployment pipeline the
   appropriate command and parameter file to run. The current dev parameter file must not be used
   for another environment.
6. Summarize proposed creates, changes, deletions and any permission or validation failures. A
   `what-if` preview is not a deployment and does not prove that deployment will succeed.

Never run `az deployment group create`, `azd up`, `azd provision`, resource deletion or any other
mutating Azure command. Never switch subscriptions, activate PIM, or work around missing access.
Escalate access errors to the human. Do not paste sensitive deployment output into issues or pull
requests.
