// -----------------------------------------------------------
// Copyright (c) Microsoft Corporation.  All rights reserved.
// -----------------------------------------------------------
namespace Microsoft.Azure.Workflows.Sdk.Samples.ServiceBus.LimitConcurrentRuns
{
    using System.Net;
    using System.Threading.Tasks;
    using Microsoft.Azure.Workflows.Sdk;
    using Newtonsoft.Json.Linq;

    /// <summary>
    /// Child workflow that transforms, enriches, and stores one order. The Service Bus samples call it per message.
    /// </summary>
    public class ProcessOrderWorkflow : IWorkflowProvider
    {
        public const string Name = "process-order";

        public FlowDefinition[] GetWorkflows()
        {
            var trigger = WorkflowTriggers.BuiltIn.CreateHttpTrigger().WithName("manual");

            var enrich = WorkflowActions.BuiltIn.CustomCode<JObject>(ProcessOrderWorkflow.TransformAndEnrichAsync)
                .WithName("Transform_and_enrich_order");

            var upsert = WorkflowActions.ServiceProviders.AzureCosmosDB("cosmos")
                .CreateOrUpdateDocument(
                    databaseId: () => "msgpat",
                    containerId: () => "items",
                    item: () => $"{enrich.Body}",
                    isUpsert: () => true)
                .WithName("Upsert_order");

            var success = WorkflowActions.BuiltIn.Response(
                    statusCode: () => HttpStatusCode.OK,
                    responseBody: () => enrich.Body)
                .WithName("Response");

            var failure = WorkflowActions.BuiltIn.Response(
                    statusCode: () => HttpStatusCode.InternalServerError,
                    responseBody: () => "process-order failed")
                .WithName("Response_failure");

            trigger
                .Then(enrich)
                .Then(upsert)
                .Then(parent => new[]
                {
                    parent.Then(success, runAfter: new[] { FlowStatus.Succeeded }),
                    parent.Then(failure, runAfter: new[] { FlowStatus.Failed, FlowStatus.TimedOut, FlowStatus.Skipped }),
                });

            return new[] { WorkflowFactory.CreateStatelessWorkflow(ProcessOrderWorkflow.Name, trigger) };
        }

        private static async Task<JObject> TransformAndEnrichAsync(WorkflowContext context)
        {
            var body = (await context.GetTriggerResults().ConfigureAwait(continueOnCapturedContext: false)).Outputs?["body"];
            var order = body?["order"] as JObject ?? new JObject();
            var quantity = order.Value<int?>("quantity") ?? 0;
            var unitPrice = order.Value<double?>("unitPrice") ?? 0;

            return new JObject
            {
                ["id"] = body?["messageId"]?.ToString() ?? order.Value<string>("orderId"),
                ["orderId"] = order.Value<string>("orderId"),
                ["region"] = order.Value<string>("region"),
                ["quantity"] = quantity,
                ["unitPrice"] = unitPrice,
                ["total"] = quantity * unitPrice,
                ["processedAtUtc"] = System.DateTime.UtcNow,
            };
        }
    }
}
