// -----------------------------------------------------------
// Copyright (c) Microsoft Corporation.  All rights reserved.
// -----------------------------------------------------------
namespace Microsoft.Azure.Workflows.Sdk.Samples.ServiceBus.ParallelProcessing
{
    using Microsoft.Azure.Workflows.Sdk;

    /// <summary>
    /// Process messages in parallel with auto-complete and with peek-lock settlement.
    /// </summary>
    public class ParallelProcessingWorkflows : IWorkflowProvider
    {
        public FlowDefinition[] GetWorkflows()
        {
            return new[] { ParallelProcessingWorkflows.AutoComplete(), ParallelProcessingWorkflows.PeekLock() };
        }

        private static FlowDefinition AutoComplete()
        {
            var trigger = WorkflowTriggers.ServiceProviders.ServiceBus("serviceBus")
                .ReceiveQueueMessages(queueName: () => "orders", isSessionsEnabled: () => false, maxMessageBatchSize: () => 50)
                .WithName("When_messages_are_available_in_a_queue");

            var forEach = WorkflowActions.BuiltIn.Control.ForEach(
                    items: () => trigger.TriggerBody,
                    actions: message => WorkflowActions.BuiltIn
                        .NestedWorkflow(
                            workflowReferenceName: ProcessOrderWorkflow.Name,
                            requestBody: () => new { messageId = message["messageId"], order = message["contentData"] })
                        .WithName("Process_order"))
                .WithIterationConcurrency(50)
                .WithName("For_each_message");

            trigger.Then(forEach);

            return WorkflowFactory.CreateStatefulWorkflow("orders-auto-complete", trigger);
        }

        private static FlowDefinition PeekLock()
        {
            var trigger = WorkflowTriggers.ServiceProviders.ServiceBus("serviceBus")
                .PeekLockQueueMessagesV2(queueName: () => "orders-pl", maxMessageBatchSize: () => 20)
                .WithConcurrency(runs: 100, maximumWaitingRuns: 10)
                .WithName("When_messages_are_available_in_a_queue_peek_lock");

            var forEach = WorkflowActions.BuiltIn.Control.ForEach(
                    items: () => trigger.TriggerBody,
                    actions: message =>
                    {
                        var renew = WorkflowActions.ServiceProviders.ServiceBus("serviceBus")
                            .RenewLockQueueMessageV2(queueName: () => "orders-pl", lockToken: () => message["lockToken"].ToString())
                            .WithName("Renew_before_processing");

                        var process = WorkflowActions.BuiltIn
                            .NestedWorkflow(
                                workflowReferenceName: ProcessOrderWorkflow.Name,
                                requestBody: () => new { messageId = message["messageId"], order = message["contentData"] })
                            .WithName("Process_order");

                        var complete = WorkflowActions.ServiceProviders.ServiceBus("serviceBus")
                            .CompleteQueueMessageV2(queueName: () => "orders-pl", lockToken: () => message["lockToken"].ToString())
                            .WithName("Complete_the_message");

                        var abandon = WorkflowActions.ServiceProviders.ServiceBus("serviceBus")
                            .AbandonQueueMessageV2(queueName: () => "orders-pl", lockToken: () => message["lockToken"].ToString())
                            .WithName("Abandon_the_message");

                        return renew.Then(process).Then(parent => new[]
                        {
                            parent.Then(complete, runAfter: new[] { FlowStatus.Succeeded }),
                            parent.Then(abandon, runAfter: new[] { FlowStatus.Failed, FlowStatus.TimedOut }),
                        });
                    })
                .WithIterationConcurrency(20)
                .WithName("For_each_message");

            trigger.Then(forEach);

            return WorkflowFactory.CreateStatefulWorkflow("orders-peek-lock", trigger);
        }
    }
}
