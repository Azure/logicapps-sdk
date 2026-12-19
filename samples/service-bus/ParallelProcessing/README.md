# Process messages in parallel

Codeful version of [Process messages in parallel](https://learn.microsoft.com/azure/logic-apps/scalability-patterns/messaging-patterns/pattern-01-process-messages-parallel) from the Service Bus message processing series. The JSON version is in [Azure/logicapps](https://github.com/Azure/logicapps/tree/master/scalability-patterns/messaging-patterns/patterns/01-parallel-drain-backlog).

## Workflows

| Workflow | What it does |
|---|---|
| `orders-auto-complete` | Receives a batch from `orders` with auto-complete and calls `process-order` for each message in parallel. |
| `orders-peek-lock` | Peek-locks a batch from `orders-pl`, calls `process-order` for each message, then completes or abandons it. |
| `process-order` | Stateless child workflow that transforms the order and writes it to Cosmos DB. |

Source: [ProcessOrderWorkflow.cs](LogicApp/Workflows/ProcessOrderWorkflow.cs), [ParallelProcessingWorkflows.cs](LogicApp/Workflows/ParallelProcessingWorkflows.cs).

## Prerequisites

- .NET SDK 10
- Azure Functions Core Tools 4
- Azurite
- A Service Bus namespace with the queues `orders`, `orders-pl`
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

1. Open `ParallelProcessing.code-workspace`.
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

The default resource group is `rg-lasdk-sb-parallelprocessing` in East US 2. Use `-ResourceGroup` and `-Location` to change them.

## Performance test

`perf-test.ps1` sends orders to the queue and waits until every `process-order` run finishes. It needs PowerShell 7, and your account needs Azure Service Bus Data Sender on the namespace.

```powershell
.\Deployment\perf-test.ps1 -Workflow orders-auto-complete -Queue orders -RatePerSecond 200 -DurationMinutes 10
.\Deployment\perf-test.ps1 -Workflow orders-peek-lock -Queue orders-pl -RatePerSecond 200 -DurationMinutes 10 -DrainMinutes 30
```

## Results

Measured in East US 2 on WS1 with elastic scale out. `perf-test.ps1` sent orders at a fixed rate from one machine. Message locks were 5 minutes except where noted.

| Workflow | Load | Child runs succeeded/failed | Parent runs (failed) | End to end (s) | Messages/s (peak) | Child P50/P95 (ms) | Max instances | Left on queue |
|---|---|---|---|---|---|---|---|---|
| `orders-auto-complete` | 200/s for 10 min, 120,000 | 120,092/22, 3 still running | 2,415 (4) | 1,590 | 75.5 (169.1) | 104,130/238,485 | 20 | 0 |
| `orders-peek-lock` | 200/s for 10 min, 120,000 | Didn't finish | Runs kept starting | More than 2,400 | About 60-75 completes/s | About 8,000 | 20 | 120,000 active, 0 dead-lettered |

`orders-auto-complete` created 117 duplicate child runs. The JSON sample reached about 150.8 messages/s with up to 89 instances; this app is capped at 20.

`orders-peek-lock` didn't drain. Each run locks 100 messages, but the For Each loop calls `process-order` for up to 43 minutes per batch, so most locks expire before `Complete_the_message` runs. The complete action then fails with `MessageLockLost` and Service Bus redelivers the message. During the run, outgoing messages were about five times the completed count. With 1-minute locks, 75 of 100 completes in a sampled run failed and about 25,000 messages were dead-lettered.

## Known issues

- `orders-peek-lock` loses message locks under load, because a batch of 100 messages waits for 100 child runs that queue behind the backlog. Use a smaller `maxMessageBatchSize`, renew the locks, or use `orders-auto-complete` when the app can't keep up.
- C# expressions in `process-order` fail with `InvalidTemplate` or `ExecutionTimeout` under load, which failed 22 child runs and 4 parent runs.
- The SDK custom code action fails in Azure with a `NullReferenceException`, so `process-order` transforms the order with a Compose action instead.
- Expressions can exceed the default 5-second timeout under load. `host.json` raises `Runtime.CSharpExpressionTimeoutMs` to 30 seconds.
- The runs list API can return `GatewayTimeout` or `RequestTimeout` under load. `perf-test.ps1` retries.
