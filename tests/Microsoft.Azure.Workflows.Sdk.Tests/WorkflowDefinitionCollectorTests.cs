// Copyright (c) Microsoft Corporation. All rights reserved.
namespace Microsoft.Azure.Workflows.Sdk.Tests
{
    using Microsoft.Azure.Workflows.Sdk.Agents.Services;
    using Microsoft.Azure.Workflows.Sdk.Grpc;
    using Microsoft.Extensions.DependencyInjection;
    using Xunit;

    public class WorkflowDefinitionCollectorTests
    {
        [Fact]
        public void CollectsWorkflowsFromSelectedProvider()
        {
            var collector = new WorkflowDefinitionCollector();

            var artifacts = collector.Collect(new IWorkflowProvider[]
            {
                new TestWorkflowProvider("first", "second"),
            });

            Assert.Equal(new[] { "first", "second" }, artifacts.Flows.Keys);
        }

        [Fact]
        public void RejectsDuplicateWorkflowNames()
        {
            var collector = new WorkflowDefinitionCollector();

            var exception = Assert.Throws<InvalidOperationException>(() =>
                collector.Collect(new IWorkflowProvider[]
                {
                    new TestWorkflowProvider("duplicate"),
                    new TestWorkflowProvider("duplicate"),
                }));

            Assert.Contains("Duplicate workflow name 'duplicate'", exception.Message);
        }

        [Fact]
        public void RejectsEmptyWorkflowNames()
        {
            var collector = new WorkflowDefinitionCollector();

            var exception = Assert.Throws<InvalidOperationException>(() =>
                collector.Collect(new IWorkflowProvider[]
                {
                    new TestWorkflowProvider(string.Empty),
                }));

            Assert.Contains("null or empty Name", exception.Message);
        }

        [Fact]
        public void ConfigureDefinitionServicesRegistersCollectorWithoutRuntimeServices()
        {
            var services = new ServiceCollection();

            WorkflowFactory.ConfigureDefinitionServices(services);

            using var provider = services.BuildServiceProvider();
            Assert.NotNull(provider.GetRequiredService<WorkflowDefinitionCollector>());
        }

        [Fact]
        public void WorkflowInitializationServicePreservesOriginalConstructor()
        {
            Assert.NotNull(
                typeof(WorkflowInitializationService).GetConstructor(
                    new[]
                    {
                        typeof(IEnumerable<IWorkflowProvider>),
                        typeof(IJobSessionService.IJobSessionServiceClient),
                        typeof(WorkflowLoggerService),
                    }));
        }

        private sealed class TestWorkflowProvider : IWorkflowProvider
        {
            private readonly string[] workflowNames;

            public TestWorkflowProvider(params string[] workflowNames)
            {
                this.workflowNames = workflowNames;
            }

            public FlowDefinition[] GetWorkflows()
            {
                return this.workflowNames
                    .Select(name => new FlowDefinition { Name = name })
                    .ToArray();
            }
        }
    }
}
