//------------------------------------------------------------
// Copyright (c) Microsoft Corporation.  All rights reserved.
//------------------------------------------------------------

namespace Microsoft.Azure.Workflows.Sdk.Connectors.Ventoocasper
{
    using System.Linq.Expressions;
    using Microsoft.Azure.Workflows.Sdk.Expressions;
    using System.Runtime.Serialization;
    using Newtonsoft.Json;
    using Newtonsoft.Json.Linq;

    public class VentoocasperActions([ConnectionName] string connectionId)
    {
        [ConnectorOperation(Type = ConnectorType.ApiManagement, ConnectorName = "ventoocasper")]
        public IBodyWorkflowAction<AgentPage, ApiConnectionActionConfiguration> ListAgents(Expression<Func<int>> limit = null, Expression<Func<string>> after = null)
        {
            var __workflow_limit = WorkflowExpression.Compile(limit, nameof(limit), required: false);
            var __workflow_after = WorkflowExpression.Compile(after, nameof(after), required: false);
            return new DeferredBodyAction<AgentPage, ApiConnectionActionConfiguration>(() =>
            {
                var apiCallPath = "/api/v1/agents";
                var apiCallHttpMethod = "get";
                var callPayload = new ApiConnectionActionInput(apiCallPath, apiCallHttpMethod, connectionId);
                if (__workflow_limit != null)
                    callPayload.Queries["limit"] = ExpressionConverter.Convert(__workflow_limit);
                if (__workflow_after != null)
                    callPayload.Queries["after"] = ExpressionConverter.Convert(__workflow_after);
                return new ApiConnectionAction<AgentPage>(callPayload);
            });
        }

        [ConnectorOperation(Type = ConnectorType.ApiManagement, ConnectorName = "ventoocasper")]
        public IBodyWorkflowAction<Reply, ApiConnectionActionConfiguration> AskAgent(Expression<Func<AskAgentBodyInput>> body, Expression<Func<string>> idempotencyKey = null)
        {
            var __workflow_body = WorkflowExpression.Compile(body, nameof(body), required: true);
            var __workflow_idempotencyKey = WorkflowExpression.Compile(idempotencyKey, nameof(idempotencyKey), required: false);
            return new DeferredBodyAction<Reply, ApiConnectionActionConfiguration>(() =>
            {
                var apiCallPath = "/api/v1/conversations";
                var apiCallHttpMethod = "post";
                var callPayload = new ApiConnectionActionInput(apiCallPath, apiCallHttpMethod, connectionId);
                if (__workflow_idempotencyKey != null)
                    callPayload.Headers["Idempotency-Key"] = ExpressionConverter.Convert(__workflow_idempotencyKey);
                callPayload.Body = ExpressionConverter.ConvertO(__workflow_body);
                return new ApiConnectionAction<Reply>(callPayload);
            });
        }

        [ConnectorOperation(Type = ConnectorType.ApiManagement, ConnectorName = "ventoocasper")]
        public IBodyWorkflowAction<Conversation, ApiConnectionActionConfiguration> GetConversation(Expression<Func<string>> id)
        {
            var __workflow_id = WorkflowExpression.Compile(id, nameof(id), required: true);
            return new DeferredBodyAction<Conversation, ApiConnectionActionConfiguration>(() =>
            {
                var apiCallPath = ExpressionConverter.Convert(WorkflowExpression.GeneratedPath("/api/v1/conversations/{0}", __workflow_id.WithUrlEncoding(1)));
                var apiCallHttpMethod = "get";
                var callPayload = new ApiConnectionActionInput(apiCallPath, apiCallHttpMethod, connectionId);
                return new ApiConnectionAction<Conversation>(callPayload);
            });
        }

        [ConnectorOperation(Type = ConnectorType.ApiManagement, ConnectorName = "ventoocasper")]
        public IBodyWorkflowAction<Reply, ApiConnectionActionConfiguration> SendMessage(Expression<Func<string>> id, Expression<Func<SendMessageBodyInput>> body, Expression<Func<string>> idempotencyKey = null)
        {
            var __workflow_id = WorkflowExpression.Compile(id, nameof(id), required: true);
            var __workflow_body = WorkflowExpression.Compile(body, nameof(body), required: true);
            var __workflow_idempotencyKey = WorkflowExpression.Compile(idempotencyKey, nameof(idempotencyKey), required: false);
            return new DeferredBodyAction<Reply, ApiConnectionActionConfiguration>(() =>
            {
                var apiCallPath = ExpressionConverter.Convert(WorkflowExpression.GeneratedPath("/api/v1/conversations/{0}/items", __workflow_id.WithUrlEncoding(1)));
                var apiCallHttpMethod = "post";
                var callPayload = new ApiConnectionActionInput(apiCallPath, apiCallHttpMethod, connectionId);
                if (__workflow_idempotencyKey != null)
                    callPayload.Headers["Idempotency-Key"] = ExpressionConverter.Convert(__workflow_idempotencyKey);
                callPayload.Body = ExpressionConverter.ConvertO(__workflow_body);
                return new ApiConnectionAction<Reply>(callPayload);
            });
        }

        [ConnectorOperation(Type = ConnectorType.ApiManagement, ConnectorName = "ventoocasper")]
        public IBodyWorkflowAction<Reply, ApiConnectionActionConfiguration> GetReply(Expression<Func<string>> id, Expression<Func<string>> item)
        {
            var __workflow_id = WorkflowExpression.Compile(id, nameof(id), required: true);
            var __workflow_item = WorkflowExpression.Compile(item, nameof(item), required: true);
            return new DeferredBodyAction<Reply, ApiConnectionActionConfiguration>(() =>
            {
                var apiCallPath = ExpressionConverter.Convert(WorkflowExpression.GeneratedPath("/api/v1/conversations/{0}/items/{1}/reply", __workflow_id.WithUrlEncoding(1), __workflow_item.WithUrlEncoding(1)));
                var apiCallHttpMethod = "get";
                var callPayload = new ApiConnectionActionInput(apiCallPath, apiCallHttpMethod, connectionId);
                return new ApiConnectionAction<Reply>(callPayload);
            });
        }
    }

    public class VentoocasperTriggers([ConnectionName] string connectionId)
    {
    }

    public class AgentPage
    {
        [JsonProperty("items")]
        public Agent[] Agents { get; set; }

        [JsonProperty("next")]
        public string Next { get; set; }
    }

    public class Agent
    {
        [JsonProperty("id")]
        public string AgentId { get; set; }

        [JsonProperty("handle")]
        public string AgentHandle { get; set; }

        [JsonProperty("display_name")]
        public string AgentName { get; set; }

        [JsonProperty("description")]
        public string AgentDescription { get; set; }

        [JsonProperty("output_format")]
        public string OutputFormat { get; set; }
    }

    public class Reply
    {
        [JsonProperty("item_id")]
        public string MessageId { get; set; }

        [JsonProperty("status")]
        public string Status { get; set; }

        [JsonProperty("activation_id")]
        public string ActivationId { get; set; }

        [JsonProperty("started_at")]
        public string StartedAt { get; set; }

        [JsonProperty("settled_at")]
        public string SettledAt { get; set; }

        [JsonProperty("reason")]
        public string FailureReason { get; set; }

        [JsonProperty("limit")]
        public string BudgetLimit { get; set; }

        [JsonProperty("cause")]
        public string FailureCause { get; set; }

        [JsonProperty("answer")]
        public Answer Answer { get; set; }

        [JsonProperty("text")]
        public string AnswerText { get; set; }
    }

    public class Answer
    {
        [JsonProperty("id")]
        public string AnswerId { get; set; }

        [JsonProperty("conversation_id")]
        public string ConversationId { get; set; }

        [JsonProperty("created_at")]
        public string AnsweredAt { get; set; }

        [JsonProperty("content")]
        public AnswerAnswerContentTypeItem[] AnswerContent { get; set; }
    }

    public class AnswerAnswerContentTypeItem
    {
        [JsonProperty("type")]
        public string PartType { get; set; }

        [JsonProperty("text")]
        public string PartText { get; set; }
    }

    public class AskAgentBodyInput
    {
        public AskAgentBodyInput(string agent, NewItem item)
        {
            this.Agent = agent;
            this.Item = item;
        }

        [JsonProperty("agent_id", DefaultValueHandling = DefaultValueHandling.Include)]
        public string Agent { get; set; }

        [JsonProperty("title")]
        public string Title { get; set; }

        [JsonProperty("item", DefaultValueHandling = DefaultValueHandling.Include)]
        public NewItem Item { get; set; }
    }

    public class NewItem
    {
        public NewItem(NewItemContentTypeItem[] content)
        {
            this.Content = content;
        }

        [JsonProperty("kind", DefaultValueHandling = DefaultValueHandling.Include)]
        internal NewItemKindType Kind { get; set; } = global::Microsoft.Azure.Workflows.Sdk.Connectors.Ventoocasper.NewItemKindType.Message;

        [JsonProperty("content", DefaultValueHandling = DefaultValueHandling.Include)]
        public NewItemContentTypeItem[] Content { get; set; }

        [JsonProperty("mentions")]
        public string[] Mentions { get; set; }
    }

    [Newtonsoft.Json.JsonConverter(typeof(Newtonsoft.Json.Converters.StringEnumConverter))]
    public enum NewItemKindType
    {
        [EnumMember(Value = "message")]
        Message
    }

    public class NewItemContentTypeItem
    {
        public NewItemContentTypeItem(string text)
        {
            this.Text = text;
        }

        [JsonProperty("type", DefaultValueHandling = DefaultValueHandling.Include)]
        internal NewItemContentTypeItemPartTypeType PartType { get; set; } = global::Microsoft.Azure.Workflows.Sdk.Connectors.Ventoocasper.NewItemContentTypeItemPartTypeType.Text;

        [JsonProperty("text", DefaultValueHandling = DefaultValueHandling.Include)]
        public string Text { get; set; }
    }

    [Newtonsoft.Json.JsonConverter(typeof(Newtonsoft.Json.Converters.StringEnumConverter))]
    public enum NewItemContentTypeItemPartTypeType
    {
        [EnumMember(Value = "text")]
        Text
    }

    public class Conversation
    {
        [JsonProperty("id")]
        public string ConversationId { get; set; }

        [JsonProperty("agent_id")]
        public string AgentId { get; set; }

        [JsonProperty("title")]
        public string Title { get; set; }

        [JsonProperty("kind")]
        public string ConversationKind { get; set; }

        [JsonProperty("agent_state")]
        public string AgentState { get; set; }

        [JsonProperty("link")]
        public string Link { get; set; }

        [JsonProperty("created_at")]
        public string CreatedAt { get; set; }

        [JsonProperty("last_activity_at")]
        public string LastActivityAt { get; set; }
    }

    public class SendMessageBodyInput
    {
        public SendMessageBodyInput(BodyInputContentTypeItem[] content)
        {
            this.Content = content;
        }

        [JsonProperty("kind", DefaultValueHandling = DefaultValueHandling.Include)]
        internal BodyInputKindType Kind { get; set; } = global::Microsoft.Azure.Workflows.Sdk.Connectors.Ventoocasper.BodyInputKindType.Message;

        [JsonProperty("content", DefaultValueHandling = DefaultValueHandling.Include)]
        public BodyInputContentTypeItem[] Content { get; set; }

        [JsonProperty("mentions")]
        public string[] Mentions { get; set; }
    }

    [Newtonsoft.Json.JsonConverter(typeof(Newtonsoft.Json.Converters.StringEnumConverter))]
    public enum BodyInputKindType
    {
        [EnumMember(Value = "message")]
        Message
    }

    public class BodyInputContentTypeItem
    {
        public BodyInputContentTypeItem(string text)
        {
            this.Text = text;
        }

        [JsonProperty("type", DefaultValueHandling = DefaultValueHandling.Include)]
        internal BodyInputContentTypeItemPartTypeType PartType { get; set; } = global::Microsoft.Azure.Workflows.Sdk.Connectors.Ventoocasper.BodyInputContentTypeItemPartTypeType.Text;

        [JsonProperty("text", DefaultValueHandling = DefaultValueHandling.Include)]
        public string Text { get; set; }
    }

    [Newtonsoft.Json.JsonConverter(typeof(Newtonsoft.Json.Converters.StringEnumConverter))]
    public enum BodyInputContentTypeItemPartTypeType
    {
        [EnumMember(Value = "text")]
        Text
    }
}

namespace Microsoft.Azure.Workflows.Sdk
{
    using Microsoft.Azure.Workflows.Sdk.Connectors.Ventoocasper;

    public partial class WorkflowManagedActions
    {
        public VentoocasperActions Ventoocasper(string connectionId) => new VentoocasperActions(connectionId);
    }

    public partial class WorkflowManagedTriggers
    {
        public VentoocasperTriggers Ventoocasper(string connectionId) => new VentoocasperTriggers(connectionId);
    }
}