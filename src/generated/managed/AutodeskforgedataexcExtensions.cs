//------------------------------------------------------------
// Copyright (c) Microsoft Corporation.  All rights reserved.
//------------------------------------------------------------

namespace Microsoft.Azure.Workflows.Sdk.Connectors.Autodeskforgedataexc
{
    using System.Linq.Expressions;
    using Microsoft.Azure.Workflows.Sdk.Expressions;
    using System.Runtime.Serialization;
    using Newtonsoft.Json;
    using Newtonsoft.Json.Linq;

    public class AutodeskforgedataexcActions([ConnectionName] string connectionId)
    {
        [ConnectorOperation(Type = ConnectorType.ApiManagement, ConnectorName = "autodeskforgedataexc")]
        public IBodyWorkflowAction<ExchangeData, ApiConnectionActionConfiguration> GetExchanges(Expression<Func<RegionInput>> region, Expression<Func<string>> fileId)
        {
            var __workflow_region = WorkflowExpression.Compile(region, nameof(region), required: true);
            var __workflow_fileId = WorkflowExpression.Compile(fileId, nameof(fileId), required: true);
            return new DeferredBodyAction<ExchangeData, ApiConnectionActionConfiguration>(() =>
            {
                var apiCallPath = "/exchange/v1/exchanges";
                var apiCallHttpMethod = "get";
                var callPayload = new ApiConnectionActionInput(apiCallPath, apiCallHttpMethod, connectionId);
                callPayload.Queries["region"] = ExpressionConverter.Convert(__workflow_region);
                callPayload.Queries["fileId"] = ExpressionConverter.Convert(__workflow_fileId);
                return new ApiConnectionAction<ExchangeData>(callPayload);
            });
        }

        [ConnectorOperation(Type = ConnectorType.ApiManagement, ConnectorName = "autodeskforgedataexc")]
        public IBodyWorkflowAction<UrlExchangeData, ApiConnectionActionConfiguration> GetExchangesUsinglink(Expression<Func<string>> fileId)
        {
            var __workflow_fileId = WorkflowExpression.Compile(fileId, nameof(fileId), required: true);
            return new DeferredBodyAction<UrlExchangeData, ApiConnectionActionConfiguration>(() =>
            {
                var apiCallPath = "/exchange/fake/exchanges";
                var apiCallHttpMethod = "get";
                var callPayload = new ApiConnectionActionInput(apiCallPath, apiCallHttpMethod, connectionId);
                callPayload.Queries["fileId"] = ExpressionConverter.Convert(__workflow_fileId);
                return new ApiConnectionAction<UrlExchangeData>(callPayload);
            });
        }

        [ConnectorOperation(Type = ConnectorType.ApiManagement, ConnectorName = "autodeskforgedataexc")]
        public IBodyWorkflowAction<AecData, ApiConnectionActionConfiguration> GetAecDesigns(Expression<Func<RegionInput>> region, Expression<Func<string>> fileId)
        {
            var __workflow_region = WorkflowExpression.Compile(region, nameof(region), required: true);
            var __workflow_fileId = WorkflowExpression.Compile(fileId, nameof(fileId), required: true);
            return new DeferredBodyAction<AecData, ApiConnectionActionConfiguration>(() =>
            {
                var apiCallPath = "/design/v1/designs";
                var apiCallHttpMethod = "get";
                var callPayload = new ApiConnectionActionInput(apiCallPath, apiCallHttpMethod, connectionId);
                callPayload.Queries["region"] = ExpressionConverter.Convert(__workflow_region);
                callPayload.Queries["fileId"] = ExpressionConverter.Convert(__workflow_fileId);
                return new ApiConnectionAction<AecData>(callPayload);
            });
        }

        [ConnectorOperation(Type = ConnectorType.ApiManagement, ConnectorName = "autodeskforgedataexc")]
        public IBodyWorkflowAction<AecData, ApiConnectionActionConfiguration> GetAecDesignsUsinglink(Expression<Func<string>> fileId)
        {
            var __workflow_fileId = WorkflowExpression.Compile(fileId, nameof(fileId), required: true);
            return new DeferredBodyAction<AecData, ApiConnectionActionConfiguration>(() =>
            {
                var apiCallPath = "/design/v2/designs";
                var apiCallHttpMethod = "get";
                var callPayload = new ApiConnectionActionInput(apiCallPath, apiCallHttpMethod, connectionId);
                callPayload.Queries["fileId"] = ExpressionConverter.Convert(__workflow_fileId);
                return new ApiConnectionAction<AecData>(callPayload);
            });
        }

        [ConnectorOperation(Type = ConnectorType.ApiManagement, ConnectorName = "autodeskforgedataexc")]
        public IBodyWorkflowAction<GraphQLParametersResponse, ApiConnectionActionConfiguration> GetFilteredPropertiesCodeBehind(Expression<Func<RegionInput>> region, Expression<Func<string>> fileId, Expression<Func<GetlatestInput>> getlatest, Expression<Func<FilterByInput>> filterBy, Expression<Func<string>> filterValue = null, Expression<Func<string>> parameterfilterValue = null, Expression<Func<SelectedUnitTypeInput>> selectedUnitType = null, Expression<Func<string>> selectedUnit = null)
        {
            var __workflow_region = WorkflowExpression.Compile(region, nameof(region), required: true);
            var __workflow_fileId = WorkflowExpression.Compile(fileId, nameof(fileId), required: true);
            var __workflow_getlatest = WorkflowExpression.Compile(getlatest, nameof(getlatest), required: true);
            var __workflow_filterBy = WorkflowExpression.Compile(filterBy, nameof(filterBy), required: true);
            var __workflow_filterValue = WorkflowExpression.Compile(filterValue, nameof(filterValue), required: false);
            var __workflow_parameterfilterValue = WorkflowExpression.Compile(parameterfilterValue, nameof(parameterfilterValue), required: false);
            var __workflow_selectedUnitType = WorkflowExpression.Compile(selectedUnitType, nameof(selectedUnitType), required: false);
            var __workflow_selectedUnit = WorkflowExpression.Compile(selectedUnit, nameof(selectedUnit), required: false);
            return new DeferredBodyAction<GraphQLParametersResponse, ApiConnectionActionConfiguration>(() =>
            {
                var apiCallPath = "/fakeGraphQL/GetFilteredParameters";
                var apiCallHttpMethod = "get";
                var callPayload = new ApiConnectionActionInput(apiCallPath, apiCallHttpMethod, connectionId);
                callPayload.Queries["region"] = ExpressionConverter.Convert(__workflow_region);
                callPayload.Queries["fileId"] = ExpressionConverter.Convert(__workflow_fileId);
                callPayload.Queries["getlatest"] = ExpressionConverter.Convert(__workflow_getlatest);
                callPayload.Queries["filterBy"] = ExpressionConverter.Convert(__workflow_filterBy);
                if (__workflow_filterValue != null)
                    callPayload.Queries["filterValue"] = ExpressionConverter.Convert(__workflow_filterValue);
                if (__workflow_parameterfilterValue != null)
                    callPayload.Queries["ParameterfilterValue"] = ExpressionConverter.Convert(__workflow_parameterfilterValue);
                callPayload.Queries["selectedUnitType"] = Convert.ToString("imperial");
                if (__workflow_selectedUnitType != null)
                    callPayload.Queries["selectedUnitType"] = ExpressionConverter.Convert(__workflow_selectedUnitType);
                if (__workflow_selectedUnit != null)
                    callPayload.Queries["selectedUnit"] = ExpressionConverter.Convert(__workflow_selectedUnit);
                return new ApiConnectionAction<GraphQLParametersResponse>(callPayload);
            });
        }

        [ConnectorOperation(Type = ConnectorType.ApiManagement, ConnectorName = "autodeskforgedataexc")]
        public IBodyWorkflowAction<GraphQLParametersResponse, ApiConnectionActionConfiguration> GetFilteredPropertiesUsingLink(Expression<Func<string>> fileId, Expression<Func<FilterByInput>> filterBy, Expression<Func<string>> filterValue = null, Expression<Func<string>> parameterfilterValue = null, Expression<Func<SelectedUnitTypeInput>> selectedUnitType = null, Expression<Func<string>> selectedUnit = null)
        {
            var __workflow_fileId = WorkflowExpression.Compile(fileId, nameof(fileId), required: true);
            var __workflow_filterBy = WorkflowExpression.Compile(filterBy, nameof(filterBy), required: true);
            var __workflow_filterValue = WorkflowExpression.Compile(filterValue, nameof(filterValue), required: false);
            var __workflow_parameterfilterValue = WorkflowExpression.Compile(parameterfilterValue, nameof(parameterfilterValue), required: false);
            var __workflow_selectedUnitType = WorkflowExpression.Compile(selectedUnitType, nameof(selectedUnitType), required: false);
            var __workflow_selectedUnit = WorkflowExpression.Compile(selectedUnit, nameof(selectedUnit), required: false);
            return new DeferredBodyAction<GraphQLParametersResponse, ApiConnectionActionConfiguration>(() =>
            {
                var apiCallPath = "/fakeGraphQL/url/GetFilteredParameters";
                var apiCallHttpMethod = "get";
                var callPayload = new ApiConnectionActionInput(apiCallPath, apiCallHttpMethod, connectionId);
                callPayload.Queries["fileId"] = ExpressionConverter.Convert(__workflow_fileId);
                callPayload.Queries["filterBy"] = ExpressionConverter.Convert(__workflow_filterBy);
                if (__workflow_filterValue != null)
                    callPayload.Queries["filterValue"] = ExpressionConverter.Convert(__workflow_filterValue);
                if (__workflow_parameterfilterValue != null)
                    callPayload.Queries["ParameterfilterValue"] = ExpressionConverter.Convert(__workflow_parameterfilterValue);
                callPayload.Queries["selectedUnitType"] = Convert.ToString("imperial");
                if (__workflow_selectedUnitType != null)
                    callPayload.Queries["selectedUnitType"] = ExpressionConverter.Convert(__workflow_selectedUnitType);
                if (__workflow_selectedUnit != null)
                    callPayload.Queries["selectedUnit"] = ExpressionConverter.Convert(__workflow_selectedUnit);
                return new ApiConnectionAction<GraphQLParametersResponse>(callPayload);
            });
        }

        [ConnectorOperation(Type = ConnectorType.ApiManagement, ConnectorName = "autodeskforgedataexc")]
        public IBodyWorkflowAction<GraphQLParametersResponseAec, ApiConnectionActionConfiguration> GetFilteredPropertiesCodeBehindAec(Expression<Func<RegionInput>> region, Expression<Func<string>> fileId, Expression<Func<FilterByInput>> filterBy, Expression<Func<string>> filterValue = null, Expression<Func<string>> parameterfilterValue = null, Expression<Func<SelectedUnitTypeInput>> selectedUnitType = null, Expression<Func<string>> selectedUnit = null)
        {
            var __workflow_region = WorkflowExpression.Compile(region, nameof(region), required: true);
            var __workflow_fileId = WorkflowExpression.Compile(fileId, nameof(fileId), required: true);
            var __workflow_filterBy = WorkflowExpression.Compile(filterBy, nameof(filterBy), required: true);
            var __workflow_filterValue = WorkflowExpression.Compile(filterValue, nameof(filterValue), required: false);
            var __workflow_parameterfilterValue = WorkflowExpression.Compile(parameterfilterValue, nameof(parameterfilterValue), required: false);
            var __workflow_selectedUnitType = WorkflowExpression.Compile(selectedUnitType, nameof(selectedUnitType), required: false);
            var __workflow_selectedUnit = WorkflowExpression.Compile(selectedUnit, nameof(selectedUnit), required: false);
            return new DeferredBodyAction<GraphQLParametersResponseAec, ApiConnectionActionConfiguration>(() =>
            {
                var apiCallPath = "/fakeGraphQL/GetFilteredParametersAEC";
                var apiCallHttpMethod = "get";
                var callPayload = new ApiConnectionActionInput(apiCallPath, apiCallHttpMethod, connectionId);
                callPayload.Queries["region"] = ExpressionConverter.Convert(__workflow_region);
                callPayload.Queries["fileId"] = ExpressionConverter.Convert(__workflow_fileId);
                callPayload.Queries["filterBy"] = ExpressionConverter.Convert(__workflow_filterBy);
                if (__workflow_filterValue != null)
                    callPayload.Queries["filterValue"] = ExpressionConverter.Convert(__workflow_filterValue);
                if (__workflow_parameterfilterValue != null)
                    callPayload.Queries["ParameterfilterValue"] = ExpressionConverter.Convert(__workflow_parameterfilterValue);
                callPayload.Queries["selectedUnitType"] = Convert.ToString("imperial");
                if (__workflow_selectedUnitType != null)
                    callPayload.Queries["selectedUnitType"] = ExpressionConverter.Convert(__workflow_selectedUnitType);
                if (__workflow_selectedUnit != null)
                    callPayload.Queries["selectedUnit"] = ExpressionConverter.Convert(__workflow_selectedUnit);
                return new ApiConnectionAction<GraphQLParametersResponseAec>(callPayload);
            });
        }

        [ConnectorOperation(Type = ConnectorType.ApiManagement, ConnectorName = "autodeskforgedataexc")]
        public IBodyWorkflowAction<GraphQLParametersResponseAec, ApiConnectionActionConfiguration> GetFilteredPropertiesAecUsingLink(Expression<Func<string>> fileId, Expression<Func<FilterByInput>> filterBy, Expression<Func<string>> filterValue = null, Expression<Func<string>> parameterfilterValue = null, Expression<Func<SelectedUnitTypeInput>> selectedUnitType = null, Expression<Func<string>> selectedUnit = null)
        {
            var __workflow_fileId = WorkflowExpression.Compile(fileId, nameof(fileId), required: true);
            var __workflow_filterBy = WorkflowExpression.Compile(filterBy, nameof(filterBy), required: true);
            var __workflow_filterValue = WorkflowExpression.Compile(filterValue, nameof(filterValue), required: false);
            var __workflow_parameterfilterValue = WorkflowExpression.Compile(parameterfilterValue, nameof(parameterfilterValue), required: false);
            var __workflow_selectedUnitType = WorkflowExpression.Compile(selectedUnitType, nameof(selectedUnitType), required: false);
            var __workflow_selectedUnit = WorkflowExpression.Compile(selectedUnit, nameof(selectedUnit), required: false);
            return new DeferredBodyAction<GraphQLParametersResponseAec, ApiConnectionActionConfiguration>(() =>
            {
                var apiCallPath = "/fakeGraphQL/URL/GetFilteredParametersAEC";
                var apiCallHttpMethod = "get";
                var callPayload = new ApiConnectionActionInput(apiCallPath, apiCallHttpMethod, connectionId);
                callPayload.Queries["fileId"] = ExpressionConverter.Convert(__workflow_fileId);
                callPayload.Queries["filterBy"] = ExpressionConverter.Convert(__workflow_filterBy);
                if (__workflow_filterValue != null)
                    callPayload.Queries["filterValue"] = ExpressionConverter.Convert(__workflow_filterValue);
                if (__workflow_parameterfilterValue != null)
                    callPayload.Queries["ParameterfilterValue"] = ExpressionConverter.Convert(__workflow_parameterfilterValue);
                callPayload.Queries["selectedUnitType"] = Convert.ToString("imperial");
                if (__workflow_selectedUnitType != null)
                    callPayload.Queries["selectedUnitType"] = ExpressionConverter.Convert(__workflow_selectedUnitType);
                if (__workflow_selectedUnit != null)
                    callPayload.Queries["selectedUnit"] = ExpressionConverter.Convert(__workflow_selectedUnit);
                return new ApiConnectionAction<GraphQLParametersResponseAec>(callPayload);
            });
        }

        [ConnectorOperation(Type = ConnectorType.ApiManagement, ConnectorName = "autodeskforgedataexc")]
        public IBodyWorkflowAction<PropertyDefinitionsResponse, ApiConnectionActionConfiguration> GetAECpropertyDefinitionsUsingLink(Expression<Func<string>> fileId)
        {
            var __workflow_fileId = WorkflowExpression.Compile(fileId, nameof(fileId), required: true);
            return new DeferredBodyAction<PropertyDefinitionsResponse, ApiConnectionActionConfiguration>(() =>
            {
                var apiCallPath = "/fakeGraphQL/url/GetAECProperties";
                var apiCallHttpMethod = "get";
                var callPayload = new ApiConnectionActionInput(apiCallPath, apiCallHttpMethod, connectionId);
                callPayload.Queries["fileId"] = ExpressionConverter.Convert(__workflow_fileId);
                return new ApiConnectionAction<PropertyDefinitionsResponse>(callPayload);
            });
        }

        [ConnectorOperation(Type = ConnectorType.ApiManagement, ConnectorName = "autodeskforgedataexc")]
        public IBodyWorkflowAction<PropertyDefinitionsResponse, ApiConnectionActionConfiguration> GetDXpropertyDefinitionsUsingLink(Expression<Func<string>> fileId)
        {
            var __workflow_fileId = WorkflowExpression.Compile(fileId, nameof(fileId), required: true);
            return new DeferredBodyAction<PropertyDefinitionsResponse, ApiConnectionActionConfiguration>(() =>
            {
                var apiCallPath = "/fakeGraphQL/url/GetDXProperties";
                var apiCallHttpMethod = "get";
                var callPayload = new ApiConnectionActionInput(apiCallPath, apiCallHttpMethod, connectionId);
                callPayload.Queries["fileId"] = ExpressionConverter.Convert(__workflow_fileId);
                return new ApiConnectionAction<PropertyDefinitionsResponse>(callPayload);
            });
        }
    }

    public class AutodeskforgedataexcTriggers([ConnectionName] string connectionId)
    {
        [ConnectorOperation(Type = ConnectorType.ApiManagement, ConnectorName = "autodeskforgedataexc")]
        public IWorkflowTrigger<ApiConnectionPollingTriggerConfiguration> RegisterWebhookExchangeModified(Expression<Func<RegionInput>> region, Expression<Func<string>> hubId, Expression<Func<string>> projectId, Expression<Func<string>> folderId)
        {
            var __workflow_region = WorkflowExpression.Compile(region, nameof(region), required: true);
            var __workflow_hubId = WorkflowExpression.Compile(hubId, nameof(hubId), required: true);
            var __workflow_projectId = WorkflowExpression.Compile(projectId, nameof(projectId), required: true);
            var __workflow_folderId = WorkflowExpression.Compile(folderId, nameof(folderId), required: true);
            return new DeferredWorkflowTrigger<ApiConnectionPollingTriggerConfiguration>(() =>
            {
                var apiCallPath = "/connector/webhook";
                var apiCallHttpMethod = "post";
                var callPayload = new ApiConnectionActionInput(apiCallPath, apiCallHttpMethod, connectionId);
                callPayload.Queries["region"] = ExpressionConverter.Convert(__workflow_region);
                callPayload.Queries["hubId"] = ExpressionConverter.Convert(__workflow_hubId);
                callPayload.Queries["projectId"] = ExpressionConverter.Convert(__workflow_projectId);
                callPayload.Queries["folderId"] = ExpressionConverter.Convert(__workflow_folderId);
                callPayload.Body = new BodyInput().ToJToken();
                return new ApiConnectionPollingTrigger(callPayload);
            });
        }

        [ConnectorOperation(Type = ConnectorType.ApiManagement, ConnectorName = "autodeskforgedataexc")]
        public IWorkflowTrigger<ApiConnectionPollingTriggerConfiguration> RegisterWebhookExchangeAdded(Expression<Func<RegionInput>> region, Expression<Func<string>> hubId, Expression<Func<string>> projectId, Expression<Func<string>> folderId)
        {
            var __workflow_region = WorkflowExpression.Compile(region, nameof(region), required: true);
            var __workflow_hubId = WorkflowExpression.Compile(hubId, nameof(hubId), required: true);
            var __workflow_projectId = WorkflowExpression.Compile(projectId, nameof(projectId), required: true);
            var __workflow_folderId = WorkflowExpression.Compile(folderId, nameof(folderId), required: true);
            return new DeferredWorkflowTrigger<ApiConnectionPollingTriggerConfiguration>(() =>
            {
                var apiCallPath = "/connector/webhookModified";
                var apiCallHttpMethod = "post";
                var callPayload = new ApiConnectionActionInput(apiCallPath, apiCallHttpMethod, connectionId);
                callPayload.Queries["region"] = ExpressionConverter.Convert(__workflow_region);
                callPayload.Queries["hubId"] = ExpressionConverter.Convert(__workflow_hubId);
                callPayload.Queries["projectId"] = ExpressionConverter.Convert(__workflow_projectId);
                callPayload.Queries["folderId"] = ExpressionConverter.Convert(__workflow_folderId);
                callPayload.Body = new BodyInput().ToJToken();
                return new ApiConnectionPollingTrigger(callPayload);
            });
        }

        [ConnectorOperation(Type = ConnectorType.ApiManagement, ConnectorName = "autodeskforgedataexc")]
        public IWorkflowTrigger<ApiConnectionPollingTriggerConfiguration> RegisterWebhookExchangeModifiedUrl(Expression<Func<string>> fileId)
        {
            var __workflow_fileId = WorkflowExpression.Compile(fileId, nameof(fileId), required: true);
            return new DeferredWorkflowTrigger<ApiConnectionPollingTriggerConfiguration>(() =>
            {
                var apiCallPath = "/connector/webhookModifiedByUrl";
                var apiCallHttpMethod = "post";
                var callPayload = new ApiConnectionActionInput(apiCallPath, apiCallHttpMethod, connectionId);
                callPayload.Queries["fileId"] = ExpressionConverter.Convert(__workflow_fileId);
                callPayload.Body = new BodyInput().ToJToken();
                return new ApiConnectionPollingTrigger(callPayload);
            });
        }
    }

    public class ExchangeData
    {
        [JsonProperty("hubName")]
        public string HubName { get; set; }

        [JsonProperty("projectName")]
        public string ProjectName { get; set; }

        [JsonProperty("folderName")]
        public string FolderName { get; set; }

        [JsonProperty("id")]
        public string Id { get; set; }

        [JsonProperty("version")]
        public string Version { get; set; }

        [JsonProperty("exchangeFileName")]
        public string ExchangeFileName { get; set; }

        [JsonProperty("exchangeFileUrn")]
        public string ExchangeFileUrn { get; set; }

        [JsonProperty("exchangeFileVersionUrn")]
        public string ExchangeFileVersionUrn { get; set; }

        [JsonProperty("createdBy")]
        public string CreatedBy { get; set; }

        [JsonProperty("created")]
        public string Created { get; set; }

        [JsonProperty("lastModifiedBy")]
        public string LastModifiedBy { get; set; }

        [JsonProperty("lastModified")]
        public string LastModified { get; set; }
    }

    [Newtonsoft.Json.JsonConverter(typeof(Newtonsoft.Json.Converters.StringEnumConverter))]
    public enum RegionInput
    {
        US,
        [EnumMember(Value = "EMEA")]
        Emea,
        [EnumMember(Value = "AUS")]
        Aus
    }

    public class UrlExchangeData
    {
        [JsonProperty("id")]
        public string Id { get; set; }

        [JsonProperty("version")]
        public string Version { get; set; }

        [JsonProperty("exchangeFileName")]
        public string ExchangeFileName { get; set; }

        [JsonProperty("exchangeFileUrn")]
        public string ExchangeFileUrn { get; set; }

        [JsonProperty("exchangeFileVersionUrn")]
        public string ExchangeFileVersionUrn { get; set; }

        [JsonProperty("createdBy")]
        public string CreatedBy { get; set; }

        [JsonProperty("created")]
        public string Created { get; set; }

        [JsonProperty("lastModifiedBy")]
        public string LastModifiedBy { get; set; }

        [JsonProperty("lastModified")]
        public string LastModified { get; set; }
    }

    public class AecData
    {
        [JsonProperty("hubName")]
        public string HubName { get; set; }

        [JsonProperty("projectName")]
        public string ProjectName { get; set; }

        [JsonProperty("folderName")]
        public string FolderName { get; set; }

        [JsonProperty("id")]
        public string Id { get; set; }

        [JsonProperty("version")]
        public string Version { get; set; }

        [JsonProperty("aecdmFileName")]
        public string AecdmFileName { get; set; }

        [JsonProperty("aecdmFileUrn")]
        public string AecdmFileUrn { get; set; }

        [JsonProperty("aecdmFileVersionUrn")]
        public string AecdmFileVersionUrn { get; set; }

        [JsonProperty("createdBy")]
        public string CreatedBy { get; set; }

        [JsonProperty("created")]
        public string Created { get; set; }

        [JsonProperty("lastModifiedBy")]
        public string LastModifiedBy { get; set; }

        [JsonProperty("lastModified")]
        public string LastModified { get; set; }
    }

    public class GraphQLParametersResponse
    {
        [JsonProperty("value")]
        public JToken[] Value { get; set; }

        [JsonProperty("cursor")]
        public string Cursor { get; set; }

        [JsonProperty("nextLink")]
        public string NextLink { get; set; }
    }

    [Newtonsoft.Json.JsonConverter(typeof(Newtonsoft.Json.Converters.StringEnumConverter))]
    public enum GetlatestInput
    {
        [EnumMember(Value = "all")]
        AllProperties,
        [EnumMember(Value = "latest")]
        LatestProperties
    }

    [Newtonsoft.Json.JsonConverter(typeof(Newtonsoft.Json.Converters.StringEnumConverter))]
    public enum FilterByInput
    {
        [EnumMember(Value = "category")]
        Category,
        [EnumMember(Value = "family")]
        Family,
        [EnumMember(Value = "type")]
        Type,
        [EnumMember(Value = "NA")]
        NoFilter
    }

    [Newtonsoft.Json.JsonConverter(typeof(Newtonsoft.Json.Converters.StringEnumConverter))]
    public enum SelectedUnitTypeInput
    {
        [EnumMember(Value = "imperial")]
        Imperial,
        [EnumMember(Value = "metric")]
        Metric
    }

    public class GraphQLParametersResponseAec
    {
        [JsonProperty("value")]
        public JToken[] Value { get; set; }

        [JsonProperty("cursor")]
        public string Cursor { get; set; }

        [JsonProperty("nextLink")]
        public string NextLink { get; set; }
    }

    public class PropertyDefinitionsResponse
    {
        [JsonProperty("value")]
        public JToken Value { get; set; }
    }

    public class BodyInput
    {
        [JsonProperty("callbackUrl", DefaultValueHandling = DefaultValueHandling.Include)]
        internal string CallbackUrl { get; set; } = "#{listCallbackUrl()}";
    }
}

namespace Microsoft.Azure.Workflows.Sdk
{
    using Microsoft.Azure.Workflows.Sdk.Connectors.Autodeskforgedataexc;

    public partial class WorkflowManagedActions
    {
        public AutodeskforgedataexcActions Autodeskforgedataexc(string connectionId) => new AutodeskforgedataexcActions(connectionId);
    }

    public partial class WorkflowManagedTriggers
    {
        public AutodeskforgedataexcTriggers Autodeskforgedataexc(string connectionId) => new AutodeskforgedataexcTriggers(connectionId);
    }
}