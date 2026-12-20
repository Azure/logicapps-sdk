// -----------------------------------------------------------
// Copyright (c) Microsoft Corporation.  All rights reserved.
// -----------------------------------------------------------
namespace Microsoft.Azure.Workflows.Sdk.Samples.ServiceBus.StrictOrderSession
{
    using Microsoft.Azure.Workflows.Sdk;

    /// <summary>
    /// Strict order with sessions: process each session's messages one at a time and stop at the first failure.
    /// </summary>
    /// <remarks>
    /// Stateful because the SDK doesn't allow For Each concurrency control in stateless workflows.
    /// </remarks>
    public class StrictOrderSessionWorkflow : IWorkflowProvider
    {
        public FlowDefinition[] GetWorkflows()
        {
            var trigger = WorkflowTriggers.ServiceProviders.ServiceBus("serviceBus")
                .OnNewMessagesFromQueueSession(queueName: () => "orders", maxMessages: () => 10)
                .WithName("When_messages_are_available_in_a_queue_session");

            var sessionStopped = WorkflowActions.BuiltIn.Variables
                .InitializeVariable(name: () => "sessionStopped", value: () => false)
                .WithName("Initialize_sessionStopped");

            var forEach = WorkflowActions.BuiltIn.Control.ForEach(
                    items: () => trigger.TriggerBody,
                    actions: message =>
                    {
                        var process = WorkflowActions.BuiltIn
                            .NestedWorkflow(
                                workflowReferenceName: ProcessOrderWorkflow.Name,
                                requestBody: () => new { messageId = message["messageId"], order = message["contentData"] })
                            .WithName("Process_order");

                        var complete = WorkflowActions.ServiceProviders.ServiceBus("serviceBus")
                            .CompleteMessageInSession(messageId: () => message["messageId"].ToString())
                            .WithName("Complete_the_message");

                        var stop = WorkflowActions.BuiltIn.Variables
                            .SetVariable(name: () => "sessionStopped", value: () => true)
                            .WithName("Set_sessionStopped");

                        var stopAfterSettlementFailure = WorkflowActions.BuiltIn.Variables
                            .SetVariable(name: () => "sessionStopped", value: () => true)
                            .WithName("Stop_after_settlement_failure");

                        var abandon = WorkflowActions.ServiceProviders.ServiceBus("serviceBus")
                            .AbandonMessageInSession(messageId: () => message["messageId"].ToString())
                            .WithName("Abandon_the_message");

                        var renew = WorkflowActions.ServiceProviders.ServiceBus("serviceBus")
                            .RenewQueueSession(queueName: () => "orders", sessionId: () => trigger.TriggerBody[0].SessionId)
                            .WithName("Renew_session");

                        var handle = renew.Then(process).Then(parent => new[]
                        {
                            parent.Then(complete, runAfter: new[] { FlowStatus.Succeeded })
                                .Then(stopAfterSettlementFailure, runAfter: new[] { FlowStatus.Failed, FlowStatus.TimedOut }),
                            parent.Then(stop, runAfter: new[] { FlowStatus.Failed, FlowStatus.TimedOut, FlowStatus.Skipped }).Then(abandon),
                        });

                        var skip = WorkflowActions.ServiceProviders.ServiceBus("serviceBus")
                            .AbandonMessageInSession(messageId: () => message["messageId"].ToString())
                            .WithName("Abandon_after_stop");

                        return WorkflowActions.BuiltIn.Control
                            .Condition(
                                expression: () => sessionStopped.Value.ToObject<bool>() == false,
                                trueBranch: () => handle,
                                falseBranch: () => skip)
                            .WithName("If_session_is_running");
                    })
                .WithIterationConcurrency(1)
                .WithName("For_each_message_in_order");

            var close = WorkflowActions.ServiceProviders.ServiceBus("serviceBus")
                .CloseQueueSession(queueName: () => "orders", sessionId: () => trigger.TriggerBody[0].SessionId)
                .WithName("Close_the_session");

            var renewBeforeClose = WorkflowActions.ServiceProviders.ServiceBus("serviceBus")
                .RenewQueueSession(queueName: () => "orders", sessionId: () => trigger.TriggerBody[0].SessionId)
                .WithName("Renew_before_close");

            trigger
                .Then(sessionStopped)
                .Then(forEach)
                .Then(renewBeforeClose, runAfter: new[] { FlowStatus.Succeeded, FlowStatus.Failed, FlowStatus.TimedOut })
                .Then(close);

            return new[] { WorkflowFactory.CreateStatefulWorkflow("orders-strict-order-session", trigger) };
        }
    }
}
