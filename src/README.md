# Repository structure

- `Actions/` – Typed definitions for Logic Apps actions.
- `Entities/` – Data models for flows, agents, recurrences, and related workflow constructs.
- `Expressions/` – Logic Apps expression parsing, rendering, and conversion.
- `Extensions/` – Extension methods for workflows, triggers, providers, and JSON handling.
- `Factory/` – The workflow factory and provider abstractions used to build workflows.
- `Grpc/` – gRPC contracts and context types used to communicate with the Logic Apps runtime host.
- `Runtime/` – Runtime support, including type generation.
- `ScriptExecutor/` – Compilation and execution of custom C# script code within a workflow.
- `Services/` – Workflow initialization and supporting services.
- `Triggers/` – Typed definitions for Logic Apps triggers.
- `Utils/` – Shared utilities such as connector types, converters, and workflow functions.