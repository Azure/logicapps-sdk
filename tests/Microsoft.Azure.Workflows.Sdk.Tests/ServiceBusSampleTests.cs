// Copyright (c) Microsoft Corporation. All rights reserved.
namespace Microsoft.Azure.Workflows.Sdk.Tests
{
    using Newtonsoft.Json.Linq;
    using Xunit;

    public class ServiceBusSampleTests
    {
        [Fact]
        public void OrderProcessingDoesNotQueueStatefulChildRuns()
        {
            IWorkflowProvider[] providers =
            {
                new Samples.ServiceBus.ParallelProcessing.ProcessOrderWorkflow(),
                new Samples.ServiceBus.LimitConcurrentRuns.ProcessOrderWorkflow(),
                new Samples.ServiceBus.LongRunningPeekLock.ProcessOrderWorkflow(),
                new Samples.ServiceBus.ClaimCheck.ProcessOrderWorkflow(),
                new Samples.ServiceBus.StrictOrderSession.ProcessOrderWorkflow(),
            };

            foreach (var provider in providers)
            {
                var workflow = Assert.Single(provider.GetWorkflows());
                Assert.Equal(FlowKind.Stateless, workflow.Kind);
                Assert.Contains("messageId", workflow.ToJson());
                Assert.NotNull(workflow.ToJToken()["definition"]["actions"]["upsert_order"]);
            }
        }

        [Fact]
        public void LongRunningWorkUsesDurableWaitsAndRenewsBeforeSettlement()
        {
            var workflows = new Samples.ServiceBus.LongRunningPeekLock.LongRunningPeekLockWorkflows().GetWorkflows();
            var workflow = workflows.Single(item => item.Name == "long-running-peeklock-stateful").ToJToken();
            var actions = workflow["definition"]["actions"];
            var loop = actions["renew_lock_until_done"]["actions"];

            Assert.Equal("Wait", loop["wait_before_renew"]["type"].ToObject<string>());
            Assert.Equal(20, loop["wait_before_renew"]["inputs"]["interval"]["count"].ToObject<int>());
            Assert.Contains("Skipped", loop["wait_before_renew"]["runAfter"]["set_lockHeld_false"].ToString());
            Assert.Equal("Wait", actions["process"]["actions"]["simulate_long_work"]["type"].ToObject<string>());
            Assert.Contains("Failed", actions["set_workDone"]["runAfter"]["process"].ToString());
            Assert.NotNull(actions["if_work_succeeded"]["actions"]["renew_before_complete"]);
            Assert.DoesNotContain("Thread", workflow.ToString());
        }

        [Fact]
        public void PeekLockBoundsOutstandingWorkAndRenewsBeforeProcessing()
        {
            var workflows = new Samples.ServiceBus.ParallelProcessing.ParallelProcessingWorkflows().GetWorkflows();
            var workflow = workflows.Single(item => item.Name == "orders-peek-lock").ToJToken();
            var trigger = workflow["definition"]["triggers"].Children<JProperty>().Single().Value;
            var actions = workflow["definition"]["actions"]["for_each_message"]["actions"];

            Assert.Equal(100, trigger["runtimeConfiguration"]["concurrency"]["runs"].ToObject<int>());
            Assert.NotNull(actions["renew_before_processing"]);
            Assert.Contains("renew_before_processing", actions["process_order"]["runAfter"].ToString());
        }

        [Fact]
        public void OrderedSessionRenewsBeforeEachMessageAndBeforeClose()
        {
            var workflow = Assert.Single(new Samples.ServiceBus.StrictOrderSession.StrictOrderSessionWorkflow().GetWorkflows()).ToJToken();
            var actions = workflow["definition"]["actions"];
            var orderedActions = actions["for_each_message_in_order"]["actions"]["if_session_is_running"]["actions"];

            Assert.NotNull(orderedActions["renew_session"]);
            Assert.Contains("renew_session", orderedActions["process_order"]["runAfter"].ToString());
            Assert.Contains("Failed", orderedActions["stop_after_settlement_failure"]["runAfter"]["complete_the_message"].ToString());
            Assert.Contains("renew_before_close", actions["close_the_session"]["runAfter"].ToString());
        }
    }
}
