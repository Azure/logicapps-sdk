//------------------------------------------------------------
// Copyright (c) Microsoft Corporation.  All rights reserved.
//------------------------------------------------------------

namespace Microsoft.Azure.Workflows.Sdk.Connectors.Lushamcp
{
    using System.Linq.Expressions;
    using Microsoft.Azure.Workflows.Sdk.Expressions;
    using System.Runtime.Serialization;
    using Newtonsoft.Json;
    using Newtonsoft.Json.Linq;

    public class LushamcpActions([ConnectionName] string connectionId)
    {
        [ConnectorOperation(Type = ConnectorType.ApiManagement, ConnectorName = "lushamcp")]
        public IBodyWorkflowAction<JToken, ApiConnectionActionConfiguration> InvokeMcp(Expression<Func<string>> mcpSessionId = null, Expression<Func<QueryRequestInput>> queryRequest = null)
        {
            var __workflow_mcpSessionId = WorkflowExpression.Compile(mcpSessionId, nameof(mcpSessionId), required: false);
            var __workflow_queryRequest = WorkflowExpression.Compile(queryRequest, nameof(queryRequest), required: false);
            return new DeferredBodyAction<JToken, ApiConnectionActionConfiguration>(() =>
            {
                var apiCallPath = "/mcp/copilot";
                var apiCallHttpMethod = "post";
                var callPayload = new ApiConnectionActionInput(apiCallPath, apiCallHttpMethod, connectionId);
                if (__workflow_mcpSessionId != null)
                    callPayload.Headers["Mcp-Session-Id"] = ExpressionConverter.Convert(__workflow_mcpSessionId);
                if (__workflow_queryRequest != null)
                    callPayload.Body = ExpressionConverter.ConvertO(__workflow_queryRequest);
                return new ApiConnectionAction<JToken>(callPayload);
            });
        }

        [ConnectorOperation(Type = ConnectorType.ApiManagement, ConnectorName = "lushamcp")]
        public IBodyWorkflowAction<GetServerMetadataResponse, ApiConnectionActionConfiguration> GetServerMetadata()
        {
            return new DeferredBodyAction<GetServerMetadataResponse, ApiConnectionActionConfiguration>(() =>
            {
                var apiCallPath = "/.well-known/oauth-protected-resource/mcp/copilot";
                var apiCallHttpMethod = "get";
                var callPayload = new ApiConnectionActionInput(apiCallPath, apiCallHttpMethod, connectionId);
                return new ApiConnectionAction<GetServerMetadataResponse>(callPayload);
            });
        }
    }

    public class LushamcpTriggers([ConnectionName] string connectionId)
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

    public class GetServerMetadataResponse
    {
        [JsonProperty("resource_name")]
        public string ResourceName { get; set; }

        [JsonProperty("resource")]
        public string Resource { get; set; }

        [JsonProperty("resource_documentation")]
        public string Documentation { get; set; }

        [JsonProperty("scopes_supported")]
        public string[] Scopes { get; set; }

        [JsonProperty("authorization_servers")]
        public string[] AuthorizationServers { get; set; }
    }
}

namespace Microsoft.Azure.Workflows.Sdk
{
    using Microsoft.Azure.Workflows.Sdk.Connectors.Lushamcp;

    public partial class WorkflowManagedActions
    {
        public LushamcpActions Lushamcp(string connectionId) => new LushamcpActions(connectionId);
    }

    public partial class WorkflowManagedTriggers
    {
        public LushamcpTriggers Lushamcp(string connectionId) => new LushamcpTriggers(connectionId);
    }
}