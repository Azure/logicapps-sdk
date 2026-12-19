# Service Bus message processing samples

These samples are codeful versions of the workflows in [Service Bus message processing with Logic Apps Standard](https://learn.microsoft.com/azure/logic-apps/scalability-patterns/messaging-patterns/overview). The JSON versions are in [Azure/logicapps](https://github.com/Azure/logicapps/tree/master/scalability-patterns/messaging-patterns).

Each folder is a standalone Logic Apps Standard project. Open its `.code-workspace` file in Visual Studio Code, or build and run it from the command line. See the project README for setup.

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
| Delay, Liquid transform, and Azure Functions actions. | Replaced with inline C# code. |
| Batch samples. | Not included. The SDK has no Batch trigger. |
| Premium large message sample. | Not included. It needs only configuration. |
| Throughput, child workflow type, and other tuning variants. | Not included. They differ from the included samples only in settings. |
