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
.\Deployment\perf-test.ps1 -Workflow orders-auto-complete -Queue orders -MessageCount 1000
.\Deployment\perf-test.ps1 -Workflow orders-peek-lock -Queue orders-pl -MessageCount 1000
```

## Results

Measured on one WS1 instance in East US 2.

| Workflow | Messages | Succeeded/failed | Parent runs | End to end (s) | Messages/s | Child P50/P95 (ms) |
|---|---|---|---|---|---|---|
| `orders-auto-complete` | 1000 | 1000/0 | 20 | 100.6 | 9.9 | 32294/58884 |
| `orders-peek-lock` (warm) | 1000 | 1000/0 | 10 | 47.5 | 21 | 6852/11121 |

Every run left no active or dead-lettered messages on the queue.

## Known issues

- The SDK custom code action fails in Azure with a `NullReferenceException`, so `process-order` transforms the order with a Compose action instead.
- Expressions can exceed the default 5-second timeout under load. `host.json` raises `Runtime.CSharpExpressionTimeoutMs` to 30 seconds.
- The runs list API can return `GatewayTimeout` under load. `perf-test.ps1` retries.
