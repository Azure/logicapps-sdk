# Limit concurrent runs

Codeful version of [Limit concurrent runs](https://learn.microsoft.com/azure/logic-apps/scalability-patterns/messaging-patterns/pattern-03-limit-concurrent-runs) from the Service Bus message processing series. The JSON version is in [Azure/logicapps](https://github.com/Azure/logicapps/tree/master/scalability-patterns/messaging-patterns/patterns/03-limit-concurrent-runs).

## Workflows

| Workflow | What it does |
|---|---|
| `orders-limited` | Receives messages from `orders` with a cap on concurrent and waiting runs to protect the downstream system. |
| `process-order-stateless` | Stateless child workflow that transforms the order and writes it to Cosmos DB. |

Source: [ProcessOrderWorkflow.cs](LogicApp/Workflows/ProcessOrderWorkflow.cs), [LimitConcurrentRunsWorkflow.cs](LogicApp/Workflows/LimitConcurrentRunsWorkflow.cs).

## Prerequisites

- .NET SDK 10
- Azure Functions Core Tools 4
- Azurite
- A Service Bus namespace with the queues `orders`
- A Cosmos DB account and a user-assigned managed identity with access to each resource

## App settings

Set these in `local.settings.json` before you run the app. Don't commit real values.

| Setting | Value |
|---|---|
| `serviceBus_fullyQualifiedNamespace` | Service Bus namespace, for example `<namespace>.servicebus.windows.net`. |
| `cosmos_endpoint` | Cosmos DB account endpoint. |
| `UAMI_RESOURCE_ID` | Resource ID of the user-assigned managed identity. |

To run locally, the connections use your Azure CLI or Visual Studio Code sign-in through `DefaultAzureCredential`. Sign in with `az login`, and grant your account Azure Service Bus Data Sender and Data Receiver on the namespace, Cosmos DB Built-in Data Contributor on the account, and Storage Blob Data Contributor if the project uses Blob Storage.

## Run in Visual Studio Code

1. Open `LimitConcurrentRuns.code-workspace`.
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

The default resource group is `rg-lasdk-sb-limitconcurrentruns` in East US 2. Use `-ResourceGroup` and `-Location` to change them.

## Performance test

`perf-test.ps1` sends orders, waits for the queue and parent runs to drain, and validates stored order content. It needs PowerShell 7, Azure Service Bus Data Sender, resource-read access, and Cosmos DB Built-in Data Reader on `msgpat/items`. Use `-ResultPath results.json` to save the result.

```powershell
.\Deployment\perf-test.ps1 -ResourceGroup rg-lasdk-sb-limitconcurrentruns -Workflow orders-limited -RatePerSecond 100 -DurationMinutes 4
```

## Full-load results after the fixes

Measured on December 20, 2026, with the [current test configuration](../README.md#test-configuration). The test sent 24,000 messages at 100/s for 240 seconds and stored all 24,000 orders.

| End to end (s) | Stored orders/s | Peak instances | Failed parents | New dead-lettered | Queue left | Passed |
|---|---|---|---|---|---|---|
| 578.6 | 41.5 | 5 | 0 | 0 | 0 | Yes |

Peak per-instance CPU was 100%; peak memory was 94%.

## Historical results (before these fixes)

Measured in East US 2 on WS1 with elastic scale out. `perf-test.ps1` sent orders at a fixed rate from one machine. Message locks were 5 minutes except where noted.

| Workflow | Load | Child runs succeeded/failed | Parent runs (failed) | End to end (s) | Messages/s (peak) | Child P50/P95 (ms) | Max instances | Left on queue |
|---|---|---|---|---|---|---|---|---|
| `orders-limited` | 100/s for 4 min, 24,000 | 24,000/0 | 480 (0) | 1,021 | 23.5 (26.5) | 1,762/4,318 | 3 | 0 |

The old test's backlog peaked at 15,000 messages. It counted stateful child attempts and capped the plan at three workers. The current template defaults to a 100-worker ceiling; the workflow still limits concurrent and waiting runs.

## Current behavior and limits

- Use `process-order-stateless` when migrating an existing stateful processor. Keep the old workflow history.
- Earlier tests found a custom-code action failure. The sample uses Compose and does not retest that action.
- Expressions can exceed the default 5-second timeout under load. `host.json` raises `Runtime.CSharpExpressionTimeoutMs` to 30 seconds.
- The runs list API can return `GatewayTimeout` or `RequestTimeout` under load. `perf-test.ps1` retries.
