# Handle large messages with a claim check

Codeful version of [Handle large messages with a claim check](https://learn.microsoft.com/azure/logic-apps/scalability-patterns/messaging-patterns/pattern-04-large-messages) from the Service Bus message processing series. The JSON version is in [Azure/logicapps](https://github.com/Azure/logicapps/tree/master/scalability-patterns/messaging-patterns/patterns/04-large-messages-claim-check).

## Workflows

| Workflow | What it does |
|---|---|
| `orders-claim-check` | Reads the blob path in each message from `orders`, loads the payload from Blob Storage, processes it, and deletes the blob. |
| `process-order-stateless` | Stateless child workflow that transforms the order and writes it to Cosmos DB. |

Source: [ProcessOrderWorkflow.cs](LogicApp/Workflows/ProcessOrderWorkflow.cs), [ClaimCheckWorkflow.cs](LogicApp/Workflows/ClaimCheckWorkflow.cs).

## Prerequisites

- .NET SDK 10
- Azure Functions Core Tools 4
- Azurite
- A Service Bus namespace with the queues `orders`
- A Cosmos DB account, a storage account, and a user-assigned managed identity with access to each resource

## App settings

Set these in `local.settings.json` before you run the app. Don't commit real values.

| Setting | Value |
|---|---|
| `serviceBus_fullyQualifiedNamespace` | Service Bus namespace, for example `<namespace>.servicebus.windows.net`. |
| `cosmos_endpoint` | Cosmos DB account endpoint. |
| `blob_endpoint` | Blob Storage endpoint, for example `https://<account>.blob.core.windows.net`. |
| `UAMI_RESOURCE_ID` | Resource ID of the user-assigned managed identity. |

To run locally, the connections use your Azure CLI or Visual Studio Code sign-in through `DefaultAzureCredential`. Sign in with `az login`, and grant your account Azure Service Bus Data Sender and Data Receiver on the namespace, Cosmos DB Built-in Data Contributor on the account, and Storage Blob Data Contributor if the project uses Blob Storage.

## Run in Visual Studio Code

1. Open `ClaimCheck.code-workspace`.
1. Install the recommended extensions when prompted, including Azure Logic Apps (Standard).
1. Start Azurite.
1. Press F5, or run the **func: host start** task.

## Run from the command line

```powershell
dotnet build
func host start
```

Run both commands from the `LogicApp` folder. The build copies the worker into `lib/codeful`, where the host loads it.

## Deploy to Azure

`Deployment/main.bicep` creates a Workflow Standard (WS1) plan, the Logic App, Service Bus, Cosmos DB, storage, and a managed identity with the roles the app needs. `deploy.ps1` deploys the template, then builds and publishes the app.

```powershell
.\Deployment\deploy.ps1
```

The default resource group is `rg-lasdk-sb-claimcheck` in East US 2. Use `-ResourceGroup` and `-Location` to change them.

## Performance test

`perf-test.ps1` stages a separate blob for each message, sends its reference, waits for the queue and parent runs to drain, and validates stored order content. It needs PowerShell 7, Azure Service Bus Data Sender, resource-read access, Cosmos DB Built-in Data Reader on `msgpat/items`, and Storage Blob Data Contributor. Use `-ResultPath results.json` to save the result.

```powershell
.\Deployment\perf-test.ps1 -ResourceGroup rg-lasdk-sb-claimcheck -Workflow orders-claim-check -RatePerSecond 2 -DurationMinutes 10 -ClaimCheck
```

## Full-load results after the fixes

Measured on December 20, 2026, with the [current test configuration](../README.md#test-configuration). The test sent 1,200 references at 2/s for 600 seconds, cycling through 1, 2.5, and 5 MiB payloads.

| Stored orders | End to end (s) | Stored orders/s | Peak instances | Failed parents | New dead-lettered | Queue left | Passed |
|---|---|---|---|---|---|---|---|
| 1,200 | 600.0 | 2.0 | 2 | 0 | 0 | 0 | Yes |

All 1,200 payload blobs were deleted; the three staging templates remain. Peak per-instance CPU/memory were 34%/66%.

## Historical results (before these fixes)

Measured in East US 2 on WS1 with elastic scale out. `perf-test.ps1` sent orders at a fixed rate from one machine. Message locks were 5 minutes except where noted.

| Workflow | Load | Child runs succeeded/failed | Parent runs (failed) | End to end (s) | Messages/s (peak) | Child P50/P95 (ms) | Max instances | Left on queue |
|---|---|---|---|---|---|---|---|---|
| `orders-claim-check` | 2/s for 10 min, 1,200 | 1,200/0 | 600 (0) | 601 | 2 (2) | 278/566 | 2 | 0 |

The old app kept up with the send rate, so the backlog never exceeded 2 messages. These results counted stateful child attempts, not unique stored orders. The current template defaults to a 100-worker ceiling.

## Current behavior and limits

- Each message references its own blob. The workflow deletes it only after processing succeeds.
- Use `process-order-stateless` when migrating an existing stateful processor. Keep the old workflow history.
- Earlier tests found a custom-code action failure. The sample uses Compose and does not retest that action.
- Expressions can exceed the default 5-second timeout under load. `host.json` raises `Runtime.CSharpExpressionTimeoutMs` to 30 seconds.
- The runs list API can return `GatewayTimeout` or `RequestTimeout` under load. `perf-test.ps1` retries.
