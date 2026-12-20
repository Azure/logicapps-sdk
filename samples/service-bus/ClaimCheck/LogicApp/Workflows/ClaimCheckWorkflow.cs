// -----------------------------------------------------------
// Copyright (c) Microsoft Corporation.  All rights reserved.
// -----------------------------------------------------------
namespace Microsoft.Azure.Workflows.Sdk.Samples.ServiceBus.ClaimCheck
{
    using Microsoft.Azure.Workflows.Sdk;

    /// <summary>
    /// Claim check: the message holds a blob reference, and the workflow reads the payload from Blob Storage.
    /// </summary>
    public class ClaimCheckWorkflow : IWorkflowProvider
    {
        public FlowDefinition[] GetWorkflows()
        {
            var trigger = WorkflowTriggers.ServiceProviders.ServiceBus("serviceBus")
                .ReceiveQueueMessages(queueName: () => "orders", isSessionsEnabled: () => false, maxMessageBatchSize: () => 10)
                .WithName("When_messages_are_available_in_a_queue");

            var forEach = WorkflowActions.BuiltIn.Control.ForEach(
                    items: () => trigger.TriggerBody,
                    actions: message =>
                    {
                        var read = WorkflowActions.ServiceProviders.AzureBlob("blob")
                            .ReadBlob(
                                containerName: () => message["contentData"]["container"].ToString(),
                                blobName: () => message["contentData"]["blobName"].ToString())
                            .WithName("Read_payload_blob");

                        var process = WorkflowActions.BuiltIn
                            .NestedWorkflow(
                                workflowReferenceName: ProcessOrderWorkflow.Name,
                                requestBody: () => new { messageId = message["messageId"], order = read.Body.Content })
                            .WithName("Process_order");

                        var delete = WorkflowActions.ServiceProviders.AzureBlob("blob")
                            .DeleteBlob(
                                containerName: () => message["contentData"]["container"].ToString(),
                                blobName: () => message["contentData"]["blobName"].ToString())
                            .WithName("Delete_payload_blob");

                        return read.Then(process).Then(delete);
                    })
                .WithIterationConcurrency(10)
                .WithName("For_each_message");

            trigger.Then(forEach);

            return new[] { WorkflowFactory.CreateStatefulWorkflow("orders-claim-check", trigger) };
        }
    }
}
