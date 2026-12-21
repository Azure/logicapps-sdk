//------------------------------------------------------------
// Copyright (c) Microsoft Corporation.  All rights reserved.
//------------------------------------------------------------

namespace Microsoft.Azure.Workflows.Sdk.Connectors.Amazons3
{
    using System.Linq.Expressions;
    using Microsoft.Azure.Workflows.Sdk.Expressions;
    using System.Runtime.Serialization;
    using Newtonsoft.Json;
    using Newtonsoft.Json.Linq;

    public class Amazons3Actions([ConnectionName] string connectionId)
    {
        [ConnectorOperation(Type = ConnectorType.ApiManagement, ConnectorName = "amazons3")]
        public IBodyWorkflowAction<S3RegionCollection, ApiConnectionActionConfiguration> ListRegions()
        {
            return new DeferredBodyAction<S3RegionCollection, ApiConnectionActionConfiguration>(() =>
            {
                var apiCallPath = "/regions";
                var apiCallHttpMethod = "get";
                var callPayload = new ApiConnectionActionInput(apiCallPath, apiCallHttpMethod, connectionId);
                return new ApiConnectionAction<S3RegionCollection>(callPayload);
            });
        }

        [ConnectorOperation(Type = ConnectorType.ApiManagement, ConnectorName = "amazons3")]
        public IBodyWorkflowAction<S3BucketCollection, ApiConnectionActionConfiguration> ListBuckets()
        {
            return new DeferredBodyAction<S3BucketCollection, ApiConnectionActionConfiguration>(() =>
            {
                var apiCallPath = "/buckets";
                var apiCallHttpMethod = "get";
                var callPayload = new ApiConnectionActionInput(apiCallPath, apiCallHttpMethod, connectionId);
                return new ApiConnectionAction<S3BucketCollection>(callPayload);
            });
        }

        [ConnectorOperation(Type = ConnectorType.ApiManagement, ConnectorName = "amazons3")]
        public IBodyWorkflowAction<S3ObjectCollection, ApiConnectionActionConfiguration> ListObjects(Expression<Func<string>> bucketName, Expression<Func<string>> bucketRegion = null, Expression<Func<int>> maxObjectCount = null, Expression<Func<string>> continuationToken = null)
        {
            var __workflow_bucketName = WorkflowExpression.Compile(bucketName, nameof(bucketName), required: true);
            var __workflow_bucketRegion = WorkflowExpression.Compile(bucketRegion, nameof(bucketRegion), required: false);
            var __workflow_maxObjectCount = WorkflowExpression.Compile(maxObjectCount, nameof(maxObjectCount), required: false);
            var __workflow_continuationToken = WorkflowExpression.Compile(continuationToken, nameof(continuationToken), required: false);
            return new DeferredBodyAction<S3ObjectCollection, ApiConnectionActionConfiguration>(() =>
            {
                var apiCallPath = "/buckets/objects";
                var apiCallHttpMethod = "get";
                var callPayload = new ApiConnectionActionInput(apiCallPath, apiCallHttpMethod, connectionId);
                callPayload.Queries["bucketName"] = ExpressionConverter.Convert(__workflow_bucketName);
                if (__workflow_bucketRegion != null)
                    callPayload.Queries["bucketRegion"] = ExpressionConverter.Convert(__workflow_bucketRegion);
                callPayload.Queries["maxObjectCount"] = Convert.ToString(100);
                if (__workflow_maxObjectCount != null)
                    callPayload.Queries["maxObjectCount"] = ExpressionConverter.Convert(__workflow_maxObjectCount);
                if (__workflow_continuationToken != null)
                    callPayload.Queries["continuationToken"] = ExpressionConverter.Convert(__workflow_continuationToken);
                return new ApiConnectionAction<S3ObjectCollection>(callPayload);
            });
        }

        [ConnectorOperation(Type = ConnectorType.ApiManagement, ConnectorName = "amazons3")]
        public IBodyWorkflowAction<S3ObjectDeepMetadata, ApiConnectionActionConfiguration> GetObjectMetadata(Expression<Func<string>> bucketName, Expression<Func<string>> objectKey, Expression<Func<string>> bucketRegion = null)
        {
            var __workflow_bucketName = WorkflowExpression.Compile(bucketName, nameof(bucketName), required: true);
            var __workflow_objectKey = WorkflowExpression.Compile(objectKey, nameof(objectKey), required: true);
            var __workflow_bucketRegion = WorkflowExpression.Compile(bucketRegion, nameof(bucketRegion), required: false);
            return new DeferredBodyAction<S3ObjectDeepMetadata, ApiConnectionActionConfiguration>(() =>
            {
                var apiCallPath = "/buckets/objects/metadata";
                var apiCallHttpMethod = "get";
                var callPayload = new ApiConnectionActionInput(apiCallPath, apiCallHttpMethod, connectionId);
                callPayload.Queries["bucketName"] = ExpressionConverter.Convert(__workflow_bucketName);
                callPayload.Queries["objectKey"] = ExpressionConverter.Convert(__workflow_objectKey);
                if (__workflow_bucketRegion != null)
                    callPayload.Queries["bucketRegion"] = ExpressionConverter.Convert(__workflow_bucketRegion);
                return new ApiConnectionAction<S3ObjectDeepMetadata>(callPayload);
            });
        }

        [ConnectorOperation(Type = ConnectorType.ApiManagement, ConnectorName = "amazons3")]
        public IBodyWorkflowAction<string, ApiConnectionActionConfiguration> GetObjectContent(Expression<Func<string>> bucketName, Expression<Func<string>> objectKey, Expression<Func<string>> bucketRegion = null)
        {
            var __workflow_bucketName = WorkflowExpression.Compile(bucketName, nameof(bucketName), required: true);
            var __workflow_objectKey = WorkflowExpression.Compile(objectKey, nameof(objectKey), required: true);
            var __workflow_bucketRegion = WorkflowExpression.Compile(bucketRegion, nameof(bucketRegion), required: false);
            return new DeferredBodyAction<string, ApiConnectionActionConfiguration>(() =>
            {
                var apiCallPath = "/buckets/objects/content";
                var apiCallHttpMethod = "get";
                var callPayload = new ApiConnectionActionInput(apiCallPath, apiCallHttpMethod, connectionId);
                callPayload.Queries["bucketName"] = ExpressionConverter.Convert(__workflow_bucketName);
                callPayload.Queries["objectKey"] = ExpressionConverter.Convert(__workflow_objectKey);
                if (__workflow_bucketRegion != null)
                    callPayload.Queries["bucketRegion"] = ExpressionConverter.Convert(__workflow_bucketRegion);
                return new ApiConnectionAction<string>(callPayload);
            });
        }
    }

    public class Amazons3Triggers([ConnectionName] string connectionId)
    {
        [ConnectorOperation(Type = ConnectorType.ApiManagement, ConnectorName = "amazons3")]
        public IBodyWorkflowTrigger<S3ObjectDeepMetadata, ApiConnectionPollingTriggerConfiguration> OnObjectUpdate(Expression<Func<string>> bucketName, Expression<Func<string>> objectKey, Expression<Func<string>> bucketRegion = null)
        {
            var __workflow_bucketName = WorkflowExpression.Compile(bucketName, nameof(bucketName), required: true);
            var __workflow_objectKey = WorkflowExpression.Compile(objectKey, nameof(objectKey), required: true);
            var __workflow_bucketRegion = WorkflowExpression.Compile(bucketRegion, nameof(bucketRegion), required: false);
            return new DeferredBodyTrigger<S3ObjectDeepMetadata, ApiConnectionPollingTriggerConfiguration>(() =>
            {
                var apiCallPath = "/buckets/objects/onupdate";
                var apiCallHttpMethod = "get";
                var callPayload = new ApiConnectionActionInput(apiCallPath, apiCallHttpMethod, connectionId);
                callPayload.Queries["bucketName"] = ExpressionConverter.Convert(__workflow_bucketName);
                callPayload.Queries["objectKey"] = ExpressionConverter.Convert(__workflow_objectKey);
                if (__workflow_bucketRegion != null)
                    callPayload.Queries["bucketRegion"] = ExpressionConverter.Convert(__workflow_bucketRegion);
                return new ApiConnectionPollingTrigger<S3ObjectDeepMetadata>(callPayload);
            });
        }
    }

    public class S3RegionCollection
    {
        [JsonProperty("value")]
        public S3Region[] Value { get; set; }
    }

    public class S3Region
    {
        [JsonProperty("name")]
        public string Name { get; set; }
    }

    public class S3BucketCollection
    {
        [JsonProperty("value")]
        public S3Bucket[] Value { get; set; }
    }

    public class S3Bucket
    {
        [JsonProperty("name")]
        public string Name { get; set; }
    }

    public class S3ObjectCollection
    {
        [JsonProperty("value")]
        public S3ObjectMetadata[] Value { get; set; }

        [JsonProperty("continuationToken")]
        public string ContinuationToken { get; set; }
    }

    public class S3ObjectMetadata
    {
        [JsonProperty("key")]
        public string Key { get; set; }

        [JsonProperty("eTag")]
        public string ETag { get; set; }

        [JsonProperty("size")]
        public int Size { get; set; }

        [JsonProperty("lastChangedTime")]
        public string LastChangedTime { get; set; }
    }

    public class S3ObjectDeepMetadata
    {
        [JsonProperty("bucket")]
        public string Bucket { get; set; }

        [JsonProperty("versionId")]
        public string VersionId { get; set; }

        [JsonProperty("contentType")]
        public string ContentType { get; set; }

        [JsonProperty("key")]
        public string Key { get; set; }

        [JsonProperty("eTag")]
        public string ETag { get; set; }

        [JsonProperty("size")]
        public int Size { get; set; }

        [JsonProperty("lastChangedTime")]
        public string LastChangedTime { get; set; }
    }
}

namespace Microsoft.Azure.Workflows.Sdk
{
    using Microsoft.Azure.Workflows.Sdk.Connectors.Amazons3;

    public partial class WorkflowManagedActions
    {
        public Amazons3Actions Amazons3(string connectionId) => new Amazons3Actions(connectionId);
    }

    public partial class WorkflowManagedTriggers
    {
        public Amazons3Triggers Amazons3(string connectionId) => new Amazons3Triggers(connectionId);
    }
}