# Process messages in strict order

Codeful version of [Process messages in strict order](https://learn.microsoft.com/azure/logic-apps/scalability-patterns/messaging-patterns/pattern-05-strict-order) from the Service Bus message processing series. The JSON version is in [Azure/logicapps](https://github.com/Azure/logicapps/tree/master/scalability-patterns/messaging-patterns/patterns/05-strict-order-sessions).

## Workflows

| Workflow | What it does |
|---|---|
| `orders-strict-order-session` | Reads one session from `orders` at a time, processes its messages in order, and stops at the first failure. |
| `process-order-stateless` | Stateless child workflow that transforms the order and writes it to Cosmos DB. |

Source: [ProcessOrderWorkflow.cs](LogicApp/Workflows/ProcessOrderWorkflow.cs), [StrictOrderSessionWorkflow.cs](LogicApp/Workflows/StrictOrderSessionWorkflow.cs).

## Prerequisites

- .NET SDK 10
- Azure Functions Core Tools 4
- Azurite
- A Service Bus namespace with the queues `orders` (sessions enabled)
- In Azure, regional virtual network integration with `vnetPrivatePortsCount` set to 2 or more. Session actions fail with `VNetPrivatePortsNotConfigured` without it. `main.bicep` sets this up.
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

1. Open `StrictOrderSession.code-workspace`.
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

The default resource group is `rg-lasdk-sb-strictordersession` in East US 2. Use `-ResourceGroup` and `-Location` to change them.

## Performance test

`perf-test.ps1` sends orders, waits for the queue and parent runs to drain, and validates stored order content. It needs PowerShell 7, Azure Service Bus Data Sender, resource-read access, and Cosmos DB Built-in Data Reader on `msgpat/items`. Use `-ResultPath results.json` to save the result.

```powershell
.\Deployment\perf-test.ps1 -ResourceGroup rg-lasdk-sb-strictordersession -Workflow orders-strict-order-session -RatePerSecond 100 -DurationMinutes 5 -SessionCount 100
```

## Full-load results after the fixes

Measured on December 20, 2026, with the [current test configuration](../README.md#test-configuration). The test sent 30,000 messages at 100/s for 300 seconds across 100 sessions.

| Stored orders | End to end (s) | Stored orders/s | Peak instances | Failed parents | New dead-lettered | Queue left | Passed |
|---|---|---|---|---|---|---|---|
| 30,000 | 2,095.7 | 14.3 | 8 | 26 | 0 | 0 | No |

All 30,000 stored totals were correct. Their last persisted timestamps had no order reversals within the 100 sessions; upserts do not prove first-attempt order. The runner now rejects timestamp reversals or missing timestamps. Peak per-instance CPU/memory were 100%/97%.

### Remaining runtime failures

Of the 26 failed runs, 22 returned `ServiceOperationContextUnavailable` when retrieving the session action context. Three could not find the cached session when renewing it. One completed its batch and renewal but could not find the session when closing it. The runtime's context error mentions possible scale-in; the cause of each host/context loss is not yet proved.

These are session ownership/context failures, not missing stored orders. Renewal cannot restore a lost receiver or action context. The test remains failed; do not hide these errors, purge messages, or freeze scaling to claim an equivalent full-scale pass. No safe SDK-only fix for these runtime failures has been established.

## Historical results (before these fixes)

Measured in East US 2 on WS1 with elastic scale out. `perf-test.ps1` sent orders at a fixed rate from one machine. Message locks were 5 minutes except where noted.

| Workflow | Load | Child runs succeeded/failed | Parent runs (failed) | End to end (s) | Messages/s (peak) | Child P50/P95 (ms) | Max instances | Left on queue |
|---|---|---|---|---|---|---|---|---|
| `orders-strict-order-session` (1-minute session lock) | 100/s for 5 min, 30,000 in 100 sessions | 30,615/0 | 651 (589) | 1,253 | 24.4 (39.8) | 580/1,690 | 10 | 0 |

The JSON sample processed about 5 messages/s on 2-3 instances. The old SDK test recorded 589 failed parents and 615 extra child attempts. Those counts are not a unique-message throughput comparison.

## Current behavior and limits

- A run receives up to 10 messages and processes them one at a time. It renews the session before each message and before closing; the queue uses a five-minute lock.
- A processing or settlement failure stops later messages in that batch. Redelivery remains possible, so the processor uses message IDs for its Cosmos DB upserts.
- The template defaults to a 100-worker ceiling. Sessions preserve order within a session, not across sessions.
- Use `process-order-stateless` when migrating an existing stateful processor. Keep the old workflow history.
- `host.json` sets `Runtime.CSharpExpressionTimeoutMs` to 30 seconds. Earlier custom-code failures remain unverified by these tests.
- The runs list API can return `GatewayTimeout` or `RequestTimeout` under load. `perf-test.ps1` retries.
