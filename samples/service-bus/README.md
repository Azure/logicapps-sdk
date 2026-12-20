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

Every project also includes `process-order-stateless`, a stateless child workflow that transforms an order and writes it to Cosmos DB.

## Connections

| Name | Service |
|---|---|
| `serviceBus` | Azure Service Bus |
| `cosmos` | Azure Cosmos DB (`process-order-stateless`) |
| `blob` | Azure Blob Storage (ClaimCheck only) |

## Differences from the JSON samples

| JSON sample | Codeful sample |
|---|---|
| Triggers use `splitOn` to start one run per message. | Service provider triggers don't support `splitOn`, so the workflows loop over the trigger output with For Each. |
| `orders-strict-order-session` is stateless. | Stateful, because the SDK doesn't allow For Each concurrency control in stateless workflows. |
| `orders-limited` allows 200 waiting runs. | Allows 100, the SDK maximum. |
| Liquid transform and Azure Functions actions. | Replaced with a Compose action. Earlier tests found a custom-code action failure; these samples don't retest that action. |
| Batch samples. | Not included. The SDK has no Batch trigger. |
| Premium large message sample. | Not included. It needs only configuration. |
| Throughput, child workflow type, and other tuning variants. | Not included. They differ from the included samples only in settings. |

## Test configuration

The templates use WS1 with runtime scale monitoring and a `maximumElasticWorkerCount` default of 100. This is a ceiling, not an instance target. The runtime chooses the instance count. The measured deployments used this ceiling, no lower app-level cap, Service Bus Standard, and Cosmos DB serverless, with local authentication disabled.

Run one test at a time against an empty queue and a workflow with no active runs. Don't purge an old backlog to make a test pass. The runner validates test-specific Cosmos DB IDs and totals, parent-run status, queue drain, and new dead-lettered messages. Use `-ResultPath` to save the result even when validation fails.

The test account needs Cosmos DB Built-in Data Reader on `msgpat/items`, in addition to the sender and resource-read permissions. ClaimCheck also needs Storage Blob Data Contributor.

`UniqueOrdersPerSecond` measures stored-order throughput. It does not prove exactly-once delivery or settlement. Stateless child workflows have no durable run history, so child-run counts and latency from the earlier stateful tests do not apply.

Earlier results in the project READMEs are historical, not comparisons with the JSON samples. Those tests used stateful children, lower ceilings, simultaneous loads, and child attempts rather than unique stored orders. Matching the load and ceiling still leaves region and sender differences: these tests use East US 2 and a REST sender, while the original tests used Locust.

## Full-load results after the fixes

The seven original load shapes ran separately on December 19-20, 2026. All 295,980 messages produced the expected stored orders and all queues drained, with no new dead-lettered messages. Six tests passed; the session test failed on 26 parent runs.

| Workflow | Messages sent / stored | End to end (s) | Stored orders/s | Peak instances | Failed parents | Passed |
|---|---|---|---|---|---|---|
| `orders-auto-complete` | 120,000 / 120,000 | 761.1 | 157.7 | 20 | 0 | Yes |
| `orders-peek-lock` | 120,000 / 120,000 | 1,598.6 | 75.1 | 18 | 0 | Yes |
| `orders-limited` | 24,000 / 24,000 | 578.6 | 41.5 | 5 | 0 | Yes |
| `orders-strict-order-session` | 30,000 / 30,000 | 2,095.7 | 14.3 | 8 | 26 | No |
| `orders-claim-check` | 1,200 / 1,200 | 600.0 | 2.0 | 2 | 0 | Yes |
| `long-running-settle-early` | 600 / 600 | 482.6 | 1.2 | 1 | 0 | Yes |
| `long-running-peeklock-stateful` | 180 / 180 | 712.3 | 0.3 | 1 | 0 | Yes |

The session failures involved lost action context or cached session receivers under elastic scaling. All stored totals were correct, with no reversals in the last persisted session timestamps. This is not a full session pass; see [remaining runtime failures](StrictOrderSession/README.md#remaining-runtime-failures).

The claim-check test deleted all 1,200 payload blobs. The peek-lock tests preserved their historical dead-lettered messages. A separate 109,619-message backlog drained before testing without new dead-lettered messages; the parallel app therefore started warm.

### Resource metrics

These metrics cover each test's send-and-drain window at one-minute resolution. CPU average is the mean of reported per-instance points, not summed app CPU. Peaks are per-instance values.

| Workflow | Average CPU (%) | Peak CPU (%) | Peak memory (%) | Peak working set (MiB) | Peak threads |
|---|---|---|---|---|---|
| `orders-auto-complete` | 87.7 | 100 | 98 | 1,508.1 | 324 |
| `orders-peek-lock` | 42.9 | 99 | 76 | 887.5 | 114 |
| `orders-limited` | 79.3 | 100 | 94 | 1,530.6 | 136 |
| `orders-strict-order-session` | 50.4 | 100 | 97 | 1,858.4 | 118 |
| `orders-claim-check` | 21.8 | 34 | 66 | 794.1 | 59 |
| `long-running-settle-early` | 9.6 | 22 | 53 | 434.2 | 57 |
| `long-running-peeklock-stateful` | 19.5 | 51 | 54 | 517.8 | 64 |

## Workflow changes

- Peek-lock processing uses batches of 20, up to 100 concurrent runs, and lock renewal before processing.
- Session processing uses batches of 10, renews the session before each message and before closing, and stops after processing or settlement fails.
- Long-running work uses the SDK's native `Delay(TimeSpan)` action, which emits a durable `Wait`. The peek-lock path renews before each 20-second wait and before completion.
- All processors are stateless. When migrating an existing deployment, use the new name `process-order-stateless`; the runtime rejects changing an existing workflow's kind. Keep the old workflow history.

Session actions in stateful workflows need regional virtual network integration with `vnetPrivatePortsCount` set to 2 or more. The session template includes it.
