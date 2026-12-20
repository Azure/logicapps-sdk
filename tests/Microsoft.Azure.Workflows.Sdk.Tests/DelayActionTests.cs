// Copyright (c) Microsoft Corporation. All rights reserved.
namespace Microsoft.Azure.Workflows.Sdk.Tests
{
    using Xunit;

    public class DelayActionTests
    {
        [Fact]
        public void DelayEmitsDurableWaitInsteadOfAnExpression()
        {
            var trigger = WorkflowTriggers.BuiltIn.CreateHttpTrigger();
            trigger.Then(WorkflowActions.BuiltIn.Delay(TimeSpan.FromSeconds(180)).WithName("Wait"));
            var workflow = WorkflowFactory.CreateStatefulWorkflow("delay", trigger).ToJToken();
            var wait = workflow["definition"]?["actions"]?["wait"];

            Assert.NotNull(wait);
            Assert.Equal("Wait", wait["type"]?.ToObject<string>());
            Assert.Equal(180, wait["inputs"]?["interval"]?["count"]?.ToObject<int>());
            Assert.Equal("Second", wait["inputs"]?["interval"]?["unit"]?.ToObject<string>());
        }

        [Theory]
        [InlineData(0)]
        [InlineData(-1)]
        [InlineData(0.5)]
        public void DelayRejectsInvalidDuration(double seconds)
        {
            Assert.Throws<ArgumentOutOfRangeException>(() => WorkflowActions.BuiltIn.Delay(TimeSpan.FromSeconds(seconds)));
        }

        [Fact]
        public void DelayRejectsStatelessWorkflow()
        {
            var trigger = WorkflowTriggers.BuiltIn.CreateHttpTrigger();
            trigger.Then(WorkflowActions.BuiltIn.Delay(TimeSpan.FromSeconds(1)));
            Assert.Throws<InvalidOperationException>(() => WorkflowFactory.CreateStatelessWorkflow("delay", trigger));
        }
    }
}
