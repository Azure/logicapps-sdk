//------------------------------------------------------------
// Copyright (c) Microsoft Corporation.  All rights reserved.
//------------------------------------------------------------

namespace Microsoft.Azure.Workflows.Sdk.Connectors.Slack
{
    using System.Linq.Expressions;
    using Microsoft.Azure.Workflows.Sdk.Expressions;
    using System.Runtime.Serialization;
    using Newtonsoft.Json;
    using Newtonsoft.Json.Linq;

    public class SlackActions([ConnectionName] string connectionId)
    {
        [ConnectorOperation(Type = ConnectorType.ApiManagement, ConnectorName = "slack")]
        public IBodyWorkflowAction<SetDndResponse, ApiConnectionActionConfiguration> SetDnd(Expression<Func<string>> numMinutes = null)
        {
            var __workflow_numMinutes = WorkflowExpression.Compile(numMinutes, nameof(numMinutes), required: false);
            return new DeferredBodyAction<SetDndResponse, ApiConnectionActionConfiguration>(() =>
            {
                var apiCallPath = "/dnd.setSnooze";
                var apiCallHttpMethod = "get";
                var callPayload = new ApiConnectionActionInput(apiCallPath, apiCallHttpMethod, connectionId);
                if (__workflow_numMinutes != null)
                    callPayload.Queries["num_minutes"] = ExpressionConverter.Convert(__workflow_numMinutes);
                return new ApiConnectionAction<SetDndResponse>(callPayload);
            });
        }

        [ConnectorOperation(Type = ConnectorType.ApiManagement, ConnectorName = "slack")]
        public IBodyWorkflowAction<ListMessagesResponse, ApiConnectionActionConfiguration> ListConversationMessages(Expression<Func<string>> channel, Expression<Func<int>> limit = null, Expression<Func<string>> oldest = null, Expression<Func<string>> latest = null, Expression<Func<bool>> inclusive = null, Expression<Func<bool>> includeAllMetadata = null)
        {
            var __workflow_channel = WorkflowExpression.Compile(channel, nameof(channel), required: true);
            var __workflow_limit = WorkflowExpression.Compile(limit, nameof(limit), required: false);
            var __workflow_oldest = WorkflowExpression.Compile(oldest, nameof(oldest), required: false);
            var __workflow_latest = WorkflowExpression.Compile(latest, nameof(latest), required: false);
            var __workflow_inclusive = WorkflowExpression.Compile(inclusive, nameof(inclusive), required: false);
            var __workflow_includeAllMetadata = WorkflowExpression.Compile(includeAllMetadata, nameof(includeAllMetadata), required: false);
            return new DeferredBodyAction<ListMessagesResponse, ApiConnectionActionConfiguration>(() =>
            {
                var apiCallPath = "/conversations.history";
                var apiCallHttpMethod = "get";
                var callPayload = new ApiConnectionActionInput(apiCallPath, apiCallHttpMethod, connectionId);
                callPayload.Queries["channel"] = ExpressionConverter.Convert(__workflow_channel);
                callPayload.Queries["limit"] = Convert.ToString(100);
                if (__workflow_limit != null)
                    callPayload.Queries["limit"] = ExpressionConverter.Convert(__workflow_limit);
                if (__workflow_oldest != null)
                    callPayload.Queries["oldest"] = ExpressionConverter.Convert(__workflow_oldest);
                if (__workflow_latest != null)
                    callPayload.Queries["latest"] = ExpressionConverter.Convert(__workflow_latest);
                if (__workflow_inclusive != null)
                    callPayload.Queries["inclusive"] = ExpressionConverter.Convert(__workflow_inclusive);
                if (__workflow_includeAllMetadata != null)
                    callPayload.Queries["include_all_metadata"] = ExpressionConverter.Convert(__workflow_includeAllMetadata);
                return new ApiConnectionAction<ListMessagesResponse>(callPayload);
            });
        }

        [ConnectorOperation(Type = ConnectorType.ApiManagement, ConnectorName = "slack")]
        public IBodyWorkflowAction<ListMessagesResponse, ApiConnectionActionConfiguration> ListMessageReplies(Expression<Func<string>> channel, Expression<Func<string>> ts, Expression<Func<int>> limit = null, Expression<Func<string>> oldest = null, Expression<Func<string>> latest = null, Expression<Func<bool>> inclusive = null)
        {
            var __workflow_channel = WorkflowExpression.Compile(channel, nameof(channel), required: true);
            var __workflow_ts = WorkflowExpression.Compile(ts, nameof(ts), required: true);
            var __workflow_limit = WorkflowExpression.Compile(limit, nameof(limit), required: false);
            var __workflow_oldest = WorkflowExpression.Compile(oldest, nameof(oldest), required: false);
            var __workflow_latest = WorkflowExpression.Compile(latest, nameof(latest), required: false);
            var __workflow_inclusive = WorkflowExpression.Compile(inclusive, nameof(inclusive), required: false);
            return new DeferredBodyAction<ListMessagesResponse, ApiConnectionActionConfiguration>(() =>
            {
                var apiCallPath = "/conversations.replies";
                var apiCallHttpMethod = "get";
                var callPayload = new ApiConnectionActionInput(apiCallPath, apiCallHttpMethod, connectionId);
                callPayload.Queries["channel"] = ExpressionConverter.Convert(__workflow_channel);
                callPayload.Queries["ts"] = ExpressionConverter.Convert(__workflow_ts);
                callPayload.Queries["limit"] = Convert.ToString(100);
                if (__workflow_limit != null)
                    callPayload.Queries["limit"] = ExpressionConverter.Convert(__workflow_limit);
                if (__workflow_oldest != null)
                    callPayload.Queries["oldest"] = ExpressionConverter.Convert(__workflow_oldest);
                if (__workflow_latest != null)
                    callPayload.Queries["latest"] = ExpressionConverter.Convert(__workflow_latest);
                if (__workflow_inclusive != null)
                    callPayload.Queries["inclusive"] = ExpressionConverter.Convert(__workflow_inclusive);
                return new ApiConnectionAction<ListMessagesResponse>(callPayload);
            });
        }

        [ConnectorOperation(Type = ConnectorType.ApiManagement, ConnectorName = "slack")]
        public IBodyWorkflowAction<GetUserProfileResponse, ApiConnectionActionConfiguration> GetUserProfile(Expression<Func<string>> user)
        {
            var __workflow_user = WorkflowExpression.Compile(user, nameof(user), required: true);
            return new DeferredBodyAction<GetUserProfileResponse, ApiConnectionActionConfiguration>(() =>
            {
                var apiCallPath = "/users.info";
                var apiCallHttpMethod = "get";
                var callPayload = new ApiConnectionActionInput(apiCallPath, apiCallHttpMethod, connectionId);
                callPayload.Queries["user"] = ExpressionConverter.Convert(__workflow_user);
                return new ApiConnectionAction<GetUserProfileResponse>(callPayload);
            });
        }

        [ConnectorOperation(Type = ConnectorType.ApiManagement, ConnectorName = "slack")]
        public IBodyWorkflowAction<CreateChannelResponse, ApiConnectionActionConfiguration> CreateChannel(Expression<Func<string>> name = null, Expression<Func<bool>> isPrivate = null)
        {
            var __workflow_name = WorkflowExpression.Compile(name, nameof(name), required: false);
            var __workflow_isPrivate = WorkflowExpression.Compile(isPrivate, nameof(isPrivate), required: false);
            return new DeferredBodyAction<CreateChannelResponse, ApiConnectionActionConfiguration>(() =>
            {
                var apiCallPath = "/conversations.create";
                var apiCallHttpMethod = "post";
                var callPayload = new ApiConnectionActionInput(apiCallPath, apiCallHttpMethod, connectionId);
                if (__workflow_name != null)
                    callPayload.Queries["name"] = ExpressionConverter.Convert(__workflow_name);
                if (__workflow_isPrivate != null)
                    callPayload.Queries["is_private"] = ExpressionConverter.Convert(__workflow_isPrivate);
                return new ApiConnectionAction<CreateChannelResponse>(callPayload);
            });
        }

        [ConnectorOperation(Type = ConnectorType.ApiManagement, ConnectorName = "slack")]
        public IBodyWorkflowAction<JoinChannelResponseV2, ApiConnectionActionConfiguration> JoinChannel(Expression<Func<string>> channel = null)
        {
            var __workflow_channel = WorkflowExpression.Compile(channel, nameof(channel), required: false);
            return new DeferredBodyAction<JoinChannelResponseV2, ApiConnectionActionConfiguration>(() =>
            {
                var apiCallPath = "/conversations.join";
                var apiCallHttpMethod = "post";
                var callPayload = new ApiConnectionActionInput(apiCallPath, apiCallHttpMethod, connectionId);
                if (__workflow_channel != null)
                    callPayload.Queries["channel"] = ExpressionConverter.Convert(__workflow_channel);
                return new ApiConnectionAction<JoinChannelResponseV2>(callPayload);
            });
        }

        [ConnectorOperation(Type = ConnectorType.ApiManagement, ConnectorName = "slack")]
        public IBodyWorkflowAction<ListChannelsResponseV3, ApiConnectionActionConfiguration> ListChannels()
        {
            return new DeferredBodyAction<ListChannelsResponseV3, ApiConnectionActionConfiguration>(() =>
            {
                var apiCallPath = "/v3/conversations.list";
                var apiCallHttpMethod = "get";
                var callPayload = new ApiConnectionActionInput(apiCallPath, apiCallHttpMethod, connectionId);
                return new ApiConnectionAction<ListChannelsResponseV3>(callPayload);
            });
        }

        [ConnectorOperation(Type = ConnectorType.ApiManagement, ConnectorName = "slack")]
        public IBodyWorkflowAction<PostMessageResponse, ApiConnectionActionConfiguration> PostMessage(Expression<Func<MessageInput>> message)
        {
            var __workflow_message = WorkflowExpression.Compile(message, nameof(message), required: true);
            return new DeferredBodyAction<PostMessageResponse, ApiConnectionActionConfiguration>(() =>
            {
                var apiCallPath = "/v2/chat.postMessage";
                var apiCallHttpMethod = "post";
                var callPayload = new ApiConnectionActionInput(apiCallPath, apiCallHttpMethod, connectionId);
                callPayload.Body = ExpressionConverter.ConvertO(__workflow_message);
                return new ApiConnectionAction<PostMessageResponse>(callPayload);
            });
        }
    }

    public class SlackTriggers([ConnectionName] string connectionId)
    {
        [ConnectorOperation(Type = ConnectorType.ApiManagement, ConnectorName = "slack")]
        public IBodyWorkflowTrigger<OnNewFileResponseItem[], ApiConnectionPollingTriggerConfiguration> OnNewFile(Expression<Func<string>> channel)
        {
            var __workflow_channel = WorkflowExpression.Compile(channel, nameof(channel), required: true);
            return new DeferredBodyTrigger<OnNewFileResponseItem[], ApiConnectionPollingTriggerConfiguration>(() =>
            {
                var apiCallPath = "/trigger/files.list";
                var apiCallHttpMethod = "get";
                var callPayload = new ApiConnectionActionInput(apiCallPath, apiCallHttpMethod, connectionId);
                callPayload.Queries["channel"] = ExpressionConverter.Convert(__workflow_channel);
                return new ApiConnectionPollingTrigger<OnNewFileResponseItem[]>(callPayload);
            });
        }
    }

    public class SetDndResponse
    {
        [JsonProperty("snooze_enabled")]
        public bool SnoozeEnabled { get; set; }
    }

    public class ListMessagesResponse
    {
        [JsonProperty("value")]
        public SlackMessage[] Value { get; set; }

        [JsonProperty("@odata.nextLink")]
        public string NextLink { get; set; }
    }

    public class SlackMessage
    {
        [JsonProperty("ts")]
        public string MessageId { get; set; }

        [JsonProperty("user")]
        public string AuthorId { get; set; }

        [JsonProperty("text")]
        public string MessageText { get; set; }

        [JsonProperty("type")]
        public string MessageType { get; set; }

        [JsonProperty("thread_ts")]
        public string ThreadId { get; set; }

        [JsonProperty("reply_count")]
        public int ReplyCount { get; set; }
    }

    public class GetUserProfileResponse
    {
        [JsonProperty("ok")]
        public bool Ok { get; set; }

        [JsonProperty("user")]
        public SlackUser User { get; set; }

        [JsonProperty("error")]
        public string Error { get; set; }
    }

    public class SlackUser
    {
        [JsonProperty("id")]
        public string Id { get; set; }

        [JsonProperty("name")]
        public string UserName { get; set; }

        [JsonProperty("real_name")]
        public string RealName { get; set; }

        [JsonProperty("is_bot")]
        public bool IsBot { get; set; }

        [JsonProperty("deleted")]
        public bool IsDeactivated { get; set; }

        [JsonProperty("tz")]
        public string TimeZone { get; set; }

        [JsonProperty("profile")]
        public SlackUserProfile Profile { get; set; }
    }

    public class SlackUserProfile
    {
        [JsonProperty("display_name")]
        public string DisplayName { get; set; }

        [JsonProperty("real_name")]
        public string RealName { get; set; }

        [JsonProperty("email")]
        public string Email { get; set; }

        [JsonProperty("image_72")]
        public string AvatarUrl { get; set; }
    }

    public class CreateChannelResponse
    {
        [JsonProperty("channel")]
        public Channel Channel { get; set; }
    }

    public class Channel
    {
        [JsonProperty("id")]
        public string Id { get; set; }

        [JsonProperty("name")]
        public string Name { get; set; }

        [JsonProperty("is_channel")]
        public bool IsPublicChannel { get; set; }

        [JsonProperty("is_group")]
        public bool IsPrivateChannel { get; set; }

        [JsonProperty("is_im")]
        public bool IsDirectMessage { get; set; }

        [JsonProperty("is_mpim")]
        public bool IsGroupDirectMessage { get; set; }

        [JsonProperty("is_private")]
        public bool IsPrivate { get; set; }

        [JsonProperty("is_archived")]
        public bool IsArchived { get; set; }

        [JsonProperty("is_member")]
        public bool IsMember { get; set; }

        [JsonProperty("user")]
        public string UserId { get; set; }

        [JsonProperty("num_members")]
        public int MemberCount { get; set; }
    }

    public class JoinChannelResponseV2
    {
        [JsonProperty("channel")]
        public Channel Channel { get; set; }

        [JsonProperty("warning")]
        public string Warning { get; set; }
    }

    public class ListChannelsResponseV3
    {
        [JsonProperty("value")]
        public Channel[] Value { get; set; }

        [JsonProperty("@odata.nextLink")]
        public string NextLink { get; set; }
    }

    public class PostMessageResponse
    {
        [JsonProperty("ok")]
        public bool Ok { get; set; }

        [JsonProperty("channel")]
        public string Channel { get; set; }

        [JsonProperty("ts")]
        public string Ts { get; set; }

        [JsonProperty("message")]
        public PostMessageResponseMessageType Message { get; set; }

        [JsonProperty("error")]
        public string Error { get; set; }
    }

    public class PostMessageResponseMessageType
    {
        [JsonProperty("type")]
        public string Type { get; set; }

        [JsonProperty("text")]
        public string Text { get; set; }

        [JsonProperty("ts")]
        public string Ts { get; set; }
    }

    public class MessageInput
    {
        public MessageInput(string channelName, string messageText)
        {
            this.ChannelName = channelName;
            this.MessageText = messageText;
        }

        [JsonProperty("channel", DefaultValueHandling = DefaultValueHandling.Include)]
        public string ChannelName { get; set; }

        [JsonProperty("text", DefaultValueHandling = DefaultValueHandling.Include)]
        public string MessageText { get; set; }

        [JsonProperty("thread_ts")]
        public string ParentMessageTimestamp { get; set; }

        [JsonProperty("reply_broadcast")]
        public bool? BroadcastToChannel { get; set; }

        [JsonProperty("username")]
        public string BotName { get; set; }

        [JsonProperty("as_user")]
        public bool? PostAsUser { get; set; }

        [JsonProperty("parse")]
        public MessageInputParseModeType? ParseMode { get; set; }

        [JsonProperty("mrkdwn")]
        public bool? SlackMarkupParsing { get; set; }

        [JsonProperty("link_names")]
        public int? LinkNames { get; set; }

        [JsonProperty("unfurl_links")]
        public bool? UnfurlLinks { get; set; }

        [JsonProperty("unfurl_media")]
        public bool? UnfurlMedia { get; set; }

        [JsonProperty("icon_url")]
        public string IconUrl { get; set; }

        [JsonProperty("icon_emoji")]
        public string IconEmoji { get; set; }
    }

    [Newtonsoft.Json.JsonConverter(typeof(Newtonsoft.Json.Converters.StringEnumConverter))]
    public enum MessageInputParseModeType
    {
        [EnumMember(Value = "full")]
        Full,
        [EnumMember(Value = "none")]
        None
    }

    public class OnNewFileResponseItem
    {
        [JsonProperty("id")]
        public string Id { get; set; }

        [JsonProperty("created")]
        public int Created { get; set; }

        [JsonProperty("name")]
        public string Name { get; set; }

        [JsonProperty("title")]
        public string Title { get; set; }
    }
}

namespace Microsoft.Azure.Workflows.Sdk
{
    using Microsoft.Azure.Workflows.Sdk.Connectors.Slack;

    public partial class WorkflowManagedActions
    {
        public SlackActions Slack(string connectionId) => new SlackActions(connectionId);
    }

    public partial class WorkflowManagedTriggers
    {
        public SlackTriggers Slack(string connectionId) => new SlackTriggers(connectionId);
    }
}