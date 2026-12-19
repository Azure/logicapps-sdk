# Process messages in strict order

Codeful version of [Process messages in strict order](https://learn.microsoft.com/azure/logic-apps/scalability-patterns/messaging-patterns/pattern-05-strict-order) from the Service Bus message processing series. The JSON version is in [Azure/logicapps](https://github.com/Azure/logicapps/tree/master/scalability-patterns/messaging-patterns/patterns/05-strict-order-sessions).

## Workflows

| Workflow | What it does |
|---|---|
| `orders-strict-order-session` | Reads one session from `orders` at a time, processes its messages in order, and stops at the first failure. |
| `process-order` | Stateless child workflow that transforms the order and writes it to Cosmos DB. |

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

`perf-test.ps1` sends orders to the queue and waits until every `process-order` run finishes. It needs PowerShell 7, and your account needs Azure Service Bus Data Sender on the namespace.

```powershell
.\Deployment\perf-test.ps1 -ResourceGroup rg-lasdk-sb-strictordersession -Workflow orders-strict-order-session -RatePerSecond 100 -DurationMinutes 5 -SessionCount 100
```

## Results

Measured in East US 2 on WS1 with elastic scale out. `perf-test.ps1` sent orders at a fixed rate from one machine. Message locks were 5 minutes except where noted.

| Workflow | Load | Child runs succeeded/failed | Parent runs (failed) | End to end (s) | Messages/s (peak) | Child P50/P95 (ms) | Max instances | Left on queue |
|---|---|---|---|---|---|---|---|---|
| `orders-strict-order-session` (1-minute session lock) | 100/s for 5 min, 30,000 in 100 sessions | 30,615/0 | 651 (589) | 1,253 | 24.4 (39.8) | 580/1,690 | 10 | 0 |

The JSON sample processed about 5 messages/s on 2-3 instances. This sample is faster but less reliable: 589 parent runs failed and 615 messages were processed twice.

## Known issues

- A run can take a session's 50 messages and process them one at a time for about 66 seconds. The 1-minute session lock expires first, so `Close_the_session` fails with session not found and Service Bus redelivers the remaining messages. Lower `maxMessages`, or use a longer session lock. The SDK has no action to renew a session lock.
- The SDK custom code action fails in Azure with a `NullReferenceException`, so `process-order` transforms the order with a Compose action instead.
- Expressions can exceed the default 5-second timeout under load. `host.json` raises `Runtime.CSharpExpressionTimeoutMs` to 30 seconds.
- The runs list API can return `GatewayTimeout` or `RequestTimeout` under load. `perf-test.ps1` retries.
