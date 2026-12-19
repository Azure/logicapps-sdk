# Process long-running work with peek-lock

Codeful version of [Process long-running work with peek-lock](https://learn.microsoft.com/azure/logic-apps/scalability-patterns/messaging-patterns/pattern-06-peek-lock-long-running) from the Service Bus message processing series. The JSON version is in [Azure/logicapps](https://github.com/Azure/logicapps/tree/master/scalability-patterns/messaging-patterns/patterns/06-peek-lock-long-running).

## Workflows

| Workflow | What it does |
|---|---|
| `long-running-settle-early` | Receives from `orders-early` with auto-complete, so the message settles before the long work starts. |
| `long-running-peeklock-stateful` | Peek-locks one message from `orders-lock-stateful`, renews the lock while the work runs, then completes or abandons it. |
| `process-order` | Stateless child workflow that transforms the order and writes it to Cosmos DB. |

Source: [ProcessOrderWorkflow.cs](ProcessOrderWorkflow.cs), [LongRunningPeekLockWorkflows.cs](LongRunningPeekLockWorkflows.cs).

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

Managed identity works only in Azure. To run locally, change the connections in `connections.json` to use connection strings or another supported authentication type.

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

Run both commands from this folder. The build copies the worker into `lib/codeful`, where the host loads it.
