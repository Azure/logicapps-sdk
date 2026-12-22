//------------------------------------------------------------
// Copyright (c) Microsoft Corporation.  All rights reserved.
//------------------------------------------------------------

namespace Microsoft.Azure.Workflows.Sdk.Connectors.Ctwo
{
    using System.Linq.Expressions;
    using Microsoft.Azure.Workflows.Sdk.Expressions;
    using System.Runtime.Serialization;
    using Newtonsoft.Json;
    using Newtonsoft.Json.Linq;

    public class CtwoActions([ConnectionName] string connectionId)
    {
        [ConnectorOperation(Type = ConnectorType.ApiManagement, ConnectorName = "ctwo")]
        public IBodyWorkflowAction<string, ApiConnectionActionConfiguration> SetSessionFailed(Expression<Func<string>> sessionId, Expression<Func<SetSessionFailedBodyInput>> body)
        {
            var __workflow_sessionId = WorkflowExpression.Compile(sessionId, nameof(sessionId), required: true);
            var __workflow_body = WorkflowExpression.Compile(body, nameof(body), required: true);
            return new DeferredBodyAction<string, ApiConnectionActionConfiguration>(() =>
            {
                var apiCallPath = "/powerautomate/v1/actions/setsessionfailed";
                var apiCallHttpMethod = "post";
                var callPayload = new ApiConnectionActionInput(apiCallPath, apiCallHttpMethod, connectionId);
                callPayload.Queries["sessionId"] = ExpressionConverter.Convert(__workflow_sessionId);
                callPayload.Body = ExpressionConverter.ConvertO(__workflow_body);
                return new ApiConnectionAction<string>(callPayload);
            });
        }

        [ConnectorOperation(Type = ConnectorType.ApiManagement, ConnectorName = "ctwo")]
        public IBodyWorkflowAction<string, ApiConnectionActionConfiguration> AddLogToSession(Expression<Func<string>> sessionId, Expression<Func<AddLogToSessionBodyInput>> body)
        {
            var __workflow_sessionId = WorkflowExpression.Compile(sessionId, nameof(sessionId), required: true);
            var __workflow_body = WorkflowExpression.Compile(body, nameof(body), required: true);
            return new DeferredBodyAction<string, ApiConnectionActionConfiguration>(() =>
            {
                var apiCallPath = "/powerautomate/v1/actions/log";
                var apiCallHttpMethod = "post";
                var callPayload = new ApiConnectionActionInput(apiCallPath, apiCallHttpMethod, connectionId);
                callPayload.Queries["sessionId"] = ExpressionConverter.Convert(__workflow_sessionId);
                callPayload.Body = ExpressionConverter.ConvertO(__workflow_body);
                return new ApiConnectionAction<string>(callPayload);
            });
        }

        [ConnectorOperation(Type = ConnectorType.ApiManagement, ConnectorName = "ctwo")]
        public IBodyWorkflowAction<string, ApiConnectionActionConfiguration> AssignForm(Expression<Func<string>> formId, Expression<Func<AssignFormBodyInput>> body = null)
        {
            var __workflow_formId = WorkflowExpression.Compile(formId, nameof(formId), required: true);
            var __workflow_body = WorkflowExpression.Compile(body, nameof(body), required: false);
            return new DeferredBodyAction<string, ApiConnectionActionConfiguration>(() =>
            {
                var apiCallPath = ExpressionConverter.Convert(WorkflowExpression.GeneratedPath("/public/v2/robotToHumanHelpRequests/{0}/assign", __workflow_formId.WithUrlEncoding(1)));
                var apiCallHttpMethod = "patch";
                var callPayload = new ApiConnectionActionInput(apiCallPath, apiCallHttpMethod, connectionId);
                if (__workflow_body != null)
                    callPayload.Body = ExpressionConverter.ConvertO(__workflow_body);
                return new ApiConnectionAction<string>(callPayload);
            });
        }

        [ConnectorOperation(Type = ConnectorType.ApiManagement, ConnectorName = "ctwo")]
        public IBodyWorkflowAction<string, ApiConnectionActionConfiguration> UnassignForm(Expression<Func<string>> formId)
        {
            var __workflow_formId = WorkflowExpression.Compile(formId, nameof(formId), required: true);
            return new DeferredBodyAction<string, ApiConnectionActionConfiguration>(() =>
            {
                var apiCallPath = ExpressionConverter.Convert(WorkflowExpression.GeneratedPath("/public/v2/robotToHumanHelpRequests/{0}/unassign", __workflow_formId.WithUrlEncoding(1)));
                var apiCallHttpMethod = "patch";
                var callPayload = new ApiConnectionActionInput(apiCallPath, apiCallHttpMethod, connectionId);
                return new ApiConnectionAction<string>(callPayload);
            });
        }

        [ConnectorOperation(Type = ConnectorType.ApiManagement, ConnectorName = "ctwo")]
        public IBodyWorkflowAction<string, ApiConnectionActionConfiguration> CompleteForm(Expression<Func<string>> formId, Expression<Func<CompleteFormBodyInput>> body = null)
        {
            var __workflow_formId = WorkflowExpression.Compile(formId, nameof(formId), required: true);
            var __workflow_body = WorkflowExpression.Compile(body, nameof(body), required: false);
            return new DeferredBodyAction<string, ApiConnectionActionConfiguration>(() =>
            {
                var apiCallPath = ExpressionConverter.Convert(WorkflowExpression.GeneratedPath("/public/v2/robotToHumanHelpRequests/{0}/complete", __workflow_formId.WithUrlEncoding(1)));
                var apiCallHttpMethod = "patch";
                var callPayload = new ApiConnectionActionInput(apiCallPath, apiCallHttpMethod, connectionId);
                if (__workflow_body != null)
                    callPayload.Body = ExpressionConverter.ConvertO(__workflow_body);
                return new ApiConnectionAction<string>(callPayload);
            });
        }

        [ConnectorOperation(Type = ConnectorType.ApiManagement, ConnectorName = "ctwo")]
        public IBodyWorkflowAction<string, ApiConnectionActionConfiguration> SetItemData(Expression<Func<string>> queueItemId, Expression<Func<SetItemDataBodyInput>> body = null)
        {
            var __workflow_queueItemId = WorkflowExpression.Compile(queueItemId, nameof(queueItemId), required: true);
            var __workflow_body = WorkflowExpression.Compile(body, nameof(body), required: false);
            return new DeferredBodyAction<string, ApiConnectionActionConfiguration>(() =>
            {
                var apiCallPath = ExpressionConverter.Convert(WorkflowExpression.GeneratedPath("/universalqueues/v2/items/{0}/data", __workflow_queueItemId.WithUrlEncoding(1)));
                var apiCallHttpMethod = "post";
                var callPayload = new ApiConnectionActionInput(apiCallPath, apiCallHttpMethod, connectionId);
                if (__workflow_body != null)
                    callPayload.Body = ExpressionConverter.ConvertO(__workflow_body);
                return new ApiConnectionAction<string>(callPayload);
            });
        }

        [ConnectorOperation(Type = ConnectorType.ApiManagement, ConnectorName = "ctwo")]
        public IBodyWorkflowAction<string, ApiConnectionActionConfiguration> UnlockItem(Expression<Func<string>> queueItemId)
        {
            var __workflow_queueItemId = WorkflowExpression.Compile(queueItemId, nameof(queueItemId), required: true);
            return new DeferredBodyAction<string, ApiConnectionActionConfiguration>(() =>
            {
                var apiCallPath = ExpressionConverter.Convert(WorkflowExpression.GeneratedPath("/universalqueues/v2/items/{0}/unlock", __workflow_queueItemId.WithUrlEncoding(1)));
                var apiCallHttpMethod = "patch";
                var callPayload = new ApiConnectionActionInput(apiCallPath, apiCallHttpMethod, connectionId);
                return new ApiConnectionAction<string>(callPayload);
            });
        }

        [ConnectorOperation(Type = ConnectorType.ApiManagement, ConnectorName = "ctwo")]
        public IBodyWorkflowAction<string, ApiConnectionActionConfiguration> SetItemState(Expression<Func<string>> queueItemId, Expression<Func<SetItemStateBodyInput>> body = null)
        {
            var __workflow_queueItemId = WorkflowExpression.Compile(queueItemId, nameof(queueItemId), required: true);
            var __workflow_body = WorkflowExpression.Compile(body, nameof(body), required: false);
            return new DeferredBodyAction<string, ApiConnectionActionConfiguration>(() =>
            {
                var apiCallPath = ExpressionConverter.Convert(WorkflowExpression.GeneratedPath("/universalqueues/v2/items/{0}/setstate", __workflow_queueItemId.WithUrlEncoding(1)));
                var apiCallHttpMethod = "post";
                var callPayload = new ApiConnectionActionInput(apiCallPath, apiCallHttpMethod, connectionId);
                if (__workflow_body != null)
                    callPayload.Body = ExpressionConverter.ConvertO(__workflow_body);
                return new ApiConnectionAction<string>(callPayload);
            });
        }

        [ConnectorOperation(Type = ConnectorType.ApiManagement, ConnectorName = "ctwo")]
        public IBodyWorkflowAction<string, ApiConnectionActionConfiguration> RetryItem(Expression<Func<int>> queueItemId, Expression<Func<int>> stateId = null, Expression<Func<string>> state = null, Expression<Func<int>> workflowTaskId = null, Expression<Func<int>> appId = null)
        {
            var __workflow_queueItemId = WorkflowExpression.Compile(queueItemId, nameof(queueItemId), required: true);
            var __workflow_stateId = WorkflowExpression.Compile(stateId, nameof(stateId), required: false);
            var __workflow_state = WorkflowExpression.Compile(state, nameof(state), required: false);
            var __workflow_workflowTaskId = WorkflowExpression.Compile(workflowTaskId, nameof(workflowTaskId), required: false);
            var __workflow_appId = WorkflowExpression.Compile(appId, nameof(appId), required: false);
            return new DeferredBodyAction<string, ApiConnectionActionConfiguration>(() =>
            {
                var apiCallPath = ExpressionConverter.Convert(WorkflowExpression.GeneratedPath("/universalqueues/v2/items/{0}/retry", __workflow_queueItemId.WithUrlEncoding(1)));
                var apiCallHttpMethod = "patch";
                var callPayload = new ApiConnectionActionInput(apiCallPath, apiCallHttpMethod, connectionId);
                if (__workflow_stateId != null)
                    callPayload.Queries["stateId"] = ExpressionConverter.Convert(__workflow_stateId);
                if (__workflow_state != null)
                    callPayload.Queries["state"] = ExpressionConverter.Convert(__workflow_state);
                if (__workflow_workflowTaskId != null)
                    callPayload.Queries["workflowTaskId"] = ExpressionConverter.Convert(__workflow_workflowTaskId);
                if (__workflow_appId != null)
                    callPayload.Queries["appId"] = ExpressionConverter.Convert(__workflow_appId);
                return new ApiConnectionAction<string>(callPayload);
            });
        }

        [ConnectorOperation(Type = ConnectorType.ApiManagement, ConnectorName = "ctwo")]
        public IBodyWorkflowAction<string, ApiConnectionActionConfiguration> AddItemLog(Expression<Func<string>> queueItemId, Expression<Func<AddItemLogBodyInput>> body = null)
        {
            var __workflow_queueItemId = WorkflowExpression.Compile(queueItemId, nameof(queueItemId), required: true);
            var __workflow_body = WorkflowExpression.Compile(body, nameof(body), required: false);
            return new DeferredBodyAction<string, ApiConnectionActionConfiguration>(() =>
            {
                var apiCallPath = ExpressionConverter.Convert(WorkflowExpression.GeneratedPath("/universalqueues/v2/items/{0}/log", __workflow_queueItemId.WithUrlEncoding(1)));
                var apiCallHttpMethod = "post";
                var callPayload = new ApiConnectionActionInput(apiCallPath, apiCallHttpMethod, connectionId);
                if (__workflow_body != null)
                    callPayload.Body = ExpressionConverter.ConvertO(__workflow_body);
                return new ApiConnectionAction<string>(callPayload);
            });
        }

        [ConnectorOperation(Type = ConnectorType.ApiManagement, ConnectorName = "ctwo")]
        public IBodyWorkflowAction<string, ApiConnectionActionConfiguration> RemoveItemTag(Expression<Func<string>> queueItemId, Expression<Func<string>> tags = null)
        {
            var __workflow_queueItemId = WorkflowExpression.Compile(queueItemId, nameof(queueItemId), required: true);
            var __workflow_tags = WorkflowExpression.Compile(tags, nameof(tags), required: false);
            return new DeferredBodyAction<string, ApiConnectionActionConfiguration>(() =>
            {
                var apiCallPath = ExpressionConverter.Convert(WorkflowExpression.GeneratedPath("/universalqueues/v2/items/{0}/tag", __workflow_queueItemId.WithUrlEncoding(1)));
                var apiCallHttpMethod = "delete";
                var callPayload = new ApiConnectionActionInput(apiCallPath, apiCallHttpMethod, connectionId);
                if (__workflow_tags != null)
                    callPayload.Queries["tags"] = ExpressionConverter.Convert(__workflow_tags);
                return new ApiConnectionAction<string>(callPayload);
            });
        }

        [ConnectorOperation(Type = ConnectorType.ApiManagement, ConnectorName = "ctwo")]
        public IBodyWorkflowAction<string, ApiConnectionActionConfiguration> AddItemTag(Expression<Func<string>> queueItemId, Expression<Func<AddItemTagBodyInput>> body = null)
        {
            var __workflow_queueItemId = WorkflowExpression.Compile(queueItemId, nameof(queueItemId), required: true);
            var __workflow_body = WorkflowExpression.Compile(body, nameof(body), required: false);
            return new DeferredBodyAction<string, ApiConnectionActionConfiguration>(() =>
            {
                var apiCallPath = ExpressionConverter.Convert(WorkflowExpression.GeneratedPath("/universalqueues/v2/items/{0}/tag", __workflow_queueItemId.WithUrlEncoding(1)));
                var apiCallHttpMethod = "patch";
                var callPayload = new ApiConnectionActionInput(apiCallPath, apiCallHttpMethod, connectionId);
                if (__workflow_body != null)
                    callPayload.Body = ExpressionConverter.ConvertO(__workflow_body);
                return new ApiConnectionAction<string>(callPayload);
            });
        }

        [ConnectorOperation(Type = ConnectorType.ApiManagement, ConnectorName = "ctwo")]
        public IBodyWorkflowAction<string, ApiConnectionActionConfiguration> CreateItemState(Expression<Func<CreateItemStateBodyInput>> body)
        {
            var __workflow_body = WorkflowExpression.Compile(body, nameof(body), required: true);
            return new DeferredBodyAction<string, ApiConnectionActionConfiguration>(() =>
            {
                var apiCallPath = "/universalqueues/v2/states";
                var apiCallHttpMethod = "post";
                var callPayload = new ApiConnectionActionInput(apiCallPath, apiCallHttpMethod, connectionId);
                callPayload.Body = ExpressionConverter.ConvertO(__workflow_body);
                return new ApiConnectionAction<string>(callPayload);
            });
        }
    }

    public class CtwoTriggers([ConnectionName] string connectionId)
    {
        [ConnectorOperation(Type = ConnectorType.ApiManagement, ConnectorName = "ctwo")]
        public IBodyWorkflowTrigger<StartFlowWithoutTimeoutResponse, ApiConnectionPollingTriggerConfiguration> StartFlowWithoutTimeout(Expression<Func<int>> taskId)
        {
            var __workflow_taskId = WorkflowExpression.Compile(taskId, nameof(taskId), required: true);
            return new DeferredBodyTrigger<StartFlowWithoutTimeoutResponse, ApiConnectionPollingTriggerConfiguration>(() =>
            {
                var apiCallPath = "/trigger/powerautomate/v1/trigger/ConsumePendingSessions";
                var apiCallHttpMethod = "post";
                var callPayload = new ApiConnectionActionInput(apiCallPath, apiCallHttpMethod, connectionId);
                callPayload.Queries["taskId"] = ExpressionConverter.Convert(__workflow_taskId);
                return new ApiConnectionPollingTrigger<StartFlowWithoutTimeoutResponse>(callPayload);
            });
        }

        [ConnectorOperation(Type = ConnectorType.ApiManagement, ConnectorName = "ctwo")]
        public IBodyWorkflowTrigger<StartFlowWithTimeoutResponse, ApiConnectionPollingTriggerConfiguration> StartFlowWithTimeout(Expression<Func<int>> taskId, Expression<Func<int>> timeout)
        {
            var __workflow_taskId = WorkflowExpression.Compile(taskId, nameof(taskId), required: true);
            var __workflow_timeout = WorkflowExpression.Compile(timeout, nameof(timeout), required: true);
            return new DeferredBodyTrigger<StartFlowWithTimeoutResponse, ApiConnectionPollingTriggerConfiguration>(() =>
            {
                var apiCallPath = "/trigger/powerautomate/v1/trigger/ConsumePendingSessionsWithRequiredTimeout";
                var apiCallHttpMethod = "post";
                var callPayload = new ApiConnectionActionInput(apiCallPath, apiCallHttpMethod, connectionId);
                callPayload.Queries["taskId"] = ExpressionConverter.Convert(__workflow_taskId);
                callPayload.Queries["timeout"] = ExpressionConverter.Convert(__workflow_timeout);
                return new ApiConnectionPollingTrigger<StartFlowWithTimeoutResponse>(callPayload);
            });
        }
    }

    public class SetSessionFailedBodyInput
    {
        public SetSessionFailedBodyInput(string details)
        {
            this.Details = details;
        }

        [JsonProperty("details", DefaultValueHandling = DefaultValueHandling.Include)]
        public string Details { get; set; }
    }

    public class AddLogToSessionBodyInput
    {
        public AddLogToSessionBodyInput(AddLogToSessionBodyInputLevelType level, string message)
        {
            this.Level = level;
            this.Message = message;
        }

        [JsonProperty("level", DefaultValueHandling = DefaultValueHandling.Include)]
        public AddLogToSessionBodyInputLevelType Level { get; set; }

        [JsonProperty("message", DefaultValueHandling = DefaultValueHandling.Include)]
        public string Message { get; set; }
    }

    [Newtonsoft.Json.JsonConverter(typeof(Newtonsoft.Json.Converters.StringEnumConverter))]
    public enum AddLogToSessionBodyInputLevelType
    {
        Trace,
        Debug,
        Information,
        Warning,
        Error,
        Critical
    }

    public class AssignFormBodyInput
    {
        [JsonProperty("userId")]
        public int? UserId { get; set; }
    }

    public class CompleteFormBodyInput
    {
        [JsonProperty("completedAt")]
        public string CompletedAt { get; set; }
    }

    public class SetItemDataBodyInput
    {
        [JsonProperty("data")]
        public JToken Data { get; set; }

        [JsonProperty("created")]
        public string Created { get; set; }
    }

    public class SetItemStateBodyInput
    {
        [JsonProperty("state")]
        public string State { get; set; }
    }

    public class AddItemLogBodyInput
    {
        [JsonProperty("level")]
        public AddItemLogBodyInputLevelType? Level { get; set; }

        [JsonProperty("message")]
        public string Message { get; set; }
    }

    [Newtonsoft.Json.JsonConverter(typeof(Newtonsoft.Json.Converters.StringEnumConverter))]
    public enum AddItemLogBodyInputLevelType
    {
        Information,
        Warning,
        Exception
    }

    public class AddItemTagBodyInput
    {
        [JsonProperty("tags")]
        public string Tags { get; set; }
    }

    public class CreateItemStateBodyInput
    {
        public CreateItemStateBodyInput(BodyInputStateType state, int queueId)
        {
            this.State = state;
            this.QueueId = queueId;
        }

        [JsonProperty("name")]
        public string Name { get; set; }

        [JsonProperty("responseTimeCalculationBasis", DefaultValueHandling = DefaultValueHandling.Include)]
        public BodyInputResponseTimeCalculationBasisType ResponseTimeCalculationBasis { get; set; } = global::Microsoft.Azure.Workflows.Sdk.Connectors.Ctwo.BodyInputResponseTimeCalculationBasisType.ItemStateEnterTime;

        [JsonProperty("state", DefaultValueHandling = DefaultValueHandling.Include)]
        public BodyInputStateType State { get; set; }

        [JsonProperty("queueId", DefaultValueHandling = DefaultValueHandling.Include)]
        public int QueueId { get; set; }

        [JsonProperty("description")]
        public string Description { get; set; }

        [JsonProperty("timeSavedPerItem")]
        public int? TimeSavedPerItem { get; set; }

        [JsonProperty("valueGeneratedPerItem")]
        public int? ValueGeneratedPerItem { get; set; }

        [JsonProperty("includeInReports", DefaultValueHandling = DefaultValueHandling.Include)]
        public bool? IncludeInReports { get; set; } = true;
    }

    [Newtonsoft.Json.JsonConverter(typeof(Newtonsoft.Json.Converters.StringEnumConverter))]
    public enum BodyInputResponseTimeCalculationBasisType
    {
        ItemStateEnterTime,
        ItemCreationTime,
        ItemDeferTimeWithEnterTimeFallback,
        ItemDeferTimeWithCreationTimeFallback
    }

    [Newtonsoft.Json.JsonConverter(typeof(Newtonsoft.Json.Converters.StringEnumConverter))]
    public enum BodyInputStateType
    {
        Pending,
        Completed,
        Referred
    }

    public class StartFlowWithoutTimeoutResponse
    {
        [JsonProperty("sessions")]
        public StartFlowWithoutTimeoutResponseSessionsTypeItem[] Sessions { get; set; }
    }

    public class StartFlowWithoutTimeoutResponseSessionsTypeItem
    {
        [JsonProperty("sessionId")]
        public int SessionId { get; set; }

        [JsonProperty("workflowTaskId")]
        public int WorkflowTaskId { get; set; }

        [JsonProperty("workflowName")]
        public string WorkflowName { get; set; }

        [JsonProperty("taskName")]
        public string TaskName { get; set; }

        [JsonProperty("created")]
        public string Created { get; set; }

        [JsonProperty("processInputValues")]
        public JToken ProcessInputValues { get; set; }
    }

    public class StartFlowWithTimeoutResponse
    {
        [JsonProperty("sessions")]
        public StartFlowWithTimeoutResponseSessionsTypeItem[] Sessions { get; set; }
    }

    public class StartFlowWithTimeoutResponseSessionsTypeItem
    {
        [JsonProperty("sessionId")]
        public int SessionId { get; set; }

        [JsonProperty("workflowTaskId")]
        public int WorkflowTaskId { get; set; }

        [JsonProperty("workflowName")]
        public string WorkflowName { get; set; }

        [JsonProperty("taskName")]
        public string TaskName { get; set; }

        [JsonProperty("created")]
        public string Created { get; set; }

        [JsonProperty("processInputValues")]
        public JToken ProcessInputValues { get; set; }
    }
}

namespace Microsoft.Azure.Workflows.Sdk
{
    using Microsoft.Azure.Workflows.Sdk.Connectors.Ctwo;

    public partial class WorkflowManagedActions
    {
        public CtwoActions Ctwo(string connectionId) => new CtwoActions(connectionId);
    }

    public partial class WorkflowManagedTriggers
    {
        public CtwoTriggers Ctwo(string connectionId) => new CtwoTriggers(connectionId);
    }
}