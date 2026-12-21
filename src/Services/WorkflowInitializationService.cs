// -----------------------------------------------------------
// Copyright (c) Microsoft Corporation.  All rights reserved.
// -----------------------------------------------------------

namespace Microsoft.Azure.Workflows.Sdk.Agents.Services
{
    using System;
    using System.Collections.Generic;
    using Microsoft.Azure.Workflows.Sdk.Grpc;
    using Microsoft.Extensions.Hosting;

    /// <summary>
    /// Service that initializes workflows on application startup by collecting
    /// definitions from all registered <see cref="IWorkflowProvider"/> implementations.
    /// </summary>
    public class WorkflowInitializationService : IHostedService
    {
        private readonly IEnumerable<IWorkflowProvider> workflowProviders;
        private readonly IJobSessionService.IJobSessionServiceClient jobSessionServiceClient;
        private readonly WorkflowLoggerService loggerService;

        /// <summary>
        /// Collects workflow definitions before runtime registration.
        /// </summary>
        private readonly WorkflowDefinitionCollector workflowDefinitionCollector;

        /// <summary>
        /// Initializes a new instance of the <see cref="WorkflowInitializationService"/> class.
        /// </summary>
        /// <param name="workflowProviders">The registered workflow providers.</param>
        /// <param name="jobSessionServiceClient">The gRPC job session service client.</param>
        /// <param name="loggerService">The workflow logger service.</param>
        public WorkflowInitializationService(
            IEnumerable<IWorkflowProvider> workflowProviders,
            IJobSessionService.IJobSessionServiceClient jobSessionServiceClient,
            WorkflowLoggerService loggerService)
            : this(
                workflowProviders,
                jobSessionServiceClient,
                loggerService,
                new WorkflowDefinitionCollector())
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="WorkflowInitializationService"/> class.
        /// </summary>
        /// <param name="workflowProviders">The registered workflow providers.</param>
        /// <param name="jobSessionServiceClient">The gRPC job session service client.</param>
        /// <param name="loggerService">The workflow logger service.</param>
        /// <param name="workflowDefinitionCollector">The workflow definition collector.</param>
        public WorkflowInitializationService(
            IEnumerable<IWorkflowProvider> workflowProviders,
            IJobSessionService.IJobSessionServiceClient jobSessionServiceClient,
            WorkflowLoggerService loggerService,
            WorkflowDefinitionCollector workflowDefinitionCollector)
        {
            this.workflowProviders = workflowProviders;
            this.jobSessionServiceClient = jobSessionServiceClient;
            this.loggerService = loggerService;
            this.workflowDefinitionCollector = workflowDefinitionCollector;
        }

        /// <summary>
        /// Collects workflow definitions from all providers and sends them to the extension service.
        /// </summary>
        /// <param name="cancellationToken">The cancellation token.</param>
        public Task StartAsync(CancellationToken cancellationToken)
        {
            cancellationToken.ThrowIfCancellationRequested();

            var flows = this.workflowDefinitionCollector.Collect(this.workflowProviders);
            var workflowArtifacts = new CodefulWorkflowsArtifacts
            {
                Flows = flows,
            };
            this.loggerService?.LogDebug($"Retrieving codeful workflow artifacts '{flows.Count}'");
            this.loggerService?.LogDebug($"Creating workflows from worker '{workflowArtifacts.ToJson()}'");

            var response = this.jobSessionServiceClient.CreateWorkflows(new WorkflowsRequest { Workflows = workflowArtifacts.ToJson() });
            this.loggerService?.LogDebug($"Response got from calling the extension service '{response}'");

            return Task.CompletedTask;
        }

        /// <summary>
        /// Executes cleanup operations when the service stops.
        /// </summary>
        /// <param name="cancellationToken">The cancellation token.</param>
        public Task StopAsync(CancellationToken cancellationToken) => Task.CompletedTask;

    }
}
