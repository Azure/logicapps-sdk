//------------------------------------------------------------
// Copyright (c) Microsoft Corporation.  All rights reserved.
//------------------------------------------------------------

namespace Microsoft.Azure.Workflows.Sdk.Connectors.Qataropendata
{
    using System.Linq.Expressions;
    using Microsoft.Azure.Workflows.Sdk.Expressions;
    using System.Runtime.Serialization;
    using Newtonsoft.Json;
    using Newtonsoft.Json.Linq;

    public class QataropendataActions([ConnectionName] string connectionId)
    {
        [ConnectorOperation(Type = ConnectorType.ApiManagement, ConnectorName = "qataropendata")]
        public IBodyWorkflowAction<DatasetResults, ApiConnectionActionConfiguration> ListDatasets(Expression<Func<string>> where = null, Expression<Func<int>> limit = null, Expression<Func<int>> offset = null, Expression<Func<string>> refine = null, Expression<Func<string>> exclude = null, Expression<Func<string>> select = null, Expression<Func<string>> orderBy = null, Expression<Func<string>> groupBy = null, Expression<Func<LangInput>> lang = null, Expression<Func<string>> timezone = null, Expression<Func<bool>> includeLinks = null, Expression<Func<bool>> includeAppMetas = null)
        {
            var __workflow_where = WorkflowExpression.Compile(where, nameof(where), required: false);
            var __workflow_limit = WorkflowExpression.Compile(limit, nameof(limit), required: false);
            var __workflow_offset = WorkflowExpression.Compile(offset, nameof(offset), required: false);
            var __workflow_refine = WorkflowExpression.Compile(refine, nameof(refine), required: false);
            var __workflow_exclude = WorkflowExpression.Compile(exclude, nameof(exclude), required: false);
            var __workflow_select = WorkflowExpression.Compile(select, nameof(select), required: false);
            var __workflow_orderBy = WorkflowExpression.Compile(orderBy, nameof(orderBy), required: false);
            var __workflow_groupBy = WorkflowExpression.Compile(groupBy, nameof(groupBy), required: false);
            var __workflow_lang = WorkflowExpression.Compile(lang, nameof(lang), required: false);
            var __workflow_timezone = WorkflowExpression.Compile(timezone, nameof(timezone), required: false);
            var __workflow_includeLinks = WorkflowExpression.Compile(includeLinks, nameof(includeLinks), required: false);
            var __workflow_includeAppMetas = WorkflowExpression.Compile(includeAppMetas, nameof(includeAppMetas), required: false);
            return new DeferredBodyAction<DatasetResults, ApiConnectionActionConfiguration>(() =>
            {
                var apiCallPath = "/catalog/datasets";
                var apiCallHttpMethod = "get";
                var callPayload = new ApiConnectionActionInput(apiCallPath, apiCallHttpMethod, connectionId);
                if (__workflow_where != null)
                    callPayload.Queries["where"] = ExpressionConverter.Convert(__workflow_where);
                callPayload.Queries["limit"] = Convert.ToString(10);
                if (__workflow_limit != null)
                    callPayload.Queries["limit"] = ExpressionConverter.Convert(__workflow_limit);
                callPayload.Queries["offset"] = Convert.ToString(0);
                if (__workflow_offset != null)
                    callPayload.Queries["offset"] = ExpressionConverter.Convert(__workflow_offset);
                if (__workflow_refine != null)
                    callPayload.Queries["refine"] = ExpressionConverter.Convert(__workflow_refine);
                if (__workflow_exclude != null)
                    callPayload.Queries["exclude"] = ExpressionConverter.Convert(__workflow_exclude);
                if (__workflow_select != null)
                    callPayload.Queries["select"] = ExpressionConverter.Convert(__workflow_select);
                if (__workflow_orderBy != null)
                    callPayload.Queries["order_by"] = ExpressionConverter.Convert(__workflow_orderBy);
                if (__workflow_groupBy != null)
                    callPayload.Queries["group_by"] = ExpressionConverter.Convert(__workflow_groupBy);
                if (__workflow_lang != null)
                    callPayload.Queries["lang"] = ExpressionConverter.Convert(__workflow_lang);
                callPayload.Queries["timezone"] = Convert.ToString("UTC");
                if (__workflow_timezone != null)
                    callPayload.Queries["timezone"] = ExpressionConverter.Convert(__workflow_timezone);
                callPayload.Queries["include_links"] = Convert.ToString(false);
                if (__workflow_includeLinks != null)
                    callPayload.Queries["include_links"] = ExpressionConverter.Convert(__workflow_includeLinks);
                callPayload.Queries["include_app_metas"] = Convert.ToString(false);
                if (__workflow_includeAppMetas != null)
                    callPayload.Queries["include_app_metas"] = ExpressionConverter.Convert(__workflow_includeAppMetas);
                return new ApiConnectionAction<DatasetResults>(callPayload);
            });
        }

        [ConnectorOperation(Type = ConnectorType.ApiManagement, ConnectorName = "qataropendata")]
        public IBodyWorkflowAction<Dataset, ApiConnectionActionConfiguration> GetDataset(Expression<Func<string>> datasetId, Expression<Func<string>> select = null, Expression<Func<LangInput>> lang = null, Expression<Func<string>> timezone = null, Expression<Func<bool>> includeLinks = null, Expression<Func<bool>> includeAppMetas = null)
        {
            var __workflow_datasetId = WorkflowExpression.Compile(datasetId, nameof(datasetId), required: true);
            var __workflow_select = WorkflowExpression.Compile(select, nameof(select), required: false);
            var __workflow_lang = WorkflowExpression.Compile(lang, nameof(lang), required: false);
            var __workflow_timezone = WorkflowExpression.Compile(timezone, nameof(timezone), required: false);
            var __workflow_includeLinks = WorkflowExpression.Compile(includeLinks, nameof(includeLinks), required: false);
            var __workflow_includeAppMetas = WorkflowExpression.Compile(includeAppMetas, nameof(includeAppMetas), required: false);
            return new DeferredBodyAction<Dataset, ApiConnectionActionConfiguration>(() =>
            {
                var apiCallPath = ExpressionConverter.Convert(WorkflowExpression.GeneratedPath("/catalog/datasets/{0}", __workflow_datasetId.WithUrlEncoding(1)));
                var apiCallHttpMethod = "get";
                var callPayload = new ApiConnectionActionInput(apiCallPath, apiCallHttpMethod, connectionId);
                if (__workflow_select != null)
                    callPayload.Queries["select"] = ExpressionConverter.Convert(__workflow_select);
                if (__workflow_lang != null)
                    callPayload.Queries["lang"] = ExpressionConverter.Convert(__workflow_lang);
                callPayload.Queries["timezone"] = Convert.ToString("UTC");
                if (__workflow_timezone != null)
                    callPayload.Queries["timezone"] = ExpressionConverter.Convert(__workflow_timezone);
                callPayload.Queries["include_links"] = Convert.ToString(false);
                if (__workflow_includeLinks != null)
                    callPayload.Queries["include_links"] = ExpressionConverter.Convert(__workflow_includeLinks);
                callPayload.Queries["include_app_metas"] = Convert.ToString(false);
                if (__workflow_includeAppMetas != null)
                    callPayload.Queries["include_app_metas"] = ExpressionConverter.Convert(__workflow_includeAppMetas);
                return new ApiConnectionAction<Dataset>(callPayload);
            });
        }

        [ConnectorOperation(Type = ConnectorType.ApiManagement, ConnectorName = "qataropendata")]
        public IBodyWorkflowAction<FacetResults, ApiConnectionActionConfiguration> ListCatalogFacets(Expression<Func<string>> facet = null, Expression<Func<string>> where = null, Expression<Func<string>> refine = null, Expression<Func<string>> exclude = null, Expression<Func<string>> timezone = null)
        {
            var __workflow_facet = WorkflowExpression.Compile(facet, nameof(facet), required: false);
            var __workflow_where = WorkflowExpression.Compile(where, nameof(where), required: false);
            var __workflow_refine = WorkflowExpression.Compile(refine, nameof(refine), required: false);
            var __workflow_exclude = WorkflowExpression.Compile(exclude, nameof(exclude), required: false);
            var __workflow_timezone = WorkflowExpression.Compile(timezone, nameof(timezone), required: false);
            return new DeferredBodyAction<FacetResults, ApiConnectionActionConfiguration>(() =>
            {
                var apiCallPath = "/catalog/facets";
                var apiCallHttpMethod = "get";
                var callPayload = new ApiConnectionActionInput(apiCallPath, apiCallHttpMethod, connectionId);
                if (__workflow_facet != null)
                    callPayload.Queries["facet"] = ExpressionConverter.Convert(__workflow_facet);
                if (__workflow_where != null)
                    callPayload.Queries["where"] = ExpressionConverter.Convert(__workflow_where);
                if (__workflow_refine != null)
                    callPayload.Queries["refine"] = ExpressionConverter.Convert(__workflow_refine);
                if (__workflow_exclude != null)
                    callPayload.Queries["exclude"] = ExpressionConverter.Convert(__workflow_exclude);
                callPayload.Queries["timezone"] = Convert.ToString("UTC");
                if (__workflow_timezone != null)
                    callPayload.Queries["timezone"] = ExpressionConverter.Convert(__workflow_timezone);
                return new ApiConnectionAction<FacetResults>(callPayload);
            });
        }

        [ConnectorOperation(Type = ConnectorType.ApiManagement, ConnectorName = "qataropendata")]
        public IBodyWorkflowAction<LinkResults, ApiConnectionActionConfiguration> ListCatalogExportFormats()
        {
            return new DeferredBodyAction<LinkResults, ApiConnectionActionConfiguration>(() =>
            {
                var apiCallPath = "/catalog/exports";
                var apiCallHttpMethod = "get";
                var callPayload = new ApiConnectionActionInput(apiCallPath, apiCallHttpMethod, connectionId);
                return new ApiConnectionAction<LinkResults>(callPayload);
            });
        }

        [ConnectorOperation(Type = ConnectorType.ApiManagement, ConnectorName = "qataropendata")]
        public IBodyWorkflowAction<string, ApiConnectionActionConfiguration> ExportCatalog(Expression<Func<ExportCatalogFormatInput>> format, Expression<Func<string>> where = null, Expression<Func<string>> select = null, Expression<Func<string>> orderBy = null, Expression<Func<string>> groupBy = null, Expression<Func<int>> limit = null, Expression<Func<int>> offset = null, Expression<Func<string>> refine = null, Expression<Func<string>> exclude = null, Expression<Func<LangInput>> lang = null, Expression<Func<string>> timezone = null, Expression<Func<DelimiterInput>> delimiter = null, Expression<Func<string>> listSeparator = null, Expression<Func<bool>> quoteAll = null, Expression<Func<bool>> withBom = null)
        {
            var __workflow_format = WorkflowExpression.Compile(format, nameof(format), required: true);
            var __workflow_where = WorkflowExpression.Compile(where, nameof(where), required: false);
            var __workflow_select = WorkflowExpression.Compile(select, nameof(select), required: false);
            var __workflow_orderBy = WorkflowExpression.Compile(orderBy, nameof(orderBy), required: false);
            var __workflow_groupBy = WorkflowExpression.Compile(groupBy, nameof(groupBy), required: false);
            var __workflow_limit = WorkflowExpression.Compile(limit, nameof(limit), required: false);
            var __workflow_offset = WorkflowExpression.Compile(offset, nameof(offset), required: false);
            var __workflow_refine = WorkflowExpression.Compile(refine, nameof(refine), required: false);
            var __workflow_exclude = WorkflowExpression.Compile(exclude, nameof(exclude), required: false);
            var __workflow_lang = WorkflowExpression.Compile(lang, nameof(lang), required: false);
            var __workflow_timezone = WorkflowExpression.Compile(timezone, nameof(timezone), required: false);
            var __workflow_delimiter = WorkflowExpression.Compile(delimiter, nameof(delimiter), required: false);
            var __workflow_listSeparator = WorkflowExpression.Compile(listSeparator, nameof(listSeparator), required: false);
            var __workflow_quoteAll = WorkflowExpression.Compile(quoteAll, nameof(quoteAll), required: false);
            var __workflow_withBom = WorkflowExpression.Compile(withBom, nameof(withBom), required: false);
            return new DeferredBodyAction<string, ApiConnectionActionConfiguration>(() =>
            {
                var apiCallPath = ExpressionConverter.Convert(WorkflowExpression.GeneratedPath("/catalog/exports/{0}", __workflow_format.WithUrlEncoding(1)));
                var apiCallHttpMethod = "get";
                var callPayload = new ApiConnectionActionInput(apiCallPath, apiCallHttpMethod, connectionId);
                if (__workflow_where != null)
                    callPayload.Queries["where"] = ExpressionConverter.Convert(__workflow_where);
                if (__workflow_select != null)
                    callPayload.Queries["select"] = ExpressionConverter.Convert(__workflow_select);
                if (__workflow_orderBy != null)
                    callPayload.Queries["order_by"] = ExpressionConverter.Convert(__workflow_orderBy);
                if (__workflow_groupBy != null)
                    callPayload.Queries["group_by"] = ExpressionConverter.Convert(__workflow_groupBy);
                callPayload.Queries["limit"] = Convert.ToString(-1);
                if (__workflow_limit != null)
                    callPayload.Queries["limit"] = ExpressionConverter.Convert(__workflow_limit);
                callPayload.Queries["offset"] = Convert.ToString(0);
                if (__workflow_offset != null)
                    callPayload.Queries["offset"] = ExpressionConverter.Convert(__workflow_offset);
                if (__workflow_refine != null)
                    callPayload.Queries["refine"] = ExpressionConverter.Convert(__workflow_refine);
                if (__workflow_exclude != null)
                    callPayload.Queries["exclude"] = ExpressionConverter.Convert(__workflow_exclude);
                if (__workflow_lang != null)
                    callPayload.Queries["lang"] = ExpressionConverter.Convert(__workflow_lang);
                callPayload.Queries["timezone"] = Convert.ToString("UTC");
                if (__workflow_timezone != null)
                    callPayload.Queries["timezone"] = ExpressionConverter.Convert(__workflow_timezone);
                callPayload.Queries["delimiter"] = Convert.ToString(";");
                if (__workflow_delimiter != null)
                    callPayload.Queries["delimiter"] = ExpressionConverter.Convert(__workflow_delimiter);
                callPayload.Queries["list_separator"] = Convert.ToString(",");
                if (__workflow_listSeparator != null)
                    callPayload.Queries["list_separator"] = ExpressionConverter.Convert(__workflow_listSeparator);
                callPayload.Queries["quote_all"] = Convert.ToString(false);
                if (__workflow_quoteAll != null)
                    callPayload.Queries["quote_all"] = ExpressionConverter.Convert(__workflow_quoteAll);
                callPayload.Queries["with_bom"] = Convert.ToString(true);
                if (__workflow_withBom != null)
                    callPayload.Queries["with_bom"] = ExpressionConverter.Convert(__workflow_withBom);
                return new ApiConnectionAction<string>(callPayload);
            });
        }

        [ConnectorOperation(Type = ConnectorType.ApiManagement, ConnectorName = "qataropendata")]
        public IBodyWorkflowAction<RecordResults, ApiConnectionActionConfiguration> ListRecords(Expression<Func<string>> datasetId, Expression<Func<string>> where = null, Expression<Func<int>> limit = null, Expression<Func<int>> offset = null, Expression<Func<string>> select = null, Expression<Func<string>> groupBy = null, Expression<Func<string>> orderBy = null, Expression<Func<string>> refine = null, Expression<Func<string>> exclude = null, Expression<Func<LangInput>> lang = null, Expression<Func<string>> timezone = null, Expression<Func<bool>> includeLinks = null, Expression<Func<bool>> includeAppMetas = null)
        {
            var __workflow_datasetId = WorkflowExpression.Compile(datasetId, nameof(datasetId), required: true);
            var __workflow_where = WorkflowExpression.Compile(where, nameof(where), required: false);
            var __workflow_limit = WorkflowExpression.Compile(limit, nameof(limit), required: false);
            var __workflow_offset = WorkflowExpression.Compile(offset, nameof(offset), required: false);
            var __workflow_select = WorkflowExpression.Compile(select, nameof(select), required: false);
            var __workflow_groupBy = WorkflowExpression.Compile(groupBy, nameof(groupBy), required: false);
            var __workflow_orderBy = WorkflowExpression.Compile(orderBy, nameof(orderBy), required: false);
            var __workflow_refine = WorkflowExpression.Compile(refine, nameof(refine), required: false);
            var __workflow_exclude = WorkflowExpression.Compile(exclude, nameof(exclude), required: false);
            var __workflow_lang = WorkflowExpression.Compile(lang, nameof(lang), required: false);
            var __workflow_timezone = WorkflowExpression.Compile(timezone, nameof(timezone), required: false);
            var __workflow_includeLinks = WorkflowExpression.Compile(includeLinks, nameof(includeLinks), required: false);
            var __workflow_includeAppMetas = WorkflowExpression.Compile(includeAppMetas, nameof(includeAppMetas), required: false);
            return new DeferredBodyAction<RecordResults, ApiConnectionActionConfiguration>(() =>
            {
                var apiCallPath = ExpressionConverter.Convert(WorkflowExpression.GeneratedPath("/catalog/datasets/{0}/records", __workflow_datasetId.WithUrlEncoding(1)));
                var apiCallHttpMethod = "get";
                var callPayload = new ApiConnectionActionInput(apiCallPath, apiCallHttpMethod, connectionId);
                if (__workflow_where != null)
                    callPayload.Queries["where"] = ExpressionConverter.Convert(__workflow_where);
                callPayload.Queries["limit"] = Convert.ToString(10);
                if (__workflow_limit != null)
                    callPayload.Queries["limit"] = ExpressionConverter.Convert(__workflow_limit);
                callPayload.Queries["offset"] = Convert.ToString(0);
                if (__workflow_offset != null)
                    callPayload.Queries["offset"] = ExpressionConverter.Convert(__workflow_offset);
                if (__workflow_select != null)
                    callPayload.Queries["select"] = ExpressionConverter.Convert(__workflow_select);
                if (__workflow_groupBy != null)
                    callPayload.Queries["group_by"] = ExpressionConverter.Convert(__workflow_groupBy);
                if (__workflow_orderBy != null)
                    callPayload.Queries["order_by"] = ExpressionConverter.Convert(__workflow_orderBy);
                if (__workflow_refine != null)
                    callPayload.Queries["refine"] = ExpressionConverter.Convert(__workflow_refine);
                if (__workflow_exclude != null)
                    callPayload.Queries["exclude"] = ExpressionConverter.Convert(__workflow_exclude);
                if (__workflow_lang != null)
                    callPayload.Queries["lang"] = ExpressionConverter.Convert(__workflow_lang);
                callPayload.Queries["timezone"] = Convert.ToString("UTC");
                if (__workflow_timezone != null)
                    callPayload.Queries["timezone"] = ExpressionConverter.Convert(__workflow_timezone);
                callPayload.Queries["include_links"] = Convert.ToString(false);
                if (__workflow_includeLinks != null)
                    callPayload.Queries["include_links"] = ExpressionConverter.Convert(__workflow_includeLinks);
                callPayload.Queries["include_app_metas"] = Convert.ToString(false);
                if (__workflow_includeAppMetas != null)
                    callPayload.Queries["include_app_metas"] = ExpressionConverter.Convert(__workflow_includeAppMetas);
                return new ApiConnectionAction<RecordResults>(callPayload);
            });
        }

        [ConnectorOperation(Type = ConnectorType.ApiManagement, ConnectorName = "qataropendata")]
        public IBodyWorkflowAction<Record, ApiConnectionActionConfiguration> GetRecord(Expression<Func<string>> datasetId, Expression<Func<string>> recordId, Expression<Func<string>> select = null, Expression<Func<LangInput>> lang = null, Expression<Func<string>> timezone = null)
        {
            var __workflow_datasetId = WorkflowExpression.Compile(datasetId, nameof(datasetId), required: true);
            var __workflow_recordId = WorkflowExpression.Compile(recordId, nameof(recordId), required: true);
            var __workflow_select = WorkflowExpression.Compile(select, nameof(select), required: false);
            var __workflow_lang = WorkflowExpression.Compile(lang, nameof(lang), required: false);
            var __workflow_timezone = WorkflowExpression.Compile(timezone, nameof(timezone), required: false);
            return new DeferredBodyAction<Record, ApiConnectionActionConfiguration>(() =>
            {
                var apiCallPath = ExpressionConverter.Convert(WorkflowExpression.GeneratedPath("/catalog/datasets/{0}/records/{1}", __workflow_datasetId.WithUrlEncoding(1), __workflow_recordId.WithUrlEncoding(1)));
                var apiCallHttpMethod = "get";
                var callPayload = new ApiConnectionActionInput(apiCallPath, apiCallHttpMethod, connectionId);
                if (__workflow_select != null)
                    callPayload.Queries["select"] = ExpressionConverter.Convert(__workflow_select);
                if (__workflow_lang != null)
                    callPayload.Queries["lang"] = ExpressionConverter.Convert(__workflow_lang);
                callPayload.Queries["timezone"] = Convert.ToString("UTC");
                if (__workflow_timezone != null)
                    callPayload.Queries["timezone"] = ExpressionConverter.Convert(__workflow_timezone);
                return new ApiConnectionAction<Record>(callPayload);
            });
        }

        [ConnectorOperation(Type = ConnectorType.ApiManagement, ConnectorName = "qataropendata")]
        public IBodyWorkflowAction<FacetResults, ApiConnectionActionConfiguration> ListDatasetFacets(Expression<Func<string>> datasetId, Expression<Func<string>> facet = null, Expression<Func<string>> where = null, Expression<Func<string>> refine = null, Expression<Func<string>> exclude = null, Expression<Func<LangInput>> lang = null, Expression<Func<string>> timezone = null)
        {
            var __workflow_datasetId = WorkflowExpression.Compile(datasetId, nameof(datasetId), required: true);
            var __workflow_facet = WorkflowExpression.Compile(facet, nameof(facet), required: false);
            var __workflow_where = WorkflowExpression.Compile(where, nameof(where), required: false);
            var __workflow_refine = WorkflowExpression.Compile(refine, nameof(refine), required: false);
            var __workflow_exclude = WorkflowExpression.Compile(exclude, nameof(exclude), required: false);
            var __workflow_lang = WorkflowExpression.Compile(lang, nameof(lang), required: false);
            var __workflow_timezone = WorkflowExpression.Compile(timezone, nameof(timezone), required: false);
            return new DeferredBodyAction<FacetResults, ApiConnectionActionConfiguration>(() =>
            {
                var apiCallPath = ExpressionConverter.Convert(WorkflowExpression.GeneratedPath("/catalog/datasets/{0}/facets", __workflow_datasetId.WithUrlEncoding(1)));
                var apiCallHttpMethod = "get";
                var callPayload = new ApiConnectionActionInput(apiCallPath, apiCallHttpMethod, connectionId);
                if (__workflow_facet != null)
                    callPayload.Queries["facet"] = ExpressionConverter.Convert(__workflow_facet);
                if (__workflow_where != null)
                    callPayload.Queries["where"] = ExpressionConverter.Convert(__workflow_where);
                if (__workflow_refine != null)
                    callPayload.Queries["refine"] = ExpressionConverter.Convert(__workflow_refine);
                if (__workflow_exclude != null)
                    callPayload.Queries["exclude"] = ExpressionConverter.Convert(__workflow_exclude);
                if (__workflow_lang != null)
                    callPayload.Queries["lang"] = ExpressionConverter.Convert(__workflow_lang);
                callPayload.Queries["timezone"] = Convert.ToString("UTC");
                if (__workflow_timezone != null)
                    callPayload.Queries["timezone"] = ExpressionConverter.Convert(__workflow_timezone);
                return new ApiConnectionAction<FacetResults>(callPayload);
            });
        }

        [ConnectorOperation(Type = ConnectorType.ApiManagement, ConnectorName = "qataropendata")]
        public IBodyWorkflowAction<AttachmentResults, ApiConnectionActionConfiguration> ListDatasetAttachments(Expression<Func<string>> datasetId)
        {
            var __workflow_datasetId = WorkflowExpression.Compile(datasetId, nameof(datasetId), required: true);
            return new DeferredBodyAction<AttachmentResults, ApiConnectionActionConfiguration>(() =>
            {
                var apiCallPath = ExpressionConverter.Convert(WorkflowExpression.GeneratedPath("/catalog/datasets/{0}/attachments", __workflow_datasetId.WithUrlEncoding(1)));
                var apiCallHttpMethod = "get";
                var callPayload = new ApiConnectionActionInput(apiCallPath, apiCallHttpMethod, connectionId);
                return new ApiConnectionAction<AttachmentResults>(callPayload);
            });
        }

        [ConnectorOperation(Type = ConnectorType.ApiManagement, ConnectorName = "qataropendata")]
        public IBodyWorkflowAction<LinkResults, ApiConnectionActionConfiguration> ListDatasetExportFormats(Expression<Func<string>> datasetId)
        {
            var __workflow_datasetId = WorkflowExpression.Compile(datasetId, nameof(datasetId), required: true);
            return new DeferredBodyAction<LinkResults, ApiConnectionActionConfiguration>(() =>
            {
                var apiCallPath = ExpressionConverter.Convert(WorkflowExpression.GeneratedPath("/catalog/datasets/{0}/exports", __workflow_datasetId.WithUrlEncoding(1)));
                var apiCallHttpMethod = "get";
                var callPayload = new ApiConnectionActionInput(apiCallPath, apiCallHttpMethod, connectionId);
                return new ApiConnectionAction<LinkResults>(callPayload);
            });
        }

        [ConnectorOperation(Type = ConnectorType.ApiManagement, ConnectorName = "qataropendata")]
        public IBodyWorkflowAction<string, ApiConnectionActionConfiguration> ExportRecords(Expression<Func<string>> datasetId, Expression<Func<ExportRecordsFormatInput>> format, Expression<Func<string>> where = null, Expression<Func<string>> select = null, Expression<Func<string>> orderBy = null, Expression<Func<string>> groupBy = null, Expression<Func<int>> limit = null, Expression<Func<string>> refine = null, Expression<Func<string>> exclude = null, Expression<Func<LangInput>> lang = null, Expression<Func<string>> timezone = null, Expression<Func<bool>> useLabels = null, Expression<Func<int>> epsg = null, Expression<Func<DelimiterInput>> delimiter = null, Expression<Func<string>> listSeparator = null, Expression<Func<bool>> quoteAll = null, Expression<Func<bool>> withBom = null)
        {
            var __workflow_datasetId = WorkflowExpression.Compile(datasetId, nameof(datasetId), required: true);
            var __workflow_format = WorkflowExpression.Compile(format, nameof(format), required: true);
            var __workflow_where = WorkflowExpression.Compile(where, nameof(where), required: false);
            var __workflow_select = WorkflowExpression.Compile(select, nameof(select), required: false);
            var __workflow_orderBy = WorkflowExpression.Compile(orderBy, nameof(orderBy), required: false);
            var __workflow_groupBy = WorkflowExpression.Compile(groupBy, nameof(groupBy), required: false);
            var __workflow_limit = WorkflowExpression.Compile(limit, nameof(limit), required: false);
            var __workflow_refine = WorkflowExpression.Compile(refine, nameof(refine), required: false);
            var __workflow_exclude = WorkflowExpression.Compile(exclude, nameof(exclude), required: false);
            var __workflow_lang = WorkflowExpression.Compile(lang, nameof(lang), required: false);
            var __workflow_timezone = WorkflowExpression.Compile(timezone, nameof(timezone), required: false);
            var __workflow_useLabels = WorkflowExpression.Compile(useLabels, nameof(useLabels), required: false);
            var __workflow_epsg = WorkflowExpression.Compile(epsg, nameof(epsg), required: false);
            var __workflow_delimiter = WorkflowExpression.Compile(delimiter, nameof(delimiter), required: false);
            var __workflow_listSeparator = WorkflowExpression.Compile(listSeparator, nameof(listSeparator), required: false);
            var __workflow_quoteAll = WorkflowExpression.Compile(quoteAll, nameof(quoteAll), required: false);
            var __workflow_withBom = WorkflowExpression.Compile(withBom, nameof(withBom), required: false);
            return new DeferredBodyAction<string, ApiConnectionActionConfiguration>(() =>
            {
                var apiCallPath = ExpressionConverter.Convert(WorkflowExpression.GeneratedPath("/catalog/datasets/{0}/exports/{1}", __workflow_datasetId.WithUrlEncoding(1), __workflow_format.WithUrlEncoding(1)));
                var apiCallHttpMethod = "get";
                var callPayload = new ApiConnectionActionInput(apiCallPath, apiCallHttpMethod, connectionId);
                if (__workflow_where != null)
                    callPayload.Queries["where"] = ExpressionConverter.Convert(__workflow_where);
                if (__workflow_select != null)
                    callPayload.Queries["select"] = ExpressionConverter.Convert(__workflow_select);
                if (__workflow_orderBy != null)
                    callPayload.Queries["order_by"] = ExpressionConverter.Convert(__workflow_orderBy);
                if (__workflow_groupBy != null)
                    callPayload.Queries["group_by"] = ExpressionConverter.Convert(__workflow_groupBy);
                callPayload.Queries["limit"] = Convert.ToString(-1);
                if (__workflow_limit != null)
                    callPayload.Queries["limit"] = ExpressionConverter.Convert(__workflow_limit);
                if (__workflow_refine != null)
                    callPayload.Queries["refine"] = ExpressionConverter.Convert(__workflow_refine);
                if (__workflow_exclude != null)
                    callPayload.Queries["exclude"] = ExpressionConverter.Convert(__workflow_exclude);
                if (__workflow_lang != null)
                    callPayload.Queries["lang"] = ExpressionConverter.Convert(__workflow_lang);
                callPayload.Queries["timezone"] = Convert.ToString("UTC");
                if (__workflow_timezone != null)
                    callPayload.Queries["timezone"] = ExpressionConverter.Convert(__workflow_timezone);
                callPayload.Queries["use_labels"] = Convert.ToString(false);
                if (__workflow_useLabels != null)
                    callPayload.Queries["use_labels"] = ExpressionConverter.Convert(__workflow_useLabels);
                callPayload.Queries["epsg"] = Convert.ToString(4326);
                if (__workflow_epsg != null)
                    callPayload.Queries["epsg"] = ExpressionConverter.Convert(__workflow_epsg);
                callPayload.Queries["delimiter"] = Convert.ToString(";");
                if (__workflow_delimiter != null)
                    callPayload.Queries["delimiter"] = ExpressionConverter.Convert(__workflow_delimiter);
                callPayload.Queries["list_separator"] = Convert.ToString(",");
                if (__workflow_listSeparator != null)
                    callPayload.Queries["list_separator"] = ExpressionConverter.Convert(__workflow_listSeparator);
                callPayload.Queries["quote_all"] = Convert.ToString(false);
                if (__workflow_quoteAll != null)
                    callPayload.Queries["quote_all"] = ExpressionConverter.Convert(__workflow_quoteAll);
                callPayload.Queries["with_bom"] = Convert.ToString(true);
                if (__workflow_withBom != null)
                    callPayload.Queries["with_bom"] = ExpressionConverter.Convert(__workflow_withBom);
                return new ApiConnectionAction<string>(callPayload);
            });
        }
    }

    public class QataropendataTriggers([ConnectionName] string connectionId)
    {
    }

    public class DatasetResults
    {
        [JsonProperty("total_count")]
        public int TotalCount { get; set; }

        [JsonProperty("results")]
        public Dataset[] Datasets { get; set; }

        [JsonProperty("_links")]
        public Link[] Links { get; set; }
    }

    public class Dataset
    {
        [JsonProperty("dataset_id")]
        public string DatasetId { get; set; }

        [JsonProperty("dataset_uid")]
        public string DatasetUid { get; set; }

        [JsonProperty("has_records")]
        public bool HasRecords { get; set; }

        [JsonProperty("data_visible")]
        public bool DataVisible { get; set; }

        [JsonProperty("visibility")]
        public string Visibility { get; set; }

        [JsonProperty("features")]
        public string[] Features { get; set; }

        [JsonProperty("metas")]
        public DatasetMetadataContainer Metas { get; set; }

        [JsonProperty("fields")]
        public DatasetField[] Fields { get; set; }

        [JsonProperty("attachments")]
        public DatasetAttachment[] Attachments { get; set; }

        [JsonProperty("alternative_exports")]
        public JToken[] AlternativeExports { get; set; }

        [JsonProperty("_links")]
        public Link[] Links { get; set; }
    }

    public class DatasetMetadataContainer
    {
        [JsonProperty("default")]
        public DatasetMetadata Default { get; set; }
    }

    public class DatasetMetadata
    {
        [JsonProperty("title")]
        public string Title { get; set; }

        [JsonProperty("title_en")]
        public string TitleEnglish { get; set; }

        [JsonProperty("title_ar")]
        public string TitleArabic { get; set; }

        [JsonProperty("description")]
        public string Description { get; set; }

        [JsonProperty("description_en")]
        public string DescriptionEnglish { get; set; }

        [JsonProperty("description_ar")]
        public string DescriptionArabic { get; set; }

        [JsonProperty("publisher")]
        public string Publisher { get; set; }

        [JsonProperty("publisher_en")]
        public string PublisherEnglish { get; set; }

        [JsonProperty("publisher_ar")]
        public string PublisherArabic { get; set; }

        [JsonProperty("theme")]
        public string[] Themes { get; set; }

        [JsonProperty("theme_en")]
        public string[] ThemesEnglish { get; set; }

        [JsonProperty("theme_ar")]
        public string[] ThemesArabic { get; set; }

        [JsonProperty("keyword")]
        public string[] Keywords { get; set; }

        [JsonProperty("keyword_en")]
        public string[] KeywordsEnglish { get; set; }

        [JsonProperty("keyword_ar")]
        public string[] KeywordsArabic { get; set; }

        [JsonProperty("license")]
        public string Licence { get; set; }

        [JsonProperty("license_en")]
        public string LicenceEnglish { get; set; }

        [JsonProperty("license_ar")]
        public string LicenceArabic { get; set; }

        [JsonProperty("license_url")]
        public string LicenceUrl { get; set; }

        [JsonProperty("license_url_en")]
        public string LicenceUrlEnglish { get; set; }

        [JsonProperty("license_url_ar")]
        public string LicenceUrlArabic { get; set; }

        [JsonProperty("language")]
        public string Language { get; set; }

        [JsonProperty("metadata_languages")]
        public string[] MetadataLanguages { get; set; }

        [JsonProperty("timezone")]
        public string Timezone { get; set; }

        [JsonProperty("modified")]
        public string LastModified { get; set; }

        [JsonProperty("data_processed")]
        public string DataProcessed { get; set; }

        [JsonProperty("metadata_processed")]
        public string MetadataProcessed { get; set; }

        [JsonProperty("records_count")]
        public int RecordCount { get; set; }

        [JsonProperty("update_frequency")]
        public string UpdateFrequency { get; set; }

        [JsonProperty("geographic_reference")]
        public string[] GeographicReference { get; set; }

        [JsonProperty("territory")]
        public string[] Territory { get; set; }

        [JsonProperty("geometry_types")]
        public string[] GeometryTypes { get; set; }

        [JsonProperty("references")]
        public string References { get; set; }

        [JsonProperty("attributions")]
        public string[] Attributions { get; set; }

        [JsonProperty("source_domain")]
        public string SourceDomain { get; set; }

        [JsonProperty("federated")]
        public bool Federated { get; set; }
    }

    public class DatasetField
    {
        [JsonProperty("name")]
        public string FieldName { get; set; }

        [JsonProperty("label")]
        public string FieldLabel { get; set; }

        [JsonProperty("label_en")]
        public string FieldLabelEnglish { get; set; }

        [JsonProperty("label_ar")]
        public string FieldLabelArabic { get; set; }

        [JsonProperty("type")]
        public string FieldType { get; set; }

        [JsonProperty("description")]
        public string FieldDescription { get; set; }

        [JsonProperty("description_en")]
        public string FieldDescriptionEnglish { get; set; }

        [JsonProperty("description_ar")]
        public string FieldDescriptionArabic { get; set; }

        [JsonProperty("annotations")]
        public JToken FieldAnnotations { get; set; }
    }

    public class DatasetAttachment
    {
        [JsonProperty("id")]
        public string AttachmentId { get; set; }

        [JsonProperty("title")]
        public string Title { get; set; }

        [JsonProperty("url")]
        public string Url { get; set; }

        [JsonProperty("mimetype")]
        public string MediaType { get; set; }
    }

    public class Link
    {
        [JsonProperty("rel")]
        public string Relation { get; set; }

        [JsonProperty("href")]
        public string Url { get; set; }
    }

    [Newtonsoft.Json.JsonConverter(typeof(Newtonsoft.Json.Converters.StringEnumConverter))]
    public enum LangInput
    {
        [EnumMember(Value = "en")]
        En,
        [EnumMember(Value = "fr")]
        Fr,
        [EnumMember(Value = "nl")]
        Nl,
        [EnumMember(Value = "pt")]
        Pt,
        [EnumMember(Value = "it")]
        It,
        [EnumMember(Value = "ar")]
        Ar,
        [EnumMember(Value = "de")]
        De,
        [EnumMember(Value = "es")]
        Es,
        [EnumMember(Value = "ca")]
        Ca,
        [EnumMember(Value = "eu")]
        Eu,
        [EnumMember(Value = "sv")]
        Sv
    }

    public class FacetResults
    {
        [JsonProperty("facets")]
        public Facet[] Facets { get; set; }

        [JsonProperty("links")]
        public Link[] Links { get; set; }
    }

    public class Facet
    {
        [JsonProperty("name")]
        public string FacetName { get; set; }

        [JsonProperty("facets")]
        public FacetValue[] Values { get; set; }
    }

    public class FacetValue
    {
        [JsonProperty("name")]
        public string Name { get; set; }

        [JsonProperty("value")]
        public string Value { get; set; }

        [JsonProperty("count")]
        public int Count { get; set; }

        [JsonProperty("state")]
        public string State { get; set; }
    }

    public class LinkResults
    {
        [JsonProperty("links")]
        public Link[] Links { get; set; }
    }

    [Newtonsoft.Json.JsonConverter(typeof(Newtonsoft.Json.Converters.StringEnumConverter))]
    public enum ExportCatalogFormatInput
    {
        [EnumMember(Value = "json")]
        Json,
        [EnumMember(Value = "csv")]
        Csv,
        [EnumMember(Value = "xlsx")]
        Xlsx,
        [EnumMember(Value = "rdf")]
        Rdf,
        [EnumMember(Value = "ttl")]
        Ttl,
        [EnumMember(Value = "data.json")]
        DataJson,
        [EnumMember(Value = "rss")]
        Rss,
        [EnumMember(Value = "dcat")]
        Dcat,
        [EnumMember(Value = "dcat_ap_ch")]
        DcatApCh,
        [EnumMember(Value = "dcat_ap_de")]
        DcatApDe,
        [EnumMember(Value = "dcat_ap_se")]
        DcatApSe,
        [EnumMember(Value = "dcat_ap_sp")]
        DcatApSp,
        [EnumMember(Value = "dcat_ap_it")]
        DcatApIt,
        [EnumMember(Value = "dcat_ap_vl")]
        DcatApVl,
        [EnumMember(Value = "dcat_ap_benap")]
        DcatApBenap,
        [EnumMember(Value = "dublin_core")]
        DublinCore
    }

    [Newtonsoft.Json.JsonConverter(typeof(Newtonsoft.Json.Converters.StringEnumConverter))]
    public enum DelimiterInput
    {
        [EnumMember(Value = ";")]
        Unnamed3,
        [EnumMember(Value = ",")]
        Unnamed2,
        [EnumMember(Value = "\t")]
        Unnamed,
        [EnumMember(Value = "|")]
        Unnamed4
    }

    public class RecordResults
    {
        [JsonProperty("total_count")]
        public int TotalCount { get; set; }

        [JsonProperty("results")]
        public Record[] Records { get; set; }

        [JsonProperty("_links")]
        public Link[] Links { get; set; }
    }

    public class Record
    {
        [JsonProperty("_links")]
        public Link[] Links { get; set; }
    }

    public class AttachmentResults
    {
        [JsonProperty("attachments")]
        public Attachment[] Attachments { get; set; }

        [JsonProperty("links")]
        public Link[] Links { get; set; }
    }

    public class Attachment
    {
        [JsonProperty("href")]
        public string DownloadUrl { get; set; }

        [JsonProperty("metas")]
        public AttachmentMetadata Metas { get; set; }
    }

    public class AttachmentMetadata
    {
        [JsonProperty("id")]
        public string AttachmentId { get; set; }

        [JsonProperty("title")]
        public string Title { get; set; }

        [JsonProperty("url")]
        public string Url { get; set; }

        [JsonProperty("mime-type")]
        public string MediaType { get; set; }
    }

    [Newtonsoft.Json.JsonConverter(typeof(Newtonsoft.Json.Converters.StringEnumConverter))]
    public enum ExportRecordsFormatInput
    {
        [EnumMember(Value = "json")]
        Json,
        [EnumMember(Value = "geojson")]
        Geojson,
        [EnumMember(Value = "shp")]
        Shp,
        [EnumMember(Value = "csv")]
        Csv,
        [EnumMember(Value = "xlsx")]
        Xlsx,
        [EnumMember(Value = "parquet")]
        Parquet,
        [EnumMember(Value = "kml")]
        Kml,
        [EnumMember(Value = "fgb")]
        Fgb,
        [EnumMember(Value = "gpx")]
        Gpx,
        [EnumMember(Value = "jsonl")]
        Jsonl,
        [EnumMember(Value = "jsonld")]
        Jsonld,
        [EnumMember(Value = "ov2")]
        Ov2,
        [EnumMember(Value = "rdfxml")]
        Rdfxml,
        [EnumMember(Value = "turtle")]
        Turtle,
        [EnumMember(Value = "n3")]
        N3
    }
}

namespace Microsoft.Azure.Workflows.Sdk
{
    using Microsoft.Azure.Workflows.Sdk.Connectors.Qataropendata;

    public partial class WorkflowManagedActions
    {
        public QataropendataActions Qataropendata(string connectionId) => new QataropendataActions(connectionId);
    }

    public partial class WorkflowManagedTriggers
    {
        public QataropendataTriggers Qataropendata(string connectionId) => new QataropendataTriggers(connectionId);
    }
}