//------------------------------------------------------------
// Copyright (c) Microsoft Corporation.  All rights reserved.
//------------------------------------------------------------

namespace Microsoft.Azure.Workflows.Sdk.Connectors.Jetnet
{
    using System.Linq.Expressions;
    using Microsoft.Azure.Workflows.Sdk.Expressions;
    using System.Runtime.Serialization;
    using Newtonsoft.Json;
    using Newtonsoft.Json.Linq;

    public class JetnetActions([ConnectionName] string connectionId)
    {
        [ConnectorOperation(Type = ConnectorType.ApiManagement, ConnectorName = "jetnet")]
        public IBodyWorkflowAction<JToken, ApiConnectionActionConfiguration> InvokeMcp(Expression<Func<string>> mcpSessionId = null, Expression<Func<QueryRequestInput>> queryRequest = null)
        {
            var __workflow_mcpSessionId = WorkflowExpression.Compile(mcpSessionId, nameof(mcpSessionId), required: false);
            var __workflow_queryRequest = WorkflowExpression.Compile(queryRequest, nameof(queryRequest), required: false);
            return new DeferredBodyAction<JToken, ApiConnectionActionConfiguration>(() =>
            {
                var apiCallPath = "/mcp";
                var apiCallHttpMethod = "post";
                var callPayload = new ApiConnectionActionInput(apiCallPath, apiCallHttpMethod, connectionId);
                if (__workflow_mcpSessionId != null)
                    callPayload.Headers["Mcp-Session-Id"] = ExpressionConverter.Convert(__workflow_mcpSessionId);
                if (__workflow_queryRequest != null)
                    callPayload.Body = ExpressionConverter.ConvertO(__workflow_queryRequest);
                return new ApiConnectionAction<JToken>(callPayload);
            });
        }

        [ConnectorOperation(Type = ConnectorType.ApiManagement, ConnectorName = "jetnet")]
        public IBodyWorkflowAction<GetServerInfoResponse, ApiConnectionActionConfiguration> GetServerInfo()
        {
            return new DeferredBodyAction<GetServerInfoResponse, ApiConnectionActionConfiguration>(() =>
            {
                var apiCallPath = "/.well-known/oauth-protected-resource/mcp";
                var apiCallHttpMethod = "get";
                var callPayload = new ApiConnectionActionInput(apiCallPath, apiCallHttpMethod, connectionId);
                return new ApiConnectionAction<GetServerInfoResponse>(callPayload);
            });
        }
    }

    public class JetnetTriggers([ConnectionName] string connectionId)
    {
    }

    public class QueryRequestInput
    {
        [JsonProperty("jsonrpc")]
        public string Jsonrpc { get; set; }

        [JsonProperty("id")]
        public string Id { get; set; }

        [JsonProperty("method")]
        public string Method { get; set; }

        [JsonProperty("params")]
        public JToken Params { get; set; }

        [JsonProperty("result")]
        public JToken Result { get; set; }

        [JsonProperty("error")]
        public JToken Error { get; set; }
    }

    public class GetServerInfoResponse
    {
        [JsonProperty("resource")]
        public string ServerAddress { get; set; }

        [JsonProperty("authorization_servers")]
        public string[] SignInServers { get; set; }

        [JsonProperty("mcp_protocol_version")]
        public string ProtocolVersion { get; set; }

        [JsonProperty("resource_type")]
        public string ResourceType { get; set; }

        [JsonProperty("bearer_methods_supported")]
        public string[] TokenMethods { get; set; }

        [JsonProperty("scopes_supported")]
        public string[] Scopes { get; set; }
    }
}

namespace Microsoft.Azure.Workflows.Sdk
{
    using Microsoft.Azure.Workflows.Sdk.Connectors.Jetnet;

    public partial class WorkflowManagedActions
    {
        public JetnetActions Jetnet(string connectionId) => new JetnetActions(connectionId);
    }

    public partial class WorkflowManagedTriggers
    {
        public JetnetTriggers Jetnet(string connectionId) => new JetnetTriggers(connectionId);
    }
}