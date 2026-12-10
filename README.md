# Azure LogicApps SDK

The **Azure Logic Apps SDK** is a framework that simplifies authoring Logic Apps workflows using code. Workflows in the Logic Apps SDK are directed acyclic graphs (DAGs) built using a fluent API which enables simple operation creation/configuration and control flow.

> See the [official documentation](https://learn.microsoft.com/en-us/azure/logic-apps/standard-sdk/create-workflows-with-csharp). Code-first (codeful) workflows are currently in preview.

## Quick start

### Creating a codeful Logic App project

The easiest way to get started is to scaffold a codeful Logic App project using the **Azure Logic Apps (Standard)** extension for VS Code:

1. Install the [Azure Logic Apps (Standard)](https://marketplace.visualstudio.com/items?itemName=ms-azuretools.vscode-azurelogicapps) extension from the VS Code Marketplace
2. In the **Azure** window, on the **Workspace** toolbar, open the **Azure Logic Apps** menu and select **Create new logic app workspace**
3. Select the **Logic app (codeful)** project type, then pick any workflow type
4. (Optional) setup Azure connectors when prompted to **Use connectors from Azure**
5. Press **F5** to build, run, and debug the workflow locally. The **Overview** page shows run history and lets you trigger the workflow

## Overview

A codeful workflow is defined by implementing `IWorkflowProvider` and returning one or more `FlowDefinition`s built from triggers and actions. View [sample workflows](samples/) for complete workflow examples.

### Simple workflow

A minimal workflow includes the following:

1. Defines trigger/actions
1. Chains trigger and actions together with `.Then`
1. Creates the `FlowDefinition` with `WorkflowFactory.Create*Workflow`

```csharp
public class MinimalWorkflow : IWorkflowProvider
{
    public FlowDefinition[] GetWorkflows()
    {
        // Create trigger
        var trigger = WorkflowTriggers.BuiltIn.CreateHttpTrigger().WithName("HttpTrigger");

        // Create action
        var sendMessage = WorkflowActions.ServiceProviders.Azurequeues("azureQueuesConnection")
            .PutMessage(
                queueName: () => "orders",
                message: () => $"New order received: {trigger.TriggerOutput.Body}")
            .WithName("Send_Queue_Message");

        // Create chain: trigger -> action
        trigger.Then(sendMessage);

        // Create workflow
        return new[] { WorkflowFactory.CreateStatefulWorkflow("MinimalWorkflow", trigger) };
    }
}
```

### Control flow and branching

There are two relevant control flow constructs in the SDK:

1. Built-in control flow actions: `Scope`, `Condition`, `Switch`, `ForEach`, `Until`, `Terminate`
1. Workflow orchestration on `OperationChain`: `.Then`, `.Join`

```csharp
public class ApprovalWorkflow : IWorkflowProvider
{
    public FlowDefinition[] GetWorkflows()
    {
        var trigger = WorkflowTriggers.BuiltIn.CreateHttpTrigger().WithName("HttpTrigger");

        // 'Condition' action: branches on expression
        var condition = WorkflowActions.BuiltIn.Control.Condition(
            expression: () => trigger.TriggerOutput.Body["amount"].ToObject<int>() > 1000,
            trueBranch: () => WorkflowActions.Managed.Office365("outlook").SendEmail(() =>
                new SendEmailEmailMessageInput(
                    "manager@contoso.com",
                    "Approval required",
                    $"Approval needed for request: {trigger.TriggerOutput.Body}"))
                .WithName("Request_Manager_Approval"),
            falseBranch: () => WorkflowActions.ServiceProviders.Azurequeues("azureQueuesConnection")
                .PutMessage(
                    queueName: () => "auto-approved",
                    message: () => $"Auto-approved request: {trigger.TriggerOutput.Body}")
                .WithName("Queue_Auto_Approval"))
            .WithName("Check_Approval_Amount");

        var notifySuccess = WorkflowActions.Managed.Office365("outlook").SendEmail(() =>
            new SendEmailEmailMessageInput(
                "requester@contoso.com",
                "Request processed",
                "Your request was processed successfully."))
            .WithName("Notify_Requester");

        var notifyFailure = WorkflowActions.ServiceProviders.Azurequeues("azureQueuesConnection")
            .PutMessage(
                queueName: () => "failed-approvals",
                message: () => $"Approval processing failed for request: {trigger.TriggerOutput.Body}")
            .WithName("Queue_Failure_Alert");

        // Create chain (fan-out with .Then):
        // HttpTrigger -> Check_Approval_Amount -> Notify_Requester (If succeeded)
        //                                      -> Queue_Failure_Alert (If failed/timed out)
        trigger
            .Then(condition)
            .Then(parent => new[]
            {
                parent.Then(notifySuccess, runAfter: new[] { FlowStatus.Succeeded }),
                parent.Then(notifyFailure, runAfter: new[] { FlowStatus.Failed, FlowStatus.TimedOut }),
            });

        return new[] { WorkflowFactory.CreateStatefulWorkflow("ApprovalWorkflow", trigger) };
    }
}
```

### Agent workflows

Agent workflows are created similarly to any other workflow and contain an `Agent` action. A conversational (A2A) agent uses a `ConversationalFlowTrigger`. Agentic workflows can use any trigger.

```csharp
public class WeatherAgentWorkflow : IWorkflowProvider
{
    public FlowDefinition[] GetWorkflows()
    {
        // Create A2A agent trigger
        var trigger = WorkflowTriggers.BuiltIn.CreateConversationalAgentTrigger();

        // Create agent action
        var agent = WorkflowActions.BuiltIn.Agent(
            agentModelType: AgentModelType.AzureOpenAI,
            deploymentId: "gpt-4.1",
            agentModelSettings: new AgentModelSettings
            {
                AgentChatCompletionSettings = new AgentChatCompletionSettings { MaxTokens = 3000, Temperature = 0.7 },
                DeploymentModelProperties = new AgentDeploymentModelProperties { Name = "gpt-4o", Format = "OpenAI", Version = "2024-11-20" }
            },
            connectionName: "agent",
            messages: new AgentPromptMessage[]
            {
                new AgentPromptMessage
                {
                    Role = MessageRole.System,
                    Content = () => "You are an agent to respond with the weather and send an email."
                }
            }
        ).WithName("WeatherAgent");

        // Add tools to agent
        agent.AddTool(toolContext =>
            {
                return WorkflowActions.Managed.Msnweather("msnweather").CurrentWeather(
                    location: () => toolContext.Parameters.Location,
                    units: () => UnitsInput.Imperial);
            },
            description: "This tool gets the weather",
            parameters: new WeatherParameters());

        agent.AddTool(toolContext =>
            {
                return WorkflowActions.Managed.Office365("outlook").SendEmail(() =>
                    new SendEmailEmailMessageInput(
                        toolContext.Parameters.Recipient,
                        toolContext.Parameters.Subject,
                        toolContext.Parameters.Body));
            },
            description: "This tool will send an email",
            parameters: new EmailParameters());

        // Create chain: trigger -> agent
        var workflow = trigger.Then(agent);

        // Create workflow
        return new[] { WorkflowFactory.CreateAgentWorkflow("WeatherAgentWorkflow", workflow) };
    }

    private class WeatherParameters
    {
        public string Location { get; set; }
    }

    private class EmailParameters
    {
        public string Recipient { get; set; }
        public string Subject { get; set; }
        public string Body { get; set; }
    }
}
```

### Operation settings

Operation settings can be configured using fluent setting methods on supported triggers and actions.

```csharp
var requestSchema = JObject.Parse(
    """{"type":"object","properties":{"orderId":{"type":"string"}},"required":["orderId"]}""");

var trigger = WorkflowTriggers.BuiltIn.CreateHttpTrigger(requestBodyJsonSchema: requestSchema)
    .WithSchemaValidation()
    .WithClientTrackingId(() => "orders")
    .WithConcurrency(runs: 1)
    .WithSecureInputs()
    .WithSecureOutputs();

var call = WorkflowActions.BuiltIn.HttpAction(
        uri: () => new Uri("https://api.example.com/orders"),
        method: () => HttpMethod.Post)
    .WithRetryPolicy(RetryPolicy.Fixed(count: 3, interval: TimeSpan.FromSeconds(30)))
    .WithTrackedProperty("OrderId", () => trigger.TriggerOutput.Body["orderId"])
    .WithSecureInputs()
    .WithSecureOutputs();
```

## Contributing

Most contributions require a [Contributor License Agreement](https://cla.opensource.microsoft.com). This project follows the [Microsoft Open Source Code of Conduct](https://opensource.microsoft.com/codeofconduct/).

## License

This project is under the benevolent umbrella of the [.NET Foundation](http://www.dotnetfoundation.org/) and is licensed under [the MIT License](https://github.com/Azure/azure-webjobs-sdk/blob/master/LICENSE.txt)
