# Service Bus message processing samples

These samples are codeful versions of the workflows in [Service Bus message processing with Logic Apps Standard](https://learn.microsoft.com/azure/logic-apps/scalability-patterns/messaging-patterns/overview). The JSON versions are in [Azure/logicapps](https://github.com/Azure/logicapps/tree/master/scalability-patterns/messaging-patterns).

Each folder is a self-contained Visual Studio Code workspace:

- `LogicApp/` is the Logic Apps Standard project: workflows in `Workflows/`, `Program.cs`, `host.json`, `connections.json`, and `local.settings.json`.
- `Deployment/` has `main.bicep`, `deploy.ps1`, and `perf-test.ps1`.
- `<Project>.code-workspace` opens both folders with the tasks to build and run the app.

See the project README for setup, deployment, and performance results.

| Project | Workflows | Pattern |
|---|---|---|
| [ParallelProcessing](ParallelProcessing) | `orders-auto-complete`, `orders-peek-lock` | Process a batch of messages in parallel with auto-complete or peek-lock settlement. |
| [LimitConcurrentRuns](LimitConcurrentRuns) | `orders-limited` | Limit concurrent runs to protect a downstream system. |
| [StrictOrderSession](StrictOrderSession) | `orders-strict-order-session` | Process each session's messages in order and stop at the first failure. |
| [ClaimCheck](ClaimCheck) | `orders-claim-check` | Read a large payload from Blob Storage by using the reference in the message. |
| [LongRunningPeekLock](LongRunningPeekLock) | `long-running-settle-early`, `long-running-peeklock-stateful` | Handle work that outlasts the message lock: settle early, or renew the lock until the work finishes. |

Every project also includes `process-order`, a child workflow that transforms an order and writes it to Cosmos DB.

## Connections

| Name | Service |
|---|---|
| `serviceBus` | Azure Service Bus |
| `cosmos` | Azure Cosmos DB (`process-order`) |
| `blob` | Azure Blob Storage (ClaimCheck only) |

## Differences from the JSON samples

| JSON sample | Codeful sample |
|---|---|
| Triggers use `splitOn` to start one run per message. | Service provider triggers don't support `splitOn`, so the workflows loop over the trigger output with For Each. |
| `orders-strict-order-session` is stateless. | Stateful, because the SDK doesn't allow For Each concurrency control in stateless workflows. |
| `orders-limited` allows 200 waiting runs. | Allows 100, the SDK maximum. |
| Liquid transform and Azure Functions actions. | Replaced with a Compose action, because the SDK custom code action fails in Azure. |
| Batch samples. | Not included. The SDK has no Batch trigger. |
| Premium large message sample. | Not included. It needs only configuration. |
| Throughput, child workflow type, and other tuning variants. | Not included. They differ from the included samples only in settings. |

## Performance results

Measured on one WS1 instance in East US 2. Every run left no active or dead-lettered messages.

| Workflow | Messages | End to end (s) | Messages/s | Child P50/P95 (ms) |
|---|---|---|---|---|
| `orders-auto-complete` | 1000 | 100.6 | 9.9 | 32294/58884 |
| `orders-peek-lock` (warm) | 1000 | 47.5 | 21 | 6852/11121 |
| `orders-limited` | 1000 | 58.1 | 17.2 | 2276/4914 |
| `orders-claim-check` | 1000 | 63.5 | 15.7 | 8593/37425 |
| `orders-strict-order-session` | 200 in 20 sessions | 107.9 | 2.2 | 916/3732 |
| `long-running-settle-early` | 100 | 201.2 | 0.5 | 7883/9695 |
| `long-running-peeklock-stateful` | 20 | 189 | 0.1 | 1086/1252 |

Both long-running times include a 180-second delay.

## Known issues

- The SDK custom code action fails in Azure with a `NullReferenceException`. `process-order` uses a Compose action instead.
- Session actions in stateful workflows need regional virtual network integration with `vnetPrivatePortsCount` set to 2 or more.
- If you change a workflow from stateful to stateless or back, the host can fail to register it. Delete the workflow's `FLOWIDENTIFIER`, `FLOWLOOKUP`, and `FLOWVERSION` rows from the storage account's flow tables, then restart the app.
