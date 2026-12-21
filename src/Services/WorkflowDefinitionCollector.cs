// -----------------------------------------------------------
// Copyright (c) Microsoft Corporation.  All rights reserved.
// -----------------------------------------------------------

namespace Microsoft.Azure.Workflows.Sdk
{
    using System;
    using System.Collections.Generic;

    /// <summary>
    /// Collects workflow definitions from registered workflow providers.
    /// </summary>
    public sealed class WorkflowDefinitionCollector
    {
        /// <summary>
        /// Collects and validates workflow definitions from the specified providers.
        /// </summary>
        /// <param name="workflowProviders">The workflow providers to collect.</param>
        public CodefulWorkflowsArtifacts Collect(IEnumerable<IWorkflowProvider> workflowProviders)
        {
            if (workflowProviders == null)
            {
                throw new ArgumentNullException(nameof(workflowProviders));
            }

            var flows = new Dictionary<string, FlowDefinition>();

            foreach (var provider in workflowProviders)
            {
                if (provider == null)
                {
                    throw new InvalidOperationException("The workflow providers collection contains a null provider.");
                }

                var workflows = provider.GetWorkflows();
                if (workflows == null)
                {
                    continue;
                }

                foreach (var workflow in workflows)
                {
                    if (workflow == null)
                    {
                        throw new InvalidOperationException(
                            $"Workflow provider '{provider.GetType().FullName}' returned a null workflow.");
                    }

                    if (string.IsNullOrEmpty(workflow.Name))
                    {
                        throw new InvalidOperationException(
                            $"Workflow provider '{provider.GetType().FullName}' returned a workflow with a null or empty Name.");
                    }

                    if (flows.ContainsKey(workflow.Name))
                    {
                        throw new InvalidOperationException(
                            $"Duplicate workflow name '{workflow.Name}' detected. " +
                            $"Provider '{provider.GetType().FullName}' registered a workflow with a name that is already in use.");
                    }

                    flows[workflow.Name] = workflow;
                }
            }

            return new CodefulWorkflowsArtifacts
            {
                Flows = flows,
            };
        }
    }
}
