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

Measured in East US 2 on WS1 with elastic scale out to 20 instances (3 for `orders-limited`). `perf-test.ps1` sent orders at a fixed rate. See each project's README for details.

| Workflow | Load | Result | Messages/s | Max instances | JSON sample |
|---|---|---|---|---|---|
| `orders-auto-complete` | 200/s for 10 min | 120,092 succeeded, 22 failed, 117 duplicates | 75.5 | 20 | About 150.8 messages/s, 89 instances |
| `orders-peek-lock` | 200/s for 10 min | Didn't drain; locks expired and messages were redelivered | About 60-75 completes | 20 | About 150.8 messages/s, 89 instances |
| `orders-limited` | 100/s for 4 min | 24,000 succeeded | 23.5 | 3 | |
| `orders-claim-check` | 2/s for 10 min | 1,200 succeeded | 2 | 2 | |
| `orders-strict-order-session` | 100/s for 5 min, 100 sessions | 30,000 processed, 615 duplicates, 589 of 651 runs failed | 24.4 | 10 | About 5 messages/s, 2-3 instances |
| `long-running-settle-early` | 2/s for 5 min | 600 succeeded, P95 219 s | 0.8 | 1 | 602 of 602 in 183 s, 2 instances |
| `long-running-peeklock-stateful` | 1/s for 3 min | All 180 dead-lettered | 0.1 | 1 | 0.52 messages/s, 4 instances |

These runs differ from the JSON sample tests: a different region, a lower instance limit, a REST sender instead of Locust, no Application Insights, and all samples tested at the same time from one machine.

## Known issues

- `orders-peek-lock` loses message locks under load, because each batch of 100 messages waits for 100 child runs.
- `orders-strict-order-session` holds a session for longer than its lock, so closing the session fails. The SDK has no action to renew a session lock.
- The SDK has no Delay action. The long-running samples use a blocking wait that starves the host's threads under load.
- C# expressions can fail with `InvalidTemplate` or `ExecutionTimeout` under load.
- The SDK custom code action fails in Azure with a `NullReferenceException`. `process-order` uses a Compose action instead.
- Session actions in stateful workflows need regional virtual network integration with `vnetPrivatePortsCount` set to 2 or more.
- If you change a workflow from stateful to stateless or back, the host can fail to register it. Delete the workflow's `FLOWIDENTIFIER`, `FLOWLOOKUP`, and `FLOWVERSION` rows from the storage account's flow tables, then restart the app.
