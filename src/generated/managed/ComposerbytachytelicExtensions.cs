//------------------------------------------------------------
// Copyright (c) Microsoft Corporation.  All rights reserved.
//------------------------------------------------------------

namespace Microsoft.Azure.Workflows.Sdk.Connectors.Composerbytachytelic
{
    using System.Linq.Expressions;
    using Microsoft.Azure.Workflows.Sdk.Expressions;
    using System.Runtime.Serialization;
    using Newtonsoft.Json;
    using Newtonsoft.Json.Linq;

    public class ComposerbytachytelicActions([ConnectionName] string connectionId)
    {
        [ConnectorOperation(Type = ConnectorType.ApiManagement, ConnectorName = "composerbytachytelic")]
        public IBodyWorkflowAction<ResizeImageResponse, ApiConnectionActionConfiguration> ResizeImage(Expression<Func<ResizeImageBodyInput>> body)
        {
            var __workflow_body = WorkflowExpression.Compile(body, nameof(body), required: true);
            return new DeferredBodyAction<ResizeImageResponse, ApiConnectionActionConfiguration>(() =>
            {
                var apiCallPath = "/image/resize";
                var apiCallHttpMethod = "post";
                var callPayload = new ApiConnectionActionInput(apiCallPath, apiCallHttpMethod, connectionId);
                callPayload.Body = ExpressionConverter.ConvertO(__workflow_body);
                return new ApiConnectionAction<ResizeImageResponse>(callPayload);
            });
        }

        [ConnectorOperation(Type = ConnectorType.ApiManagement, ConnectorName = "composerbytachytelic")]
        public IBodyWorkflowAction<CompressImageResponse, ApiConnectionActionConfiguration> CompressImage(Expression<Func<CompressImageBodyInput>> body)
        {
            var __workflow_body = WorkflowExpression.Compile(body, nameof(body), required: true);
            return new DeferredBodyAction<CompressImageResponse, ApiConnectionActionConfiguration>(() =>
            {
                var apiCallPath = "/image/compress";
                var apiCallHttpMethod = "post";
                var callPayload = new ApiConnectionActionInput(apiCallPath, apiCallHttpMethod, connectionId);
                callPayload.Body = ExpressionConverter.ConvertO(__workflow_body);
                return new ApiConnectionAction<CompressImageResponse>(callPayload);
            });
        }

        [ConnectorOperation(Type = ConnectorType.ApiManagement, ConnectorName = "composerbytachytelic")]
        public IBodyWorkflowAction<FlipImageResponse, ApiConnectionActionConfiguration> FlipImage(Expression<Func<FlipImageBodyInput>> body)
        {
            var __workflow_body = WorkflowExpression.Compile(body, nameof(body), required: true);
            return new DeferredBodyAction<FlipImageResponse, ApiConnectionActionConfiguration>(() =>
            {
                var apiCallPath = "/image/flip";
                var apiCallHttpMethod = "post";
                var callPayload = new ApiConnectionActionInput(apiCallPath, apiCallHttpMethod, connectionId);
                callPayload.Body = ExpressionConverter.ConvertO(__workflow_body);
                return new ApiConnectionAction<FlipImageResponse>(callPayload);
            });
        }

        [ConnectorOperation(Type = ConnectorType.ApiManagement, ConnectorName = "composerbytachytelic")]
        public IBodyWorkflowAction<RotateImageResponse, ApiConnectionActionConfiguration> RotateImage(Expression<Func<RotateImageBodyInput>> body)
        {
            var __workflow_body = WorkflowExpression.Compile(body, nameof(body), required: true);
            return new DeferredBodyAction<RotateImageResponse, ApiConnectionActionConfiguration>(() =>
            {
                var apiCallPath = "/image/rotate";
                var apiCallHttpMethod = "post";
                var callPayload = new ApiConnectionActionInput(apiCallPath, apiCallHttpMethod, connectionId);
                callPayload.Body = ExpressionConverter.ConvertO(__workflow_body);
                return new ApiConnectionAction<RotateImageResponse>(callPayload);
            });
        }
    }

    public class ComposerbytachytelicTriggers([ConnectionName] string connectionId)
    {
    }

    public class ResizeImageResponse
    {
        [JsonProperty("Image")]
        public string ResizedImage { get; set; }
    }

    public class ResizeImageBodyInput
    {
        public ResizeImageBodyInput(global::Microsoft.Azure.Workflows.Sdk.WorkflowBinaryContent imageContent, int width)
        {
            this.ImageContent = imageContent;
            this.Width = width;
        }

        [JsonProperty("Image", DefaultValueHandling = DefaultValueHandling.Include)]
        public global::Microsoft.Azure.Workflows.Sdk.WorkflowBinaryContent ImageContent { get; set; }

        [JsonProperty(DefaultValueHandling = DefaultValueHandling.Include)]
        public int Width { get; set; }
        public int? Height { get; set; }

        [JsonProperty(DefaultValueHandling = DefaultValueHandling.Include)]
        public BodyInputMaintainAspectRatioType? MaintainAspectRatio { get; set; } = global::Microsoft.Azure.Workflows.Sdk.Connectors.Composerbytachytelic.BodyInputMaintainAspectRatioType.Yes;
    }

    [Newtonsoft.Json.JsonConverter(typeof(Newtonsoft.Json.Converters.StringEnumConverter))]
    public enum BodyInputMaintainAspectRatioType
    {
        Yes,
        No
    }

    public class CompressImageResponse
    {
        [JsonProperty("Image")]
        public string CompressedImage { get; set; }
    }

    public class CompressImageBodyInput
    {
        public CompressImageBodyInput(global::Microsoft.Azure.Workflows.Sdk.WorkflowBinaryContent image)
        {
            this.Image = image;
        }

        [JsonProperty(DefaultValueHandling = DefaultValueHandling.Include)]
        public global::Microsoft.Azure.Workflows.Sdk.WorkflowBinaryContent Image { get; set; }

        [JsonProperty(DefaultValueHandling = DefaultValueHandling.Include)]
        public BodyInputFileTypeType? FileType { get; set; } = global::Microsoft.Azure.Workflows.Sdk.Connectors.Composerbytachytelic.BodyInputFileTypeType.Jpeg;

        [JsonProperty(DefaultValueHandling = DefaultValueHandling.Include)]
        public BodyInputQualityType? Quality { get; set; } = global::Microsoft.Azure.Workflows.Sdk.Connectors.Composerbytachytelic.BodyInputQualityType.Medium;
    }

    [Newtonsoft.Json.JsonConverter(typeof(Newtonsoft.Json.Converters.StringEnumConverter))]
    public enum BodyInputFileTypeType
    {
        [EnumMember(Value = "JPEG")]
        Jpeg,
        [EnumMember(Value = "PNG")]
        Png
    }

    [Newtonsoft.Json.JsonConverter(typeof(Newtonsoft.Json.Converters.StringEnumConverter))]
    public enum BodyInputQualityType
    {
        Low,
        Medium,
        High,
        Best
    }

    public class FlipImageResponse
    {
        [JsonProperty("Image")]
        public string FlippedImage { get; set; }
    }

    public class FlipImageBodyInput
    {
        public FlipImageBodyInput(global::Microsoft.Azure.Workflows.Sdk.WorkflowBinaryContent image)
        {
            this.Image = image;
        }

        [JsonProperty(DefaultValueHandling = DefaultValueHandling.Include)]
        public global::Microsoft.Azure.Workflows.Sdk.WorkflowBinaryContent Image { get; set; }

        [JsonProperty(DefaultValueHandling = DefaultValueHandling.Include)]
        public BodyInputDirectionType? Direction { get; set; } = global::Microsoft.Azure.Workflows.Sdk.Connectors.Composerbytachytelic.BodyInputDirectionType.Horizontal;
    }

    [Newtonsoft.Json.JsonConverter(typeof(Newtonsoft.Json.Converters.StringEnumConverter))]
    public enum BodyInputDirectionType
    {
        [EnumMember(Value = "horizontal")]
        Horizontal,
        [EnumMember(Value = "vertical")]
        Vertical
    }

    public class RotateImageResponse
    {
        [JsonProperty("Image")]
        public string RotatedImage { get; set; }
    }

    public class RotateImageBodyInput
    {
        public RotateImageBodyInput(global::Microsoft.Azure.Workflows.Sdk.WorkflowBinaryContent image, double angle)
        {
            this.Image = image;
            this.Angle = angle;
        }

        [JsonProperty(DefaultValueHandling = DefaultValueHandling.Include)]
        public global::Microsoft.Azure.Workflows.Sdk.WorkflowBinaryContent Image { get; set; }

        [JsonProperty(DefaultValueHandling = DefaultValueHandling.Include)]
        public double Angle { get; set; }
    }
}

namespace Microsoft.Azure.Workflows.Sdk
{
    using Microsoft.Azure.Workflows.Sdk.Connectors.Composerbytachytelic;

    public partial class WorkflowManagedActions
    {
        public ComposerbytachytelicActions Composerbytachytelic(string connectionId) => new ComposerbytachytelicActions(connectionId);
    }

    public partial class WorkflowManagedTriggers
    {
        public ComposerbytachytelicTriggers Composerbytachytelic(string connectionId) => new ComposerbytachytelicTriggers(connectionId);
    }
}