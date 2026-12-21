//------------------------------------------------------------
// Copyright (c) Microsoft Corporation.  All rights reserved.
//------------------------------------------------------------

namespace Microsoft.Azure.Workflows.Sdk.Connectors.As2
{
    using System.Linq.Expressions;
    using Microsoft.Azure.Workflows.Sdk.Expressions;
    using System.Runtime.Serialization;
    using Newtonsoft.Json;
    using Newtonsoft.Json.Linq;

    public class As2Actions([ConnectionName] string connectionId)
    {
        [ConnectorOperation(Type = ConnectorType.ApiManagement, ConnectorName = "as2")]
        public IBodyWorkflowAction<MicUpdateResponse[], ApiConnectionActionConfiguration> AddOrUpdateMicValues(Expression<Func<AddOrUpdateMicValuesAs2ReplicableMicContent[]>> micContent)
        {
            var __workflow_micContent = WorkflowExpression.Compile(micContent, nameof(micContent), required: true);
            return new DeferredBodyAction<MicUpdateResponse[], ApiConnectionActionConfiguration>(() =>
            {
                var apiCallPath = "/createOrUpdateMicValues";
                var apiCallHttpMethod = "put";
                var callPayload = new ApiConnectionActionInput(apiCallPath, apiCallHttpMethod, connectionId);
                callPayload.Body = ExpressionConverter.ConvertO(__workflow_micContent);
                return new ApiConnectionAction<MicUpdateResponse[]>(callPayload);
            });
        }

        [ConnectorOperation(Type = ConnectorType.ApiManagement, ConnectorName = "as2")]
        public IBodyWorkflowAction<As2AgreementProperties, ApiConnectionActionConfiguration> ResolveAgreement(Expression<Func<string>> as2From, Expression<Func<string>> as2To)
        {
            var __workflow_as2From = WorkflowExpression.Compile(as2From, nameof(as2From), required: true);
            var __workflow_as2To = WorkflowExpression.Compile(as2To, nameof(as2To), required: true);
            return new DeferredBodyAction<As2AgreementProperties, ApiConnectionActionConfiguration>(() =>
            {
                var apiCallPath = "/resolveAgreement";
                var apiCallHttpMethod = "get";
                var callPayload = new ApiConnectionActionInput(apiCallPath, apiCallHttpMethod, connectionId);
                callPayload.Queries["as2From"] = ExpressionConverter.Convert(__workflow_as2From);
                callPayload.Queries["as2To"] = ExpressionConverter.Convert(__workflow_as2To);
                return new ApiConnectionAction<As2AgreementProperties>(callPayload);
            });
        }

        [ConnectorOperation(Type = ConnectorType.ApiManagement, ConnectorName = "as2")]
        public IBodyWorkflowAction<As2DecodeResponse, ApiConnectionActionConfiguration> Decode(Expression<Func<string>> body)
        {
            var __workflow_body = WorkflowExpression.Compile(body, nameof(body), required: true);
            return new DeferredBodyAction<As2DecodeResponse, ApiConnectionActionConfiguration>(() =>
            {
                var apiCallPath = "/decode";
                var apiCallHttpMethod = "post";
                var callPayload = new ApiConnectionActionInput(apiCallPath, apiCallHttpMethod, connectionId);
                callPayload.Body = ExpressionConverter.ConvertO(__workflow_body);
                return new ApiConnectionAction<As2DecodeResponse>(callPayload);
            });
        }

        [ConnectorOperation(Type = ConnectorType.ApiManagement, ConnectorName = "as2")]
        public IBodyWorkflowAction<As2EncodeResponse, ApiConnectionActionConfiguration> Encode(Expression<Func<string>> as2From, Expression<Func<string>> as2To, Expression<Func<string>> body, Expression<Func<string>> fileName = null, Expression<Func<string>> contentType = null)
        {
            var __workflow_as2From = WorkflowExpression.Compile(as2From, nameof(as2From), required: true);
            var __workflow_as2To = WorkflowExpression.Compile(as2To, nameof(as2To), required: true);
            var __workflow_body = WorkflowExpression.Compile(body, nameof(body), required: true);
            var __workflow_fileName = WorkflowExpression.Compile(fileName, nameof(fileName), required: false);
            var __workflow_contentType = WorkflowExpression.Compile(contentType, nameof(contentType), required: false);
            return new DeferredBodyAction<As2EncodeResponse, ApiConnectionActionConfiguration>(() =>
            {
                var apiCallPath = "/encode";
                var apiCallHttpMethod = "post";
                var callPayload = new ApiConnectionActionInput(apiCallPath, apiCallHttpMethod, connectionId);
                callPayload.Queries["as2From"] = ExpressionConverter.Convert(__workflow_as2From);
                callPayload.Queries["as2To"] = ExpressionConverter.Convert(__workflow_as2To);
                if (__workflow_fileName != null)
                    callPayload.Queries["fileName"] = ExpressionConverter.Convert(__workflow_fileName);
                if (__workflow_contentType != null)
                    callPayload.Headers["Content-Type"] = ExpressionConverter.Convert(__workflow_contentType);
                callPayload.Body = ExpressionConverter.ConvertO(__workflow_body);
                return new ApiConnectionAction<As2EncodeResponse>(callPayload);
            });
        }
    }

    public class As2Triggers([ConnectionName] string connectionId)
    {
        [ConnectorOperation(Type = ConnectorType.ApiManagement, ConnectorName = "as2")]
        public IBodyWorkflowTrigger<OnCreatedMicValuesAs2ReplicableMicContentResponse[], ApiConnectionPollingTriggerConfiguration> OnCreatedMicValues(Expression<Func<string>> startSyncTime = null)
        {
            var __workflow_startSyncTime = WorkflowExpression.Compile(startSyncTime, nameof(startSyncTime), required: false);
            return new DeferredBodyTrigger<OnCreatedMicValuesAs2ReplicableMicContentResponse[], ApiConnectionPollingTriggerConfiguration>(() =>
            {
                var apiCallPath = "/triggers/onCreatedMicValues";
                var apiCallHttpMethod = "get";
                var callPayload = new ApiConnectionActionInput(apiCallPath, apiCallHttpMethod, connectionId);
                if (__workflow_startSyncTime != null)
                    callPayload.Queries["startSyncTime"] = ExpressionConverter.Convert(__workflow_startSyncTime);
                return new ApiConnectionPollingTrigger<OnCreatedMicValuesAs2ReplicableMicContentResponse[]>(callPayload);
            });
        }
    }

    public class MicUpdateResponse
    {
        [JsonProperty("MicUpdateStatus")]
        public MicUpdateResponseStatusOfTheCreateOrUpdateMicActionType StatusOfTheCreateOrUpdateMicAction { get; set; }
        public MicContent ExistingMicContent { get; set; }
        public EipErrorResponseBody ErrorDetails { get; set; }
    }

    [Newtonsoft.Json.JsonConverter(typeof(Newtonsoft.Json.Converters.StringEnumConverter))]
    public enum MicUpdateResponseStatusOfTheCreateOrUpdateMicActionType
    {
        MicEntryCreated,
        MicEntryUpdated,
        MicContentNotChanged,
        MicUpdateFailed
    }

    public class MicContent
    {
        public string AgreementName { get; set; }
        public string MicValue { get; set; }
        public string MicHashAlgorithm { get; set; }
        public string ChangedTime { get; set; }
        public string MessageId { get; set; }
        public string As2From { get; set; }
        public string As2To { get; set; }
    }

    public class EipErrorResponseBody
    {
        public EipErrorResponseBodyStatusCodeType StatusCode { get; set; }
        public string ErrorMessage { get; set; }

        [JsonProperty("source")]
        public string Source { get; set; }

        [JsonProperty("errors")]
        public string[] Errors { get; set; }
    }

    [Newtonsoft.Json.JsonConverter(typeof(Newtonsoft.Json.Converters.StringEnumConverter))]
    public enum EipErrorResponseBodyStatusCodeType
    {
        Continue,
        SwitchingProtocols,
        OK,
        Created,
        Accepted,
        NonAuthoritativeInformation,
        NoContent,
        ResetContent,
        PartialContent,
        MultipleChoices,
        Ambiguous,
        MovedPermanently,
        Moved,
        Found,
        Redirect,
        SeeOther,
        RedirectMethod,
        NotModified,
        UseProxy,
        Unused,
        TemporaryRedirect,
        RedirectKeepVerb,
        BadRequest,
        Unauthorized,
        PaymentRequired,
        Forbidden,
        NotFound,
        MethodNotAllowed,
        NotAcceptable,
        ProxyAuthenticationRequired,
        RequestTimeout,
        Conflict,
        Gone,
        LengthRequired,
        PreconditionFailed,
        RequestEntityTooLarge,
        RequestUriTooLong,
        UnsupportedMediaType,
        RequestedRangeNotSatisfiable,
        ExpectationFailed,
        UpgradeRequired,
        InternalServerError,
        NotImplemented,
        BadGateway,
        ServiceUnavailable,
        GatewayTimeout,
        HttpVersionNotSupported
    }

    public class AddOrUpdateMicValuesAs2ReplicableMicContent
    {
        public string AgreementName { get; set; }
        public string MicValue { get; set; }
        public string MicHashAlgorithm { get; set; }
        public string MicChangedTime { get; set; }
        public string MessageId { get; set; }
        public string As2From { get; set; }
        public string As2To { get; set; }
    }

    public class As2AgreementProperties
    {
        public string AgreementName { get; set; }
        public string GuestPartnerName { get; set; }
        public string HostPartnerName { get; set; }
        public string As2To { get; set; }
        public string As2From { get; set; }
    }

    public class As2DecodeResponse
    {
        public As2DecodedMessage AS2Message { get; set; }
        public As2OutgoingMdn OutgoingMdn { get; set; }
    }

    public class As2DecodedMessage
    {
        public string Content { get; set; }
        public string AS2From { get; set; }
        public string AS2To { get; set; }
        public string AgreementName { get; set; }
        public bool IsMdn { get; set; }
        public bool IsFailedMessage { get; set; }
        public string DispositionType { get; set; }
        public bool IsAS2MessageSigned { get; set; }
        public bool IsAS2MessageCompressed { get; set; }
        public bool IsAS2MessageEncrypted { get; set; }
        public bool IsAS2MessageDuplicate { get; set; }
        public string AS2MessageId { get; set; }
        public string InboundHttpHeaders { get; set; }
        public string FileName { get; set; }
        public string ContentType { get; set; }
        public As2DecodedMessageMicVerificationType MicVerification { get; set; }
        public bool IsNrrEnabled { get; set; }
        public As2DecodedMessageMdnStatusCodeType MdnStatusCode { get; set; }
        public As2DecodedMessageMdnExpectedType MdnExpected { get; set; }
        public string ReceiverPartnerName { get; set; }
        public string SenderPartnerName { get; set; }
        public string OriginalMessageId { get; set; }
    }

    [Newtonsoft.Json.JsonConverter(typeof(Newtonsoft.Json.Converters.StringEnumConverter))]
    public enum As2DecodedMessageMicVerificationType
    {
        NotApplicable,
        Succeeded,
        Failed
    }

    [Newtonsoft.Json.JsonConverter(typeof(Newtonsoft.Json.Converters.StringEnumConverter))]
    public enum As2DecodedMessageMdnStatusCodeType
    {
        NotApplicable,
        Accepted,
        Rejected,
        AcceptedWithErrors
    }

    [Newtonsoft.Json.JsonConverter(typeof(Newtonsoft.Json.Converters.StringEnumConverter))]
    public enum As2DecodedMessageMdnExpectedType
    {
        NotApplicable,
        Expected,
        NotExpected
    }

    public class As2OutgoingMdn
    {
        public string Content { get; set; }
        public JToken OutboundHeaders { get; set; }
        public As2OutgoingMdnMdnTypeType MdnType { get; set; }
        public string ReceiptDeliveryOption { get; set; }
        public As2OutgoingMdnMicVerificationType MicVerification { get; set; }
        public bool IsNrrEnabled { get; set; }
        public As2OutgoingMdnMdnStatusCodeType MdnStatusCode { get; set; }
        public string OriginalMessageId { get; set; }
        public string Error { get; set; }
    }

    [Newtonsoft.Json.JsonConverter(typeof(Newtonsoft.Json.Converters.StringEnumConverter))]
    public enum As2OutgoingMdnMdnTypeType
    {
        NotConfigured,
        Sync,
        Async
    }

    [Newtonsoft.Json.JsonConverter(typeof(Newtonsoft.Json.Converters.StringEnumConverter))]
    public enum As2OutgoingMdnMicVerificationType
    {
        NotApplicable,
        Succeeded,
        Failed
    }

    [Newtonsoft.Json.JsonConverter(typeof(Newtonsoft.Json.Converters.StringEnumConverter))]
    public enum As2OutgoingMdnMdnStatusCodeType
    {
        NotApplicable,
        Accepted,
        Rejected,
        AcceptedWithErrors
    }

    public class As2EncodeResponse
    {
        public As2EncodedMessage AS2Message { get; set; }
    }

    public class As2EncodedMessage
    {
        public string Content { get; set; }
        public string AS2From { get; set; }
        public string AS2To { get; set; }
        public string AgreementName { get; set; }
        public string AS2MessageId { get; set; }
        public string ReceiverPartnerName { get; set; }
        public string SenderPartnerName { get; set; }
        public string Error { get; set; }
        public As2EncodedMessageMdnExpectedType MdnExpected { get; set; }
        public As2EncodedMessageMdnTypeExpectedType MdnTypeExpected { get; set; }
        public bool IsNrrEnabled { get; set; }
        public JToken OutboundHeaders { get; set; }
    }

    [Newtonsoft.Json.JsonConverter(typeof(Newtonsoft.Json.Converters.StringEnumConverter))]
    public enum As2EncodedMessageMdnExpectedType
    {
        NotApplicable,
        Expected,
        NotExpected
    }

    [Newtonsoft.Json.JsonConverter(typeof(Newtonsoft.Json.Converters.StringEnumConverter))]
    public enum As2EncodedMessageMdnTypeExpectedType
    {
        NotConfigured,
        Sync,
        Async
    }

    public class OnCreatedMicValuesAs2ReplicableMicContentResponse
    {
        public string AgreementName { get; set; }
        public string MicValue { get; set; }
        public string MicHashAlgorithm { get; set; }
        public string MicChangedTime { get; set; }
        public string MessageId { get; set; }
        public string As2From { get; set; }
        public string As2To { get; set; }
    }
}

namespace Microsoft.Azure.Workflows.Sdk
{
    using Microsoft.Azure.Workflows.Sdk.Connectors.As2;

    public partial class WorkflowManagedActions
    {
        public As2Actions As2(string connectionId) => new As2Actions(connectionId);
    }

    public partial class WorkflowManagedTriggers
    {
        public As2Triggers As2(string connectionId) => new As2Triggers(connectionId);
    }
}