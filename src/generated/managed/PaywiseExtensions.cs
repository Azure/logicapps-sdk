//------------------------------------------------------------
// Copyright (c) Microsoft Corporation.  All rights reserved.
//------------------------------------------------------------

namespace Microsoft.Azure.Workflows.Sdk.Connectors.Paywise
{
    using System.Linq.Expressions;
    using Microsoft.Azure.Workflows.Sdk.Expressions;
    using System.Runtime.Serialization;
    using Newtonsoft.Json;
    using Newtonsoft.Json.Linq;

    public class PaywiseActions([ConnectionName] string connectionId)
    {
        [ConnectorOperation(Type = ConnectorType.ApiManagement, ConnectorName = "paywise")]
        public IBodyWorkflowAction<JToken, ApiConnectionActionConfiguration> SendHttpRequest(Expression<Func<MethodInput>> method, Expression<Func<string>> path, Expression<Func<object>> body = null)
        {
            var __workflow_method = WorkflowExpression.Compile(method, nameof(method), required: true);
            var __workflow_path = WorkflowExpression.Compile(path, nameof(path), required: true);
            var __workflow_body = WorkflowExpression.Compile(body, nameof(body), required: false);
            return new DeferredBodyAction<JToken, ApiConnectionActionConfiguration>(() =>
            {
                var apiCallPath = ExpressionConverter.Convert(WorkflowExpression.GeneratedPath("/raw/{0}", __workflow_path.WithUrlEncoding(1)));
                var apiCallHttpMethod = "post";
                var callPayload = new ApiConnectionActionInput(apiCallPath, apiCallHttpMethod, connectionId);
                callPayload.Queries["method"] = ExpressionConverter.Convert(__workflow_method);
                if (__workflow_body != null)
                    callPayload.Body = ExpressionConverter.ConvertO(__workflow_body);
                return new ApiConnectionAction<JToken>(callPayload);
            });
        }
    }

    public class PaywiseTriggers([ConnectionName] string connectionId)
    {
    }

    [Newtonsoft.Json.JsonConverter(typeof(Newtonsoft.Json.Converters.StringEnumConverter))]
    public enum MethodInput
    {
        [EnumMember(Value = "GET")]
        Get,
        [EnumMember(Value = "POST")]
        Post,
        [EnumMember(Value = "PATCH")]
        Patch,
        [EnumMember(Value = "DELETE")]
        Delete
    }
}

namespace Microsoft.Azure.Workflows.Sdk
{
    using Microsoft.Azure.Workflows.Sdk.Connectors.Paywise;

    public partial class WorkflowManagedActions
    {
        public PaywiseActions Paywise(string connectionId) => new PaywiseActions(connectionId);
    }

    public partial class WorkflowManagedTriggers
    {
        public PaywiseTriggers Paywise(string connectionId) => new PaywiseTriggers(connectionId);
    }
}