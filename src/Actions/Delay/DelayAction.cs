// Copyright (c) Microsoft Corporation. All rights reserved.
namespace Microsoft.Azure.Workflows.Sdk
{
    using Newtonsoft.Json.Linq;

    /// <summary>
    /// Suspends a stateful workflow using the runtime's durable timer.
    /// </summary>
    public sealed class DelayAction : WorkflowActionBase<DelayActionConfiguration>
    {
        private readonly int seconds;

        internal DelayAction(int seconds)
        {
            this.seconds = seconds;
        }

        internal override FlowTemplateAction BuildActionDefinition(string flowName, FlowKind? flowKind = null)
        {
            if (flowKind == FlowKind.Stateless)
            {
                throw new InvalidOperationException("Durable delays require a stateful workflow.");
            }

            return new FlowTemplateAction
            {
                Type = FlowTemplateOperationType.Wait,
                Inputs = JObject.FromObject(new { interval = new { count = this.seconds, unit = "Second" } }),
            };
        }
    }
}
