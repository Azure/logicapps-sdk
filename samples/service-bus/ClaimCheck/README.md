# Handle large messages with a claim check

Codeful version of [Handle large messages with a claim check](https://learn.microsoft.com/azure/logic-apps/scalability-patterns/messaging-patterns/pattern-04-large-messages) from the Service Bus message processing series. The JSON version is in [Azure/logicapps](https://github.com/Azure/logicapps/tree/master/scalability-patterns/messaging-patterns/patterns/04-large-messages-claim-check).

## Workflows

| Workflow | What it does |
|---|---|
| `orders-claim-check` | Reads the blob path in each message from `orders`, loads the payload from Blob Storage, processes it, and deletes the blob. |
| `process-order` | Stateless child workflow that transforms the order and writes it to Cosmos DB. |

Source: [ProcessOrderWorkflow.cs](ProcessOrderWorkflow.cs), [ClaimCheckWorkflow.cs](ClaimCheckWorkflow.cs).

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

Managed identity works only in Azure. To run locally, change the connections in `connections.json` to use connection strings or another supported authentication type.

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

Run both commands from this folder. The build copies the worker into `lib/codeful`, where the host loads it.
