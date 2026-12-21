//------------------------------------------------------------
// Copyright (c) Microsoft Corporation.  All rights reserved.
//------------------------------------------------------------

namespace Microsoft.Azure.Workflows.Sdk.Connectors.Ascassessment
{
    using System.Linq.Expressions;
    using Microsoft.Azure.Workflows.Sdk.Expressions;
    using System.Runtime.Serialization;
    using Newtonsoft.Json;
    using Newtonsoft.Json.Linq;

    public class AscassessmentActions([ConnectionName] string connectionId)
    {
    }

    public class AscassessmentTriggers([ConnectionName] string connectionId)
    {
        [ConnectorOperation(Type = ConnectorType.ApiManagement, ConnectorName = "ascassessment")]
        public IWorkflowTrigger<ApiConnectionPollingTriggerConfiguration> AscAssessmentTriggerSubscribe()
        {
            return new DeferredWorkflowTrigger<ApiConnectionPollingTriggerConfiguration>(() =>
            {
                var apiCallPath = "/Microsoft.Security/Assessment/subscribe";
                var apiCallHttpMethod = "post";
                var callPayload = new ApiConnectionActionInput(apiCallPath, apiCallHttpMethod, connectionId);
                callPayload.Body = new BodyInput().ToJToken();
                return new ApiConnectionPollingTrigger(callPayload);
            });
        }
    }

    public class BodyInput
    {
        [JsonProperty("callback_url", DefaultValueHandling = DefaultValueHandling.Include)]
        internal string CallbackUrl { get; set; } = "#{listCallbackUrl()}";
    }
}

namespace Microsoft.Azure.Workflows.Sdk
{
    using Microsoft.Azure.Workflows.Sdk.Connectors.Ascassessment;

    public partial class WorkflowManagedActions
    {
        public AscassessmentActions Ascassessment(string connectionId) => new AscassessmentActions(connectionId);
    }

    public partial class WorkflowManagedTriggers
    {
        public AscassessmentTriggers Ascassessment(string connectionId) => new AscassessmentTriggers(connectionId);
    }
}