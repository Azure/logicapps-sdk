//------------------------------------------------------------
// Copyright (c) Microsoft Corporation.  All rights reserved.
//------------------------------------------------------------

namespace Microsoft.Azure.Workflows.Sdk.Connectors.Sajn
{
    using System.Linq.Expressions;
    using Microsoft.Azure.Workflows.Sdk.Expressions;
    using System.Runtime.Serialization;
    using Newtonsoft.Json;
    using Newtonsoft.Json.Linq;

    public class SajnActions([ConnectionName] string connectionId)
    {
        [ConnectorOperation(Type = ConnectorType.ApiManagement, ConnectorName = "sajn")]
        public IBodyWorkflowAction<CurrentUser, ApiConnectionActionConfiguration> GetCurrentUser()
        {
            return new DeferredBodyAction<CurrentUser, ApiConnectionActionConfiguration>(() =>
            {
                var apiCallPath = "/api/v1/me";
                var apiCallHttpMethod = "get";
                var callPayload = new ApiConnectionActionInput(apiCallPath, apiCallHttpMethod, connectionId);
                return new ApiConnectionAction<CurrentUser>(callPayload);
            });
        }

        [ConnectorOperation(Type = ConnectorType.ApiManagement, ConnectorName = "sajn")]
        public IBodyWorkflowAction<TemplateList, ApiConnectionActionConfiguration> ListTemplates(Expression<Func<string>> query = null, Expression<Func<int>> limit = null, Expression<Func<string>> cursor = null)
        {
            var __workflow_query = WorkflowExpression.Compile(query, nameof(query), required: false);
            var __workflow_limit = WorkflowExpression.Compile(limit, nameof(limit), required: false);
            var __workflow_cursor = WorkflowExpression.Compile(cursor, nameof(cursor), required: false);
            return new DeferredBodyAction<TemplateList, ApiConnectionActionConfiguration>(() =>
            {
                var apiCallPath = "/api/v1/templates";
                var apiCallHttpMethod = "get";
                var callPayload = new ApiConnectionActionInput(apiCallPath, apiCallHttpMethod, connectionId);
                if (__workflow_query != null)
                    callPayload.Queries["query"] = ExpressionConverter.Convert(__workflow_query);
                if (__workflow_limit != null)
                    callPayload.Queries["limit"] = ExpressionConverter.Convert(__workflow_limit);
                if (__workflow_cursor != null)
                    callPayload.Queries["cursor"] = ExpressionConverter.Convert(__workflow_cursor);
                return new ApiConnectionAction<TemplateList>(callPayload);
            });
        }

        [ConnectorOperation(Type = ConnectorType.ApiManagement, ConnectorName = "sajn")]
        public IBodyWorkflowAction<DocumentList, ApiConnectionActionConfiguration> ListDocuments(Expression<Func<string>> query = null, Expression<Func<StatusInput>> status = null, Expression<Func<string>> templateId = null, Expression<Func<string>> externalId = null, Expression<Func<string>> createdAfter = null, Expression<Func<string>> updatedAfter = null, Expression<Func<string>> completedAfter = null, Expression<Func<bool>> archived = null, Expression<Func<OrderByInput>> orderBy = null, Expression<Func<OrderDirectionInput>> orderDirection = null, Expression<Func<int>> limit = null, Expression<Func<string>> cursor = null)
        {
            var __workflow_query = WorkflowExpression.Compile(query, nameof(query), required: false);
            var __workflow_status = WorkflowExpression.Compile(status, nameof(status), required: false);
            var __workflow_templateId = WorkflowExpression.Compile(templateId, nameof(templateId), required: false);
            var __workflow_externalId = WorkflowExpression.Compile(externalId, nameof(externalId), required: false);
            var __workflow_createdAfter = WorkflowExpression.Compile(createdAfter, nameof(createdAfter), required: false);
            var __workflow_updatedAfter = WorkflowExpression.Compile(updatedAfter, nameof(updatedAfter), required: false);
            var __workflow_completedAfter = WorkflowExpression.Compile(completedAfter, nameof(completedAfter), required: false);
            var __workflow_archived = WorkflowExpression.Compile(archived, nameof(archived), required: false);
            var __workflow_orderBy = WorkflowExpression.Compile(orderBy, nameof(orderBy), required: false);
            var __workflow_orderDirection = WorkflowExpression.Compile(orderDirection, nameof(orderDirection), required: false);
            var __workflow_limit = WorkflowExpression.Compile(limit, nameof(limit), required: false);
            var __workflow_cursor = WorkflowExpression.Compile(cursor, nameof(cursor), required: false);
            return new DeferredBodyAction<DocumentList, ApiConnectionActionConfiguration>(() =>
            {
                var apiCallPath = "/api/v1/documents";
                var apiCallHttpMethod = "get";
                var callPayload = new ApiConnectionActionInput(apiCallPath, apiCallHttpMethod, connectionId);
                if (__workflow_query != null)
                    callPayload.Queries["query"] = ExpressionConverter.Convert(__workflow_query);
                if (__workflow_status != null)
                    callPayload.Queries["status"] = ExpressionConverter.Convert(__workflow_status);
                if (__workflow_templateId != null)
                    callPayload.Queries["templateId"] = ExpressionConverter.Convert(__workflow_templateId);
                if (__workflow_externalId != null)
                    callPayload.Queries["externalId"] = ExpressionConverter.Convert(__workflow_externalId);
                if (__workflow_createdAfter != null)
                    callPayload.Queries["createdAfter"] = ExpressionConverter.Convert(__workflow_createdAfter);
                if (__workflow_updatedAfter != null)
                    callPayload.Queries["updatedAfter"] = ExpressionConverter.Convert(__workflow_updatedAfter);
                if (__workflow_completedAfter != null)
                    callPayload.Queries["completedAfter"] = ExpressionConverter.Convert(__workflow_completedAfter);
                if (__workflow_archived != null)
                    callPayload.Queries["archived"] = ExpressionConverter.Convert(__workflow_archived);
                if (__workflow_orderBy != null)
                    callPayload.Queries["orderBy"] = ExpressionConverter.Convert(__workflow_orderBy);
                if (__workflow_orderDirection != null)
                    callPayload.Queries["orderDirection"] = ExpressionConverter.Convert(__workflow_orderDirection);
                if (__workflow_limit != null)
                    callPayload.Queries["limit"] = ExpressionConverter.Convert(__workflow_limit);
                if (__workflow_cursor != null)
                    callPayload.Queries["cursor"] = ExpressionConverter.Convert(__workflow_cursor);
                return new ApiConnectionAction<DocumentList>(callPayload);
            });
        }

        [ConnectorOperation(Type = ConnectorType.ApiManagement, ConnectorName = "sajn")]
        public IBodyWorkflowAction<Document, ApiConnectionActionConfiguration> CreateDocument(Expression<Func<CreateDocumentBodyInput>> body)
        {
            var __workflow_body = WorkflowExpression.Compile(body, nameof(body), required: true);
            return new DeferredBodyAction<Document, ApiConnectionActionConfiguration>(() =>
            {
                var apiCallPath = "/api/v1/documents";
                var apiCallHttpMethod = "post";
                var callPayload = new ApiConnectionActionInput(apiCallPath, apiCallHttpMethod, connectionId);
                callPayload.Body = ExpressionConverter.ConvertO(__workflow_body);
                return new ApiConnectionAction<Document>(callPayload);
            });
        }

        [ConnectorOperation(Type = ConnectorType.ApiManagement, ConnectorName = "sajn")]
        public IBodyWorkflowAction<Document, ApiConnectionActionConfiguration> GetDocument(Expression<Func<string>> id)
        {
            var __workflow_id = WorkflowExpression.Compile(id, nameof(id), required: true);
            return new DeferredBodyAction<Document, ApiConnectionActionConfiguration>(() =>
            {
                var apiCallPath = ExpressionConverter.Convert(WorkflowExpression.GeneratedPath("/api/v1/documents/{0}", __workflow_id.WithUrlEncoding(1)));
                var apiCallHttpMethod = "get";
                var callPayload = new ApiConnectionActionInput(apiCallPath, apiCallHttpMethod, connectionId);
                return new ApiConnectionAction<Document>(callPayload);
            });
        }

        [ConnectorOperation(Type = ConnectorType.ApiManagement, ConnectorName = "sajn")]
        public IBodyWorkflowAction<FieldValueList, ApiConnectionActionConfiguration> ListFieldValues(Expression<Func<string>> id)
        {
            var __workflow_id = WorkflowExpression.Compile(id, nameof(id), required: true);
            return new DeferredBodyAction<FieldValueList, ApiConnectionActionConfiguration>(() =>
            {
                var apiCallPath = ExpressionConverter.Convert(WorkflowExpression.GeneratedPath("/api/v1/documents/{0}/field-values", __workflow_id.WithUrlEncoding(1)));
                var apiCallHttpMethod = "get";
                var callPayload = new ApiConnectionActionInput(apiCallPath, apiCallHttpMethod, connectionId);
                return new ApiConnectionAction<FieldValueList>(callPayload);
            });
        }

        [ConnectorOperation(Type = ConnectorType.ApiManagement, ConnectorName = "sajn")]
        public IBodyWorkflowAction<FillFieldsResult, ApiConnectionActionConfiguration> FillFields(Expression<Func<string>> id, Expression<Func<FillFieldsBodyInput>> body)
        {
            var __workflow_id = WorkflowExpression.Compile(id, nameof(id), required: true);
            var __workflow_body = WorkflowExpression.Compile(body, nameof(body), required: true);
            return new DeferredBodyAction<FillFieldsResult, ApiConnectionActionConfiguration>(() =>
            {
                var apiCallPath = ExpressionConverter.Convert(WorkflowExpression.GeneratedPath("/api/v1/documents/{0}/field-values", __workflow_id.WithUrlEncoding(1)));
                var apiCallHttpMethod = "patch";
                var callPayload = new ApiConnectionActionInput(apiCallPath, apiCallHttpMethod, connectionId);
                callPayload.Body = ExpressionConverter.ConvertO(__workflow_body);
                return new ApiConnectionAction<FillFieldsResult>(callPayload);
            });
        }

        [ConnectorOperation(Type = ConnectorType.ApiManagement, ConnectorName = "sajn")]
        public IBodyWorkflowAction<Document, ApiConnectionActionConfiguration> SendDocument(Expression<Func<string>> id, Expression<Func<SendDocumentBodyInput>> body)
        {
            var __workflow_id = WorkflowExpression.Compile(id, nameof(id), required: true);
            var __workflow_body = WorkflowExpression.Compile(body, nameof(body), required: true);
            return new DeferredBodyAction<Document, ApiConnectionActionConfiguration>(() =>
            {
                var apiCallPath = ExpressionConverter.Convert(WorkflowExpression.GeneratedPath("/api/v1/documents/{0}/send", __workflow_id.WithUrlEncoding(1)));
                var apiCallHttpMethod = "post";
                var callPayload = new ApiConnectionActionInput(apiCallPath, apiCallHttpMethod, connectionId);
                callPayload.Body = ExpressionConverter.ConvertO(__workflow_body);
                return new ApiConnectionAction<Document>(callPayload);
            });
        }

        [ConnectorOperation(Type = ConnectorType.ApiManagement, ConnectorName = "sajn")]
        public IBodyWorkflowAction<DocumentFile, ApiConnectionActionConfiguration> GetDocumentFileLink(Expression<Func<string>> id, Expression<Func<TypeInput>> type)
        {
            var __workflow_id = WorkflowExpression.Compile(id, nameof(id), required: true);
            var __workflow_type = WorkflowExpression.Compile(type, nameof(type), required: true);
            return new DeferredBodyAction<DocumentFile, ApiConnectionActionConfiguration>(() =>
            {
                var apiCallPath = ExpressionConverter.Convert(WorkflowExpression.GeneratedPath("/api/v1/documents/{0}/files/{1}", __workflow_id.WithUrlEncoding(1), __workflow_type.WithUrlEncoding(1)));
                var apiCallHttpMethod = "get";
                var callPayload = new ApiConnectionActionInput(apiCallPath, apiCallHttpMethod, connectionId);
                return new ApiConnectionAction<DocumentFile>(callPayload);
            });
        }

        [ConnectorOperation(Type = ConnectorType.ApiManagement, ConnectorName = "sajn")]
        public IBodyWorkflowAction<string, ApiConnectionActionConfiguration> DownloadDocumentFile(Expression<Func<string>> id, Expression<Func<TypeInput>> type)
        {
            var __workflow_id = WorkflowExpression.Compile(id, nameof(id), required: true);
            var __workflow_type = WorkflowExpression.Compile(type, nameof(type), required: true);
            return new DeferredBodyAction<string, ApiConnectionActionConfiguration>(() =>
            {
                var apiCallPath = ExpressionConverter.Convert(WorkflowExpression.GeneratedPath("/api/v1/documents/{0}/files/{1}/download", __workflow_id.WithUrlEncoding(1), __workflow_type.WithUrlEncoding(1)));
                var apiCallHttpMethod = "get";
                var callPayload = new ApiConnectionActionInput(apiCallPath, apiCallHttpMethod, connectionId);
                return new ApiConnectionAction<string>(callPayload);
            });
        }
    }

    public class SajnTriggers([ConnectionName] string connectionId)
    {
        [ConnectorOperation(Type = ConnectorType.ApiManagement, ConnectorName = "sajn")]
        public IWorkflowTrigger<ApiConnectionPollingTriggerConfiguration> OnDocumentEvent(Expression<Func<OnDocumentEventBodyInput>> body)
        {
            var __workflow_body = WorkflowExpression.Compile(body, nameof(body), required: true);
            return new DeferredWorkflowTrigger<ApiConnectionPollingTriggerConfiguration>(() =>
            {
                var apiCallPath = "/api/v1/webhooks";
                var apiCallHttpMethod = "post";
                var callPayload = new ApiConnectionActionInput(apiCallPath, apiCallHttpMethod, connectionId);
                callPayload.Body = ExpressionConverter.ConvertO(__workflow_body);
                return new ApiConnectionPollingTrigger(callPayload);
            });
        }
    }

    public class CurrentUser
    {
        [JsonProperty("id")]
        public string UserId { get; set; }

        [JsonProperty("email")]
        public string UserEmail { get; set; }

        [JsonProperty("name")]
        public string UserName { get; set; }

        [JsonProperty("workspace")]
        public CurrentUserWorkspaceType Workspace { get; set; }

        [JsonProperty("organization")]
        public CurrentUserOrganizationType Organization { get; set; }
    }

    public class CurrentUserWorkspaceType
    {
        [JsonProperty("id")]
        public string WorkspaceId { get; set; }

        [JsonProperty("slug")]
        public string WorkspaceSlug { get; set; }

        [JsonProperty("name")]
        public string WorkspaceName { get; set; }
    }

    public class CurrentUserOrganizationType
    {
        [JsonProperty("id")]
        public string OrganizationId { get; set; }

        [JsonProperty("name")]
        public string OrganizationName { get; set; }
    }

    public class TemplateList
    {
        [JsonProperty("data")]
        public Template[] Templates { get; set; }

        [JsonProperty("hasMore")]
        public bool HasMore { get; set; }

        [JsonProperty("nextCursor")]
        public string NextCursor { get; set; }
    }

    public class Template
    {
        [JsonProperty("id")]
        public string TemplateId { get; set; }

        [JsonProperty("name")]
        public string TemplateName { get; set; }

        [JsonProperty("workspaceId")]
        public string WorkspaceId { get; set; }

        [JsonProperty("createdAt")]
        public string CreatedAt { get; set; }

        [JsonProperty("updatedAt")]
        public string UpdatedAt { get; set; }
    }

    public class DocumentList
    {
        [JsonProperty("data")]
        public Document[] Documents { get; set; }

        [JsonProperty("hasMore")]
        public bool HasMore { get; set; }

        [JsonProperty("nextCursor")]
        public string NextCursor { get; set; }
    }

    public class Document
    {
        [JsonProperty("id")]
        public string DocumentId { get; set; }

        [JsonProperty("name")]
        public string DocumentName { get; set; }

        [JsonProperty("status")]
        public DocumentStatusType Status { get; set; }

        [JsonProperty("externalId")]
        public string ExternalId { get; set; }

        [JsonProperty("templateId")]
        public string TemplateId { get; set; }

        [JsonProperty("folderId")]
        public string FolderId { get; set; }

        [JsonProperty("responsibleUserId")]
        public string ResponsibleUserId { get; set; }

        [JsonProperty("bundleId")]
        public string BundleId { get; set; }

        [JsonProperty("expiresAt")]
        public string ExpiresAt { get; set; }

        [JsonProperty("createdAt")]
        public string CreatedAt { get; set; }

        [JsonProperty("updatedAt")]
        public string UpdatedAt { get; set; }

        [JsonProperty("completedAt")]
        public string CompletedAt { get; set; }

        [JsonProperty("deletedAt")]
        public string DeletedAt { get; set; }

        [JsonProperty("documentMeta")]
        public DocumentDocumentSettingsType DocumentSettings { get; set; }

        [JsonProperty("parties")]
        public Party[] Parties { get; set; }

        [JsonProperty("tags")]
        public DocumentTagsTypeItem[] Tags { get; set; }

        [JsonProperty("customFields")]
        public DocumentCustomFieldsTypeItem[] CustomFields { get; set; }
    }

    [Newtonsoft.Json.JsonConverter(typeof(Newtonsoft.Json.Converters.StringEnumConverter))]
    public enum DocumentStatusType
    {
        [EnumMember(Value = "DRAFT")]
        Draft,
        [EnumMember(Value = "PENDING_APPROVAL")]
        PendingApproval,
        [EnumMember(Value = "PENDING")]
        Pending,
        [EnumMember(Value = "COMPLETED")]
        Completed,
        [EnumMember(Value = "EXPIRED")]
        Expired,
        [EnumMember(Value = "CANCELLED")]
        Cancelled,
        [EnumMember(Value = "REJECTED")]
        Rejected,
        [EnumMember(Value = "IMPORTED")]
        Imported
    }

    public class DocumentDocumentSettingsType
    {
        [JsonProperty("subject")]
        public string EmailSubject { get; set; }

        [JsonProperty("message")]
        public string EmailMessage { get; set; }

        [JsonProperty("signingMode")]
        public DocumentDocumentSettingsTypeSigningModeType SigningMode { get; set; }

        [JsonProperty("language")]
        public DocumentDocumentSettingsTypeLanguageType Language { get; set; }

        [JsonProperty("value")]
        public string DocumentValue { get; set; }
    }

    [Newtonsoft.Json.JsonConverter(typeof(Newtonsoft.Json.Converters.StringEnumConverter))]
    public enum DocumentDocumentSettingsTypeSigningModeType
    {
        [EnumMember(Value = "PARALLEL")]
        Parallel,
        [EnumMember(Value = "SEQUENTIAL")]
        Sequential
    }

    [Newtonsoft.Json.JsonConverter(typeof(Newtonsoft.Json.Converters.StringEnumConverter))]
    public enum DocumentDocumentSettingsTypeLanguageType
    {
        [EnumMember(Value = "sv")]
        Sv,
        [EnumMember(Value = "en")]
        En,
        [EnumMember(Value = "no")]
        No,
        [EnumMember(Value = "da")]
        Da,
        [EnumMember(Value = "fi")]
        Fi,
        [EnumMember(Value = "de")]
        De,
        [EnumMember(Value = "is")]
        Is,
        [EnumMember(Value = "es")]
        Es,
        [EnumMember(Value = "fr")]
        Fr,
        [EnumMember(Value = "it")]
        It
    }

    public class Party
    {
        [JsonProperty("id")]
        public string PartyId { get; set; }

        [JsonProperty("documentId")]
        public string DocumentId { get; set; }

        [JsonProperty("name")]
        public string PartyName { get; set; }

        [JsonProperty("email")]
        public string PartyEmail { get; set; }

        [JsonProperty("phone")]
        public string PartyPhone { get; set; }

        [JsonProperty("type")]
        public PartyPartyTypeType PartyType { get; set; }

        [JsonProperty("company")]
        public Company Company { get; set; }

        [JsonProperty("externalId")]
        public string PartyExternalId { get; set; }

        [JsonProperty("contactId")]
        public string ContactId { get; set; }

        [JsonProperty("country")]
        public string Country { get; set; }

        [JsonProperty("role")]
        public PartyRoleType Role { get; set; }

        [JsonProperty("signingOrder")]
        public double SigningOrder { get; set; }

        [JsonProperty("signedAt")]
        public string SignedAt { get; set; }

        [JsonProperty("readStatus")]
        public PartyReadStatusType ReadStatus { get; set; }

        [JsonProperty("signingStatus")]
        public PartySigningStatusType SigningStatus { get; set; }

        [JsonProperty("delivery")]
        public PartyDeliveryTypeItem[] Delivery { get; set; }

        [JsonProperty("signatureMethod")]
        public PartySignatureMethodType SignatureMethod { get; set; }

        [JsonProperty("signVerification")]
        public PartySignVerificationType SignVerification { get; set; }

        [JsonProperty("openVerification")]
        public PartyOpenVerificationType OpenVerification { get; set; }

        [JsonProperty("sendStatus")]
        public PartySendStatusType SendStatus { get; set; }

        [JsonProperty("signingUrl")]
        public string SigningUrl { get; set; }

        [JsonProperty("identityVerified")]
        public bool IdentityVerified { get; set; }

        [JsonProperty("identityMismatch")]
        public bool IdentityMismatch { get; set; }

        [JsonProperty("createdAt")]
        public string PartyCreatedAt { get; set; }
    }

    [Newtonsoft.Json.JsonConverter(typeof(Newtonsoft.Json.Converters.StringEnumConverter))]
    public enum PartyPartyTypeType
    {
        [EnumMember(Value = "INDIVIDUAL")]
        Individual,
        [EnumMember(Value = "COMPANY")]
        Company
    }

    public class Company
    {
        [JsonProperty("id")]
        public string CompanyId { get; set; }

        [JsonProperty("name")]
        public string CompanyName { get; set; }

        [JsonProperty("orgNumber")]
        public string OrganizationNumber { get; set; }

        [JsonProperty("role")]
        public string CompanyRole { get; set; }
    }

    [Newtonsoft.Json.JsonConverter(typeof(Newtonsoft.Json.Converters.StringEnumConverter))]
    public enum PartyRoleType
    {
        [EnumMember(Value = "SIGNER")]
        Signer,
        [EnumMember(Value = "ORGANIZER")]
        Organizer,
        [EnumMember(Value = "REVIEWER")]
        Reviewer
    }

    [Newtonsoft.Json.JsonConverter(typeof(Newtonsoft.Json.Converters.StringEnumConverter))]
    public enum PartyReadStatusType
    {
        [EnumMember(Value = "NOT_OPENED")]
        NotOpened,
        [EnumMember(Value = "OPENED")]
        Opened,
        [EnumMember(Value = "READ")]
        Read
    }

    [Newtonsoft.Json.JsonConverter(typeof(Newtonsoft.Json.Converters.StringEnumConverter))]
    public enum PartySigningStatusType
    {
        [EnumMember(Value = "NOT_SIGNED")]
        NotSigned,
        [EnumMember(Value = "SIGNED")]
        Signed,
        [EnumMember(Value = "REJECTED")]
        Rejected
    }

    [Newtonsoft.Json.JsonConverter(typeof(Newtonsoft.Json.Converters.StringEnumConverter))]
    public enum PartyDeliveryTypeItem
    {
        [EnumMember(Value = "EMAIL")]
        Email,
        [EnumMember(Value = "SMS")]
        Sms,
        [EnumMember(Value = "IN_APP")]
        InApp
    }

    [Newtonsoft.Json.JsonConverter(typeof(Newtonsoft.Json.Converters.StringEnumConverter))]
    public enum PartySignatureMethodType
    {
        [EnumMember(Value = "DRAWING")]
        Drawing,
        [EnumMember(Value = "CLICK_TO_SIGN")]
        ClickToSign,
        [EnumMember(Value = "SE_BANKID")]
        SeBankid,
        [EnumMember(Value = "NO_BANKID_BIOMETRIC")]
        NoBankidBiometric,
        [EnumMember(Value = "NO_BANKID_HIGH")]
        NoBankidHigh,
        [EnumMember(Value = "NO_QES")]
        NoQes,
        [EnumMember(Value = "DK_MITID")]
        DkMitid,
        [EnumMember(Value = "DK_MITID_ERHVERV")]
        DkMitidErhverv,
        [EnumMember(Value = "FI_FTN")]
        FiFtn,
        [EnumMember(Value = "NL_IDIN")]
        NlIdin,
        [EnumMember(Value = "MANUAL")]
        Manual,
        [EnumMember(Value = "NONE")]
        None
    }

    [Newtonsoft.Json.JsonConverter(typeof(Newtonsoft.Json.Converters.StringEnumConverter))]
    public enum PartySignVerificationType
    {
        [EnumMember(Value = "PIN")]
        Pin,
        [EnumMember(Value = "SMS")]
        Sms,
        [EnumMember(Value = "EMAIL")]
        Email,
        [EnumMember(Value = "SE_BANKID")]
        SeBankid,
        [EnumMember(Value = "NO_BANKID_BIOMETRIC")]
        NoBankidBiometric,
        [EnumMember(Value = "NO_BANKID_HIGH")]
        NoBankidHigh,
        [EnumMember(Value = "DK_MITID")]
        DkMitid,
        [EnumMember(Value = "DK_MITID_ERHVERV")]
        DkMitidErhverv,
        [EnumMember(Value = "FI_FTN")]
        FiFtn,
        [EnumMember(Value = "NL_IDIN")]
        NlIdin
    }

    [Newtonsoft.Json.JsonConverter(typeof(Newtonsoft.Json.Converters.StringEnumConverter))]
    public enum PartyOpenVerificationType
    {
        [EnumMember(Value = "PIN")]
        Pin,
        [EnumMember(Value = "SMS")]
        Sms,
        [EnumMember(Value = "EMAIL")]
        Email,
        [EnumMember(Value = "SE_BANKID")]
        SeBankid,
        [EnumMember(Value = "NO_BANKID_BIOMETRIC")]
        NoBankidBiometric,
        [EnumMember(Value = "NO_BANKID_HIGH")]
        NoBankidHigh,
        [EnumMember(Value = "DK_MITID")]
        DkMitid,
        [EnumMember(Value = "DK_MITID_ERHVERV")]
        DkMitidErhverv,
        [EnumMember(Value = "FI_FTN")]
        FiFtn,
        [EnumMember(Value = "NL_IDIN")]
        NlIdin
    }

    [Newtonsoft.Json.JsonConverter(typeof(Newtonsoft.Json.Converters.StringEnumConverter))]
    public enum PartySendStatusType
    {
        [EnumMember(Value = "NOT_SENT")]
        NotSent,
        [EnumMember(Value = "SENT")]
        Sent,
        [EnumMember(Value = "DELIVERED")]
        Delivered,
        [EnumMember(Value = "BOUNCED")]
        Bounced,
        [EnumMember(Value = "FAILED")]
        Failed
    }

    public class DocumentTagsTypeItem
    {
        [JsonProperty("id")]
        public string TagId { get; set; }

        [JsonProperty("name")]
        public string TagName { get; set; }

        [JsonProperty("color")]
        public string TagColor { get; set; }
    }

    public class DocumentCustomFieldsTypeItem
    {
        [JsonProperty("id")]
        public string CustomFieldId { get; set; }

        [JsonProperty("name")]
        public string CustomFieldName { get; set; }

        [JsonProperty("type")]
        public string CustomFieldType { get; set; }

        [JsonProperty("value")]
        public string CustomFieldValue { get; set; }
    }

    [Newtonsoft.Json.JsonConverter(typeof(Newtonsoft.Json.Converters.StringEnumConverter))]
    public enum StatusInput
    {
        [EnumMember(Value = "DRAFT")]
        Draft,
        [EnumMember(Value = "PENDING_APPROVAL")]
        PendingApproval,
        [EnumMember(Value = "PENDING")]
        Pending,
        [EnumMember(Value = "COMPLETED")]
        Completed,
        [EnumMember(Value = "EXPIRED")]
        Expired,
        [EnumMember(Value = "CANCELLED")]
        Cancelled,
        [EnumMember(Value = "REJECTED")]
        Rejected,
        [EnumMember(Value = "IMPORTED")]
        Imported
    }

    [Newtonsoft.Json.JsonConverter(typeof(Newtonsoft.Json.Converters.StringEnumConverter))]
    public enum OrderByInput
    {
        [EnumMember(Value = "createdAt")]
        CreatedAt,
        [EnumMember(Value = "updatedAt")]
        UpdatedAt,
        [EnumMember(Value = "name")]
        Name,
        [EnumMember(Value = "completedAt")]
        CompletedAt,
        [EnumMember(Value = "expiresAt")]
        ExpiresAt
    }

    [Newtonsoft.Json.JsonConverter(typeof(Newtonsoft.Json.Converters.StringEnumConverter))]
    public enum OrderDirectionInput
    {
        [EnumMember(Value = "desc")]
        Desc,
        [EnumMember(Value = "asc")]
        Asc
    }

    public class CreateDocumentBodyInput
    {
        public CreateDocumentBodyInput(string documentName)
        {
            this.DocumentName = documentName;
        }

        [JsonProperty("name", DefaultValueHandling = DefaultValueHandling.Include)]
        public string DocumentName { get; set; }

        [JsonProperty("templateId")]
        public string Template { get; set; }

        [JsonProperty("parties")]
        public BodyInputPartiesTypeItem[] Parties { get; set; }

        [JsonProperty("fieldValues")]
        public BodyInputFieldValuesTypeItem[] FieldValues { get; set; }

        [JsonProperty("send")]
        public bool? SendForSigning { get; set; }

        [JsonProperty("externalId")]
        public string ExternalId { get; set; }

        [JsonProperty("expiresAt")]
        public string ExpiresAt { get; set; }

        [JsonProperty("documentMeta")]
        public BodyInputDocumentSettingsType DocumentSettings { get; set; }
    }

    public class BodyInputPartiesTypeItem
    {
        [JsonProperty("name")]
        public string PartyName { get; set; }

        [JsonProperty("email")]
        public string PartyEmail { get; set; }

        [JsonProperty("phone")]
        public string PartyPhone { get; set; }

        [JsonProperty("role")]
        public BodyInputPartiesTypeItemRoleType? Role { get; set; }

        [JsonProperty("signatureMethod")]
        public BodyInputPartiesTypeItemSignatureMethodType? SignatureMethod { get; set; }

        [JsonProperty("signVerification")]
        public BodyInputPartiesTypeItemSignVerificationType? SignVerification { get; set; }

        [JsonProperty("signingOrder")]
        public double? SigningOrder { get; set; }

        [JsonProperty("delivery")]
        public BodyInputPartiesTypeItemDeliveryTypeItem[] Delivery { get; set; }

        [JsonProperty("templatePartyId")]
        public string TemplatePartyId { get; set; }

        [JsonProperty("contactId")]
        public string ContactId { get; set; }

        [JsonProperty("nationalId")]
        public string NationalId { get; set; }

        [JsonProperty("externalId")]
        public string PartyExternalId { get; set; }

        [JsonProperty("company")]
        public BodyInputPartiesTypeItemCompanyType Company { get; set; }
    }

    [Newtonsoft.Json.JsonConverter(typeof(Newtonsoft.Json.Converters.StringEnumConverter))]
    public enum BodyInputPartiesTypeItemRoleType
    {
        [EnumMember(Value = "SIGNER")]
        Signer,
        [EnumMember(Value = "ORGANIZER")]
        Organizer,
        [EnumMember(Value = "REVIEWER")]
        Reviewer
    }

    [Newtonsoft.Json.JsonConverter(typeof(Newtonsoft.Json.Converters.StringEnumConverter))]
    public enum BodyInputPartiesTypeItemSignatureMethodType
    {
        [EnumMember(Value = "DRAWING")]
        Drawing,
        [EnumMember(Value = "CLICK_TO_SIGN")]
        ClickToSign,
        [EnumMember(Value = "SE_BANKID")]
        SeBankid,
        [EnumMember(Value = "NO_BANKID_BIOMETRIC")]
        NoBankidBiometric,
        [EnumMember(Value = "NO_BANKID_HIGH")]
        NoBankidHigh,
        [EnumMember(Value = "NO_QES")]
        NoQes,
        [EnumMember(Value = "DK_MITID")]
        DkMitid,
        [EnumMember(Value = "DK_MITID_ERHVERV")]
        DkMitidErhverv,
        [EnumMember(Value = "FI_FTN")]
        FiFtn,
        [EnumMember(Value = "NL_IDIN")]
        NlIdin,
        [EnumMember(Value = "ZEALID_QES")]
        ZealidQes,
        [EnumMember(Value = "MANUAL")]
        Manual,
        [EnumMember(Value = "NONE")]
        None
    }

    [Newtonsoft.Json.JsonConverter(typeof(Newtonsoft.Json.Converters.StringEnumConverter))]
    public enum BodyInputPartiesTypeItemSignVerificationType
    {
        [EnumMember(Value = "PIN")]
        Pin,
        [EnumMember(Value = "SMS")]
        Sms,
        [EnumMember(Value = "EMAIL")]
        Email,
        [EnumMember(Value = "SE_BANKID")]
        SeBankid,
        [EnumMember(Value = "NO_BANKID_BIOMETRIC")]
        NoBankidBiometric,
        [EnumMember(Value = "NO_BANKID_HIGH")]
        NoBankidHigh,
        [EnumMember(Value = "DK_MITID")]
        DkMitid,
        [EnumMember(Value = "DK_MITID_ERHVERV")]
        DkMitidErhverv,
        [EnumMember(Value = "FI_FTN")]
        FiFtn,
        [EnumMember(Value = "NL_IDIN")]
        NlIdin
    }

    [Newtonsoft.Json.JsonConverter(typeof(Newtonsoft.Json.Converters.StringEnumConverter))]
    public enum BodyInputPartiesTypeItemDeliveryTypeItem
    {
        [EnumMember(Value = "EMAIL")]
        Email,
        [EnumMember(Value = "SMS")]
        Sms,
        [EnumMember(Value = "IN_APP")]
        InApp
    }

    public class BodyInputPartiesTypeItemCompanyType
    {
        [JsonProperty("name")]
        public string CompanyName { get; set; }

        [JsonProperty("orgNumber")]
        public string OrganizationNumber { get; set; }
    }

    public class BodyInputFieldValuesTypeItem
    {
        public BodyInputFieldValuesTypeItem(string fieldKey, string fieldValue)
        {
            this.FieldKey = fieldKey;
            this.FieldValue = fieldValue;
        }

        [JsonProperty("key", DefaultValueHandling = DefaultValueHandling.Include)]
        public string FieldKey { get; set; }

        [JsonProperty("value", DefaultValueHandling = DefaultValueHandling.Include)]
        public string FieldValue { get; set; }
    }

    public class BodyInputDocumentSettingsType
    {
        [JsonProperty("subject")]
        public string EmailSubject { get; set; }

        [JsonProperty("message")]
        public string EmailMessage { get; set; }

        [JsonProperty("language")]
        public BodyInputDocumentSettingsTypeLanguageType? Language { get; set; }

        [JsonProperty("signingMode")]
        public BodyInputDocumentSettingsTypeSigningModeType? SigningMode { get; set; }
    }

    [Newtonsoft.Json.JsonConverter(typeof(Newtonsoft.Json.Converters.StringEnumConverter))]
    public enum BodyInputDocumentSettingsTypeLanguageType
    {
        [EnumMember(Value = "sv")]
        Sv,
        [EnumMember(Value = "en")]
        En,
        [EnumMember(Value = "no")]
        No,
        [EnumMember(Value = "da")]
        Da,
        [EnumMember(Value = "fi")]
        Fi,
        [EnumMember(Value = "de")]
        De,
        [EnumMember(Value = "is")]
        Is,
        [EnumMember(Value = "es")]
        Es,
        [EnumMember(Value = "fr")]
        Fr,
        [EnumMember(Value = "it")]
        It
    }

    [Newtonsoft.Json.JsonConverter(typeof(Newtonsoft.Json.Converters.StringEnumConverter))]
    public enum BodyInputDocumentSettingsTypeSigningModeType
    {
        [EnumMember(Value = "PARALLEL")]
        Parallel,
        [EnumMember(Value = "SEQUENTIAL")]
        Sequential
    }

    public class FieldValueList
    {
        [JsonProperty("data")]
        public FieldValueInfo[] FieldValues { get; set; }
    }

    public class FieldValueInfo
    {
        [JsonProperty("key")]
        public string FieldKey { get; set; }

        [JsonProperty("label")]
        public string FieldLabel { get; set; }

        [JsonProperty("kind")]
        public FieldValueInfoFieldKindType FieldKind { get; set; }

        [JsonProperty("fieldId")]
        public string FieldId { get; set; }

        [JsonProperty("type")]
        public string FieldType { get; set; }

        [JsonProperty("required")]
        public bool FieldRequired { get; set; }

        [JsonProperty("options")]
        public string[] FieldOptions { get; set; }

        [JsonProperty("value")]
        public JToken FieldValue { get; set; }

        [JsonProperty("filledBy")]
        public FieldValueInfoFilledByType FilledBy { get; set; }

        [JsonProperty("partyId")]
        public string FillingPartyId { get; set; }
    }

    [Newtonsoft.Json.JsonConverter(typeof(Newtonsoft.Json.Converters.StringEnumConverter))]
    public enum FieldValueInfoFieldKindType
    {
        [EnumMember(Value = "FORM")]
        Form,
        [EnumMember(Value = "PDF_ACROFORM")]
        PdfAcroform,
        [EnumMember(Value = "PDF_PLACED")]
        PdfPlaced,
        [EnumMember(Value = "INLINE")]
        Inline
    }

    [Newtonsoft.Json.JsonConverter(typeof(Newtonsoft.Json.Converters.StringEnumConverter))]
    public enum FieldValueInfoFilledByType
    {
        [EnumMember(Value = "SENDER")]
        Sender,
        [EnumMember(Value = "SIGNER")]
        Signer
    }

    public class FillFieldsResult
    {
        [JsonProperty("results")]
        public FillFieldsResultResultsTypeItem[] Results { get; set; }

        [JsonProperty("remaining")]
        public string[] RemainingKeys { get; set; }

        [JsonProperty("data")]
        public FieldValueInfo[] FieldValues { get; set; }
    }

    public class FillFieldsResultResultsTypeItem
    {
        [JsonProperty("key")]
        public string FieldKey { get; set; }

        [JsonProperty("success")]
        public bool Success { get; set; }

        [JsonProperty("error")]
        public FillFieldsResultResultsTypeItemErrorType Error { get; set; }
    }

    public class FillFieldsResultResultsTypeItemErrorType
    {
        [JsonProperty("code")]
        public string ErrorCode { get; set; }

        [JsonProperty("message")]
        public string ErrorMessage { get; set; }
    }

    public class FillFieldsBodyInput
    {
        public FillFieldsBodyInput(BodyInputValuesTypeItem[] values)
        {
            this.Values = values;
        }

        [JsonProperty("values", DefaultValueHandling = DefaultValueHandling.Include)]
        public BodyInputValuesTypeItem[] Values { get; set; }
    }

    public class BodyInputValuesTypeItem
    {
        public BodyInputValuesTypeItem(string fieldKey, string fieldValue)
        {
            this.FieldKey = fieldKey;
            this.FieldValue = fieldValue;
        }

        [JsonProperty("key", DefaultValueHandling = DefaultValueHandling.Include)]
        public string FieldKey { get; set; }

        [JsonProperty("value", DefaultValueHandling = DefaultValueHandling.Include)]
        public string FieldValue { get; set; }
    }

    public class SendDocumentBodyInput
    {
        [JsonProperty("customMessage")]
        public string CustomMessage { get; set; }
    }

    public class DocumentFile
    {
        [JsonProperty("type")]
        public DocumentFileFileTypeType FileType { get; set; }

        [JsonProperty("url")]
        public string FileUrl { get; set; }

        [JsonProperty("expiresAt")]
        public string UrlExpiresAt { get; set; }
    }

    [Newtonsoft.Json.JsonConverter(typeof(Newtonsoft.Json.Converters.StringEnumConverter))]
    public enum DocumentFileFileTypeType
    {
        [EnumMember(Value = "SIGNED")]
        Signed,
        [EnumMember(Value = "ORIGINAL")]
        Original,
        [EnumMember(Value = "JOURNAL")]
        Journal
    }

    [Newtonsoft.Json.JsonConverter(typeof(Newtonsoft.Json.Converters.StringEnumConverter))]
    public enum TypeInput
    {
        [EnumMember(Value = "SIGNED")]
        Signed,
        [EnumMember(Value = "ORIGINAL")]
        Original,
        [EnumMember(Value = "JOURNAL")]
        Journal
    }

    public class OnDocumentEventBodyInput
    {
        public OnDocumentEventBodyInput(BodyInputEventsTypeItem[] events)
        {
            this.Events = events;
        }

        [JsonProperty("url", DefaultValueHandling = DefaultValueHandling.Include)]
        internal string CallbackUrl { get; set; } = "#{listCallbackUrl()}";

        [JsonProperty("events", DefaultValueHandling = DefaultValueHandling.Include)]
        public BodyInputEventsTypeItem[] Events { get; set; }

        [JsonProperty("apiVersion", DefaultValueHandling = DefaultValueHandling.Include)]
        internal string ApiVersion { get; set; } = "2026-10";
    }

    [Newtonsoft.Json.JsonConverter(typeof(Newtonsoft.Json.Converters.StringEnumConverter))]
    public enum BodyInputEventsTypeItem
    {
        [EnumMember(Value = "document.created")]
        DocumentCreated,
        [EnumMember(Value = "document.sent")]
        DocumentSent,
        [EnumMember(Value = "document.fully_signed")]
        DocumentFullySigned,
        [EnumMember(Value = "document.completed")]
        DocumentCompleted,
        [EnumMember(Value = "document.rejected")]
        DocumentRejected,
        [EnumMember(Value = "document.expired")]
        DocumentExpired,
        [EnumMember(Value = "document.withdrawn")]
        DocumentWithdrawn,
        [EnumMember(Value = "document.updated")]
        DocumentUpdated,
        [EnumMember(Value = "document.deleted")]
        DocumentDeleted,
        [EnumMember(Value = "document.restored")]
        DocumentRestored,
        [EnumMember(Value = "document.archived")]
        DocumentArchived,
        [EnumMember(Value = "document.unarchived")]
        DocumentUnarchived,
        [EnumMember(Value = "document.expiration_extended")]
        DocumentExpirationExtended,
        [EnumMember(Value = "document.expiring_soon")]
        DocumentExpiringSoon,
        [EnumMember(Value = "document.party.sent")]
        PartyInvited,
        [EnumMember(Value = "document.party.delivery_failed")]
        PartyInvitationFailed,
        [EnumMember(Value = "document.party.opened")]
        PartyOpenedDocument,
        [EnumMember(Value = "document.party.read")]
        PartyReadDocument,
        [EnumMember(Value = "document.party.signed")]
        PartySigned,
        [EnumMember(Value = "document.party.rejected")]
        PartyRejected,
        [EnumMember(Value = "document.party.delegated")]
        PartyDelegatedSigning,
        [EnumMember(Value = "document.party.auth_failed")]
        PartyIdentificationFailed,
        [EnumMember(Value = "document.party.verified")]
        PartyVerified,
        [EnumMember(Value = "document.party.updated")]
        PartyUpdated,
        [EnumMember(Value = "document.party.added")]
        PartyAdded,
        [EnumMember(Value = "document.party.removed")]
        PartyRemoved,
        [EnumMember(Value = "document.party.reminded")]
        PartyReminded
    }
}

namespace Microsoft.Azure.Workflows.Sdk
{
    using Microsoft.Azure.Workflows.Sdk.Connectors.Sajn;

    public partial class WorkflowManagedActions
    {
        public SajnActions Sajn(string connectionId) => new SajnActions(connectionId);
    }

    public partial class WorkflowManagedTriggers
    {
        public SajnTriggers Sajn(string connectionId) => new SajnTriggers(connectionId);
    }
}