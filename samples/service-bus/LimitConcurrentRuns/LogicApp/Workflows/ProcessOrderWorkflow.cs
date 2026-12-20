// -----------------------------------------------------------
// Copyright (c) Microsoft Corporation.  All rights reserved.
// -----------------------------------------------------------
namespace Microsoft.Azure.Workflows.Sdk.Samples.ServiceBus.LimitConcurrentRuns
{
    using System;
    using System.Net;
    using Microsoft.Azure.Workflows.Sdk;
    using Newtonsoft.Json.Linq;

    /// <summary>
    /// Child workflow that transforms, enriches, and stores one order. The Service Bus samples call it per message.
    /// </summary>
    public class ProcessOrderWorkflow : IWorkflowProvider
    {
        public const string Name = "process-order-stateless";

        public FlowDefinition[] GetWorkflows()
        {
            var trigger = WorkflowTriggers.BuiltIn.CreateHttpTrigger().WithName("manual");
            trigger.WithClientTrackingId(() => trigger.TriggerOutput.Body["messageId"].ToString());

            // NOTE: Parents send the order as a JSON string (Service Bus content) or as an object (claim check).
            var order = WorkflowActions.BuiltIn.Compose<JToken>(() =>
                    trigger.TriggerOutput.Body["order"].Type == JTokenType.String
                        ? JToken.Parse((string)trigger.TriggerOutput.Body["order"])
                        : trigger.TriggerOutput.Body["order"])
                .WithName("Parse_order");

            var enrich = WorkflowActions.BuiltIn.Compose<JObject>(() => new JObject
                {
                    new JProperty("id", (string)trigger.TriggerOutput.Body["messageId"] ?? (string)order.Output["orderId"]),
                    new JProperty("orderId", order.Output["orderId"]),
                    new JProperty("region", order.Output["region"]),
                    new JProperty("quantity", (int?)order.Output["quantity"] ?? 0),
                    new JProperty("unitPrice", (double?)order.Output["unitPrice"] ?? 0),
                    new JProperty("total", ((int?)order.Output["quantity"] ?? 0) * ((double?)order.Output["unitPrice"] ?? 0)),
                    new JProperty("processedAtUtc", DateTime.UtcNow),
                })
                .WithName("Transform_and_enrich_order");

            var upsert = WorkflowActions.ServiceProviders.AzureCosmosDB("cosmos")
                .CreateOrUpdateDocument(
                    databaseId: () => "msgpat",
                    containerId: () => "items",
                    item: () => $"{enrich.Output}",
                    isUpsert: () => true)
                .WithName("Upsert_order");

            var success = WorkflowActions.BuiltIn.Response(
                    statusCode: () => HttpStatusCode.OK,
                    responseBody: () => enrich.Output)
                .WithName("Response");

            var failure = WorkflowActions.BuiltIn.Response(
                    statusCode: () => HttpStatusCode.InternalServerError,
                    responseBody: () => "process-order failed")
                .WithName("Response_failure");

            trigger
                .Then(order)
                .Then(enrich)
                .Then(upsert)
                .Then(parent => new[]
                {
                    parent.Then(success, runAfter: new[] { FlowStatus.Succeeded }),
                    parent.Then(failure, runAfter: new[] { FlowStatus.Failed, FlowStatus.TimedOut, FlowStatus.Skipped }),
                });

            return new[] { WorkflowFactory.CreateStatelessWorkflow(ProcessOrderWorkflow.Name, trigger) };
        }
    }
}
