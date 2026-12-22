//------------------------------------------------------------
// Copyright (c) Microsoft Corporation.  All rights reserved.
//------------------------------------------------------------

namespace Microsoft.Azure.Workflows.Sdk.Connectors.X12
{
    using System.Linq.Expressions;
    using Microsoft.Azure.Workflows.Sdk.Expressions;
    using System.Runtime.Serialization;
    using Newtonsoft.Json;
    using Newtonsoft.Json.Linq;

    public class X12Actions([ConnectionName] string connectionId)
    {
        [ConnectorOperation(Type = ConnectorType.ApiManagement, ConnectorName = "x12")]
        public IBodyWorkflowAction<UpdateControlNumberResult[], ApiConnectionActionConfiguration> AddOrUpdateControlNumbers(Expression<Func<AddOrUpdateControlNumbersReplicableControlNumberContent[]>> controlNumberContents)
        {
            var __workflow_controlNumberContents = WorkflowExpression.Compile(controlNumberContents, nameof(controlNumberContents), required: true);
            return new DeferredBodyAction<UpdateControlNumberResult[], ApiConnectionActionConfiguration>(() =>
            {
                var apiCallPath = "/controlNumbers";
                var apiCallHttpMethod = "put";
                var callPayload = new ApiConnectionActionInput(apiCallPath, apiCallHttpMethod, connectionId);
                callPayload.Body = ExpressionConverter.ConvertO(__workflow_controlNumberContents);
                return new ApiConnectionAction<UpdateControlNumberResult[]>(callPayload);
            });
        }

        [ConnectorOperation(Type = ConnectorType.ApiManagement, ConnectorName = "x12")]
        public IBodyWorkflowAction<EdiDecodeResponseX12DecodeResponseX12AcknowledgementResponse, ApiConnectionActionConfiguration> Decode(Expression<Func<string>> body, Expression<Func<bool>> preserveInterchange = null, Expression<Func<bool>> suspendInterchangeOnError = null)
        {
            var __workflow_body = WorkflowExpression.Compile(body, nameof(body), required: true);
            var __workflow_preserveInterchange = WorkflowExpression.Compile(preserveInterchange, nameof(preserveInterchange), required: false);
            var __workflow_suspendInterchangeOnError = WorkflowExpression.Compile(suspendInterchangeOnError, nameof(suspendInterchangeOnError), required: false);
            return new DeferredBodyAction<EdiDecodeResponseX12DecodeResponseX12AcknowledgementResponse, ApiConnectionActionConfiguration>(() =>
            {
                var apiCallPath = "/decode";
                var apiCallHttpMethod = "post";
                var callPayload = new ApiConnectionActionInput(apiCallPath, apiCallHttpMethod, connectionId);
                if (__workflow_preserveInterchange != null)
                    callPayload.Queries["preserveInterchange"] = ExpressionConverter.Convert(__workflow_preserveInterchange);
                if (__workflow_suspendInterchangeOnError != null)
                    callPayload.Queries["suspendInterchangeOnError"] = ExpressionConverter.Convert(__workflow_suspendInterchangeOnError);
                callPayload.Body = ExpressionConverter.ConvertO(__workflow_body);
                return new ApiConnectionAction<EdiDecodeResponseX12DecodeResponseX12AcknowledgementResponse>(callPayload);
            });
        }

        [ConnectorOperation(Type = ConnectorType.ApiManagement, ConnectorName = "x12")]
        public IBodyWorkflowAction<EdiAgreementProperties, ApiConnectionActionConfiguration> ResolveAgreement(Expression<Func<string>> body)
        {
            var __workflow_body = WorkflowExpression.Compile(body, nameof(body), required: true);
            return new DeferredBodyAction<EdiAgreementProperties, ApiConnectionActionConfiguration>(() =>
            {
                var apiCallPath = "/resolveAgreement";
                var apiCallHttpMethod = "post";
                var callPayload = new ApiConnectionActionInput(apiCallPath, apiCallHttpMethod, connectionId);
                callPayload.Body = ExpressionConverter.ConvertO(__workflow_body);
                return new ApiConnectionAction<EdiAgreementProperties>(callPayload);
            });
        }

        [ConnectorOperation(Type = ConnectorType.ApiManagement, ConnectorName = "x12")]
        public IBodyWorkflowAction<X12BatchEncodeResponse, ApiConnectionActionConfiguration> BatchEncodeResolveByAgreementName(Expression<Func<string>> agreementName, Expression<Func<MessagesToBatchInput>> messagesToBatch, Expression<Func<int>> dataElementSeparator = null, Expression<Func<int>> componentSeparator = null, Expression<Func<int>> replacementCharacter = null, Expression<Func<int>> segmentTerminator = null, Expression<Func<SegmentTerminatorSuffixInput>> segmentTerminatorSuffix = null)
        {
            var __workflow_agreementName = WorkflowExpression.Compile(agreementName, nameof(agreementName), required: true);
            var __workflow_messagesToBatch = WorkflowExpression.Compile(messagesToBatch, nameof(messagesToBatch), required: true);
            var __workflow_dataElementSeparator = WorkflowExpression.Compile(dataElementSeparator, nameof(dataElementSeparator), required: false);
            var __workflow_componentSeparator = WorkflowExpression.Compile(componentSeparator, nameof(componentSeparator), required: false);
            var __workflow_replacementCharacter = WorkflowExpression.Compile(replacementCharacter, nameof(replacementCharacter), required: false);
            var __workflow_segmentTerminator = WorkflowExpression.Compile(segmentTerminator, nameof(segmentTerminator), required: false);
            var __workflow_segmentTerminatorSuffix = WorkflowExpression.Compile(segmentTerminatorSuffix, nameof(segmentTerminatorSuffix), required: false);
            return new DeferredBodyAction<X12BatchEncodeResponse, ApiConnectionActionConfiguration>(() =>
            {
                var apiCallPath = "/Encode/Batch/ResolveByName";
                var apiCallHttpMethod = "post";
                var callPayload = new ApiConnectionActionInput(apiCallPath, apiCallHttpMethod, connectionId);
                callPayload.Queries["agreementName"] = ExpressionConverter.Convert(__workflow_agreementName);
                if (__workflow_dataElementSeparator != null)
                    callPayload.Queries["dataElementSeparator"] = ExpressionConverter.Convert(__workflow_dataElementSeparator);
                if (__workflow_componentSeparator != null)
                    callPayload.Queries["componentSeparator"] = ExpressionConverter.Convert(__workflow_componentSeparator);
                if (__workflow_replacementCharacter != null)
                    callPayload.Queries["replacementCharacter"] = ExpressionConverter.Convert(__workflow_replacementCharacter);
                if (__workflow_segmentTerminator != null)
                    callPayload.Queries["segmentTerminator"] = ExpressionConverter.Convert(__workflow_segmentTerminator);
                if (__workflow_segmentTerminatorSuffix != null)
                    callPayload.Queries["segmentTerminatorSuffix"] = ExpressionConverter.Convert(__workflow_segmentTerminatorSuffix);
                callPayload.Body = ExpressionConverter.ConvertO(__workflow_messagesToBatch);
                return new ApiConnectionAction<X12BatchEncodeResponse>(callPayload);
            });
        }

        [ConnectorOperation(Type = ConnectorType.ApiManagement, ConnectorName = "x12")]
        public IBodyWorkflowAction<EdiEncodeResponse, ApiConnectionActionConfiguration> EncodeResolveByAgreementName(Expression<Func<string>> agreementName, Expression<Func<string>> body, Expression<Func<int>> dataElementSeparator = null, Expression<Func<int>> componentSeparator = null, Expression<Func<int>> replacementCharacter = null, Expression<Func<int>> segmentTerminator = null, Expression<Func<SegmentTerminatorSuffixInput>> segmentTerminatorSuffix = null, Expression<Func<string>> isa12 = null, Expression<Func<string>> gS02 = null, Expression<Func<string>> gS03 = null)
        {
            var __workflow_agreementName = WorkflowExpression.Compile(agreementName, nameof(agreementName), required: true);
            var __workflow_body = WorkflowExpression.Compile(body, nameof(body), required: true);
            var __workflow_dataElementSeparator = WorkflowExpression.Compile(dataElementSeparator, nameof(dataElementSeparator), required: false);
            var __workflow_componentSeparator = WorkflowExpression.Compile(componentSeparator, nameof(componentSeparator), required: false);
            var __workflow_replacementCharacter = WorkflowExpression.Compile(replacementCharacter, nameof(replacementCharacter), required: false);
            var __workflow_segmentTerminator = WorkflowExpression.Compile(segmentTerminator, nameof(segmentTerminator), required: false);
            var __workflow_segmentTerminatorSuffix = WorkflowExpression.Compile(segmentTerminatorSuffix, nameof(segmentTerminatorSuffix), required: false);
            var __workflow_isa12 = WorkflowExpression.Compile(isa12, nameof(isa12), required: false);
            var __workflow_gS02 = WorkflowExpression.Compile(gS02, nameof(gS02), required: false);
            var __workflow_gS03 = WorkflowExpression.Compile(gS03, nameof(gS03), required: false);
            return new DeferredBodyAction<EdiEncodeResponse, ApiConnectionActionConfiguration>(() =>
            {
                var apiCallPath = "/encode/resolvebyname";
                var apiCallHttpMethod = "post";
                var callPayload = new ApiConnectionActionInput(apiCallPath, apiCallHttpMethod, connectionId);
                callPayload.Queries["agreementName"] = ExpressionConverter.Convert(__workflow_agreementName);
                if (__workflow_dataElementSeparator != null)
                    callPayload.Queries["dataElementSeparator"] = ExpressionConverter.Convert(__workflow_dataElementSeparator);
                if (__workflow_componentSeparator != null)
                    callPayload.Queries["componentSeparator"] = ExpressionConverter.Convert(__workflow_componentSeparator);
                if (__workflow_replacementCharacter != null)
                    callPayload.Queries["replacementCharacter"] = ExpressionConverter.Convert(__workflow_replacementCharacter);
                if (__workflow_segmentTerminator != null)
                    callPayload.Queries["segmentTerminator"] = ExpressionConverter.Convert(__workflow_segmentTerminator);
                if (__workflow_segmentTerminatorSuffix != null)
                    callPayload.Queries["segmentTerminatorSuffix"] = ExpressionConverter.Convert(__workflow_segmentTerminatorSuffix);
                if (__workflow_isa12 != null)
                    callPayload.Headers["ISA12"] = ExpressionConverter.Convert(__workflow_isa12);
                if (__workflow_gS02 != null)
                    callPayload.Headers["GS02"] = ExpressionConverter.Convert(__workflow_gS02);
                if (__workflow_gS03 != null)
                    callPayload.Headers["GS03"] = ExpressionConverter.Convert(__workflow_gS03);
                callPayload.Body = ExpressionConverter.ConvertO(__workflow_body);
                return new ApiConnectionAction<EdiEncodeResponse>(callPayload);
            });
        }

        [ConnectorOperation(Type = ConnectorType.ApiManagement, ConnectorName = "x12")]
        public IBodyWorkflowAction<X12EncodeV2Response, ApiConnectionActionConfiguration> EncodeV2ResolveByAgreementName(Expression<Func<string>> agreementName, Expression<Func<string>> body, Expression<Func<int>> dataElementSeparator = null, Expression<Func<int>> componentSeparator = null, Expression<Func<int>> replacementCharacter = null, Expression<Func<int>> segmentTerminator = null, Expression<Func<SegmentTerminatorSuffixInput>> segmentTerminatorSuffix = null, Expression<Func<string>> gS02 = null, Expression<Func<string>> gS03 = null)
        {
            var __workflow_agreementName = WorkflowExpression.Compile(agreementName, nameof(agreementName), required: true);
            var __workflow_body = WorkflowExpression.Compile(body, nameof(body), required: true);
            var __workflow_dataElementSeparator = WorkflowExpression.Compile(dataElementSeparator, nameof(dataElementSeparator), required: false);
            var __workflow_componentSeparator = WorkflowExpression.Compile(componentSeparator, nameof(componentSeparator), required: false);
            var __workflow_replacementCharacter = WorkflowExpression.Compile(replacementCharacter, nameof(replacementCharacter), required: false);
            var __workflow_segmentTerminator = WorkflowExpression.Compile(segmentTerminator, nameof(segmentTerminator), required: false);
            var __workflow_segmentTerminatorSuffix = WorkflowExpression.Compile(segmentTerminatorSuffix, nameof(segmentTerminatorSuffix), required: false);
            var __workflow_gS02 = WorkflowExpression.Compile(gS02, nameof(gS02), required: false);
            var __workflow_gS03 = WorkflowExpression.Compile(gS03, nameof(gS03), required: false);
            return new DeferredBodyAction<X12EncodeV2Response, ApiConnectionActionConfiguration>(() =>
            {
                var apiCallPath = "/EncodeV2/ResolveByName";
                var apiCallHttpMethod = "post";
                var callPayload = new ApiConnectionActionInput(apiCallPath, apiCallHttpMethod, connectionId);
                callPayload.Queries["agreementName"] = ExpressionConverter.Convert(__workflow_agreementName);
                if (__workflow_dataElementSeparator != null)
                    callPayload.Queries["dataElementSeparator"] = ExpressionConverter.Convert(__workflow_dataElementSeparator);
                if (__workflow_componentSeparator != null)
                    callPayload.Queries["componentSeparator"] = ExpressionConverter.Convert(__workflow_componentSeparator);
                if (__workflow_replacementCharacter != null)
                    callPayload.Queries["replacementCharacter"] = ExpressionConverter.Convert(__workflow_replacementCharacter);
                if (__workflow_segmentTerminator != null)
                    callPayload.Queries["segmentTerminator"] = ExpressionConverter.Convert(__workflow_segmentTerminator);
                if (__workflow_segmentTerminatorSuffix != null)
                    callPayload.Queries["segmentTerminatorSuffix"] = ExpressionConverter.Convert(__workflow_segmentTerminatorSuffix);
                if (__workflow_gS02 != null)
                    callPayload.Headers["GS02"] = ExpressionConverter.Convert(__workflow_gS02);
                if (__workflow_gS03 != null)
                    callPayload.Headers["GS03"] = ExpressionConverter.Convert(__workflow_gS03);
                callPayload.Body = ExpressionConverter.ConvertO(__workflow_body);
                return new ApiConnectionAction<X12EncodeV2Response>(callPayload);
            });
        }

        [ConnectorOperation(Type = ConnectorType.ApiManagement, ConnectorName = "x12")]
        public IBodyWorkflowAction<X12BatchEncodeResponse, ApiConnectionActionConfiguration> BatchEncodeResolveByPartnerIdentities(Expression<Func<string>> senderIdentifier, Expression<Func<string>> senderQualifier, Expression<Func<string>> receiverIdentifier, Expression<Func<string>> receiverQualifier, Expression<Func<MessagesToBatchInput>> messagesToBatch, Expression<Func<int>> dataElementSeparator = null, Expression<Func<int>> componentSeparator = null, Expression<Func<int>> replacementCharacter = null, Expression<Func<int>> segmentTerminator = null, Expression<Func<SegmentTerminatorSuffixInput>> segmentTerminatorSuffix = null)
        {
            var __workflow_senderIdentifier = WorkflowExpression.Compile(senderIdentifier, nameof(senderIdentifier), required: true);
            var __workflow_senderQualifier = WorkflowExpression.Compile(senderQualifier, nameof(senderQualifier), required: true);
            var __workflow_receiverIdentifier = WorkflowExpression.Compile(receiverIdentifier, nameof(receiverIdentifier), required: true);
            var __workflow_receiverQualifier = WorkflowExpression.Compile(receiverQualifier, nameof(receiverQualifier), required: true);
            var __workflow_messagesToBatch = WorkflowExpression.Compile(messagesToBatch, nameof(messagesToBatch), required: true);
            var __workflow_dataElementSeparator = WorkflowExpression.Compile(dataElementSeparator, nameof(dataElementSeparator), required: false);
            var __workflow_componentSeparator = WorkflowExpression.Compile(componentSeparator, nameof(componentSeparator), required: false);
            var __workflow_replacementCharacter = WorkflowExpression.Compile(replacementCharacter, nameof(replacementCharacter), required: false);
            var __workflow_segmentTerminator = WorkflowExpression.Compile(segmentTerminator, nameof(segmentTerminator), required: false);
            var __workflow_segmentTerminatorSuffix = WorkflowExpression.Compile(segmentTerminatorSuffix, nameof(segmentTerminatorSuffix), required: false);
            return new DeferredBodyAction<X12BatchEncodeResponse, ApiConnectionActionConfiguration>(() =>
            {
                var apiCallPath = "/Encode/Batch/ResolveByIdentities";
                var apiCallHttpMethod = "post";
                var callPayload = new ApiConnectionActionInput(apiCallPath, apiCallHttpMethod, connectionId);
                callPayload.Queries["senderIdentifier"] = ExpressionConverter.Convert(__workflow_senderIdentifier);
                callPayload.Queries["senderQualifier"] = ExpressionConverter.Convert(__workflow_senderQualifier);
                callPayload.Queries["receiverIdentifier"] = ExpressionConverter.Convert(__workflow_receiverIdentifier);
                callPayload.Queries["receiverQualifier"] = ExpressionConverter.Convert(__workflow_receiverQualifier);
                if (__workflow_dataElementSeparator != null)
                    callPayload.Queries["dataElementSeparator"] = ExpressionConverter.Convert(__workflow_dataElementSeparator);
                if (__workflow_componentSeparator != null)
                    callPayload.Queries["componentSeparator"] = ExpressionConverter.Convert(__workflow_componentSeparator);
                if (__workflow_replacementCharacter != null)
                    callPayload.Queries["replacementCharacter"] = ExpressionConverter.Convert(__workflow_replacementCharacter);
                if (__workflow_segmentTerminator != null)
                    callPayload.Queries["segmentTerminator"] = ExpressionConverter.Convert(__workflow_segmentTerminator);
                if (__workflow_segmentTerminatorSuffix != null)
                    callPayload.Queries["segmentTerminatorSuffix"] = ExpressionConverter.Convert(__workflow_segmentTerminatorSuffix);
                callPayload.Body = ExpressionConverter.ConvertO(__workflow_messagesToBatch);
                return new ApiConnectionAction<X12BatchEncodeResponse>(callPayload);
            });
        }

        [ConnectorOperation(Type = ConnectorType.ApiManagement, ConnectorName = "x12")]
        public IBodyWorkflowAction<EdiEncodeResponse, ApiConnectionActionConfiguration> EncodeResolveByPartnerIdentities(Expression<Func<string>> senderIdentifier, Expression<Func<string>> senderQualifier, Expression<Func<string>> receiverIdentifier, Expression<Func<string>> receiverQualifier, Expression<Func<string>> body, Expression<Func<int>> dataElementSeparator = null, Expression<Func<int>> componentSeparator = null, Expression<Func<int>> replacementCharacter = null, Expression<Func<int>> segmentTerminator = null, Expression<Func<SegmentTerminatorSuffixInput>> segmentTerminatorSuffix = null, Expression<Func<string>> gS02 = null, Expression<Func<string>> gS03 = null)
        {
            var __workflow_senderIdentifier = WorkflowExpression.Compile(senderIdentifier, nameof(senderIdentifier), required: true);
            var __workflow_senderQualifier = WorkflowExpression.Compile(senderQualifier, nameof(senderQualifier), required: true);
            var __workflow_receiverIdentifier = WorkflowExpression.Compile(receiverIdentifier, nameof(receiverIdentifier), required: true);
            var __workflow_receiverQualifier = WorkflowExpression.Compile(receiverQualifier, nameof(receiverQualifier), required: true);
            var __workflow_body = WorkflowExpression.Compile(body, nameof(body), required: true);
            var __workflow_dataElementSeparator = WorkflowExpression.Compile(dataElementSeparator, nameof(dataElementSeparator), required: false);
            var __workflow_componentSeparator = WorkflowExpression.Compile(componentSeparator, nameof(componentSeparator), required: false);
            var __workflow_replacementCharacter = WorkflowExpression.Compile(replacementCharacter, nameof(replacementCharacter), required: false);
            var __workflow_segmentTerminator = WorkflowExpression.Compile(segmentTerminator, nameof(segmentTerminator), required: false);
            var __workflow_segmentTerminatorSuffix = WorkflowExpression.Compile(segmentTerminatorSuffix, nameof(segmentTerminatorSuffix), required: false);
            var __workflow_gS02 = WorkflowExpression.Compile(gS02, nameof(gS02), required: false);
            var __workflow_gS03 = WorkflowExpression.Compile(gS03, nameof(gS03), required: false);
            return new DeferredBodyAction<EdiEncodeResponse, ApiConnectionActionConfiguration>(() =>
            {
                var apiCallPath = "/encode/resolvebyidentities";
                var apiCallHttpMethod = "post";
                var callPayload = new ApiConnectionActionInput(apiCallPath, apiCallHttpMethod, connectionId);
                callPayload.Queries["senderIdentifier"] = ExpressionConverter.Convert(__workflow_senderIdentifier);
                callPayload.Queries["senderQualifier"] = ExpressionConverter.Convert(__workflow_senderQualifier);
                callPayload.Queries["receiverIdentifier"] = ExpressionConverter.Convert(__workflow_receiverIdentifier);
                callPayload.Queries["receiverQualifier"] = ExpressionConverter.Convert(__workflow_receiverQualifier);
                if (__workflow_dataElementSeparator != null)
                    callPayload.Queries["dataElementSeparator"] = ExpressionConverter.Convert(__workflow_dataElementSeparator);
                if (__workflow_componentSeparator != null)
                    callPayload.Queries["componentSeparator"] = ExpressionConverter.Convert(__workflow_componentSeparator);
                if (__workflow_replacementCharacter != null)
                    callPayload.Queries["replacementCharacter"] = ExpressionConverter.Convert(__workflow_replacementCharacter);
                if (__workflow_segmentTerminator != null)
                    callPayload.Queries["segmentTerminator"] = ExpressionConverter.Convert(__workflow_segmentTerminator);
                if (__workflow_segmentTerminatorSuffix != null)
                    callPayload.Queries["segmentTerminatorSuffix"] = ExpressionConverter.Convert(__workflow_segmentTerminatorSuffix);
                if (__workflow_gS02 != null)
                    callPayload.Headers["GS02"] = ExpressionConverter.Convert(__workflow_gS02);
                if (__workflow_gS03 != null)
                    callPayload.Headers["GS03"] = ExpressionConverter.Convert(__workflow_gS03);
                callPayload.Body = ExpressionConverter.ConvertO(__workflow_body);
                return new ApiConnectionAction<EdiEncodeResponse>(callPayload);
            });
        }

        [ConnectorOperation(Type = ConnectorType.ApiManagement, ConnectorName = "x12")]
        public IBodyWorkflowAction<X12EncodeV2Response, ApiConnectionActionConfiguration> EncodeV2ResolveByPartnerIdentities(Expression<Func<string>> senderIdentifier, Expression<Func<string>> senderQualifier, Expression<Func<string>> receiverIdentifier, Expression<Func<string>> receiverQualifier, Expression<Func<string>> body, Expression<Func<int>> dataElementSeparator = null, Expression<Func<int>> componentSeparator = null, Expression<Func<int>> replacementCharacter = null, Expression<Func<int>> segmentTerminator = null, Expression<Func<SegmentTerminatorSuffixInput>> segmentTerminatorSuffix = null, Expression<Func<string>> gS02 = null, Expression<Func<string>> gS03 = null)
        {
            var __workflow_senderIdentifier = WorkflowExpression.Compile(senderIdentifier, nameof(senderIdentifier), required: true);
            var __workflow_senderQualifier = WorkflowExpression.Compile(senderQualifier, nameof(senderQualifier), required: true);
            var __workflow_receiverIdentifier = WorkflowExpression.Compile(receiverIdentifier, nameof(receiverIdentifier), required: true);
            var __workflow_receiverQualifier = WorkflowExpression.Compile(receiverQualifier, nameof(receiverQualifier), required: true);
            var __workflow_body = WorkflowExpression.Compile(body, nameof(body), required: true);
            var __workflow_dataElementSeparator = WorkflowExpression.Compile(dataElementSeparator, nameof(dataElementSeparator), required: false);
            var __workflow_componentSeparator = WorkflowExpression.Compile(componentSeparator, nameof(componentSeparator), required: false);
            var __workflow_replacementCharacter = WorkflowExpression.Compile(replacementCharacter, nameof(replacementCharacter), required: false);
            var __workflow_segmentTerminator = WorkflowExpression.Compile(segmentTerminator, nameof(segmentTerminator), required: false);
            var __workflow_segmentTerminatorSuffix = WorkflowExpression.Compile(segmentTerminatorSuffix, nameof(segmentTerminatorSuffix), required: false);
            var __workflow_gS02 = WorkflowExpression.Compile(gS02, nameof(gS02), required: false);
            var __workflow_gS03 = WorkflowExpression.Compile(gS03, nameof(gS03), required: false);
            return new DeferredBodyAction<X12EncodeV2Response, ApiConnectionActionConfiguration>(() =>
            {
                var apiCallPath = "/EncodeV2/ResolveByIdentities";
                var apiCallHttpMethod = "post";
                var callPayload = new ApiConnectionActionInput(apiCallPath, apiCallHttpMethod, connectionId);
                callPayload.Queries["senderIdentifier"] = ExpressionConverter.Convert(__workflow_senderIdentifier);
                callPayload.Queries["senderQualifier"] = ExpressionConverter.Convert(__workflow_senderQualifier);
                callPayload.Queries["receiverIdentifier"] = ExpressionConverter.Convert(__workflow_receiverIdentifier);
                callPayload.Queries["receiverQualifier"] = ExpressionConverter.Convert(__workflow_receiverQualifier);
                if (__workflow_dataElementSeparator != null)
                    callPayload.Queries["dataElementSeparator"] = ExpressionConverter.Convert(__workflow_dataElementSeparator);
                if (__workflow_componentSeparator != null)
                    callPayload.Queries["componentSeparator"] = ExpressionConverter.Convert(__workflow_componentSeparator);
                if (__workflow_replacementCharacter != null)
                    callPayload.Queries["replacementCharacter"] = ExpressionConverter.Convert(__workflow_replacementCharacter);
                if (__workflow_segmentTerminator != null)
                    callPayload.Queries["segmentTerminator"] = ExpressionConverter.Convert(__workflow_segmentTerminator);
                if (__workflow_segmentTerminatorSuffix != null)
                    callPayload.Queries["segmentTerminatorSuffix"] = ExpressionConverter.Convert(__workflow_segmentTerminatorSuffix);
                if (__workflow_gS02 != null)
                    callPayload.Headers["GS02"] = ExpressionConverter.Convert(__workflow_gS02);
                if (__workflow_gS03 != null)
                    callPayload.Headers["GS03"] = ExpressionConverter.Convert(__workflow_gS03);
                callPayload.Body = ExpressionConverter.ConvertO(__workflow_body);
                return new ApiConnectionAction<X12EncodeV2Response>(callPayload);
            });
        }
    }

    public class X12Triggers([ConnectionName] string connectionId)
    {
        [ConnectorOperation(Type = ConnectorType.ApiManagement, ConnectorName = "x12")]
        public IBodyWorkflowTrigger<OnModifiedControlNumberReplicableControlNumberContentResponse[], ApiConnectionPollingTriggerConfiguration> OnModifiedControlNumber(Expression<Func<string>> startSyncTime = null)
        {
            var __workflow_startSyncTime = WorkflowExpression.Compile(startSyncTime, nameof(startSyncTime), required: false);
            return new DeferredBodyTrigger<OnModifiedControlNumberReplicableControlNumberContentResponse[], ApiConnectionPollingTriggerConfiguration>(() =>
            {
                var apiCallPath = "/triggers/onModifiedControlNumber";
                var apiCallHttpMethod = "get";
                var callPayload = new ApiConnectionActionInput(apiCallPath, apiCallHttpMethod, connectionId);
                if (__workflow_startSyncTime != null)
                    callPayload.Queries["startSyncTime"] = ExpressionConverter.Convert(__workflow_startSyncTime);
                return new ApiConnectionPollingTrigger<OnModifiedControlNumberReplicableControlNumberContentResponse[]>(callPayload);
            });
        }
    }

    public class UpdateControlNumberResult
    {
        [JsonProperty("UpdateControlNumberStatus")]
        public UpdateControlNumberResultStatusOfTheUpdateControlNumberActionType StatusOfTheUpdateControlNumberAction { get; set; }
        public ControlNumberContent OldControlNumberContent { get; set; }
        public EipErrorResponseBody ErrorDetails { get; set; }
    }

    [Newtonsoft.Json.JsonConverter(typeof(Newtonsoft.Json.Converters.StringEnumConverter))]
    public enum UpdateControlNumberResultStatusOfTheUpdateControlNumberActionType
    {
        ControlNumberSuccessfullyUpdated,
        ControlNumberContentNotChanged,
        ControlNumberWithGreaterTimestampExists,
        ControlNumberUpdateFailed
    }

    public class ControlNumberContent
    {
        public string ControlNumber { get; set; }
        public string ControlNumberChangedTime { get; set; }
        public bool IsMessageProcessingFailed { get; set; }
        public string MessageType { get; set; }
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

    public class AddOrUpdateControlNumbersReplicableControlNumberContent
    {
        public string AgreementName { get; set; }
        public AddOrUpdateControlNumbersReplicableControlNumberContentControlNumberTypeType? ControlNumberType { get; set; }
        public string ControlNumber { get; set; }
        public string ControlNumberChangedTime { get; set; }
        public AddOrUpdateControlNumbersReplicableControlNumberContentMessageDirectionType? MessageDirection { get; set; }
        public bool? IsAcknowledgement { get; set; }
        public bool? IsMessageProcessingFailed { get; set; }
    }

    [Newtonsoft.Json.JsonConverter(typeof(Newtonsoft.Json.Converters.StringEnumConverter))]
    public enum AddOrUpdateControlNumbersReplicableControlNumberContentControlNumberTypeType
    {
        Icn,
        Gcn,
        Tscn
    }

    [Newtonsoft.Json.JsonConverter(typeof(Newtonsoft.Json.Converters.StringEnumConverter))]
    public enum AddOrUpdateControlNumbersReplicableControlNumberContentMessageDirectionType
    {
        Receive,
        Send
    }

    public class EdiDecodeResponseX12DecodeResponseX12AcknowledgementResponse
    {
        public string InterchangeControlNumber { get; set; }
        public string[] GroupControlNumbers { get; set; }
        public X12DecodeResponse[] GoodMessages { get; set; }
        public X12DecodeResponse[] BadMessages { get; set; }
        public X12AcknowledgementResponse[] GeneratedAcks { get; set; }
        public X12AcknowledgementResponse[] ReceivedAcks { get; set; }
        public string AgreementName { get; set; }
        public string GuestPartnerName { get; set; }
        public string HostPartnerName { get; set; }
        public string ReceiverIdentifier { get; set; }
        public string ReceiverQualifier { get; set; }
        public string SenderIdentifier { get; set; }
        public string SenderQualifier { get; set; }
    }

    public class X12DecodeResponse
    {
        public InterchangeEnvelope InterchangeEnvelope { get; set; }
        public X12FunctionalGroupEnvelope FunctionalGroupEnvelope { get; set; }
        public TransactionSet TransactionSet { get; set; }
        public bool TechnicalAckExpected { get; set; }
        public bool FunctionalAckExpected { get; set; }
        public string Exception { get; set; }
        public int ComponentSeparator { get; set; }
        public int DataElementSeparator { get; set; }
        public string GroupControlNumber { get; set; }
        public string InterchangeControlNumber { get; set; }
        public string MessageType { get; set; }
        public string Payload { get; set; }
        public int ReplacementCharacter { get; set; }
        public int SegmentTerminator { get; set; }
        public string SegmentTerminatorSuffix { get; set; }
        public string TransactionSetControlNumber { get; set; }
        public string AgreementName { get; set; }
        public string GuestPartnerName { get; set; }
        public string HostPartnerName { get; set; }
        public string ReceiverIdentifier { get; set; }
        public string ReceiverQualifier { get; set; }
        public string SenderIdentifier { get; set; }
        public string SenderQualifier { get; set; }
    }

    public class InterchangeEnvelope
    {
        [JsonProperty("ISA_Segment")]
        public string IsaSegment { get; set; }

        [JsonProperty("ISA05")]
        public string Isa05 { get; set; }

        [JsonProperty("ISA06")]
        public string Isa06 { get; set; }

        [JsonProperty("ISA07")]
        public string Isa07 { get; set; }

        [JsonProperty("ISA08")]
        public string Isa08 { get; set; }

        [JsonProperty("ISA09")]
        public string Isa09 { get; set; }

        [JsonProperty("ISA10")]
        public string Isa10 { get; set; }

        [JsonProperty("ISA11")]
        public string Isa11 { get; set; }

        [JsonProperty("ISA12")]
        public string Isa12 { get; set; }

        [JsonProperty("ISA13")]
        public string Isa13 { get; set; }

        [JsonProperty("ISA14")]
        public string Isa14 { get; set; }

        [JsonProperty("ISA15")]
        public string Isa15 { get; set; }

        [JsonProperty("IEA01")]
        public string Iea01 { get; set; }

        [JsonProperty("IEA02")]
        public string Iea02 { get; set; }
    }

    public class X12FunctionalGroupEnvelope
    {
        [JsonProperty("GS_Segment")]
        public string GSSegment { get; set; }
        public string GS01 { get; set; }
        public string GS02 { get; set; }
        public string GS03 { get; set; }
        public string GS04 { get; set; }
        public string GS05 { get; set; }
        public string GS06 { get; set; }
        public string GS07 { get; set; }
        public string GS08 { get; set; }
        public string GE01 { get; set; }
        public string GE02 { get; set; }
    }

    public class TransactionSet
    {
        public string ST01 { get; set; }
        public string ST02 { get; set; }
        public string ST03 { get; set; }
        public string SE01 { get; set; }
        public string SE02 { get; set; }
        public string SE03 { get; set; }
    }

    public class X12AcknowledgementResponse
    {
        public X12FunctionalAcknowledgement FunctionalAcknowledgement { get; set; }
        public X12TechnicalAcknowledgement TechnicalAcknowledgement { get; set; }
        public string AckPayload { get; set; }
        public bool IsFunctionalAck { get; set; }
        public bool IsTechnicalAck { get; set; }
        public bool TechnicalAckExpected { get; set; }
        public bool FunctionalAckExpected { get; set; }
        public string MessageType { get; set; }
    }

    public class X12FunctionalAcknowledgement
    {
        public AK1FunctionalGroupResponseHeader Header { get; set; }
        public AK2Loop[] AK2Loop { get; set; }
        public AK9FunctionalGroupResponseTrailer Trailer { get; set; }
    }

    public class AK1FunctionalGroupResponseHeader
    {
        public string AK101 { get; set; }
        public string AK102 { get; set; }
    }

    public class AK2Loop
    {
        public string AK201 { get; set; }
        public string AK202 { get; set; }
        public string AK203 { get; set; }
        public DataSegmentNote[] AK3Loop { get; set; }
        public AK2LoopAK501Type AK501 { get; set; }
        public AK2LoopAK502Type AK502 { get; set; }
        public AK2LoopAK503Type AK503 { get; set; }
        public AK2LoopAK504Type AK504 { get; set; }
        public AK2LoopAK505Type AK505 { get; set; }
        public AK2LoopAK506Type AK506 { get; set; }
    }

    public class DataSegmentNote
    {
        public string AK301 { get; set; }
        public string AK302 { get; set; }
        public string AK303 { get; set; }
        public DataSegmentNoteAK304Type AK304 { get; set; }
        public DataElementNote[] AK4DataElementNote { get; set; }
    }

    [Newtonsoft.Json.JsonConverter(typeof(Newtonsoft.Json.Converters.StringEnumConverter))]
    public enum DataSegmentNoteAK304Type
    {
        UnrecognizedSegmentId,
        UnexpectedSegment,
        MandatorySegmentMissing,
        LoopOccursOverMaximumTimes,
        SegmentExceedsMaximumUse,
        SegmentNotInDefinedTS,
        SegmentNotInProperSequence,
        SegmentHasDataElementErrors
    }

    public class DataElementNote
    {
        public CompositeDataElement AK401 { get; set; }
        public string AK402 { get; set; }
        public DataElementNoteAK403Type AK403 { get; set; }
        public string AK404 { get; set; }
    }

    public class CompositeDataElement
    {
        [JsonProperty("AK41.1")]
        public string AK411 { get; set; }

        [JsonProperty("AK41.2")]
        public string AK412 { get; set; }

        [JsonProperty("AK41.3")]
        public string AK413 { get; set; }
    }

    [Newtonsoft.Json.JsonConverter(typeof(Newtonsoft.Json.Converters.StringEnumConverter))]
    public enum DataElementNoteAK403Type
    {
        MandatoryDataElementMissing,
        ConditionalRequiredDataElementMissing,
        TooManyDataElementsCode,
        DataElementTooShortCode,
        DataElementTooLongCode,
        InvalidCharacterInDataElementCode,
        InvalidCodeValueCode,
        InvalidDateCode,
        InvalidTimeCode,
        ExclusionConditionViolatedCode
    }

    [Newtonsoft.Json.JsonConverter(typeof(Newtonsoft.Json.Converters.StringEnumConverter))]
    public enum AK2LoopAK501Type
    {
        A,
        E,
        M,
        P,
        R,
        W,
        X
    }

    [Newtonsoft.Json.JsonConverter(typeof(Newtonsoft.Json.Converters.StringEnumConverter))]
    public enum AK2LoopAK502Type
    {
        NotSupported,
        TrailerMissing,
        ControlNumberMismatch,
        SegmentCountMismatch,
        OneOrMoreSegmentsInError,
        MissingOrInvalidIdentifier,
        MissingOrInvalidControlNumber
    }

    [Newtonsoft.Json.JsonConverter(typeof(Newtonsoft.Json.Converters.StringEnumConverter))]
    public enum AK2LoopAK503Type
    {
        NotSupported,
        TrailerMissing,
        ControlNumberMismatch,
        SegmentCountMismatch,
        OneOrMoreSegmentsInError,
        MissingOrInvalidIdentifier,
        MissingOrInvalidControlNumber
    }

    [Newtonsoft.Json.JsonConverter(typeof(Newtonsoft.Json.Converters.StringEnumConverter))]
    public enum AK2LoopAK504Type
    {
        NotSupported,
        TrailerMissing,
        ControlNumberMismatch,
        SegmentCountMismatch,
        OneOrMoreSegmentsInError,
        MissingOrInvalidIdentifier,
        MissingOrInvalidControlNumber
    }

    [Newtonsoft.Json.JsonConverter(typeof(Newtonsoft.Json.Converters.StringEnumConverter))]
    public enum AK2LoopAK505Type
    {
        NotSupported,
        TrailerMissing,
        ControlNumberMismatch,
        SegmentCountMismatch,
        OneOrMoreSegmentsInError,
        MissingOrInvalidIdentifier,
        MissingOrInvalidControlNumber
    }

    [Newtonsoft.Json.JsonConverter(typeof(Newtonsoft.Json.Converters.StringEnumConverter))]
    public enum AK2LoopAK506Type
    {
        NotSupported,
        TrailerMissing,
        ControlNumberMismatch,
        SegmentCountMismatch,
        OneOrMoreSegmentsInError,
        MissingOrInvalidIdentifier,
        MissingOrInvalidControlNumber
    }

    public class AK9FunctionalGroupResponseTrailer
    {
        public AK9FunctionalGroupResponseTrailerAK901Type AK901 { get; set; }
        public string AK902 { get; set; }
        public string AK903 { get; set; }
        public string AK904 { get; set; }
        public AK9FunctionalGroupResponseTrailerAK905Type AK905 { get; set; }
        public AK9FunctionalGroupResponseTrailerAK906Type AK906 { get; set; }
        public AK9FunctionalGroupResponseTrailerAK907Type AK907 { get; set; }
        public AK9FunctionalGroupResponseTrailerAK908Type AK908 { get; set; }
        public AK9FunctionalGroupResponseTrailerAK909Type AK909 { get; set; }
    }

    [Newtonsoft.Json.JsonConverter(typeof(Newtonsoft.Json.Converters.StringEnumConverter))]
    public enum AK9FunctionalGroupResponseTrailerAK901Type
    {
        A,
        E,
        M,
        P,
        R,
        W,
        X
    }

    [Newtonsoft.Json.JsonConverter(typeof(Newtonsoft.Json.Converters.StringEnumConverter))]
    public enum AK9FunctionalGroupResponseTrailerAK905Type
    {
        NotSupported,
        GroupVersionNotSupported,
        ControlNumberMismatch,
        NumberOfTransactionSetMismatch,
        DuplicateGroupControlNumber
    }

    [Newtonsoft.Json.JsonConverter(typeof(Newtonsoft.Json.Converters.StringEnumConverter))]
    public enum AK9FunctionalGroupResponseTrailerAK906Type
    {
        NotSupported,
        GroupVersionNotSupported,
        ControlNumberMismatch,
        NumberOfTransactionSetMismatch,
        DuplicateGroupControlNumber
    }

    [Newtonsoft.Json.JsonConverter(typeof(Newtonsoft.Json.Converters.StringEnumConverter))]
    public enum AK9FunctionalGroupResponseTrailerAK907Type
    {
        NotSupported,
        GroupVersionNotSupported,
        ControlNumberMismatch,
        NumberOfTransactionSetMismatch,
        DuplicateGroupControlNumber
    }

    [Newtonsoft.Json.JsonConverter(typeof(Newtonsoft.Json.Converters.StringEnumConverter))]
    public enum AK9FunctionalGroupResponseTrailerAK908Type
    {
        NotSupported,
        GroupVersionNotSupported,
        ControlNumberMismatch,
        NumberOfTransactionSetMismatch,
        DuplicateGroupControlNumber
    }

    [Newtonsoft.Json.JsonConverter(typeof(Newtonsoft.Json.Converters.StringEnumConverter))]
    public enum AK9FunctionalGroupResponseTrailerAK909Type
    {
        NotSupported,
        GroupVersionNotSupported,
        ControlNumberMismatch,
        NumberOfTransactionSetMismatch,
        DuplicateGroupControlNumber
    }

    public class X12TechnicalAcknowledgement
    {
        public string TA101 { get; set; }
        public string TA102 { get; set; }
        public string TA103 { get; set; }
        public X12TechnicalAcknowledgementTA104Type TA104 { get; set; }
        public string TA105 { get; set; }
    }

    [Newtonsoft.Json.JsonConverter(typeof(Newtonsoft.Json.Converters.StringEnumConverter))]
    public enum X12TechnicalAcknowledgementTA104Type
    {
        A,
        E,
        M,
        P,
        R,
        W,
        X
    }

    public class EdiAgreementProperties
    {
        public string AgreementName { get; set; }
        public string GuestPartnerName { get; set; }
        public string HostPartnerName { get; set; }
        public string ReceiverIdentifier { get; set; }
        public string ReceiverQualifier { get; set; }
        public string SenderIdentifier { get; set; }
        public string SenderQualifier { get; set; }
    }

    public class X12BatchEncodeResponse
    {
        public InterchangeBatchEnvelope Interchange { get; set; }
        public string BatchName { get; set; }
        public string PartitionName { get; set; }
        public JToken Content { get; set; }
        public BatchItemError[] BadMessages { get; set; }
        public EdiAgreementProperties AgreementProperties { get; set; }
        public Delimiters Delimiters { get; set; }
    }

    public class InterchangeBatchEnvelope
    {
        public string InterchangeControlNumber { get; set; }
        public X12FunctionalGroupBatchEnvelope[] FunctionalGroups { get; set; }

        [JsonProperty("ISA_Segment")]
        public string IsaSegment { get; set; }

        [JsonProperty("ISA05")]
        public string Isa05 { get; set; }

        [JsonProperty("ISA06")]
        public string Isa06 { get; set; }

        [JsonProperty("ISA07")]
        public string Isa07 { get; set; }

        [JsonProperty("ISA08")]
        public string Isa08 { get; set; }

        [JsonProperty("ISA09")]
        public string Isa09 { get; set; }

        [JsonProperty("ISA10")]
        public string Isa10 { get; set; }

        [JsonProperty("ISA11")]
        public string Isa11 { get; set; }

        [JsonProperty("ISA12")]
        public string Isa12 { get; set; }

        [JsonProperty("ISA13")]
        public string Isa13 { get; set; }

        [JsonProperty("ISA14")]
        public string Isa14 { get; set; }

        [JsonProperty("ISA15")]
        public string Isa15 { get; set; }

        [JsonProperty("IEA01")]
        public string Iea01 { get; set; }

        [JsonProperty("IEA02")]
        public string Iea02 { get; set; }
    }

    public class X12FunctionalGroupBatchEnvelope
    {
        public string GroupControlNumber { get; set; }
        public TransactionSetBatchEnvelope[] TransactionSets { get; set; }

        [JsonProperty("GS_Segment")]
        public string GSSegment { get; set; }
        public string GS01 { get; set; }
        public string GS02 { get; set; }
        public string GS03 { get; set; }
        public string GS04 { get; set; }
        public string GS05 { get; set; }
        public string GS06 { get; set; }
        public string GS07 { get; set; }
        public string GS08 { get; set; }
        public string GE01 { get; set; }
        public string GE02 { get; set; }
    }

    public class TransactionSetBatchEnvelope
    {
        public string TransactionSetControlNumber { get; set; }
        public string MessageId { get; set; }
        public string ST01 { get; set; }
        public string ST02 { get; set; }
        public string ST03 { get; set; }
        public string SE01 { get; set; }
        public string SE02 { get; set; }
        public string SE03 { get; set; }
    }

    public class BatchItemError
    {
        public string MessageId { get; set; }
        public string Error { get; set; }
    }

    public class Delimiters
    {
        public int ComponentSeparator { get; set; }
        public int DataElementSeparator { get; set; }
        public int ReplacementCharacter { get; set; }
        public int ReleaseIndicator { get; set; }
        public int RepetitionSeparator { get; set; }
        public int SegmentTerminator { get; set; }
        public string SegmentTerminatorSuffix { get; set; }
        public int DecimalIndicator { get; set; }
    }

    public class MessagesToBatchInput
    {
        public string BatchName { get; set; }
        public string PartitionName { get; set; }
        public BatchItem[] Items { get; set; }
    }

    public class BatchItem
    {
        public string MessageId { get; set; }
        public JToken Content { get; set; }
    }

    [Newtonsoft.Json.JsonConverter(typeof(Newtonsoft.Json.Converters.StringEnumConverter))]
    public enum SegmentTerminatorSuffixInput
    {
        NotSpecified,
        None,
        CR,
        LF,
        [EnumMember(Value = "CRLF")]
        Crlf
    }

    public class EdiEncodeResponse
    {
        public bool IsFunctionalAck { get; set; }
        public bool IsTechnicalAck { get; set; }
        public bool TechnicalAckExpected { get; set; }
        public bool FunctionalAckExpected { get; set; }
        public int ComponentSeparator { get; set; }
        public int DataElementSeparator { get; set; }
        public string GroupControlNumber { get; set; }
        public string InterchangeControlNumber { get; set; }
        public string MessageType { get; set; }
        public string Payload { get; set; }
        public int ReplacementCharacter { get; set; }
        public int SegmentTerminator { get; set; }
        public string SegmentTerminatorSuffix { get; set; }
        public string TransactionSetControlNumber { get; set; }
        public string AgreementName { get; set; }
        public string GuestPartnerName { get; set; }
        public string HostPartnerName { get; set; }
        public string ReceiverIdentifier { get; set; }
        public string ReceiverQualifier { get; set; }
        public string SenderIdentifier { get; set; }
        public string SenderQualifier { get; set; }
    }

    public class X12EncodeV2Response
    {
        public InterchangeBatchEnvelope Interchange { get; set; }
        public JToken Content { get; set; }
        public EdiAgreementProperties AgreementProperties { get; set; }
        public Delimiters Delimiters { get; set; }
    }

    public class OnModifiedControlNumberReplicableControlNumberContentResponse
    {
        public string AgreementName { get; set; }
        public OnModifiedControlNumberReplicableControlNumberContentControlNumberTypeTypeResponse ControlNumberType { get; set; }
        public string ControlNumber { get; set; }
        public string ControlNumberChangedTime { get; set; }
        public OnModifiedControlNumberReplicableControlNumberContentMessageDirectionTypeResponse MessageDirection { get; set; }
        public bool IsAcknowledgement { get; set; }
        public bool IsMessageProcessingFailed { get; set; }
    }

    [Newtonsoft.Json.JsonConverter(typeof(Newtonsoft.Json.Converters.StringEnumConverter))]
    public enum OnModifiedControlNumberReplicableControlNumberContentControlNumberTypeTypeResponse
    {
        Icn,
        Gcn,
        Tscn
    }

    [Newtonsoft.Json.JsonConverter(typeof(Newtonsoft.Json.Converters.StringEnumConverter))]
    public enum OnModifiedControlNumberReplicableControlNumberContentMessageDirectionTypeResponse
    {
        Receive,
        Send
    }
}

namespace Microsoft.Azure.Workflows.Sdk
{
    using Microsoft.Azure.Workflows.Sdk.Connectors.X12;

    public partial class WorkflowManagedActions
    {
        public X12Actions X12(string connectionId) => new X12Actions(connectionId);
    }

    public partial class WorkflowManagedTriggers
    {
        public X12Triggers X12(string connectionId) => new X12Triggers(connectionId);
    }
}