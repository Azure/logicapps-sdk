//------------------------------------------------------------
// Copyright (c) Microsoft Corporation.  All rights reserved.
//------------------------------------------------------------

namespace Microsoft.Azure.Workflows.Sdk.Connectors.Varuna
{
    using System.Linq.Expressions;
    using Microsoft.Azure.Workflows.Sdk.Expressions;
    using System.Runtime.Serialization;
    using Newtonsoft.Json;
    using Newtonsoft.Json.Linq;

    public class VarunaActions([ConnectionName] string connectionId)
    {
        [ConnectorOperation(Type = ConnectorType.ApiManagement, ConnectorName = "varuna")]
        public IBodyWorkflowAction<JToken, ApiConnectionActionConfiguration> GetADocument(Expression<Func<string>> documentType, Expression<Func<string>> documentId)
        {
            var __workflow_documentType = WorkflowExpression.Compile(documentType, nameof(documentType), required: true);
            var __workflow_documentId = WorkflowExpression.Compile(documentId, nameof(documentId), required: true);
            return new DeferredBodyAction<JToken, ApiConnectionActionConfiguration>(() =>
            {
                var apiCallPath = "/getdocument";
                var apiCallHttpMethod = "get";
                var callPayload = new ApiConnectionActionInput(apiCallPath, apiCallHttpMethod, connectionId);
                callPayload.Headers["document_type"] = ExpressionConverter.Convert(__workflow_documentType);
                callPayload.Headers["document_id"] = ExpressionConverter.Convert(__workflow_documentId);
                return new ApiConnectionAction<JToken>(callPayload);
            });
        }

        [ConnectorOperation(Type = ConnectorType.ApiManagement, ConnectorName = "varuna")]
        public IBodyWorkflowAction<CreateADocumentResponse, ApiConnectionActionConfiguration> CreateADocument(Expression<Func<string>> documentType, Expression<Func<object>> createSchema = null)
        {
            var __workflow_documentType = WorkflowExpression.Compile(documentType, nameof(documentType), required: true);
            var __workflow_createSchema = WorkflowExpression.Compile(createSchema, nameof(createSchema), required: false);
            return new DeferredBodyAction<CreateADocumentResponse, ApiConnectionActionConfiguration>(() =>
            {
                var apiCallPath = "/createdocument";
                var apiCallHttpMethod = "post";
                var callPayload = new ApiConnectionActionInput(apiCallPath, apiCallHttpMethod, connectionId);
                callPayload.Headers["document_type"] = ExpressionConverter.Convert(__workflow_documentType);
                if (__workflow_createSchema != null)
                    callPayload.Body = ExpressionConverter.ConvertO(__workflow_createSchema);
                return new ApiConnectionAction<CreateADocumentResponse>(callPayload);
            });
        }

        [ConnectorOperation(Type = ConnectorType.ApiManagement, ConnectorName = "varuna")]
        public IBodyWorkflowAction<DeleteADocumentResponse, ApiConnectionActionConfiguration> DeleteADocument(Expression<Func<string>> documentType, Expression<Func<string>> documentId)
        {
            var __workflow_documentType = WorkflowExpression.Compile(documentType, nameof(documentType), required: true);
            var __workflow_documentId = WorkflowExpression.Compile(documentId, nameof(documentId), required: true);
            return new DeferredBodyAction<DeleteADocumentResponse, ApiConnectionActionConfiguration>(() =>
            {
                var apiCallPath = "/deletedocument";
                var apiCallHttpMethod = "delete";
                var callPayload = new ApiConnectionActionInput(apiCallPath, apiCallHttpMethod, connectionId);
                callPayload.Headers["document_type"] = ExpressionConverter.Convert(__workflow_documentType);
                callPayload.Headers["document_id"] = ExpressionConverter.Convert(__workflow_documentId);
                return new ApiConnectionAction<DeleteADocumentResponse>(callPayload);
            });
        }

        [ConnectorOperation(Type = ConnectorType.ApiManagement, ConnectorName = "varuna")]
        public IBodyWorkflowAction<UpdateADocumentResponse, ApiConnectionActionConfiguration> UpdateADocument(Expression<Func<string>> documentType, Expression<Func<string>> documentId, Expression<Func<object>> updateSchema = null)
        {
            var __workflow_documentType = WorkflowExpression.Compile(documentType, nameof(documentType), required: true);
            var __workflow_documentId = WorkflowExpression.Compile(documentId, nameof(documentId), required: true);
            var __workflow_updateSchema = WorkflowExpression.Compile(updateSchema, nameof(updateSchema), required: false);
            return new DeferredBodyAction<UpdateADocumentResponse, ApiConnectionActionConfiguration>(() =>
            {
                var apiCallPath = "/updatedocument";
                var apiCallHttpMethod = "patch";
                var callPayload = new ApiConnectionActionInput(apiCallPath, apiCallHttpMethod, connectionId);
                callPayload.Headers["document_type"] = ExpressionConverter.Convert(__workflow_documentType);
                callPayload.Headers["document_id"] = ExpressionConverter.Convert(__workflow_documentId);
                if (__workflow_updateSchema != null)
                    callPayload.Body = ExpressionConverter.ConvertO(__workflow_updateSchema);
                return new ApiConnectionAction<UpdateADocumentResponse>(callPayload);
            });
        }

        [ConnectorOperation(Type = ConnectorType.ApiManagement, ConnectorName = "varuna")]
        public IBodyWorkflowAction<JToken[], ApiConnectionActionConfiguration> GetAllDocumentsByType(Expression<Func<string>> documentType)
        {
            var __workflow_documentType = WorkflowExpression.Compile(documentType, nameof(documentType), required: true);
            return new DeferredBodyAction<JToken[], ApiConnectionActionConfiguration>(() =>
            {
                var apiCallPath = "/getalldocumentsbytype";
                var apiCallHttpMethod = "get";
                var callPayload = new ApiConnectionActionInput(apiCallPath, apiCallHttpMethod, connectionId);
                callPayload.Headers["document_type"] = ExpressionConverter.Convert(__workflow_documentType);
                return new ApiConnectionAction<JToken[]>(callPayload);
            });
        }
    }

    public class VarunaTriggers([ConnectionName] string connectionId)
    {
        [ConnectorOperation(Type = ConnectorType.ApiManagement, ConnectorName = "varuna")]
        public IBodyWorkflowTrigger<JToken, ApiConnectionPollingTriggerConfiguration> SubscribeTrigger(Expression<Func<BodyInput>> body)
        {
            var __workflow_body = WorkflowExpression.Compile(body, nameof(body), required: true);
            return new DeferredBodyTrigger<JToken, ApiConnectionPollingTriggerConfiguration>(() =>
            {
                var apiCallPath = "/subscribewebhook";
                var apiCallHttpMethod = "post";
                var callPayload = new ApiConnectionActionInput(apiCallPath, apiCallHttpMethod, connectionId);
                callPayload.Body = ExpressionConverter.ConvertO(__workflow_body);
                return new ApiConnectionPollingTrigger<JToken>(callPayload);
            });
        }
    }

    public class CreateADocumentResponse
    {
        public string DocumentId { get; set; }
    }

    public class DeleteADocumentResponse
    {
        public string DocumentId { get; set; }
    }

    public class UpdateADocumentResponse
    {
        public string DocumentId { get; set; }
    }

    public class BodyInput
    {
        public BodyInput(string triggerName)
        {
            this.TriggerName = triggerName;
        }

        [JsonProperty(DefaultValueHandling = DefaultValueHandling.Include)]
        internal string Acknowledge { get; set; } = "FireAndForget";

        [JsonProperty(DefaultValueHandling = DefaultValueHandling.Include)]
        internal string SubscriptionMode { get; set; } = "WebHookHttpEndpoint";

        [JsonProperty(DefaultValueHandling = DefaultValueHandling.Include)]
        internal string MessageTemplateFormat { get; set; } = "Json";

        [JsonProperty("Name", DefaultValueHandling = DefaultValueHandling.Include)]
        public string TriggerName { get; set; }
        public int? When { get; set; }

        [JsonProperty(DefaultValueHandling = DefaultValueHandling.Include)]
        internal string Endpoint { get; set; } = "#{listCallbackUrl()}";
    }
}

namespace Microsoft.Azure.Workflows.Sdk
{
    using Microsoft.Azure.Workflows.Sdk.Connectors.Varuna;

    public partial class WorkflowManagedActions
    {
        public VarunaActions Varuna(string connectionId) => new VarunaActions(connectionId);
    }

    public partial class WorkflowManagedTriggers
    {
        public VarunaTriggers Varuna(string connectionId) => new VarunaTriggers(connectionId);
    }
}