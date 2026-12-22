//------------------------------------------------------------
// Copyright (c) Microsoft Corporation.  All rights reserved.
//------------------------------------------------------------

namespace Microsoft.Azure.Workflows.Sdk.Connectors.Zetaleap
{
    using System.Linq.Expressions;
    using Microsoft.Azure.Workflows.Sdk.Expressions;
    using System.Runtime.Serialization;
    using Newtonsoft.Json;
    using Newtonsoft.Json.Linq;

    public class ZetaleapActions([ConnectionName] string connectionId)
    {
        [ConnectorOperation(Type = ConnectorType.ApiManagement, ConnectorName = "zetaleap")]
        public IWorkflowAction<ApiConnectionActionConfiguration> CreateEsignEnvelope(Expression<Func<CreateEsignEnvelopeBodyInput>> body)
        {
            var __workflow_body = WorkflowExpression.Compile(body, nameof(body), required: true);
            return new DeferredWorkflowAction<ApiConnectionActionConfiguration>(() =>
            {
                var apiCallPath = "/api/hub/esign-create";
                var apiCallHttpMethod = "post";
                var callPayload = new ApiConnectionActionInput(apiCallPath, apiCallHttpMethod, connectionId);
                callPayload.Body = ExpressionConverter.ConvertO(__workflow_body);
                return new ApiConnectionAction(callPayload);
            });
        }

        [ConnectorOperation(Type = ConnectorType.ApiManagement, ConnectorName = "zetaleap")]
        public IWorkflowAction<ApiConnectionActionConfiguration> CreateExternalIntakePortal(Expression<Func<CreateExternalIntakePortalBodyInput>> body)
        {
            var __workflow_body = WorkflowExpression.Compile(body, nameof(body), required: true);
            return new DeferredWorkflowAction<ApiConnectionActionConfiguration>(() =>
            {
                var apiCallPath = "/api/hub/intake-create";
                var apiCallHttpMethod = "post";
                var callPayload = new ApiConnectionActionInput(apiCallPath, apiCallHttpMethod, connectionId);
                callPayload.Body = ExpressionConverter.ConvertO(__workflow_body);
                return new ApiConnectionAction(callPayload);
            });
        }

        [ConnectorOperation(Type = ConnectorType.ApiManagement, ConnectorName = "zetaleap")]
        public IWorkflowAction<ApiConnectionActionConfiguration> ParseBankStatement(Expression<Func<ParseBankStatementBodyInput>> body)
        {
            var __workflow_body = WorkflowExpression.Compile(body, nameof(body), required: true);
            return new DeferredWorkflowAction<ApiConnectionActionConfiguration>(() =>
            {
                var apiCallPath = "/api/hub/bank-statement";
                var apiCallHttpMethod = "post";
                var callPayload = new ApiConnectionActionInput(apiCallPath, apiCallHttpMethod, connectionId);
                callPayload.Body = ExpressionConverter.ConvertO(__workflow_body);
                return new ApiConnectionAction(callPayload);
            });
        }

        [ConnectorOperation(Type = ConnectorType.ApiManagement, ConnectorName = "zetaleap")]
        public IWorkflowAction<ApiConnectionActionConfiguration> RepairBrokenAiJson(Expression<Func<RepairBrokenAiJsonBodyInput>> body)
        {
            var __workflow_body = WorkflowExpression.Compile(body, nameof(body), required: true);
            return new DeferredWorkflowAction<ApiConnectionActionConfiguration>(() =>
            {
                var apiCallPath = "/api/hub/ai-json-repair";
                var apiCallHttpMethod = "post";
                var callPayload = new ApiConnectionActionInput(apiCallPath, apiCallHttpMethod, connectionId);
                callPayload.Body = ExpressionConverter.ConvertO(__workflow_body);
                return new ApiConnectionAction(callPayload);
            });
        }

        [ConnectorOperation(Type = ConnectorType.ApiManagement, ConnectorName = "zetaleap")]
        public IWorkflowAction<ApiConnectionActionConfiguration> ChunkDocumentForAi(Expression<Func<ChunkDocumentForAiBodyInput>> body)
        {
            var __workflow_body = WorkflowExpression.Compile(body, nameof(body), required: true);
            return new DeferredWorkflowAction<ApiConnectionActionConfiguration>(() =>
            {
                var apiCallPath = "/api/hub/ai-chunker";
                var apiCallHttpMethod = "post";
                var callPayload = new ApiConnectionActionInput(apiCallPath, apiCallHttpMethod, connectionId);
                callPayload.Body = ExpressionConverter.ConvertO(__workflow_body);
                return new ApiConnectionAction(callPayload);
            });
        }

        [ConnectorOperation(Type = ConnectorType.ApiManagement, ConnectorName = "zetaleap")]
        public IWorkflowAction<ApiConnectionActionConfiguration> PopulateOrInspectOfficeTemplate(Expression<Func<PopulateOrInspectOfficeTemplateBodyInput>> body)
        {
            var __workflow_body = WorkflowExpression.Compile(body, nameof(body), required: true);
            return new DeferredWorkflowAction<ApiConnectionActionConfiguration>(() =>
            {
                var apiCallPath = "/api/automation/office-template";
                var apiCallHttpMethod = "post";
                var callPayload = new ApiConnectionActionInput(apiCallPath, apiCallHttpMethod, connectionId);
                callPayload.Body = ExpressionConverter.ConvertO(__workflow_body);
                return new ApiConnectionAction(callPayload);
            });
        }

        [ConnectorOperation(Type = ConnectorType.ApiManagement, ConnectorName = "zetaleap")]
        public IWorkflowAction<ApiConnectionActionConfiguration> ParseExcelToJson(Expression<Func<ParseExcelToJsonBodyInput>> body)
        {
            var __workflow_body = WorkflowExpression.Compile(body, nameof(body), required: true);
            return new DeferredWorkflowAction<ApiConnectionActionConfiguration>(() =>
            {
                var apiCallPath = "/api/automation/xlsx-to-json";
                var apiCallHttpMethod = "post";
                var callPayload = new ApiConnectionActionInput(apiCallPath, apiCallHttpMethod, connectionId);
                callPayload.Body = ExpressionConverter.ConvertO(__workflow_body);
                return new ApiConnectionAction(callPayload);
            });
        }

        [ConnectorOperation(Type = ConnectorType.ApiManagement, ConnectorName = "zetaleap")]
        public IWorkflowAction<ApiConnectionActionConfiguration> BuildExcelFromJson(Expression<Func<BuildExcelFromJsonBodyInput>> body)
        {
            var __workflow_body = WorkflowExpression.Compile(body, nameof(body), required: true);
            return new DeferredWorkflowAction<ApiConnectionActionConfiguration>(() =>
            {
                var apiCallPath = "/api/automation/json-to-xlsx";
                var apiCallHttpMethod = "post";
                var callPayload = new ApiConnectionActionInput(apiCallPath, apiCallHttpMethod, connectionId);
                callPayload.Body = ExpressionConverter.ConvertO(__workflow_body);
                return new ApiConnectionAction(callPayload);
            });
        }

        [ConnectorOperation(Type = ConnectorType.ApiManagement, ConnectorName = "zetaleap")]
        public IWorkflowAction<ApiConnectionActionConfiguration> ParseEInvoiceXml(Expression<Func<ParseEInvoiceXmlBodyInput>> body)
        {
            var __workflow_body = WorkflowExpression.Compile(body, nameof(body), required: true);
            return new DeferredWorkflowAction<ApiConnectionActionConfiguration>(() =>
            {
                var apiCallPath = "/api/automation/einvoice-xml";
                var apiCallHttpMethod = "post";
                var callPayload = new ApiConnectionActionInput(apiCallPath, apiCallHttpMethod, connectionId);
                callPayload.Body = ExpressionConverter.ConvertO(__workflow_body);
                return new ApiConnectionAction(callPayload);
            });
        }

        [ConnectorOperation(Type = ConnectorType.ApiManagement, ConnectorName = "zetaleap")]
        public IWorkflowAction<ApiConnectionActionConfiguration> ManageZipArchive(Expression<Func<ManageZipArchiveBodyInput>> body)
        {
            var __workflow_body = WorkflowExpression.Compile(body, nameof(body), required: true);
            return new DeferredWorkflowAction<ApiConnectionActionConfiguration>(() =>
            {
                var apiCallPath = "/api/automation/zip-archive";
                var apiCallHttpMethod = "post";
                var callPayload = new ApiConnectionActionInput(apiCallPath, apiCallHttpMethod, connectionId);
                callPayload.Body = ExpressionConverter.ConvertO(__workflow_body);
                return new ApiConnectionAction(callPayload);
            });
        }

        [ConnectorOperation(Type = ConnectorType.ApiManagement, ConnectorName = "zetaleap")]
        public IWorkflowAction<ApiConnectionActionConfiguration> CreateExternalMagicLink(Expression<Func<CreateExternalMagicLinkBodyInput>> body)
        {
            var __workflow_body = WorkflowExpression.Compile(body, nameof(body), required: true);
            return new DeferredWorkflowAction<ApiConnectionActionConfiguration>(() =>
            {
                var apiCallPath = "/api/automation/magic-link";
                var apiCallHttpMethod = "post";
                var callPayload = new ApiConnectionActionInput(apiCallPath, apiCallHttpMethod, connectionId);
                callPayload.Body = ExpressionConverter.ConvertO(__workflow_body);
                return new ApiConnectionAction(callPayload);
            });
        }

        [ConnectorOperation(Type = ConnectorType.ApiManagement, ConnectorName = "zetaleap")]
        public IWorkflowAction<ApiConnectionActionConfiguration> GetMagicLinkStatus(Expression<Func<string>> token)
        {
            var __workflow_token = WorkflowExpression.Compile(token, nameof(token), required: true);
            return new DeferredWorkflowAction<ApiConnectionActionConfiguration>(() =>
            {
                var apiCallPath = ExpressionConverter.Convert(WorkflowExpression.GeneratedPath("/api/automation/magic-link/{0}", __workflow_token.WithUrlEncoding(1)));
                var apiCallHttpMethod = "get";
                var callPayload = new ApiConnectionActionInput(apiCallPath, apiCallHttpMethod, connectionId);
                return new ApiConnectionAction(callPayload);
            });
        }

        [ConnectorOperation(Type = ConnectorType.ApiManagement, ConnectorName = "zetaleap")]
        public IWorkflowAction<ApiConnectionActionConfiguration> ValidateEmailDomainAndTaxId(Expression<Func<ValidateEmailDomainAndTaxIdBodyInput>> body)
        {
            var __workflow_body = WorkflowExpression.Compile(body, nameof(body), required: true);
            return new DeferredWorkflowAction<ApiConnectionActionConfiguration>(() =>
            {
                var apiCallPath = "/api/automation/trust-validate";
                var apiCallHttpMethod = "post";
                var callPayload = new ApiConnectionActionInput(apiCallPath, apiCallHttpMethod, connectionId);
                callPayload.Body = ExpressionConverter.ConvertO(__workflow_body);
                return new ApiConnectionAction(callPayload);
            });
        }

        [ConnectorOperation(Type = ConnectorType.ApiManagement, ConnectorName = "zetaleap")]
        public IWorkflowAction<ApiConnectionActionConfiguration> RenderExecutiveChartSvg(Expression<Func<RenderExecutiveChartSvgBodyInput>> body)
        {
            var __workflow_body = WorkflowExpression.Compile(body, nameof(body), required: true);
            return new DeferredWorkflowAction<ApiConnectionActionConfiguration>(() =>
            {
                var apiCallPath = "/api/automation/chart-svg";
                var apiCallHttpMethod = "post";
                var callPayload = new ApiConnectionActionInput(apiCallPath, apiCallHttpMethod, connectionId);
                callPayload.Body = ExpressionConverter.ConvertO(__workflow_body);
                return new ApiConnectionAction(callPayload);
            });
        }

        [ConnectorOperation(Type = ConnectorType.ApiManagement, ConnectorName = "zetaleap")]
        public IWorkflowAction<ApiConnectionActionConfiguration> ExtractDocxContent(Expression<Func<ExtractDocxContentBodyInput>> body)
        {
            var __workflow_body = WorkflowExpression.Compile(body, nameof(body), required: true);
            return new DeferredWorkflowAction<ApiConnectionActionConfiguration>(() =>
            {
                var apiCallPath = "/api/automation/docx-extract";
                var apiCallHttpMethod = "post";
                var callPayload = new ApiConnectionActionInput(apiCallPath, apiCallHttpMethod, connectionId);
                callPayload.Body = ExpressionConverter.ConvertO(__workflow_body);
                return new ApiConnectionAction(callPayload);
            });
        }

        [ConnectorOperation(Type = ConnectorType.ApiManagement, ConnectorName = "zetaleap")]
        public IWorkflowAction<ApiConnectionActionConfiguration> CleanHtmlAndExtractTables(Expression<Func<CleanHtmlAndExtractTablesBodyInput>> body)
        {
            var __workflow_body = WorkflowExpression.Compile(body, nameof(body), required: true);
            return new DeferredWorkflowAction<ApiConnectionActionConfiguration>(() =>
            {
                var apiCallPath = "/api/automation/html-extract";
                var apiCallHttpMethod = "post";
                var callPayload = new ApiConnectionActionInput(apiCallPath, apiCallHttpMethod, connectionId);
                callPayload.Body = ExpressionConverter.ConvertO(__workflow_body);
                return new ApiConnectionAction(callPayload);
            });
        }

        [ConnectorOperation(Type = ConnectorType.ApiManagement, ConnectorName = "zetaleap")]
        public IWorkflowAction<ApiConnectionActionConfiguration> ParseEmlEmail(Expression<Func<ParseEmlEmailBodyInput>> body)
        {
            var __workflow_body = WorkflowExpression.Compile(body, nameof(body), required: true);
            return new DeferredWorkflowAction<ApiConnectionActionConfiguration>(() =>
            {
                var apiCallPath = "/api/automation/eml-parse";
                var apiCallHttpMethod = "post";
                var callPayload = new ApiConnectionActionInput(apiCallPath, apiCallHttpMethod, connectionId);
                callPayload.Body = ExpressionConverter.ConvertO(__workflow_body);
                return new ApiConnectionAction(callPayload);
            });
        }

        [ConnectorOperation(Type = ConnectorType.ApiManagement, ConnectorName = "zetaleap")]
        public IWorkflowAction<ApiConnectionActionConfiguration> ConvertAndQueryXmlJson(Expression<Func<ConvertAndQueryXmlJsonBodyInput>> body)
        {
            var __workflow_body = WorkflowExpression.Compile(body, nameof(body), required: true);
            return new DeferredWorkflowAction<ApiConnectionActionConfiguration>(() =>
            {
                var apiCallPath = "/api/automation/xml-json-query";
                var apiCallHttpMethod = "post";
                var callPayload = new ApiConnectionActionInput(apiCallPath, apiCallHttpMethod, connectionId);
                callPayload.Body = ExpressionConverter.ConvertO(__workflow_body);
                return new ApiConnectionAction(callPayload);
            });
        }

        [ConnectorOperation(Type = ConnectorType.ApiManagement, ConnectorName = "zetaleap")]
        public IWorkflowAction<ApiConnectionActionConfiguration> CompareTextRedline(Expression<Func<CompareTextRedlineBodyInput>> body)
        {
            var __workflow_body = WorkflowExpression.Compile(body, nameof(body), required: true);
            return new DeferredWorkflowAction<ApiConnectionActionConfiguration>(() =>
            {
                var apiCallPath = "/api/automation/text-redline";
                var apiCallHttpMethod = "post";
                var callPayload = new ApiConnectionActionInput(apiCallPath, apiCallHttpMethod, connectionId);
                callPayload.Body = ExpressionConverter.ConvertO(__workflow_body);
                return new ApiConnectionAction(callPayload);
            });
        }

        [ConnectorOperation(Type = ConnectorType.ApiManagement, ConnectorName = "zetaleap")]
        public IBodyWorkflowAction<RegexMatchExtractResponse, ApiConnectionActionConfiguration> RegexMatchExtract(Expression<Func<RegexMatchExtractBodyInput>> body)
        {
            var __workflow_body = WorkflowExpression.Compile(body, nameof(body), required: true);
            return new DeferredBodyAction<RegexMatchExtractResponse, ApiConnectionActionConfiguration>(() =>
            {
                var apiCallPath = "/api/pp/regex";
                var apiCallHttpMethod = "post";
                var callPayload = new ApiConnectionActionInput(apiCallPath, apiCallHttpMethod, connectionId);
                callPayload.Body = ExpressionConverter.ConvertO(__workflow_body);
                return new ApiConnectionAction<RegexMatchExtractResponse>(callPayload);
            });
        }

        [ConnectorOperation(Type = ConnectorType.ApiManagement, ConnectorName = "zetaleap")]
        public IBodyWorkflowAction<ParseCsvToJsonResponse, ApiConnectionActionConfiguration> ParseCsvToJson(Expression<Func<ParseCsvToJsonBodyInput>> body)
        {
            var __workflow_body = WorkflowExpression.Compile(body, nameof(body), required: true);
            return new DeferredBodyAction<ParseCsvToJsonResponse, ApiConnectionActionConfiguration>(() =>
            {
                var apiCallPath = "/api/pp/csv-to-json";
                var apiCallHttpMethod = "post";
                var callPayload = new ApiConnectionActionInput(apiCallPath, apiCallHttpMethod, connectionId);
                callPayload.Body = ExpressionConverter.ConvertO(__workflow_body);
                return new ApiConnectionAction<ParseCsvToJsonResponse>(callPayload);
            });
        }

        [ConnectorOperation(Type = ConnectorType.ApiManagement, ConnectorName = "zetaleap")]
        public IBodyWorkflowAction<BuildTeamsAdaptiveCardResponse, ApiConnectionActionConfiguration> BuildTeamsAdaptiveCard(Expression<Func<BuildTeamsAdaptiveCardBodyInput>> body)
        {
            var __workflow_body = WorkflowExpression.Compile(body, nameof(body), required: true);
            return new DeferredBodyAction<BuildTeamsAdaptiveCardResponse, ApiConnectionActionConfiguration>(() =>
            {
                var apiCallPath = "/api/pp/adaptive-card";
                var apiCallHttpMethod = "post";
                var callPayload = new ApiConnectionActionInput(apiCallPath, apiCallHttpMethod, connectionId);
                callPayload.Body = ExpressionConverter.ConvertO(__workflow_body);
                return new ApiConnectionAction<BuildTeamsAdaptiveCardResponse>(callPayload);
            });
        }

        [ConnectorOperation(Type = ConnectorType.ApiManagement, ConnectorName = "zetaleap")]
        public IBodyWorkflowAction<GenerateParseJsonSchemaResponse, ApiConnectionActionConfiguration> GenerateParseJsonSchema(Expression<Func<GenerateParseJsonSchemaBodyInput>> body)
        {
            var __workflow_body = WorkflowExpression.Compile(body, nameof(body), required: true);
            return new DeferredBodyAction<GenerateParseJsonSchemaResponse, ApiConnectionActionConfiguration>(() =>
            {
                var apiCallPath = "/api/pp/json-schema";
                var apiCallHttpMethod = "post";
                var callPayload = new ApiConnectionActionInput(apiCallPath, apiCallHttpMethod, connectionId);
                callPayload.Body = ExpressionConverter.ConvertO(__workflow_body);
                return new ApiConnectionAction<GenerateParseJsonSchemaResponse>(callPayload);
            });
        }

        [ConnectorOperation(Type = ConnectorType.ApiManagement, ConnectorName = "zetaleap")]
        public IBodyWorkflowAction<MaskSensitivePiiResponse, ApiConnectionActionConfiguration> MaskSensitivePii(Expression<Func<MaskSensitivePiiBodyInput>> body)
        {
            var __workflow_body = WorkflowExpression.Compile(body, nameof(body), required: true);
            return new DeferredBodyAction<MaskSensitivePiiResponse, ApiConnectionActionConfiguration>(() =>
            {
                var apiCallPath = "/api/pp/mask-pii";
                var apiCallHttpMethod = "post";
                var callPayload = new ApiConnectionActionInput(apiCallPath, apiCallHttpMethod, connectionId);
                callPayload.Body = ExpressionConverter.ConvertO(__workflow_body);
                return new ApiConnectionAction<MaskSensitivePiiResponse>(callPayload);
            });
        }

        [ConnectorOperation(Type = ConnectorType.ApiManagement, ConnectorName = "zetaleap")]
        public IBodyWorkflowAction<CalculateBusinessDaysResponse, ApiConnectionActionConfiguration> CalculateBusinessDays(Expression<Func<CalculateBusinessDaysBodyInput>> body)
        {
            var __workflow_body = WorkflowExpression.Compile(body, nameof(body), required: true);
            return new DeferredBodyAction<CalculateBusinessDaysResponse, ApiConnectionActionConfiguration>(() =>
            {
                var apiCallPath = "/api/pp/business-days";
                var apiCallHttpMethod = "post";
                var callPayload = new ApiConnectionActionInput(apiCallPath, apiCallHttpMethod, connectionId);
                callPayload.Body = ExpressionConverter.ConvertO(__workflow_body);
                return new ApiConnectionAction<CalculateBusinessDaysResponse>(callPayload);
            });
        }

        [ConnectorOperation(Type = ConnectorType.ApiManagement, ConnectorName = "zetaleap")]
        public IBodyWorkflowAction<GenerateQrOrBarcodeResponse, ApiConnectionActionConfiguration> GenerateQrOrBarcode(Expression<Func<GenerateQrOrBarcodeBodyInput>> body)
        {
            var __workflow_body = WorkflowExpression.Compile(body, nameof(body), required: true);
            return new DeferredBodyAction<GenerateQrOrBarcodeResponse, ApiConnectionActionConfiguration>(() =>
            {
                var apiCallPath = "/api/pp/qr-barcode";
                var apiCallHttpMethod = "post";
                var callPayload = new ApiConnectionActionInput(apiCallPath, apiCallHttpMethod, connectionId);
                callPayload.Body = ExpressionConverter.ConvertO(__workflow_body);
                return new ApiConnectionAction<GenerateQrOrBarcodeResponse>(callPayload);
            });
        }

        [ConnectorOperation(Type = ConnectorType.ApiManagement, ConnectorName = "zetaleap")]
        public IBodyWorkflowAction<ValidateIbanAndVatResponse, ApiConnectionActionConfiguration> ValidateIbanAndVat(Expression<Func<ValidateIbanAndVatBodyInput>> body)
        {
            var __workflow_body = WorkflowExpression.Compile(body, nameof(body), required: true);
            return new DeferredBodyAction<ValidateIbanAndVatResponse, ApiConnectionActionConfiguration>(() =>
            {
                var apiCallPath = "/api/pp/iban-vat";
                var apiCallHttpMethod = "post";
                var callPayload = new ApiConnectionActionInput(apiCallPath, apiCallHttpMethod, connectionId);
                callPayload.Body = ExpressionConverter.ConvertO(__workflow_body);
                return new ApiConnectionAction<ValidateIbanAndVatResponse>(callPayload);
            });
        }

        [ConnectorOperation(Type = ConnectorType.ApiManagement, ConnectorName = "zetaleap")]
        public IBodyWorkflowAction<GenerateOutlookIcsInviteResponse, ApiConnectionActionConfiguration> GenerateOutlookIcsInvite(Expression<Func<GenerateOutlookIcsInviteBodyInput>> body)
        {
            var __workflow_body = WorkflowExpression.Compile(body, nameof(body), required: true);
            return new DeferredBodyAction<GenerateOutlookIcsInviteResponse, ApiConnectionActionConfiguration>(() =>
            {
                var apiCallPath = "/api/pp/ics-calendar";
                var apiCallHttpMethod = "post";
                var callPayload = new ApiConnectionActionInput(apiCallPath, apiCallHttpMethod, connectionId);
                callPayload.Body = ExpressionConverter.ConvertO(__workflow_body);
                return new ApiConnectionAction<GenerateOutlookIcsInviteResponse>(callPayload);
            });
        }

        [ConnectorOperation(Type = ConnectorType.ApiManagement, ConnectorName = "zetaleap")]
        public IBodyWorkflowAction<ComputeWebhookHmacResponse, ApiConnectionActionConfiguration> ComputeWebhookHmac(Expression<Func<ComputeWebhookHmacBodyInput>> body)
        {
            var __workflow_body = WorkflowExpression.Compile(body, nameof(body), required: true);
            return new DeferredBodyAction<ComputeWebhookHmacResponse, ApiConnectionActionConfiguration>(() =>
            {
                var apiCallPath = "/api/pp/hmac";
                var apiCallHttpMethod = "post";
                var callPayload = new ApiConnectionActionInput(apiCallPath, apiCallHttpMethod, connectionId);
                callPayload.Body = ExpressionConverter.ConvertO(__workflow_body);
                return new ApiConnectionAction<ComputeWebhookHmacResponse>(callPayload);
            });
        }

        [ConnectorOperation(Type = ConnectorType.ApiManagement, ConnectorName = "zetaleap")]
        public IBodyWorkflowAction<MergeDocumentTemplateResponse, ApiConnectionActionConfiguration> MergeDocumentTemplate(Expression<Func<MergeDocumentTemplateBodyInput>> body)
        {
            var __workflow_body = WorkflowExpression.Compile(body, nameof(body), required: true);
            return new DeferredBodyAction<MergeDocumentTemplateResponse, ApiConnectionActionConfiguration>(() =>
            {
                var apiCallPath = "/api/pp/template-merge";
                var apiCallHttpMethod = "post";
                var callPayload = new ApiConnectionActionInput(apiCallPath, apiCallHttpMethod, connectionId);
                callPayload.Body = ExpressionConverter.ConvertO(__workflow_body);
                return new ApiConnectionAction<MergeDocumentTemplateResponse>(callPayload);
            });
        }

        [ConnectorOperation(Type = ConnectorType.ApiManagement, ConnectorName = "zetaleap")]
        public IBodyWorkflowAction<ConvertAmountToWordsResponse, ApiConnectionActionConfiguration> ConvertAmountToWords(Expression<Func<ConvertAmountToWordsBodyInput>> body)
        {
            var __workflow_body = WorkflowExpression.Compile(body, nameof(body), required: true);
            return new DeferredBodyAction<ConvertAmountToWordsResponse, ApiConnectionActionConfiguration>(() =>
            {
                var apiCallPath = "/api/edge/amount-to-words";
                var apiCallHttpMethod = "post";
                var callPayload = new ApiConnectionActionInput(apiCallPath, apiCallHttpMethod, connectionId);
                callPayload.Body = ExpressionConverter.ConvertO(__workflow_body);
                return new ApiConnectionAction<ConvertAmountToWordsResponse>(callPayload);
            });
        }

        [ConnectorOperation(Type = ConnectorType.ApiManagement, ConnectorName = "zetaleap")]
        public IBodyWorkflowAction<DiffJsonRecordAuditResponse, ApiConnectionActionConfiguration> DiffJsonRecordAudit(Expression<Func<DiffJsonRecordAuditBodyInput>> body)
        {
            var __workflow_body = WorkflowExpression.Compile(body, nameof(body), required: true);
            return new DeferredBodyAction<DiffJsonRecordAuditResponse, ApiConnectionActionConfiguration>(() =>
            {
                var apiCallPath = "/api/edge/json-diff";
                var apiCallHttpMethod = "post";
                var callPayload = new ApiConnectionActionInput(apiCallPath, apiCallHttpMethod, connectionId);
                callPayload.Body = ExpressionConverter.ConvertO(__workflow_body);
                return new ApiConnectionAction<DiffJsonRecordAuditResponse>(callPayload);
            });
        }

        [ConnectorOperation(Type = ConnectorType.ApiManagement, ConnectorName = "zetaleap")]
        public IWorkflowAction<ApiConnectionActionConfiguration> ManageTotpAuthenticator(Expression<Func<ManageTotpAuthenticatorBodyInput>> body)
        {
            var __workflow_body = WorkflowExpression.Compile(body, nameof(body), required: true);
            return new DeferredWorkflowAction<ApiConnectionActionConfiguration>(() =>
            {
                var apiCallPath = "/api/edge/totp";
                var apiCallHttpMethod = "post";
                var callPayload = new ApiConnectionActionInput(apiCallPath, apiCallHttpMethod, connectionId);
                callPayload.Body = ExpressionConverter.ConvertO(__workflow_body);
                return new ApiConnectionAction(callPayload);
            });
        }

        [ConnectorOperation(Type = ConnectorType.ApiManagement, ConnectorName = "zetaleap")]
        public IWorkflowAction<ApiConnectionActionConfiguration> AnalyzeCronSchedule(Expression<Func<AnalyzeCronScheduleBodyInput>> body)
        {
            var __workflow_body = WorkflowExpression.Compile(body, nameof(body), required: true);
            return new DeferredWorkflowAction<ApiConnectionActionConfiguration>(() =>
            {
                var apiCallPath = "/api/edge/cron-schedule";
                var apiCallHttpMethod = "post";
                var callPayload = new ApiConnectionActionInput(apiCallPath, apiCallHttpMethod, connectionId);
                callPayload.Body = ExpressionConverter.ConvertO(__workflow_body);
                return new ApiConnectionAction(callPayload);
            });
        }

        [ConnectorOperation(Type = ConnectorType.ApiManagement, ConnectorName = "zetaleap")]
        public IWorkflowAction<ApiConnectionActionConfiguration> BuildODataOrInspectJwt(Expression<Func<BuildODataOrInspectJwtBodyInput>> body)
        {
            var __workflow_body = WorkflowExpression.Compile(body, nameof(body), required: true);
            return new DeferredWorkflowAction<ApiConnectionActionConfiguration>(() =>
            {
                var apiCallPath = "/api/edge/jwt-odata";
                var apiCallHttpMethod = "post";
                var callPayload = new ApiConnectionActionInput(apiCallPath, apiCallHttpMethod, connectionId);
                callPayload.Body = ExpressionConverter.ConvertO(__workflow_body);
                return new ApiConnectionAction(callPayload);
            });
        }

        [ConnectorOperation(Type = ConnectorType.ApiManagement, ConnectorName = "zetaleap")]
        public IWorkflowAction<ApiConnectionActionConfiguration> BuildSmartCampaignLink(Expression<Func<BuildSmartCampaignLinkBodyInput>> body)
        {
            var __workflow_body = WorkflowExpression.Compile(body, nameof(body), required: true);
            return new DeferredWorkflowAction<ApiConnectionActionConfiguration>(() =>
            {
                var apiCallPath = "/api/edge/smart-link";
                var apiCallHttpMethod = "post";
                var callPayload = new ApiConnectionActionInput(apiCallPath, apiCallHttpMethod, connectionId);
                callPayload.Body = ExpressionConverter.ConvertO(__workflow_body);
                return new ApiConnectionAction(callPayload);
            });
        }

        [ConnectorOperation(Type = ConnectorType.ApiManagement, ConnectorName = "zetaleap")]
        public IWorkflowAction<ApiConnectionActionConfiguration> GeneratePaymentQrCard(Expression<Func<GeneratePaymentQrCardBodyInput>> body)
        {
            var __workflow_body = WorkflowExpression.Compile(body, nameof(body), required: true);
            return new DeferredWorkflowAction<ApiConnectionActionConfiguration>(() =>
            {
                var apiCallPath = "/api/edge/payment-qr";
                var apiCallHttpMethod = "post";
                var callPayload = new ApiConnectionActionInput(apiCallPath, apiCallHttpMethod, connectionId);
                callPayload.Body = ExpressionConverter.ConvertO(__workflow_body);
                return new ApiConnectionAction(callPayload);
            });
        }

        [ConnectorOperation(Type = ConnectorType.ApiManagement, ConnectorName = "zetaleap")]
        public IWorkflowAction<ApiConnectionActionConfiguration> FuzzyMatchAndDeduplicateRecords(Expression<Func<FuzzyMatchAndDeduplicateRecordsBodyInput>> body)
        {
            var __workflow_body = WorkflowExpression.Compile(body, nameof(body), required: true);
            return new DeferredWorkflowAction<ApiConnectionActionConfiguration>(() =>
            {
                var apiCallPath = "/api/edge/fuzzy-match";
                var apiCallHttpMethod = "post";
                var callPayload = new ApiConnectionActionInput(apiCallPath, apiCallHttpMethod, connectionId);
                callPayload.Body = ExpressionConverter.ConvertO(__workflow_body);
                return new ApiConnectionAction(callPayload);
            });
        }

        [ConnectorOperation(Type = ConnectorType.ApiManagement, ConnectorName = "zetaleap")]
        public IBodyWorkflowAction<RenderCelebrationCardResponse, ApiConnectionActionConfiguration> RenderCelebrationCard(Expression<Func<RenderCelebrationCardBodyInput>> body)
        {
            var __workflow_body = WorkflowExpression.Compile(body, nameof(body), required: true);
            return new DeferredBodyAction<RenderCelebrationCardResponse, ApiConnectionActionConfiguration>(() =>
            {
                var apiCallPath = "/api/studio/celebration";
                var apiCallHttpMethod = "post";
                var callPayload = new ApiConnectionActionInput(apiCallPath, apiCallHttpMethod, connectionId);
                callPayload.Body = ExpressionConverter.ConvertO(__workflow_body);
                return new ApiConnectionAction<RenderCelebrationCardResponse>(callPayload);
            });
        }

        [ConnectorOperation(Type = ConnectorType.ApiManagement, ConnectorName = "zetaleap")]
        public IBodyWorkflowAction<RenderHtmlToPdfResponse, ApiConnectionActionConfiguration> RenderHtmlToPdf(Expression<Func<RenderHtmlToPdfBodyInput>> body)
        {
            var __workflow_body = WorkflowExpression.Compile(body, nameof(body), required: true);
            return new DeferredBodyAction<RenderHtmlToPdfResponse, ApiConnectionActionConfiguration>(() =>
            {
                var apiCallPath = "/api/studio/html-to-pdf";
                var apiCallHttpMethod = "post";
                var callPayload = new ApiConnectionActionInput(apiCallPath, apiCallHttpMethod, connectionId);
                callPayload.Body = ExpressionConverter.ConvertO(__workflow_body);
                return new ApiConnectionAction<RenderHtmlToPdfResponse>(callPayload);
            });
        }

        [ConnectorOperation(Type = ConnectorType.ApiManagement, ConnectorName = "zetaleap")]
        public IBodyWorkflowAction<ProcessPdfDocumentResponse, ApiConnectionActionConfiguration> ProcessPdfDocument(Expression<Func<ProcessPdfDocumentBodyInput>> body)
        {
            var __workflow_body = WorkflowExpression.Compile(body, nameof(body), required: true);
            return new DeferredBodyAction<ProcessPdfDocumentResponse, ApiConnectionActionConfiguration>(() =>
            {
                var apiCallPath = "/api/studio/pdf-tools";
                var apiCallHttpMethod = "post";
                var callPayload = new ApiConnectionActionInput(apiCallPath, apiCallHttpMethod, connectionId);
                callPayload.Body = ExpressionConverter.ConvertO(__workflow_body);
                return new ApiConnectionAction<ProcessPdfDocumentResponse>(callPayload);
            });
        }

        [ConnectorOperation(Type = ConnectorType.ApiManagement, ConnectorName = "zetaleap")]
        public IBodyWorkflowAction<GenerateEmailSignatureResponse, ApiConnectionActionConfiguration> GenerateEmailSignature(Expression<Func<GenerateEmailSignatureBodyInput>> body)
        {
            var __workflow_body = WorkflowExpression.Compile(body, nameof(body), required: true);
            return new DeferredBodyAction<GenerateEmailSignatureResponse, ApiConnectionActionConfiguration>(() =>
            {
                var apiCallPath = "/api/studio/email-signature";
                var apiCallHttpMethod = "post";
                var callPayload = new ApiConnectionActionInput(apiCallPath, apiCallHttpMethod, connectionId);
                callPayload.Body = ExpressionConverter.ConvertO(__workflow_body);
                return new ApiConnectionAction<GenerateEmailSignatureResponse>(callPayload);
            });
        }

        [ConnectorOperation(Type = ConnectorType.ApiManagement, ConnectorName = "zetaleap")]
        public IBodyWorkflowAction<GenerateProgressBannerSvgResponse, ApiConnectionActionConfiguration> GenerateProgressBannerSvg(Expression<Func<GenerateProgressBannerSvgBodyInput>> body)
        {
            var __workflow_body = WorkflowExpression.Compile(body, nameof(body), required: true);
            return new DeferredBodyAction<GenerateProgressBannerSvgResponse, ApiConnectionActionConfiguration>(() =>
            {
                var apiCallPath = "/api/studio/banner-svg";
                var apiCallHttpMethod = "post";
                var callPayload = new ApiConnectionActionInput(apiCallPath, apiCallHttpMethod, connectionId);
                callPayload.Body = ExpressionConverter.ConvertO(__workflow_body);
                return new ApiConnectionAction<GenerateProgressBannerSvgResponse>(callPayload);
            });
        }

        [ConnectorOperation(Type = ConnectorType.ApiManagement, ConnectorName = "zetaleap")]
        public IWorkflowAction<ApiConnectionActionConfiguration> ConvertOfficeToPdf(Expression<Func<ConvertOfficeToPdfBodyInput>> body)
        {
            var __workflow_body = WorkflowExpression.Compile(body, nameof(body), required: true);
            return new DeferredWorkflowAction<ApiConnectionActionConfiguration>(() =>
            {
                var apiCallPath = "/api/studio/office-to-pdf";
                var apiCallHttpMethod = "post";
                var callPayload = new ApiConnectionActionInput(apiCallPath, apiCallHttpMethod, connectionId);
                callPayload.Body = ExpressionConverter.ConvertO(__workflow_body);
                return new ApiConnectionAction(callPayload);
            });
        }

        [ConnectorOperation(Type = ConnectorType.ApiManagement, ConnectorName = "zetaleap")]
        public IWorkflowAction<ApiConnectionActionConfiguration> ProtectOrUnlockPdf(Expression<Func<ProtectOrUnlockPdfBodyInput>> body)
        {
            var __workflow_body = WorkflowExpression.Compile(body, nameof(body), required: true);
            return new DeferredWorkflowAction<ApiConnectionActionConfiguration>(() =>
            {
                var apiCallPath = "/api/studio/pdf-security";
                var apiCallHttpMethod = "post";
                var callPayload = new ApiConnectionActionInput(apiCallPath, apiCallHttpMethod, connectionId);
                callPayload.Body = ExpressionConverter.ConvertO(__workflow_body);
                return new ApiConnectionAction(callPayload);
            });
        }

        [ConnectorOperation(Type = ConnectorType.ApiManagement, ConnectorName = "zetaleap")]
        public IWorkflowAction<ApiConnectionActionConfiguration> CompressPdfDocument(Expression<Func<CompressPdfDocumentBodyInput>> body)
        {
            var __workflow_body = WorkflowExpression.Compile(body, nameof(body), required: true);
            return new DeferredWorkflowAction<ApiConnectionActionConfiguration>(() =>
            {
                var apiCallPath = "/api/studio/pdf-compress";
                var apiCallHttpMethod = "post";
                var callPayload = new ApiConnectionActionInput(apiCallPath, apiCallHttpMethod, connectionId);
                callPayload.Body = ExpressionConverter.ConvertO(__workflow_body);
                return new ApiConnectionAction(callPayload);
            });
        }

        [ConnectorOperation(Type = ConnectorType.ApiManagement, ConnectorName = "zetaleap")]
        public IWorkflowAction<ApiConnectionActionConfiguration> ConvertPdfAndImages(Expression<Func<ConvertPdfAndImagesBodyInput>> body)
        {
            var __workflow_body = WorkflowExpression.Compile(body, nameof(body), required: true);
            return new DeferredWorkflowAction<ApiConnectionActionConfiguration>(() =>
            {
                var apiCallPath = "/api/studio/pdf-images";
                var apiCallHttpMethod = "post";
                var callPayload = new ApiConnectionActionInput(apiCallPath, apiCallHttpMethod, connectionId);
                callPayload.Body = ExpressionConverter.ConvertO(__workflow_body);
                return new ApiConnectionAction(callPayload);
            });
        }

        [ConnectorOperation(Type = ConnectorType.ApiManagement, ConnectorName = "zetaleap")]
        public IWorkflowAction<ApiConnectionActionConfiguration> StampCorporateSealOnPdf(Expression<Func<StampCorporateSealOnPdfBodyInput>> body)
        {
            var __workflow_body = WorkflowExpression.Compile(body, nameof(body), required: true);
            return new DeferredWorkflowAction<ApiConnectionActionConfiguration>(() =>
            {
                var apiCallPath = "/api/studio/pdf-stamp";
                var apiCallHttpMethod = "post";
                var callPayload = new ApiConnectionActionInput(apiCallPath, apiCallHttpMethod, connectionId);
                callPayload.Body = ExpressionConverter.ConvertO(__workflow_body);
                return new ApiConnectionAction(callPayload);
            });
        }

        [ConnectorOperation(Type = ConnectorType.ApiManagement, ConnectorName = "zetaleap")]
        public IWorkflowAction<ApiConnectionActionConfiguration> InspectOrFillPdfAcroForm(Expression<Func<InspectOrFillPdfAcroFormBodyInput>> body)
        {
            var __workflow_body = WorkflowExpression.Compile(body, nameof(body), required: true);
            return new DeferredWorkflowAction<ApiConnectionActionConfiguration>(() =>
            {
                var apiCallPath = "/api/studio/pdf-form";
                var apiCallHttpMethod = "post";
                var callPayload = new ApiConnectionActionInput(apiCallPath, apiCallHttpMethod, connectionId);
                callPayload.Body = ExpressionConverter.ConvertO(__workflow_body);
                return new ApiConnectionAction(callPayload);
            });
        }

        [ConnectorOperation(Type = ConnectorType.ApiManagement, ConnectorName = "zetaleap")]
        public IWorkflowAction<ApiConnectionActionConfiguration> MergePowerPointTemplate(Expression<Func<MergePowerPointTemplateBodyInput>> body)
        {
            var __workflow_body = WorkflowExpression.Compile(body, nameof(body), required: true);
            return new DeferredWorkflowAction<ApiConnectionActionConfiguration>(() =>
            {
                var apiCallPath = "/api/studio/pptx-merge";
                var apiCallHttpMethod = "post";
                var callPayload = new ApiConnectionActionInput(apiCallPath, apiCallHttpMethod, connectionId);
                callPayload.Body = ExpressionConverter.ConvertO(__workflow_body);
                return new ApiConnectionAction(callPayload);
            });
        }

        [ConnectorOperation(Type = ConnectorType.ApiManagement, ConnectorName = "zetaleap")]
        public IWorkflowAction<ApiConnectionActionConfiguration> ProcessConvertOrStripImage(Expression<Func<ProcessConvertOrStripImageBodyInput>> body)
        {
            var __workflow_body = WorkflowExpression.Compile(body, nameof(body), required: true);
            return new DeferredWorkflowAction<ApiConnectionActionConfiguration>(() =>
            {
                var apiCallPath = "/api/studio/image-tools";
                var apiCallHttpMethod = "post";
                var callPayload = new ApiConnectionActionInput(apiCallPath, apiCallHttpMethod, connectionId);
                callPayload.Body = ExpressionConverter.ConvertO(__workflow_body);
                return new ApiConnectionAction(callPayload);
            });
        }

        [ConnectorOperation(Type = ConnectorType.ApiManagement, ConnectorName = "zetaleap")]
        public IWorkflowAction<ApiConnectionActionConfiguration> ScanThreatAndExtractOcr(Expression<Func<ScanThreatAndExtractOcrBodyInput>> body)
        {
            var __workflow_body = WorkflowExpression.Compile(body, nameof(body), required: true);
            return new DeferredWorkflowAction<ApiConnectionActionConfiguration>(() =>
            {
                var apiCallPath = "/api/studio/scan-ocr";
                var apiCallHttpMethod = "post";
                var callPayload = new ApiConnectionActionInput(apiCallPath, apiCallHttpMethod, connectionId);
                callPayload.Body = ExpressionConverter.ConvertO(__workflow_body);
                return new ApiConnectionAction(callPayload);
            });
        }

        [ConnectorOperation(Type = ConnectorType.ApiManagement, ConnectorName = "zetaleap")]
        public IWorkflowAction<ApiConnectionActionConfiguration> GetAsyncRenderJob(Expression<Func<string>> jobId)
        {
            var __workflow_jobId = WorkflowExpression.Compile(jobId, nameof(jobId), required: true);
            return new DeferredWorkflowAction<ApiConnectionActionConfiguration>(() =>
            {
                var apiCallPath = ExpressionConverter.Convert(WorkflowExpression.GeneratedPath("/api/jobs/{0}", __workflow_jobId.WithUrlEncoding(1)));
                var apiCallHttpMethod = "get";
                var callPayload = new ApiConnectionActionInput(apiCallPath, apiCallHttpMethod, connectionId);
                return new ApiConnectionAction(callPayload);
            });
        }

        [ConnectorOperation(Type = ConnectorType.ApiManagement, ConnectorName = "zetaleap")]
        public IBodyWorkflowAction<ConvertFormatResponse, ApiConnectionActionConfiguration> ConvertFormat(Expression<Func<ConvertFormatBodyInput>> body)
        {
            var __workflow_body = WorkflowExpression.Compile(body, nameof(body), required: true);
            return new DeferredBodyAction<ConvertFormatResponse, ApiConnectionActionConfiguration>(() =>
            {
                var apiCallPath = "/api/tools/convert";
                var apiCallHttpMethod = "post";
                var callPayload = new ApiConnectionActionInput(apiCallPath, apiCallHttpMethod, connectionId);
                callPayload.Body = ExpressionConverter.ConvertO(__workflow_body);
                return new ApiConnectionAction<ConvertFormatResponse>(callPayload);
            });
        }

        [ConnectorOperation(Type = ConnectorType.ApiManagement, ConnectorName = "zetaleap")]
        public IBodyWorkflowAction<ListSftpProfilesResponse, ApiConnectionActionConfiguration> ListSftpProfiles()
        {
            return new DeferredBodyAction<ListSftpProfilesResponse, ApiConnectionActionConfiguration>(() =>
            {
                var apiCallPath = "/api/sftp/companies";
                var apiCallHttpMethod = "get";
                var callPayload = new ApiConnectionActionInput(apiCallPath, apiCallHttpMethod, connectionId);
                return new ApiConnectionAction<ListSftpProfilesResponse>(callPayload);
            });
        }

        [ConnectorOperation(Type = ConnectorType.ApiManagement, ConnectorName = "zetaleap")]
        public IBodyWorkflowAction<ListSftpDirectoryResponse, ApiConnectionActionConfiguration> ListSftpDirectory(Expression<Func<string>> companyId, Expression<Func<string>> path = null)
        {
            var __workflow_companyId = WorkflowExpression.Compile(companyId, nameof(companyId), required: true);
            var __workflow_path = WorkflowExpression.Compile(path, nameof(path), required: false);
            return new DeferredBodyAction<ListSftpDirectoryResponse, ApiConnectionActionConfiguration>(() =>
            {
                var apiCallPath = ExpressionConverter.Convert(WorkflowExpression.GeneratedPath("/api/sftp/{0}", __workflow_companyId.WithUrlEncoding(1)));
                var apiCallHttpMethod = "get";
                var callPayload = new ApiConnectionActionInput(apiCallPath, apiCallHttpMethod, connectionId);
                callPayload.Queries["path"] = Convert.ToString("/");
                if (__workflow_path != null)
                    callPayload.Queries["path"] = ExpressionConverter.Convert(__workflow_path);
                return new ApiConnectionAction<ListSftpDirectoryResponse>(callPayload);
            });
        }

        [ConnectorOperation(Type = ConnectorType.ApiManagement, ConnectorName = "zetaleap")]
        public IBodyWorkflowAction<string, ApiConnectionActionConfiguration> DownloadSftpFile(Expression<Func<string>> companyId, Expression<Func<string>> @file)
        {
            var __workflow_companyId = WorkflowExpression.Compile(companyId, nameof(companyId), required: true);
            var __workflow_file = WorkflowExpression.Compile(@file, nameof(@file), required: true);
            return new DeferredBodyAction<string, ApiConnectionActionConfiguration>(() =>
            {
                var apiCallPath = ExpressionConverter.Convert(WorkflowExpression.GeneratedPath("/api/sftp/{0}/download", __workflow_companyId.WithUrlEncoding(1)));
                var apiCallHttpMethod = "get";
                var callPayload = new ApiConnectionActionInput(apiCallPath, apiCallHttpMethod, connectionId);
                callPayload.Queries["file"] = ExpressionConverter.Convert(__workflow_file);
                return new ApiConnectionAction<string>(callPayload);
            });
        }

        [ConnectorOperation(Type = ConnectorType.ApiManagement, ConnectorName = "zetaleap")]
        public IBodyWorkflowAction<ListSftpVaultFilesResponse, ApiConnectionActionConfiguration> ListSftpVaultFiles()
        {
            return new DeferredBodyAction<ListSftpVaultFilesResponse, ApiConnectionActionConfiguration>(() =>
            {
                var apiCallPath = "/api/sftp/vault/files";
                var apiCallHttpMethod = "get";
                var callPayload = new ApiConnectionActionInput(apiCallPath, apiCallHttpMethod, connectionId);
                return new ApiConnectionAction<ListSftpVaultFilesResponse>(callPayload);
            });
        }

        [ConnectorOperation(Type = ConnectorType.ApiManagement, ConnectorName = "zetaleap")]
        public IBodyWorkflowAction<GetExchangeRatesResponse, ApiConnectionActionConfiguration> GetExchangeRates(Expression<Func<string>> @base = null, Expression<Func<string>> targets = null)
        {
            var __workflow_base = WorkflowExpression.Compile(@base, nameof(@base), required: false);
            var __workflow_targets = WorkflowExpression.Compile(targets, nameof(targets), required: false);
            return new DeferredBodyAction<GetExchangeRatesResponse, ApiConnectionActionConfiguration>(() =>
            {
                var apiCallPath = "/api/rates";
                var apiCallHttpMethod = "get";
                var callPayload = new ApiConnectionActionInput(apiCallPath, apiCallHttpMethod, connectionId);
                callPayload.Queries["base"] = Convert.ToString("USD");
                if (__workflow_base != null)
                    callPayload.Queries["base"] = ExpressionConverter.Convert(__workflow_base);
                if (__workflow_targets != null)
                    callPayload.Queries["targets"] = ExpressionConverter.Convert(__workflow_targets);
                return new ApiConnectionAction<GetExchangeRatesResponse>(callPayload);
            });
        }

        [ConnectorOperation(Type = ConnectorType.ApiManagement, ConnectorName = "zetaleap")]
        public IBodyWorkflowAction<ValidateUrlResponse, ApiConnectionActionConfiguration> ValidateUrl(Expression<Func<ValidateUrlBodyInput>> body)
        {
            var __workflow_body = WorkflowExpression.Compile(body, nameof(body), required: true);
            return new DeferredBodyAction<ValidateUrlResponse, ApiConnectionActionConfiguration>(() =>
            {
                var apiCallPath = "/api/tools/validate-url";
                var apiCallHttpMethod = "post";
                var callPayload = new ApiConnectionActionInput(apiCallPath, apiCallHttpMethod, connectionId);
                callPayload.Body = ExpressionConverter.ConvertO(__workflow_body);
                return new ApiConnectionAction<ValidateUrlResponse>(callPayload);
            });
        }

        [ConnectorOperation(Type = ConnectorType.ApiManagement, ConnectorName = "zetaleap")]
        public IBodyWorkflowAction<CreateShortUrlResponse, ApiConnectionActionConfiguration> CreateShortUrl(Expression<Func<CreateShortUrlBodyInput>> body)
        {
            var __workflow_body = WorkflowExpression.Compile(body, nameof(body), required: true);
            return new DeferredBodyAction<CreateShortUrlResponse, ApiConnectionActionConfiguration>(() =>
            {
                var apiCallPath = "/api/shorten";
                var apiCallHttpMethod = "post";
                var callPayload = new ApiConnectionActionInput(apiCallPath, apiCallHttpMethod, connectionId);
                callPayload.Body = ExpressionConverter.ConvertO(__workflow_body);
                return new ApiConnectionAction<CreateShortUrlResponse>(callPayload);
            });
        }

        [ConnectorOperation(Type = ConnectorType.ApiManagement, ConnectorName = "zetaleap")]
        public IBodyWorkflowAction<ListShortUrlsResponse, ApiConnectionActionConfiguration> ListShortUrls(Expression<Func<int>> page = null, Expression<Func<int>> limit = null)
        {
            var __workflow_page = WorkflowExpression.Compile(page, nameof(page), required: false);
            var __workflow_limit = WorkflowExpression.Compile(limit, nameof(limit), required: false);
            return new DeferredBodyAction<ListShortUrlsResponse, ApiConnectionActionConfiguration>(() =>
            {
                var apiCallPath = "/api/shorten";
                var apiCallHttpMethod = "get";
                var callPayload = new ApiConnectionActionInput(apiCallPath, apiCallHttpMethod, connectionId);
                callPayload.Queries["page"] = Convert.ToString(1);
                if (__workflow_page != null)
                    callPayload.Queries["page"] = ExpressionConverter.Convert(__workflow_page);
                callPayload.Queries["limit"] = Convert.ToString(20);
                if (__workflow_limit != null)
                    callPayload.Queries["limit"] = ExpressionConverter.Convert(__workflow_limit);
                return new ApiConnectionAction<ListShortUrlsResponse>(callPayload);
            });
        }

        [ConnectorOperation(Type = ConnectorType.ApiManagement, ConnectorName = "zetaleap")]
        public IBodyWorkflowAction<ListDriveItemsResponse, ApiConnectionActionConfiguration> ListDriveItems(Expression<Func<string>> folderId = null)
        {
            var __workflow_folderId = WorkflowExpression.Compile(folderId, nameof(folderId), required: false);
            return new DeferredBodyAction<ListDriveItemsResponse, ApiConnectionActionConfiguration>(() =>
            {
                var apiCallPath = "/api/drive/items";
                var apiCallHttpMethod = "get";
                var callPayload = new ApiConnectionActionInput(apiCallPath, apiCallHttpMethod, connectionId);
                if (__workflow_folderId != null)
                    callPayload.Queries["folderId"] = ExpressionConverter.Convert(__workflow_folderId);
                return new ApiConnectionAction<ListDriveItemsResponse>(callPayload);
            });
        }

        [ConnectorOperation(Type = ConnectorType.ApiManagement, ConnectorName = "zetaleap")]
        public IBodyWorkflowAction<CreateDriveFolderResponse, ApiConnectionActionConfiguration> CreateDriveFolder(Expression<Func<CreateDriveFolderBodyInput>> body)
        {
            var __workflow_body = WorkflowExpression.Compile(body, nameof(body), required: true);
            return new DeferredBodyAction<CreateDriveFolderResponse, ApiConnectionActionConfiguration>(() =>
            {
                var apiCallPath = "/api/drive/folders";
                var apiCallHttpMethod = "post";
                var callPayload = new ApiConnectionActionInput(apiCallPath, apiCallHttpMethod, connectionId);
                callPayload.Body = ExpressionConverter.ConvertO(__workflow_body);
                return new ApiConnectionAction<CreateDriveFolderResponse>(callPayload);
            });
        }
    }

    public class ZetaleapTriggers([ConnectionName] string connectionId)
    {
    }

    public class CreateEsignEnvelopeBodyInput
    {
        public CreateEsignEnvelopeBodyInput(string contractTitle, string contractBodyText)
        {
            this.ContractTitle = contractTitle;
            this.ContractBodyText = contractBodyText;
        }

        [JsonProperty("title", DefaultValueHandling = DefaultValueHandling.Include)]
        public string ContractTitle { get; set; }

        [JsonProperty("contractBody", DefaultValueHandling = DefaultValueHandling.Include)]
        public string ContractBodyText { get; set; }

        [JsonProperty("requesterName")]
        public string SenderNameOrDepartment { get; set; }

        [JsonProperty("signerName")]
        public string SignerFullLegalName { get; set; }

        [JsonProperty("signerEmail")]
        public string SignerWorkEmail { get; set; }

        [JsonProperty("signerCompany")]
        public string SignerCompany { get; set; }

        [JsonProperty("webhookUrl")]
        public string AutomatedWorkflowHttpsCallbackUrl { get; set; }

        [JsonProperty("expiresInHours", DefaultValueHandling = DefaultValueHandling.Include)]
        public int? ExpiryHours { get; set; } = 72;
    }

    public class CreateExternalIntakePortalBodyInput
    {
        public CreateExternalIntakePortalBodyInput(string portalTitle)
        {
            this.PortalTitle = portalTitle;
        }

        [JsonProperty("title", DefaultValueHandling = DefaultValueHandling.Include)]
        public string PortalTitle { get; set; }

        [JsonProperty("description")]
        public string RecipientInstructions { get; set; }

        [JsonProperty("requesterName")]
        public string RequestingTeam { get; set; }

        [JsonProperty("maxFiles", DefaultValueHandling = DefaultValueHandling.Include)]
        public int? MaxFileAttachments { get; set; } = 3;

        [JsonProperty("webhookUrl")]
        public string AutomatedWorkflowHttpsCallbackUrl { get; set; }
    }

    public class ParseBankStatementBodyInput
    {
        [JsonProperty("statementText")]
        public string RawMT940OrCamt053XmlText { get; set; }

        [JsonProperty("statementBase64")]
        public string OptionalBase64StatementFile { get; set; }

        [JsonProperty("includeXlsx", DefaultValueHandling = DefaultValueHandling.Include)]
        public bool? GenerateXlsxWorkbook { get; set; } = true;
    }

    public class RepairBrokenAiJsonBodyInput
    {
        public RepairBrokenAiJsonBodyInput(string rawLlmOutputText)
        {
            this.RawLlmOutputText = rawLlmOutputText;
        }

        [JsonProperty("rawText", DefaultValueHandling = DefaultValueHandling.Include)]
        public string RawLlmOutputText { get; set; }

        [JsonProperty("requiredKeys")]
        public string[] OptionalRequiredKeys { get; set; }
    }

    public class ChunkDocumentForAiBodyInput
    {
        public ChunkDocumentForAiBodyInput(string documentTextOrMarkdown)
        {
            this.DocumentTextOrMarkdown = documentTextOrMarkdown;
        }

        [JsonProperty("text", DefaultValueHandling = DefaultValueHandling.Include)]
        public string DocumentTextOrMarkdown { get; set; }

        [JsonProperty("maxTokensPerChunk", DefaultValueHandling = DefaultValueHandling.Include)]
        public int? MaxTokensPerChunk { get; set; } = 220;

        [JsonProperty("overlapTokens", DefaultValueHandling = DefaultValueHandling.Include)]
        public int? OverlapTokens { get; set; } = 30;
    }

    public class PopulateOrInspectOfficeTemplateBodyInput
    {
        [JsonProperty("mode", DefaultValueHandling = DefaultValueHandling.Include)]
        public BodyInputTemplateModeType? TemplateMode { get; set; } = global::Microsoft.Azure.Workflows.Sdk.Connectors.Zetaleap.BodyInputTemplateModeType.PopulateXlsx;

        [JsonProperty("fileBase64")]
        public string TemplateXlsxOrPptxOrDocxBase64 { get; set; }

        [JsonProperty("fileName", DefaultValueHandling = DefaultValueHandling.Include)]
        public string OutputFileName { get; set; } = "populated-quote.xlsx";

        [JsonProperty("data")]
        public JToken ScalarTagsAndLoopArraysJson { get; set; }
    }

    [Newtonsoft.Json.JsonConverter(typeof(Newtonsoft.Json.Converters.StringEnumConverter))]
    public enum BodyInputTemplateModeType
    {
        [EnumMember(Value = "populate_xlsx")]
        PopulateXlsx,
        [EnumMember(Value = "populate_pptx")]
        PopulatePptx,
        [EnumMember(Value = "inspect")]
        Inspect
    }

    public class ParseExcelToJsonBodyInput
    {
        public ParseExcelToJsonBodyInput(string excelXlsxFileContent)
        {
            this.ExcelXlsxFileContent = excelXlsxFileContent;
        }

        [JsonProperty("xlsxBase64", DefaultValueHandling = DefaultValueHandling.Include)]
        public string ExcelXlsxFileContent { get; set; }

        [JsonProperty("sheetName")]
        public string WorksheetName { get; set; }

        [JsonProperty("hasHeaderRow", DefaultValueHandling = DefaultValueHandling.Include)]
        public bool? FirstRowHasHeaders { get; set; } = true;
    }

    public class BuildExcelFromJsonBodyInput
    {
        public BuildExcelFromJsonBodyInput(JToken[] jsonRowsArray)
        {
            this.JsonRowsArray = jsonRowsArray;
        }

        [JsonProperty("fileName", DefaultValueHandling = DefaultValueHandling.Include)]
        public string OutputFileName { get; set; } = "export.xlsx";

        [JsonProperty("sheetName", DefaultValueHandling = DefaultValueHandling.Include)]
        public string WorksheetTabName { get; set; } = "Data";

        [JsonProperty("rows", DefaultValueHandling = DefaultValueHandling.Include)]
        public JToken[] JsonRowsArray { get; set; }
    }

    public class ParseEInvoiceXmlBodyInput
    {
        [JsonProperty("xml")]
        public string RawUblTROrPeppolXmlString { get; set; }

        [JsonProperty("xmlBase64")]
        public string OrBase64XmlAttachment { get; set; }
    }

    public class ManageZipArchiveBodyInput
    {
        [JsonProperty("mode", DefaultValueHandling = DefaultValueHandling.Include)]
        public ManageZipArchiveBodyInputModeType? Mode { get; set; } = global::Microsoft.Azure.Workflows.Sdk.Connectors.Zetaleap.ManageZipArchiveBodyInputModeType.Pack;

        [JsonProperty("archiveName", DefaultValueHandling = DefaultValueHandling.Include)]
        public string OutputArchiveName { get; set; } = "bundle.zip";

        [JsonProperty("zipBase64")]
        public string InputZipBase64 { get; set; }

        [JsonProperty("files")]
        public BodyInputFilesToPackTypeItem[] FilesToPack { get; set; }
    }

    [Newtonsoft.Json.JsonConverter(typeof(Newtonsoft.Json.Converters.StringEnumConverter))]
    public enum ManageZipArchiveBodyInputModeType
    {
        [EnumMember(Value = "pack")]
        Pack,
        [EnumMember(Value = "unpack")]
        Unpack
    }

    public class BodyInputFilesToPackTypeItem
    {
        [JsonProperty("fileName")]
        public string FileName { get; set; }

        [JsonProperty("text")]
        public string Text { get; set; }

        [JsonProperty("contentBase64")]
        public string ContentBase64 { get; set; }
    }

    public class CreateExternalMagicLinkBodyInput
    {
        [JsonProperty("mode", DefaultValueHandling = DefaultValueHandling.Include)]
        public CreateExternalMagicLinkBodyInputModeType? Mode { get; set; } = global::Microsoft.Azure.Workflows.Sdk.Connectors.Zetaleap.CreateExternalMagicLinkBodyInputModeType.Approval;

        [JsonProperty("title")]
        public string PortalHeadingOrSubject { get; set; }

        [JsonProperty("summary")]
        public string DescriptionOrInstructions { get; set; }

        [JsonProperty("requesterName")]
        public string RequesterName { get; set; }

        [JsonProperty("secretText")]
        public string OneTimeSecret { get; set; }

        [JsonProperty("webhookUrl")]
        public string HttpsCallbackUrlOnDecision { get; set; }

        [JsonProperty("expiresInHours", DefaultValueHandling = DefaultValueHandling.Include)]
        public int? ExpiresInHours { get; set; } = 48;
    }

    [Newtonsoft.Json.JsonConverter(typeof(Newtonsoft.Json.Converters.StringEnumConverter))]
    public enum CreateExternalMagicLinkBodyInputModeType
    {
        [EnumMember(Value = "approval")]
        Approval,
        [EnumMember(Value = "secret")]
        Secret
    }

    public class ValidateEmailDomainAndTaxIdBodyInput
    {
        [JsonProperty("email")]
        public string EmailAddress { get; set; }

        [JsonProperty("domain")]
        public string DomainName { get; set; }

        [JsonProperty("taxId")]
        public string _10DigitVknOr11DigitTckn { get; set; }
    }

    public class RenderExecutiveChartSvgBodyInput
    {
        [JsonProperty("chartType", DefaultValueHandling = DefaultValueHandling.Include)]
        public BodyInputChartTypeType? ChartType { get; set; } = global::Microsoft.Azure.Workflows.Sdk.Connectors.Zetaleap.BodyInputChartTypeType.Bar;

        [JsonProperty("theme", DefaultValueHandling = DefaultValueHandling.Include)]
        public BodyInputThemeType? Theme { get; set; } = global::Microsoft.Azure.Workflows.Sdk.Connectors.Zetaleap.BodyInputThemeType.Light;

        [JsonProperty("title")]
        public string ChartTitle { get; set; }

        [JsonProperty("subtitle")]
        public string ChartSubtitle { get; set; }

        [JsonProperty("labels")]
        public string[] CategoryLabels { get; set; }

        [JsonProperty("values")]
        public double[] NumericValues { get; set; }

        [JsonProperty("unit")]
        public string Unit { get; set; }
    }

    [Newtonsoft.Json.JsonConverter(typeof(Newtonsoft.Json.Converters.StringEnumConverter))]
    public enum BodyInputChartTypeType
    {
        [EnumMember(Value = "bar")]
        Bar,
        [EnumMember(Value = "donut")]
        Donut,
        [EnumMember(Value = "gauge")]
        Gauge
    }

    [Newtonsoft.Json.JsonConverter(typeof(Newtonsoft.Json.Converters.StringEnumConverter))]
    public enum BodyInputThemeType
    {
        [EnumMember(Value = "light")]
        Light,
        [EnumMember(Value = "dark")]
        Dark
    }

    public class ExtractDocxContentBodyInput
    {
        public ExtractDocxContentBodyInput(string wordFileBase64)
        {
            this.WordFileBase64 = wordFileBase64;
        }

        [JsonProperty("docxBase64", DefaultValueHandling = DefaultValueHandling.Include)]
        public string WordFileBase64 { get; set; }
    }

    public class CleanHtmlAndExtractTablesBodyInput
    {
        public CleanHtmlAndExtractTablesBodyInput(string rawHtmlBody)
        {
            this.RawHtmlBody = rawHtmlBody;
        }

        [JsonProperty("html", DefaultValueHandling = DefaultValueHandling.Include)]
        public string RawHtmlBody { get; set; }

        [JsonProperty("stripQuotedThread", DefaultValueHandling = DefaultValueHandling.Include)]
        public bool? StripQuotedReplyThread { get; set; } = true;

        [JsonProperty("stripSignature", DefaultValueHandling = DefaultValueHandling.Include)]
        public bool? StripEmailSignature { get; set; } = true;
    }

    public class ParseEmlEmailBodyInput
    {
        [JsonProperty("eml")]
        public string RawRfc5322EmlMimeString { get; set; }

        [JsonProperty("emlBase64")]
        public string OrBase64EmlFileContent { get; set; }
    }

    public class ConvertAndQueryXmlJsonBodyInput
    {
        [JsonProperty("mode", DefaultValueHandling = DefaultValueHandling.Include)]
        public ConvertAndQueryXmlJsonBodyInputModeType? Mode { get; set; } = global::Microsoft.Azure.Workflows.Sdk.Connectors.Zetaleap.ConvertAndQueryXmlJsonBodyInputModeType.XmlToJson;

        [JsonProperty("xml")]
        public string XmlString { get; set; }

        [JsonProperty("json")]
        public JToken JsonObject { get; set; }

        [JsonProperty("rootName", DefaultValueHandling = DefaultValueHandling.Include)]
        public string RootName { get; set; } = "Root";

        [JsonProperty("query")]
        public string DotOrFilterQuery { get; set; }
    }

    [Newtonsoft.Json.JsonConverter(typeof(Newtonsoft.Json.Converters.StringEnumConverter))]
    public enum ConvertAndQueryXmlJsonBodyInputModeType
    {
        [EnumMember(Value = "xml_to_json")]
        XmlToJson,
        [EnumMember(Value = "json_to_xml")]
        JsonToXml,
        [EnumMember(Value = "query_json")]
        QueryJson
    }

    public class CompareTextRedlineBodyInput
    {
        public CompareTextRedlineBodyInput(string originalText, string revisedText)
        {
            this.OriginalText = originalText;
            this.RevisedText = revisedText;
        }

        [JsonProperty("title")]
        public string DocumentOrClauseTitle { get; set; }

        [JsonProperty("originalText", DefaultValueHandling = DefaultValueHandling.Include)]
        public string OriginalText { get; set; }

        [JsonProperty("revisedText", DefaultValueHandling = DefaultValueHandling.Include)]
        public string RevisedText { get; set; }
    }

    public class RegexMatchExtractResponse
    {
        [JsonProperty("success")]
        public bool Success { get; set; }

        [JsonProperty("isMatch")]
        public bool IsMatch { get; set; }

        [JsonProperty("matchCount")]
        public int MatchCount { get; set; }

        [JsonProperty("firstMatch")]
        public string FirstMatch { get; set; }

        [JsonProperty("matches")]
        public string[] AllMatches { get; set; }

        [JsonProperty("replacedText")]
        public string ReplacedText { get; set; }
    }

    public class RegexMatchExtractBodyInput
    {
        public RegexMatchExtractBodyInput(string sourceText, string regExPattern)
        {
            this.SourceText = sourceText;
            this.RegExPattern = regExPattern;
        }

        [JsonProperty("text", DefaultValueHandling = DefaultValueHandling.Include)]
        public string SourceText { get; set; }

        [JsonProperty("pattern", DefaultValueHandling = DefaultValueHandling.Include)]
        public string RegExPattern { get; set; }

        [JsonProperty("flags", DefaultValueHandling = DefaultValueHandling.Include)]
        public string RegExFlags { get; set; } = "gi";

        [JsonProperty("mode", DefaultValueHandling = DefaultValueHandling.Include)]
        public RegexMatchExtractBodyInputModeType? Mode { get; set; } = global::Microsoft.Azure.Workflows.Sdk.Connectors.Zetaleap.RegexMatchExtractBodyInputModeType.Extract;

        [JsonProperty("replacement")]
        public string ReplacementText { get; set; }
    }

    [Newtonsoft.Json.JsonConverter(typeof(Newtonsoft.Json.Converters.StringEnumConverter))]
    public enum RegexMatchExtractBodyInputModeType
    {
        [EnumMember(Value = "extract")]
        Extract,
        [EnumMember(Value = "replace")]
        Replace,
        [EnumMember(Value = "split")]
        Split
    }

    public class ParseCsvToJsonResponse
    {
        [JsonProperty("success")]
        public bool Success { get; set; }

        [JsonProperty("delimiterUsed")]
        public string DetectedDelimiter { get; set; }

        [JsonProperty("rowCount")]
        public int RowCount { get; set; }

        [JsonProperty("headers")]
        public string[] ColumnHeaders { get; set; }

        [JsonProperty("rows")]
        public JToken[] ParsedJsonRows { get; set; }
    }

    public class ParseCsvToJsonBodyInput
    {
        public ParseCsvToJsonBodyInput(string rawCsvContent)
        {
            this.RawCsvContent = rawCsvContent;
        }

        [JsonProperty("csv", DefaultValueHandling = DefaultValueHandling.Include)]
        public string RawCsvContent { get; set; }

        [JsonProperty("delimiter", DefaultValueHandling = DefaultValueHandling.Include)]
        public string Delimiter { get; set; } = "auto";

        [JsonProperty("normalizeHeaders", DefaultValueHandling = DefaultValueHandling.Include)]
        public bool? NormalizeHeaders { get; set; } = true;

        [JsonProperty("autoType", DefaultValueHandling = DefaultValueHandling.Include)]
        public bool? AutoCastNumbersAndBooleans { get; set; } = true;
    }

    public class BuildTeamsAdaptiveCardResponse
    {
        [JsonProperty("success")]
        public bool Success { get; set; }

        [JsonProperty("schemaVersion")]
        public string AdaptiveCardVersion { get; set; }

        [JsonProperty("cardJsonString")]
        public string AdaptiveCardJsonString { get; set; }
    }

    public class BuildTeamsAdaptiveCardBodyInput
    {
        public BuildTeamsAdaptiveCardBodyInput(string cardTitle, string summaryBody)
        {
            this.CardTitle = cardTitle;
            this.SummaryBody = summaryBody;
        }

        [JsonProperty("template", DefaultValueHandling = DefaultValueHandling.Include)]
        public BodyInputCardTemplateType? CardTemplate { get; set; } = global::Microsoft.Azure.Workflows.Sdk.Connectors.Zetaleap.BodyInputCardTemplateType.Approval;

        [JsonProperty("title", DefaultValueHandling = DefaultValueHandling.Include)]
        public string CardTitle { get; set; }

        [JsonProperty("summary", DefaultValueHandling = DefaultValueHandling.Include)]
        public string SummaryBody { get; set; }

        [JsonProperty("metricValue")]
        public string HighlightMetric { get; set; }

        [JsonProperty("metricDelta")]
        public string MetricDelta { get; set; }

        [JsonProperty("primaryActionTitle")]
        public string ActionButtonLabel { get; set; }

        [JsonProperty("primaryActionUrl")]
        public string ActionButtonUrl { get; set; }
    }

    [Newtonsoft.Json.JsonConverter(typeof(Newtonsoft.Json.Converters.StringEnumConverter))]
    public enum BodyInputCardTemplateType
    {
        [EnumMember(Value = "approval")]
        Approval,
        [EnumMember(Value = "kpi")]
        Kpi,
        [EnumMember(Value = "incident")]
        Incident,
        [EnumMember(Value = "copilot")]
        Copilot
    }

    public class GenerateParseJsonSchemaResponse
    {
        [JsonProperty("success")]
        public bool Success { get; set; }

        [JsonProperty("schemaString")]
        public string ParseJsonSchemaString { get; set; }
    }

    public class GenerateParseJsonSchemaBodyInput
    {
        public GenerateParseJsonSchemaBodyInput(JToken sampleJsonObject)
        {
            this.SampleJsonObject = sampleJsonObject;
        }

        [JsonProperty("sample", DefaultValueHandling = DefaultValueHandling.Include)]
        public JToken SampleJsonObject { get; set; }

        [JsonProperty("nullSafe", DefaultValueHandling = DefaultValueHandling.Include)]
        public bool? AllowNullValues { get; set; } = true;
    }

    public class MaskSensitivePiiResponse
    {
        [JsonProperty("success")]
        public bool Success { get; set; }

        [JsonProperty("maskedText")]
        public string MaskedSafeText { get; set; }

        [JsonProperty("redactionCount")]
        public int RedactionCount { get; set; }
    }

    public class MaskSensitivePiiBodyInput
    {
        public MaskSensitivePiiBodyInput(string inputText)
        {
            this.InputText = inputText;
        }

        [JsonProperty("text", DefaultValueHandling = DefaultValueHandling.Include)]
        public string InputText { get; set; }
    }

    public class CalculateBusinessDaysResponse
    {
        [JsonProperty("success")]
        public bool Success { get; set; }

        [JsonProperty("resultDate")]
        public string TargetBusinessDate { get; set; }

        [JsonProperty("businessDays")]
        public int BusinessDays { get; set; }

        [JsonProperty("weekendDaysSkipped")]
        public int WeekendsSkipped { get; set; }
    }

    public class CalculateBusinessDaysBodyInput
    {
        public CalculateBusinessDaysBodyInput(string startDate)
        {
            this.StartDate = startDate;
        }

        [JsonProperty("startDate", DefaultValueHandling = DefaultValueHandling.Include)]
        public string StartDate { get; set; }

        [JsonProperty("daysToAdd", DefaultValueHandling = DefaultValueHandling.Include)]
        public int? BusinessDaysToAdd { get; set; } = 5;

        [JsonProperty("country", DefaultValueHandling = DefaultValueHandling.Include)]
        public string HolidayCountry { get; set; } = "US";
    }

    public class GenerateQrOrBarcodeResponse
    {
        [JsonProperty("success")]
        public bool Success { get; set; }

        [JsonProperty("svg")]
        public string RawSvgMarkup { get; set; }

        [JsonProperty("dataUri")]
        public string BusinessApplicationImageDataUri { get; set; }

        [JsonProperty("htmlImgTag")]
        public string EmailClientHtmlImageTag { get; set; }
    }

    public class GenerateQrOrBarcodeBodyInput
    {
        public GenerateQrOrBarcodeBodyInput(string encodedValueOrUrl)
        {
            this.EncodedValueOrUrl = encodedValueOrUrl;
        }

        [JsonProperty("format", DefaultValueHandling = DefaultValueHandling.Include)]
        public BodyInputCodeFormatType? CodeFormat { get; set; } = global::Microsoft.Azure.Workflows.Sdk.Connectors.Zetaleap.BodyInputCodeFormatType.Qr;

        [JsonProperty("value", DefaultValueHandling = DefaultValueHandling.Include)]
        public string EncodedValueOrUrl { get; set; }

        [JsonProperty("label")]
        public string OptionalHumanReadableCaption { get; set; }

        [JsonProperty("size", DefaultValueHandling = DefaultValueHandling.Include)]
        public int? SizeInPixels { get; set; } = 240;
    }

    [Newtonsoft.Json.JsonConverter(typeof(Newtonsoft.Json.Converters.StringEnumConverter))]
    public enum BodyInputCodeFormatType
    {
        [EnumMember(Value = "qr")]
        Qr,
        [EnumMember(Value = "code128")]
        Code128
    }

    public class ValidateIbanAndVatResponse
    {
        [JsonProperty("success")]
        public bool Success { get; set; }

        [JsonProperty("iban")]
        public JToken IbanValidationResult { get; set; }

        [JsonProperty("vat")]
        public JToken VatValidationResult { get; set; }
    }

    public class ValidateIbanAndVatBodyInput
    {
        [JsonProperty("iban")]
        public string IbanAccountNumber { get; set; }

        [JsonProperty("vatNumber")]
        public string EuukOrTRVatNumber { get; set; }
    }

    public class GenerateOutlookIcsInviteResponse
    {
        [JsonProperty("success")]
        public bool Success { get; set; }

        [JsonProperty("fileName")]
        public string AttachmentFileName { get; set; }

        [JsonProperty("icsText")]
        public string RawIcsContent { get; set; }

        [JsonProperty("icsBase64")]
        public string Base64ContentForEmailClient { get; set; }
    }

    public class GenerateOutlookIcsInviteBodyInput
    {
        public GenerateOutlookIcsInviteBodyInput(string meetingTitle, string startTimeIsoUtc)
        {
            this.MeetingTitle = meetingTitle;
            this.StartTimeIsoUtc = startTimeIsoUtc;
        }

        [JsonProperty("title", DefaultValueHandling = DefaultValueHandling.Include)]
        public string MeetingTitle { get; set; }

        [JsonProperty("startUtc", DefaultValueHandling = DefaultValueHandling.Include)]
        public string StartTimeIsoUtc { get; set; }

        [JsonProperty("durationMinutes", DefaultValueHandling = DefaultValueHandling.Include)]
        public int? DurationMinutes { get; set; } = 60;

        [JsonProperty("location")]
        public string LocationOrTeamChatLink { get; set; }

        [JsonProperty("description")]
        public string AgendaDescription { get; set; }

        [JsonProperty("organizerEmail")]
        public string OrganizerEmail { get; set; }
    }

    public class ComputeWebhookHmacResponse
    {
        [JsonProperty("success")]
        public bool Success { get; set; }

        [JsonProperty("signatureHex")]
        public string HexSignature { get; set; }

        [JsonProperty("signatureBase64")]
        public string Base64Signature { get; set; }

        [JsonProperty("verified")]
        public bool SignatureVerified { get; set; }
    }

    public class ComputeWebhookHmacBodyInput
    {
        public ComputeWebhookHmacBodyInput(string rawRequestBody, string webhookSigningSecret)
        {
            this.RawRequestBody = rawRequestBody;
            this.WebhookSigningSecret = webhookSigningSecret;
        }

        [JsonProperty("payload", DefaultValueHandling = DefaultValueHandling.Include)]
        public string RawRequestBody { get; set; }

        [JsonProperty("secret", DefaultValueHandling = DefaultValueHandling.Include)]
        public string WebhookSigningSecret { get; set; }

        [JsonProperty("algorithm", DefaultValueHandling = DefaultValueHandling.Include)]
        public BodyInputHashAlgorithmType? HashAlgorithm { get; set; } = global::Microsoft.Azure.Workflows.Sdk.Connectors.Zetaleap.BodyInputHashAlgorithmType.Sha256;

        [JsonProperty("providedSignature")]
        public string IncomingHeaderSignatureToVerify { get; set; }
    }

    [Newtonsoft.Json.JsonConverter(typeof(Newtonsoft.Json.Converters.StringEnumConverter))]
    public enum BodyInputHashAlgorithmType
    {
        [EnumMember(Value = "SHA-256")]
        Sha256,
        [EnumMember(Value = "SHA-512")]
        Sha512
    }

    public class MergeDocumentTemplateResponse
    {
        [JsonProperty("success")]
        public bool Success { get; set; }

        [JsonProperty("replacementsCount")]
        public int ReplacementsCount { get; set; }

        [JsonProperty("renderedText")]
        public string MergedTextOrHtml { get; set; }

        [JsonProperty("docxBase64")]
        public string MergedWordDocxBase64 { get; set; }
    }

    public class MergeDocumentTemplateBodyInput
    {
        public MergeDocumentTemplateBodyInput(JToken jsonKeyValueData)
        {
            this.JsonKeyValueData = jsonKeyValueData;
        }

        [JsonProperty("mode", DefaultValueHandling = DefaultValueHandling.Include)]
        public BodyInputMergeModeType? MergeMode { get; set; } = global::Microsoft.Azure.Workflows.Sdk.Connectors.Zetaleap.BodyInputMergeModeType.Mustache;

        [JsonProperty("template")]
        public string MustacheTextOrHtmlTemplate { get; set; }

        [JsonProperty("docxBase64")]
        public string WordDocxBase64Content { get; set; }

        [JsonProperty("values", DefaultValueHandling = DefaultValueHandling.Include)]
        public JToken JsonKeyValueData { get; set; }
    }

    [Newtonsoft.Json.JsonConverter(typeof(Newtonsoft.Json.Converters.StringEnumConverter))]
    public enum BodyInputMergeModeType
    {
        [EnumMember(Value = "mustache")]
        Mustache,
        [EnumMember(Value = "docx")]
        Docx
    }

    public class ConvertAmountToWordsResponse
    {
        [JsonProperty("success")]
        public bool Success { get; set; }

        [JsonProperty("data")]
        public ConvertAmountToWordsResponseDataType Data { get; set; }
    }

    public class ConvertAmountToWordsResponseDataType
    {
        [JsonProperty("words")]
        public string AmountInWords { get; set; }

        [JsonProperty("accountingCompact")]
        public string CheckOrEFaturaCompactString { get; set; }
    }

    public class ConvertAmountToWordsBodyInput
    {
        public ConvertAmountToWordsBodyInput(double invoiceAmount)
        {
            this.InvoiceAmount = invoiceAmount;
        }

        [JsonProperty("amount", DefaultValueHandling = DefaultValueHandling.Include)]
        public double InvoiceAmount { get; set; }

        [JsonProperty("currency", DefaultValueHandling = DefaultValueHandling.Include)]
        public BodyInputCurrencyCodeType? CurrencyCode { get; set; } = global::Microsoft.Azure.Workflows.Sdk.Connectors.Zetaleap.BodyInputCurrencyCodeType.Try;

        [JsonProperty("lang", DefaultValueHandling = DefaultValueHandling.Include)]
        public BodyInputLanguageType? Language { get; set; } = global::Microsoft.Azure.Workflows.Sdk.Connectors.Zetaleap.BodyInputLanguageType.Tr;
    }

    [Newtonsoft.Json.JsonConverter(typeof(Newtonsoft.Json.Converters.StringEnumConverter))]
    public enum BodyInputCurrencyCodeType
    {
        [EnumMember(Value = "TRY")]
        Try,
        [EnumMember(Value = "USD")]
        Usd,
        [EnumMember(Value = "EUR")]
        Eur,
        [EnumMember(Value = "GBP")]
        Gbp
    }

    [Newtonsoft.Json.JsonConverter(typeof(Newtonsoft.Json.Converters.StringEnumConverter))]
    public enum BodyInputLanguageType
    {
        [EnumMember(Value = "tr")]
        Tr,
        [EnumMember(Value = "en")]
        En,
        [EnumMember(Value = "de")]
        De,
        [EnumMember(Value = "fr")]
        Fr,
        [EnumMember(Value = "es")]
        Es,
        [EnumMember(Value = "it")]
        It,
        [EnumMember(Value = "nl")]
        Nl,
        [EnumMember(Value = "pt")]
        Pt,
        [EnumMember(Value = "pl")]
        Pl
    }

    public class DiffJsonRecordAuditResponse
    {
        [JsonProperty("success")]
        public bool Success { get; set; }

        [JsonProperty("data")]
        public DiffJsonRecordAuditResponseDataType Data { get; set; }
    }

    public class DiffJsonRecordAuditResponseDataType
    {
        [JsonProperty("hasChanges")]
        public bool HasChanges { get; set; }

        [JsonProperty("changedCount")]
        public int ChangedCount { get; set; }

        [JsonProperty("htmlAuditTable")]
        public string InlineHtmlAuditTable { get; set; }
    }

    public class DiffJsonRecordAuditBodyInput
    {
        public DiffJsonRecordAuditBodyInput(JToken beforeJsonSnapshot, JToken afterJsonSnapshot)
        {
            this.BeforeJsonSnapshot = beforeJsonSnapshot;
            this.AfterJsonSnapshot = afterJsonSnapshot;
        }

        [JsonProperty("before", DefaultValueHandling = DefaultValueHandling.Include)]
        public JToken BeforeJsonSnapshot { get; set; }

        [JsonProperty("after", DefaultValueHandling = DefaultValueHandling.Include)]
        public JToken AfterJsonSnapshot { get; set; }

        [JsonProperty("redactSecrets", DefaultValueHandling = DefaultValueHandling.Include)]
        public bool? MaskSensitiveKeys { get; set; } = true;
    }

    public class ManageTotpAuthenticatorBodyInput
    {
        [JsonProperty("mode", DefaultValueHandling = DefaultValueHandling.Include)]
        public ManageTotpAuthenticatorBodyInputModeType? Mode { get; set; } = global::Microsoft.Azure.Workflows.Sdk.Connectors.Zetaleap.ManageTotpAuthenticatorBodyInputModeType.Provision;

        [JsonProperty("secret")]
        public string Base32Secret { get; set; }

        [JsonProperty("token")]
        public string _6DigitOtpToken { get; set; }

        [JsonProperty("issuer", DefaultValueHandling = DefaultValueHandling.Include)]
        public string IssuerName { get; set; } = "Zetaleap";

        [JsonProperty("accountName")]
        public string AccountEmail { get; set; }
    }

    [Newtonsoft.Json.JsonConverter(typeof(Newtonsoft.Json.Converters.StringEnumConverter))]
    public enum ManageTotpAuthenticatorBodyInputModeType
    {
        [EnumMember(Value = "provision")]
        Provision,
        [EnumMember(Value = "verify")]
        Verify
    }

    public class AnalyzeCronScheduleBodyInput
    {
        [JsonProperty("expression", DefaultValueHandling = DefaultValueHandling.Include)]
        public string _5FieldCronExpression { get; set; } = "30 9 * * 1-5";

        [JsonProperty("utcOffsetHours", DefaultValueHandling = DefaultValueHandling.Include)]
        public int? UtcOffsetHours { get; set; } = 3;

        [JsonProperty("count", DefaultValueHandling = DefaultValueHandling.Include)]
        public int? NumberOfUpcomingRuns { get; set; } = 5;
    }

    public class BuildODataOrInspectJwtBodyInput
    {
        [JsonProperty("mode", DefaultValueHandling = DefaultValueHandling.Include)]
        public BuildODataOrInspectJwtBodyInputModeType? Mode { get; set; } = global::Microsoft.Azure.Workflows.Sdk.Connectors.Zetaleap.BuildODataOrInspectJwtBodyInputModeType.OData;

        [JsonProperty("token")]
        public string JwtToken { get; set; }

        [JsonProperty("logicalJoin", DefaultValueHandling = DefaultValueHandling.Include)]
        public BodyInputLogicalJoinType? LogicalJoin { get; set; } = global::Microsoft.Azure.Workflows.Sdk.Connectors.Zetaleap.BodyInputLogicalJoinType.And;
    }

    [Newtonsoft.Json.JsonConverter(typeof(Newtonsoft.Json.Converters.StringEnumConverter))]
    public enum BuildODataOrInspectJwtBodyInputModeType
    {
        [EnumMember(Value = "odata")]
        OData,
        [EnumMember(Value = "jwt")]
        Jwt
    }

    [Newtonsoft.Json.JsonConverter(typeof(Newtonsoft.Json.Converters.StringEnumConverter))]
    public enum BodyInputLogicalJoinType
    {
        [EnumMember(Value = "and")]
        And,
        [EnumMember(Value = "or")]
        Or
    }

    public class BuildSmartCampaignLinkBodyInput
    {
        [JsonProperty("channel", DefaultValueHandling = DefaultValueHandling.Include)]
        public BodyInputChannelType? Channel { get; set; } = global::Microsoft.Azure.Workflows.Sdk.Connectors.Zetaleap.BodyInputChannelType.Whatsapp;

        [JsonProperty("phone")]
        public string MessagingPhone { get; set; }

        [JsonProperty("teamsUserEmail")]
        public string TeamChatUserEmail { get; set; }

        [JsonProperty("targetUrl")]
        public string TargetUrl { get; set; }

        [JsonProperty("message")]
        public string PreFilledMessage { get; set; }
    }

    [Newtonsoft.Json.JsonConverter(typeof(Newtonsoft.Json.Converters.StringEnumConverter))]
    public enum BodyInputChannelType
    {
        [EnumMember(Value = "whatsapp")]
        Whatsapp,
        [EnumMember(Value = "teams")]
        Teams,
        [EnumMember(Value = "utm")]
        Utm
    }

    public class GeneratePaymentQrCardBodyInput
    {
        [JsonProperty("standard", DefaultValueHandling = DefaultValueHandling.Include)]
        public BodyInputPaymentQRStandardType? PaymentQRStandard { get; set; } = global::Microsoft.Azure.Workflows.Sdk.Connectors.Zetaleap.BodyInputPaymentQRStandardType.SepaEpc;

        [JsonProperty("beneficiaryName")]
        public string BeneficiaryLegalName { get; set; }

        [JsonProperty("iban")]
        public string BeneficiaryIban { get; set; }

        [JsonProperty("bic")]
        public string OptionalSwiftOrBicCode { get; set; }

        [JsonProperty("amount")]
        public double? PaymentAmount { get; set; }

        [JsonProperty("currency", DefaultValueHandling = DefaultValueHandling.Include)]
        public BodyInputCurrencyCodeType? CurrencyCode { get; set; } = global::Microsoft.Azure.Workflows.Sdk.Connectors.Zetaleap.BodyInputCurrencyCodeType.Eur;

        [JsonProperty("remittanceText")]
        public string InvoiceOrRemittanceReference { get; set; }

        [JsonProperty("paymentUrl")]
        public string HttpsCheckoutLink { get; set; }
    }

    [Newtonsoft.Json.JsonConverter(typeof(Newtonsoft.Json.Converters.StringEnumConverter))]
    public enum BodyInputPaymentQRStandardType
    {
        [EnumMember(Value = "sepa_epc")]
        SepaEpc,
        [EnumMember(Value = "tr_fast")]
        TrFast,
        [EnumMember(Value = "payment_url")]
        PaymentUrl
    }

    public class FuzzyMatchAndDeduplicateRecordsBodyInput
    {
        [JsonProperty("mode", DefaultValueHandling = DefaultValueHandling.Include)]
        public FuzzyMatchAndDeduplicateRecordsBodyInputOperationModeType? OperationMode { get; set; } = global::Microsoft.Azure.Workflows.Sdk.Connectors.Zetaleap.FuzzyMatchAndDeduplicateRecordsBodyInputOperationModeType.Match;

        [JsonProperty("query")]
        public string TargetVendorOrCustomerName { get; set; }

        [JsonProperty("candidates")]
        public JToken[] CandidateRecordsArray { get; set; }

        [JsonProperty("records")]
        public JToken[] RecordsArrayToDeduplicate { get; set; }

        [JsonProperty("keyField", DefaultValueHandling = DefaultValueHandling.Include)]
        public string FieldNameToCompare { get; set; } = "name";

        [JsonProperty("threshold", DefaultValueHandling = DefaultValueHandling.Include)]
        public double? SimilarityThreshold { get; set; } = 0.78;
    }

    [Newtonsoft.Json.JsonConverter(typeof(Newtonsoft.Json.Converters.StringEnumConverter))]
    public enum FuzzyMatchAndDeduplicateRecordsBodyInputOperationModeType
    {
        [EnumMember(Value = "match")]
        Match,
        [EnumMember(Value = "deduplicate")]
        Deduplicate
    }

    public class RenderCelebrationCardResponse
    {
        [JsonProperty("success")]
        public bool Success { get; set; }

        [JsonProperty("format")]
        public string Format { get; set; }

        [JsonProperty("mimeType")]
        public string MimeType { get; set; }

        [JsonProperty("base64")]
        public string ImageBase64ContentBytes { get; set; }

        [JsonProperty("dataUri")]
        public string EmbeddableDataUri { get; set; }
    }

    public class RenderCelebrationCardBodyInput
    {
        public RenderCelebrationCardBodyInput(string recipientName)
        {
            this.RecipientName = recipientName;
        }

        [JsonProperty("occasion", DefaultValueHandling = DefaultValueHandling.Include)]
        public BodyInputOccasionTemplateType? OccasionTemplate { get; set; } = global::Microsoft.Azure.Workflows.Sdk.Connectors.Zetaleap.BodyInputOccasionTemplateType.Birthday;

        [JsonProperty("theme", DefaultValueHandling = DefaultValueHandling.Include)]
        public BodyInputColorThemeType? ColorTheme { get; set; } = global::Microsoft.Azure.Workflows.Sdk.Connectors.Zetaleap.BodyInputColorThemeType.ConfettiLight;

        [JsonProperty("lang", DefaultValueHandling = DefaultValueHandling.Include)]
        public BodyInputCountryOrCardLanguageType? CountryOrCardLanguage { get; set; } = global::Microsoft.Azure.Workflows.Sdk.Connectors.Zetaleap.BodyInputCountryOrCardLanguageType.En;

        [JsonProperty("format", DefaultValueHandling = DefaultValueHandling.Include)]
        public RenderCelebrationCardBodyInputOutputFormatType? OutputFormat { get; set; } = global::Microsoft.Azure.Workflows.Sdk.Connectors.Zetaleap.RenderCelebrationCardBodyInputOutputFormatType.Gif;

        [JsonProperty("name", DefaultValueHandling = DefaultValueHandling.Include)]
        public string RecipientName { get; set; }

        [JsonProperty("roleOrDept")]
        public string RoleOrDepartment { get; set; }

        [JsonProperty("badgeText")]
        public string MilestoneBadgeText { get; set; }

        [JsonProperty("message")]
        public string CustomGreetingMessage { get; set; }

        [JsonProperty("companyName")]
        public string CompanyName { get; set; }

        [JsonProperty("senderName")]
        public string SenderName { get; set; }

        [JsonProperty("avatarBase64")]
        public string RecipientPhotoBase64 { get; set; }
    }

    [Newtonsoft.Json.JsonConverter(typeof(Newtonsoft.Json.Converters.StringEnumConverter))]
    public enum BodyInputOccasionTemplateType
    {
        [EnumMember(Value = "birthday")]
        Birthday,
        [EnumMember(Value = "welcome")]
        Welcome,
        [EnumMember(Value = "anniversary")]
        Anniversary,
        [EnumMember(Value = "promotion")]
        Promotion,
        [EnumMember(Value = "kudos")]
        Kudos,
        [EnumMember(Value = "deal_won")]
        DealWon,
        [EnumMember(Value = "ship_it")]
        ShipIt,
        [EnumMember(Value = "holiday")]
        Holiday
    }

    [Newtonsoft.Json.JsonConverter(typeof(Newtonsoft.Json.Converters.StringEnumConverter))]
    public enum BodyInputColorThemeType
    {
        [EnumMember(Value = "confetti_light")]
        ConfettiLight,
        [EnumMember(Value = "midnight_neon")]
        MidnightNeon,
        [EnumMember(Value = "golden_executive")]
        GoldenExecutive,
        [EnumMember(Value = "emerald_aurora")]
        EmeraldAurora
    }

    [Newtonsoft.Json.JsonConverter(typeof(Newtonsoft.Json.Converters.StringEnumConverter))]
    public enum BodyInputCountryOrCardLanguageType
    {
        [EnumMember(Value = "en")]
        En,
        [EnumMember(Value = "tr")]
        Tr,
        [EnumMember(Value = "de")]
        De,
        [EnumMember(Value = "fr")]
        Fr,
        [EnumMember(Value = "es")]
        Es,
        [EnumMember(Value = "it")]
        It,
        [EnumMember(Value = "nl")]
        Nl,
        [EnumMember(Value = "pt")]
        Pt,
        [EnumMember(Value = "pl")]
        Pl,
        [EnumMember(Value = "ja")]
        Ja
    }

    [Newtonsoft.Json.JsonConverter(typeof(Newtonsoft.Json.Converters.StringEnumConverter))]
    public enum RenderCelebrationCardBodyInputOutputFormatType
    {
        [EnumMember(Value = "gif")]
        Gif,
        [EnumMember(Value = "png")]
        Png,
        [EnumMember(Value = "svg")]
        Svg
    }

    public class RenderHtmlToPdfResponse
    {
        [JsonProperty("success")]
        public bool Success { get; set; }

        [JsonProperty("pageCount")]
        public int PageCount { get; set; }

        [JsonProperty("byteSize")]
        public int ByteSize { get; set; }

        [JsonProperty("pdfBase64")]
        public string PdfBase64ContentBytes { get; set; }

        [JsonProperty("dataUri")]
        public string PdfDataUri { get; set; }
    }

    public class RenderHtmlToPdfBodyInput
    {
        public RenderHtmlToPdfBodyInput(string htmlDocumentContent)
        {
            this.HtmlDocumentContent = htmlDocumentContent;
        }

        [JsonProperty("html", DefaultValueHandling = DefaultValueHandling.Include)]
        public string HtmlDocumentContent { get; set; }

        [JsonProperty("css")]
        public string OptionalCssStylesheet { get; set; }

        [JsonProperty("pageFormat", DefaultValueHandling = DefaultValueHandling.Include)]
        public BodyInputPaperFormatType? PaperFormat { get; set; } = global::Microsoft.Azure.Workflows.Sdk.Connectors.Zetaleap.BodyInputPaperFormatType.A4;

        [JsonProperty("landscape", DefaultValueHandling = DefaultValueHandling.Include)]
        public bool? LandscapeOrientation { get; set; } = false;

        [JsonProperty("marginMm", DefaultValueHandling = DefaultValueHandling.Include)]
        public int? PageMargin { get; set; } = 14;
    }

    [Newtonsoft.Json.JsonConverter(typeof(Newtonsoft.Json.Converters.StringEnumConverter))]
    public enum BodyInputPaperFormatType
    {
        A4,
        Letter
    }

    public class ProcessPdfDocumentResponse
    {
        [JsonProperty("success")]
        public bool Success { get; set; }

        [JsonProperty("pageCount")]
        public int PageCount { get; set; }

        [JsonProperty("pdfBase64")]
        public string ProcessedPdfBase64 { get; set; }
    }

    public class ProcessPdfDocumentBodyInput
    {
        public ProcessPdfDocumentBodyInput(BodyInputPdfOperationType pdfOperation)
        {
            this.PdfOperation = pdfOperation;
        }

        [JsonProperty("operation", DefaultValueHandling = DefaultValueHandling.Include)]
        public BodyInputPdfOperationType PdfOperation { get; set; }

        [JsonProperty("pdfBase64")]
        public string SourcePdfBase64 { get; set; }

        [JsonProperty("pdfsBase64")]
        public string[] PdfsArray { get; set; }

        [JsonProperty("watermarkText")]
        public string DiagonalWatermarkText { get; set; }

        [JsonProperty("addPageNumbers", DefaultValueHandling = DefaultValueHandling.Include)]
        public bool? AddFooterPageNumbers { get; set; } = true;

        [JsonProperty("pages")]
        public int[] _1BasedPageNumbers { get; set; }
    }

    [Newtonsoft.Json.JsonConverter(typeof(Newtonsoft.Json.Converters.StringEnumConverter))]
    public enum BodyInputPdfOperationType
    {
        [EnumMember(Value = "merge")]
        Merge,
        [EnumMember(Value = "watermark")]
        Watermark,
        [EnumMember(Value = "extract")]
        Extract
    }

    public class GenerateEmailSignatureResponse
    {
        [JsonProperty("success")]
        public bool Success { get; set; }

        [JsonProperty("data")]
        public GenerateEmailSignatureResponseDataType Data { get; set; }
    }

    public class GenerateEmailSignatureResponseDataType
    {
        [JsonProperty("htmlSignature")]
        public string EmailClientHtmlSignature { get; set; }

        [JsonProperty("vcardBase64")]
        public string VCardVcfBase64 { get; set; }

        [JsonProperty("qrSvgDataUri")]
        public string QrvCardSvgDataUri { get; set; }
    }

    public class GenerateEmailSignatureBodyInput
    {
        public GenerateEmailSignatureBodyInput(string employeeFullName)
        {
            this.EmployeeFullName = employeeFullName;
        }

        [JsonProperty("fullName", DefaultValueHandling = DefaultValueHandling.Include)]
        public string EmployeeFullName { get; set; }

        [JsonProperty("jobTitle")]
        public string JobTitle { get; set; }

        [JsonProperty("department")]
        public string Department { get; set; }

        [JsonProperty("companyName")]
        public string CompanyName { get; set; }

        [JsonProperty("email")]
        public string WorkEmail { get; set; }

        [JsonProperty("phone")]
        public string WorkPhone { get; set; }

        [JsonProperty("website")]
        public string CompanyWebsite { get; set; }

        [JsonProperty("brandColor", DefaultValueHandling = DefaultValueHandling.Include)]
        public string BrandHexColor { get; set; } = "#0067b8";
    }

    public class GenerateProgressBannerSvgResponse
    {
        [JsonProperty("success")]
        public bool Success { get; set; }

        [JsonProperty("data")]
        public GenerateProgressBannerSvgResponseDataType Data { get; set; }
    }

    public class GenerateProgressBannerSvgResponseDataType
    {
        [JsonProperty("svg")]
        public string RawSvgMarkup { get; set; }

        [JsonProperty("dataUri")]
        public string SvgDataUri { get; set; }

        [JsonProperty("percent")]
        public double CalculatedPercentage { get; set; }
    }

    public class GenerateProgressBannerSvgBodyInput
    {
        public GenerateProgressBannerSvgBodyInput(string bannerTitle, double currentValue, double targetValue)
        {
            this.BannerTitle = bannerTitle;
            this.CurrentValue = currentValue;
            this.TargetValue = targetValue;
        }

        [JsonProperty("title", DefaultValueHandling = DefaultValueHandling.Include)]
        public string BannerTitle { get; set; }

        [JsonProperty("currentValue", DefaultValueHandling = DefaultValueHandling.Include)]
        public double CurrentValue { get; set; }

        [JsonProperty("targetValue", DefaultValueHandling = DefaultValueHandling.Include)]
        public double TargetValue { get; set; }

        [JsonProperty("unit")]
        public string UnitLabel { get; set; }

        [JsonProperty("accentColor", DefaultValueHandling = DefaultValueHandling.Include)]
        public string AccentHexColor { get; set; } = "#0078d4";
    }

    public class ConvertOfficeToPdfBodyInput
    {
        public ConvertOfficeToPdfBodyInput(string officeFileBase64ContentBytes)
        {
            this.OfficeFileBase64ContentBytes = officeFileBase64ContentBytes;
        }

        [JsonProperty("fileName", DefaultValueHandling = DefaultValueHandling.Include)]
        public string SourceFileName { get; set; } = "document.docx";

        [JsonProperty("fileBase64", DefaultValueHandling = DefaultValueHandling.Include)]
        public string OfficeFileBase64ContentBytes { get; set; }
    }

    public class ProtectOrUnlockPdfBodyInput
    {
        public ProtectOrUnlockPdfBodyInput(string sourcePdfBase64, string userPassword)
        {
            this.SourcePdfBase64 = sourcePdfBase64;
            this.UserPassword = userPassword;
        }

        [JsonProperty("mode", DefaultValueHandling = DefaultValueHandling.Include)]
        public BodyInputSecurityModeType? SecurityMode { get; set; } = global::Microsoft.Azure.Workflows.Sdk.Connectors.Zetaleap.BodyInputSecurityModeType.Protect;

        [JsonProperty("pdfBase64", DefaultValueHandling = DefaultValueHandling.Include)]
        public string SourcePdfBase64 { get; set; }

        [JsonProperty("password", DefaultValueHandling = DefaultValueHandling.Include)]
        public string UserPassword { get; set; }

        [JsonProperty("ownerPassword")]
        public string OptionalOwnerPassword { get; set; }

        [JsonProperty("allowPrint", DefaultValueHandling = DefaultValueHandling.Include)]
        public bool? AllowPrinting { get; set; } = true;
    }

    [Newtonsoft.Json.JsonConverter(typeof(Newtonsoft.Json.Converters.StringEnumConverter))]
    public enum BodyInputSecurityModeType
    {
        [EnumMember(Value = "protect")]
        Protect,
        [EnumMember(Value = "unlock")]
        Unlock
    }

    public class CompressPdfDocumentBodyInput
    {
        public CompressPdfDocumentBodyInput(string sourcePdfBase64)
        {
            this.SourcePdfBase64 = sourcePdfBase64;
        }

        [JsonProperty("pdfBase64", DefaultValueHandling = DefaultValueHandling.Include)]
        public string SourcePdfBase64 { get; set; }

        [JsonProperty("preset", DefaultValueHandling = DefaultValueHandling.Include)]
        public BodyInputCompressionQualityPresetType? CompressionQualityPreset { get; set; } = global::Microsoft.Azure.Workflows.Sdk.Connectors.Zetaleap.BodyInputCompressionQualityPresetType.Ebook;
    }

    [Newtonsoft.Json.JsonConverter(typeof(Newtonsoft.Json.Converters.StringEnumConverter))]
    public enum BodyInputCompressionQualityPresetType
    {
        [EnumMember(Value = "screen")]
        Screen,
        [EnumMember(Value = "ebook")]
        Ebook,
        [EnumMember(Value = "printer")]
        Printer
    }

    public class ConvertPdfAndImagesBodyInput
    {
        [JsonProperty("mode", DefaultValueHandling = DefaultValueHandling.Include)]
        public ConvertPdfAndImagesBodyInputConversionModeType? ConversionMode { get; set; } = global::Microsoft.Azure.Workflows.Sdk.Connectors.Zetaleap.ConvertPdfAndImagesBodyInputConversionModeType.PdfToImages;

        [JsonProperty("pdfBase64")]
        public string SourcePdfBase64 { get; set; }

        [JsonProperty("format", DefaultValueHandling = DefaultValueHandling.Include)]
        public BodyInputImageFormatType? ImageFormat { get; set; } = global::Microsoft.Azure.Workflows.Sdk.Connectors.Zetaleap.BodyInputImageFormatType.Png;

        [JsonProperty("dpi", DefaultValueHandling = DefaultValueHandling.Include)]
        public int? RenderDpi { get; set; } = 150;

        [JsonProperty("imagesBase64")]
        public string[] ImagesBase64Array { get; set; }
    }

    [Newtonsoft.Json.JsonConverter(typeof(Newtonsoft.Json.Converters.StringEnumConverter))]
    public enum ConvertPdfAndImagesBodyInputConversionModeType
    {
        [EnumMember(Value = "pdf_to_images")]
        PdfToImages,
        [EnumMember(Value = "images_to_pdf")]
        ImagesToPdf
    }

    [Newtonsoft.Json.JsonConverter(typeof(Newtonsoft.Json.Converters.StringEnumConverter))]
    public enum BodyInputImageFormatType
    {
        [EnumMember(Value = "png")]
        Png,
        [EnumMember(Value = "jpeg")]
        Jpeg
    }

    public class StampCorporateSealOnPdfBodyInput
    {
        public StampCorporateSealOnPdfBodyInput(string sourcePdfBase64)
        {
            this.SourcePdfBase64 = sourcePdfBase64;
        }

        [JsonProperty("pdfBase64", DefaultValueHandling = DefaultValueHandling.Include)]
        public string SourcePdfBase64 { get; set; }

        [JsonProperty("sealTitle", DefaultValueHandling = DefaultValueHandling.Include)]
        public string SealHeading { get; set; } = "APPROVED";

        [JsonProperty("sealSubtitle")]
        public string ApproverOrDepartmentSubtitle { get; set; }

        [JsonProperty("sealColor", DefaultValueHandling = DefaultValueHandling.Include)]
        public string SealHexColor { get; set; } = "#059669";

        [JsonProperty("position", DefaultValueHandling = DefaultValueHandling.Include)]
        public BodyInputPositionType? Position { get; set; } = global::Microsoft.Azure.Workflows.Sdk.Connectors.Zetaleap.BodyInputPositionType.BottomRight;

        [JsonProperty("stampImageBase64")]
        public string OptionalCustomPngStampBase64 { get; set; }
    }

    [Newtonsoft.Json.JsonConverter(typeof(Newtonsoft.Json.Converters.StringEnumConverter))]
    public enum BodyInputPositionType
    {
        [EnumMember(Value = "bottom-right")]
        BottomRight,
        [EnumMember(Value = "bottom-left")]
        BottomLeft,
        [EnumMember(Value = "top-right")]
        TopRight,
        [EnumMember(Value = "top-left")]
        TopLeft,
        [EnumMember(Value = "center")]
        Center
    }

    public class InspectOrFillPdfAcroFormBodyInput
    {
        public InspectOrFillPdfAcroFormBodyInput(string fillablePdfBase64)
        {
            this.FillablePdfBase64 = fillablePdfBase64;
        }

        [JsonProperty("mode", DefaultValueHandling = DefaultValueHandling.Include)]
        public BodyInputFormModeType? FormMode { get; set; } = global::Microsoft.Azure.Workflows.Sdk.Connectors.Zetaleap.BodyInputFormModeType.Inspect;

        [JsonProperty("pdfBase64", DefaultValueHandling = DefaultValueHandling.Include)]
        public string FillablePdfBase64 { get; set; }

        [JsonProperty("fields")]
        public JToken FieldKeyValueMap { get; set; }

        [JsonProperty("flatten", DefaultValueHandling = DefaultValueHandling.Include)]
        public bool? FlattenFormFields { get; set; } = true;
    }

    [Newtonsoft.Json.JsonConverter(typeof(Newtonsoft.Json.Converters.StringEnumConverter))]
    public enum BodyInputFormModeType
    {
        [EnumMember(Value = "inspect")]
        Inspect,
        [EnumMember(Value = "fill")]
        Fill
    }

    public class MergePowerPointTemplateBodyInput
    {
        public MergePowerPointTemplateBodyInput(string templatePptxBase64, JToken slideTagKeyValueMap)
        {
            this.TemplatePptxBase64 = templatePptxBase64;
            this.SlideTagKeyValueMap = slideTagKeyValueMap;
        }

        [JsonProperty("pptxBase64", DefaultValueHandling = DefaultValueHandling.Include)]
        public string TemplatePptxBase64 { get; set; }

        [JsonProperty("values", DefaultValueHandling = DefaultValueHandling.Include)]
        public JToken SlideTagKeyValueMap { get; set; }

        [JsonProperty("outputFormat", DefaultValueHandling = DefaultValueHandling.Include)]
        public MergePowerPointTemplateBodyInputOutputFormatType? OutputFormat { get; set; } = global::Microsoft.Azure.Workflows.Sdk.Connectors.Zetaleap.MergePowerPointTemplateBodyInputOutputFormatType.Pdf;
    }

    [Newtonsoft.Json.JsonConverter(typeof(Newtonsoft.Json.Converters.StringEnumConverter))]
    public enum MergePowerPointTemplateBodyInputOutputFormatType
    {
        [EnumMember(Value = "pptx")]
        Pptx,
        [EnumMember(Value = "pdf")]
        Pdf
    }

    public class ProcessConvertOrStripImageBodyInput
    {
        public ProcessConvertOrStripImageBodyInput(string sourceImageBase64)
        {
            this.SourceImageBase64 = sourceImageBase64;
        }

        [JsonProperty("imageBase64", DefaultValueHandling = DefaultValueHandling.Include)]
        public string SourceImageBase64 { get; set; }

        [JsonProperty("outputFormat", DefaultValueHandling = DefaultValueHandling.Include)]
        public BodyInputTargetImageFormatType? TargetImageFormat { get; set; } = global::Microsoft.Azure.Workflows.Sdk.Connectors.Zetaleap.BodyInputTargetImageFormatType.Webp;

        [JsonProperty("width")]
        public int? TargetMaxWidth { get; set; }

        [JsonProperty("height")]
        public int? TargetMaxHeight { get; set; }

        [JsonProperty("quality", DefaultValueHandling = DefaultValueHandling.Include)]
        public int? CompressionQuality { get; set; } = 82;

        [JsonProperty("stripExif", DefaultValueHandling = DefaultValueHandling.Include)]
        public bool? StripExifOrGpsMetadata { get; set; } = true;

        [JsonProperty("watermarkText")]
        public string OptionalWatermarkLabel { get; set; }
    }

    [Newtonsoft.Json.JsonConverter(typeof(Newtonsoft.Json.Converters.StringEnumConverter))]
    public enum BodyInputTargetImageFormatType
    {
        [EnumMember(Value = "webp")]
        Webp,
        [EnumMember(Value = "jpeg")]
        Jpeg,
        [EnumMember(Value = "png")]
        Png
    }

    public class ScanThreatAndExtractOcrBodyInput
    {
        public ScanThreatAndExtractOcrBodyInput(string fileBase64ContentBytes)
        {
            this.FileBase64ContentBytes = fileBase64ContentBytes;
        }

        [JsonProperty("mode", DefaultValueHandling = DefaultValueHandling.Include)]
        public ScanThreatAndExtractOcrBodyInputOperationModeType? OperationMode { get; set; } = global::Microsoft.Azure.Workflows.Sdk.Connectors.Zetaleap.ScanThreatAndExtractOcrBodyInputOperationModeType.ScanAndOcr;

        [JsonProperty("fileName", DefaultValueHandling = DefaultValueHandling.Include)]
        public string UploadedFileName { get; set; } = "upload.png";

        [JsonProperty("fileBase64", DefaultValueHandling = DefaultValueHandling.Include)]
        public string FileBase64ContentBytes { get; set; }

        [JsonProperty("lang", DefaultValueHandling = DefaultValueHandling.Include)]
        public BodyInputOcrLanguageType? OcrLanguage { get; set; } = global::Microsoft.Azure.Workflows.Sdk.Connectors.Zetaleap.BodyInputOcrLanguageType.EngTur;
    }

    [Newtonsoft.Json.JsonConverter(typeof(Newtonsoft.Json.Converters.StringEnumConverter))]
    public enum ScanThreatAndExtractOcrBodyInputOperationModeType
    {
        [EnumMember(Value = "scan_and_ocr")]
        ScanAndOcr,
        [EnumMember(Value = "scan_only")]
        ScanOnly,
        [EnumMember(Value = "ocr_only")]
        OcrOnly
    }

    [Newtonsoft.Json.JsonConverter(typeof(Newtonsoft.Json.Converters.StringEnumConverter))]
    public enum BodyInputOcrLanguageType
    {
        [EnumMember(Value = "eng+tur")]
        EngTur,
        [EnumMember(Value = "eng")]
        Eng,
        [EnumMember(Value = "tur")]
        Tur,
        [EnumMember(Value = "deu")]
        Deu
    }

    public class ConvertFormatResponse
    {
        [JsonProperty("success")]
        public bool Success { get; set; }

        [JsonProperty("result")]
        public string ConvertedOutput { get; set; }
    }

    public class ConvertFormatBodyInput
    {
        public ConvertFormatBodyInput(string inputContent)
        {
            this.InputContent = inputContent;
        }

        [JsonProperty("mode", DefaultValueHandling = DefaultValueHandling.Include)]
        public ConvertFormatBodyInputConversionModeType ConversionMode { get; set; } = global::Microsoft.Azure.Workflows.Sdk.Connectors.Zetaleap.ConvertFormatBodyInputConversionModeType.Md2html;

        [JsonProperty("text", DefaultValueHandling = DefaultValueHandling.Include)]
        public string InputContent { get; set; }
    }

    [Newtonsoft.Json.JsonConverter(typeof(Newtonsoft.Json.Converters.StringEnumConverter))]
    public enum ConvertFormatBodyInputConversionModeType
    {
        [EnumMember(Value = "md2html")]
        Md2html,
        [EnumMember(Value = "html2md")]
        Html2md
    }

    public class ListSftpProfilesResponse
    {
        [JsonProperty("success")]
        public bool Success { get; set; }

        [JsonProperty("companies")]
        public ListSftpProfilesResponseConnectionProfilesTypeItem[] ConnectionProfiles { get; set; }
    }

    public class ListSftpProfilesResponseConnectionProfilesTypeItem
    {
        [JsonProperty("id")]
        public string ConnectionId { get; set; }

        [JsonProperty("display_name")]
        public string DisplayName { get; set; }

        [JsonProperty("protocol")]
        public string Protocol { get; set; }

        [JsonProperty("host")]
        public string ServerHostname { get; set; }

        [JsonProperty("port")]
        public int Port { get; set; }

        [JsonProperty("username")]
        public string SshOrFtpUserName { get; set; }

        [JsonProperty("root_path")]
        public string DefaultRootPath { get; set; }
    }

    public class ListSftpDirectoryResponse
    {
        [JsonProperty("success")]
        public bool Success { get; set; }

        [JsonProperty("target_path")]
        public string ResolvedRemotePath { get; set; }

        [JsonProperty("target_dir_files")]
        public ListSftpDirectoryResponseRemoteFilesAndFoldersTypeItem[] RemoteFilesAndFolders { get; set; }
    }

    public class ListSftpDirectoryResponseRemoteFilesAndFoldersTypeItem
    {
        [JsonProperty("filename")]
        public string FileOrFolderName { get; set; }

        [JsonProperty("is_directory")]
        public bool IsDirectory { get; set; }

        [JsonProperty("size")]
        public int SizeInBytes { get; set; }

        [JsonProperty("modified_time")]
        public string LastModifiedIsoDate { get; set; }
    }

    public class ListSftpVaultFilesResponse
    {
        [JsonProperty("success")]
        public bool Success { get; set; }

        [JsonProperty("files")]
        public ListSftpVaultFilesResponseVaultFilesTypeItem[] VaultFiles { get; set; }
    }

    public class ListSftpVaultFilesResponseVaultFilesTypeItem
    {
        [JsonProperty("key")]
        public string StorageObjectKey { get; set; }

        [JsonProperty("filename")]
        public string FileName { get; set; }

        [JsonProperty("connection_id")]
        public string SourceConnectionId { get; set; }

        [JsonProperty("size")]
        public int FileSize { get; set; }

        [JsonProperty("uploaded")]
        public string UploadedTimestamp { get; set; }
    }

    public class GetExchangeRatesResponse
    {
        [JsonProperty("success")]
        public bool Success { get; set; }

        [JsonProperty("base")]
        public string BaseCurrency { get; set; }

        [JsonProperty("last_updated")]
        public string LastUpdatedTimestamp { get; set; }

        [JsonProperty("rates")]
        public GetExchangeRatesResponseCurrencyRatesMapType CurrencyRatesMap { get; set; }
    }

    public class GetExchangeRatesResponseCurrencyRatesMapType
    {
        [JsonProperty("USD")]
        public double UsdRate { get; set; }

        [JsonProperty("EUR")]
        public double EurRate { get; set; }

        [JsonProperty("GBP")]
        public double GbpRate { get; set; }

        [JsonProperty("TRY")]
        public double TryRate { get; set; }

        [JsonProperty("CHF")]
        public double ChfRate { get; set; }

        [JsonProperty("JPY")]
        public double JpyRate { get; set; }

        [JsonProperty("CAD")]
        public double CadRate { get; set; }

        [JsonProperty("AUD")]
        public double AudRate { get; set; }
    }

    public class ValidateUrlResponse
    {
        [JsonProperty("success")]
        public bool Success { get; set; }

        [JsonProperty("isValidSyntax")]
        public bool ValidUrlSyntax { get; set; }

        [JsonProperty("isReachable")]
        public bool IsReachableOnline { get; set; }

        [JsonProperty("statusCode")]
        public int HttpStatusCode { get; set; }

        [JsonProperty("isRedirected")]
        public bool WasRedirected { get; set; }

        [JsonProperty("finalUrl")]
        public string FinalDestinationUrl { get; set; }

        [JsonProperty("domain")]
        public string HostnameDomain { get; set; }
    }

    public class ValidateUrlBodyInput
    {
        public ValidateUrlBodyInput(string targetUrl)
        {
            this.TargetUrl = targetUrl;
        }

        [JsonProperty("url", DefaultValueHandling = DefaultValueHandling.Include)]
        public string TargetUrl { get; set; }
    }

    public class CreateShortUrlResponse
    {
        [JsonProperty("success")]
        public bool Success { get; set; }

        [JsonProperty("code")]
        public string ShortCode { get; set; }

        [JsonProperty("short_url")]
        public string FullShortUrl { get; set; }
    }

    public class CreateShortUrlBodyInput
    {
        public CreateShortUrlBodyInput(string destinationLongUrl)
        {
            this.DestinationLongUrl = destinationLongUrl;
        }

        [JsonProperty("url", DefaultValueHandling = DefaultValueHandling.Include)]
        public string DestinationLongUrl { get; set; }

        [JsonProperty("custom_code")]
        public string CustomAlias { get; set; }

        [JsonProperty("title")]
        public string LinkTitle { get; set; }
    }

    public class ListShortUrlsResponse
    {
        [JsonProperty("success")]
        public bool Success { get; set; }

        [JsonProperty("total")]
        public int TotalLinks { get; set; }
    }

    public class ListDriveItemsResponse
    {
        [JsonProperty("success")]
        public bool Success { get; set; }

        [JsonProperty("folders")]
        public ListDriveItemsResponseFoldersTypeItem[] Folders { get; set; }

        [JsonProperty("files")]
        public ListDriveItemsResponseFilesTypeItem[] Files { get; set; }
    }

    public class ListDriveItemsResponseFoldersTypeItem
    {
        [JsonProperty("id")]
        public int FolderId { get; set; }

        [JsonProperty("name")]
        public string FolderName { get; set; }
    }

    public class ListDriveItemsResponseFilesTypeItem
    {
        [JsonProperty("id")]
        public int FileId { get; set; }

        [JsonProperty("name")]
        public string FileName { get; set; }

        [JsonProperty("mime_type")]
        public string MimeType { get; set; }

        [JsonProperty("size_bytes")]
        public int SizeInBytes { get; set; }
    }

    public class CreateDriveFolderResponse
    {
        [JsonProperty("success")]
        public bool Success { get; set; }
    }

    public class CreateDriveFolderBodyInput
    {
        public CreateDriveFolderBodyInput(string folderName)
        {
            this.FolderName = folderName;
        }

        [JsonProperty("name", DefaultValueHandling = DefaultValueHandling.Include)]
        public string FolderName { get; set; }

        [JsonProperty("color", DefaultValueHandling = DefaultValueHandling.Include)]
        public string FolderHexColor { get; set; } = "#3b82f6";
    }
}

namespace Microsoft.Azure.Workflows.Sdk
{
    using Microsoft.Azure.Workflows.Sdk.Connectors.Zetaleap;

    public partial class WorkflowManagedActions
    {
        public ZetaleapActions Zetaleap(string connectionId) => new ZetaleapActions(connectionId);
    }

    public partial class WorkflowManagedTriggers
    {
        public ZetaleapTriggers Zetaleap(string connectionId) => new ZetaleapTriggers(connectionId);
    }
}