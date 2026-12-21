//------------------------------------------------------------
// Copyright (c) Microsoft Corporation.  All rights reserved.
//------------------------------------------------------------

namespace Microsoft.Azure.Workflows.Sdk.Connectors.Featheryforms
{
    using System.Linq.Expressions;
    using Microsoft.Azure.Workflows.Sdk.Expressions;
    using System.Runtime.Serialization;
    using Newtonsoft.Json;
    using Newtonsoft.Json.Linq;

    public class FeatheryformsActions([ConnectionName] string connectionId)
    {
    }

    public class FeatheryformsTriggers([ConnectionName] string connectionId)
    {
        [ConnectorOperation(Type = ConnectorType.ApiManagement, ConnectorName = "featheryforms")]
        public IBodyWorkflowTrigger<FormCompletionResponse, ApiConnectionPollingTriggerConfiguration> FormCompletion(Expression<Func<string>> formKey)
        {
            var __workflow_formKey = WorkflowExpression.Compile(formKey, nameof(formKey), required: true);
            return new DeferredBodyTrigger<FormCompletionResponse, ApiConnectionPollingTriggerConfiguration>(() =>
            {
                var apiCallPath = "/trigger/power-automate/poll/form_completion/";
                var apiCallHttpMethod = "get";
                var callPayload = new ApiConnectionActionInput(apiCallPath, apiCallHttpMethod, connectionId);
                callPayload.Queries["form_key"] = ExpressionConverter.Convert(__workflow_formKey);
                return new ApiConnectionPollingTrigger<FormCompletionResponse>(callPayload);
            });
        }

        [ConnectorOperation(Type = ConnectorType.ApiManagement, ConnectorName = "featheryforms")]
        public IBodyWorkflowTrigger<DataReceivedResponse, ApiConnectionPollingTriggerConfiguration> DataReceived(Expression<Func<string>> formKey)
        {
            var __workflow_formKey = WorkflowExpression.Compile(formKey, nameof(formKey), required: true);
            return new DeferredBodyTrigger<DataReceivedResponse, ApiConnectionPollingTriggerConfiguration>(() =>
            {
                var apiCallPath = "/trigger/power-automate/poll/data_received/";
                var apiCallHttpMethod = "get";
                var callPayload = new ApiConnectionActionInput(apiCallPath, apiCallHttpMethod, connectionId);
                callPayload.Queries["form_key"] = ExpressionConverter.Convert(__workflow_formKey);
                return new ApiConnectionPollingTrigger<DataReceivedResponse>(callPayload);
            });
        }

        [ConnectorOperation(Type = ConnectorType.ApiManagement, ConnectorName = "featheryforms")]
        public IBodyWorkflowTrigger<NewFileResponse, ApiConnectionPollingTriggerConfiguration> NewFile(Expression<Func<string>> formKey)
        {
            var __workflow_formKey = WorkflowExpression.Compile(formKey, nameof(formKey), required: true);
            return new DeferredBodyTrigger<NewFileResponse, ApiConnectionPollingTriggerConfiguration>(() =>
            {
                var apiCallPath = "/trigger/power-automate/poll/file/";
                var apiCallHttpMethod = "get";
                var callPayload = new ApiConnectionActionInput(apiCallPath, apiCallHttpMethod, connectionId);
                callPayload.Queries["form_key"] = ExpressionConverter.Convert(__workflow_formKey);
                return new ApiConnectionPollingTrigger<NewFileResponse>(callPayload);
            });
        }
    }

    public class FormCompletionResponse
    {
        [JsonProperty("results")]
        public FormCompletionResponseResultsTypeItem[] Results { get; set; }
    }

    public class FormCompletionResponseResultsTypeItem
    {
        [JsonProperty("id")]
        public string Id { get; set; }

        [JsonProperty("Submission Completed At")]
        public string SubmissionCompletedAt { get; set; }

        [JsonProperty("Submission Updated At")]
        public string SubmissionUpdatedAt { get; set; }
    }

    public class DataReceivedResponse
    {
        [JsonProperty("requested_at")]
        public string RequestedAt { get; set; }

        [JsonProperty("results")]
        public JToken[] Results { get; set; }
    }

    public class NewFileResponse
    {
        [JsonProperty("requested_at")]
        public string RequestedAt { get; set; }

        [JsonProperty("results")]
        public JToken[] Results { get; set; }
    }
}

namespace Microsoft.Azure.Workflows.Sdk
{
    using Microsoft.Azure.Workflows.Sdk.Connectors.Featheryforms;

    public partial class WorkflowManagedActions
    {
        public FeatheryformsActions Featheryforms(string connectionId) => new FeatheryformsActions(connectionId);
    }

    public partial class WorkflowManagedTriggers
    {
        public FeatheryformsTriggers Featheryforms(string connectionId) => new FeatheryformsTriggers(connectionId);
    }
}