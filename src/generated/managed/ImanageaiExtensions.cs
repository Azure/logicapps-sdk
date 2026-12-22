//------------------------------------------------------------
// Copyright (c) Microsoft Corporation.  All rights reserved.
//------------------------------------------------------------

namespace Microsoft.Azure.Workflows.Sdk.Connectors.Imanageai
{
    using System.Linq.Expressions;
    using Microsoft.Azure.Workflows.Sdk.Expressions;
    using System.Runtime.Serialization;
    using Newtonsoft.Json;
    using Newtonsoft.Json.Linq;

    public class ImanageaiActions([ConnectionName] string connectionId)
    {
        [ConnectorOperation(Type = ConnectorType.ApiManagement, ConnectorName = "imanageai")]
        public IBodyWorkflowAction<DetectDocumentLanguageResponse, ApiConnectionActionConfiguration> DetectDocumentLanguage(Expression<Func<BodyInput>> body)
        {
            var __workflow_body = WorkflowExpression.Compile(body, nameof(body), required: true);
            return new DeferredBodyAction<DetectDocumentLanguageResponse, ApiConnectionActionConfiguration>(() =>
            {
                var apiCallPath = "/detectDocumentLanguage";
                var apiCallHttpMethod = "post";
                var callPayload = new ApiConnectionActionInput(apiCallPath, apiCallHttpMethod, connectionId);
                callPayload.Body = ExpressionConverter.ConvertO(__workflow_body);
                return new ApiConnectionAction<DetectDocumentLanguageResponse>(callPayload);
            });
        }
    }

    public class ImanageaiTriggers([ConnectionName] string connectionId)
    {
    }

    public class DetectDocumentLanguageResponse
    {
        [JsonProperty("data")]
        public DetectDocumentLanguageResponseDataType Data { get; set; }
    }

    public class DetectDocumentLanguageResponseDataType
    {
        [JsonProperty("language")]
        public string Language { get; set; }

        [JsonProperty("language_iso_639_1")]
        public string LanguageIso6391 { get; set; }

        [JsonProperty("confidence")]
        public double Confidence { get; set; }

        [JsonProperty("detected_language")]
        public bool DetectedLanguage { get; set; }
    }

    public class BodyInput
    {
        public BodyInput(string documentId)
        {
            this.DocumentId = documentId;
        }

        [JsonProperty("document_id", DefaultValueHandling = DefaultValueHandling.Include)]
        public string DocumentId { get; set; }
    }
}

namespace Microsoft.Azure.Workflows.Sdk
{
    using Microsoft.Azure.Workflows.Sdk.Connectors.Imanageai;

    public partial class WorkflowManagedActions
    {
        public ImanageaiActions Imanageai(string connectionId) => new ImanageaiActions(connectionId);
    }

    public partial class WorkflowManagedTriggers
    {
        public ImanageaiTriggers Imanageai(string connectionId) => new ImanageaiTriggers(connectionId);
    }
}