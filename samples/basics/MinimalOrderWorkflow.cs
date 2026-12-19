// -----------------------------------------------------------
// Copyright (c) Microsoft Corporation.  All rights reserved.
// -----------------------------------------------------------

namespace Microsoft.Azure.Workflows.Sdk.Samples
{
    using Microsoft.Azure.Workflows.Sdk;

    public class MinimalOrderWorkflow : IWorkflowProvider
    {
        public FlowDefinition[] GetWorkflows()
        {
            var trigger = WorkflowTriggers.BuiltIn.CreateHttpTrigger().WithName("HttpTrigger");

            var sendMessage = WorkflowActions.ServiceProviders.Azurequeues("azureQueuesConnection")
                .PutMessage(
                    queueName: () => "orders",
                    message: () => $"New order received: {trigger.TriggerOutput.Body}")
                .WithName("Send_Queue_Message");

            var response = WorkflowActions.BuiltIn.Response(
                responseBody: () => $"Order queued with message Id: {sendMessage.Body.MessageId}")
                .WithName("HttpResponse");

            trigger.Then(sendMessage).Then(response);

            return new[] { WorkflowFactory.CreateStatefulWorkflow("MinimalOrderWorkflow", trigger) };
        }
    }
}
