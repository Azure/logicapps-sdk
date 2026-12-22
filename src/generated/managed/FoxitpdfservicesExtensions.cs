//------------------------------------------------------------
// Copyright (c) Microsoft Corporation.  All rights reserved.
//------------------------------------------------------------

namespace Microsoft.Azure.Workflows.Sdk.Connectors.Foxitpdfservices
{
    using System.Linq.Expressions;
    using Microsoft.Azure.Workflows.Sdk.Expressions;
    using System.Runtime.Serialization;
    using Newtonsoft.Json;
    using Newtonsoft.Json.Linq;

    public class FoxitpdfservicesActions([ConnectionName] string connectionId)
    {
        [ConnectorOperation(Type = ConnectorType.ApiManagement, ConnectorName = "foxitpdfservices")]
        public IBodyWorkflowAction<UploadResponse, ApiConnectionActionConfiguration> UploadDocument(Expression<Func<UploadDocumentBodyInput>> body)
        {
            var __workflow_body = WorkflowExpression.Compile(body, nameof(body), required: true);
            return new DeferredBodyAction<UploadResponse, ApiConnectionActionConfiguration>(() =>
            {
                var apiCallPath = "/pdf-services/api/documents/upload";
                var apiCallHttpMethod = "post";
                var callPayload = new ApiConnectionActionInput(apiCallPath, apiCallHttpMethod, connectionId);
                callPayload.Body = ExpressionConverter.ConvertO(__workflow_body);
                return new ApiConnectionAction<UploadResponse>(callPayload);
            });
        }

        [ConnectorOperation(Type = ConnectorType.ApiManagement, ConnectorName = "foxitpdfservices")]
        public IBodyWorkflowAction<TaskStatusResponse, ApiConnectionActionConfiguration> GetTaskStatus(Expression<Func<string>> taskId)
        {
            var __workflow_taskId = WorkflowExpression.Compile(taskId, nameof(taskId), required: true);
            return new DeferredBodyAction<TaskStatusResponse, ApiConnectionActionConfiguration>(() =>
            {
                var apiCallPath = ExpressionConverter.Convert(WorkflowExpression.GeneratedPath("/pdf-services/api/tasks/{0}", __workflow_taskId.WithUrlEncoding(1)));
                var apiCallHttpMethod = "get";
                var callPayload = new ApiConnectionActionInput(apiCallPath, apiCallHttpMethod, connectionId);
                return new ApiConnectionAction<TaskStatusResponse>(callPayload);
            });
        }

        [ConnectorOperation(Type = ConnectorType.ApiManagement, ConnectorName = "foxitpdfservices")]
        public IBodyWorkflowAction<string, ApiConnectionActionConfiguration> DownloadDocument(Expression<Func<string>> documentId, Expression<Func<string>> fileName = null)
        {
            var __workflow_documentId = WorkflowExpression.Compile(documentId, nameof(documentId), required: true);
            var __workflow_fileName = WorkflowExpression.Compile(fileName, nameof(fileName), required: false);
            return new DeferredBodyAction<string, ApiConnectionActionConfiguration>(() =>
            {
                var apiCallPath = ExpressionConverter.Convert(WorkflowExpression.GeneratedPath("/pdf-services/api/documents/{0}/download", __workflow_documentId.WithUrlEncoding(1)));
                var apiCallHttpMethod = "get";
                var callPayload = new ApiConnectionActionInput(apiCallPath, apiCallHttpMethod, connectionId);
                if (__workflow_fileName != null)
                    callPayload.Queries["filename"] = ExpressionConverter.Convert(__workflow_fileName);
                return new ApiConnectionAction<string>(callPayload);
            });
        }

        [ConnectorOperation(Type = ConnectorType.ApiManagement, ConnectorName = "foxitpdfservices")]
        public IWorkflowAction<ApiConnectionActionConfiguration> DeleteDocument(Expression<Func<string>> documentId)
        {
            var __workflow_documentId = WorkflowExpression.Compile(documentId, nameof(documentId), required: true);
            return new DeferredWorkflowAction<ApiConnectionActionConfiguration>(() =>
            {
                var apiCallPath = ExpressionConverter.Convert(WorkflowExpression.GeneratedPath("/pdf-services/api/documents/{0}", __workflow_documentId.WithUrlEncoding(1)));
                var apiCallHttpMethod = "delete";
                var callPayload = new ApiConnectionActionInput(apiCallPath, apiCallHttpMethod, connectionId);
                return new ApiConnectionAction(callPayload);
            });
        }

        [ConnectorOperation(Type = ConnectorType.ApiManagement, ConnectorName = "foxitpdfservices")]
        public IBodyWorkflowAction<OperationResponse, ApiConnectionActionConfiguration> CreatePdfFromWord(Expression<Func<CreatePdfFromExcelBodyInput>> body)
        {
            var __workflow_body = WorkflowExpression.Compile(body, nameof(body), required: true);
            return new DeferredBodyAction<OperationResponse, ApiConnectionActionConfiguration>(() =>
            {
                var apiCallPath = "/pdf-services/api/documents/create/pdf-from-word";
                var apiCallHttpMethod = "post";
                var callPayload = new ApiConnectionActionInput(apiCallPath, apiCallHttpMethod, connectionId);
                callPayload.Body = ExpressionConverter.ConvertO(__workflow_body);
                return new ApiConnectionAction<OperationResponse>(callPayload);
            });
        }

        [ConnectorOperation(Type = ConnectorType.ApiManagement, ConnectorName = "foxitpdfservices")]
        public IBodyWorkflowAction<OperationResponse, ApiConnectionActionConfiguration> CreatePdfFromExcel(Expression<Func<CreatePdfFromExcelBodyInput>> body)
        {
            var __workflow_body = WorkflowExpression.Compile(body, nameof(body), required: true);
            return new DeferredBodyAction<OperationResponse, ApiConnectionActionConfiguration>(() =>
            {
                var apiCallPath = "/pdf-services/api/documents/create/pdf-from-excel";
                var apiCallHttpMethod = "post";
                var callPayload = new ApiConnectionActionInput(apiCallPath, apiCallHttpMethod, connectionId);
                callPayload.Body = ExpressionConverter.ConvertO(__workflow_body);
                return new ApiConnectionAction<OperationResponse>(callPayload);
            });
        }

        [ConnectorOperation(Type = ConnectorType.ApiManagement, ConnectorName = "foxitpdfservices")]
        public IBodyWorkflowAction<OperationResponse, ApiConnectionActionConfiguration> CreatePdfFromPowerPoint(Expression<Func<CreatePdfFromExcelBodyInput>> body)
        {
            var __workflow_body = WorkflowExpression.Compile(body, nameof(body), required: true);
            return new DeferredBodyAction<OperationResponse, ApiConnectionActionConfiguration>(() =>
            {
                var apiCallPath = "/pdf-services/api/documents/create/pdf-from-ppt";
                var apiCallHttpMethod = "post";
                var callPayload = new ApiConnectionActionInput(apiCallPath, apiCallHttpMethod, connectionId);
                callPayload.Body = ExpressionConverter.ConvertO(__workflow_body);
                return new ApiConnectionAction<OperationResponse>(callPayload);
            });
        }

        [ConnectorOperation(Type = ConnectorType.ApiManagement, ConnectorName = "foxitpdfservices")]
        public IBodyWorkflowAction<OperationResponse, ApiConnectionActionConfiguration> CreatePdfFromImage(Expression<Func<CreatePdfFromExcelBodyInput>> body)
        {
            var __workflow_body = WorkflowExpression.Compile(body, nameof(body), required: true);
            return new DeferredBodyAction<OperationResponse, ApiConnectionActionConfiguration>(() =>
            {
                var apiCallPath = "/pdf-services/api/documents/create/pdf-from-image";
                var apiCallHttpMethod = "post";
                var callPayload = new ApiConnectionActionInput(apiCallPath, apiCallHttpMethod, connectionId);
                callPayload.Body = ExpressionConverter.ConvertO(__workflow_body);
                return new ApiConnectionAction<OperationResponse>(callPayload);
            });
        }

        [ConnectorOperation(Type = ConnectorType.ApiManagement, ConnectorName = "foxitpdfservices")]
        public IBodyWorkflowAction<OperationResponse, ApiConnectionActionConfiguration> CreatePdfFromText(Expression<Func<CreatePdfFromExcelBodyInput>> body)
        {
            var __workflow_body = WorkflowExpression.Compile(body, nameof(body), required: true);
            return new DeferredBodyAction<OperationResponse, ApiConnectionActionConfiguration>(() =>
            {
                var apiCallPath = "/pdf-services/api/documents/create/pdf-from-text";
                var apiCallHttpMethod = "post";
                var callPayload = new ApiConnectionActionInput(apiCallPath, apiCallHttpMethod, connectionId);
                callPayload.Body = ExpressionConverter.ConvertO(__workflow_body);
                return new ApiConnectionAction<OperationResponse>(callPayload);
            });
        }

        [ConnectorOperation(Type = ConnectorType.ApiManagement, ConnectorName = "foxitpdfservices")]
        public IBodyWorkflowAction<OperationResponse, ApiConnectionActionConfiguration> CreatePdfFromHtml(Expression<Func<CreatePdfFromHtmlBodyInput>> body)
        {
            var __workflow_body = WorkflowExpression.Compile(body, nameof(body), required: true);
            return new DeferredBodyAction<OperationResponse, ApiConnectionActionConfiguration>(() =>
            {
                var apiCallPath = "/pdf-services/api/documents/create/pdf-from-html";
                var apiCallHttpMethod = "post";
                var callPayload = new ApiConnectionActionInput(apiCallPath, apiCallHttpMethod, connectionId);
                callPayload.Body = ExpressionConverter.ConvertO(__workflow_body);
                return new ApiConnectionAction<OperationResponse>(callPayload);
            });
        }

        [ConnectorOperation(Type = ConnectorType.ApiManagement, ConnectorName = "foxitpdfservices")]
        public IBodyWorkflowAction<OperationResponse, ApiConnectionActionConfiguration> CreatePdfFromUrl(Expression<Func<CreatePdfFromUrlBodyInput>> body)
        {
            var __workflow_body = WorkflowExpression.Compile(body, nameof(body), required: true);
            return new DeferredBodyAction<OperationResponse, ApiConnectionActionConfiguration>(() =>
            {
                var apiCallPath = "/pdf-services/api/documents/create/pdf-from-url";
                var apiCallHttpMethod = "post";
                var callPayload = new ApiConnectionActionInput(apiCallPath, apiCallHttpMethod, connectionId);
                callPayload.Body = ExpressionConverter.ConvertO(__workflow_body);
                return new ApiConnectionAction<OperationResponse>(callPayload);
            });
        }

        [ConnectorOperation(Type = ConnectorType.ApiManagement, ConnectorName = "foxitpdfservices")]
        public IBodyWorkflowAction<OperationResponse, ApiConnectionActionConfiguration> CreatePdfFromMarkdown(Expression<Func<CreatePdfFromMarkdownBodyInput>> body)
        {
            var __workflow_body = WorkflowExpression.Compile(body, nameof(body), required: true);
            return new DeferredBodyAction<OperationResponse, ApiConnectionActionConfiguration>(() =>
            {
                var apiCallPath = "/pdf-services/api/documents/create/pdf-from-markdown";
                var apiCallHttpMethod = "post";
                var callPayload = new ApiConnectionActionInput(apiCallPath, apiCallHttpMethod, connectionId);
                callPayload.Body = ExpressionConverter.ConvertO(__workflow_body);
                return new ApiConnectionAction<OperationResponse>(callPayload);
            });
        }

        [ConnectorOperation(Type = ConnectorType.ApiManagement, ConnectorName = "foxitpdfservices")]
        public IBodyWorkflowAction<OperationResponse, ApiConnectionActionConfiguration> ConvertPdfToWord(Expression<Func<AutoTagPdfBodyInput>> body)
        {
            var __workflow_body = WorkflowExpression.Compile(body, nameof(body), required: true);
            return new DeferredBodyAction<OperationResponse, ApiConnectionActionConfiguration>(() =>
            {
                var apiCallPath = "/pdf-services/api/documents/convert/pdf-to-word";
                var apiCallHttpMethod = "post";
                var callPayload = new ApiConnectionActionInput(apiCallPath, apiCallHttpMethod, connectionId);
                callPayload.Body = ExpressionConverter.ConvertO(__workflow_body);
                return new ApiConnectionAction<OperationResponse>(callPayload);
            });
        }

        [ConnectorOperation(Type = ConnectorType.ApiManagement, ConnectorName = "foxitpdfservices")]
        public IBodyWorkflowAction<OperationResponse, ApiConnectionActionConfiguration> ConvertPdfToExcel(Expression<Func<AutoTagPdfBodyInput>> body)
        {
            var __workflow_body = WorkflowExpression.Compile(body, nameof(body), required: true);
            return new DeferredBodyAction<OperationResponse, ApiConnectionActionConfiguration>(() =>
            {
                var apiCallPath = "/pdf-services/api/documents/convert/pdf-to-excel";
                var apiCallHttpMethod = "post";
                var callPayload = new ApiConnectionActionInput(apiCallPath, apiCallHttpMethod, connectionId);
                callPayload.Body = ExpressionConverter.ConvertO(__workflow_body);
                return new ApiConnectionAction<OperationResponse>(callPayload);
            });
        }

        [ConnectorOperation(Type = ConnectorType.ApiManagement, ConnectorName = "foxitpdfservices")]
        public IBodyWorkflowAction<OperationResponse, ApiConnectionActionConfiguration> ConvertPdfToPowerPoint(Expression<Func<AutoTagPdfBodyInput>> body)
        {
            var __workflow_body = WorkflowExpression.Compile(body, nameof(body), required: true);
            return new DeferredBodyAction<OperationResponse, ApiConnectionActionConfiguration>(() =>
            {
                var apiCallPath = "/pdf-services/api/documents/convert/pdf-to-ppt";
                var apiCallHttpMethod = "post";
                var callPayload = new ApiConnectionActionInput(apiCallPath, apiCallHttpMethod, connectionId);
                callPayload.Body = ExpressionConverter.ConvertO(__workflow_body);
                return new ApiConnectionAction<OperationResponse>(callPayload);
            });
        }

        [ConnectorOperation(Type = ConnectorType.ApiManagement, ConnectorName = "foxitpdfservices")]
        public IBodyWorkflowAction<OperationResponse, ApiConnectionActionConfiguration> ConvertPdfToImage(Expression<Func<ConvertPdfToImageBodyInput>> body)
        {
            var __workflow_body = WorkflowExpression.Compile(body, nameof(body), required: true);
            return new DeferredBodyAction<OperationResponse, ApiConnectionActionConfiguration>(() =>
            {
                var apiCallPath = "/pdf-services/api/documents/convert/pdf-to-image";
                var apiCallHttpMethod = "post";
                var callPayload = new ApiConnectionActionInput(apiCallPath, apiCallHttpMethod, connectionId);
                callPayload.Body = ExpressionConverter.ConvertO(__workflow_body);
                return new ApiConnectionAction<OperationResponse>(callPayload);
            });
        }

        [ConnectorOperation(Type = ConnectorType.ApiManagement, ConnectorName = "foxitpdfservices")]
        public IBodyWorkflowAction<OperationResponse, ApiConnectionActionConfiguration> ConvertPdfToText(Expression<Func<ConvertPdfToTextBodyInput>> body)
        {
            var __workflow_body = WorkflowExpression.Compile(body, nameof(body), required: true);
            return new DeferredBodyAction<OperationResponse, ApiConnectionActionConfiguration>(() =>
            {
                var apiCallPath = "/pdf-services/api/documents/convert/pdf-to-text";
                var apiCallHttpMethod = "post";
                var callPayload = new ApiConnectionActionInput(apiCallPath, apiCallHttpMethod, connectionId);
                callPayload.Body = ExpressionConverter.ConvertO(__workflow_body);
                return new ApiConnectionAction<OperationResponse>(callPayload);
            });
        }

        [ConnectorOperation(Type = ConnectorType.ApiManagement, ConnectorName = "foxitpdfservices")]
        public IBodyWorkflowAction<OperationResponse, ApiConnectionActionConfiguration> ConvertPdfToHtml(Expression<Func<AutoTagPdfBodyInput>> body)
        {
            var __workflow_body = WorkflowExpression.Compile(body, nameof(body), required: true);
            return new DeferredBodyAction<OperationResponse, ApiConnectionActionConfiguration>(() =>
            {
                var apiCallPath = "/pdf-services/api/documents/convert/pdf-to-html";
                var apiCallHttpMethod = "post";
                var callPayload = new ApiConnectionActionInput(apiCallPath, apiCallHttpMethod, connectionId);
                callPayload.Body = ExpressionConverter.ConvertO(__workflow_body);
                return new ApiConnectionAction<OperationResponse>(callPayload);
            });
        }

        [ConnectorOperation(Type = ConnectorType.ApiManagement, ConnectorName = "foxitpdfservices")]
        public IBodyWorkflowAction<OperationResponse, ApiConnectionActionConfiguration> ConvertPdfToMarkdown(Expression<Func<ConvertPdfToMarkdownBodyInput>> body)
        {
            var __workflow_body = WorkflowExpression.Compile(body, nameof(body), required: true);
            return new DeferredBodyAction<OperationResponse, ApiConnectionActionConfiguration>(() =>
            {
                var apiCallPath = "/pdf-services/api/documents/convert/pdf-to-markdown";
                var apiCallHttpMethod = "post";
                var callPayload = new ApiConnectionActionInput(apiCallPath, apiCallHttpMethod, connectionId);
                callPayload.Body = ExpressionConverter.ConvertO(__workflow_body);
                return new ApiConnectionAction<OperationResponse>(callPayload);
            });
        }

        [ConnectorOperation(Type = ConnectorType.ApiManagement, ConnectorName = "foxitpdfservices")]
        public IBodyWorkflowAction<OperationResponse, ApiConnectionActionConfiguration> ProtectPdf(Expression<Func<ProtectPdfBodyInput>> body)
        {
            var __workflow_body = WorkflowExpression.Compile(body, nameof(body), required: true);
            return new DeferredBodyAction<OperationResponse, ApiConnectionActionConfiguration>(() =>
            {
                var apiCallPath = "/pdf-services/api/documents/security/pdf-protect";
                var apiCallHttpMethod = "post";
                var callPayload = new ApiConnectionActionInput(apiCallPath, apiCallHttpMethod, connectionId);
                callPayload.Body = ExpressionConverter.ConvertO(__workflow_body);
                return new ApiConnectionAction<OperationResponse>(callPayload);
            });
        }

        [ConnectorOperation(Type = ConnectorType.ApiManagement, ConnectorName = "foxitpdfservices")]
        public IBodyWorkflowAction<OperationResponse, ApiConnectionActionConfiguration> RemovePdfPassword(Expression<Func<AutoTagPdfBodyInput>> body)
        {
            var __workflow_body = WorkflowExpression.Compile(body, nameof(body), required: true);
            return new DeferredBodyAction<OperationResponse, ApiConnectionActionConfiguration>(() =>
            {
                var apiCallPath = "/pdf-services/api/documents/security/pdf-remove-password";
                var apiCallHttpMethod = "post";
                var callPayload = new ApiConnectionActionInput(apiCallPath, apiCallHttpMethod, connectionId);
                callPayload.Body = ExpressionConverter.ConvertO(__workflow_body);
                return new ApiConnectionAction<OperationResponse>(callPayload);
            });
        }

        [ConnectorOperation(Type = ConnectorType.ApiManagement, ConnectorName = "foxitpdfservices")]
        public IBodyWorkflowAction<OperationResponse, ApiConnectionActionConfiguration> RedactPdf(Expression<Func<RedactPdfBodyInput>> body)
        {
            var __workflow_body = WorkflowExpression.Compile(body, nameof(body), required: true);
            return new DeferredBodyAction<OperationResponse, ApiConnectionActionConfiguration>(() =>
            {
                var apiCallPath = "/pdf-services/api/documents/security/pdf-redact";
                var apiCallHttpMethod = "post";
                var callPayload = new ApiConnectionActionInput(apiCallPath, apiCallHttpMethod, connectionId);
                callPayload.Body = ExpressionConverter.ConvertO(__workflow_body);
                return new ApiConnectionAction<OperationResponse>(callPayload);
            });
        }

        [ConnectorOperation(Type = ConnectorType.ApiManagement, ConnectorName = "foxitpdfservices")]
        public IBodyWorkflowAction<OperationResponse, ApiConnectionActionConfiguration> ComparePdfs(Expression<Func<ComparePdfsBodyInput>> body)
        {
            var __workflow_body = WorkflowExpression.Compile(body, nameof(body), required: true);
            return new DeferredBodyAction<OperationResponse, ApiConnectionActionConfiguration>(() =>
            {
                var apiCallPath = "/pdf-services/api/documents/analyze/pdf-compare";
                var apiCallHttpMethod = "post";
                var callPayload = new ApiConnectionActionInput(apiCallPath, apiCallHttpMethod, connectionId);
                callPayload.Body = ExpressionConverter.ConvertO(__workflow_body);
                return new ApiConnectionAction<OperationResponse>(callPayload);
            });
        }

        [ConnectorOperation(Type = ConnectorType.ApiManagement, ConnectorName = "foxitpdfservices")]
        public IBodyWorkflowAction<OperationResponse, ApiConnectionActionConfiguration> OcrPdf(Expression<Func<OcrPdfBodyInput>> body)
        {
            var __workflow_body = WorkflowExpression.Compile(body, nameof(body), required: true);
            return new DeferredBodyAction<OperationResponse, ApiConnectionActionConfiguration>(() =>
            {
                var apiCallPath = "/pdf-services/api/documents/analyze/pdf-ocr";
                var apiCallHttpMethod = "post";
                var callPayload = new ApiConnectionActionInput(apiCallPath, apiCallHttpMethod, connectionId);
                callPayload.Body = ExpressionConverter.ConvertO(__workflow_body);
                return new ApiConnectionAction<OperationResponse>(callPayload);
            });
        }

        [ConnectorOperation(Type = ConnectorType.ApiManagement, ConnectorName = "foxitpdfservices")]
        public IBodyWorkflowAction<OperationResponse, ApiConnectionActionConfiguration> GetPdfProperties(Expression<Func<GetPdfPropertiesBodyInput>> body)
        {
            var __workflow_body = WorkflowExpression.Compile(body, nameof(body), required: true);
            return new DeferredBodyAction<OperationResponse, ApiConnectionActionConfiguration>(() =>
            {
                var apiCallPath = "/pdf-services/api/documents/analyze/get-pdf-properties";
                var apiCallHttpMethod = "post";
                var callPayload = new ApiConnectionActionInput(apiCallPath, apiCallHttpMethod, connectionId);
                callPayload.Body = ExpressionConverter.ConvertO(__workflow_body);
                return new ApiConnectionAction<OperationResponse>(callPayload);
            });
        }

        [ConnectorOperation(Type = ConnectorType.ApiManagement, ConnectorName = "foxitpdfservices")]
        public IBodyWorkflowAction<OperationResponse, ApiConnectionActionConfiguration> SplitPdf(Expression<Func<SplitPdfBodyInput>> body)
        {
            var __workflow_body = WorkflowExpression.Compile(body, nameof(body), required: true);
            return new DeferredBodyAction<OperationResponse, ApiConnectionActionConfiguration>(() =>
            {
                var apiCallPath = "/pdf-services/api/documents/modify/pdf-split";
                var apiCallHttpMethod = "post";
                var callPayload = new ApiConnectionActionInput(apiCallPath, apiCallHttpMethod, connectionId);
                callPayload.Body = ExpressionConverter.ConvertO(__workflow_body);
                return new ApiConnectionAction<OperationResponse>(callPayload);
            });
        }

        [ConnectorOperation(Type = ConnectorType.ApiManagement, ConnectorName = "foxitpdfservices")]
        public IBodyWorkflowAction<OperationResponse, ApiConnectionActionConfiguration> ExtractFromPdf(Expression<Func<ExtractFromPdfBodyInput>> body)
        {
            var __workflow_body = WorkflowExpression.Compile(body, nameof(body), required: true);
            return new DeferredBodyAction<OperationResponse, ApiConnectionActionConfiguration>(() =>
            {
                var apiCallPath = "/pdf-services/api/documents/modify/pdf-extract";
                var apiCallHttpMethod = "post";
                var callPayload = new ApiConnectionActionInput(apiCallPath, apiCallHttpMethod, connectionId);
                callPayload.Body = ExpressionConverter.ConvertO(__workflow_body);
                return new ApiConnectionAction<OperationResponse>(callPayload);
            });
        }

        [ConnectorOperation(Type = ConnectorType.ApiManagement, ConnectorName = "foxitpdfservices")]
        public IBodyWorkflowAction<OperationResponse, ApiConnectionActionConfiguration> FlattenPdf(Expression<Func<AutoTagPdfBodyInput>> body)
        {
            var __workflow_body = WorkflowExpression.Compile(body, nameof(body), required: true);
            return new DeferredBodyAction<OperationResponse, ApiConnectionActionConfiguration>(() =>
            {
                var apiCallPath = "/pdf-services/api/documents/modify/pdf-flatten";
                var apiCallHttpMethod = "post";
                var callPayload = new ApiConnectionActionInput(apiCallPath, apiCallHttpMethod, connectionId);
                callPayload.Body = ExpressionConverter.ConvertO(__workflow_body);
                return new ApiConnectionAction<OperationResponse>(callPayload);
            });
        }

        [ConnectorOperation(Type = ConnectorType.ApiManagement, ConnectorName = "foxitpdfservices")]
        public IBodyWorkflowAction<OperationResponse, ApiConnectionActionConfiguration> CompressPdf(Expression<Func<CompressPdfBodyInput>> body)
        {
            var __workflow_body = WorkflowExpression.Compile(body, nameof(body), required: true);
            return new DeferredBodyAction<OperationResponse, ApiConnectionActionConfiguration>(() =>
            {
                var apiCallPath = "/pdf-services/api/documents/modify/pdf-compress";
                var apiCallHttpMethod = "post";
                var callPayload = new ApiConnectionActionInput(apiCallPath, apiCallHttpMethod, connectionId);
                callPayload.Body = ExpressionConverter.ConvertO(__workflow_body);
                return new ApiConnectionAction<OperationResponse>(callPayload);
            });
        }

        [ConnectorOperation(Type = ConnectorType.ApiManagement, ConnectorName = "foxitpdfservices")]
        public IBodyWorkflowAction<OperationResponse, ApiConnectionActionConfiguration> ManipulatePdfPages(Expression<Func<ManipulatePdfPagesBodyInput>> body)
        {
            var __workflow_body = WorkflowExpression.Compile(body, nameof(body), required: true);
            return new DeferredBodyAction<OperationResponse, ApiConnectionActionConfiguration>(() =>
            {
                var apiCallPath = "/pdf-services/api/documents/modify/pdf-manipulate";
                var apiCallHttpMethod = "post";
                var callPayload = new ApiConnectionActionInput(apiCallPath, apiCallHttpMethod, connectionId);
                callPayload.Body = ExpressionConverter.ConvertO(__workflow_body);
                return new ApiConnectionAction<OperationResponse>(callPayload);
            });
        }

        [ConnectorOperation(Type = ConnectorType.ApiManagement, ConnectorName = "foxitpdfservices")]
        public IBodyWorkflowAction<OperationResponse, ApiConnectionActionConfiguration> SearchReplacePdfText(Expression<Func<SearchReplacePdfTextBodyInput>> body)
        {
            var __workflow_body = WorkflowExpression.Compile(body, nameof(body), required: true);
            return new DeferredBodyAction<OperationResponse, ApiConnectionActionConfiguration>(() =>
            {
                var apiCallPath = "/pdf-services/api/documents/modify/pdf-search-replace";
                var apiCallHttpMethod = "post";
                var callPayload = new ApiConnectionActionInput(apiCallPath, apiCallHttpMethod, connectionId);
                callPayload.Body = ExpressionConverter.ConvertO(__workflow_body);
                return new ApiConnectionAction<OperationResponse>(callPayload);
            });
        }

        [ConnectorOperation(Type = ConnectorType.ApiManagement, ConnectorName = "foxitpdfservices")]
        public IBodyWorkflowAction<OperationResponse, ApiConnectionActionConfiguration> WatermarkPdf(Expression<Func<WatermarkPdfBodyInput>> body)
        {
            var __workflow_body = WorkflowExpression.Compile(body, nameof(body), required: true);
            return new DeferredBodyAction<OperationResponse, ApiConnectionActionConfiguration>(() =>
            {
                var apiCallPath = "/pdf-services/api/documents/enhance/pdf-watermark";
                var apiCallHttpMethod = "post";
                var callPayload = new ApiConnectionActionInput(apiCallPath, apiCallHttpMethod, connectionId);
                callPayload.Body = ExpressionConverter.ConvertO(__workflow_body);
                return new ApiConnectionAction<OperationResponse>(callPayload);
            });
        }

        [ConnectorOperation(Type = ConnectorType.ApiManagement, ConnectorName = "foxitpdfservices")]
        public IBodyWorkflowAction<OperationResponse, ApiConnectionActionConfiguration> CombinePdfs(Expression<Func<CombinePdfsBodyInput>> body)
        {
            var __workflow_body = WorkflowExpression.Compile(body, nameof(body), required: true);
            return new DeferredBodyAction<OperationResponse, ApiConnectionActionConfiguration>(() =>
            {
                var apiCallPath = "/pdf-services/api/documents/enhance/pdf-combine";
                var apiCallHttpMethod = "post";
                var callPayload = new ApiConnectionActionInput(apiCallPath, apiCallHttpMethod, connectionId);
                callPayload.Body = ExpressionConverter.ConvertO(__workflow_body);
                return new ApiConnectionAction<OperationResponse>(callPayload);
            });
        }

        [ConnectorOperation(Type = ConnectorType.ApiManagement, ConnectorName = "foxitpdfservices")]
        public IBodyWorkflowAction<OperationResponse, ApiConnectionActionConfiguration> LinearizePdf(Expression<Func<AutoTagPdfBodyInput>> body)
        {
            var __workflow_body = WorkflowExpression.Compile(body, nameof(body), required: true);
            return new DeferredBodyAction<OperationResponse, ApiConnectionActionConfiguration>(() =>
            {
                var apiCallPath = "/pdf-services/api/documents/optimize/pdf-linearize";
                var apiCallHttpMethod = "post";
                var callPayload = new ApiConnectionActionInput(apiCallPath, apiCallHttpMethod, connectionId);
                callPayload.Body = ExpressionConverter.ConvertO(__workflow_body);
                return new ApiConnectionAction<OperationResponse>(callPayload);
            });
        }

        [ConnectorOperation(Type = ConnectorType.ApiManagement, ConnectorName = "foxitpdfservices")]
        public IBodyWorkflowAction<OperationResponse, ApiConnectionActionConfiguration> ImportPdfFormData(Expression<Func<ImportPdfFormDataBodyInput>> body)
        {
            var __workflow_body = WorkflowExpression.Compile(body, nameof(body), required: true);
            return new DeferredBodyAction<OperationResponse, ApiConnectionActionConfiguration>(() =>
            {
                var apiCallPath = "/pdf-services/api/documents/forms/import-pdf-form-data";
                var apiCallHttpMethod = "post";
                var callPayload = new ApiConnectionActionInput(apiCallPath, apiCallHttpMethod, connectionId);
                callPayload.Body = ExpressionConverter.ConvertO(__workflow_body);
                return new ApiConnectionAction<OperationResponse>(callPayload);
            });
        }

        [ConnectorOperation(Type = ConnectorType.ApiManagement, ConnectorName = "foxitpdfservices")]
        public IBodyWorkflowAction<OperationResponse, ApiConnectionActionConfiguration> ExportPdfFormData(Expression<Func<AutoTagPdfBodyInput>> body)
        {
            var __workflow_body = WorkflowExpression.Compile(body, nameof(body), required: true);
            return new DeferredBodyAction<OperationResponse, ApiConnectionActionConfiguration>(() =>
            {
                var apiCallPath = "/pdf-services/api/documents/forms/export-pdf-form-data";
                var apiCallHttpMethod = "post";
                var callPayload = new ApiConnectionActionInput(apiCallPath, apiCallHttpMethod, connectionId);
                callPayload.Body = ExpressionConverter.ConvertO(__workflow_body);
                return new ApiConnectionAction<OperationResponse>(callPayload);
            });
        }

        [ConnectorOperation(Type = ConnectorType.ApiManagement, ConnectorName = "foxitpdfservices")]
        public IBodyWorkflowAction<OperationResponse, ApiConnectionActionConfiguration> AutoTagPdf(Expression<Func<AutoTagPdfBodyInput>> body)
        {
            var __workflow_body = WorkflowExpression.Compile(body, nameof(body), required: true);
            return new DeferredBodyAction<OperationResponse, ApiConnectionActionConfiguration>(() =>
            {
                var apiCallPath = "/pdf-services/api/documents/accessibility/autotag";
                var apiCallHttpMethod = "post";
                var callPayload = new ApiConnectionActionInput(apiCallPath, apiCallHttpMethod, connectionId);
                callPayload.Body = ExpressionConverter.ConvertO(__workflow_body);
                return new ApiConnectionAction<OperationResponse>(callPayload);
            });
        }

        [ConnectorOperation(Type = ConnectorType.ApiManagement, ConnectorName = "foxitpdfservices")]
        public IBodyWorkflowAction<OperationResponse, ApiConnectionActionConfiguration> ExtractPdfStructure(Expression<Func<AutoTagPdfBodyInput>> body)
        {
            var __workflow_body = WorkflowExpression.Compile(body, nameof(body), required: true);
            return new DeferredBodyAction<OperationResponse, ApiConnectionActionConfiguration>(() =>
            {
                var apiCallPath = "/pdf-services/api/documents/pdf-structural-extract";
                var apiCallHttpMethod = "post";
                var callPayload = new ApiConnectionActionInput(apiCallPath, apiCallHttpMethod, connectionId);
                callPayload.Body = ExpressionConverter.ConvertO(__workflow_body);
                return new ApiConnectionAction<OperationResponse>(callPayload);
            });
        }

        [ConnectorOperation(Type = ConnectorType.ApiManagement, ConnectorName = "foxitpdfservices")]
        public IBodyWorkflowAction<AnalyzeTemplateResponse, ApiConnectionActionConfiguration> AnalyzeDocumentTemplate(Expression<Func<AnalyzeDocumentTemplateBodyInput>> body)
        {
            var __workflow_body = WorkflowExpression.Compile(body, nameof(body), required: true);
            return new DeferredBodyAction<AnalyzeTemplateResponse, ApiConnectionActionConfiguration>(() =>
            {
                var apiCallPath = "/document-generation/api/documents/analyze";
                var apiCallHttpMethod = "post";
                var callPayload = new ApiConnectionActionInput(apiCallPath, apiCallHttpMethod, connectionId);
                callPayload.Body = ExpressionConverter.ConvertO(__workflow_body);
                return new ApiConnectionAction<AnalyzeTemplateResponse>(callPayload);
            });
        }

        [ConnectorOperation(Type = ConnectorType.ApiManagement, ConnectorName = "foxitpdfservices")]
        public IBodyWorkflowAction<string, ApiConnectionActionConfiguration> GenerateDocument(Expression<Func<GenerateDocumentBodyInput>> body)
        {
            var __workflow_body = WorkflowExpression.Compile(body, nameof(body), required: true);
            return new DeferredBodyAction<string, ApiConnectionActionConfiguration>(() =>
            {
                var apiCallPath = "/document-generation/api/documents/generate";
                var apiCallHttpMethod = "post";
                var callPayload = new ApiConnectionActionInput(apiCallPath, apiCallHttpMethod, connectionId);
                callPayload.Body = ExpressionConverter.ConvertO(__workflow_body);
                return new ApiConnectionAction<string>(callPayload);
            });
        }
    }

    public class FoxitpdfservicesTriggers([ConnectionName] string connectionId)
    {
    }

    public class UploadResponse
    {
        [JsonProperty("documentId")]
        public string DocumentId { get; set; }
    }

    public class UploadDocumentBodyInput
    {
        public UploadDocumentBodyInput(string fileName, global::Microsoft.Azure.Workflows.Sdk.WorkflowBinaryContent fileContent)
        {
            this.FileName = fileName;
            this.FileContent = fileContent;
        }

        [JsonProperty("fileName", DefaultValueHandling = DefaultValueHandling.Include)]
        public string FileName { get; set; }

        [JsonProperty("fileContent", DefaultValueHandling = DefaultValueHandling.Include)]
        public global::Microsoft.Azure.Workflows.Sdk.WorkflowBinaryContent FileContent { get; set; }
    }

    public class TaskStatusResponse
    {
        [JsonProperty("taskId")]
        public string TaskId { get; set; }

        [JsonProperty("status")]
        public TaskStatusResponseStatusType Status { get; set; }

        [JsonProperty("progress")]
        public int Progress { get; set; }

        [JsonProperty("resultDocumentId")]
        public string ResultDocumentId { get; set; }

        [JsonProperty("error")]
        public TaskStatusResponseErrorType Error { get; set; }
    }

    [Newtonsoft.Json.JsonConverter(typeof(Newtonsoft.Json.Converters.StringEnumConverter))]
    public enum TaskStatusResponseStatusType
    {
        [EnumMember(Value = "PENDING")]
        Pending,
        [EnumMember(Value = "IN_PROGRESS")]
        InProgress,
        [EnumMember(Value = "COMPLETED")]
        Completed,
        [EnumMember(Value = "FAILED")]
        Failed
    }

    public class TaskStatusResponseErrorType
    {
        [JsonProperty("code")]
        public string ErrorCode { get; set; }

        [JsonProperty("message")]
        public string ErrorMessage { get; set; }
    }

    public class OperationResponse
    {
        [JsonProperty("taskId")]
        public string TaskId { get; set; }
    }

    public class CreatePdfFromExcelBodyInput
    {
        public CreatePdfFromExcelBodyInput(string documentId)
        {
            this.DocumentId = documentId;
        }

        [JsonProperty("documentId", DefaultValueHandling = DefaultValueHandling.Include)]
        public string DocumentId { get; set; }
    }

    public class CreatePdfFromHtmlBodyInput
    {
        public CreatePdfFromHtmlBodyInput(string documentId)
        {
            this.DocumentId = documentId;
        }

        [JsonProperty("documentId", DefaultValueHandling = DefaultValueHandling.Include)]
        public string DocumentId { get; set; }

        [JsonProperty("config", DefaultValueHandling = DefaultValueHandling.Include)]
        public CreatePdfFromHtmlBodyInputOptionsType Options { get; set; } = new CreatePdfFromHtmlBodyInputOptionsType();
    }

    public class CreatePdfFromHtmlBodyInputOptionsType
    {
        [JsonProperty("dimension", DefaultValueHandling = DefaultValueHandling.Include)]
        public BodyInputOptionsTypePageSizeType PageSize { get; set; } = new BodyInputOptionsTypePageSizeType();

        [JsonProperty("rotation", DefaultValueHandling = DefaultValueHandling.Include)]
        public BodyInputOptionsTypeRotationType? Rotation { get; set; } = global::Microsoft.Azure.Workflows.Sdk.Connectors.Foxitpdfservices.BodyInputOptionsTypeRotationType.None;

        [JsonProperty("pageMode", DefaultValueHandling = DefaultValueHandling.Include)]
        public BodyInputOptionsTypePageModeType? PageMode { get; set; } = global::Microsoft.Azure.Workflows.Sdk.Connectors.Foxitpdfservices.BodyInputOptionsTypePageModeType.MultiplePage;

        [JsonProperty("scalingMode", DefaultValueHandling = DefaultValueHandling.Include)]
        public BodyInputOptionsTypeScalingModeType? ScalingMode { get; set; } = global::Microsoft.Azure.Workflows.Sdk.Connectors.Foxitpdfservices.BodyInputOptionsTypeScalingModeType.Scale;
    }

    public class BodyInputOptionsTypePageSizeType
    {
        [JsonProperty("width", DefaultValueHandling = DefaultValueHandling.Include)]
        public int? Width { get; set; } = 595;

        [JsonProperty("height", DefaultValueHandling = DefaultValueHandling.Include)]
        public int? Height { get; set; } = 842;
    }

    [Newtonsoft.Json.JsonConverter(typeof(Newtonsoft.Json.Converters.StringEnumConverter))]
    public enum BodyInputOptionsTypeRotationType
    {
        [EnumMember(Value = "NONE")]
        None,
        [EnumMember(Value = "ROTATE_90")]
        Rotate90,
        [EnumMember(Value = "ROTATE_180")]
        Rotate180,
        [EnumMember(Value = "ROTATE_270")]
        Rotate270
    }

    [Newtonsoft.Json.JsonConverter(typeof(Newtonsoft.Json.Converters.StringEnumConverter))]
    public enum BodyInputOptionsTypePageModeType
    {
        [EnumMember(Value = "SINGLE_PAGE")]
        SinglePage,
        [EnumMember(Value = "MULTIPLE_PAGE")]
        MultiplePage
    }

    [Newtonsoft.Json.JsonConverter(typeof(Newtonsoft.Json.Converters.StringEnumConverter))]
    public enum BodyInputOptionsTypeScalingModeType
    {
        [EnumMember(Value = "NONE")]
        None,
        [EnumMember(Value = "SCALE")]
        Scale,
        [EnumMember(Value = "ENLARGE")]
        Enlarge
    }

    public class CreatePdfFromUrlBodyInput
    {
        public CreatePdfFromUrlBodyInput(string webPageUrl)
        {
            this.WebPageUrl = webPageUrl;
        }

        [JsonProperty("url", DefaultValueHandling = DefaultValueHandling.Include)]
        public string WebPageUrl { get; set; }

        [JsonProperty("config", DefaultValueHandling = DefaultValueHandling.Include)]
        public CreatePdfFromHtmlBodyInputOptionsType Options { get; set; } = new CreatePdfFromHtmlBodyInputOptionsType();
    }

    public class CreatePdfFromMarkdownBodyInput
    {
        public CreatePdfFromMarkdownBodyInput(string documentId)
        {
            this.DocumentId = documentId;
        }

        [JsonProperty("documentId", DefaultValueHandling = DefaultValueHandling.Include)]
        public string DocumentId { get; set; }

        [JsonProperty("config", DefaultValueHandling = DefaultValueHandling.Include)]
        public CreatePdfFromMarkdownBodyInputOptionsType Options { get; set; } = new CreatePdfFromMarkdownBodyInputOptionsType();
    }

    public class CreatePdfFromMarkdownBodyInputOptionsType
    {
        [JsonProperty("pageHeight", DefaultValueHandling = DefaultValueHandling.Include)]
        public int? PageHeight { get; set; } = 792;

        [JsonProperty("pageWidth", DefaultValueHandling = DefaultValueHandling.Include)]
        public int? PageWidth { get; set; } = 612;

        [JsonProperty("marginTop", DefaultValueHandling = DefaultValueHandling.Include)]
        public int? TopMargin { get; set; } = 72;

        [JsonProperty("marginBottom", DefaultValueHandling = DefaultValueHandling.Include)]
        public int? BottomMargin { get; set; } = 72;

        [JsonProperty("marginLeft", DefaultValueHandling = DefaultValueHandling.Include)]
        public int? LeftMargin { get; set; } = 72;

        [JsonProperty("marginRight", DefaultValueHandling = DefaultValueHandling.Include)]
        public int? RightMargin { get; set; } = 72;

        [JsonProperty("baseFontSize", DefaultValueHandling = DefaultValueHandling.Include)]
        public int? BaseFontSize { get; set; } = 10;

        [JsonProperty("embedFont", DefaultValueHandling = DefaultValueHandling.Include)]
        public bool? EmbedFonts { get; set; } = false;
    }

    public class AutoTagPdfBodyInput
    {
        public AutoTagPdfBodyInput(string documentId)
        {
            this.DocumentId = documentId;
        }

        [JsonProperty("documentId", DefaultValueHandling = DefaultValueHandling.Include)]
        public string DocumentId { get; set; }

        [JsonProperty("password")]
        public string Password { get; set; }
    }

    public class ConvertPdfToImageBodyInput
    {
        public ConvertPdfToImageBodyInput(string documentId)
        {
            this.DocumentId = documentId;
        }

        [JsonProperty("documentId", DefaultValueHandling = DefaultValueHandling.Include)]
        public string DocumentId { get; set; }

        [JsonProperty("password")]
        public string Password { get; set; }

        [JsonProperty("pageRange")]
        public string PageRange { get; set; }

        [JsonProperty("config", DefaultValueHandling = DefaultValueHandling.Include)]
        public ConvertPdfToImageBodyInputOptionsType Options { get; set; } = new ConvertPdfToImageBodyInputOptionsType();
    }

    public class ConvertPdfToImageBodyInputOptionsType
    {
        [JsonProperty("dpi", DefaultValueHandling = DefaultValueHandling.Include)]
        public int? ResolutionDpi { get; set; } = 96;
    }

    public class ConvertPdfToTextBodyInput
    {
        public ConvertPdfToTextBodyInput(string documentId)
        {
            this.DocumentId = documentId;
        }

        [JsonProperty("documentId", DefaultValueHandling = DefaultValueHandling.Include)]
        public string DocumentId { get; set; }

        [JsonProperty("password")]
        public string Password { get; set; }

        [JsonProperty("pageRange")]
        public string PageRange { get; set; }
    }

    public class ConvertPdfToMarkdownBodyInput
    {
        public ConvertPdfToMarkdownBodyInput(string documentId)
        {
            this.DocumentId = documentId;
        }

        [JsonProperty("documentId", DefaultValueHandling = DefaultValueHandling.Include)]
        public string DocumentId { get; set; }

        [JsonProperty("password")]
        public string Password { get; set; }

        [JsonProperty("config", DefaultValueHandling = DefaultValueHandling.Include)]
        public ConvertPdfToMarkdownBodyInputOptionsType Options { get; set; } = new ConvertPdfToMarkdownBodyInputOptionsType();
    }

    public class ConvertPdfToMarkdownBodyInputOptionsType
    {
        [JsonProperty("tableFormat", DefaultValueHandling = DefaultValueHandling.Include)]
        public BodyInputOptionsTypeTableFormatType? TableFormat { get; set; } = global::Microsoft.Azure.Workflows.Sdk.Connectors.Foxitpdfservices.BodyInputOptionsTypeTableFormatType.MarkdownPipe;

        [JsonProperty("includeHeaderFooter", DefaultValueHandling = DefaultValueHandling.Include)]
        public bool? IncludeHeadersAndFooters { get; set; } = false;
    }

    [Newtonsoft.Json.JsonConverter(typeof(Newtonsoft.Json.Converters.StringEnumConverter))]
    public enum BodyInputOptionsTypeTableFormatType
    {
        [EnumMember(Value = "MARKDOWN_PIPE")]
        MarkdownPipe,
        [EnumMember(Value = "HTML_TABLE")]
        HtmlTable
    }

    public class ProtectPdfBodyInput
    {
        public ProtectPdfBodyInput(string documentId)
        {
            this.DocumentId = documentId;
        }

        [JsonProperty("documentId", DefaultValueHandling = DefaultValueHandling.Include)]
        public string DocumentId { get; set; }

        [JsonProperty("password")]
        public string Password { get; set; }

        [JsonProperty("config")]
        public BodyInputProtectionSettingsType ProtectionSettings { get; set; }
    }

    public class BodyInputProtectionSettingsType
    {
        [JsonProperty("userPassword")]
        public string UserPassword { get; set; }

        [JsonProperty("ownerPassword")]
        public string OwnerPassword { get; set; }

        [JsonProperty("userPermissions")]
        public BodyInputProtectionSettingsTypeUserPermissionsTypeItem[] UserPermissions { get; set; }

        [JsonProperty("encryptMetadata")]
        public bool? EncryptMetadata { get; set; }

        [JsonProperty("cipher")]
        public BodyInputProtectionSettingsTypeEncryptionAlgorithmType? EncryptionAlgorithm { get; set; }
    }

    [Newtonsoft.Json.JsonConverter(typeof(Newtonsoft.Json.Converters.StringEnumConverter))]
    public enum BodyInputProtectionSettingsTypeUserPermissionsTypeItem
    {
        [EnumMember(Value = "PRINT_NORMAL_QUALITY")]
        PrintNormalQuality,
        [EnumMember(Value = "PRINT_HIGH_QUALITY")]
        PrintHighQuality,
        [EnumMember(Value = "EDIT_CONTENT")]
        EditContent,
        [EnumMember(Value = "EDIT_FILL_AND_SIGN_FORM_FIELDS")]
        EditFillAndSignFormFields,
        [EnumMember(Value = "EDIT_ANNOTATION")]
        EditAnnotation,
        [EnumMember(Value = "EDIT_DOCUMENT_ASSEMBLY")]
        EditDocumentAssembly,
        [EnumMember(Value = "COPY_CONTENT")]
        CopyContent
    }

    [Newtonsoft.Json.JsonConverter(typeof(Newtonsoft.Json.Converters.StringEnumConverter))]
    public enum BodyInputProtectionSettingsTypeEncryptionAlgorithmType
    {
        RC4,
        [EnumMember(Value = "AES")]
        Aes,
        [EnumMember(Value = "AES_256")]
        Aes256
    }

    public class RedactPdfBodyInput
    {
        public RedactPdfBodyInput(string documentId)
        {
            this.DocumentId = documentId;
        }

        [JsonProperty("documentId", DefaultValueHandling = DefaultValueHandling.Include)]
        public string DocumentId { get; set; }

        [JsonProperty("password")]
        public string Password { get; set; }

        [JsonProperty("config", DefaultValueHandling = DefaultValueHandling.Include)]
        public BodyInputRedactionSettingsType RedactionSettings { get; set; } = new BodyInputRedactionSettingsType();
    }

    public class BodyInputRedactionSettingsType
    {
        [JsonProperty("redactTextList")]
        public BodyInputRedactionSettingsTypeTextToRedactTypeItem[] TextToRedact { get; set; }

        [JsonProperty("redactRegionList")]
        public BodyInputRedactionSettingsTypeRegionsToRedactTypeItem[] RegionsToRedact { get; set; }

        [JsonProperty("textSearchOptions", DefaultValueHandling = DefaultValueHandling.Include)]
        public BodyInputRedactionSettingsTypeTextSearchOptionsType TextSearchOptions { get; set; } = new BodyInputRedactionSettingsTypeTextSearchOptionsType();

        [JsonProperty("overlayFont", DefaultValueHandling = DefaultValueHandling.Include)]
        public BodyInputRedactionSettingsTypeOverlayFontType OverlayFont { get; set; } = new BodyInputRedactionSettingsTypeOverlayFontType();

        [JsonProperty("redactionColor", DefaultValueHandling = DefaultValueHandling.Include)]
        public string RedactionColor { get; set; } = "#000000";

        [JsonProperty("formFieldRedact")]
        public BodyInputRedactionSettingsTypeFormFieldRedactionType FormFieldRedaction { get; set; }

        [JsonProperty("applyImmediately", DefaultValueHandling = DefaultValueHandling.Include)]
        public bool? ApplyImmediately { get; set; } = true;
    }

    public class BodyInputRedactionSettingsTypeTextToRedactTypeItem
    {
        public BodyInputRedactionSettingsTypeTextToRedactTypeItem(string text)
        {
            this.Text = text;
        }

        [JsonProperty("text", DefaultValueHandling = DefaultValueHandling.Include)]
        public string Text { get; set; }

        [JsonProperty("overlayText")]
        public string OverlayText { get; set; }
    }

    public class BodyInputRedactionSettingsTypeRegionsToRedactTypeItem
    {
        public BodyInputRedactionSettingsTypeRegionsToRedactTypeItem(int pageIndex, BodyInputRedactionSettingsTypeRegionsToRedactTypeItemRectangleType rectangle)
        {
            this.PageIndex = pageIndex;
            this.Rectangle = rectangle;
        }

        [JsonProperty("pageIndex", DefaultValueHandling = DefaultValueHandling.Include)]
        public int PageIndex { get; set; }

        [JsonProperty("rect", DefaultValueHandling = DefaultValueHandling.Include)]
        public BodyInputRedactionSettingsTypeRegionsToRedactTypeItemRectangleType Rectangle { get; set; }

        [JsonProperty("overlayText")]
        public string OverlayText { get; set; }
    }

    public class BodyInputRedactionSettingsTypeRegionsToRedactTypeItemRectangleType
    {
        public BodyInputRedactionSettingsTypeRegionsToRedactTypeItemRectangleType(double left, double bottom, double right, double top)
        {
            this.Left = left;
            this.Bottom = bottom;
            this.Right = right;
            this.Top = top;
        }

        [JsonProperty("left", DefaultValueHandling = DefaultValueHandling.Include)]
        public double Left { get; set; }

        [JsonProperty("bottom", DefaultValueHandling = DefaultValueHandling.Include)]
        public double Bottom { get; set; }

        [JsonProperty("right", DefaultValueHandling = DefaultValueHandling.Include)]
        public double Right { get; set; }

        [JsonProperty("top", DefaultValueHandling = DefaultValueHandling.Include)]
        public double Top { get; set; }
    }

    public class BodyInputRedactionSettingsTypeTextSearchOptionsType
    {
        [JsonProperty("caseSensitive", DefaultValueHandling = DefaultValueHandling.Include)]
        public bool? CaseSensitive { get; set; } = false;

        [JsonProperty("wholeWordsOnly", DefaultValueHandling = DefaultValueHandling.Include)]
        public bool? WholeWordsOnly { get; set; } = false;

        [JsonProperty("pageRange")]
        public string PageRange { get; set; }
    }

    public class BodyInputRedactionSettingsTypeOverlayFontType
    {
        [JsonProperty("fontSize", DefaultValueHandling = DefaultValueHandling.Include)]
        public int? FontSize { get; set; } = 0;

        [JsonProperty("color", DefaultValueHandling = DefaultValueHandling.Include)]
        public string FontColor { get; set; } = "#ff0000";

        [JsonProperty("align", DefaultValueHandling = DefaultValueHandling.Include)]
        public BodyInputRedactionSettingsTypeOverlayFontTypeAlignmentType? Alignment { get; set; } = global::Microsoft.Azure.Workflows.Sdk.Connectors.Foxitpdfservices.BodyInputRedactionSettingsTypeOverlayFontTypeAlignmentType.Left;
    }

    [Newtonsoft.Json.JsonConverter(typeof(Newtonsoft.Json.Converters.StringEnumConverter))]
    public enum BodyInputRedactionSettingsTypeOverlayFontTypeAlignmentType
    {
        Left,
        Center,
        Right
    }

    public class BodyInputRedactionSettingsTypeFormFieldRedactionType
    {
        [JsonProperty("pageRange")]
        public string PageRange { get; set; }

        [JsonProperty("fieldTypes")]
        public BodyInputRedactionSettingsTypeFormFieldRedactionTypeFieldTypesTypeItem[] FieldTypes { get; set; }
    }

    [Newtonsoft.Json.JsonConverter(typeof(Newtonsoft.Json.Converters.StringEnumConverter))]
    public enum BodyInputRedactionSettingsTypeFormFieldRedactionTypeFieldTypesTypeItem
    {
        [EnumMember(Value = "PUSH_BUTTON")]
        PushButton,
        [EnumMember(Value = "CHECK_BOX")]
        CheckBox,
        [EnumMember(Value = "RADIO_BUTTON")]
        RadioButton,
        [EnumMember(Value = "COMBO_BOX")]
        ComboBox,
        [EnumMember(Value = "LIST_BOX")]
        ListBox,
        [EnumMember(Value = "TEXT_FIELD")]
        TextField,
        [EnumMember(Value = "SIGNATURE")]
        Signature
    }

    public class ComparePdfsBodyInput
    {
        public ComparePdfsBodyInput(BodyInputBaseDocumentType baseDocument, BodyInputCompareDocumentType compareDocument)
        {
            this.BaseDocument = baseDocument;
            this.CompareDocument = compareDocument;
        }

        [JsonProperty("baseDocument", DefaultValueHandling = DefaultValueHandling.Include)]
        public BodyInputBaseDocumentType BaseDocument { get; set; }

        [JsonProperty("compareDocument", DefaultValueHandling = DefaultValueHandling.Include)]
        public BodyInputCompareDocumentType CompareDocument { get; set; }

        [JsonProperty("config")]
        public ComparePdfsBodyInputOptionsType Options { get; set; }
    }

    public class BodyInputBaseDocumentType
    {
        public BodyInputBaseDocumentType(string baseDocumentId)
        {
            this.BaseDocumentId = baseDocumentId;
        }

        [JsonProperty("documentId", DefaultValueHandling = DefaultValueHandling.Include)]
        public string BaseDocumentId { get; set; }

        [JsonProperty("password")]
        public string BaseDocumentPassword { get; set; }
    }

    public class BodyInputCompareDocumentType
    {
        public BodyInputCompareDocumentType(string compareDocumentId)
        {
            this.CompareDocumentId = compareDocumentId;
        }

        [JsonProperty("documentId", DefaultValueHandling = DefaultValueHandling.Include)]
        public string CompareDocumentId { get; set; }

        [JsonProperty("password")]
        public string CompareDocumentPassword { get; set; }
    }

    public class ComparePdfsBodyInputOptionsType
    {
        [JsonProperty("compareType")]
        public BodyInputOptionsTypeCompareTypeType? CompareType { get; set; }

        [JsonProperty("resultType")]
        public BodyInputOptionsTypeResultTypeType? ResultType { get; set; }
    }

    [Newtonsoft.Json.JsonConverter(typeof(Newtonsoft.Json.Converters.StringEnumConverter))]
    public enum BodyInputOptionsTypeCompareTypeType
    {
        [EnumMember(Value = "ALL")]
        All,
        [EnumMember(Value = "TEXT")]
        Text,
        [EnumMember(Value = "ANNOTATION")]
        Annotation,
        [EnumMember(Value = "TEXT_AND_ANNOTATION")]
        TextAndAnnotation
    }

    [Newtonsoft.Json.JsonConverter(typeof(Newtonsoft.Json.Converters.StringEnumConverter))]
    public enum BodyInputOptionsTypeResultTypeType
    {
        [EnumMember(Value = "JSON")]
        Json,
        [EnumMember(Value = "PDF")]
        Pdf
    }

    public class OcrPdfBodyInput
    {
        public OcrPdfBodyInput(string documentId)
        {
            this.DocumentId = documentId;
        }

        [JsonProperty("documentId", DefaultValueHandling = DefaultValueHandling.Include)]
        public string DocumentId { get; set; }

        [JsonProperty("password")]
        public string Password { get; set; }

        [JsonProperty("pageRange")]
        public string PageRange { get; set; }

        [JsonProperty("config")]
        public OcrPdfBodyInputOptionsType Options { get; set; }
    }

    public class OcrPdfBodyInputOptionsType
    {
        [JsonProperty("languages")]
        public string[] Languages { get; set; }

        [JsonProperty("makeEditable")]
        public bool? MakeEditable { get; set; }
    }

    public class GetPdfPropertiesBodyInput
    {
        public GetPdfPropertiesBodyInput(string documentId)
        {
            this.DocumentId = documentId;
        }

        [JsonProperty("documentId", DefaultValueHandling = DefaultValueHandling.Include)]
        public string DocumentId { get; set; }

        [JsonProperty("password")]
        public string Password { get; set; }

        [JsonProperty("config")]
        public GetPdfPropertiesBodyInputOptionsType Options { get; set; }
    }

    public class GetPdfPropertiesBodyInputOptionsType
    {
        [JsonProperty("includeExtendedInfo")]
        public bool? IncludeExtendedInfo { get; set; }

        [JsonProperty("includePageInfo")]
        public bool? IncludePageInfo { get; set; }
    }

    public class SplitPdfBodyInput
    {
        public SplitPdfBodyInput(string documentId)
        {
            this.DocumentId = documentId;
        }

        [JsonProperty("documentId", DefaultValueHandling = DefaultValueHandling.Include)]
        public string DocumentId { get; set; }

        [JsonProperty("pageRange")]
        public string PageRanges { get; set; }

        [JsonProperty("password")]
        public string Password { get; set; }

        [JsonProperty("pageCount")]
        public int? PagesPerFile { get; set; }
    }

    public class ExtractFromPdfBodyInput
    {
        public ExtractFromPdfBodyInput(string documentId, BodyInputExtractTypeType extractType)
        {
            this.DocumentId = documentId;
            this.ExtractType = extractType;
        }

        [JsonProperty("documentId", DefaultValueHandling = DefaultValueHandling.Include)]
        public string DocumentId { get; set; }

        [JsonProperty("password")]
        public string Password { get; set; }

        [JsonProperty("pageRange")]
        public string PageRange { get; set; }

        [JsonProperty("extractType", DefaultValueHandling = DefaultValueHandling.Include)]
        public BodyInputExtractTypeType ExtractType { get; set; }
    }

    [Newtonsoft.Json.JsonConverter(typeof(Newtonsoft.Json.Converters.StringEnumConverter))]
    public enum BodyInputExtractTypeType
    {
        [EnumMember(Value = "TEXT")]
        Text,
        [EnumMember(Value = "IMAGE")]
        Image,
        [EnumMember(Value = "PAGE")]
        Page
    }

    public class CompressPdfBodyInput
    {
        public CompressPdfBodyInput(string documentId, BodyInputCompressionLevelType compressionLevel)
        {
            this.DocumentId = documentId;
            this.CompressionLevel = compressionLevel;
        }

        [JsonProperty("documentId", DefaultValueHandling = DefaultValueHandling.Include)]
        public string DocumentId { get; set; }

        [JsonProperty("password")]
        public string Password { get; set; }

        [JsonProperty("compressionLevel", DefaultValueHandling = DefaultValueHandling.Include)]
        public BodyInputCompressionLevelType CompressionLevel { get; set; }
    }

    [Newtonsoft.Json.JsonConverter(typeof(Newtonsoft.Json.Converters.StringEnumConverter))]
    public enum BodyInputCompressionLevelType
    {
        [EnumMember(Value = "HIGH")]
        High,
        [EnumMember(Value = "MEDIUM")]
        Medium,
        [EnumMember(Value = "LOW")]
        Low
    }

    public class ManipulatePdfPagesBodyInput
    {
        public ManipulatePdfPagesBodyInput(string documentId, BodyInputPageOperationsType pageOperations)
        {
            this.DocumentId = documentId;
            this.PageOperations = pageOperations;
        }

        [JsonProperty("documentId", DefaultValueHandling = DefaultValueHandling.Include)]
        public string DocumentId { get; set; }

        [JsonProperty("password")]
        public string Password { get; set; }

        [JsonProperty("config", DefaultValueHandling = DefaultValueHandling.Include)]
        public BodyInputPageOperationsType PageOperations { get; set; }
    }

    public class BodyInputPageOperationsType
    {
        public BodyInputPageOperationsType(BodyInputPageOperationsTypeOperationsTypeItem[] operations)
        {
            this.Operations = operations;
        }

        [JsonProperty("operations", DefaultValueHandling = DefaultValueHandling.Include)]
        public BodyInputPageOperationsTypeOperationsTypeItem[] Operations { get; set; }
    }

    public class BodyInputPageOperationsTypeOperationsTypeItem
    {
        public BodyInputPageOperationsTypeOperationsTypeItem(BodyInputPageOperationsTypeOperationsTypeItemOperationTypeType operationType)
        {
            this.OperationType = operationType;
        }

        [JsonProperty("type", DefaultValueHandling = DefaultValueHandling.Include)]
        public BodyInputPageOperationsTypeOperationsTypeItemOperationTypeType OperationType { get; set; }

        [JsonProperty("pages")]
        public int[] Pages { get; set; }

        [JsonProperty("targetPosition")]
        public int? TargetPosition { get; set; }

        [JsonProperty("pageCount")]
        public int? PageCount { get; set; }

        [JsonProperty("rotation")]
        public BodyInputPageOperationsTypeOperationsTypeItemRotationType? Rotation { get; set; }
    }

    [Newtonsoft.Json.JsonConverter(typeof(Newtonsoft.Json.Converters.StringEnumConverter))]
    public enum BodyInputPageOperationsTypeOperationsTypeItemOperationTypeType
    {
        [EnumMember(Value = "MOVE_PAGES")]
        MovePages,
        [EnumMember(Value = "DELETE_PAGES")]
        DeletePages,
        [EnumMember(Value = "ADD_PAGES")]
        AddPages,
        [EnumMember(Value = "ROTATE_PAGES")]
        RotatePages
    }

    [Newtonsoft.Json.JsonConverter(typeof(Newtonsoft.Json.Converters.StringEnumConverter))]
    public enum BodyInputPageOperationsTypeOperationsTypeItemRotationType
    {
        [EnumMember(Value = "ROTATE_0")]
        Rotate0,
        [EnumMember(Value = "ROTATE_CLOCKWISE_90")]
        RotateClockwise90,
        [EnumMember(Value = "ROTATE_180")]
        Rotate180,
        [EnumMember(Value = "ROTATE_COUNTERCLOCKWISE_90")]
        RotateCounterclockwise90
    }

    public class SearchReplacePdfTextBodyInput
    {
        public SearchReplacePdfTextBodyInput(string documentId, BodyInputSearchAndReplaceSettingsType searchAndReplaceSettings)
        {
            this.DocumentId = documentId;
            this.SearchAndReplaceSettings = searchAndReplaceSettings;
        }

        [JsonProperty("documentId", DefaultValueHandling = DefaultValueHandling.Include)]
        public string DocumentId { get; set; }

        [JsonProperty("password")]
        public string Password { get; set; }

        [JsonProperty("pageRange")]
        public string PageRange { get; set; }

        [JsonProperty("config", DefaultValueHandling = DefaultValueHandling.Include)]
        public BodyInputSearchAndReplaceSettingsType SearchAndReplaceSettings { get; set; }
    }

    public class BodyInputSearchAndReplaceSettingsType
    {
        public BodyInputSearchAndReplaceSettingsType(string[] searchTexts, string[] replacementTexts)
        {
            this.SearchTexts = searchTexts;
            this.ReplacementTexts = replacementTexts;
        }

        [JsonProperty("patterns", DefaultValueHandling = DefaultValueHandling.Include)]
        public string[] SearchTexts { get; set; }

        [JsonProperty("replaceTexts", DefaultValueHandling = DefaultValueHandling.Include)]
        public string[] ReplacementTexts { get; set; }

        [JsonProperty("isWholeWord", DefaultValueHandling = DefaultValueHandling.Include)]
        public bool? WholeWordsOnly { get; set; } = true;

        [JsonProperty("isCaseSensitive", DefaultValueHandling = DefaultValueHandling.Include)]
        public bool? CaseSensitive { get; set; } = true;
    }

    public class WatermarkPdfBodyInput
    {
        public WatermarkPdfBodyInput(string documentId, BodyInputWatermarkSettingsType watermarkSettings)
        {
            this.DocumentId = documentId;
            this.WatermarkSettings = watermarkSettings;
        }

        [JsonProperty("documentId", DefaultValueHandling = DefaultValueHandling.Include)]
        public string DocumentId { get; set; }

        [JsonProperty("password")]
        public string Password { get; set; }

        [JsonProperty("pageRange")]
        public string PageRange { get; set; }

        [JsonProperty("config", DefaultValueHandling = DefaultValueHandling.Include)]
        public BodyInputWatermarkSettingsType WatermarkSettings { get; set; }
    }

    public class BodyInputWatermarkSettingsType
    {
        public BodyInputWatermarkSettingsType(BodyInputWatermarkSettingsTypeWatermarkTypeType watermarkType)
        {
            this.WatermarkType = watermarkType;
        }

        [JsonProperty("position", DefaultValueHandling = DefaultValueHandling.Include)]
        public BodyInputWatermarkSettingsTypePositionType? Position { get; set; } = global::Microsoft.Azure.Workflows.Sdk.Connectors.Foxitpdfservices.BodyInputWatermarkSettingsTypePositionType.TopLeft;

        [JsonProperty("scaleX")]
        public double? HorizontalScale { get; set; }

        [JsonProperty("scaleY")]
        public double? VerticalScale { get; set; }

        [JsonProperty("offsetX")]
        public int? HorizontalOffset { get; set; }

        [JsonProperty("offsetY")]
        public int? VerticalOffset { get; set; }

        [JsonProperty("rotation")]
        public double? Rotation { get; set; }

        [JsonProperty("opacity")]
        public int? Opacity { get; set; }

        [JsonProperty("asAnnotation")]
        public bool? AsAnnotation { get; set; }

        [JsonProperty("onTopOfPage")]
        public bool? OnTopOfPage { get; set; }

        [JsonProperty("noPrint")]
        public bool? HideWhenPrinting { get; set; }

        [JsonProperty("invisible")]
        public bool? Invisible { get; set; }

        [JsonProperty("type", DefaultValueHandling = DefaultValueHandling.Include)]
        public BodyInputWatermarkSettingsTypeWatermarkTypeType WatermarkType { get; set; }

        [JsonProperty("text")]
        public string Text { get; set; }

        [JsonProperty("fontSize")]
        public double? FontSize { get; set; }

        [JsonProperty("fontName")]
        public string FontName { get; set; }

        [JsonProperty("color")]
        public string TextColor { get; set; }

        [JsonProperty("fontStyle")]
        public string FontStyle { get; set; }

        [JsonProperty("alignment")]
        public string Alignment { get; set; }

        [JsonProperty("lineSpace")]
        public double? LineSpacing { get; set; }

        [JsonProperty("imageDocId")]
        public string ImageDocumentId { get; set; }
    }

    [Newtonsoft.Json.JsonConverter(typeof(Newtonsoft.Json.Converters.StringEnumConverter))]
    public enum BodyInputWatermarkSettingsTypePositionType
    {
        [EnumMember(Value = "TOP_LEFT")]
        TopLeft,
        [EnumMember(Value = "TOP_CENTER")]
        TopCenter,
        [EnumMember(Value = "TOP_RIGHT")]
        TopRight,
        [EnumMember(Value = "CENTER_LEFT")]
        CenterLeft,
        [EnumMember(Value = "CENTER")]
        Center,
        [EnumMember(Value = "CENTER_RIGHT")]
        CenterRight,
        [EnumMember(Value = "BOTTOM_LEFT")]
        BottomLeft,
        [EnumMember(Value = "BOTTOM_CENTER")]
        BottomCenter,
        [EnumMember(Value = "BOTTOM_RIGHT")]
        BottomRight
    }

    [Newtonsoft.Json.JsonConverter(typeof(Newtonsoft.Json.Converters.StringEnumConverter))]
    public enum BodyInputWatermarkSettingsTypeWatermarkTypeType
    {
        [EnumMember(Value = "TEXT")]
        Text,
        [EnumMember(Value = "IMAGE")]
        Image
    }

    public class CombinePdfsBodyInput
    {
        public CombinePdfsBodyInput(BodyInputDocumentsTypeItem[] documents)
        {
            this.Documents = documents;
        }

        [JsonProperty("documentInfos", DefaultValueHandling = DefaultValueHandling.Include)]
        public BodyInputDocumentsTypeItem[] Documents { get; set; }

        [JsonProperty("config", DefaultValueHandling = DefaultValueHandling.Include)]
        public CombinePdfsBodyInputOptionsType Options { get; set; } = new CombinePdfsBodyInputOptionsType();
    }

    public class BodyInputDocumentsTypeItem
    {
        public BodyInputDocumentsTypeItem(string documentId)
        {
            this.DocumentId = documentId;
        }

        [JsonProperty("documentId", DefaultValueHandling = DefaultValueHandling.Include)]
        public string DocumentId { get; set; }

        [JsonProperty("password")]
        public string Password { get; set; }
    }

    public class CombinePdfsBodyInputOptionsType
    {
        [JsonProperty("addBookmark", DefaultValueHandling = DefaultValueHandling.Include)]
        public bool? KeepBookmarks { get; set; } = true;

        [JsonProperty("continueMergeOnError", DefaultValueHandling = DefaultValueHandling.Include)]
        public bool? ContinueOnError { get; set; } = true;

        [JsonProperty("retainPageNumbers", DefaultValueHandling = DefaultValueHandling.Include)]
        public bool? RetainPageNumbers { get; set; } = false;

        [JsonProperty("addToc", DefaultValueHandling = DefaultValueHandling.Include)]
        public bool? AddTableOfContents { get; set; } = false;

        [JsonProperty("tocBookmarkLevels", DefaultValueHandling = DefaultValueHandling.Include)]
        public string TableOfContentsLevels { get; set; } = "1-5";

        [JsonProperty("tocTitle", DefaultValueHandling = DefaultValueHandling.Include)]
        public string TableOfContentsTitle { get; set; } = "Table of Contents";
    }

    public class ImportPdfFormDataBodyInput
    {
        public ImportPdfFormDataBodyInput(string documentId, JToken formData)
        {
            this.DocumentId = documentId;
            this.FormData = formData;
        }

        [JsonProperty("documentId", DefaultValueHandling = DefaultValueHandling.Include)]
        public string DocumentId { get; set; }

        [JsonProperty("password")]
        public string Password { get; set; }

        [JsonProperty("formData", DefaultValueHandling = DefaultValueHandling.Include)]
        public JToken FormData { get; set; }
    }

    public class AnalyzeTemplateResponse
    {
        [JsonProperty("singleTagsString")]
        public string SingleTags { get; set; }

        [JsonProperty("doubleTagsString")]
        public string GroupTags { get; set; }
    }

    public class AnalyzeDocumentTemplateBodyInput
    {
        public AnalyzeDocumentTemplateBodyInput(string templateFileName, global::Microsoft.Azure.Workflows.Sdk.WorkflowBinaryContent templateFileContent)
        {
            this.TemplateFileName = templateFileName;
            this.TemplateFileContent = templateFileContent;
        }

        [JsonProperty("fileName", DefaultValueHandling = DefaultValueHandling.Include)]
        public string TemplateFileName { get; set; }

        [JsonProperty("fileContent", DefaultValueHandling = DefaultValueHandling.Include)]
        public global::Microsoft.Azure.Workflows.Sdk.WorkflowBinaryContent TemplateFileContent { get; set; }
    }

    public class GenerateDocumentBodyInput
    {
        public GenerateDocumentBodyInput(string templateFileName, global::Microsoft.Azure.Workflows.Sdk.WorkflowBinaryContent templateFileContent)
        {
            this.TemplateFileName = templateFileName;
            this.TemplateFileContent = templateFileContent;
        }

        [JsonProperty("fileName", DefaultValueHandling = DefaultValueHandling.Include)]
        public string TemplateFileName { get; set; }

        [JsonProperty("fileContent", DefaultValueHandling = DefaultValueHandling.Include)]
        public global::Microsoft.Azure.Workflows.Sdk.WorkflowBinaryContent TemplateFileContent { get; set; }

        [JsonProperty("documentValues")]
        public JToken DocumentValues { get; set; }

        [JsonProperty("outputFormat", DefaultValueHandling = DefaultValueHandling.Include)]
        public BodyInputOutputFormatType OutputFormat { get; set; } = global::Microsoft.Azure.Workflows.Sdk.Connectors.Foxitpdfservices.BodyInputOutputFormatType.Pdf;

        [JsonProperty("currencyCulture")]
        public string CurrencyCulture { get; set; }
    }

    [Newtonsoft.Json.JsonConverter(typeof(Newtonsoft.Json.Converters.StringEnumConverter))]
    public enum BodyInputOutputFormatType
    {
        [EnumMember(Value = "pdf")]
        Pdf,
        [EnumMember(Value = "docx")]
        Docx
    }
}

namespace Microsoft.Azure.Workflows.Sdk
{
    using Microsoft.Azure.Workflows.Sdk.Connectors.Foxitpdfservices;

    public partial class WorkflowManagedActions
    {
        public FoxitpdfservicesActions Foxitpdfservices(string connectionId) => new FoxitpdfservicesActions(connectionId);
    }

    public partial class WorkflowManagedTriggers
    {
        public FoxitpdfservicesTriggers Foxitpdfservices(string connectionId) => new FoxitpdfservicesTriggers(connectionId);
    }
}