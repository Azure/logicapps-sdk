// Copyright (c) Microsoft Corporation. All rights reserved.
namespace Microsoft.Azure.Workflows.Sdk.Tests
{
    using System.Linq.Expressions;
    using Xunit;

    public class NestedWorkflowActionTests
    {
        [Fact]
        public void NestedWorkflowSerializesLiteralReferenceAndExpressionInputs()
        {
            var source = WorkflowActions.BuiltIn.Compose<string>(() => "value").WithName("Source");
            var action = WorkflowActions.BuiltIn.NestedWorkflow(
                workflowReferenceName: "ChildWorkflow",
                requestBody: () => new { value = "body" },
                headers: new Dictionary<string, Expression<Func<string>>>
                {
                    { "x-test", () => "value" },
                    { "x-dynamic", () => source.Output },
                });

            var definition = action.GetActionDefinition("flow", FlowKind.Stateful).ToJToken();

            Assert.Equal("ChildWorkflow", definition["inputs"]?["host"]?["workflow"]?["id"]?.ToObject<string>());
            Assert.StartsWith("#{", definition["inputs"]?["body"]?.ToObject<string>());
            Assert.Equal("value", definition["inputs"]?["headers"]?["x-test"]?.ToObject<string>());
            Assert.StartsWith("#{", definition["inputs"]?["headers"]?["x-dynamic"]?.ToObject<string>());
            Assert.Contains("outputs(\"Source\")", definition["inputs"]?["headers"]?["x-dynamic"]?.ToObject<string>());
        }

        [Fact]
        public void NestedWorkflowRejectsDuplicateHeaderNamesIgnoringCase()
        {
            var headers = new Dictionary<string, Expression<Func<string>>>
            {
                { "x-test", () => "first" },
                { "X-Test", () => "second" },
            };

            var exception = Assert.Throws<ArgumentException>(
                () => WorkflowActions.BuiltIn.NestedWorkflow("ChildWorkflow", headers: headers));

            Assert.Equal("headers", exception.ParamName);
        }

        [Theory]
        [InlineData(null)]
        [InlineData("")]
        [InlineData(" ")]
        public void NestedWorkflowRejectsMissingReferenceName(string workflowReferenceName)
        {
            var exception = Assert.Throws<ArgumentException>(
                () => WorkflowActions.BuiltIn.NestedWorkflow(workflowReferenceName));

            Assert.Equal("workflowReferenceName", exception.ParamName);
        }
    }
}
