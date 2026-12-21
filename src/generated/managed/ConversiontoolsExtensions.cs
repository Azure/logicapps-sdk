//------------------------------------------------------------
// Copyright (c) Microsoft Corporation.  All rights reserved.
//------------------------------------------------------------

namespace Microsoft.Azure.Workflows.Sdk.Connectors.Conversiontools
{
    using System.Linq.Expressions;
    using Microsoft.Azure.Workflows.Sdk.Expressions;
    using System.Runtime.Serialization;
    using Newtonsoft.Json;
    using Newtonsoft.Json.Linq;

    public class ConversiontoolsActions([ConnectionName] string connectionId)
    {
        [ConnectorOperation(Type = ConnectorType.ApiManagement, ConnectorName = "conversiontools")]
        public IBodyWorkflowAction<ConvertedFile, ApiConnectionActionConfiguration> ConvertFile(Expression<Func<ConvertFileBodyInput>> body)
        {
            var __workflow_body = WorkflowExpression.Compile(body, nameof(body), required: true);
            return new DeferredBodyAction<ConvertedFile, ApiConnectionActionConfiguration>(() =>
            {
                var apiCallPath = "/connector/convert-file";
                var apiCallHttpMethod = "post";
                var callPayload = new ApiConnectionActionInput(apiCallPath, apiCallHttpMethod, connectionId);
                callPayload.Headers["X-API-Source"] = Convert.ToString("power-automate");
                callPayload.Body = ExpressionConverter.ConvertO(__workflow_body);
                return new ApiConnectionAction<ConvertedFile>(callPayload);
            });
        }

        [ConnectorOperation(Type = ConnectorType.ApiManagement, ConnectorName = "conversiontools")]
        public IBodyWorkflowAction<ConvertedFile, ApiConnectionActionConfiguration> ConvertUrl(Expression<Func<ConvertUrlBodyInput>> body)
        {
            var __workflow_body = WorkflowExpression.Compile(body, nameof(body), required: true);
            return new DeferredBodyAction<ConvertedFile, ApiConnectionActionConfiguration>(() =>
            {
                var apiCallPath = "/connector/convert-url";
                var apiCallHttpMethod = "post";
                var callPayload = new ApiConnectionActionInput(apiCallPath, apiCallHttpMethod, connectionId);
                callPayload.Headers["X-API-Source"] = Convert.ToString("power-automate");
                callPayload.Body = ExpressionConverter.ConvertO(__workflow_body);
                return new ApiConnectionAction<ConvertedFile>(callPayload);
            });
        }
    }

    public class ConversiontoolsTriggers([ConnectionName] string connectionId)
    {
    }

    public class ConvertedFile
    {
        [JsonProperty("task_id")]
        public string TaskId { get; set; }

        [JsonProperty("file_name")]
        public string FileName { get; set; }

        [JsonProperty("file_size")]
        public int FileSize { get; set; }

        [JsonProperty("file_content")]
        public string FileContent { get; set; }
    }

    public class ConvertFileBodyInput
    {
        public ConvertFileBodyInput(string converter, string fileName, global::Microsoft.Azure.Workflows.Sdk.WorkflowBinaryContent fileContent)
        {
            this.Converter = converter;
            this.FileName = fileName;
            this.FileContent = fileContent;
        }

        [JsonProperty("type", DefaultValueHandling = DefaultValueHandling.Include)]
        public string Converter { get; set; }

        [JsonProperty("file_name", DefaultValueHandling = DefaultValueHandling.Include)]
        public string FileName { get; set; }

        [JsonProperty("file_content", DefaultValueHandling = DefaultValueHandling.Include)]
        public global::Microsoft.Azure.Workflows.Sdk.WorkflowBinaryContent FileContent { get; set; }

        [JsonProperty("options")]
        public JToken Options { get; set; }
    }

    public class ConvertUrlBodyInput
    {
        public ConvertUrlBodyInput(string converter, string url)
        {
            this.Converter = converter;
            this.Url = url;
        }

        [JsonProperty("type", DefaultValueHandling = DefaultValueHandling.Include)]
        public string Converter { get; set; }

        [JsonProperty("url", DefaultValueHandling = DefaultValueHandling.Include)]
        public string Url { get; set; }

        [JsonProperty("file_name")]
        public string FileName { get; set; }

        [JsonProperty("options")]
        public JToken Options { get; set; }
    }
}

namespace Microsoft.Azure.Workflows.Sdk
{
    using Microsoft.Azure.Workflows.Sdk.Connectors.Conversiontools;

    public partial class WorkflowManagedActions
    {
        public ConversiontoolsActions Conversiontools(string connectionId) => new ConversiontoolsActions(connectionId);
    }

    public partial class WorkflowManagedTriggers
    {
        public ConversiontoolsTriggers Conversiontools(string connectionId) => new ConversiontoolsTriggers(connectionId);
    }
}