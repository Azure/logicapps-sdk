// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using Microsoft.Azure.Workflows.Sdk.Samples.ServiceBus.ParallelProcessing;
using Microsoft.Azure.Workflows.Sdk;
using Microsoft.Extensions.Hosting;

var host = new HostBuilder()
    .ConfigureFunctionsWorkerDefaults()
    .ConfigureServices(services =>
    {
        WorkflowFactory.ConfigureServices(services);
        services.AddWorkflowProvider<ProcessOrderWorkflow>();
        services.AddWorkflowProvider<ParallelProcessingWorkflows>();
    })
    .Build();

host.Run();
