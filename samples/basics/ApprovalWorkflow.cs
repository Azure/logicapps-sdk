// -----------------------------------------------------------
// Copyright (c) Microsoft Corporation.  All rights reserved.
// -----------------------------------------------------------

namespace Microsoft.Azure.Workflows.Sdk.Samples
{
    using Microsoft.Azure.Workflows.Sdk;
    using Microsoft.Azure.Workflows.Sdk.Connectors.Office365;

    public class ApprovalWorkflow : IWorkflowProvider
    {
        public FlowDefinition[] GetWorkflows()
        {
            var trigger = WorkflowTriggers.BuiltIn.CreateHttpTrigger().WithName("HttpTrigger");

            // Branch on the request body.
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

            // Branch on the Condition action's own completion status.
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
}
