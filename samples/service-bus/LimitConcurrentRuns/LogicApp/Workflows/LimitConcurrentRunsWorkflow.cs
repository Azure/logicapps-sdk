// -----------------------------------------------------------
// Copyright (c) Microsoft Corporation.  All rights reserved.
// -----------------------------------------------------------
namespace Microsoft.Azure.Workflows.Sdk.Samples.ServiceBus.LimitConcurrentRuns
{
    using Microsoft.Azure.Workflows.Sdk;

    /// <summary>
    /// Cap the number of concurrent runs to protect a downstream dependency.
    /// </summary>
    public class LimitConcurrentRunsWorkflow : IWorkflowProvider
    {
        public FlowDefinition[] GetWorkflows()
        {
            var trigger = WorkflowTriggers.ServiceProviders.ServiceBus("serviceBus")
                .ReceiveQueueMessages(queueName: () => "orders", isSessionsEnabled: () => false, maxMessageBatchSize: () => 50)
                .WithConcurrency(runs: 10, maximumWaitingRuns: 100)
                .WithName("When_messages_are_available_in_a_queue");

            var forEach = WorkflowActions.BuiltIn.Control.ForEach(
                    items: () => trigger.TriggerBody,
                    actions: message => WorkflowActions.BuiltIn
                        .NestedWorkflow(
                            workflowReferenceName: ProcessOrderWorkflow.Name,
                            requestBody: () => new { messageId = message["messageId"], order = message["contentData"] })
                        .WithName("Process_order"))
                .WithName("For_each_message");

            trigger.Then(forEach);

            return new[] { WorkflowFactory.CreateStatefulWorkflow("orders-limited", trigger) };
        }
    }
}
