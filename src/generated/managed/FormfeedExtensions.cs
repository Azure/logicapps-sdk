//------------------------------------------------------------
// Copyright (c) Microsoft Corporation.  All rights reserved.
//------------------------------------------------------------

namespace Microsoft.Azure.Workflows.Sdk.Connectors.Formfeed
{
    using System.Linq.Expressions;
    using Microsoft.Azure.Workflows.Sdk.Expressions;
    using System.Runtime.Serialization;
    using Newtonsoft.Json;
    using Newtonsoft.Json.Linq;

    public class FormfeedActions([ConnectionName] string connectionId)
    {
        [ConnectorOperation(Type = ConnectorType.ApiManagement, ConnectorName = "formfeed")]
        public IBodyWorkflowAction<Render, ApiConnectionActionConfiguration> CreateDocument(Expression<Func<CreateDocumentBodyInput>> body)
        {
            var __workflow_body = WorkflowExpression.Compile(body, nameof(body), required: true);
            return new DeferredBodyAction<Render, ApiConnectionActionConfiguration>(() =>
            {
                var apiCallPath = "/v1/renders";
                var apiCallHttpMethod = "post";
                var callPayload = new ApiConnectionActionInput(apiCallPath, apiCallHttpMethod, connectionId);
                callPayload.Body = ExpressionConverter.ConvertO(__workflow_body);
                return new ApiConnectionAction<Render>(callPayload);
            });
        }

        [ConnectorOperation(Type = ConnectorType.ApiManagement, ConnectorName = "formfeed")]
        public IBodyWorkflowAction<string, ApiConnectionActionConfiguration> CreateDocumentFile(Expression<Func<CreateDocumentBodyInput>> body)
        {
            var __workflow_body = WorkflowExpression.Compile(body, nameof(body), required: true);
            return new DeferredBodyAction<string, ApiConnectionActionConfiguration>(() =>
            {
                var apiCallPath = "/v1/renders/file";
                var apiCallHttpMethod = "post";
                var callPayload = new ApiConnectionActionInput(apiCallPath, apiCallHttpMethod, connectionId);
                callPayload.Queries["output"] = Convert.ToString("binary");
                callPayload.Body = ExpressionConverter.ConvertO(__workflow_body);
                return new ApiConnectionAction<string>(callPayload);
            });
        }

        [ConnectorOperation(Type = ConnectorType.ApiManagement, ConnectorName = "formfeed")]
        public IBodyWorkflowAction<Render, ApiConnectionActionConfiguration> CreateDocumentFromHtml(Expression<Func<CreateDocumentFromHtmlBodyInput>> body)
        {
            var __workflow_body = WorkflowExpression.Compile(body, nameof(body), required: true);
            return new DeferredBodyAction<Render, ApiConnectionActionConfiguration>(() =>
            {
                var apiCallPath = "/v1/renders/html";
                var apiCallHttpMethod = "post";
                var callPayload = new ApiConnectionActionInput(apiCallPath, apiCallHttpMethod, connectionId);
                callPayload.Body = ExpressionConverter.ConvertO(__workflow_body);
                return new ApiConnectionAction<Render>(callPayload);
            });
        }

        [ConnectorOperation(Type = ConnectorType.ApiManagement, ConnectorName = "formfeed")]
        public IBodyWorkflowAction<Render, ApiConnectionActionConfiguration> CreateDocumentFromUrl(Expression<Func<CreateDocumentFromUrlBodyInput>> body)
        {
            var __workflow_body = WorkflowExpression.Compile(body, nameof(body), required: true);
            return new DeferredBodyAction<Render, ApiConnectionActionConfiguration>(() =>
            {
                var apiCallPath = "/v1/renders/url";
                var apiCallHttpMethod = "post";
                var callPayload = new ApiConnectionActionInput(apiCallPath, apiCallHttpMethod, connectionId);
                callPayload.Body = ExpressionConverter.ConvertO(__workflow_body);
                return new ApiConnectionAction<Render>(callPayload);
            });
        }

        [ConnectorOperation(Type = ConnectorType.ApiManagement, ConnectorName = "formfeed")]
        public IBodyWorkflowAction<Render, ApiConnectionActionConfiguration> GetRender(Expression<Func<string>> id)
        {
            var __workflow_id = WorkflowExpression.Compile(id, nameof(id), required: true);
            return new DeferredBodyAction<Render, ApiConnectionActionConfiguration>(() =>
            {
                var apiCallPath = ExpressionConverter.Convert(WorkflowExpression.GeneratedPath("/v1/renders/{0}", __workflow_id.WithUrlEncoding(1)));
                var apiCallHttpMethod = "get";
                var callPayload = new ApiConnectionActionInput(apiCallPath, apiCallHttpMethod, connectionId);
                return new ApiConnectionAction<Render>(callPayload);
            });
        }

        [ConnectorOperation(Type = ConnectorType.ApiManagement, ConnectorName = "formfeed")]
        public IBodyWorkflowAction<Batch, ApiConnectionActionConfiguration> GetBatch(Expression<Func<string>> id)
        {
            var __workflow_id = WorkflowExpression.Compile(id, nameof(id), required: true);
            return new DeferredBodyAction<Batch, ApiConnectionActionConfiguration>(() =>
            {
                var apiCallPath = ExpressionConverter.Convert(WorkflowExpression.GeneratedPath("/v1/jobs/{0}", __workflow_id.WithUrlEncoding(1)));
                var apiCallHttpMethod = "get";
                var callPayload = new ApiConnectionActionInput(apiCallPath, apiCallHttpMethod, connectionId);
                return new ApiConnectionAction<Batch>(callPayload);
            });
        }
    }

    public class FormfeedTriggers([ConnectionName] string connectionId)
    {
        [ConnectorOperation(Type = ConnectorType.ApiManagement, ConnectorName = "formfeed")]
        public IBodyWorkflowTrigger<WebhookEndpoint, ApiConnectionPollingTriggerConfiguration> WhenARenderFinishes(Expression<Func<WhenARenderFinishesBodyInput>> body)
        {
            var __workflow_body = WorkflowExpression.Compile(body, nameof(body), required: true);
            return new DeferredBodyTrigger<WebhookEndpoint, ApiConnectionPollingTriggerConfiguration>(() =>
            {
                var apiCallPath = "/v1/webhooks";
                var apiCallHttpMethod = "post";
                var callPayload = new ApiConnectionActionInput(apiCallPath, apiCallHttpMethod, connectionId);
                callPayload.Body = ExpressionConverter.ConvertO(__workflow_body);
                return new ApiConnectionPollingTrigger<WebhookEndpoint>(callPayload);
            });
        }
    }

    public class Render
    {
        [JsonProperty("id")]
        public string Id { get; set; }

        [JsonProperty("status")]
        public string Status { get; set; }

        [JsonProperty("output")]
        public string Output { get; set; }

        [JsonProperty("download_url")]
        public string DownloadUrl { get; set; }

        [JsonProperty("expires_at")]
        public string ExpiresAt { get; set; }

        [JsonProperty("bytes")]
        public int Bytes { get; set; }

        [JsonProperty("page_count")]
        public int PageCount { get; set; }

        [JsonProperty("units")]
        public double Units { get; set; }

        [JsonProperty("region")]
        public string Region { get; set; }

        [JsonProperty("environment")]
        public string Environment { get; set; }

        [JsonProperty("template")]
        public RenderTemplateType Template { get; set; }

        [JsonProperty("engine_version")]
        public string EngineVersion { get; set; }

        [JsonProperty("template_checksum")]
        public string TemplateChecksum { get; set; }

        [JsonProperty("output_sha256")]
        public string OutputSha256 { get; set; }

        [JsonProperty("deduplicated")]
        public bool Deduplicated { get; set; }

        [JsonProperty("storage")]
        public RenderStorageType Storage { get; set; }

        [JsonProperty("timings")]
        public RenderTimingsType Timings { get; set; }

        [JsonProperty("error")]
        public RenderErrorType Error { get; set; }

        [JsonProperty("meta")]
        public JToken Meta { get; set; }

        [JsonProperty("created_at")]
        public string CreatedAt { get; set; }

        [JsonProperty("completed_at")]
        public string CompletedAt { get; set; }
    }

    public class RenderTemplateType
    {
        [JsonProperty("id")]
        public string Id { get; set; }

        [JsonProperty("slug")]
        public string Slug { get; set; }

        [JsonProperty("version")]
        public int Version { get; set; }

        [JsonProperty("channel")]
        public string Channel { get; set; }

        [JsonProperty("canary")]
        public bool Canary { get; set; }
    }

    public class RenderStorageType
    {
        [JsonProperty("status")]
        public string Status { get; set; }

        [JsonProperty("bucket")]
        public string Bucket { get; set; }

        [JsonProperty("key")]
        public string Key { get; set; }

        [JsonProperty("url")]
        public string Url { get; set; }

        [JsonProperty("reason")]
        public string Reason { get; set; }

        [JsonProperty("error")]
        public RenderStorageTypeErrorType Error { get; set; }
    }

    public class RenderStorageTypeErrorType
    {
        [JsonProperty("code")]
        public string Code { get; set; }

        [JsonProperty("http_status")]
        public int HttpStatus { get; set; }

        [JsonProperty("message")]
        public string Message { get; set; }
    }

    public class RenderTimingsType
    {
        [JsonProperty("queue_ms")]
        public int QueueMS { get; set; }

        [JsonProperty("compile_ms")]
        public int CompileMS { get; set; }

        [JsonProperty("render_ms")]
        public int RenderMS { get; set; }

        [JsonProperty("upload_ms")]
        public int UploadMS { get; set; }

        [JsonProperty("total_ms")]
        public int TotalMS { get; set; }
    }

    public class RenderErrorType
    {
        [JsonProperty("type")]
        public string Type { get; set; }

        [JsonProperty("title")]
        public string Title { get; set; }

        [JsonProperty("status")]
        public int Status { get; set; }

        [JsonProperty("detail")]
        public string Detail { get; set; }

        [JsonProperty("code")]
        public string Code { get; set; }

        [JsonProperty("location")]
        public RenderErrorTypeLocationType Location { get; set; }

        [JsonProperty("request_id")]
        public string RequestId { get; set; }

        [JsonProperty("errors")]
        public RenderErrorTypeErrorsTypeItem[] Errors { get; set; }

        [JsonProperty("index")]
        public int Index { get; set; }
    }

    public class RenderErrorTypeLocationType
    {
        [JsonProperty("line")]
        public int Line { get; set; }

        [JsonProperty("column")]
        public int Column { get; set; }

        [JsonProperty("file")]
        public string File { get; set; }

        [JsonProperty("part")]
        public string Part { get; set; }

        [JsonProperty("paragraph")]
        public int Paragraph { get; set; }
    }

    public class RenderErrorTypeErrorsTypeItem
    {
        [JsonProperty("path")]
        public string Path { get; set; }

        [JsonProperty("message")]
        public string Message { get; set; }
    }

    public class CreateDocumentBodyInput
    {
        public CreateDocumentBodyInput(string template)
        {
            this.Template = template;
        }

        [JsonProperty("template", DefaultValueHandling = DefaultValueHandling.Include)]
        public string Template { get; set; }

        [JsonProperty("data")]
        public JToken Data { get; set; }

        [JsonProperty("output")]
        public CreateDocumentBodyInputOutputType? Output { get; set; }

        [JsonProperty("filename")]
        public string FileName { get; set; }

        [JsonProperty("version")]
        public string Version { get; set; }

        [JsonProperty("locale")]
        public string Locale { get; set; }
    }

    [Newtonsoft.Json.JsonConverter(typeof(Newtonsoft.Json.Converters.StringEnumConverter))]
    public enum CreateDocumentBodyInputOutputType
    {
        [EnumMember(Value = "pdf")]
        Pdf,
        [EnumMember(Value = "png")]
        Png,
        [EnumMember(Value = "jpg")]
        Jpg,
        [EnumMember(Value = "webp")]
        Webp,
        [EnumMember(Value = "docx")]
        Docx,
        [EnumMember(Value = "pptx")]
        Pptx
    }

    public class CreateDocumentFromHtmlBodyInput
    {
        public CreateDocumentFromHtmlBodyInput(string html)
        {
            this.Html = html;
        }

        [JsonProperty("html", DefaultValueHandling = DefaultValueHandling.Include)]
        public string Html { get; set; }

        [JsonProperty("engine", DefaultValueHandling = DefaultValueHandling.Include)]
        public BodyInputTemplateLanguageType? TemplateLanguage { get; set; } = global::Microsoft.Azure.Workflows.Sdk.Connectors.Formfeed.BodyInputTemplateLanguageType.Jinja2;

        [JsonProperty("data")]
        public JToken Data { get; set; }

        [JsonProperty("output")]
        public CreateDocumentFromHtmlBodyInputOutputType? Output { get; set; }

        [JsonProperty("filename")]
        public string FileName { get; set; }
    }

    [Newtonsoft.Json.JsonConverter(typeof(Newtonsoft.Json.Converters.StringEnumConverter))]
    public enum BodyInputTemplateLanguageType
    {
        [EnumMember(Value = "jinja2")]
        Jinja2,
        [EnumMember(Value = "liquid")]
        Liquid,
        [EnumMember(Value = "handlebars")]
        Handlebars
    }

    [Newtonsoft.Json.JsonConverter(typeof(Newtonsoft.Json.Converters.StringEnumConverter))]
    public enum CreateDocumentFromHtmlBodyInputOutputType
    {
        [EnumMember(Value = "pdf")]
        Pdf,
        [EnumMember(Value = "png")]
        Png,
        [EnumMember(Value = "jpg")]
        Jpg,
        [EnumMember(Value = "webp")]
        Webp
    }

    public class CreateDocumentFromUrlBodyInput
    {
        public CreateDocumentFromUrlBodyInput(string url)
        {
            this.Url = url;
        }

        [JsonProperty("url", DefaultValueHandling = DefaultValueHandling.Include)]
        public string Url { get; set; }

        [JsonProperty("output")]
        public CreateDocumentFromHtmlBodyInputOutputType? Output { get; set; }

        [JsonProperty("filename")]
        public string FileName { get; set; }
    }

    public class Batch
    {
        [JsonProperty("id")]
        public string Id { get; set; }

        [JsonProperty("status")]
        public string Status { get; set; }

        [JsonProperty("total")]
        public int Total { get; set; }

        [JsonProperty("succeeded")]
        public int Succeeded { get; set; }

        [JsonProperty("failed")]
        public int Failed { get; set; }

        [JsonProperty("zip_url")]
        public string ZipUrl { get; set; }

        [JsonProperty("storage")]
        public BatchStorageType Storage { get; set; }

        [JsonProperty("items")]
        public BatchItemsTypeItem[] Items { get; set; }

        [JsonProperty("meta")]
        public JToken Meta { get; set; }

        [JsonProperty("created_at")]
        public string CreatedAt { get; set; }

        [JsonProperty("completed_at")]
        public string CompletedAt { get; set; }
    }

    public class BatchStorageType
    {
        [JsonProperty("status")]
        public string Status { get; set; }

        [JsonProperty("bucket")]
        public string Bucket { get; set; }

        [JsonProperty("key")]
        public string Key { get; set; }

        [JsonProperty("url")]
        public string Url { get; set; }

        [JsonProperty("reason")]
        public string Reason { get; set; }

        [JsonProperty("error")]
        public BatchStorageTypeErrorType Error { get; set; }
    }

    public class BatchStorageTypeErrorType
    {
        [JsonProperty("code")]
        public string Code { get; set; }

        [JsonProperty("http_status")]
        public int HttpStatus { get; set; }

        [JsonProperty("message")]
        public string Message { get; set; }
    }

    public class BatchItemsTypeItem
    {
        [JsonProperty("id")]
        public string Id { get; set; }

        [JsonProperty("status")]
        public string Status { get; set; }

        [JsonProperty("output")]
        public string Output { get; set; }

        [JsonProperty("download_url")]
        public string DownloadUrl { get; set; }

        [JsonProperty("expires_at")]
        public string ExpiresAt { get; set; }

        [JsonProperty("bytes")]
        public int Bytes { get; set; }

        [JsonProperty("page_count")]
        public int PageCount { get; set; }

        [JsonProperty("units")]
        public double Units { get; set; }

        [JsonProperty("region")]
        public string Region { get; set; }

        [JsonProperty("environment")]
        public string Environment { get; set; }

        [JsonProperty("template")]
        public BatchItemsTypeItemTemplateType Template { get; set; }

        [JsonProperty("engine_version")]
        public string EngineVersion { get; set; }

        [JsonProperty("template_checksum")]
        public string TemplateChecksum { get; set; }

        [JsonProperty("output_sha256")]
        public string OutputSha256 { get; set; }

        [JsonProperty("deduplicated")]
        public bool Deduplicated { get; set; }

        [JsonProperty("storage")]
        public BatchItemsTypeItemStorageType Storage { get; set; }

        [JsonProperty("timings")]
        public BatchItemsTypeItemTimingsType Timings { get; set; }

        [JsonProperty("error")]
        public BatchItemsTypeItemErrorType Error { get; set; }

        [JsonProperty("meta")]
        public JToken Meta { get; set; }

        [JsonProperty("created_at")]
        public string CreatedAt { get; set; }

        [JsonProperty("completed_at")]
        public string CompletedAt { get; set; }
    }

    public class BatchItemsTypeItemTemplateType
    {
        [JsonProperty("id")]
        public string Id { get; set; }

        [JsonProperty("slug")]
        public string Slug { get; set; }

        [JsonProperty("version")]
        public int Version { get; set; }

        [JsonProperty("channel")]
        public string Channel { get; set; }

        [JsonProperty("canary")]
        public bool Canary { get; set; }
    }

    public class BatchItemsTypeItemStorageType
    {
        [JsonProperty("status")]
        public string Status { get; set; }

        [JsonProperty("bucket")]
        public string Bucket { get; set; }

        [JsonProperty("key")]
        public string Key { get; set; }

        [JsonProperty("url")]
        public string Url { get; set; }

        [JsonProperty("reason")]
        public string Reason { get; set; }

        [JsonProperty("error")]
        public JToken Error { get; set; }
    }

    public class BatchItemsTypeItemTimingsType
    {
        [JsonProperty("queue_ms")]
        public int QueueMS { get; set; }

        [JsonProperty("compile_ms")]
        public int CompileMS { get; set; }

        [JsonProperty("render_ms")]
        public int RenderMS { get; set; }

        [JsonProperty("upload_ms")]
        public int UploadMS { get; set; }

        [JsonProperty("total_ms")]
        public int TotalMS { get; set; }
    }

    public class BatchItemsTypeItemErrorType
    {
        [JsonProperty("type")]
        public string Type { get; set; }

        [JsonProperty("title")]
        public string Title { get; set; }

        [JsonProperty("status")]
        public int Status { get; set; }

        [JsonProperty("detail")]
        public string Detail { get; set; }

        [JsonProperty("code")]
        public string Code { get; set; }

        [JsonProperty("location")]
        public BatchItemsTypeItemErrorTypeLocationType Location { get; set; }

        [JsonProperty("request_id")]
        public string RequestId { get; set; }

        [JsonProperty("errors")]
        public BatchItemsTypeItemErrorTypeErrorsTypeItem[] Errors { get; set; }

        [JsonProperty("index")]
        public int Index { get; set; }
    }

    public class BatchItemsTypeItemErrorTypeLocationType
    {
        [JsonProperty("line")]
        public int Line { get; set; }

        [JsonProperty("column")]
        public int Column { get; set; }

        [JsonProperty("file")]
        public string File { get; set; }

        [JsonProperty("part")]
        public string Part { get; set; }

        [JsonProperty("paragraph")]
        public int Paragraph { get; set; }
    }

    public class BatchItemsTypeItemErrorTypeErrorsTypeItem
    {
        [JsonProperty("path")]
        public JToken Path { get; set; }

        [JsonProperty("message")]
        public JToken Message { get; set; }
    }

    public class WebhookEndpoint
    {
        [JsonProperty("url")]
        public string Url { get; set; }

        [JsonProperty("events")]
        public string[] Events { get; set; }

        [JsonProperty("environments")]
        public string[] Environments { get; set; }

        [JsonProperty("description")]
        public string Description { get; set; }

        [JsonProperty("enabled")]
        public bool Enabled { get; set; }

        [JsonProperty("id")]
        public string Id { get; set; }

        [JsonProperty("secret")]
        public string Secret { get; set; }

        [JsonProperty("created_at")]
        public string CreatedAt { get; set; }
    }

    public class WhenARenderFinishesBodyInput
    {
        public WhenARenderFinishesBodyInput(BodyInputEventsTypeItem[] events)
        {
            this.Events = events;
        }

        [JsonProperty("url", DefaultValueHandling = DefaultValueHandling.Include)]
        internal string CallbackUrl { get; set; } = "#{listCallbackUrl()}";

        [JsonProperty("events", DefaultValueHandling = DefaultValueHandling.Include)]
        public BodyInputEventsTypeItem[] Events { get; set; }

        [JsonProperty("environments")]
        public BodyInputEnvironmentsTypeItem[] Environments { get; set; }

        [JsonProperty("description", DefaultValueHandling = DefaultValueHandling.Include)]
        internal string Description { get; set; } = "Power Automate";
    }

    [Newtonsoft.Json.JsonConverter(typeof(Newtonsoft.Json.Converters.StringEnumConverter))]
    public enum BodyInputEventsTypeItem
    {
        [EnumMember(Value = "render.completed")]
        RenderCompleted,
        [EnumMember(Value = "render.failed")]
        RenderFailed,
        [EnumMember(Value = "job.completed")]
        JobCompleted,
        [EnumMember(Value = "job.failed")]
        JobFailed
    }

    [Newtonsoft.Json.JsonConverter(typeof(Newtonsoft.Json.Converters.StringEnumConverter))]
    public enum BodyInputEnvironmentsTypeItem
    {
        [EnumMember(Value = "live")]
        Live,
        [EnumMember(Value = "test")]
        Test
    }
}

namespace Microsoft.Azure.Workflows.Sdk
{
    using Microsoft.Azure.Workflows.Sdk.Connectors.Formfeed;

    public partial class WorkflowManagedActions
    {
        public FormfeedActions Formfeed(string connectionId) => new FormfeedActions(connectionId);
    }

    public partial class WorkflowManagedTriggers
    {
        public FormfeedTriggers Formfeed(string connectionId) => new FormfeedTriggers(connectionId);
    }
}