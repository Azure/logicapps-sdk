# Process long-running work with peek-lock

Codeful version of [Process long-running work with peek-lock](https://learn.microsoft.com/azure/logic-apps/scalability-patterns/messaging-patterns/pattern-06-peek-lock-long-running) from the Service Bus message processing series. The JSON version is in [Azure/logicapps](https://github.com/Azure/logicapps/tree/master/scalability-patterns/messaging-patterns/patterns/06-peek-lock-long-running).

## Workflows

| Workflow | What it does |
|---|---|
| `long-running-settle-early` | Receives from `orders-early` with auto-complete, so the message settles before the long work starts. |
| `long-running-peeklock-stateful` | Peek-locks one message from `orders-lock-stateful`, renews the lock while the work runs, then completes or abandons it. |
| `process-order` | Stateless child workflow that transforms the order and writes it to Cosmos DB. |

Source: [ProcessOrderWorkflow.cs](LogicApp/Workflows/ProcessOrderWorkflow.cs), [LongRunningPeekLockWorkflows.cs](LogicApp/Workflows/LongRunningPeekLockWorkflows.cs).

## Prerequisites

- .NET SDK 10
- Azure Functions Core Tools 4
- Azurite
- A Service Bus namespace with the queues `orders-early`, `orders-lock-stateful`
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

1. Open `LongRunningPeekLock.code-workspace`.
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

The default resource group is `rg-lasdk-sb-longrunningpeeklock` in East US 2. Use `-ResourceGroup` and `-Location` to change them.

## Performance test

`perf-test.ps1` sends orders to the queue and waits until every `process-order` run finishes. It needs PowerShell 7, and your account needs Azure Service Bus Data Sender on the namespace.

```powershell
.\Deployment\perf-test.ps1 -ResourceGroup rg-lasdk-sb-longrunningpeeklock -Workflow long-running-settle-early -Queue orders-early -RatePerSecond 2 -DurationMinutes 5
.\Deployment\perf-test.ps1 -ResourceGroup rg-lasdk-sb-longrunningpeeklock -Workflow long-running-peeklock-stateful -Queue orders-lock-stateful -RatePerSecond 1 -DurationMinutes 3
```

## Results

Measured in East US 2 on WS1 with elastic scale out. `perf-test.ps1` sent orders at a fixed rate from one machine. Message locks were 5 minutes except where noted.

| Workflow | Load | Child runs succeeded/failed | Parent runs (failed) | End to end (s) | Messages/s (peak) | Child P50/P95 (ms) | Max instances | Left on queue |
|---|---|---|---|---|---|---|---|---|
| `long-running-settle-early` | 2/s for 5 min, 600 | 600/0 | 299 (0) | 746 | 0.8 (3.4) | 32,484/219,373 | 1 | 0 |
| `long-running-peeklock-stateful` (1-minute lock) | 1/s for 3 min, 180 | 84/0, 264 stuck in Accepted | 1,820 (1,679 still running) | 654 | 0.1 (0.3) | 95,267/361,706 | 1 | 180 dead-lettered |

The JSON samples processed 602 of 602 messages in 183 seconds on 2 instances (settle early), and 0.52 messages/s with 1,086 lock renewals on 4 instances (renew lock). These samples didn't scale past 1 instance.

## Known issues

- The SDK has no Delay action, so the workflows wait with a blocking `Thread.Join`. Under load this starves the host's threads: a 30-second wait took about 106 seconds, and the app didn't scale out.
- In `long-running-peeklock-stateful`, the lock expires during the slow wait, so the renew fails and every message is dead-lettered. Renew the lock before each wait, and use a non-blocking delay when the SDK adds one.
- The SDK custom code action fails in Azure with a `NullReferenceException`, so `process-order` transforms the order with a Compose action instead.
- Expressions can exceed the default 5-second timeout under load. `host.json` raises `Runtime.CSharpExpressionTimeoutMs` to 30 seconds.
- The runs list API can return `GatewayTimeout` or `RequestTimeout` under load. `perf-test.ps1` retries.
