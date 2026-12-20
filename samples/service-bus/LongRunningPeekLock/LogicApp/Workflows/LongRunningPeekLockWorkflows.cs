// -----------------------------------------------------------
// Copyright (c) Microsoft Corporation.  All rights reserved.
// -----------------------------------------------------------
namespace Microsoft.Azure.Workflows.Sdk.Samples.ServiceBus.LongRunningPeekLock
{
    using System;
    using Microsoft.Azure.Workflows.Sdk;

    /// <summary>
    /// Long-running work: settle the message early, or keep the lock by renewing it while the work runs.
    /// </summary>
    public class LongRunningPeekLockWorkflows : IWorkflowProvider
    {
        public FlowDefinition[] GetWorkflows()
        {
            return new[] { LongRunningPeekLockWorkflows.SettleEarly(), LongRunningPeekLockWorkflows.RenewLock() };
        }

        private static FlowDefinition SettleEarly()
        {
            var trigger = WorkflowTriggers.ServiceProviders.ServiceBus("serviceBus")
                .ReceiveQueueMessages(queueName: () => "orders-early", isSessionsEnabled: () => false, maxMessageBatchSize: () => 20)
                .WithName("When_messages_are_available_in_a_queue");

            var forEach = WorkflowActions.BuiltIn.Control.ForEach(
                    items: () => trigger.TriggerBody,
                    actions: message =>
                    {
                        var work = LongRunningPeekLockWorkflows.Delay(180, "Simulate_long_work");

                        var process = WorkflowActions.BuiltIn
                            .NestedWorkflow(
                                workflowReferenceName: ProcessOrderWorkflow.Name,
                                requestBody: () => new { messageId = message["messageId"], order = message["contentData"] })
                            .WithName("Process_order");

                        return work.Then(process);
                    })
                .WithIterationConcurrency(20)
                .WithName("For_each_message");

            trigger.Then(forEach);

            return WorkflowFactory.CreateStatefulWorkflow("long-running-settle-early", trigger);
        }

        private static FlowDefinition RenewLock()
        {
            var trigger = WorkflowTriggers.ServiceProviders.ServiceBus("serviceBus")
                .PeekLockQueueMessagesV2(queueName: () => "orders-lock-stateful", maxMessageBatchSize: () => 1)
                .WithConcurrency(runs: 100, maximumWaitingRuns: 10)
                .WithName("When_messages_are_available_in_a_queue_peek_lock");

            var lockHeld = WorkflowActions.BuiltIn.Variables
                .InitializeVariable(name: () => "lockHeld", value: () => true)
                .WithName("Initialize_lockHeld");

            var workDone = WorkflowActions.BuiltIn.Variables
                .InitializeVariable(name: () => "workDone", value: () => false)
                .WithName("Initialize_workDone");

            var process = WorkflowActions.BuiltIn.Control
                .Scope(() => LongRunningPeekLockWorkflows.Delay(180, "Simulate_long_work")
                    .Then(WorkflowActions.BuiltIn
                        .NestedWorkflow(
                            workflowReferenceName: ProcessOrderWorkflow.Name,
                            requestBody: () => new { messageId = trigger.TriggerBody[0].MessageId, order = trigger.TriggerBody[0].ContentData })
                        .WithName("Process_order")))
                .WithName("Process");

            var finish = WorkflowActions.BuiltIn.Variables
                .SetVariable(name: () => "workDone", value: () => true)
                .WithName("Set_workDone");

            var renewLoop = WorkflowActions.BuiltIn.Control
                .Until(
                    expression: () => workDone.Value.ToObject<bool>() || !lockHeld.Value.ToObject<bool>(),
                    actions: () => WorkflowActions.ServiceProviders.ServiceBus("serviceBus")
                            .RenewLockQueueMessageV2(queueName: () => "orders-lock-stateful", lockToken: () => trigger.TriggerBody[0].LockToken)
                            .WithName("Renew_lock")
                        .Then(
                            WorkflowActions.BuiltIn.Variables
                                .SetVariable(name: () => "lockHeld", value: () => false)
                                .WithName("Set_lockHeld_false"),
                            runAfter: new[] { FlowStatus.Failed, FlowStatus.TimedOut })
                        .Then(LongRunningPeekLockWorkflows.Delay(20, "Wait_before_renew"),
                            runAfter: new[] { FlowStatus.Succeeded, FlowStatus.Skipped }))
                .WithName("Renew_lock_until_done");

            var complete = WorkflowActions.ServiceProviders.ServiceBus("serviceBus")
                .CompleteQueueMessageV2(queueName: () => "orders-lock-stateful", lockToken: () => trigger.TriggerBody[0].LockToken)
                .WithName("Complete_the_message");

            var renewBeforeComplete = WorkflowActions.ServiceProviders.ServiceBus("serviceBus")
                .RenewLockQueueMessageV2(queueName: () => "orders-lock-stateful", lockToken: () => trigger.TriggerBody[0].LockToken)
                .WithName("Renew_before_complete");

            var abandon = WorkflowActions.ServiceProviders.ServiceBus("serviceBus")
                .AbandonQueueMessageV2(queueName: () => "orders-lock-stateful", lockToken: () => trigger.TriggerBody[0].LockToken)
                .WithName("Abandon_the_message");

            var settle = WorkflowActions.BuiltIn.Control
                .Condition(
                    expression: () => WorkflowFunctions.Actions("Process")["status"].ToString() == "Succeeded" && lockHeld.Value.ToObject<bool>(),
                    trueBranch: () => renewBeforeComplete.Then(complete),
                    falseBranch: () => abandon)
                .WithName("If_work_succeeded");

            trigger
                .Then(lockHeld)
                .Then(workDone)
                .Then(parent => new[]
                {
                    parent.Then(process).Then(finish, runAfter: new[] { FlowStatus.Succeeded, FlowStatus.Failed, FlowStatus.TimedOut }),
                    parent.Then(renewLoop),
                })
                .Then(settle, runAfter: new[] { FlowStatus.Succeeded, FlowStatus.Failed, FlowStatus.TimedOut });

            return WorkflowFactory.CreateStatefulWorkflow("long-running-peeklock-stateful", trigger);
        }

        private static IWorkflowAction Delay(int seconds, string name)
        {
            return WorkflowActions.BuiltIn
                .Delay(TimeSpan.FromSeconds(seconds))
                .WithName(name);
        }
    }
}
