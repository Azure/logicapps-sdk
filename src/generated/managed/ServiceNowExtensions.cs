//------------------------------------------------------------
// Copyright (c) Microsoft Corporation.  All rights reserved.
//------------------------------------------------------------

namespace Microsoft.Azure.Workflows.Sdk.Connectors.ServiceNow
{
    using System.Linq.Expressions;
    using Microsoft.Azure.Workflows.Sdk.Expressions;
    using System.Runtime.Serialization;
    using Newtonsoft.Json;
    using Newtonsoft.Json.Linq;

    public class ServiceNowActions([ConnectionName] string connectionId)
    {
        [ConnectorOperation(Type = ConnectorType.ApiManagement, ConnectorName = "service-now")]
        public IBodyWorkflowAction<JToken, ApiConnectionActionConfiguration> GetAttachmentMetdata(Expression<Func<string>> sysparmLimit = null, Expression<Func<string>> sysparmOffset = null, Expression<Func<string>> sysparmQuery = null)
        {
            var __workflow_sysparmLimit = WorkflowExpression.Compile(sysparmLimit, nameof(sysparmLimit), required: false);
            var __workflow_sysparmOffset = WorkflowExpression.Compile(sysparmOffset, nameof(sysparmOffset), required: false);
            var __workflow_sysparmQuery = WorkflowExpression.Compile(sysparmQuery, nameof(sysparmQuery), required: false);
            return new DeferredBodyAction<JToken, ApiConnectionActionConfiguration>(() =>
            {
                var apiCallPath = "/api/now/v1/attachment";
                var apiCallHttpMethod = "get";
                var callPayload = new ApiConnectionActionInput(apiCallPath, apiCallHttpMethod, connectionId);
                callPayload.Queries["sysparm_limit"] = Convert.ToString("1000");
                if (__workflow_sysparmLimit != null)
                    callPayload.Queries["sysparm_limit"] = ExpressionConverter.Convert(__workflow_sysparmLimit);
                callPayload.Queries["sysparm_offset"] = Convert.ToString("0");
                if (__workflow_sysparmOffset != null)
                    callPayload.Queries["sysparm_offset"] = ExpressionConverter.Convert(__workflow_sysparmOffset);
                if (__workflow_sysparmQuery != null)
                    callPayload.Queries["sysparm_query"] = ExpressionConverter.Convert(__workflow_sysparmQuery);
                return new ApiConnectionAction<JToken>(callPayload);
            });
        }

        [ConnectorOperation(Type = ConnectorType.ApiManagement, ConnectorName = "service-now")]
        public IBodyWorkflowAction<UploadAttachmentResponse, ApiConnectionActionConfiguration> UploadAttachmentFile(Expression<Func<string>> tableName, Expression<Func<string>> tableSysId, Expression<Func<string>> fileName, Expression<Func<string>> @file)
        {
            var __workflow_tableName = WorkflowExpression.Compile(tableName, nameof(tableName), required: true);
            var __workflow_tableSysId = WorkflowExpression.Compile(tableSysId, nameof(tableSysId), required: true);
            var __workflow_fileName = WorkflowExpression.Compile(fileName, nameof(fileName), required: true);
            var __workflow_file = WorkflowExpression.Compile(@file, nameof(@file), required: true);
            return new DeferredBodyAction<UploadAttachmentResponse, ApiConnectionActionConfiguration>(() =>
            {
                var apiCallPath = "/api/now/v1/attachment/file";
                var apiCallHttpMethod = "post";
                var callPayload = new ApiConnectionActionInput(apiCallPath, apiCallHttpMethod, connectionId);
                callPayload.Queries["table_name"] = ExpressionConverter.Convert(__workflow_tableName);
                callPayload.Queries["table_sys_id"] = ExpressionConverter.Convert(__workflow_tableSysId);
                callPayload.Queries["file_name"] = ExpressionConverter.Convert(__workflow_fileName);
                callPayload.Body = ExpressionConverter.ConvertO(__workflow_file);
                return new ApiConnectionAction<UploadAttachmentResponse>(callPayload);
            });
        }

        [ConnectorOperation(Type = ConnectorType.ApiManagement, ConnectorName = "service-now")]
        public IBodyWorkflowAction<JToken, ApiConnectionActionConfiguration> RetrieveAttachmentMetadata(Expression<Func<string>> sysId)
        {
            var __workflow_sysId = WorkflowExpression.Compile(sysId, nameof(sysId), required: true);
            return new DeferredBodyAction<JToken, ApiConnectionActionConfiguration>(() =>
            {
                var apiCallPath = ExpressionConverter.Convert(WorkflowExpression.GeneratedPath("/api/now/v1/attachment/{0}", __workflow_sysId.WithUrlEncoding(1)));
                var apiCallHttpMethod = "get";
                var callPayload = new ApiConnectionActionInput(apiCallPath, apiCallHttpMethod, connectionId);
                return new ApiConnectionAction<JToken>(callPayload);
            });
        }

        [ConnectorOperation(Type = ConnectorType.ApiManagement, ConnectorName = "service-now")]
        public IWorkflowAction<ApiConnectionActionConfiguration> DeleteAttachment(Expression<Func<string>> sysId)
        {
            var __workflow_sysId = WorkflowExpression.Compile(sysId, nameof(sysId), required: true);
            return new DeferredWorkflowAction<ApiConnectionActionConfiguration>(() =>
            {
                var apiCallPath = ExpressionConverter.Convert(WorkflowExpression.GeneratedPath("/api/now/v1/attachment/{0}", __workflow_sysId.WithUrlEncoding(1)));
                var apiCallHttpMethod = "delete";
                var callPayload = new ApiConnectionActionInput(apiCallPath, apiCallHttpMethod, connectionId);
                return new ApiConnectionAction(callPayload);
            });
        }

        [ConnectorOperation(Type = ConnectorType.ApiManagement, ConnectorName = "service-now")]
        public IBodyWorkflowAction<string, ApiConnectionActionConfiguration> RetrieveAttachmentContent(Expression<Func<string>> sysId)
        {
            var __workflow_sysId = WorkflowExpression.Compile(sysId, nameof(sysId), required: true);
            return new DeferredBodyAction<string, ApiConnectionActionConfiguration>(() =>
            {
                var apiCallPath = ExpressionConverter.Convert(WorkflowExpression.GeneratedPath("/api/now/v1/attachment/{0}/file", __workflow_sysId.WithUrlEncoding(1)));
                var apiCallHttpMethod = "get";
                var callPayload = new ApiConnectionActionInput(apiCallPath, apiCallHttpMethod, connectionId);
                return new ApiConnectionAction<string>(callPayload);
            });
        }

        [ConnectorOperation(Type = ConnectorType.ApiManagement, ConnectorName = "service-now")]
        public IBodyWorkflowAction<GetRecordsResponse, ApiConnectionActionConfiguration> GetRecords(Expression<Func<string>> tableType, Expression<Func<bool>> sysparmDisplayValue = null, Expression<Func<bool>> sysparmExcludeReferenceLink = null, Expression<Func<string>> sysparmQuery = null, Expression<Func<int>> sysparmLimit = null, Expression<Func<int>> sysparmOffset = null, Expression<Func<string>> sysparmFields = null)
        {
            var __workflow_tableType = WorkflowExpression.Compile(tableType, nameof(tableType), required: true);
            var __workflow_sysparmDisplayValue = WorkflowExpression.Compile(sysparmDisplayValue, nameof(sysparmDisplayValue), required: false);
            var __workflow_sysparmExcludeReferenceLink = WorkflowExpression.Compile(sysparmExcludeReferenceLink, nameof(sysparmExcludeReferenceLink), required: false);
            var __workflow_sysparmQuery = WorkflowExpression.Compile(sysparmQuery, nameof(sysparmQuery), required: false);
            var __workflow_sysparmLimit = WorkflowExpression.Compile(sysparmLimit, nameof(sysparmLimit), required: false);
            var __workflow_sysparmOffset = WorkflowExpression.Compile(sysparmOffset, nameof(sysparmOffset), required: false);
            var __workflow_sysparmFields = WorkflowExpression.Compile(sysparmFields, nameof(sysparmFields), required: false);
            return new DeferredBodyAction<GetRecordsResponse, ApiConnectionActionConfiguration>(() =>
            {
                var apiCallPath = ExpressionConverter.Convert(WorkflowExpression.GeneratedPath("/api/now/v2/table/{0}", __workflow_tableType.WithUrlEncoding(1)));
                var apiCallHttpMethod = "get";
                var callPayload = new ApiConnectionActionInput(apiCallPath, apiCallHttpMethod, connectionId);
                callPayload.Queries["sysparm_display_value"] = Convert.ToString(false);
                if (__workflow_sysparmDisplayValue != null)
                    callPayload.Queries["sysparm_display_value"] = ExpressionConverter.Convert(__workflow_sysparmDisplayValue);
                callPayload.Queries["sysparm_exclude_reference_link"] = Convert.ToString(true);
                if (__workflow_sysparmExcludeReferenceLink != null)
                    callPayload.Queries["sysparm_exclude_reference_link"] = ExpressionConverter.Convert(__workflow_sysparmExcludeReferenceLink);
                if (__workflow_sysparmQuery != null)
                    callPayload.Queries["sysparm_query"] = ExpressionConverter.Convert(__workflow_sysparmQuery);
                if (__workflow_sysparmLimit != null)
                    callPayload.Queries["sysparm_limit"] = ExpressionConverter.Convert(__workflow_sysparmLimit);
                if (__workflow_sysparmOffset != null)
                    callPayload.Queries["sysparm_offset"] = ExpressionConverter.Convert(__workflow_sysparmOffset);
                if (__workflow_sysparmFields != null)
                    callPayload.Queries["sysparm_fields"] = ExpressionConverter.Convert(__workflow_sysparmFields);
                return new ApiConnectionAction<GetRecordsResponse>(callPayload);
            });
        }

        [ConnectorOperation(Type = ConnectorType.ApiManagement, ConnectorName = "service-now")]
        public IBodyWorkflowAction<SingleRecordResponse, ApiConnectionActionConfiguration> CreateRecord(Expression<Func<string>> tableType, Expression<Func<object>> body, Expression<Func<bool>> sysparmDisplayValue = null, Expression<Func<bool>> sysparmExcludeReferenceLink = null, Expression<Func<string>> sysparmFields = null)
        {
            var __workflow_tableType = WorkflowExpression.Compile(tableType, nameof(tableType), required: true);
            var __workflow_body = WorkflowExpression.Compile(body, nameof(body), required: true);
            var __workflow_sysparmDisplayValue = WorkflowExpression.Compile(sysparmDisplayValue, nameof(sysparmDisplayValue), required: false);
            var __workflow_sysparmExcludeReferenceLink = WorkflowExpression.Compile(sysparmExcludeReferenceLink, nameof(sysparmExcludeReferenceLink), required: false);
            var __workflow_sysparmFields = WorkflowExpression.Compile(sysparmFields, nameof(sysparmFields), required: false);
            return new DeferredBodyAction<SingleRecordResponse, ApiConnectionActionConfiguration>(() =>
            {
                var apiCallPath = ExpressionConverter.Convert(WorkflowExpression.GeneratedPath("/api/now/v2/table/{0}", __workflow_tableType.WithUrlEncoding(1)));
                var apiCallHttpMethod = "post";
                var callPayload = new ApiConnectionActionInput(apiCallPath, apiCallHttpMethod, connectionId);
                callPayload.Queries["sysparm_display_value"] = Convert.ToString(false);
                if (__workflow_sysparmDisplayValue != null)
                    callPayload.Queries["sysparm_display_value"] = ExpressionConverter.Convert(__workflow_sysparmDisplayValue);
                callPayload.Queries["sysparm_exclude_reference_link"] = Convert.ToString(true);
                if (__workflow_sysparmExcludeReferenceLink != null)
                    callPayload.Queries["sysparm_exclude_reference_link"] = ExpressionConverter.Convert(__workflow_sysparmExcludeReferenceLink);
                if (__workflow_sysparmFields != null)
                    callPayload.Queries["sysparm_fields"] = ExpressionConverter.Convert(__workflow_sysparmFields);
                callPayload.Body = ExpressionConverter.ConvertO(__workflow_body);
                return new ApiConnectionAction<SingleRecordResponse>(callPayload);
            });
        }

        [ConnectorOperation(Type = ConnectorType.ApiManagement, ConnectorName = "service-now")]
        public IBodyWorkflowAction<SingleRecordResponse, ApiConnectionActionConfiguration> GetRecord(Expression<Func<string>> tableType, Expression<Func<string>> sysid, Expression<Func<bool>> sysparmDisplayValue = null, Expression<Func<bool>> sysparmExcludeReferenceLink = null, Expression<Func<string>> sysparmFields = null)
        {
            var __workflow_tableType = WorkflowExpression.Compile(tableType, nameof(tableType), required: true);
            var __workflow_sysid = WorkflowExpression.Compile(sysid, nameof(sysid), required: true);
            var __workflow_sysparmDisplayValue = WorkflowExpression.Compile(sysparmDisplayValue, nameof(sysparmDisplayValue), required: false);
            var __workflow_sysparmExcludeReferenceLink = WorkflowExpression.Compile(sysparmExcludeReferenceLink, nameof(sysparmExcludeReferenceLink), required: false);
            var __workflow_sysparmFields = WorkflowExpression.Compile(sysparmFields, nameof(sysparmFields), required: false);
            return new DeferredBodyAction<SingleRecordResponse, ApiConnectionActionConfiguration>(() =>
            {
                var apiCallPath = ExpressionConverter.Convert(WorkflowExpression.GeneratedPath("/api/now/v2/table/{0}/{1}", __workflow_tableType.WithUrlEncoding(1), __workflow_sysid.WithUrlEncoding(1)));
                var apiCallHttpMethod = "get";
                var callPayload = new ApiConnectionActionInput(apiCallPath, apiCallHttpMethod, connectionId);
                callPayload.Queries["sysparm_display_value"] = Convert.ToString(false);
                if (__workflow_sysparmDisplayValue != null)
                    callPayload.Queries["sysparm_display_value"] = ExpressionConverter.Convert(__workflow_sysparmDisplayValue);
                callPayload.Queries["sysparm_exclude_reference_link"] = Convert.ToString(true);
                if (__workflow_sysparmExcludeReferenceLink != null)
                    callPayload.Queries["sysparm_exclude_reference_link"] = ExpressionConverter.Convert(__workflow_sysparmExcludeReferenceLink);
                if (__workflow_sysparmFields != null)
                    callPayload.Queries["sysparm_fields"] = ExpressionConverter.Convert(__workflow_sysparmFields);
                return new ApiConnectionAction<SingleRecordResponse>(callPayload);
            });
        }

        [ConnectorOperation(Type = ConnectorType.ApiManagement, ConnectorName = "service-now")]
        public IBodyWorkflowAction<SingleRecordResponse, ApiConnectionActionConfiguration> UpdateRecord(Expression<Func<string>> tableType, Expression<Func<string>> sysid, Expression<Func<object>> body, Expression<Func<bool>> sysparmDisplayValue = null, Expression<Func<bool>> sysparmExcludeReferenceLink = null, Expression<Func<string>> sysparmFields = null)
        {
            var __workflow_tableType = WorkflowExpression.Compile(tableType, nameof(tableType), required: true);
            var __workflow_sysid = WorkflowExpression.Compile(sysid, nameof(sysid), required: true);
            var __workflow_body = WorkflowExpression.Compile(body, nameof(body), required: true);
            var __workflow_sysparmDisplayValue = WorkflowExpression.Compile(sysparmDisplayValue, nameof(sysparmDisplayValue), required: false);
            var __workflow_sysparmExcludeReferenceLink = WorkflowExpression.Compile(sysparmExcludeReferenceLink, nameof(sysparmExcludeReferenceLink), required: false);
            var __workflow_sysparmFields = WorkflowExpression.Compile(sysparmFields, nameof(sysparmFields), required: false);
            return new DeferredBodyAction<SingleRecordResponse, ApiConnectionActionConfiguration>(() =>
            {
                var apiCallPath = ExpressionConverter.Convert(WorkflowExpression.GeneratedPath("/api/now/v2/table/{0}/{1}", __workflow_tableType.WithUrlEncoding(1), __workflow_sysid.WithUrlEncoding(1)));
                var apiCallHttpMethod = "put";
                var callPayload = new ApiConnectionActionInput(apiCallPath, apiCallHttpMethod, connectionId);
                callPayload.Queries["sysparm_display_value"] = Convert.ToString(false);
                if (__workflow_sysparmDisplayValue != null)
                    callPayload.Queries["sysparm_display_value"] = ExpressionConverter.Convert(__workflow_sysparmDisplayValue);
                callPayload.Queries["sysparm_exclude_reference_link"] = Convert.ToString(true);
                if (__workflow_sysparmExcludeReferenceLink != null)
                    callPayload.Queries["sysparm_exclude_reference_link"] = ExpressionConverter.Convert(__workflow_sysparmExcludeReferenceLink);
                if (__workflow_sysparmFields != null)
                    callPayload.Queries["sysparm_fields"] = ExpressionConverter.Convert(__workflow_sysparmFields);
                callPayload.Body = ExpressionConverter.ConvertO(__workflow_body);
                return new ApiConnectionAction<SingleRecordResponse>(callPayload);
            });
        }

        [ConnectorOperation(Type = ConnectorType.ApiManagement, ConnectorName = "service-now")]
        public IWorkflowAction<ApiConnectionActionConfiguration> DeleteRecord(Expression<Func<string>> tableType, Expression<Func<string>> sysid)
        {
            var __workflow_tableType = WorkflowExpression.Compile(tableType, nameof(tableType), required: true);
            var __workflow_sysid = WorkflowExpression.Compile(sysid, nameof(sysid), required: true);
            return new DeferredWorkflowAction<ApiConnectionActionConfiguration>(() =>
            {
                var apiCallPath = ExpressionConverter.Convert(WorkflowExpression.GeneratedPath("/api/now/v2/table/{0}/{1}", __workflow_tableType.WithUrlEncoding(1), __workflow_sysid.WithUrlEncoding(1)));
                var apiCallHttpMethod = "delete";
                var callPayload = new ApiConnectionActionInput(apiCallPath, apiCallHttpMethod, connectionId);
                return new ApiConnectionAction(callPayload);
            });
        }

        [ConnectorOperation(Type = ConnectorType.ApiManagement, ConnectorName = "service-now")]
        public IBodyWorkflowAction<GetTypesResponse, ApiConnectionActionConfiguration> GetRecordTypes(Expression<Func<string>> search = null, Expression<Func<int>> limit = null, Expression<Func<int>> offset = null)
        {
            var __workflow_search = WorkflowExpression.Compile(search, nameof(search), required: false);
            var __workflow_limit = WorkflowExpression.Compile(limit, nameof(limit), required: false);
            var __workflow_offset = WorkflowExpression.Compile(offset, nameof(offset), required: false);
            return new DeferredBodyAction<GetTypesResponse, ApiConnectionActionConfiguration>(() =>
            {
                var apiCallPath = "/api/now/doc/table/schema";
                var apiCallHttpMethod = "get";
                var callPayload = new ApiConnectionActionInput(apiCallPath, apiCallHttpMethod, connectionId);
                if (__workflow_search != null)
                    callPayload.Queries["search"] = ExpressionConverter.Convert(__workflow_search);
                if (__workflow_limit != null)
                    callPayload.Queries["limit"] = ExpressionConverter.Convert(__workflow_limit);
                if (__workflow_offset != null)
                    callPayload.Queries["offset"] = ExpressionConverter.Convert(__workflow_offset);
                return new ApiConnectionAction<GetTypesResponse>(callPayload);
            });
        }

        [ConnectorOperation(Type = ConnectorType.ApiManagement, ConnectorName = "service-now")]
        public IBodyWorkflowAction<GetCatalogsResponse, ApiConnectionActionConfiguration> GetCatalogs(Expression<Func<int>> sysparmLimit = null, Expression<Func<string>> sysparmText = null)
        {
            var __workflow_sysparmLimit = WorkflowExpression.Compile(sysparmLimit, nameof(sysparmLimit), required: false);
            var __workflow_sysparmText = WorkflowExpression.Compile(sysparmText, nameof(sysparmText), required: false);
            return new DeferredBodyAction<GetCatalogsResponse, ApiConnectionActionConfiguration>(() =>
            {
                var apiCallPath = "/api/sn_sc/servicecatalog/catalogs";
                var apiCallHttpMethod = "get";
                var callPayload = new ApiConnectionActionInput(apiCallPath, apiCallHttpMethod, connectionId);
                if (__workflow_sysparmLimit != null)
                    callPayload.Queries["sysparm_limit"] = ExpressionConverter.Convert(__workflow_sysparmLimit);
                if (__workflow_sysparmText != null)
                    callPayload.Queries["sysparm_text"] = ExpressionConverter.Convert(__workflow_sysparmText);
                return new ApiConnectionAction<GetCatalogsResponse>(callPayload);
            });
        }

        [ConnectorOperation(Type = ConnectorType.ApiManagement, ConnectorName = "service-now")]
        public IBodyWorkflowAction<GetCatalogCategoriesResponse, ApiConnectionActionConfiguration> GetCatalogCategories(Expression<Func<string>> catalogId, Expression<Func<int>> sysparmLimit = null, Expression<Func<int>> sysparmOffset = null)
        {
            var __workflow_catalogId = WorkflowExpression.Compile(catalogId, nameof(catalogId), required: true);
            var __workflow_sysparmLimit = WorkflowExpression.Compile(sysparmLimit, nameof(sysparmLimit), required: false);
            var __workflow_sysparmOffset = WorkflowExpression.Compile(sysparmOffset, nameof(sysparmOffset), required: false);
            return new DeferredBodyAction<GetCatalogCategoriesResponse, ApiConnectionActionConfiguration>(() =>
            {
                var apiCallPath = ExpressionConverter.Convert(WorkflowExpression.GeneratedPath("/api/sn_sc/servicecatalog/catalogs/{0}/categories", __workflow_catalogId.WithUrlEncoding(1)));
                var apiCallHttpMethod = "get";
                var callPayload = new ApiConnectionActionInput(apiCallPath, apiCallHttpMethod, connectionId);
                if (__workflow_sysparmLimit != null)
                    callPayload.Queries["sysparm_limit"] = ExpressionConverter.Convert(__workflow_sysparmLimit);
                if (__workflow_sysparmOffset != null)
                    callPayload.Queries["sysparm_offset"] = ExpressionConverter.Convert(__workflow_sysparmOffset);
                return new ApiConnectionAction<GetCatalogCategoriesResponse>(callPayload);
            });
        }

        [ConnectorOperation(Type = ConnectorType.ApiManagement, ConnectorName = "service-now")]
        public IBodyWorkflowAction<GetCatalogItemsResponse, ApiConnectionActionConfiguration> GetCatalogItems(Expression<Func<int>> sysparmLimit, Expression<Func<string>> sysparmCategory = null, Expression<Func<string>> sysparmText = null, Expression<Func<string>> sysparmCatalog = null)
        {
            var __workflow_sysparmLimit = WorkflowExpression.Compile(sysparmLimit, nameof(sysparmLimit), required: true);
            var __workflow_sysparmCategory = WorkflowExpression.Compile(sysparmCategory, nameof(sysparmCategory), required: false);
            var __workflow_sysparmText = WorkflowExpression.Compile(sysparmText, nameof(sysparmText), required: false);
            var __workflow_sysparmCatalog = WorkflowExpression.Compile(sysparmCatalog, nameof(sysparmCatalog), required: false);
            return new DeferredBodyAction<GetCatalogItemsResponse, ApiConnectionActionConfiguration>(() =>
            {
                var apiCallPath = "/api/sn_sc/servicecatalog/items";
                var apiCallHttpMethod = "get";
                var callPayload = new ApiConnectionActionInput(apiCallPath, apiCallHttpMethod, connectionId);
                if (__workflow_sysparmCategory != null)
                    callPayload.Queries["sysparm_category"] = ExpressionConverter.Convert(__workflow_sysparmCategory);
                callPayload.Queries["sysparm_limit"] = ExpressionConverter.Convert(__workflow_sysparmLimit);
                if (__workflow_sysparmText != null)
                    callPayload.Queries["sysparm_text"] = ExpressionConverter.Convert(__workflow_sysparmText);
                if (__workflow_sysparmCatalog != null)
                    callPayload.Queries["sysparm_catalog"] = ExpressionConverter.Convert(__workflow_sysparmCatalog);
                return new ApiConnectionAction<GetCatalogItemsResponse>(callPayload);
            });
        }

        [ConnectorOperation(Type = ConnectorType.ApiManagement, ConnectorName = "service-now")]
        public IBodyWorkflowAction<GetCatalogItemResponse, ApiConnectionActionConfiguration> GetCatalogItem(Expression<Func<string>> sysId)
        {
            var __workflow_sysId = WorkflowExpression.Compile(sysId, nameof(sysId), required: true);
            return new DeferredBodyAction<GetCatalogItemResponse, ApiConnectionActionConfiguration>(() =>
            {
                var apiCallPath = ExpressionConverter.Convert(WorkflowExpression.GeneratedPath("/api/sn_sc/servicecatalog/items/{0}", __workflow_sysId.WithUrlEncoding(1)));
                var apiCallHttpMethod = "get";
                var callPayload = new ApiConnectionActionInput(apiCallPath, apiCallHttpMethod, connectionId);
                return new ApiConnectionAction<GetCatalogItemResponse>(callPayload);
            });
        }

        [ConnectorOperation(Type = ConnectorType.ApiManagement, ConnectorName = "service-now")]
        public IBodyWorkflowAction<OrderItemResponse, ApiConnectionActionConfiguration> OrderItem(Expression<Func<string>> sysId, Expression<Func<OrderItemBodyInput>> body)
        {
            var __workflow_sysId = WorkflowExpression.Compile(sysId, nameof(sysId), required: true);
            var __workflow_body = WorkflowExpression.Compile(body, nameof(body), required: true);
            return new DeferredBodyAction<OrderItemResponse, ApiConnectionActionConfiguration>(() =>
            {
                var apiCallPath = ExpressionConverter.Convert(WorkflowExpression.GeneratedPath("/api/sn_sc/servicecatalog/items/{0}/order_now", __workflow_sysId.WithUrlEncoding(1)));
                var apiCallHttpMethod = "post";
                var callPayload = new ApiConnectionActionInput(apiCallPath, apiCallHttpMethod, connectionId);
                callPayload.Body = ExpressionConverter.ConvertO(__workflow_body);
                return new ApiConnectionAction<OrderItemResponse>(callPayload);
            });
        }

        [ConnectorOperation(Type = ConnectorType.ApiManagement, ConnectorName = "service-now")]
        public IBodyWorkflowAction<GetArticlesResponse, ApiConnectionActionConfiguration> GetKnowledgeArticles(Expression<Func<string>> query, Expression<Func<string>> fields = null, Expression<Func<int>> limit = null, Expression<Func<string>> filter = null, Expression<Func<string>> kb = null)
        {
            var __workflow_query = WorkflowExpression.Compile(query, nameof(query), required: true);
            var __workflow_fields = WorkflowExpression.Compile(fields, nameof(fields), required: false);
            var __workflow_limit = WorkflowExpression.Compile(limit, nameof(limit), required: false);
            var __workflow_filter = WorkflowExpression.Compile(filter, nameof(filter), required: false);
            var __workflow_kb = WorkflowExpression.Compile(kb, nameof(kb), required: false);
            return new DeferredBodyAction<GetArticlesResponse, ApiConnectionActionConfiguration>(() =>
            {
                var apiCallPath = "/api/sn_km_api/knowledge/articles";
                var apiCallHttpMethod = "get";
                var callPayload = new ApiConnectionActionInput(apiCallPath, apiCallHttpMethod, connectionId);
                if (__workflow_fields != null)
                    callPayload.Queries["fields"] = ExpressionConverter.Convert(__workflow_fields);
                if (__workflow_limit != null)
                    callPayload.Queries["limit"] = ExpressionConverter.Convert(__workflow_limit);
                callPayload.Queries["query"] = ExpressionConverter.Convert(__workflow_query);
                if (__workflow_filter != null)
                    callPayload.Queries["filter"] = ExpressionConverter.Convert(__workflow_filter);
                if (__workflow_kb != null)
                    callPayload.Queries["kb"] = ExpressionConverter.Convert(__workflow_kb);
                return new ApiConnectionAction<GetArticlesResponse>(callPayload);
            });
        }

        [ConnectorOperation(Type = ConnectorType.ApiManagement, ConnectorName = "service-now")]
        public IBodyWorkflowAction<GetArticleResponse, ApiConnectionActionConfiguration> GetKnowledgeArticle(Expression<Func<string>> articleSysId, Expression<Func<string>> fields = null, Expression<Func<string>> language = null)
        {
            var __workflow_articleSysId = WorkflowExpression.Compile(articleSysId, nameof(articleSysId), required: true);
            var __workflow_fields = WorkflowExpression.Compile(fields, nameof(fields), required: false);
            var __workflow_language = WorkflowExpression.Compile(language, nameof(language), required: false);
            return new DeferredBodyAction<GetArticleResponse, ApiConnectionActionConfiguration>(() =>
            {
                var apiCallPath = ExpressionConverter.Convert(WorkflowExpression.GeneratedPath("/api/sn_km_api/knowledge/articles/{0}", __workflow_articleSysId.WithUrlEncoding(1)));
                var apiCallHttpMethod = "get";
                var callPayload = new ApiConnectionActionInput(apiCallPath, apiCallHttpMethod, connectionId);
                if (__workflow_fields != null)
                    callPayload.Queries["fields"] = ExpressionConverter.Convert(__workflow_fields);
                if (__workflow_language != null)
                    callPayload.Queries["language"] = ExpressionConverter.Convert(__workflow_language);
                return new ApiConnectionAction<GetArticleResponse>(callPayload);
            });
        }

        [ConnectorOperation(Type = ConnectorType.ApiManagement, ConnectorName = "service-now")]
        public IBodyWorkflowAction<UpsertConfigurationItemsResponse, ApiConnectionActionConfiguration> UpsertConfigurationItems(Expression<Func<string>> sysparmDataSource, Expression<Func<UpsertConfigurationItemsBodyInput>> body)
        {
            var __workflow_sysparmDataSource = WorkflowExpression.Compile(sysparmDataSource, nameof(sysparmDataSource), required: true);
            var __workflow_body = WorkflowExpression.Compile(body, nameof(body), required: true);
            return new DeferredBodyAction<UpsertConfigurationItemsResponse, ApiConnectionActionConfiguration>(() =>
            {
                var apiCallPath = "/api/now/identifyreconcile";
                var apiCallHttpMethod = "post";
                var callPayload = new ApiConnectionActionInput(apiCallPath, apiCallHttpMethod, connectionId);
                callPayload.Queries["sysparm_data_source"] = ExpressionConverter.Convert(__workflow_sysparmDataSource);
                callPayload.Body = ExpressionConverter.ConvertO(__workflow_body);
                return new ApiConnectionAction<UpsertConfigurationItemsResponse>(callPayload);
            });
        }

        [ConnectorOperation(Type = ConnectorType.ApiManagement, ConnectorName = "service-now")]
        public IBodyWorkflowAction<LinkConfigurationItemsResponse, ApiConnectionActionConfiguration> LinkConfigurationItems(Expression<Func<string>> className, Expression<Func<string>> sysId, Expression<Func<LinkConfigurationItemsBodyInput>> body)
        {
            var __workflow_className = WorkflowExpression.Compile(className, nameof(className), required: true);
            var __workflow_sysId = WorkflowExpression.Compile(sysId, nameof(sysId), required: true);
            var __workflow_body = WorkflowExpression.Compile(body, nameof(body), required: true);
            return new DeferredBodyAction<LinkConfigurationItemsResponse, ApiConnectionActionConfiguration>(() =>
            {
                var apiCallPath = ExpressionConverter.Convert(WorkflowExpression.GeneratedPath("/api/now/cmdb/instance/{0}/{1}/relation", __workflow_className.WithUrlEncoding(1), __workflow_sysId.WithUrlEncoding(1)));
                var apiCallHttpMethod = "post";
                var callPayload = new ApiConnectionActionInput(apiCallPath, apiCallHttpMethod, connectionId);
                callPayload.Body = ExpressionConverter.ConvertO(__workflow_body);
                return new ApiConnectionAction<LinkConfigurationItemsResponse>(callPayload);
            });
        }
    }

    public class ServiceNowTriggers([ConnectionName] string connectionId)
    {
    }

    public class UploadAttachmentResponse
    {
        [JsonProperty("result")]
        public UploadAttachmentResponseResultType Result { get; set; }
    }

    public class UploadAttachmentResponseResultType
    {
        [JsonProperty("average_image_color")]
        public string AverageImageColor { get; set; }

        [JsonProperty("compressed")]
        public UploadAttachmentResponseResultTypeCompressedType Compressed { get; set; }

        [JsonProperty("content_type")]
        public string ContentType { get; set; }

        [JsonProperty("created_by_name")]
        public string CreatedByName { get; set; }

        [JsonProperty("download_link")]
        public string DownloadLink { get; set; }

        [JsonProperty("file_name")]
        public string FileName { get; set; }

        [JsonProperty("image_height")]
        public string ImageHeight { get; set; }

        [JsonProperty("image_width")]
        public string ImageWidth { get; set; }

        [JsonProperty("size_bytes")]
        public string SizeBytes { get; set; }

        [JsonProperty("size_compressed")]
        public string SizeCompressed { get; set; }

        [JsonProperty("sys_created_by")]
        public string SysCreatedBy { get; set; }

        [JsonProperty("sys_created_on")]
        public string SysCreatedOn { get; set; }

        [JsonProperty("sys_id")]
        public string SysId { get; set; }

        [JsonProperty("sys_mod_count")]
        public string SysModCount { get; set; }

        [JsonProperty("sys_tags")]
        public string SysTags { get; set; }

        [JsonProperty("sys_updated_by")]
        public string SysUpdatedBy { get; set; }

        [JsonProperty("sys_updated_on")]
        public string SysUpdatedOn { get; set; }

        [JsonProperty("table_name")]
        public string TableName { get; set; }

        [JsonProperty("table_sys_id")]
        public string TableSysId { get; set; }

        [JsonProperty("updated_by_name")]
        public string UpdatedByName { get; set; }
    }

    [Newtonsoft.Json.JsonConverter(typeof(Newtonsoft.Json.Converters.StringEnumConverter))]
    public enum UploadAttachmentResponseResultTypeCompressedType
    {
        [EnumMember(Value = "true")]
        True,
        [EnumMember(Value = "false")]
        False
    }

    public class GetRecordsResponse
    {
        [JsonProperty("result")]
        public JToken[] Result { get; set; }
    }

    public class SingleRecordResponse
    {
        [JsonProperty("result")]
        public JToken Result { get; set; }
    }

    public class GetTypesResponse
    {
        [JsonProperty("result")]
        public GetTypesResponseResultTypeItem[] Result { get; set; }

        [JsonProperty("meta")]
        public GetTypesResponseMetaType Meta { get; set; }
    }

    public class GetTypesResponseResultTypeItem
    {
        [JsonProperty("label")]
        public string DisplayName { get; set; }

        [JsonProperty("value")]
        public string Value { get; set; }
    }

    public class GetTypesResponseMetaType
    {
        [JsonProperty("total")]
        public int Total { get; set; }

        [JsonProperty("offset")]
        public int Offset { get; set; }

        [JsonProperty("limit")]
        public int Limit { get; set; }

        [JsonProperty("hasMore")]
        public bool HasMore { get; set; }
    }

    public class GetCatalogsResponse
    {
        [JsonProperty("result")]
        public GetCatalogsResponseResultTypeItem[] Result { get; set; }
    }

    public class GetCatalogsResponseResultTypeItem
    {
        [JsonProperty("title")]
        public string Title { get; set; }

        [JsonProperty("sys_id")]
        public string SysId { get; set; }

        [JsonProperty("has_categories")]
        public bool HasCategories { get; set; }

        [JsonProperty("has_items")]
        public bool HasItems { get; set; }

        [JsonProperty("description")]
        public string Description { get; set; }

        [JsonProperty("desktop_image")]
        public string DesktopImage { get; set; }
    }

    public class GetCatalogCategoriesResponse
    {
        [JsonProperty("result")]
        public GetCatalogCategoriesResponseResultTypeItem[] Result { get; set; }
    }

    public class GetCatalogCategoriesResponseResultTypeItem
    {
        [JsonProperty("title")]
        public string Title { get; set; }

        [JsonProperty("description")]
        public string Description { get; set; }

        [JsonProperty("full_description")]
        public string FullDescription { get; set; }

        [JsonProperty("icon")]
        public string Icon { get; set; }

        [JsonProperty("header_icon")]
        public string HeaderIcon { get; set; }

        [JsonProperty("homepage_image")]
        public string HomepageImage { get; set; }

        [JsonProperty("count")]
        public int Count { get; set; }

        [JsonProperty("subcategories")]
        public GetCatalogCategoriesResponseResultTypeItemSubcategoriesTypeItem[] Subcategories { get; set; }

        [JsonProperty("sys_id")]
        public string SysId { get; set; }
    }

    public class GetCatalogCategoriesResponseResultTypeItemSubcategoriesTypeItem
    {
        [JsonProperty("sys_id")]
        public string SysId { get; set; }

        [JsonProperty("title")]
        public string Title { get; set; }
    }

    public class GetCatalogItemsResponse
    {
        [JsonProperty("result")]
        public GetCatalogItemsResponseResultTypeItem[] Result { get; set; }
    }

    public class GetCatalogItemsResponseResultTypeItem
    {
        [JsonProperty("short_description")]
        public string ShortDescription { get; set; }

        [JsonProperty("kb_article")]
        public string KbArticle { get; set; }

        [JsonProperty("icon")]
        public string Icon { get; set; }

        [JsonProperty("description")]
        public string Description { get; set; }

        [JsonProperty("availability")]
        public string Availability { get; set; }

        [JsonProperty("mandatory_attachment")]
        public bool MandatoryAttachment { get; set; }

        [JsonProperty("request_method")]
        public string RequestMethod { get; set; }

        [JsonProperty("type")]
        public string Type { get; set; }

        [JsonProperty("visible_standalone")]
        public bool VisibleStandalone { get; set; }

        [JsonProperty("local_currency")]
        public string LocalCurrency { get; set; }

        [JsonProperty("sys_class_name")]
        public string SysClassName { get; set; }

        [JsonProperty("sys_id")]
        public string SysId { get; set; }

        [JsonProperty("content_type")]
        public string ContentType { get; set; }

        [JsonProperty("price")]
        public string Price { get; set; }

        [JsonProperty("recurring_frequency")]
        public string RecurringFrequency { get; set; }

        [JsonProperty("price_currency")]
        public string PriceCurrency { get; set; }

        [JsonProperty("order")]
        public int Order { get; set; }

        [JsonProperty("make_item_non_conversational")]
        public bool MakeItemNonConversational { get; set; }

        [JsonProperty("owner")]
        public string Owner { get; set; }

        [JsonProperty("show_price")]
        public bool ShowPrice { get; set; }

        [JsonProperty("recurring_price")]
        public string RecurringPrice { get; set; }

        [JsonProperty("show_quantity")]
        public bool ShowQuantity { get; set; }

        [JsonProperty("picture")]
        public string Picture { get; set; }

        [JsonProperty("url")]
        public string Url { get; set; }

        [JsonProperty("recurring_price_currency")]
        public string RecurringPriceCurrency { get; set; }

        [JsonProperty("localized_price")]
        public string LocalizedPrice { get; set; }

        [JsonProperty("catalogs")]
        public GetCatalogItemsResponseResultTypeItemCatalogsTypeItem[] Catalogs { get; set; }

        [JsonProperty("name")]
        public string Name { get; set; }

        [JsonProperty("localized_recurring_price")]
        public string LocalizedRecurringPrice { get; set; }

        [JsonProperty("show_wishlist")]
        public bool ShowWishlist { get; set; }

        [JsonProperty("category")]
        public GetCatalogItemsResponseResultTypeItemCategoryType Category { get; set; }

        [JsonProperty("turn_off_nowassist_conversation")]
        public bool TurnOffNowassistConversation { get; set; }

        [JsonProperty("show_delivery_time")]
        public bool ShowDeliveryTime { get; set; }
    }

    public class GetCatalogItemsResponseResultTypeItemCatalogsTypeItem
    {
        [JsonProperty("sys_id")]
        public string SysId { get; set; }

        [JsonProperty("active")]
        public bool Active { get; set; }

        [JsonProperty("title")]
        public string Title { get; set; }
    }

    public class GetCatalogItemsResponseResultTypeItemCategoryType
    {
        [JsonProperty("sys_id")]
        public string SysId { get; set; }

        [JsonProperty("title")]
        public string Title { get; set; }
    }

    public class GetCatalogItemResponse
    {
        [JsonProperty("result")]
        public GetCatalogItemResponseResultType Result { get; set; }
    }

    public class GetCatalogItemResponseResultType
    {
        [JsonProperty("short_description")]
        public string ShortDescription { get; set; }

        [JsonProperty("kb_article")]
        public string KbArticle { get; set; }

        [JsonProperty("icon")]
        public string Icon { get; set; }

        [JsonProperty("description")]
        public string Description { get; set; }

        [JsonProperty("availability")]
        public string Availability { get; set; }

        [JsonProperty("mandatory_attachment")]
        public bool MandatoryAttachment { get; set; }

        [JsonProperty("request_method")]
        public string RequestMethod { get; set; }

        [JsonProperty("type")]
        public string Type { get; set; }

        [JsonProperty("visible_standalone")]
        public bool VisibleStandalone { get; set; }

        [JsonProperty("sys_class_name")]
        public string SysClassName { get; set; }

        [JsonProperty("sys_id")]
        public string SysId { get; set; }

        [JsonProperty("content_type")]
        public string ContentType { get; set; }

        [JsonProperty("order")]
        public int Order { get; set; }

        [JsonProperty("make_item_non_conversational")]
        public bool MakeItemNonConversational { get; set; }

        [JsonProperty("owner")]
        public string Owner { get; set; }

        [JsonProperty("show_price")]
        public bool ShowPrice { get; set; }

        [JsonProperty("show_quantity")]
        public bool ShowQuantity { get; set; }

        [JsonProperty("picture")]
        public string Picture { get; set; }

        [JsonProperty("url")]
        public string Url { get; set; }

        [JsonProperty("catalogs")]
        public GetCatalogItemResponseResultTypeCatalogsTypeItem[] Catalogs { get; set; }

        [JsonProperty("name")]
        public string Name { get; set; }

        [JsonProperty("show_wishlist")]
        public bool ShowWishlist { get; set; }

        [JsonProperty("category")]
        public GetCatalogItemResponseResultTypeCategoryType Category { get; set; }

        [JsonProperty("turn_off_nowassist_conversation")]
        public bool TurnOffNowassistConversation { get; set; }

        [JsonProperty("show_delivery_time")]
        public bool ShowDeliveryTime { get; set; }

        [JsonProperty("categories")]
        public GetCatalogItemResponseResultTypeCategoriesTypeItem[] Categories { get; set; }

        [JsonProperty("variables")]
        public JToken[] Variables { get; set; }

        [JsonProperty("ui_policy")]
        public JToken[] UiPolicy { get; set; }

        [JsonProperty("client_script")]
        public GetCatalogItemResponseResultTypeClientScriptType ClientScript { get; set; }

        [JsonProperty("data_lookup")]
        public JToken[] DataLookup { get; set; }

        [JsonProperty("variablesSchema")]
        public JToken VariablesSchema { get; set; }
    }

    public class GetCatalogItemResponseResultTypeCatalogsTypeItem
    {
        [JsonProperty("sys_id")]
        public string SysId { get; set; }

        [JsonProperty("active")]
        public bool Active { get; set; }

        [JsonProperty("title")]
        public string Title { get; set; }
    }

    public class GetCatalogItemResponseResultTypeCategoryType
    {
        [JsonProperty("sys_id")]
        public string SysId { get; set; }

        [JsonProperty("title")]
        public string Title { get; set; }
    }

    public class GetCatalogItemResponseResultTypeCategoriesTypeItem
    {
        [JsonProperty("sys_id")]
        public string SysId { get; set; }

        [JsonProperty("active")]
        public bool Active { get; set; }

        [JsonProperty("category")]
        public GetCatalogItemResponseResultTypeCategoriesTypeItemCategoryType Category { get; set; }

        [JsonProperty("title")]
        public string Title { get; set; }
    }

    public class GetCatalogItemResponseResultTypeCategoriesTypeItemCategoryType
    {
        [JsonProperty("sys_id")]
        public string SysId { get; set; }

        [JsonProperty("active")]
        public bool Active { get; set; }

        [JsonProperty("title")]
        public string Title { get; set; }
    }

    public class GetCatalogItemResponseResultTypeClientScriptType
    {
        [JsonProperty("onChange")]
        public JToken[] OnChange { get; set; }

        [JsonProperty("onSubmit")]
        public JToken[] OnSubmit { get; set; }

        [JsonProperty("onLoad")]
        public JToken[] OnLoad { get; set; }
    }

    public class OrderItemResponse
    {
        [JsonProperty("result")]
        public OrderItemResponseResultType Result { get; set; }
    }

    public class OrderItemResponseResultType
    {
        [JsonProperty("sys_id")]
        public string SysId { get; set; }

        [JsonProperty("number")]
        public string Number { get; set; }

        [JsonProperty("request_number")]
        public string RequestNumber { get; set; }

        [JsonProperty("request_id")]
        public string RequestId { get; set; }

        [JsonProperty("table")]
        public string Table { get; set; }
    }

    public class OrderItemBodyInput
    {
        public OrderItemBodyInput(int sysparmQuantity)
        {
            this.SysparmQuantity = sysparmQuantity;
        }

        [JsonProperty("sysparm_quantity", DefaultValueHandling = DefaultValueHandling.Include)]
        public int SysparmQuantity { get; set; }

        [JsonProperty("sysparm_requested_for")]
        public string SysparmRequestedFor { get; set; }

        [JsonProperty("variables")]
        public JToken Variables { get; set; }
    }

    public class GetArticlesResponse
    {
        [JsonProperty("meta")]
        public GetArticlesResponseMetaType Meta { get; set; }

        [JsonProperty("articles")]
        public GetArticlesResponseArticlesTypeItem[] Articles { get; set; }
    }

    public class GetArticlesResponseMetaType
    {
        [JsonProperty("type")]
        public string Type { get; set; }

        [JsonProperty("properties")]
        public GetArticlesResponseMetaTypePropertiesType Properties { get; set; }
    }

    public class GetArticlesResponseMetaTypePropertiesType
    {
        [JsonProperty("count")]
        public int Count { get; set; }

        [JsonProperty("end")]
        public int End { get; set; }

        [JsonProperty("fields")]
        public string Fields { get; set; }

        [JsonProperty("filter")]
        public string Filter { get; set; }

        [JsonProperty("kb")]
        public string Kb { get; set; }

        [JsonProperty("language")]
        public string Language { get; set; }

        [JsonProperty("query")]
        public string Query { get; set; }

        [JsonProperty("start")]
        public int Start { get; set; }

        [JsonProperty("status")]
        public GetArticlesResponseMetaTypePropertiesTypeStatusType Status { get; set; }

        [JsonProperty("ts_query_id")]
        public string TextSearchQueryId { get; set; }
    }

    public class GetArticlesResponseMetaTypePropertiesTypeStatusType
    {
        [JsonProperty("code")]
        public int Status { get; set; }
    }

    public class GetArticlesResponseArticlesTypeItem
    {
        [JsonProperty("fields")]
        public JToken Fields { get; set; }

        [JsonProperty("id")]
        public string Id { get; set; }

        [JsonProperty("number")]
        public string Number { get; set; }

        [JsonProperty("rank")]
        public double Rank { get; set; }

        [JsonProperty("score")]
        public double Score { get; set; }

        [JsonProperty("snippet")]
        public string Snippet { get; set; }

        [JsonProperty("title")]
        public string Title { get; set; }

        [JsonProperty("link")]
        public string Link { get; set; }
    }

    public class GetArticleResponse
    {
        [JsonProperty("result")]
        public GetArticleResponseResultType Result { get; set; }
    }

    public class GetArticleResponseResultType
    {
        [JsonProperty("number")]
        public string Number { get; set; }

        [JsonProperty("sys_id")]
        public string SysId { get; set; }

        [JsonProperty("short_description")]
        public string ShortDescription { get; set; }

        [JsonProperty("text")]
        public string Text { get; set; }

        [JsonProperty("template")]
        public bool Template { get; set; }

        [JsonProperty("template_table")]
        public string TemplateTable { get; set; }

        [JsonProperty("language")]
        public string Language { get; set; }

        [JsonProperty("content")]
        public GetArticleResponseResultTypeContentTypeItem[] Content { get; set; }
    }

    public class GetArticleResponseResultTypeContentTypeItem
    {
        [JsonProperty("label")]
        public string Label { get; set; }

        [JsonProperty("column")]
        public string Column { get; set; }

        [JsonProperty("type")]
        public string Type { get; set; }

        [JsonProperty("content")]
        public string Content { get; set; }
    }

    public class UpsertConfigurationItemsResponse
    {
        [JsonProperty("result")]
        public UpsertConfigurationItemsResponseResultType Result { get; set; }

        [JsonProperty("summary")]
        public UpsertConfigurationItemsResponseSummaryType Summary { get; set; }
    }

    public class UpsertConfigurationItemsResponseResultType
    {
        [JsonProperty("items")]
        public ReconciledItem[] Items { get; set; }

        [JsonProperty("additionalCommittedItems")]
        public ReconciledItem[] AdditionalItems { get; set; }

        [JsonProperty("relations")]
        public JToken[] Relations { get; set; }

        [JsonProperty("additionalCommittedRelations")]
        public JToken[] AdditionalRelations { get; set; }
    }

    public class ReconciledItem
    {
        [JsonProperty("className")]
        public string CIClass { get; set; }

        [JsonProperty("sysId")]
        public string CIId { get; set; }

        [JsonProperty("operation")]
        public string Operation { get; set; }

        [JsonProperty("errorCount")]
        public int ErrorCount { get; set; }

        [JsonProperty("errors")]
        public ReconciledItemErrorsTypeItem[] Errors { get; set; }

        [JsonProperty("inputIndices")]
        public int[] InputIndices { get; set; }

        [JsonProperty("markers")]
        public string[] Markers { get; set; }
    }

    public class ReconciledItemErrorsTypeItem
    {
        [JsonProperty("error")]
        public string Error { get; set; }

        [JsonProperty("message")]
        public string Message { get; set; }
    }

    public class UpsertConfigurationItemsResponseSummaryType
    {
        [JsonProperty("processedItems")]
        public int ProcessedItems { get; set; }

        [JsonProperty("failedItems")]
        public int FailedItems { get; set; }

        [JsonProperty("processedRelations")]
        public int ProcessedRelations { get; set; }

        [JsonProperty("failedRelations")]
        public int FailedRelations { get; set; }

        [JsonProperty("hasErrors")]
        public bool HasErrors { get; set; }

        [JsonProperty("failures")]
        public UpsertConfigurationItemsResponseSummaryTypeFailuresTypeItem[] Failures { get; set; }
    }

    public class UpsertConfigurationItemsResponseSummaryTypeFailuresTypeItem
    {
        [JsonProperty("section")]
        public string Section { get; set; }

        [JsonProperty("className")]
        public string CIClass { get; set; }

        [JsonProperty("inputIndices")]
        public int[] InputIndices { get; set; }

        [JsonProperty("errors")]
        public UpsertConfigurationItemsResponseSummaryTypeFailuresTypeItemErrorsTypeItem[] Errors { get; set; }
    }

    public class UpsertConfigurationItemsResponseSummaryTypeFailuresTypeItemErrorsTypeItem
    {
        [JsonProperty("error")]
        public string Error { get; set; }

        [JsonProperty("message")]
        public string Message { get; set; }
    }

    public class UpsertConfigurationItemsBodyInput
    {
        public UpsertConfigurationItemsBodyInput(BodyInputItemsTypeItem[] items)
        {
            this.Items = items;
        }

        [JsonProperty("items", DefaultValueHandling = DefaultValueHandling.Include)]
        public BodyInputItemsTypeItem[] Items { get; set; }
    }

    public class BodyInputItemsTypeItem
    {
        public BodyInputItemsTypeItem(string ciClass)
        {
            this.CIClass = ciClass;
        }

        [JsonProperty("className", DefaultValueHandling = DefaultValueHandling.Include)]
        public string CIClass { get; set; }

        [JsonProperty("internal_id")]
        public string InternalId { get; set; }

        [JsonProperty("values")]
        public JToken Values { get; set; }

        [JsonProperty("lookup")]
        public JToken[] Lookup { get; set; }

        [JsonProperty("related")]
        public JToken[] RelatedItems { get; set; }

        [JsonProperty("settings")]
        public JToken Settings { get; set; }

        [JsonProperty("sys_object_source_info")]
        public JToken SourceInformation { get; set; }
    }

    public class LinkConfigurationItemsResponse
    {
        [JsonProperty("result")]
        public LinkConfigurationItemsResponseResultType Result { get; set; }
    }

    public class LinkConfigurationItemsResponseResultType
    {
        [JsonProperty("attributes")]
        public JToken Attributes { get; set; }

        [JsonProperty("inbound_relations")]
        public CIRelation[] InboundRelations { get; set; }

        [JsonProperty("outbound_relations")]
        public CIRelation[] OutboundRelations { get; set; }
    }

    public class CIRelation
    {
        [JsonProperty("sys_id")]
        public string RelationId { get; set; }

        [JsonProperty("target")]
        public CIRelationRelatedCIType RelatedCI { get; set; }

        [JsonProperty("type")]
        public CIRelationRelationshipTypeType RelationshipType { get; set; }
    }

    public class CIRelationRelatedCIType
    {
        [JsonProperty("value")]
        public string Value { get; set; }

        [JsonProperty("display_value")]
        public string DisplayValue { get; set; }

        [JsonProperty("link")]
        public string Link { get; set; }
    }

    public class CIRelationRelationshipTypeType
    {
        [JsonProperty("value")]
        public string Value { get; set; }

        [JsonProperty("display_value")]
        public string DisplayValue { get; set; }

        [JsonProperty("link")]
        public string Link { get; set; }
    }

    public class LinkConfigurationItemsBodyInput
    {
        public LinkConfigurationItemsBodyInput(string source)
        {
            this.Source = source;
        }

        [JsonProperty("source", DefaultValueHandling = DefaultValueHandling.Include)]
        public string Source { get; set; }

        [JsonProperty("inbound_relations")]
        public CIRelationInput[] InboundRelations { get; set; }

        [JsonProperty("outbound_relations")]
        public CIRelationInput[] OutboundRelations { get; set; }
    }

    public class CIRelationInput
    {
        public CIRelationInput(string relatedCIId, string relationshipTypeId)
        {
            this.RelatedCIId = relatedCIId;
            this.RelationshipTypeId = relationshipTypeId;
        }

        [JsonProperty("target", DefaultValueHandling = DefaultValueHandling.Include)]
        public string RelatedCIId { get; set; }

        [JsonProperty("type", DefaultValueHandling = DefaultValueHandling.Include)]
        public string RelationshipTypeId { get; set; }
    }
}

namespace Microsoft.Azure.Workflows.Sdk
{
    using Microsoft.Azure.Workflows.Sdk.Connectors.ServiceNow;

    public partial class WorkflowManagedActions
    {
        public ServiceNowActions ServiceNow(string connectionId) => new ServiceNowActions(connectionId);
    }

    public partial class WorkflowManagedTriggers
    {
        public ServiceNowTriggers ServiceNow(string connectionId) => new ServiceNowTriggers(connectionId);
    }
}