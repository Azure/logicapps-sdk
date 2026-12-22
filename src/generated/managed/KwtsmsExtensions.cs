//------------------------------------------------------------
// Copyright (c) Microsoft Corporation.  All rights reserved.
//------------------------------------------------------------

namespace Microsoft.Azure.Workflows.Sdk.Connectors.Kwtsms
{
    using System.Linq.Expressions;
    using Microsoft.Azure.Workflows.Sdk.Expressions;
    using System.Runtime.Serialization;
    using Newtonsoft.Json;
    using Newtonsoft.Json.Linq;

    public class KwtsmsActions([ConnectionName] string connectionId)
    {
        [ConnectorOperation(Type = ConnectorType.ApiManagement, ConnectorName = "kwtsms")]
        public IBodyWorkflowAction<CheckBalanceResponse, ApiConnectionActionConfiguration> CheckBalance()
        {
            return new DeferredBodyAction<CheckBalanceResponse, ApiConnectionActionConfiguration>(() =>
            {
                var apiCallPath = "/balance/";
                var apiCallHttpMethod = "post";
                var callPayload = new ApiConnectionActionInput(apiCallPath, apiCallHttpMethod, connectionId);
                return new ApiConnectionAction<CheckBalanceResponse>(callPayload);
            });
        }

        [ConnectorOperation(Type = ConnectorType.ApiManagement, ConnectorName = "kwtsms")]
        public IBodyWorkflowAction<ListSenderIdsResponse, ApiConnectionActionConfiguration> ListSenderIds()
        {
            return new DeferredBodyAction<ListSenderIdsResponse, ApiConnectionActionConfiguration>(() =>
            {
                var apiCallPath = "/senderid/";
                var apiCallHttpMethod = "post";
                var callPayload = new ApiConnectionActionInput(apiCallPath, apiCallHttpMethod, connectionId);
                return new ApiConnectionAction<ListSenderIdsResponse>(callPayload);
            });
        }

        [ConnectorOperation(Type = ConnectorType.ApiManagement, ConnectorName = "kwtsms")]
        public IBodyWorkflowAction<CheckCoverageResponse, ApiConnectionActionConfiguration> CheckCoverage()
        {
            return new DeferredBodyAction<CheckCoverageResponse, ApiConnectionActionConfiguration>(() =>
            {
                var apiCallPath = "/coverage/";
                var apiCallHttpMethod = "post";
                var callPayload = new ApiConnectionActionInput(apiCallPath, apiCallHttpMethod, connectionId);
                return new ApiConnectionAction<CheckCoverageResponse>(callPayload);
            });
        }

        [ConnectorOperation(Type = ConnectorType.ApiManagement, ConnectorName = "kwtsms")]
        public IBodyWorkflowAction<ValidateNumbersResponse, ApiConnectionActionConfiguration> ValidateNumbers(Expression<Func<ValidateNumbersBodyInput>> body)
        {
            var __workflow_body = WorkflowExpression.Compile(body, nameof(body), required: true);
            return new DeferredBodyAction<ValidateNumbersResponse, ApiConnectionActionConfiguration>(() =>
            {
                var apiCallPath = "/validate/";
                var apiCallHttpMethod = "post";
                var callPayload = new ApiConnectionActionInput(apiCallPath, apiCallHttpMethod, connectionId);
                callPayload.Body = ExpressionConverter.ConvertO(__workflow_body);
                return new ApiConnectionAction<ValidateNumbersResponse>(callPayload);
            });
        }

        [ConnectorOperation(Type = ConnectorType.ApiManagement, ConnectorName = "kwtsms")]
        public IBodyWorkflowAction<SendSmsResponse, ApiConnectionActionConfiguration> SendSms(Expression<Func<SendSmsBodyInput>> body)
        {
            var __workflow_body = WorkflowExpression.Compile(body, nameof(body), required: true);
            return new DeferredBodyAction<SendSmsResponse, ApiConnectionActionConfiguration>(() =>
            {
                var apiCallPath = "/send/";
                var apiCallHttpMethod = "post";
                var callPayload = new ApiConnectionActionInput(apiCallPath, apiCallHttpMethod, connectionId);
                callPayload.Body = ExpressionConverter.ConvertO(__workflow_body);
                return new ApiConnectionAction<SendSmsResponse>(callPayload);
            });
        }
    }

    public class KwtsmsTriggers([ConnectionName] string connectionId)
    {
    }

    public class CheckBalanceResponse
    {
        [JsonProperty("result")]
        public string Result { get; set; }

        [JsonProperty("available")]
        public double Available { get; set; }

        [JsonProperty("purchased")]
        public double Purchased { get; set; }

        [JsonProperty("code")]
        public string Code { get; set; }

        [JsonProperty("description")]
        public string Description { get; set; }
    }

    public class ListSenderIdsResponse
    {
        [JsonProperty("result")]
        public string Result { get; set; }

        [JsonProperty("senderid")]
        public string[] Senderid { get; set; }

        [JsonProperty("code")]
        public string Code { get; set; }

        [JsonProperty("description")]
        public string Description { get; set; }
    }

    public class CheckCoverageResponse
    {
        [JsonProperty("result")]
        public string Result { get; set; }

        [JsonProperty("prefixes")]
        public string[] Prefixes { get; set; }

        [JsonProperty("code")]
        public string Code { get; set; }

        [JsonProperty("description")]
        public string Description { get; set; }
    }

    public class ValidateNumbersResponse
    {
        [JsonProperty("result")]
        public string Result { get; set; }

        [JsonProperty("mobile")]
        public ValidateNumbersResponseMobileType Mobile { get; set; }

        [JsonProperty("code")]
        public string Code { get; set; }

        [JsonProperty("description")]
        public string Description { get; set; }
    }

    public class ValidateNumbersResponseMobileType
    {
        public string[] OK { get; set; }
        public string[] ER { get; set; }
        public string[] NR { get; set; }
    }

    public class ValidateNumbersBodyInput
    {
        public ValidateNumbersBodyInput(string mobile)
        {
            this.Mobile = mobile;
        }

        [JsonProperty("mobile", DefaultValueHandling = DefaultValueHandling.Include)]
        public string Mobile { get; set; }
    }

    public class SendSmsResponse
    {
        [JsonProperty("result")]
        public string Result { get; set; }

        [JsonProperty("msg-id")]
        public string MsgId { get; set; }

        [JsonProperty("numbers")]
        public int Numbers { get; set; }

        [JsonProperty("points-charged")]
        public int PointsCharged { get; set; }

        [JsonProperty("balance-after")]
        public double BalanceAfter { get; set; }

        [JsonProperty("unix-timestamp")]
        public int UnixTimestamp { get; set; }

        [JsonProperty("code")]
        public string Code { get; set; }

        [JsonProperty("description")]
        public string Description { get; set; }
    }

    public class SendSmsBodyInput
    {
        public SendSmsBodyInput(string sender, string mobile, string message)
        {
            this.Sender = sender;
            this.Mobile = mobile;
            this.Message = message;
        }

        [JsonProperty("sender", DefaultValueHandling = DefaultValueHandling.Include)]
        public string Sender { get; set; }

        [JsonProperty("mobile", DefaultValueHandling = DefaultValueHandling.Include)]
        public string Mobile { get; set; }

        [JsonProperty("message", DefaultValueHandling = DefaultValueHandling.Include)]
        public string Message { get; set; }

        [JsonProperty("test", DefaultValueHandling = DefaultValueHandling.Include)]
        public BodyInputTestType? Test { get; set; } = global::Microsoft.Azure.Workflows.Sdk.Connectors.Kwtsms.BodyInputTestType._0;
    }

    public enum BodyInputTestType
    {
        _0 = 0,
        _1 = 1
    }
}

namespace Microsoft.Azure.Workflows.Sdk
{
    using Microsoft.Azure.Workflows.Sdk.Connectors.Kwtsms;

    public partial class WorkflowManagedActions
    {
        public KwtsmsActions Kwtsms(string connectionId) => new KwtsmsActions(connectionId);
    }

    public partial class WorkflowManagedTriggers
    {
        public KwtsmsTriggers Kwtsms(string connectionId) => new KwtsmsTriggers(connectionId);
    }
}