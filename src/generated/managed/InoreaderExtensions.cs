//------------------------------------------------------------
// Copyright (c) Microsoft Corporation.  All rights reserved.
//------------------------------------------------------------

namespace Microsoft.Azure.Workflows.Sdk.Connectors.Inoreader
{
    using System.Linq.Expressions;
    using Microsoft.Azure.Workflows.Sdk.Expressions;
    using System.Runtime.Serialization;
    using Newtonsoft.Json;
    using Newtonsoft.Json.Linq;

    public class InoreaderActions([ConnectionName] string connectionId)
    {
        [ConnectorOperation(Type = ConnectorType.ApiManagement, ConnectorName = "inoreader")]
        public IBodyWorkflowAction<AddSubscriptionResponse, ApiConnectionActionConfiguration> AddSubscription(Expression<Func<AddSubscriptionBodyInput>> body)
        {
            var __workflow_body = WorkflowExpression.Compile(body, nameof(body), required: true);
            return new DeferredBodyAction<AddSubscriptionResponse, ApiConnectionActionConfiguration>(() =>
            {
                var apiCallPath = "/subscription/quickadd";
                var apiCallHttpMethod = "post";
                var callPayload = new ApiConnectionActionInput(apiCallPath, apiCallHttpMethod, connectionId);
                callPayload.Body = ExpressionConverter.ConvertO(__workflow_body);
                return new ApiConnectionAction<AddSubscriptionResponse>(callPayload);
            });
        }

        [ConnectorOperation(Type = ConnectorType.ApiManagement, ConnectorName = "inoreader")]
        public IWorkflowAction<ApiConnectionActionConfiguration> EditSubscription(Expression<Func<string>> streamId, Expression<Func<EditSubscriptionBodyInput>> body)
        {
            var __workflow_streamId = WorkflowExpression.Compile(streamId, nameof(streamId), required: true);
            var __workflow_body = WorkflowExpression.Compile(body, nameof(body), required: true);
            return new DeferredWorkflowAction<ApiConnectionActionConfiguration>(() =>
            {
                var apiCallPath = "/subscription/edit";
                var apiCallHttpMethod = "post";
                var callPayload = new ApiConnectionActionInput(apiCallPath, apiCallHttpMethod, connectionId);
                callPayload.Queries["streamId"] = ExpressionConverter.Convert(__workflow_streamId);
                callPayload.Body = ExpressionConverter.ConvertO(__workflow_body);
                return new ApiConnectionAction(callPayload);
            });
        }

        [ConnectorOperation(Type = ConnectorType.ApiManagement, ConnectorName = "inoreader")]
        public IWorkflowAction<ApiConnectionActionConfiguration> UnsubscribeSubscription(Expression<Func<string>> streamId)
        {
            var __workflow_streamId = WorkflowExpression.Compile(streamId, nameof(streamId), required: true);
            return new DeferredWorkflowAction<ApiConnectionActionConfiguration>(() =>
            {
                var apiCallPath = "/unsubscribe/subscription/edit";
                var apiCallHttpMethod = "post";
                var callPayload = new ApiConnectionActionInput(apiCallPath, apiCallHttpMethod, connectionId);
                callPayload.Queries["streamId"] = ExpressionConverter.Convert(__workflow_streamId);
                return new ApiConnectionAction(callPayload);
            });
        }

        [ConnectorOperation(Type = ConnectorType.ApiManagement, ConnectorName = "inoreader")]
        public IWorkflowAction<ApiConnectionActionConfiguration> RemoveSubscriptionFromFolder(Expression<Func<string>> streamId, Expression<Func<string>> tagId)
        {
            var __workflow_streamId = WorkflowExpression.Compile(streamId, nameof(streamId), required: true);
            var __workflow_tagId = WorkflowExpression.Compile(tagId, nameof(tagId), required: true);
            return new DeferredWorkflowAction<ApiConnectionActionConfiguration>(() =>
            {
                var apiCallPath = "/remove/subscription/edit";
                var apiCallHttpMethod = "post";
                var callPayload = new ApiConnectionActionInput(apiCallPath, apiCallHttpMethod, connectionId);
                callPayload.Queries["streamId"] = ExpressionConverter.Convert(__workflow_streamId);
                callPayload.Queries["tagId"] = ExpressionConverter.Convert(__workflow_tagId);
                return new ApiConnectionAction(callPayload);
            });
        }

        [ConnectorOperation(Type = ConnectorType.ApiManagement, ConnectorName = "inoreader")]
        public IWorkflowAction<ApiConnectionActionConfiguration> AddSubscriptionToFolder(Expression<Func<string>> streamId, Expression<Func<string>> tagId)
        {
            var __workflow_streamId = WorkflowExpression.Compile(streamId, nameof(streamId), required: true);
            var __workflow_tagId = WorkflowExpression.Compile(tagId, nameof(tagId), required: true);
            return new DeferredWorkflowAction<ApiConnectionActionConfiguration>(() =>
            {
                var apiCallPath = "/add/subscription/edit";
                var apiCallHttpMethod = "post";
                var callPayload = new ApiConnectionActionInput(apiCallPath, apiCallHttpMethod, connectionId);
                callPayload.Queries["streamId"] = ExpressionConverter.Convert(__workflow_streamId);
                callPayload.Queries["tagId"] = ExpressionConverter.Convert(__workflow_tagId);
                return new ApiConnectionAction(callPayload);
            });
        }

        [ConnectorOperation(Type = ConnectorType.ApiManagement, ConnectorName = "inoreader")]
        public IWorkflowAction<ApiConnectionActionConfiguration> DeleteTag(Expression<Func<string>> tagId)
        {
            var __workflow_tagId = WorkflowExpression.Compile(tagId, nameof(tagId), required: true);
            return new DeferredWorkflowAction<ApiConnectionActionConfiguration>(() =>
            {
                var apiCallPath = "/disable-tag";
                var apiCallHttpMethod = "post";
                var callPayload = new ApiConnectionActionInput(apiCallPath, apiCallHttpMethod, connectionId);
                callPayload.Queries["tagId"] = ExpressionConverter.Convert(__workflow_tagId);
                return new ApiConnectionAction(callPayload);
            });
        }

        [ConnectorOperation(Type = ConnectorType.ApiManagement, ConnectorName = "inoreader")]
        public IBodyWorkflowAction<UnreadCount, ApiConnectionActionConfiguration> GetUnreadCountForStream(Expression<Func<string>> streamId)
        {
            var __workflow_streamId = WorkflowExpression.Compile(streamId, nameof(streamId), required: true);
            return new DeferredBodyAction<UnreadCount, ApiConnectionActionConfiguration>(() =>
            {
                var apiCallPath = "/single/unread-count";
                var apiCallHttpMethod = "get";
                var callPayload = new ApiConnectionActionInput(apiCallPath, apiCallHttpMethod, connectionId);
                callPayload.Queries["streamId"] = ExpressionConverter.Convert(__workflow_streamId);
                return new ApiConnectionAction<UnreadCount>(callPayload);
            });
        }

        [ConnectorOperation(Type = ConnectorType.ApiManagement, ConnectorName = "inoreader")]
        public IBodyWorkflowAction<UnreadCount[], ApiConnectionActionConfiguration> GetUnreadCount()
        {
            return new DeferredBodyAction<UnreadCount[], ApiConnectionActionConfiguration>(() =>
            {
                var apiCallPath = "/unread-count";
                var apiCallHttpMethod = "get";
                var callPayload = new ApiConnectionActionInput(apiCallPath, apiCallHttpMethod, connectionId);
                return new ApiConnectionAction<UnreadCount[]>(callPayload);
            });
        }

        [ConnectorOperation(Type = ConnectorType.ApiManagement, ConnectorName = "inoreader")]
        public IBodyWorkflowAction<StreamContentsResponseItem[], ApiConnectionActionConfiguration> StreamContents(Expression<Func<string>> streamId, Expression<Func<int>> n = null)
        {
            var __workflow_streamId = WorkflowExpression.Compile(streamId, nameof(streamId), required: true);
            var __workflow_n = WorkflowExpression.Compile(n, nameof(n), required: false);
            return new DeferredBodyAction<StreamContentsResponseItem[], ApiConnectionActionConfiguration>(() =>
            {
                var apiCallPath = ExpressionConverter.Convert(WorkflowExpression.GeneratedPath("/stream/contents/{0}", __workflow_streamId.WithUrlEncoding(1)));
                var apiCallHttpMethod = "get";
                var callPayload = new ApiConnectionActionInput(apiCallPath, apiCallHttpMethod, connectionId);
                if (__workflow_n != null)
                    callPayload.Queries["n"] = ExpressionConverter.Convert(__workflow_n);
                return new ApiConnectionAction<StreamContentsResponseItem[]>(callPayload);
            });
        }
    }

    public class InoreaderTriggers([ConnectionName] string connectionId)
    {
        [ConnectorOperation(Type = ConnectorType.ApiManagement, ConnectorName = "inoreader")]
        public IBodyWorkflowTrigger<Subscription[], ApiConnectionPollingTriggerConfiguration> OnNewSubscription()
        {
            return new DeferredBodyTrigger<Subscription[], ApiConnectionPollingTriggerConfiguration>(() =>
            {
                var apiCallPath = "/trigger/subscription/list";
                var apiCallHttpMethod = "get";
                var callPayload = new ApiConnectionActionInput(apiCallPath, apiCallHttpMethod, connectionId);
                return new ApiConnectionPollingTrigger<Subscription[]>(callPayload);
            });
        }

        [ConnectorOperation(Type = ConnectorType.ApiManagement, ConnectorName = "inoreader")]
        public IBodyWorkflowTrigger<UnreadCount, ApiConnectionPollingTriggerConfiguration> OnUnreadItemCountForStreamExceedsTarget(Expression<Func<string>> streamId, Expression<Func<int>> target)
        {
            var __workflow_streamId = WorkflowExpression.Compile(streamId, nameof(streamId), required: true);
            var __workflow_target = WorkflowExpression.Compile(target, nameof(target), required: true);
            return new DeferredBodyTrigger<UnreadCount, ApiConnectionPollingTriggerConfiguration>(() =>
            {
                var apiCallPath = "/trigger/unread-count";
                var apiCallHttpMethod = "get";
                var callPayload = new ApiConnectionActionInput(apiCallPath, apiCallHttpMethod, connectionId);
                callPayload.Queries["streamId"] = ExpressionConverter.Convert(__workflow_streamId);
                callPayload.Queries["target"] = ExpressionConverter.Convert(__workflow_target);
                return new ApiConnectionPollingTrigger<UnreadCount>(callPayload);
            });
        }
    }

    public class AddSubscriptionResponse
    {
        [JsonProperty("numResults")]
        public bool NumResults { get; set; }

        [JsonProperty("streamId")]
        public string StreamId { get; set; }

        [JsonProperty("streamName")]
        public string StreamName { get; set; }
    }

    public class AddSubscriptionBodyInput
    {
        [JsonProperty("quickadd")]
        public string Quickadd { get; set; }
    }

    public class EditSubscriptionBodyInput
    {
        public EditSubscriptionBodyInput(string t)
        {
            this.T = t;
        }

        [JsonProperty("t", DefaultValueHandling = DefaultValueHandling.Include)]
        public string T { get; set; }
    }

    public class UnreadCount
    {
        [JsonProperty("count")]
        public JToken Count { get; set; }

        [JsonProperty("timestamp")]
        public string Timestamp { get; set; }
    }

    public class StreamContentsResponseItem
    {
        [JsonProperty("author")]
        public string Author { get; set; }

        [JsonProperty("url")]
        public string Url { get; set; }

        [JsonProperty("id")]
        public string Id { get; set; }

        [JsonProperty("published")]
        public string Published { get; set; }

        [JsonProperty("summary")]
        public StreamContentsResponseItemSummaryType Summary { get; set; }

        [JsonProperty("timestamp")]
        public string Timestamp { get; set; }

        [JsonProperty("title")]
        public string Title { get; set; }

        [JsonProperty("updated")]
        public string Updated { get; set; }
    }

    public class StreamContentsResponseItemSummaryType
    {
        [JsonProperty("content")]
        public string Content { get; set; }

        [JsonProperty("direction")]
        public string Direction { get; set; }
    }

    public class Subscription
    {
        [JsonProperty("id")]
        public string Id { get; set; }

        [JsonProperty("title")]
        public string Title { get; set; }

        [JsonProperty("categories")]
        public SubscriptionCategoriesTypeItem[] Categories { get; set; }

        [JsonProperty("sortid")]
        public string Sortid { get; set; }

        [JsonProperty("timestamp")]
        public string Timestamp { get; set; }

        [JsonProperty("url")]
        public string Url { get; set; }

        [JsonProperty("htmlUrl")]
        public string HtmlUrl { get; set; }

        [JsonProperty("iconUrl")]
        public string IconUrl { get; set; }
    }

    public class SubscriptionCategoriesTypeItem
    {
        [JsonProperty("id")]
        public string Id { get; set; }

        [JsonProperty("label")]
        public string Label { get; set; }
    }
}

namespace Microsoft.Azure.Workflows.Sdk
{
    using Microsoft.Azure.Workflows.Sdk.Connectors.Inoreader;

    public partial class WorkflowManagedActions
    {
        public InoreaderActions Inoreader(string connectionId) => new InoreaderActions(connectionId);
    }

    public partial class WorkflowManagedTriggers
    {
        public InoreaderTriggers Inoreader(string connectionId) => new InoreaderTriggers(connectionId);
    }
}