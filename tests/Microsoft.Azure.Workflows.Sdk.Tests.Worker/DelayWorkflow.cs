// Copyright (c) Microsoft Corporation. All rights reserved.
namespace Microsoft.Azure.Workflows.Sdk.Tests
{
    /// <summary>
    /// Exercises the durable delay through the real Functions host.
    /// </summary>
    public class DelayWorkflow : IWorkflowProvider
    {
        public FlowDefinition[] GetWorkflows()
        {
            var trigger = WorkflowTriggers.BuiltIn.CreateHttpTrigger().WithName("manual");
            trigger
                .Then(WorkflowActions.BuiltIn.Delay(TimeSpan.FromSeconds(2)).WithName("wait"))
                .Then(WorkflowActions.BuiltIn.Response(responseBody: () => new { delayed = true }).WithName("response"));

            return new[] { WorkflowFactory.CreateStatefulWorkflow("durable-delay-test", trigger) };
        }
    }
}
