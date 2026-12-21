//------------------------------------------------------------
// Copyright (c) Microsoft Corporation.  All rights reserved.
//------------------------------------------------------------

namespace Microsoft.Azure.Workflows.Sdk.Connectors.Palestineopendata
{
    using System.Linq.Expressions;
    using Microsoft.Azure.Workflows.Sdk.Expressions;
    using System.Runtime.Serialization;
    using Newtonsoft.Json;
    using Newtonsoft.Json.Linq;

    public class PalestineopendataActions([ConnectionName] string connectionId)
    {
        [ConnectorOperation(Type = ConnectorType.ApiManagement, ConnectorName = "palestineopendata")]
        public IBodyWorkflowAction<SearchDatasetsResponse, ApiConnectionActionConfiguration> SearchDatasets(Expression<Func<string>> q = null, Expression<Func<string>> fq = null, Expression<Func<string>> sort = null, Expression<Func<int>> rows = null, Expression<Func<int>> start = null)
        {
            var __workflow_q = WorkflowExpression.Compile(q, nameof(q), required: false);
            var __workflow_fq = WorkflowExpression.Compile(fq, nameof(fq), required: false);
            var __workflow_sort = WorkflowExpression.Compile(sort, nameof(sort), required: false);
            var __workflow_rows = WorkflowExpression.Compile(rows, nameof(rows), required: false);
            var __workflow_start = WorkflowExpression.Compile(start, nameof(start), required: false);
            return new DeferredBodyAction<SearchDatasetsResponse, ApiConnectionActionConfiguration>(() =>
            {
                var apiCallPath = "/package_search";
                var apiCallHttpMethod = "get";
                var callPayload = new ApiConnectionActionInput(apiCallPath, apiCallHttpMethod, connectionId);
                if (__workflow_q != null)
                    callPayload.Queries["q"] = ExpressionConverter.Convert(__workflow_q);
                if (__workflow_fq != null)
                    callPayload.Queries["fq"] = ExpressionConverter.Convert(__workflow_fq);
                if (__workflow_sort != null)
                    callPayload.Queries["sort"] = ExpressionConverter.Convert(__workflow_sort);
                callPayload.Queries["rows"] = Convert.ToString(20);
                if (__workflow_rows != null)
                    callPayload.Queries["rows"] = ExpressionConverter.Convert(__workflow_rows);
                if (__workflow_start != null)
                    callPayload.Queries["start"] = ExpressionConverter.Convert(__workflow_start);
                return new ApiConnectionAction<SearchDatasetsResponse>(callPayload);
            });
        }

        [ConnectorOperation(Type = ConnectorType.ApiManagement, ConnectorName = "palestineopendata")]
        public IBodyWorkflowAction<SearchDatasetsResponse, ApiConnectionActionConfiguration> SearchDatasetsAdvanced(Expression<Func<SearchDatasetsAdvancedBodyInput>> body)
        {
            var __workflow_body = WorkflowExpression.Compile(body, nameof(body), required: true);
            return new DeferredBodyAction<SearchDatasetsResponse, ApiConnectionActionConfiguration>(() =>
            {
                var apiCallPath = "/package_search";
                var apiCallHttpMethod = "post";
                var callPayload = new ApiConnectionActionInput(apiCallPath, apiCallHttpMethod, connectionId);
                callPayload.Body = ExpressionConverter.ConvertO(__workflow_body);
                return new ApiConnectionAction<SearchDatasetsResponse>(callPayload);
            });
        }

        [ConnectorOperation(Type = ConnectorType.ApiManagement, ConnectorName = "palestineopendata")]
        public IBodyWorkflowAction<DatasetResponse, ApiConnectionActionConfiguration> GetDataset(Expression<Func<string>> id)
        {
            var __workflow_id = WorkflowExpression.Compile(id, nameof(id), required: true);
            return new DeferredBodyAction<DatasetResponse, ApiConnectionActionConfiguration>(() =>
            {
                var apiCallPath = "/package_show";
                var apiCallHttpMethod = "get";
                var callPayload = new ApiConnectionActionInput(apiCallPath, apiCallHttpMethod, connectionId);
                callPayload.Queries["id"] = ExpressionConverter.Convert(__workflow_id);
                return new ApiConnectionAction<DatasetResponse>(callPayload);
            });
        }

        [ConnectorOperation(Type = ConnectorType.ApiManagement, ConnectorName = "palestineopendata")]
        public IBodyWorkflowAction<NameListResponse, ApiConnectionActionConfiguration> ListDatasetNames()
        {
            return new DeferredBodyAction<NameListResponse, ApiConnectionActionConfiguration>(() =>
            {
                var apiCallPath = "/package_list";
                var apiCallHttpMethod = "get";
                var callPayload = new ApiConnectionActionInput(apiCallPath, apiCallHttpMethod, connectionId);
                return new ApiConnectionAction<NameListResponse>(callPayload);
            });
        }

        [ConnectorOperation(Type = ConnectorType.ApiManagement, ConnectorName = "palestineopendata")]
        public IBodyWorkflowAction<DatasetSuggestionListResponse, ApiConnectionActionConfiguration> SearchDatasetSuggestions(Expression<Func<string>> q, Expression<Func<int>> limit = null)
        {
            var __workflow_q = WorkflowExpression.Compile(q, nameof(q), required: true);
            var __workflow_limit = WorkflowExpression.Compile(limit, nameof(limit), required: false);
            return new DeferredBodyAction<DatasetSuggestionListResponse, ApiConnectionActionConfiguration>(() =>
            {
                var apiCallPath = "/package_autocomplete";
                var apiCallHttpMethod = "get";
                var callPayload = new ApiConnectionActionInput(apiCallPath, apiCallHttpMethod, connectionId);
                callPayload.Queries["q"] = ExpressionConverter.Convert(__workflow_q);
                if (__workflow_limit != null)
                    callPayload.Queries["limit"] = ExpressionConverter.Convert(__workflow_limit);
                return new ApiConnectionAction<DatasetSuggestionListResponse>(callPayload);
            });
        }

        [ConnectorOperation(Type = ConnectorType.ApiManagement, ConnectorName = "palestineopendata")]
        public IBodyWorkflowAction<NameListResponse, ApiConnectionActionConfiguration> ListOrganizations()
        {
            return new DeferredBodyAction<NameListResponse, ApiConnectionActionConfiguration>(() =>
            {
                var apiCallPath = "/organization_list";
                var apiCallHttpMethod = "get";
                var callPayload = new ApiConnectionActionInput(apiCallPath, apiCallHttpMethod, connectionId);
                return new ApiConnectionAction<NameListResponse>(callPayload);
            });
        }

        [ConnectorOperation(Type = ConnectorType.ApiManagement, ConnectorName = "palestineopendata")]
        public IBodyWorkflowAction<OrganizationResponse, ApiConnectionActionConfiguration> GetOrganization(Expression<Func<string>> id)
        {
            var __workflow_id = WorkflowExpression.Compile(id, nameof(id), required: true);
            return new DeferredBodyAction<OrganizationResponse, ApiConnectionActionConfiguration>(() =>
            {
                var apiCallPath = "/organization_show";
                var apiCallHttpMethod = "get";
                var callPayload = new ApiConnectionActionInput(apiCallPath, apiCallHttpMethod, connectionId);
                callPayload.Queries["id"] = ExpressionConverter.Convert(__workflow_id);
                return new ApiConnectionAction<OrganizationResponse>(callPayload);
            });
        }

        [ConnectorOperation(Type = ConnectorType.ApiManagement, ConnectorName = "palestineopendata")]
        public IBodyWorkflowAction<OrganizationSuggestionListResponse, ApiConnectionActionConfiguration> SearchOrganizationSuggestions(Expression<Func<string>> q, Expression<Func<int>> limit = null)
        {
            var __workflow_q = WorkflowExpression.Compile(q, nameof(q), required: true);
            var __workflow_limit = WorkflowExpression.Compile(limit, nameof(limit), required: false);
            return new DeferredBodyAction<OrganizationSuggestionListResponse, ApiConnectionActionConfiguration>(() =>
            {
                var apiCallPath = "/organization_autocomplete";
                var apiCallHttpMethod = "get";
                var callPayload = new ApiConnectionActionInput(apiCallPath, apiCallHttpMethod, connectionId);
                callPayload.Queries["q"] = ExpressionConverter.Convert(__workflow_q);
                if (__workflow_limit != null)
                    callPayload.Queries["limit"] = ExpressionConverter.Convert(__workflow_limit);
                return new ApiConnectionAction<OrganizationSuggestionListResponse>(callPayload);
            });
        }

        [ConnectorOperation(Type = ConnectorType.ApiManagement, ConnectorName = "palestineopendata")]
        public IBodyWorkflowAction<ResourceResponse, ApiConnectionActionConfiguration> GetResource(Expression<Func<string>> id)
        {
            var __workflow_id = WorkflowExpression.Compile(id, nameof(id), required: true);
            return new DeferredBodyAction<ResourceResponse, ApiConnectionActionConfiguration>(() =>
            {
                var apiCallPath = "/resource_show";
                var apiCallHttpMethod = "get";
                var callPayload = new ApiConnectionActionInput(apiCallPath, apiCallHttpMethod, connectionId);
                callPayload.Queries["id"] = ExpressionConverter.Convert(__workflow_id);
                return new ApiConnectionAction<ResourceResponse>(callPayload);
            });
        }

        [ConnectorOperation(Type = ConnectorType.ApiManagement, ConnectorName = "palestineopendata")]
        public IBodyWorkflowAction<SearchResourcesResponse, ApiConnectionActionConfiguration> SearchResources(Expression<Func<string>> query, Expression<Func<string>> orderBy = null, Expression<Func<int>> limit = null, Expression<Func<int>> offset = null)
        {
            var __workflow_query = WorkflowExpression.Compile(query, nameof(query), required: true);
            var __workflow_orderBy = WorkflowExpression.Compile(orderBy, nameof(orderBy), required: false);
            var __workflow_limit = WorkflowExpression.Compile(limit, nameof(limit), required: false);
            var __workflow_offset = WorkflowExpression.Compile(offset, nameof(offset), required: false);
            return new DeferredBodyAction<SearchResourcesResponse, ApiConnectionActionConfiguration>(() =>
            {
                var apiCallPath = "/resource_search";
                var apiCallHttpMethod = "get";
                var callPayload = new ApiConnectionActionInput(apiCallPath, apiCallHttpMethod, connectionId);
                callPayload.Queries["query"] = ExpressionConverter.Convert(__workflow_query);
                if (__workflow_orderBy != null)
                    callPayload.Queries["order_by"] = ExpressionConverter.Convert(__workflow_orderBy);
                if (__workflow_limit != null)
                    callPayload.Queries["limit"] = ExpressionConverter.Convert(__workflow_limit);
                if (__workflow_offset != null)
                    callPayload.Queries["offset"] = ExpressionConverter.Convert(__workflow_offset);
                return new ApiConnectionAction<SearchResourcesResponse>(callPayload);
            });
        }

        [ConnectorOperation(Type = ConnectorType.ApiManagement, ConnectorName = "palestineopendata")]
        public IBodyWorkflowAction<ResourceViewListResponse, ApiConnectionActionConfiguration> ListResourceViews(Expression<Func<string>> id)
        {
            var __workflow_id = WorkflowExpression.Compile(id, nameof(id), required: true);
            return new DeferredBodyAction<ResourceViewListResponse, ApiConnectionActionConfiguration>(() =>
            {
                var apiCallPath = "/resource_view_list";
                var apiCallHttpMethod = "get";
                var callPayload = new ApiConnectionActionInput(apiCallPath, apiCallHttpMethod, connectionId);
                callPayload.Queries["id"] = ExpressionConverter.Convert(__workflow_id);
                return new ApiConnectionAction<ResourceViewListResponse>(callPayload);
            });
        }

        [ConnectorOperation(Type = ConnectorType.ApiManagement, ConnectorName = "palestineopendata")]
        public IBodyWorkflowAction<DatastoreSearchResponse, ApiConnectionActionConfiguration> SearchDatastoreRecords(Expression<Func<string>> resourceId, Expression<Func<string>> q = null, Expression<Func<string>> filters = null, Expression<Func<string>> fields = null, Expression<Func<string>> sort = null, Expression<Func<bool>> distinct = null, Expression<Func<bool>> plain = null, Expression<Func<int>> limit = null, Expression<Func<int>> offset = null, Expression<Func<bool>> includeTotal = null)
        {
            var __workflow_resourceId = WorkflowExpression.Compile(resourceId, nameof(resourceId), required: true);
            var __workflow_q = WorkflowExpression.Compile(q, nameof(q), required: false);
            var __workflow_filters = WorkflowExpression.Compile(filters, nameof(filters), required: false);
            var __workflow_fields = WorkflowExpression.Compile(fields, nameof(fields), required: false);
            var __workflow_sort = WorkflowExpression.Compile(sort, nameof(sort), required: false);
            var __workflow_distinct = WorkflowExpression.Compile(distinct, nameof(distinct), required: false);
            var __workflow_plain = WorkflowExpression.Compile(plain, nameof(plain), required: false);
            var __workflow_limit = WorkflowExpression.Compile(limit, nameof(limit), required: false);
            var __workflow_offset = WorkflowExpression.Compile(offset, nameof(offset), required: false);
            var __workflow_includeTotal = WorkflowExpression.Compile(includeTotal, nameof(includeTotal), required: false);
            return new DeferredBodyAction<DatastoreSearchResponse, ApiConnectionActionConfiguration>(() =>
            {
                var apiCallPath = "/datastore_search";
                var apiCallHttpMethod = "get";
                var callPayload = new ApiConnectionActionInput(apiCallPath, apiCallHttpMethod, connectionId);
                callPayload.Queries["resource_id"] = ExpressionConverter.Convert(__workflow_resourceId);
                if (__workflow_q != null)
                    callPayload.Queries["q"] = ExpressionConverter.Convert(__workflow_q);
                if (__workflow_filters != null)
                    callPayload.Queries["filters"] = ExpressionConverter.Convert(__workflow_filters);
                if (__workflow_fields != null)
                    callPayload.Queries["fields"] = ExpressionConverter.Convert(__workflow_fields);
                if (__workflow_sort != null)
                    callPayload.Queries["sort"] = ExpressionConverter.Convert(__workflow_sort);
                if (__workflow_distinct != null)
                    callPayload.Queries["distinct"] = ExpressionConverter.Convert(__workflow_distinct);
                if (__workflow_plain != null)
                    callPayload.Queries["plain"] = ExpressionConverter.Convert(__workflow_plain);
                callPayload.Queries["limit"] = Convert.ToString(100);
                if (__workflow_limit != null)
                    callPayload.Queries["limit"] = ExpressionConverter.Convert(__workflow_limit);
                if (__workflow_offset != null)
                    callPayload.Queries["offset"] = ExpressionConverter.Convert(__workflow_offset);
                if (__workflow_includeTotal != null)
                    callPayload.Queries["include_total"] = ExpressionConverter.Convert(__workflow_includeTotal);
                callPayload.Queries["records_format"] = Convert.ToString("objects");
                return new ApiConnectionAction<DatastoreSearchResponse>(callPayload);
            });
        }

        [ConnectorOperation(Type = ConnectorType.ApiManagement, ConnectorName = "palestineopendata")]
        public IBodyWorkflowAction<DatastoreSearchResponse, ApiConnectionActionConfiguration> SearchDatastoreRecordsAdvanced(Expression<Func<SearchDatastoreRecordsAdvancedBodyInput>> body)
        {
            var __workflow_body = WorkflowExpression.Compile(body, nameof(body), required: true);
            return new DeferredBodyAction<DatastoreSearchResponse, ApiConnectionActionConfiguration>(() =>
            {
                var apiCallPath = "/datastore_search";
                var apiCallHttpMethod = "post";
                var callPayload = new ApiConnectionActionInput(apiCallPath, apiCallHttpMethod, connectionId);
                callPayload.Body = ExpressionConverter.ConvertO(__workflow_body);
                return new ApiConnectionAction<DatastoreSearchResponse>(callPayload);
            });
        }

        [ConnectorOperation(Type = ConnectorType.ApiManagement, ConnectorName = "palestineopendata")]
        public IBodyWorkflowAction<DatastoreSqlResponse, ApiConnectionActionConfiguration> SearchDatastoreWithSql(Expression<Func<string>> sql)
        {
            var __workflow_sql = WorkflowExpression.Compile(sql, nameof(sql), required: true);
            return new DeferredBodyAction<DatastoreSqlResponse, ApiConnectionActionConfiguration>(() =>
            {
                var apiCallPath = "/datastore_search_sql";
                var apiCallHttpMethod = "get";
                var callPayload = new ApiConnectionActionInput(apiCallPath, apiCallHttpMethod, connectionId);
                callPayload.Queries["sql"] = ExpressionConverter.Convert(__workflow_sql);
                return new ApiConnectionAction<DatastoreSqlResponse>(callPayload);
            });
        }

        [ConnectorOperation(Type = ConnectorType.ApiManagement, ConnectorName = "palestineopendata")]
        public IBodyWorkflowAction<NameListResponse, ApiConnectionActionConfiguration> ListGroups()
        {
            return new DeferredBodyAction<NameListResponse, ApiConnectionActionConfiguration>(() =>
            {
                var apiCallPath = "/group_list";
                var apiCallHttpMethod = "get";
                var callPayload = new ApiConnectionActionInput(apiCallPath, apiCallHttpMethod, connectionId);
                return new ApiConnectionAction<NameListResponse>(callPayload);
            });
        }

        [ConnectorOperation(Type = ConnectorType.ApiManagement, ConnectorName = "palestineopendata")]
        public IBodyWorkflowAction<NameListResponse, ApiConnectionActionConfiguration> ListTags()
        {
            return new DeferredBodyAction<NameListResponse, ApiConnectionActionConfiguration>(() =>
            {
                var apiCallPath = "/tag_list";
                var apiCallHttpMethod = "get";
                var callPayload = new ApiConnectionActionInput(apiCallPath, apiCallHttpMethod, connectionId);
                return new ApiConnectionAction<NameListResponse>(callPayload);
            });
        }

        [ConnectorOperation(Type = ConnectorType.ApiManagement, ConnectorName = "palestineopendata")]
        public IBodyWorkflowAction<LicenseListResponse, ApiConnectionActionConfiguration> ListLicenses()
        {
            return new DeferredBodyAction<LicenseListResponse, ApiConnectionActionConfiguration>(() =>
            {
                var apiCallPath = "/license_list";
                var apiCallHttpMethod = "get";
                var callPayload = new ApiConnectionActionInput(apiCallPath, apiCallHttpMethod, connectionId);
                return new ApiConnectionAction<LicenseListResponse>(callPayload);
            });
        }

        [ConnectorOperation(Type = ConnectorType.ApiManagement, ConnectorName = "palestineopendata")]
        public IBodyWorkflowAction<NameListResponse, ApiConnectionActionConfiguration> SearchFormatSuggestions(Expression<Func<string>> q, Expression<Func<int>> limit = null)
        {
            var __workflow_q = WorkflowExpression.Compile(q, nameof(q), required: true);
            var __workflow_limit = WorkflowExpression.Compile(limit, nameof(limit), required: false);
            return new DeferredBodyAction<NameListResponse, ApiConnectionActionConfiguration>(() =>
            {
                var apiCallPath = "/format_autocomplete";
                var apiCallHttpMethod = "get";
                var callPayload = new ApiConnectionActionInput(apiCallPath, apiCallHttpMethod, connectionId);
                callPayload.Queries["q"] = ExpressionConverter.Convert(__workflow_q);
                if (__workflow_limit != null)
                    callPayload.Queries["limit"] = ExpressionConverter.Convert(__workflow_limit);
                return new ApiConnectionAction<NameListResponse>(callPayload);
            });
        }
    }

    public class PalestineopendataTriggers([ConnectionName] string connectionId)
    {
    }

    public class SearchDatasetsResponse
    {
        [JsonProperty("help")]
        public string HelpUrl { get; set; }

        [JsonProperty("success")]
        public bool Succeeded { get; set; }

        [JsonProperty("result")]
        public SearchDatasetsResult Result { get; set; }
    }

    public class SearchDatasetsResult
    {
        [JsonProperty("count")]
        public int TotalMatches { get; set; }

        [JsonProperty("sort")]
        public string SortOrderUsed { get; set; }

        [JsonProperty("results")]
        public Dataset[] Datasets { get; set; }

        [JsonProperty("facets")]
        public JToken Facets { get; set; }

        [JsonProperty("search_facets")]
        public JToken SearchFacets { get; set; }
    }

    public class Dataset
    {
        [JsonProperty("id")]
        public string DatasetId { get; set; }

        [JsonProperty("name")]
        public string Name { get; set; }

        [JsonProperty("title")]
        public string Title { get; set; }

        [JsonProperty("notes")]
        public string Description { get; set; }

        [JsonProperty("remark")]
        public string Remark { get; set; }

        [JsonProperty("url")]
        public string SourceUrl { get; set; }

        [JsonProperty("url_link")]
        public string SourceLinkText { get; set; }

        [JsonProperty("title_link")]
        public string TitleLink { get; set; }

        [JsonProperty("state")]
        public string State { get; set; }

        [JsonProperty("type")]
        public string Type { get; set; }

        [JsonProperty("private")]
        public bool IsPrivate { get; set; }

        [JsonProperty("isopen")]
        public bool IsOpen { get; set; }

        [JsonProperty("version")]
        public string Version { get; set; }

        [JsonProperty("license_id")]
        public string LicenceId { get; set; }

        [JsonProperty("license_title")]
        public string LicenceTitle { get; set; }

        [JsonProperty("license_url")]
        public string LicenceUrl { get; set; }

        [JsonProperty("author")]
        public string Author { get; set; }

        [JsonProperty("author_email")]
        public string AuthorEmail { get; set; }

        [JsonProperty("author_notification")]
        public string AuthorNotification { get; set; }

        [JsonProperty("maintainer")]
        public string Maintainer { get; set; }

        [JsonProperty("maintainer_email")]
        public string MaintainerEmail { get; set; }

        [JsonProperty("mail_box")]
        public string ContactMailbox { get; set; }

        [JsonProperty("owner_org")]
        public string OwningOrganisationId { get; set; }

        [JsonProperty("creator_user_id")]
        public string CreatorUserId { get; set; }

        [JsonProperty("metadata_created")]
        public string CreatedOn { get; set; }

        [JsonProperty("metadata_modified")]
        public string LastModifiedOn { get; set; }

        [JsonProperty("num_resources")]
        public int NumberOfResources { get; set; }

        [JsonProperty("num_tags")]
        public int NumberOfTags { get; set; }

        [JsonProperty("organization")]
        public DatasetOrganization Organization { get; set; }

        [JsonProperty("resources")]
        public Resource[] Resources { get; set; }

        [JsonProperty("tags")]
        public DatasetTag[] Tags { get; set; }

        [JsonProperty("extras")]
        public DatasetExtra[] AdditionalMetadata { get; set; }

        [JsonProperty("groups")]
        public JToken[] Groups { get; set; }

        [JsonProperty("relationships_as_object")]
        public JToken[] RelationshipsAsObject { get; set; }

        [JsonProperty("relationships_as_subject")]
        public JToken[] RelationshipsAsSubject { get; set; }
    }

    public class DatasetOrganization
    {
        [JsonProperty("id")]
        public string OrganisationId { get; set; }

        [JsonProperty("name")]
        public string Name { get; set; }

        [JsonProperty("title")]
        public string Title { get; set; }

        [JsonProperty("description")]
        public string Description { get; set; }

        [JsonProperty("image_url")]
        public string LogoUrl { get; set; }

        [JsonProperty("type")]
        public string Type { get; set; }

        [JsonProperty("state")]
        public string State { get; set; }

        [JsonProperty("approval_status")]
        public string ApprovalStatus { get; set; }

        [JsonProperty("is_organization")]
        public bool IsOrganisation { get; set; }

        [JsonProperty("created")]
        public string CreatedOn { get; set; }
    }

    public class Resource
    {
        [JsonProperty("id")]
        public string ResourceId { get; set; }

        [JsonProperty("package_id")]
        public string DatasetId { get; set; }

        [JsonProperty("name")]
        public string Name { get; set; }

        [JsonProperty("description")]
        public string Description { get; set; }

        [JsonProperty("notes")]
        public string Notes { get; set; }

        [JsonProperty("url")]
        public string DownloadUrl { get; set; }

        [JsonProperty("original_url")]
        public string OriginalUrl { get; set; }

        [JsonProperty("url_type")]
        public string UrlType { get; set; }

        [JsonProperty("format")]
        public string Format { get; set; }

        [JsonProperty("mimetype")]
        public string MediaType { get; set; }

        [JsonProperty("mimetype_inner")]
        public string InnerMediaType { get; set; }

        [JsonProperty("size")]
        public int SizeInBytes { get; set; }

        [JsonProperty("hash")]
        public string Hash { get; set; }

        [JsonProperty("state")]
        public string State { get; set; }

        [JsonProperty("position")]
        public int Position { get; set; }

        [JsonProperty("created")]
        public string CreatedOn { get; set; }

        [JsonProperty("last_modified")]
        public string LastModifiedOn { get; set; }

        [JsonProperty("metadata_modified")]
        public string MetadataModifiedOn { get; set; }

        [JsonProperty("cache_url")]
        public string CacheUrl { get; set; }

        [JsonProperty("cache_last_updated")]
        public string CacheLastUpdatedOn { get; set; }

        [JsonProperty("datastore_active")]
        public bool DataStoreActive { get; set; }

        [JsonProperty("datastore_contains_all_records_of_source_file")]
        public bool DataStoreHoldsEveryRow { get; set; }

        [JsonProperty("resource_type")]
        public string ResourceType { get; set; }

        [JsonProperty("Frequency")]
        public string UpdateFrequency { get; set; }

        [JsonProperty("how_update")]
        public string UpdateMethod { get; set; }

        [JsonProperty("category")]
        public string Category { get; set; }

        [JsonProperty("ckan_url")]
        public string PortalUrl { get; set; }

        [JsonProperty("resource_ref_number")]
        public string ReferenceNumber { get; set; }

        [JsonProperty("resource_coordinates")]
        public string Coordinates { get; set; }

        [JsonProperty("resource_desc_spatial_cover")]
        public string SpatialCoverage { get; set; }

        [JsonProperty("resource_geodetic_ref_sys")]
        public string GeodeticReferenceSystem { get; set; }

        [JsonProperty("response_mail")]
        public string ResponseEmail { get; set; }

        [JsonProperty("task_created")]
        public string TaskCreatedOn { get; set; }

        [JsonProperty("ignore_hash")]
        public bool IgnoreHash { get; set; }

        [JsonProperty("set_url_type")]
        public bool SetUrlType { get; set; }

        [JsonProperty("resource_id")]
        public string DataStoreResourceId { get; set; }

        [JsonProperty("score")]
        public DataQualityScore Score { get; set; }
    }

    public class DataQualityScore
    {
        [JsonProperty("final_score")]
        public double FinalScore { get; set; }

        [JsonProperty("metadata")]
        public int MetadataScore { get; set; }

        [JsonProperty("updated")]
        public int FreshnessScore { get; set; }

        [JsonProperty("unique_rows")]
        public int UniqueRowsScore { get; set; }

        [JsonProperty("cells_completeness")]
        public int CellCompletenessScore { get; set; }

        [JsonProperty("asci_titles")]
        public int LatinColumnTitlesScore { get; set; }

        [JsonProperty("api_retrievable")]
        public int ApiRetrievableScore { get; set; }

        [JsonProperty("score_updated")]
        public string ScoreCalculatedOn { get; set; }
    }

    public class DatasetTag
    {
        [JsonProperty("id")]
        public string TagId { get; set; }

        [JsonProperty("name")]
        public string Name { get; set; }

        [JsonProperty("display_name")]
        public string DisplayName { get; set; }

        [JsonProperty("state")]
        public string State { get; set; }

        [JsonProperty("vocabulary_id")]
        public string VocabularyId { get; set; }
    }

    public class DatasetExtra
    {
        [JsonProperty("key")]
        public string Key { get; set; }

        [JsonProperty("value")]
        public string Value { get; set; }
    }

    public class SearchDatasetsAdvancedBodyInput
    {
        [JsonProperty("q")]
        public string SearchQuery { get; set; }

        [JsonProperty("fq")]
        public string FilterQuery { get; set; }

        [JsonProperty("sort")]
        public string SortOrder { get; set; }

        [JsonProperty("rows")]
        public int? NumberOfResults { get; set; }

        [JsonProperty("start")]
        public int? SkipCount { get; set; }
    }

    public class DatasetResponse
    {
        [JsonProperty("help")]
        public string HelpUrl { get; set; }

        [JsonProperty("success")]
        public bool Succeeded { get; set; }

        [JsonProperty("result")]
        public Dataset Result { get; set; }
    }

    public class NameListResponse
    {
        [JsonProperty("help")]
        public string HelpUrl { get; set; }

        [JsonProperty("success")]
        public bool Succeeded { get; set; }

        [JsonProperty("result")]
        public string[] Names { get; set; }
    }

    public class DatasetSuggestionListResponse
    {
        [JsonProperty("help")]
        public string HelpUrl { get; set; }

        [JsonProperty("success")]
        public bool Succeeded { get; set; }

        [JsonProperty("result")]
        public DatasetSuggestion[] Suggestions { get; set; }
    }

    public class DatasetSuggestion
    {
        [JsonProperty("name")]
        public string Name { get; set; }

        [JsonProperty("title")]
        public string Title { get; set; }

        [JsonProperty("match_field")]
        public string MatchedField { get; set; }

        [JsonProperty("match_displayed")]
        public string MatchedText { get; set; }
    }

    public class OrganizationResponse
    {
        [JsonProperty("help")]
        public string HelpUrl { get; set; }

        [JsonProperty("success")]
        public bool Succeeded { get; set; }

        [JsonProperty("result")]
        public Organization Result { get; set; }
    }

    public class Organization
    {
        [JsonProperty("id")]
        public string OrganisationId { get; set; }

        [JsonProperty("name")]
        public string Name { get; set; }

        [JsonProperty("title")]
        public string Title { get; set; }

        [JsonProperty("display_name")]
        public string DisplayName { get; set; }

        [JsonProperty("description")]
        public string Description { get; set; }

        [JsonProperty("notes")]
        public string Notes { get; set; }

        [JsonProperty("image_url")]
        public string LogoUrl { get; set; }

        [JsonProperty("image_display_url")]
        public string LogoDisplayUrl { get; set; }

        [JsonProperty("type")]
        public string Type { get; set; }

        [JsonProperty("state")]
        public string State { get; set; }

        [JsonProperty("approval_status")]
        public string ApprovalStatus { get; set; }

        [JsonProperty("is_organization")]
        public bool IsOrganisation { get; set; }

        [JsonProperty("organization_id")]
        public string ParentOrganisationId { get; set; }

        [JsonProperty("package_count")]
        public int NumberOfDatasets { get; set; }

        [JsonProperty("num_followers")]
        public int NumberOfFollowers { get; set; }

        [JsonProperty("created")]
        public string CreatedOn { get; set; }

        [JsonProperty("extras")]
        public JToken[] AdditionalMetadata { get; set; }

        [JsonProperty("tags")]
        public JToken[] Tags { get; set; }

        [JsonProperty("groups")]
        public JToken[] Groups { get; set; }

        [JsonProperty("users")]
        public JToken[] Users { get; set; }
    }

    public class OrganizationSuggestionListResponse
    {
        [JsonProperty("help")]
        public string HelpUrl { get; set; }

        [JsonProperty("success")]
        public bool Succeeded { get; set; }

        [JsonProperty("result")]
        public OrganizationSuggestion[] Suggestions { get; set; }
    }

    public class OrganizationSuggestion
    {
        [JsonProperty("id")]
        public string OrganisationId { get; set; }

        [JsonProperty("name")]
        public string Name { get; set; }

        [JsonProperty("title")]
        public string Title { get; set; }
    }

    public class ResourceResponse
    {
        [JsonProperty("help")]
        public string HelpUrl { get; set; }

        [JsonProperty("success")]
        public bool Succeeded { get; set; }

        [JsonProperty("result")]
        public Resource Result { get; set; }
    }

    public class SearchResourcesResponse
    {
        [JsonProperty("help")]
        public string HelpUrl { get; set; }

        [JsonProperty("success")]
        public bool Succeeded { get; set; }

        [JsonProperty("result")]
        public SearchResourcesResult Result { get; set; }
    }

    public class SearchResourcesResult
    {
        [JsonProperty("count")]
        public int TotalMatches { get; set; }

        [JsonProperty("results")]
        public Resource[] Resources { get; set; }
    }

    public class ResourceViewListResponse
    {
        [JsonProperty("help")]
        public string HelpUrl { get; set; }

        [JsonProperty("success")]
        public bool Succeeded { get; set; }

        [JsonProperty("result")]
        public ResourceView[] Views { get; set; }
    }

    public class ResourceView
    {
        [JsonProperty("id")]
        public string ViewId { get; set; }

        [JsonProperty("resource_id")]
        public string ResourceId { get; set; }

        [JsonProperty("package_id")]
        public string DatasetId { get; set; }

        [JsonProperty("title")]
        public string Title { get; set; }

        [JsonProperty("description")]
        public string Description { get; set; }

        [JsonProperty("view_type")]
        public string ViewType { get; set; }
    }

    public class DatastoreSearchResponse
    {
        [JsonProperty("help")]
        public string HelpUrl { get; set; }

        [JsonProperty("success")]
        public bool Succeeded { get; set; }

        [JsonProperty("result")]
        public DatastoreSearchResult Result { get; set; }
    }

    public class DatastoreSearchResult
    {
        [JsonProperty("resource_id")]
        public string ResourceId { get; set; }

        [JsonProperty("total")]
        public int TotalRows { get; set; }

        [JsonProperty("total_was_estimated")]
        public bool TotalWasEstimated { get; set; }

        [JsonProperty("total_estimation_threshold")]
        public JToken TotalEstimationThreshold { get; set; }

        [JsonProperty("include_total")]
        public bool TotalIncluded { get; set; }

        [JsonProperty("limit")]
        public int NumberOfRowsRequested { get; set; }

        [JsonProperty("records_format")]
        public string RecordsFormat { get; set; }

        [JsonProperty("fields")]
        public DatastoreField[] Columns { get; set; }

        [JsonProperty("records")]
        public JToken[] Rows { get; set; }

        [JsonProperty("_links")]
        public DatastoreLinks Links { get; set; }
    }

    public class DatastoreField
    {
        [JsonProperty("id")]
        public string ColumnName { get; set; }

        [JsonProperty("type")]
        public string DataType { get; set; }

        [JsonProperty("info")]
        public DatastoreFieldInfo Info { get; set; }
    }

    public class DatastoreFieldInfo
    {
        [JsonProperty("label")]
        public string Label { get; set; }

        [JsonProperty("notes")]
        public string Notes { get; set; }

        [JsonProperty("type_override")]
        public string TypeOverride { get; set; }
    }

    public class DatastoreLinks
    {
        [JsonProperty("start")]
        public string FirstPageUrl { get; set; }

        [JsonProperty("next")]
        public string NextPageUrl { get; set; }

        [JsonProperty("prev")]
        public string PreviousPageUrl { get; set; }
    }

    public class SearchDatastoreRecordsAdvancedBodyInput
    {
        public SearchDatastoreRecordsAdvancedBodyInput(string resourceId)
        {
            this.ResourceId = resourceId;
        }

        [JsonProperty("resource_id", DefaultValueHandling = DefaultValueHandling.Include)]
        public string ResourceId { get; set; }

        [JsonProperty("q")]
        public string SearchQuery { get; set; }

        [JsonProperty("filters")]
        public JToken ColumnFilters { get; set; }

        [JsonProperty("fields")]
        public string Columns { get; set; }

        [JsonProperty("sort")]
        public string SortOrder { get; set; }

        [JsonProperty("distinct")]
        public bool? DistinctRowsOnly { get; set; }

        [JsonProperty("plain")]
        public bool? PlainTextQuery { get; set; }

        [JsonProperty("limit")]
        public int? NumberOfRows { get; set; }

        [JsonProperty("offset")]
        public int? SkipCount { get; set; }

        [JsonProperty("include_total")]
        public bool? IncludeTotalCount { get; set; }

        [JsonProperty("records_format", DefaultValueHandling = DefaultValueHandling.Include)]
        internal BodyInputRecordsFormatType RecordsFormat { get; set; } = global::Microsoft.Azure.Workflows.Sdk.Connectors.Palestineopendata.BodyInputRecordsFormatType.Objects;
    }

    [Newtonsoft.Json.JsonConverter(typeof(Newtonsoft.Json.Converters.StringEnumConverter))]
    public enum BodyInputRecordsFormatType
    {
        [EnumMember(Value = "objects")]
        Objects
    }

    public class DatastoreSqlResponse
    {
        [JsonProperty("help")]
        public string HelpUrl { get; set; }

        [JsonProperty("success")]
        public bool Succeeded { get; set; }

        [JsonProperty("result")]
        public DatastoreSqlResult Result { get; set; }
    }

    public class DatastoreSqlResult
    {
        [JsonProperty("sql")]
        public string SqlQuery { get; set; }

        [JsonProperty("fields")]
        public DatastoreSqlField[] Columns { get; set; }

        [JsonProperty("records")]
        public JToken[] Rows { get; set; }
    }

    public class DatastoreSqlField
    {
        [JsonProperty("id")]
        public string ColumnName { get; set; }

        [JsonProperty("type")]
        public string DataType { get; set; }
    }

    public class LicenseListResponse
    {
        [JsonProperty("help")]
        public string HelpUrl { get; set; }

        [JsonProperty("success")]
        public bool Succeeded { get; set; }

        [JsonProperty("result")]
        public License[] Licences { get; set; }
    }

    public class License
    {
        [JsonProperty("id")]
        public string LicenceId { get; set; }

        [JsonProperty("title")]
        public string Title { get; set; }

        [JsonProperty("url")]
        public string Url { get; set; }

        [JsonProperty("family")]
        public string Family { get; set; }

        [JsonProperty("maintainer")]
        public string Maintainer { get; set; }

        [JsonProperty("status")]
        public string Status { get; set; }

        [JsonProperty("od_conformance")]
        public string OpenDefinitionConformance { get; set; }

        [JsonProperty("osd_conformance")]
        public string OpenSourceDefinitionConformance { get; set; }

        [JsonProperty("is_generic")]
        public string IsGeneric { get; set; }

        [JsonProperty("domain_content")]
        public string CoversContent { get; set; }

        [JsonProperty("domain_data")]
        public string CoversData { get; set; }

        [JsonProperty("domain_software")]
        public string CoversSoftware { get; set; }
    }
}

namespace Microsoft.Azure.Workflows.Sdk
{
    using Microsoft.Azure.Workflows.Sdk.Connectors.Palestineopendata;

    public partial class WorkflowManagedActions
    {
        public PalestineopendataActions Palestineopendata(string connectionId) => new PalestineopendataActions(connectionId);
    }

    public partial class WorkflowManagedTriggers
    {
        public PalestineopendataTriggers Palestineopendata(string connectionId) => new PalestineopendataTriggers(connectionId);
    }
}