//------------------------------------------------------------
// Copyright (c) Microsoft Corporation.  All rights reserved.
//------------------------------------------------------------

namespace Microsoft.Azure.Workflows.Sdk.Connectors.Doyouok
{
    using System.Linq.Expressions;
    using Microsoft.Azure.Workflows.Sdk.Expressions;
    using System.Runtime.Serialization;
    using Newtonsoft.Json;
    using Newtonsoft.Json.Linq;

    public class DoyouokActions([ConnectionName] string connectionId)
    {
        [ConnectorOperation(Type = ConnectorType.ApiManagement, ConnectorName = "doyouok")]
        public IBodyWorkflowAction<ReportRunResult, ApiConnectionActionConfiguration> ReportRun(Expression<Func<BodyInput>> body)
        {
            var __workflow_body = WorkflowExpression.Compile(body, nameof(body), required: true);
            return new DeferredBodyAction<ReportRunResult, ApiConnectionActionConfiguration>(() =>
            {
                var apiCallPath = "/report-run";
                var apiCallHttpMethod = "post";
                var callPayload = new ApiConnectionActionInput(apiCallPath, apiCallHttpMethod, connectionId);
                callPayload.Body = ExpressionConverter.ConvertO(__workflow_body);
                return new ApiConnectionAction<ReportRunResult>(callPayload);
            });
        }
    }

    public class DoyouokTriggers([ConnectionName] string connectionId)
    {
    }

    public class ReportRunResult
    {
        [JsonProperty("checkId")]
        public string CheckId { get; set; }

        [JsonProperty("name")]
        public string CheckName { get; set; }

        [JsonProperty("status")]
        public string ReportedResult { get; set; }

        [JsonProperty("created")]
        public bool CheckCreated { get; set; }
    }

    public class BodyInput
    {
        [JsonProperty("checkName")]
        public string CheckName { get; set; }

        [JsonProperty("intervalMinutes", DefaultValueHandling = DefaultValueHandling.Include)]
        public int? ExpectedIntervalMinutes { get; set; } = 1440;

        [JsonProperty("checkId")]
        public string ExistingCheck { get; set; }

        [JsonProperty("result", DefaultValueHandling = DefaultValueHandling.Include)]
        public BodyInputResultType Result { get; set; } = global::Microsoft.Azure.Workflows.Sdk.Connectors.Doyouok.BodyInputResultType.Success;

        [JsonProperty("failureReason")]
        public string FailureReason { get; set; }
    }

    [Newtonsoft.Json.JsonConverter(typeof(Newtonsoft.Json.Converters.StringEnumConverter))]
    public enum BodyInputResultType
    {
        [EnumMember(Value = "success")]
        Success,
        [EnumMember(Value = "fail")]
        Failure
    }
}

namespace Microsoft.Azure.Workflows.Sdk
{
    using Microsoft.Azure.Workflows.Sdk.Connectors.Doyouok;

    public partial class WorkflowManagedActions
    {
        public DoyouokActions Doyouok(string connectionId) => new DoyouokActions(connectionId);
    }

    public partial class WorkflowManagedTriggers
    {
        public DoyouokTriggers Doyouok(string connectionId) => new DoyouokTriggers(connectionId);
    }
}