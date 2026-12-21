//------------------------------------------------------------
// Copyright (c) Microsoft Corporation.  All rights reserved.
//------------------------------------------------------------

namespace Microsoft.Azure.Workflows.Sdk.Connectors.Edifact
{
    using System.Linq.Expressions;
    using Microsoft.Azure.Workflows.Sdk.Expressions;
    using System.Runtime.Serialization;
    using Newtonsoft.Json;
    using Newtonsoft.Json.Linq;

    public class EdifactActions([ConnectionName] string connectionId)
    {
        [ConnectorOperation(Type = ConnectorType.ApiManagement, ConnectorName = "edifact")]
        public IBodyWorkflowAction<UpdateControlNumberResult[], ApiConnectionActionConfiguration> AddOrUpdateControlNumbers(Expression<Func<AddOrUpdateControlNumbersReplicableControlNumberContent[]>> controlNumberContents)
        {
            var __workflow_controlNumberContents = WorkflowExpression.Compile(controlNumberContents, nameof(controlNumberContents), required: true);
            return new DeferredBodyAction<UpdateControlNumberResult[], ApiConnectionActionConfiguration>(() =>
            {
                var apiCallPath = "/controlnumbers";
                var apiCallHttpMethod = "put";
                var callPayload = new ApiConnectionActionInput(apiCallPath, apiCallHttpMethod, connectionId);
                callPayload.Body = ExpressionConverter.ConvertO(__workflow_controlNumberContents);
                return new ApiConnectionAction<UpdateControlNumberResult[]>(callPayload);
            });
        }

        [ConnectorOperation(Type = ConnectorType.ApiManagement, ConnectorName = "edifact")]
        public IBodyWorkflowAction<EdiDecodeResponseEdifactDecodeResponseEdifactAcknowledgement, ApiConnectionActionConfiguration> Decode(Expression<Func<string>> body, Expression<Func<int>> componentSeparator = null, Expression<Func<int>> dataElementSeparator = null, Expression<Func<int>> releaseIndicator = null, Expression<Func<int>> repetitionSeparator = null, Expression<Func<int>> segmentTerminator = null, Expression<Func<SegmentTerminatorSuffixInput>> segmentTerminatorSuffix = null, Expression<Func<DecimalIndicatorInput>> decimalIndicator = null, Expression<Func<PayloadCharacterSetInput>> payloadCharacterSet = null, Expression<Func<bool>> preserveInterchange = null, Expression<Func<bool>> suspendInterchangeOnError = null)
        {
            var __workflow_body = WorkflowExpression.Compile(body, nameof(body), required: true);
            var __workflow_componentSeparator = WorkflowExpression.Compile(componentSeparator, nameof(componentSeparator), required: false);
            var __workflow_dataElementSeparator = WorkflowExpression.Compile(dataElementSeparator, nameof(dataElementSeparator), required: false);
            var __workflow_releaseIndicator = WorkflowExpression.Compile(releaseIndicator, nameof(releaseIndicator), required: false);
            var __workflow_repetitionSeparator = WorkflowExpression.Compile(repetitionSeparator, nameof(repetitionSeparator), required: false);
            var __workflow_segmentTerminator = WorkflowExpression.Compile(segmentTerminator, nameof(segmentTerminator), required: false);
            var __workflow_segmentTerminatorSuffix = WorkflowExpression.Compile(segmentTerminatorSuffix, nameof(segmentTerminatorSuffix), required: false);
            var __workflow_decimalIndicator = WorkflowExpression.Compile(decimalIndicator, nameof(decimalIndicator), required: false);
            var __workflow_payloadCharacterSet = WorkflowExpression.Compile(payloadCharacterSet, nameof(payloadCharacterSet), required: false);
            var __workflow_preserveInterchange = WorkflowExpression.Compile(preserveInterchange, nameof(preserveInterchange), required: false);
            var __workflow_suspendInterchangeOnError = WorkflowExpression.Compile(suspendInterchangeOnError, nameof(suspendInterchangeOnError), required: false);
            return new DeferredBodyAction<EdiDecodeResponseEdifactDecodeResponseEdifactAcknowledgement, ApiConnectionActionConfiguration>(() =>
            {
                var apiCallPath = "/decode";
                var apiCallHttpMethod = "post";
                var callPayload = new ApiConnectionActionInput(apiCallPath, apiCallHttpMethod, connectionId);
                callPayload.Queries["componentSeparator"] = Convert.ToString(58);
                if (__workflow_componentSeparator != null)
                    callPayload.Queries["componentSeparator"] = ExpressionConverter.Convert(__workflow_componentSeparator);
                callPayload.Queries["dataElementSeparator"] = Convert.ToString(43);
                if (__workflow_dataElementSeparator != null)
                    callPayload.Queries["dataElementSeparator"] = ExpressionConverter.Convert(__workflow_dataElementSeparator);
                callPayload.Queries["releaseIndicator"] = Convert.ToString(63);
                if (__workflow_releaseIndicator != null)
                    callPayload.Queries["releaseIndicator"] = ExpressionConverter.Convert(__workflow_releaseIndicator);
                callPayload.Queries["repetitionSeparator"] = Convert.ToString(42);
                if (__workflow_repetitionSeparator != null)
                    callPayload.Queries["repetitionSeparator"] = ExpressionConverter.Convert(__workflow_repetitionSeparator);
                callPayload.Queries["segmentTerminator"] = Convert.ToString(39);
                if (__workflow_segmentTerminator != null)
                    callPayload.Queries["segmentTerminator"] = ExpressionConverter.Convert(__workflow_segmentTerminator);
                callPayload.Queries["segmentTerminatorSuffix"] = Convert.ToString("None");
                if (__workflow_segmentTerminatorSuffix != null)
                    callPayload.Queries["segmentTerminatorSuffix"] = ExpressionConverter.Convert(__workflow_segmentTerminatorSuffix);
                callPayload.Queries["decimalIndicator"] = Convert.ToString("Comma");
                if (__workflow_decimalIndicator != null)
                    callPayload.Queries["decimalIndicator"] = ExpressionConverter.Convert(__workflow_decimalIndicator);
                callPayload.Queries["payloadCharacterSet"] = Convert.ToString("Legacy");
                if (__workflow_payloadCharacterSet != null)
                    callPayload.Queries["payloadCharacterSet"] = ExpressionConverter.Convert(__workflow_payloadCharacterSet);
                if (__workflow_preserveInterchange != null)
                    callPayload.Queries["preserveInterchange"] = ExpressionConverter.Convert(__workflow_preserveInterchange);
                if (__workflow_suspendInterchangeOnError != null)
                    callPayload.Queries["suspendInterchangeOnError"] = ExpressionConverter.Convert(__workflow_suspendInterchangeOnError);
                callPayload.Body = ExpressionConverter.ConvertO(__workflow_body);
                return new ApiConnectionAction<EdiDecodeResponseEdifactDecodeResponseEdifactAcknowledgement>(callPayload);
            });
        }

        [ConnectorOperation(Type = ConnectorType.ApiManagement, ConnectorName = "edifact")]
        public IBodyWorkflowAction<EdiAgreementProperties, ApiConnectionActionConfiguration> ResolveAgreement(Expression<Func<string>> body, Expression<Func<int>> componentSeparator = null, Expression<Func<int>> dataElementSeparator = null, Expression<Func<int>> releaseIndicator = null, Expression<Func<int>> repetitionSeparator = null, Expression<Func<int>> segmentTerminator = null, Expression<Func<SegmentTerminatorSuffixInput>> segmentTerminatorSuffix = null, Expression<Func<DecimalIndicatorInput>> decimalIndicator = null)
        {
            var __workflow_body = WorkflowExpression.Compile(body, nameof(body), required: true);
            var __workflow_componentSeparator = WorkflowExpression.Compile(componentSeparator, nameof(componentSeparator), required: false);
            var __workflow_dataElementSeparator = WorkflowExpression.Compile(dataElementSeparator, nameof(dataElementSeparator), required: false);
            var __workflow_releaseIndicator = WorkflowExpression.Compile(releaseIndicator, nameof(releaseIndicator), required: false);
            var __workflow_repetitionSeparator = WorkflowExpression.Compile(repetitionSeparator, nameof(repetitionSeparator), required: false);
            var __workflow_segmentTerminator = WorkflowExpression.Compile(segmentTerminator, nameof(segmentTerminator), required: false);
            var __workflow_segmentTerminatorSuffix = WorkflowExpression.Compile(segmentTerminatorSuffix, nameof(segmentTerminatorSuffix), required: false);
            var __workflow_decimalIndicator = WorkflowExpression.Compile(decimalIndicator, nameof(decimalIndicator), required: false);
            return new DeferredBodyAction<EdiAgreementProperties, ApiConnectionActionConfiguration>(() =>
            {
                var apiCallPath = "/resolveAgreement";
                var apiCallHttpMethod = "post";
                var callPayload = new ApiConnectionActionInput(apiCallPath, apiCallHttpMethod, connectionId);
                callPayload.Queries["componentSeparator"] = Convert.ToString(58);
                if (__workflow_componentSeparator != null)
                    callPayload.Queries["componentSeparator"] = ExpressionConverter.Convert(__workflow_componentSeparator);
                callPayload.Queries["dataElementSeparator"] = Convert.ToString(43);
                if (__workflow_dataElementSeparator != null)
                    callPayload.Queries["dataElementSeparator"] = ExpressionConverter.Convert(__workflow_dataElementSeparator);
                callPayload.Queries["releaseIndicator"] = Convert.ToString(63);
                if (__workflow_releaseIndicator != null)
                    callPayload.Queries["releaseIndicator"] = ExpressionConverter.Convert(__workflow_releaseIndicator);
                callPayload.Queries["repetitionSeparator"] = Convert.ToString(42);
                if (__workflow_repetitionSeparator != null)
                    callPayload.Queries["repetitionSeparator"] = ExpressionConverter.Convert(__workflow_repetitionSeparator);
                callPayload.Queries["segmentTerminator"] = Convert.ToString(39);
                if (__workflow_segmentTerminator != null)
                    callPayload.Queries["segmentTerminator"] = ExpressionConverter.Convert(__workflow_segmentTerminator);
                callPayload.Queries["segmentTerminatorSuffix"] = Convert.ToString("None");
                if (__workflow_segmentTerminatorSuffix != null)
                    callPayload.Queries["segmentTerminatorSuffix"] = ExpressionConverter.Convert(__workflow_segmentTerminatorSuffix);
                callPayload.Queries["decimalIndicator"] = Convert.ToString("Comma");
                if (__workflow_decimalIndicator != null)
                    callPayload.Queries["decimalIndicator"] = ExpressionConverter.Convert(__workflow_decimalIndicator);
                callPayload.Body = ExpressionConverter.ConvertO(__workflow_body);
                return new ApiConnectionAction<EdiAgreementProperties>(callPayload);
            });
        }

        [ConnectorOperation(Type = ConnectorType.ApiManagement, ConnectorName = "edifact")]
        public IBodyWorkflowAction<EdifactEncodeResponse, ApiConnectionActionConfiguration> EncodeResolveByAgreementName(Expression<Func<string>> agreementName, Expression<Func<string>> body, Expression<Func<int>> dataElementSeparator = null, Expression<Func<int>> releaseIndicator = null, Expression<Func<int>> componentSeparator = null, Expression<Func<int>> repetitionSeparator = null, Expression<Func<int>> segmentTerminator = null, Expression<Func<SegmentTerminatorSuffixInput>> segmentTerminatorSuffix = null, Expression<Func<DecimalIndicatorInput>> decimalIndicator = null)
        {
            var __workflow_agreementName = WorkflowExpression.Compile(agreementName, nameof(agreementName), required: true);
            var __workflow_body = WorkflowExpression.Compile(body, nameof(body), required: true);
            var __workflow_dataElementSeparator = WorkflowExpression.Compile(dataElementSeparator, nameof(dataElementSeparator), required: false);
            var __workflow_releaseIndicator = WorkflowExpression.Compile(releaseIndicator, nameof(releaseIndicator), required: false);
            var __workflow_componentSeparator = WorkflowExpression.Compile(componentSeparator, nameof(componentSeparator), required: false);
            var __workflow_repetitionSeparator = WorkflowExpression.Compile(repetitionSeparator, nameof(repetitionSeparator), required: false);
            var __workflow_segmentTerminator = WorkflowExpression.Compile(segmentTerminator, nameof(segmentTerminator), required: false);
            var __workflow_segmentTerminatorSuffix = WorkflowExpression.Compile(segmentTerminatorSuffix, nameof(segmentTerminatorSuffix), required: false);
            var __workflow_decimalIndicator = WorkflowExpression.Compile(decimalIndicator, nameof(decimalIndicator), required: false);
            return new DeferredBodyAction<EdifactEncodeResponse, ApiConnectionActionConfiguration>(() =>
            {
                var apiCallPath = "/encode/resolvebyname";
                var apiCallHttpMethod = "post";
                var callPayload = new ApiConnectionActionInput(apiCallPath, apiCallHttpMethod, connectionId);
                callPayload.Queries["agreementName"] = ExpressionConverter.Convert(__workflow_agreementName);
                if (__workflow_dataElementSeparator != null)
                    callPayload.Queries["dataElementSeparator"] = ExpressionConverter.Convert(__workflow_dataElementSeparator);
                if (__workflow_releaseIndicator != null)
                    callPayload.Queries["releaseIndicator"] = ExpressionConverter.Convert(__workflow_releaseIndicator);
                if (__workflow_componentSeparator != null)
                    callPayload.Queries["componentSeparator"] = ExpressionConverter.Convert(__workflow_componentSeparator);
                if (__workflow_repetitionSeparator != null)
                    callPayload.Queries["repetitionSeparator"] = ExpressionConverter.Convert(__workflow_repetitionSeparator);
                if (__workflow_segmentTerminator != null)
                    callPayload.Queries["segmentTerminator"] = ExpressionConverter.Convert(__workflow_segmentTerminator);
                if (__workflow_segmentTerminatorSuffix != null)
                    callPayload.Queries["segmentTerminatorSuffix"] = ExpressionConverter.Convert(__workflow_segmentTerminatorSuffix);
                if (__workflow_decimalIndicator != null)
                    callPayload.Queries["decimalIndicator"] = ExpressionConverter.Convert(__workflow_decimalIndicator);
                callPayload.Body = ExpressionConverter.ConvertO(__workflow_body);
                return new ApiConnectionAction<EdifactEncodeResponse>(callPayload);
            });
        }

        [ConnectorOperation(Type = ConnectorType.ApiManagement, ConnectorName = "edifact")]
        public IBodyWorkflowAction<EdifactEncodeV2Response, ApiConnectionActionConfiguration> EncodeV2ResolveByAgreementName(Expression<Func<string>> agreementName, Expression<Func<string>> body, Expression<Func<int>> dataElementSeparator = null, Expression<Func<int>> releaseIndicator = null, Expression<Func<int>> componentSeparator = null, Expression<Func<int>> repetitionSeparator = null, Expression<Func<int>> segmentTerminator = null, Expression<Func<SegmentTerminatorSuffixInput>> segmentTerminatorSuffix = null, Expression<Func<DecimalIndicatorInput>> decimalIndicator = null)
        {
            var __workflow_agreementName = WorkflowExpression.Compile(agreementName, nameof(agreementName), required: true);
            var __workflow_body = WorkflowExpression.Compile(body, nameof(body), required: true);
            var __workflow_dataElementSeparator = WorkflowExpression.Compile(dataElementSeparator, nameof(dataElementSeparator), required: false);
            var __workflow_releaseIndicator = WorkflowExpression.Compile(releaseIndicator, nameof(releaseIndicator), required: false);
            var __workflow_componentSeparator = WorkflowExpression.Compile(componentSeparator, nameof(componentSeparator), required: false);
            var __workflow_repetitionSeparator = WorkflowExpression.Compile(repetitionSeparator, nameof(repetitionSeparator), required: false);
            var __workflow_segmentTerminator = WorkflowExpression.Compile(segmentTerminator, nameof(segmentTerminator), required: false);
            var __workflow_segmentTerminatorSuffix = WorkflowExpression.Compile(segmentTerminatorSuffix, nameof(segmentTerminatorSuffix), required: false);
            var __workflow_decimalIndicator = WorkflowExpression.Compile(decimalIndicator, nameof(decimalIndicator), required: false);
            return new DeferredBodyAction<EdifactEncodeV2Response, ApiConnectionActionConfiguration>(() =>
            {
                var apiCallPath = "/EncodeV2/ResolveByName";
                var apiCallHttpMethod = "post";
                var callPayload = new ApiConnectionActionInput(apiCallPath, apiCallHttpMethod, connectionId);
                callPayload.Queries["agreementName"] = ExpressionConverter.Convert(__workflow_agreementName);
                if (__workflow_dataElementSeparator != null)
                    callPayload.Queries["dataElementSeparator"] = ExpressionConverter.Convert(__workflow_dataElementSeparator);
                if (__workflow_releaseIndicator != null)
                    callPayload.Queries["releaseIndicator"] = ExpressionConverter.Convert(__workflow_releaseIndicator);
                if (__workflow_componentSeparator != null)
                    callPayload.Queries["componentSeparator"] = ExpressionConverter.Convert(__workflow_componentSeparator);
                if (__workflow_repetitionSeparator != null)
                    callPayload.Queries["repetitionSeparator"] = ExpressionConverter.Convert(__workflow_repetitionSeparator);
                if (__workflow_segmentTerminator != null)
                    callPayload.Queries["segmentTerminator"] = ExpressionConverter.Convert(__workflow_segmentTerminator);
                if (__workflow_segmentTerminatorSuffix != null)
                    callPayload.Queries["segmentTerminatorSuffix"] = ExpressionConverter.Convert(__workflow_segmentTerminatorSuffix);
                if (__workflow_decimalIndicator != null)
                    callPayload.Queries["decimalIndicator"] = ExpressionConverter.Convert(__workflow_decimalIndicator);
                callPayload.Body = ExpressionConverter.ConvertO(__workflow_body);
                return new ApiConnectionAction<EdifactEncodeV2Response>(callPayload);
            });
        }

        [ConnectorOperation(Type = ConnectorType.ApiManagement, ConnectorName = "edifact")]
        public IBodyWorkflowAction<EdifactBatchEncodeResponse, ApiConnectionActionConfiguration> BatchEncodeResolveByAgreementName(Expression<Func<string>> agreementName, Expression<Func<MessagesToBatchInput>> messagesToBatch, Expression<Func<int>> dataElementSeparator = null, Expression<Func<int>> releaseIndicator = null, Expression<Func<int>> componentSeparator = null, Expression<Func<int>> repetitionSeparator = null, Expression<Func<int>> segmentTerminator = null, Expression<Func<SegmentTerminatorSuffixInput>> segmentTerminatorSuffix = null, Expression<Func<DecimalIndicatorInput>> decimalIndicator = null)
        {
            var __workflow_agreementName = WorkflowExpression.Compile(agreementName, nameof(agreementName), required: true);
            var __workflow_messagesToBatch = WorkflowExpression.Compile(messagesToBatch, nameof(messagesToBatch), required: true);
            var __workflow_dataElementSeparator = WorkflowExpression.Compile(dataElementSeparator, nameof(dataElementSeparator), required: false);
            var __workflow_releaseIndicator = WorkflowExpression.Compile(releaseIndicator, nameof(releaseIndicator), required: false);
            var __workflow_componentSeparator = WorkflowExpression.Compile(componentSeparator, nameof(componentSeparator), required: false);
            var __workflow_repetitionSeparator = WorkflowExpression.Compile(repetitionSeparator, nameof(repetitionSeparator), required: false);
            var __workflow_segmentTerminator = WorkflowExpression.Compile(segmentTerminator, nameof(segmentTerminator), required: false);
            var __workflow_segmentTerminatorSuffix = WorkflowExpression.Compile(segmentTerminatorSuffix, nameof(segmentTerminatorSuffix), required: false);
            var __workflow_decimalIndicator = WorkflowExpression.Compile(decimalIndicator, nameof(decimalIndicator), required: false);
            return new DeferredBodyAction<EdifactBatchEncodeResponse, ApiConnectionActionConfiguration>(() =>
            {
                var apiCallPath = "/Encode/Batch/ResolveByName";
                var apiCallHttpMethod = "post";
                var callPayload = new ApiConnectionActionInput(apiCallPath, apiCallHttpMethod, connectionId);
                callPayload.Queries["agreementName"] = ExpressionConverter.Convert(__workflow_agreementName);
                if (__workflow_dataElementSeparator != null)
                    callPayload.Queries["dataElementSeparator"] = ExpressionConverter.Convert(__workflow_dataElementSeparator);
                if (__workflow_releaseIndicator != null)
                    callPayload.Queries["releaseIndicator"] = ExpressionConverter.Convert(__workflow_releaseIndicator);
                if (__workflow_componentSeparator != null)
                    callPayload.Queries["componentSeparator"] = ExpressionConverter.Convert(__workflow_componentSeparator);
                if (__workflow_repetitionSeparator != null)
                    callPayload.Queries["repetitionSeparator"] = ExpressionConverter.Convert(__workflow_repetitionSeparator);
                if (__workflow_segmentTerminator != null)
                    callPayload.Queries["segmentTerminator"] = ExpressionConverter.Convert(__workflow_segmentTerminator);
                if (__workflow_segmentTerminatorSuffix != null)
                    callPayload.Queries["segmentTerminatorSuffix"] = ExpressionConverter.Convert(__workflow_segmentTerminatorSuffix);
                if (__workflow_decimalIndicator != null)
                    callPayload.Queries["decimalIndicator"] = ExpressionConverter.Convert(__workflow_decimalIndicator);
                callPayload.Body = ExpressionConverter.ConvertO(__workflow_messagesToBatch);
                return new ApiConnectionAction<EdifactBatchEncodeResponse>(callPayload);
            });
        }

        [ConnectorOperation(Type = ConnectorType.ApiManagement, ConnectorName = "edifact")]
        public IBodyWorkflowAction<EdifactBatchEncodeResponse, ApiConnectionActionConfiguration> BatchEncodeResolveByPartnerIdentities(Expression<Func<string>> senderIdentifier, Expression<Func<string>> senderQualifier, Expression<Func<string>> receiverIdentifier, Expression<Func<string>> receiverQualifier, Expression<Func<MessagesToBatchInput>> messagesToBatch, Expression<Func<int>> dataElementSeparator = null, Expression<Func<int>> releaseIndicator = null, Expression<Func<int>> componentSeparator = null, Expression<Func<int>> repetitionSeparator = null, Expression<Func<int>> segmentTerminator = null, Expression<Func<SegmentTerminatorSuffixInput>> segmentTerminatorSuffix = null, Expression<Func<DecimalIndicatorInput>> decimalIndicator = null)
        {
            var __workflow_senderIdentifier = WorkflowExpression.Compile(senderIdentifier, nameof(senderIdentifier), required: true);
            var __workflow_senderQualifier = WorkflowExpression.Compile(senderQualifier, nameof(senderQualifier), required: true);
            var __workflow_receiverIdentifier = WorkflowExpression.Compile(receiverIdentifier, nameof(receiverIdentifier), required: true);
            var __workflow_receiverQualifier = WorkflowExpression.Compile(receiverQualifier, nameof(receiverQualifier), required: true);
            var __workflow_messagesToBatch = WorkflowExpression.Compile(messagesToBatch, nameof(messagesToBatch), required: true);
            var __workflow_dataElementSeparator = WorkflowExpression.Compile(dataElementSeparator, nameof(dataElementSeparator), required: false);
            var __workflow_releaseIndicator = WorkflowExpression.Compile(releaseIndicator, nameof(releaseIndicator), required: false);
            var __workflow_componentSeparator = WorkflowExpression.Compile(componentSeparator, nameof(componentSeparator), required: false);
            var __workflow_repetitionSeparator = WorkflowExpression.Compile(repetitionSeparator, nameof(repetitionSeparator), required: false);
            var __workflow_segmentTerminator = WorkflowExpression.Compile(segmentTerminator, nameof(segmentTerminator), required: false);
            var __workflow_segmentTerminatorSuffix = WorkflowExpression.Compile(segmentTerminatorSuffix, nameof(segmentTerminatorSuffix), required: false);
            var __workflow_decimalIndicator = WorkflowExpression.Compile(decimalIndicator, nameof(decimalIndicator), required: false);
            return new DeferredBodyAction<EdifactBatchEncodeResponse, ApiConnectionActionConfiguration>(() =>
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
                if (__workflow_releaseIndicator != null)
                    callPayload.Queries["releaseIndicator"] = ExpressionConverter.Convert(__workflow_releaseIndicator);
                if (__workflow_componentSeparator != null)
                    callPayload.Queries["componentSeparator"] = ExpressionConverter.Convert(__workflow_componentSeparator);
                if (__workflow_repetitionSeparator != null)
                    callPayload.Queries["repetitionSeparator"] = ExpressionConverter.Convert(__workflow_repetitionSeparator);
                if (__workflow_segmentTerminator != null)
                    callPayload.Queries["segmentTerminator"] = ExpressionConverter.Convert(__workflow_segmentTerminator);
                if (__workflow_segmentTerminatorSuffix != null)
                    callPayload.Queries["segmentTerminatorSuffix"] = ExpressionConverter.Convert(__workflow_segmentTerminatorSuffix);
                if (__workflow_decimalIndicator != null)
                    callPayload.Queries["decimalIndicator"] = ExpressionConverter.Convert(__workflow_decimalIndicator);
                callPayload.Body = ExpressionConverter.ConvertO(__workflow_messagesToBatch);
                return new ApiConnectionAction<EdifactBatchEncodeResponse>(callPayload);
            });
        }

        [ConnectorOperation(Type = ConnectorType.ApiManagement, ConnectorName = "edifact")]
        public IBodyWorkflowAction<EdifactEncodeResponse, ApiConnectionActionConfiguration> EncodeResolveByPartnerIdentities(Expression<Func<string>> senderIdentifier, Expression<Func<string>> receiverIdentifier, Expression<Func<string>> body, Expression<Func<string>> senderQualifier = null, Expression<Func<string>> receiverQualifier = null, Expression<Func<int>> dataElementSeparator = null, Expression<Func<int>> releaseIndicator = null, Expression<Func<int>> componentSeparator = null, Expression<Func<int>> repetitionSeparator = null, Expression<Func<int>> segmentTerminator = null, Expression<Func<SegmentTerminatorSuffixInput>> segmentTerminatorSuffix = null, Expression<Func<DecimalIndicatorInput>> decimalIndicator = null)
        {
            var __workflow_senderIdentifier = WorkflowExpression.Compile(senderIdentifier, nameof(senderIdentifier), required: true);
            var __workflow_receiverIdentifier = WorkflowExpression.Compile(receiverIdentifier, nameof(receiverIdentifier), required: true);
            var __workflow_body = WorkflowExpression.Compile(body, nameof(body), required: true);
            var __workflow_senderQualifier = WorkflowExpression.Compile(senderQualifier, nameof(senderQualifier), required: false);
            var __workflow_receiverQualifier = WorkflowExpression.Compile(receiverQualifier, nameof(receiverQualifier), required: false);
            var __workflow_dataElementSeparator = WorkflowExpression.Compile(dataElementSeparator, nameof(dataElementSeparator), required: false);
            var __workflow_releaseIndicator = WorkflowExpression.Compile(releaseIndicator, nameof(releaseIndicator), required: false);
            var __workflow_componentSeparator = WorkflowExpression.Compile(componentSeparator, nameof(componentSeparator), required: false);
            var __workflow_repetitionSeparator = WorkflowExpression.Compile(repetitionSeparator, nameof(repetitionSeparator), required: false);
            var __workflow_segmentTerminator = WorkflowExpression.Compile(segmentTerminator, nameof(segmentTerminator), required: false);
            var __workflow_segmentTerminatorSuffix = WorkflowExpression.Compile(segmentTerminatorSuffix, nameof(segmentTerminatorSuffix), required: false);
            var __workflow_decimalIndicator = WorkflowExpression.Compile(decimalIndicator, nameof(decimalIndicator), required: false);
            return new DeferredBodyAction<EdifactEncodeResponse, ApiConnectionActionConfiguration>(() =>
            {
                var apiCallPath = "/encode/resolvebyidentities";
                var apiCallHttpMethod = "post";
                var callPayload = new ApiConnectionActionInput(apiCallPath, apiCallHttpMethod, connectionId);
                callPayload.Queries["senderIdentifier"] = ExpressionConverter.Convert(__workflow_senderIdentifier);
                callPayload.Queries["receiverIdentifier"] = ExpressionConverter.Convert(__workflow_receiverIdentifier);
                if (__workflow_senderQualifier != null)
                    callPayload.Queries["senderQualifier"] = ExpressionConverter.Convert(__workflow_senderQualifier);
                if (__workflow_receiverQualifier != null)
                    callPayload.Queries["receiverQualifier"] = ExpressionConverter.Convert(__workflow_receiverQualifier);
                if (__workflow_dataElementSeparator != null)
                    callPayload.Queries["dataElementSeparator"] = ExpressionConverter.Convert(__workflow_dataElementSeparator);
                if (__workflow_releaseIndicator != null)
                    callPayload.Queries["releaseIndicator"] = ExpressionConverter.Convert(__workflow_releaseIndicator);
                if (__workflow_componentSeparator != null)
                    callPayload.Queries["componentSeparator"] = ExpressionConverter.Convert(__workflow_componentSeparator);
                if (__workflow_repetitionSeparator != null)
                    callPayload.Queries["repetitionSeparator"] = ExpressionConverter.Convert(__workflow_repetitionSeparator);
                if (__workflow_segmentTerminator != null)
                    callPayload.Queries["segmentTerminator"] = ExpressionConverter.Convert(__workflow_segmentTerminator);
                if (__workflow_segmentTerminatorSuffix != null)
                    callPayload.Queries["segmentTerminatorSuffix"] = ExpressionConverter.Convert(__workflow_segmentTerminatorSuffix);
                if (__workflow_decimalIndicator != null)
                    callPayload.Queries["decimalIndicator"] = ExpressionConverter.Convert(__workflow_decimalIndicator);
                callPayload.Body = ExpressionConverter.ConvertO(__workflow_body);
                return new ApiConnectionAction<EdifactEncodeResponse>(callPayload);
            });
        }

        [ConnectorOperation(Type = ConnectorType.ApiManagement, ConnectorName = "edifact")]
        public IBodyWorkflowAction<EdifactEncodeV2Response, ApiConnectionActionConfiguration> EncodeV2ResolveByPartnerIdentities(Expression<Func<string>> senderIdentifier, Expression<Func<string>> receiverIdentifier, Expression<Func<string>> body, Expression<Func<string>> senderQualifier = null, Expression<Func<string>> receiverQualifier = null, Expression<Func<int>> dataElementSeparator = null, Expression<Func<int>> releaseIndicator = null, Expression<Func<int>> componentSeparator = null, Expression<Func<int>> repetitionSeparator = null, Expression<Func<int>> segmentTerminator = null, Expression<Func<SegmentTerminatorSuffixInput>> segmentTerminatorSuffix = null, Expression<Func<DecimalIndicatorInput>> decimalIndicator = null)
        {
            var __workflow_senderIdentifier = WorkflowExpression.Compile(senderIdentifier, nameof(senderIdentifier), required: true);
            var __workflow_receiverIdentifier = WorkflowExpression.Compile(receiverIdentifier, nameof(receiverIdentifier), required: true);
            var __workflow_body = WorkflowExpression.Compile(body, nameof(body), required: true);
            var __workflow_senderQualifier = WorkflowExpression.Compile(senderQualifier, nameof(senderQualifier), required: false);
            var __workflow_receiverQualifier = WorkflowExpression.Compile(receiverQualifier, nameof(receiverQualifier), required: false);
            var __workflow_dataElementSeparator = WorkflowExpression.Compile(dataElementSeparator, nameof(dataElementSeparator), required: false);
            var __workflow_releaseIndicator = WorkflowExpression.Compile(releaseIndicator, nameof(releaseIndicator), required: false);
            var __workflow_componentSeparator = WorkflowExpression.Compile(componentSeparator, nameof(componentSeparator), required: false);
            var __workflow_repetitionSeparator = WorkflowExpression.Compile(repetitionSeparator, nameof(repetitionSeparator), required: false);
            var __workflow_segmentTerminator = WorkflowExpression.Compile(segmentTerminator, nameof(segmentTerminator), required: false);
            var __workflow_segmentTerminatorSuffix = WorkflowExpression.Compile(segmentTerminatorSuffix, nameof(segmentTerminatorSuffix), required: false);
            var __workflow_decimalIndicator = WorkflowExpression.Compile(decimalIndicator, nameof(decimalIndicator), required: false);
            return new DeferredBodyAction<EdifactEncodeV2Response, ApiConnectionActionConfiguration>(() =>
            {
                var apiCallPath = "/EncodeV2/ResolveByIdentities";
                var apiCallHttpMethod = "post";
                var callPayload = new ApiConnectionActionInput(apiCallPath, apiCallHttpMethod, connectionId);
                callPayload.Queries["senderIdentifier"] = ExpressionConverter.Convert(__workflow_senderIdentifier);
                callPayload.Queries["receiverIdentifier"] = ExpressionConverter.Convert(__workflow_receiverIdentifier);
                if (__workflow_senderQualifier != null)
                    callPayload.Queries["senderQualifier"] = ExpressionConverter.Convert(__workflow_senderQualifier);
                if (__workflow_receiverQualifier != null)
                    callPayload.Queries["receiverQualifier"] = ExpressionConverter.Convert(__workflow_receiverQualifier);
                if (__workflow_dataElementSeparator != null)
                    callPayload.Queries["dataElementSeparator"] = ExpressionConverter.Convert(__workflow_dataElementSeparator);
                if (__workflow_releaseIndicator != null)
                    callPayload.Queries["releaseIndicator"] = ExpressionConverter.Convert(__workflow_releaseIndicator);
                if (__workflow_componentSeparator != null)
                    callPayload.Queries["componentSeparator"] = ExpressionConverter.Convert(__workflow_componentSeparator);
                if (__workflow_repetitionSeparator != null)
                    callPayload.Queries["repetitionSeparator"] = ExpressionConverter.Convert(__workflow_repetitionSeparator);
                if (__workflow_segmentTerminator != null)
                    callPayload.Queries["segmentTerminator"] = ExpressionConverter.Convert(__workflow_segmentTerminator);
                if (__workflow_segmentTerminatorSuffix != null)
                    callPayload.Queries["segmentTerminatorSuffix"] = ExpressionConverter.Convert(__workflow_segmentTerminatorSuffix);
                if (__workflow_decimalIndicator != null)
                    callPayload.Queries["decimalIndicator"] = ExpressionConverter.Convert(__workflow_decimalIndicator);
                callPayload.Body = ExpressionConverter.ConvertO(__workflow_body);
                return new ApiConnectionAction<EdifactEncodeV2Response>(callPayload);
            });
        }
    }

    public class EdifactTriggers([ConnectionName] string connectionId)
    {
        [ConnectorOperation(Type = ConnectorType.ApiManagement, ConnectorName = "edifact")]
        public IBodyWorkflowTrigger<OnModifiedControlNumberReplicableControlNumberContentResponse[], ApiConnectionPollingTriggerConfiguration> OnModifiedControlNumber(Expression<Func<string>> startSyncTime = null)
        {
            var __workflow_startSyncTime = WorkflowExpression.Compile(startSyncTime, nameof(startSyncTime), required: false);
            return new DeferredBodyTrigger<OnModifiedControlNumberReplicableControlNumberContentResponse[], ApiConnectionPollingTriggerConfiguration>(() =>
            {
                var apiCallPath = "/triggers/onmodifiedcontrolnumber";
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

    public class EdiDecodeResponseEdifactDecodeResponseEdifactAcknowledgement
    {
        public string InterchangeControlNumber { get; set; }
        public string[] GroupControlNumbers { get; set; }
        public EdifactDecodeResponse[] GoodMessages { get; set; }
        public EdifactDecodeResponse[] BadMessages { get; set; }
        public EdifactAcknowledgement[] GeneratedAcks { get; set; }
        public EdifactAcknowledgement[] ReceivedAcks { get; set; }
        public string AgreementName { get; set; }
        public string GuestPartnerName { get; set; }
        public string HostPartnerName { get; set; }
        public string ReceiverIdentifier { get; set; }
        public string ReceiverQualifier { get; set; }
        public string SenderIdentifier { get; set; }
        public string SenderQualifier { get; set; }
    }

    public class EdifactDecodeResponse
    {
        [JsonProperty("UNA_Segment")]
        public string UnaSegment { get; set; }

        [JsonProperty("UNB")]
        public EdifactInterchangeHeaders Unb { get; set; }

        [JsonProperty("UNG")]
        public EdifactGroupHeaders Ung { get; set; }

        [JsonProperty("UNH")]
        public EdifactMessageHeaders Unh { get; set; }
        public int DecimalPointIndicator { get; set; }
        public int RepetitionSeparator { get; set; }
        public int EscapeCharacter { get; set; }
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

    public class EdifactInterchangeHeaders
    {
        [JsonProperty("UNB_Segment")]
        public string UnbSegment { get; set; }

        [JsonProperty("UNB2.1")]
        public string Unb21 { get; set; }

        [JsonProperty("UNB2.2")]
        public string Unb22 { get; set; }

        [JsonProperty("UNB2.3")]
        public string Unb23 { get; set; }

        [JsonProperty("UNB2.4")]
        public string Unb24 { get; set; }

        [JsonProperty("UNB3.1")]
        public string Unb31 { get; set; }

        [JsonProperty("UNB3.2")]
        public string Unb32 { get; set; }

        [JsonProperty("UNB3.3")]
        public string Unb33 { get; set; }

        [JsonProperty("UNB3.4")]
        public string Unb34 { get; set; }

        [JsonProperty("UNB11")]
        public string Unb11 { get; set; }
    }

    public class EdifactGroupHeaders
    {
        [JsonProperty("UNG_Segment")]
        public string UngSegment { get; set; }

        [JsonProperty("UNG1")]
        public string Ung1 { get; set; }

        [JsonProperty("UNG2.1")]
        public string Ung21 { get; set; }

        [JsonProperty("UNG2.2")]
        public string Ung22 { get; set; }

        [JsonProperty("UNG3.1")]
        public string Ung31 { get; set; }

        [JsonProperty("UNG3.2")]
        public string Ung32 { get; set; }

        [JsonProperty("UNG4.1")]
        public string Ung41 { get; set; }

        [JsonProperty("UNG4.2")]
        public string Ung42 { get; set; }

        [JsonProperty("UNG5")]
        public string Ung5 { get; set; }

        [JsonProperty("UNG6")]
        public string Ung6 { get; set; }

        [JsonProperty("UNG7.1")]
        public string Ung71 { get; set; }

        [JsonProperty("UNG7.2")]
        public string Ung72 { get; set; }

        [JsonProperty("UNG7.3")]
        public string Ung73 { get; set; }
    }

    public class EdifactMessageHeaders
    {
        [JsonProperty("UNH1")]
        public string Unh1 { get; set; }

        [JsonProperty("UNH2.1")]
        public string Unh21 { get; set; }

        [JsonProperty("UNH2.2")]
        public string Unh22 { get; set; }

        [JsonProperty("UNH2.3")]
        public string Unh23 { get; set; }

        [JsonProperty("UNH2.4")]
        public string Unh24 { get; set; }

        [JsonProperty("UNH2.5")]
        public string Unh25 { get; set; }

        [JsonProperty("UNH2.6")]
        public string Unh26 { get; set; }

        [JsonProperty("UNH2.7")]
        public string Unh27 { get; set; }
    }

    public class EdifactAcknowledgement
    {
        public EdifactFunctionalAcknowledgement Acknowledgement { get; set; }
        public string AckPayload { get; set; }
        public bool IsFunctionalAck { get; set; }
        public bool IsTechnicalAck { get; set; }
        public bool TechnicalAckExpected { get; set; }
        public bool FunctionalAckExpected { get; set; }
        public string MessageType { get; set; }
    }

    public class EdifactFunctionalAcknowledgement
    {
        public SG1Loop SG1Loop { get; set; }
        public SG3Loop[] SG3Loop { get; set; }

        [JsonProperty("UNH1")]
        public string Unh1 { get; set; }

        [JsonProperty("UNH2.1")]
        public string Unh21 { get; set; }

        [JsonProperty("UNH2.2")]
        public string Unh22 { get; set; }

        [JsonProperty("UNH2.3")]
        public string Unh23 { get; set; }

        [JsonProperty("UNH2.4")]
        public string Unh24 { get; set; }

        [JsonProperty("UCI")]
        public UciSegment Uci { get; set; }

        [JsonProperty("UNT1")]
        public string Unt1 { get; set; }

        [JsonProperty("UNT2")]
        public string Unt2 { get; set; }
    }

    public class SG1Loop
    {
        [JsonProperty("UCM1")]
        public string Ucm1 { get; set; }

        [JsonProperty("UCM2")]
        public EdifactMessageIdentification Ucm2 { get; set; }

        [JsonProperty("UCM3")]
        public string Ucm3 { get; set; }

        [JsonProperty("UCM4")]
        public string Ucm4 { get; set; }

        [JsonProperty("UCM5")]
        public string Ucm5 { get; set; }

        [JsonProperty("UCM6")]
        public EdifactDataElementIdentification Ucm6 { get; set; }
        public EdifactTransactionSetErrorDetails[] SG2Loop { get; set; }
    }

    public class EdifactMessageIdentification
    {
        [JsonProperty("UCM2.1")]
        public string Ucm21 { get; set; }

        [JsonProperty("UCM2.2")]
        public string Ucm22 { get; set; }

        [JsonProperty("UCM2.3")]
        public string Ucm23 { get; set; }

        [JsonProperty("UCM2.4")]
        public string Ucm24 { get; set; }
    }

    public class EdifactDataElementIdentification
    {
        public int DataElementPosition { get; set; }
        public int ComponentElementPosition { get; set; }
        public int DataElementOccurrence { get; set; }
    }

    public class EdifactTransactionSetErrorDetails
    {
        [JsonProperty("UCS1")]
        public string Ucs1 { get; set; }

        [JsonProperty("UCS2")]
        public string Ucs2 { get; set; }

        [JsonProperty("UCD1")]
        public string Ucd1 { get; set; }

        [JsonProperty("UCD2")]
        public EdifactDataElementIdentification Ucd2 { get; set; }
    }

    public class SG3Loop
    {
        [JsonProperty("UCF1")]
        public string Ucf1 { get; set; }

        [JsonProperty("UCF2")]
        public EdifactApplicationIdentification Ucf2 { get; set; }

        [JsonProperty("UCF3")]
        public EdifactApplicationIdentification Ucf3 { get; set; }

        [JsonProperty("UCF4")]
        public int Ucf4 { get; set; }

        [JsonProperty("UCF5")]
        public string Ucf5 { get; set; }

        [JsonProperty("UCF6")]
        public string Ucf6 { get; set; }

        [JsonProperty("UCF7")]
        public EdifactDataElementIdentification Ucf7 { get; set; }
        public SG4Loop[] SG4Loop { get; set; }
    }

    public class EdifactApplicationIdentification
    {
        public string Id { get; set; }
        public string Qualifier { get; set; }
    }

    public class SG4Loop
    {
        [JsonProperty("UCM1")]
        public string Ucm1 { get; set; }

        [JsonProperty("UCM2")]
        public EdifactMessageIdentification Ucm2 { get; set; }

        [JsonProperty("UCM3")]
        public int Ucm3 { get; set; }

        [JsonProperty("UCM4")]
        public string Ucm4 { get; set; }

        [JsonProperty("UCM5")]
        public string Ucm5 { get; set; }

        [JsonProperty("UCM6")]
        public EdifactDataElementIdentification Ucm6 { get; set; }
        public EdifactTransactionSetErrorDetails[] SG5Loop { get; set; }
    }

    public class UciSegment
    {
        [JsonProperty("UCI1")]
        public string Uci1 { get; set; }

        [JsonProperty("UCI2.1")]
        public string Uci21 { get; set; }

        [JsonProperty("UCI2.2")]
        public string Uci22 { get; set; }

        [JsonProperty("UCI2.3")]
        public string Uci23 { get; set; }

        [JsonProperty("UCI3.1")]
        public string Uci31 { get; set; }

        [JsonProperty("UCI3.2")]
        public string Uci32 { get; set; }

        [JsonProperty("UCI4")]
        public string Uci4 { get; set; }

        [JsonProperty("UCI5")]
        public string Uci5 { get; set; }

        [JsonProperty("UCI6")]
        public string Uci6 { get; set; }

        [JsonProperty("UCI7")]
        public EdifactDataElementIdentification Uci7 { get; set; }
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

    [Newtonsoft.Json.JsonConverter(typeof(Newtonsoft.Json.Converters.StringEnumConverter))]
    public enum DecimalIndicatorInput
    {
        NotSpecified,
        Comma,
        Decimal
    }

    [Newtonsoft.Json.JsonConverter(typeof(Newtonsoft.Json.Converters.StringEnumConverter))]
    public enum PayloadCharacterSetInput
    {
        Legacy,
        [EnumMember(Value = "UTF8")]
        Utf8,
        Spec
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

    public class EdifactEncodeResponse
    {
        public EdifactTechnicalAcknowledgement Acknowledgement { get; set; }

        [JsonProperty("UNB")]
        public EdifactInterchangeHeaders Unb { get; set; }

        [JsonProperty("UNG")]
        public EdifactGroupHeaders Ung { get; set; }

        [JsonProperty("UNH")]
        public EdifactMessageHeaders Unh { get; set; }
        public int DecimalPointIndicator { get; set; }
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

    public class EdifactTechnicalAcknowledgement
    {
        [JsonProperty("UNH1")]
        public string Unh1 { get; set; }

        [JsonProperty("UNH2.1")]
        public string Unh21 { get; set; }

        [JsonProperty("UNH2.2")]
        public string Unh22 { get; set; }

        [JsonProperty("UNH2.3")]
        public string Unh23 { get; set; }

        [JsonProperty("UNH2.4")]
        public string Unh24 { get; set; }

        [JsonProperty("UCI")]
        public UciSegment Uci { get; set; }

        [JsonProperty("UNT1")]
        public string Unt1 { get; set; }

        [JsonProperty("UNT2")]
        public string Unt2 { get; set; }
    }

    public class EdifactEncodeV2Response
    {
        public EdifactInterchangeBatchEnvelope Interchange { get; set; }
        public JToken Content { get; set; }
        public EdiAgreementProperties AgreementProperties { get; set; }
        public Delimiters Delimiters { get; set; }
    }

    public class EdifactInterchangeBatchEnvelope
    {
        public string InterchangeControlNumber { get; set; }
        public EdifactFunctionalGroupBatchEnvelope[] FunctionalGroups { get; set; }
        public EdifactTransactionSetBatchEnvelope[] TransactionSets { get; set; }

        [JsonProperty("UNB_Segment")]
        public string UnbSegment { get; set; }

        [JsonProperty("UNB2_1")]
        public string Unb21 { get; set; }

        [JsonProperty("UNB2_2")]
        public string Unb22 { get; set; }

        [JsonProperty("UNB2_3")]
        public string Unb23 { get; set; }

        [JsonProperty("UNB2_4")]
        public string Unb24 { get; set; }

        [JsonProperty("UNB3_1")]
        public string Unb31 { get; set; }

        [JsonProperty("UNB3_2")]
        public string Unb32 { get; set; }

        [JsonProperty("UNB3_3")]
        public string Unb33 { get; set; }

        [JsonProperty("UNB3_4")]
        public string Unb34 { get; set; }

        [JsonProperty("UNB11")]
        public string Unb11 { get; set; }
    }

    public class EdifactFunctionalGroupBatchEnvelope
    {
        public string GroupControlNumber { get; set; }
        public EdifactTransactionSetBatchEnvelope[] TransactionSets { get; set; }

        [JsonProperty("UNG_Segment")]
        public string UngSegment { get; set; }

        [JsonProperty("UNG1")]
        public string Ung1 { get; set; }

        [JsonProperty("UNG2_1")]
        public string Ung21 { get; set; }

        [JsonProperty("UNG2_2")]
        public string Ung22 { get; set; }

        [JsonProperty("UNG3_1")]
        public string Ung31 { get; set; }

        [JsonProperty("UNG3_2")]
        public string Ung32 { get; set; }

        [JsonProperty("UNG4_1")]
        public string Ung41 { get; set; }

        [JsonProperty("UNG4_2")]
        public string Ung42 { get; set; }

        [JsonProperty("UNG5")]
        public string Ung5 { get; set; }

        [JsonProperty("UNG6")]
        public string Ung6 { get; set; }

        [JsonProperty("UNG7_1")]
        public string Ung71 { get; set; }

        [JsonProperty("UNG7_2")]
        public string Ung72 { get; set; }

        [JsonProperty("UNG7_3")]
        public string Ung73 { get; set; }
    }

    public class EdifactTransactionSetBatchEnvelope
    {
        public string TransactionSetControlNumber { get; set; }
        public string MessageId { get; set; }

        [JsonProperty("UNH1")]
        public string Unh1 { get; set; }

        [JsonProperty("UNH2_1")]
        public string Unh21 { get; set; }

        [JsonProperty("UNH2_2")]
        public string Unh22 { get; set; }

        [JsonProperty("UNH2_3")]
        public string Unh23 { get; set; }

        [JsonProperty("UNH2_4")]
        public string Unh24 { get; set; }

        [JsonProperty("UNH2_5")]
        public string Unh25 { get; set; }

        [JsonProperty("UNH2_6")]
        public string Unh26 { get; set; }

        [JsonProperty("UNH2_7")]
        public string Unh27 { get; set; }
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

    public class EdifactBatchEncodeResponse
    {
        public EdifactInterchangeBatchEnvelope Interchange { get; set; }
        public string BatchName { get; set; }
        public string PartitionName { get; set; }
        public JToken Content { get; set; }
        public BatchItemError[] BadMessages { get; set; }
        public EdiAgreementProperties AgreementProperties { get; set; }
        public Delimiters Delimiters { get; set; }
    }

    public class BatchItemError
    {
        public string MessageId { get; set; }
        public string Error { get; set; }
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
    using Microsoft.Azure.Workflows.Sdk.Connectors.Edifact;

    public partial class WorkflowManagedActions
    {
        public EdifactActions Edifact(string connectionId) => new EdifactActions(connectionId);
    }

    public partial class WorkflowManagedTriggers
    {
        public EdifactTriggers Edifact(string connectionId) => new EdifactTriggers(connectionId);
    }
}