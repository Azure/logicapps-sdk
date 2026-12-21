//------------------------------------------------------------
// Copyright (c) Microsoft Corporation.  All rights reserved.
//------------------------------------------------------------

namespace Microsoft.Azure.Workflows.Sdk.Connectors.Esign
{
    using System.Linq.Expressions;
    using Microsoft.Azure.Workflows.Sdk.Expressions;
    using System.Runtime.Serialization;
    using Newtonsoft.Json;
    using Newtonsoft.Json.Linq;

    public class EsignActions([ConnectionName] string connectionId)
    {
        [ConnectorOperation(Type = ConnectorType.ApiManagement, ConnectorName = "esign")]
        public IBodyWorkflowAction<UploadFileResponse, ApiConnectionActionConfiguration> UploadFile(Expression<Func<UploadFileBodyInput>> body)
        {
            var __workflow_body = WorkflowExpression.Compile(body, nameof(body), required: true);
            return new DeferredBodyAction<UploadFileResponse, ApiConnectionActionConfiguration>(() =>
            {
                var apiCallPath = "/v3/pa_uploads";
                var apiCallHttpMethod = "post";
                var callPayload = new ApiConnectionActionInput(apiCallPath, apiCallHttpMethod, connectionId);
                callPayload.Headers["Content-Type"] = Convert.ToString("application/json");
                callPayload.Body = ExpressionConverter.ConvertO(__workflow_body);
                return new ApiConnectionAction<UploadFileResponse>(callPayload);
            });
        }

        [ConnectorOperation(Type = ConnectorType.ApiManagement, ConnectorName = "esign")]
        public IWorkflowAction<ApiConnectionActionConfiguration> CreateEnvelopeFromTemplate(Expression<Func<CreateEnvelopeFromTemplateBodyInput>> body)
        {
            var __workflow_body = WorkflowExpression.Compile(body, nameof(body), required: true);
            return new DeferredWorkflowAction<ApiConnectionActionConfiguration>(() =>
            {
                var apiCallPath = "/v3/pa_envelopes";
                var apiCallHttpMethod = "post";
                var callPayload = new ApiConnectionActionInput(apiCallPath, apiCallHttpMethod, connectionId);
                callPayload.Headers["Content-Type"] = Convert.ToString("application/json");
                callPayload.Body = ExpressionConverter.ConvertO(__workflow_body);
                return new ApiConnectionAction(callPayload);
            });
        }

        [ConnectorOperation(Type = ConnectorType.ApiManagement, ConnectorName = "esign")]
        public IBodyWorkflowAction<CreateEnvelopeResponse, ApiConnectionActionConfiguration> CreateEnvelope(Expression<Func<CreateEnvelopeBodyInput>> body)
        {
            var __workflow_body = WorkflowExpression.Compile(body, nameof(body), required: true);
            return new DeferredBodyAction<CreateEnvelopeResponse, ApiConnectionActionConfiguration>(() =>
            {
                var apiCallPath = "/v3/pa_send_envelope";
                var apiCallHttpMethod = "post";
                var callPayload = new ApiConnectionActionInput(apiCallPath, apiCallHttpMethod, connectionId);
                callPayload.Headers["Content-Type"] = Convert.ToString("application/json");
                callPayload.Body = ExpressionConverter.ConvertO(__workflow_body);
                return new ApiConnectionAction<CreateEnvelopeResponse>(callPayload);
            });
        }
    }

    public class EsignTriggers([ConnectionName] string connectionId)
    {
        [ConnectorOperation(Type = ConnectorType.ApiManagement, ConnectorName = "esign")]
        public IWorkflowTrigger<ApiConnectionPollingTriggerConfiguration> SignDocument()
        {
            return new DeferredWorkflowTrigger<ApiConnectionPollingTriggerConfiguration>(() =>
            {
                var apiCallPath = "/v3/pa_create_webhook";
                var apiCallHttpMethod = "post";
                var callPayload = new ApiConnectionActionInput(apiCallPath, apiCallHttpMethod, connectionId);
                callPayload.Body = new SignDocumentBodyInput().ToJToken();
                return new ApiConnectionPollingTrigger(callPayload);
            });
        }

        [ConnectorOperation(Type = ConnectorType.ApiManagement, ConnectorName = "esign")]
        public IWorkflowTrigger<ApiConnectionPollingTriggerConfiguration> CreatedEnvelope()
        {
            return new DeferredWorkflowTrigger<ApiConnectionPollingTriggerConfiguration>(() =>
            {
                var apiCallPath = "/v3/pa_create_webhook_two";
                var apiCallHttpMethod = "post";
                var callPayload = new ApiConnectionActionInput(apiCallPath, apiCallHttpMethod, connectionId);
                callPayload.Body = new CreatedEnvelopeBodyInput().ToJToken();
                return new ApiConnectionPollingTrigger(callPayload);
            });
        }

        [ConnectorOperation(Type = ConnectorType.ApiManagement, ConnectorName = "esign")]
        public IWorkflowTrigger<ApiConnectionPollingTriggerConfiguration> CompletedEnvelope()
        {
            return new DeferredWorkflowTrigger<ApiConnectionPollingTriggerConfiguration>(() =>
            {
                var apiCallPath = "/v3/pa_create_webhook_three";
                var apiCallHttpMethod = "post";
                var callPayload = new ApiConnectionActionInput(apiCallPath, apiCallHttpMethod, connectionId);
                callPayload.Body = new CompletedEnvelopeBodyInput().ToJToken();
                return new ApiConnectionPollingTrigger(callPayload);
            });
        }
    }

    public class UploadFileResponse
    {
        [JsonProperty("id")]
        public string Id { get; set; }

        [JsonProperty("title")]
        public string Title { get; set; }

        [JsonProperty("subject")]
        public string Subject { get; set; }

        [JsonProperty("description")]
        public string Description { get; set; }

        [JsonProperty("envelope_status")]
        public string EnvelopeStatus { get; set; }

        [JsonProperty("href")]
        public string Href { get; set; }

        [JsonProperty("language")]
        public string Language { get; set; }

        [JsonProperty("thumbnail")]
        public string Thumbnail { get; set; }

        [JsonProperty("documents")]
        public UploadFileResponseDocumentsTypeItem[] Documents { get; set; }

        [JsonProperty("signers")]
        public UploadFileResponseSignersTypeItem[] Signers { get; set; }

        [JsonProperty("envelope_options")]
        public UploadFileResponseEnvelopeOptionsType EnvelopeOptions { get; set; }

        [JsonProperty("envelope_meta")]
        public UploadFileResponseEnvelopeMetaType EnvelopeMeta { get; set; }

        [JsonProperty("tags")]
        public UploadFileResponseTagsTypeItem[] Tags { get; set; }
    }

    public class UploadFileResponseDocumentsTypeItem
    {
        [JsonProperty("id")]
        public string Id { get; set; }

        [JsonProperty("title")]
        public string Title { get; set; }

        [JsonProperty("document_status")]
        public string DocumentStatus { get; set; }

        [JsonProperty("upload_file")]
        public UploadFileResponseDocumentsTypeItemUploadFileType UploadFile { get; set; }

        [JsonProperty("document_file")]
        public UploadFileResponseDocumentsTypeItemDocumentFileType DocumentFile { get; set; }

        [JsonProperty("attachment_files")]
        public UploadFileResponseDocumentsTypeItemAttachmentFilesTypeItem[] AttachmentFiles { get; set; }

        [JsonProperty("last_interaction")]
        public string LastInteraction { get; set; }

        [JsonProperty("document_fields")]
        public UploadFileResponseDocumentsTypeItemDocumentFieldsTypeItem[] DocumentFields { get; set; }
    }

    public class UploadFileResponseDocumentsTypeItemUploadFileType
    {
        [JsonProperty("id")]
        public string Id { get; set; }

        [JsonProperty("uri")]
        public string Uri { get; set; }

        [JsonProperty("file_name")]
        public string FileName { get; set; }

        [JsonProperty("file_size")]
        public int FileSize { get; set; }

        [JsonProperty("processing")]
        public bool Processing { get; set; }

        [JsonProperty("date_created")]
        public string DateCreated { get; set; }

        [JsonProperty("pages")]
        public int Pages { get; set; }

        [JsonProperty("thumbnail")]
        public string Thumbnail { get; set; }

        [JsonProperty("type")]
        public string Type { get; set; }

        [JsonProperty("href")]
        public string Href { get; set; }

        [JsonProperty("images")]
        public UploadFileResponseDocumentsTypeItemUploadFileTypeImagesTypeItem[] Images { get; set; }
    }

    public class UploadFileResponseDocumentsTypeItemUploadFileTypeImagesTypeItem
    {
        [JsonProperty("url")]
        public string Url { get; set; }

        [JsonProperty("thumb_url")]
        public string ThumbUrl { get; set; }
    }

    public class UploadFileResponseDocumentsTypeItemDocumentFileType
    {
        [JsonProperty("uri")]
        public string Uri { get; set; }

        [JsonProperty("pages")]
        public int Pages { get; set; }

        [JsonProperty("signature_certificate_page")]
        public int SignatureCertificatePage { get; set; }

        [JsonProperty("images")]
        public UploadFileResponseDocumentsTypeItemDocumentFileTypeImagesTypeItem[] Images { get; set; }
    }

    public class UploadFileResponseDocumentsTypeItemDocumentFileTypeImagesTypeItem
    {
        [JsonProperty("url")]
        public string Url { get; set; }

        [JsonProperty("thumb_url")]
        public string ThumbUrl { get; set; }
    }

    public class UploadFileResponseDocumentsTypeItemAttachmentFilesTypeItem
    {
        [JsonProperty("id")]
        public string Id { get; set; }

        [JsonProperty("uri")]
        public string Uri { get; set; }

        [JsonProperty("file_name")]
        public string FileName { get; set; }

        [JsonProperty("file_size")]
        public int FileSize { get; set; }

        [JsonProperty("processing")]
        public bool Processing { get; set; }

        [JsonProperty("date_created")]
        public string DateCreated { get; set; }

        [JsonProperty("pages")]
        public int Pages { get; set; }

        [JsonProperty("thumbnail")]
        public string Thumbnail { get; set; }

        [JsonProperty("type")]
        public string Type { get; set; }

        [JsonProperty("href")]
        public string Href { get; set; }

        [JsonProperty("images")]
        public UploadFileResponseDocumentsTypeItemAttachmentFilesTypeItemImagesTypeItem[] Images { get; set; }
    }

    public class UploadFileResponseDocumentsTypeItemAttachmentFilesTypeItemImagesTypeItem
    {
        [JsonProperty("url")]
        public string Url { get; set; }

        [JsonProperty("thumb_url")]
        public string ThumbUrl { get; set; }
    }

    public class UploadFileResponseDocumentsTypeItemDocumentFieldsTypeItem
    {
        [JsonProperty("id")]
        public string Id { get; set; }

        [JsonProperty("signer_email")]
        public string SignerEmail { get; set; }

        [JsonProperty("signer_id")]
        public string SignerId { get; set; }

        [JsonProperty("field_type")]
        public string FieldType { get; set; }

        [JsonProperty("field_required")]
        public bool FieldRequired { get; set; }

        [JsonProperty("field_placeholder")]
        public string FieldPlaceholder { get; set; }

        [JsonProperty("field_amount")]
        public string FieldAmount { get; set; }

        [JsonProperty("field_value")]
        public string FieldValue { get; set; }

        [JsonProperty("field_dropdown_options")]
        public string[] FieldDropdownOptions { get; set; }

        [JsonProperty("document_position")]
        public UploadFileResponseDocumentsTypeItemDocumentFieldsTypeItemDocumentPositionType DocumentPosition { get; set; }
    }

    public class UploadFileResponseDocumentsTypeItemDocumentFieldsTypeItemDocumentPositionType
    {
        [JsonProperty("x")]
        public string X { get; set; }

        [JsonProperty("y")]
        public string Y { get; set; }

        [JsonProperty("width")]
        public string Width { get; set; }

        [JsonProperty("height")]
        public string Height { get; set; }

        [JsonProperty("size")]
        public string Size { get; set; }

        [JsonProperty("page")]
        public int Page { get; set; }
    }

    public class UploadFileResponseSignersTypeItem
    {
        [JsonProperty("id")]
        public string Id { get; set; }

        [JsonProperty("name")]
        public string Name { get; set; }

        [JsonProperty("email")]
        public string Email { get; set; }

        [JsonProperty("viewed")]
        public UploadFileResponseSignersTypeItemViewedType Viewed { get; set; }

        [JsonProperty("envelope_status")]
        public UploadFileResponseSignersTypeItemEnvelopeStatusType EnvelopeStatus { get; set; }

        [JsonProperty("individual_document_status")]
        public UploadFileResponseSignersTypeItemIndividualDocumentStatusTypeItem[] IndividualDocumentStatus { get; set; }

        [JsonProperty("signer_details")]
        public UploadFileResponseSignersTypeItemSignerDetailsType SignerDetails { get; set; }
    }

    public class UploadFileResponseSignersTypeItemViewedType
    {
        [JsonProperty("last")]
        public string Last { get; set; }

        [JsonProperty("amount_of_times")]
        public int AmountOfTimes { get; set; }
    }

    public class UploadFileResponseSignersTypeItemEnvelopeStatusType
    {
        [JsonProperty("status")]
        public string Status { get; set; }

        [JsonProperty("signed_at")]
        public string SignedAt { get; set; }

        [JsonProperty("declined_at")]
        public string DeclinedAt { get; set; }
    }

    public class UploadFileResponseSignersTypeItemIndividualDocumentStatusTypeItem
    {
        [JsonProperty("document_id")]
        public string DocumentId { get; set; }

        [JsonProperty("status")]
        public string Status { get; set; }

        [JsonProperty("signed_at")]
        public string SignedAt { get; set; }

        [JsonProperty("declined_at")]
        public string DeclinedAt { get; set; }

        [JsonProperty("declined_reason")]
        public string DeclinedReason { get; set; }
    }

    public class UploadFileResponseSignersTypeItemSignerDetailsType
    {
        [JsonProperty("authenticated_user")]
        public bool AuthenticatedUser { get; set; }

        [JsonProperty("current_sequential_signer")]
        public bool CurrentSequentialSigner { get; set; }

        [JsonProperty("registered_user")]
        public bool RegisteredUser { get; set; }

        [JsonProperty("id_checker_document")]
        public string IdCheckerDocument { get; set; }
    }

    public class UploadFileResponseEnvelopeOptionsType
    {
        [JsonProperty("dont_send_signing_emails")]
        public bool DontSendSigningEmails { get; set; }

        [JsonProperty("sign_in_sequential_order")]
        public bool SignInSequentialOrder { get; set; }
    }

    public class UploadFileResponseEnvelopeMetaType
    {
        [JsonProperty("last_interaction")]
        public string LastInteraction { get; set; }

        [JsonProperty("created_at")]
        public string CreatedAt { get; set; }

        [JsonProperty("audit_trail")]
        public UploadFileResponseEnvelopeMetaTypeAuditTrailTypeItem[] AuditTrail { get; set; }

        [JsonProperty("author")]
        public UploadFileResponseEnvelopeMetaTypeAuthorType Author { get; set; }
    }

    public class UploadFileResponseEnvelopeMetaTypeAuditTrailTypeItem
    {
        [JsonProperty("type")]
        public string Type { get; set; }

        [JsonProperty("datetime")]
        public string Datetime { get; set; }

        [JsonProperty("action")]
        public string Action { get; set; }

        [JsonProperty("concern")]
        public UploadFileResponseEnvelopeMetaTypeAuditTrailTypeItemConcernType Concern { get; set; }

        [JsonProperty("resource")]
        public UploadFileResponseEnvelopeMetaTypeAuditTrailTypeItemResourceType Resource { get; set; }
    }

    public class UploadFileResponseEnvelopeMetaTypeAuditTrailTypeItemConcernType
    {
        [JsonProperty("name")]
        public string Name { get; set; }

        [JsonProperty("email_address")]
        public string EmailAddress { get; set; }
    }

    public class UploadFileResponseEnvelopeMetaTypeAuditTrailTypeItemResourceType
    {
        [JsonProperty("instance")]
        public string Instance { get; set; }

        [JsonProperty("name")]
        public string Name { get; set; }

        [JsonProperty("id")]
        public string Id { get; set; }
    }

    public class UploadFileResponseEnvelopeMetaTypeAuthorType
    {
        [JsonProperty("name")]
        public string Name { get; set; }

        [JsonProperty("email")]
        public string Email { get; set; }
    }

    public class UploadFileResponseTagsTypeItem
    {
        [JsonProperty("name")]
        public string Name { get; set; }
    }

    public class UploadFileBodyInput
    {
        public UploadFileBodyInput(string base64, string title)
        {
            this.Base64 = base64;
            this.Title = title;
        }

        [JsonProperty("base64", DefaultValueHandling = DefaultValueHandling.Include)]
        public string Base64 { get; set; }

        [JsonProperty("extension", DefaultValueHandling = DefaultValueHandling.Include)]
        internal string Extension { get; set; } = "pdf";

        [JsonProperty("title", DefaultValueHandling = DefaultValueHandling.Include)]
        public string Title { get; set; }

        [JsonProperty("type", DefaultValueHandling = DefaultValueHandling.Include)]
        internal string Type { get; set; } = "document";
    }

    public class CreateEnvelopeFromTemplateBodyInput
    {
        [JsonProperty("id")]
        public string Id { get; set; }

        [JsonProperty("template_title")]
        public string TemplateTitle { get; set; }

        [JsonProperty("upload_file")]
        public string UploadFile { get; set; }

        [JsonProperty("subject")]
        public string Subject { get; set; }

        [JsonProperty("signers")]
        public CreateEnvelopeFromTemplateBodyInputSignersTypeItem[] Signers { get; set; }
    }

    public class CreateEnvelopeFromTemplateBodyInputSignersTypeItem
    {
        [JsonProperty("name")]
        public string Name { get; set; }

        [JsonProperty("email")]
        public string Email { get; set; }
    }

    public class CreateEnvelopeResponse
    {
        [JsonProperty("id")]
        public string Id { get; set; }

        [JsonProperty("title")]
        public string Title { get; set; }

        [JsonProperty("subject")]
        public string Subject { get; set; }

        [JsonProperty("description")]
        public string Description { get; set; }

        [JsonProperty("envelope_status")]
        public string EnvelopeStatus { get; set; }

        [JsonProperty("href")]
        public string Href { get; set; }

        [JsonProperty("language")]
        public string Language { get; set; }

        [JsonProperty("thumbnail")]
        public string Thumbnail { get; set; }

        [JsonProperty("documents")]
        public CreateEnvelopeResponseDocumentsTypeItem[] Documents { get; set; }

        [JsonProperty("signers")]
        public CreateEnvelopeResponseSignersTypeItem[] Signers { get; set; }

        [JsonProperty("envelope_options")]
        public CreateEnvelopeResponseEnvelopeOptionsType EnvelopeOptions { get; set; }

        [JsonProperty("envelope_meta")]
        public CreateEnvelopeResponseEnvelopeMetaType EnvelopeMeta { get; set; }

        [JsonProperty("tags")]
        public CreateEnvelopeResponseTagsTypeItem[] Tags { get; set; }
    }

    public class CreateEnvelopeResponseDocumentsTypeItem
    {
        [JsonProperty("id")]
        public string Id { get; set; }

        [JsonProperty("title")]
        public string Title { get; set; }

        [JsonProperty("document_status")]
        public string DocumentStatus { get; set; }

        [JsonProperty("upload_file")]
        public CreateEnvelopeResponseDocumentsTypeItemUploadFileType UploadFile { get; set; }

        [JsonProperty("document_file")]
        public CreateEnvelopeResponseDocumentsTypeItemDocumentFileType DocumentFile { get; set; }

        [JsonProperty("attachment_files")]
        public CreateEnvelopeResponseDocumentsTypeItemAttachmentFilesTypeItem[] AttachmentFiles { get; set; }

        [JsonProperty("last_interaction")]
        public string LastInteraction { get; set; }

        [JsonProperty("document_fields")]
        public CreateEnvelopeResponseDocumentsTypeItemDocumentFieldsTypeItem[] DocumentFields { get; set; }
    }

    public class CreateEnvelopeResponseDocumentsTypeItemUploadFileType
    {
        [JsonProperty("id")]
        public string Id { get; set; }

        [JsonProperty("uri")]
        public string Uri { get; set; }

        [JsonProperty("file_name")]
        public string FileName { get; set; }

        [JsonProperty("file_size")]
        public int FileSize { get; set; }

        [JsonProperty("processing")]
        public bool Processing { get; set; }

        [JsonProperty("date_created")]
        public string DateCreated { get; set; }

        [JsonProperty("pages")]
        public int Pages { get; set; }

        [JsonProperty("thumbnail")]
        public string Thumbnail { get; set; }

        [JsonProperty("type")]
        public string Type { get; set; }

        [JsonProperty("href")]
        public string Href { get; set; }

        [JsonProperty("images")]
        public CreateEnvelopeResponseDocumentsTypeItemUploadFileTypeImagesTypeItem[] Images { get; set; }
    }

    public class CreateEnvelopeResponseDocumentsTypeItemUploadFileTypeImagesTypeItem
    {
        [JsonProperty("url")]
        public string Url { get; set; }

        [JsonProperty("thumb_url")]
        public string ThumbUrl { get; set; }
    }

    public class CreateEnvelopeResponseDocumentsTypeItemDocumentFileType
    {
        [JsonProperty("uri")]
        public string Uri { get; set; }

        [JsonProperty("pages")]
        public int Pages { get; set; }

        [JsonProperty("signature_certificate_page")]
        public int SignatureCertificatePage { get; set; }

        [JsonProperty("images")]
        public CreateEnvelopeResponseDocumentsTypeItemDocumentFileTypeImagesTypeItem[] Images { get; set; }
    }

    public class CreateEnvelopeResponseDocumentsTypeItemDocumentFileTypeImagesTypeItem
    {
        [JsonProperty("url")]
        public string Url { get; set; }

        [JsonProperty("thumb_url")]
        public string ThumbUrl { get; set; }
    }

    public class CreateEnvelopeResponseDocumentsTypeItemAttachmentFilesTypeItem
    {
        [JsonProperty("id")]
        public string Id { get; set; }

        [JsonProperty("uri")]
        public string Uri { get; set; }

        [JsonProperty("file_name")]
        public string FileName { get; set; }

        [JsonProperty("file_size")]
        public int FileSize { get; set; }

        [JsonProperty("processing")]
        public bool Processing { get; set; }

        [JsonProperty("date_created")]
        public string DateCreated { get; set; }

        [JsonProperty("pages")]
        public int Pages { get; set; }

        [JsonProperty("thumbnail")]
        public string Thumbnail { get; set; }

        [JsonProperty("type")]
        public string Type { get; set; }

        [JsonProperty("href")]
        public string Href { get; set; }

        [JsonProperty("images")]
        public CreateEnvelopeResponseDocumentsTypeItemAttachmentFilesTypeItemImagesTypeItem[] Images { get; set; }
    }

    public class CreateEnvelopeResponseDocumentsTypeItemAttachmentFilesTypeItemImagesTypeItem
    {
        [JsonProperty("url")]
        public string Url { get; set; }

        [JsonProperty("thumb_url")]
        public string ThumbUrl { get; set; }
    }

    public class CreateEnvelopeResponseDocumentsTypeItemDocumentFieldsTypeItem
    {
        [JsonProperty("id")]
        public string Id { get; set; }

        [JsonProperty("signer_email")]
        public string SignerEmail { get; set; }

        [JsonProperty("signer_id")]
        public string SignerId { get; set; }

        [JsonProperty("field_type")]
        public string FieldType { get; set; }

        [JsonProperty("field_required")]
        public bool FieldRequired { get; set; }

        [JsonProperty("field_placeholder")]
        public string FieldPlaceholder { get; set; }

        [JsonProperty("field_amount")]
        public string FieldAmount { get; set; }

        [JsonProperty("field_value")]
        public string FieldValue { get; set; }

        [JsonProperty("field_dropdown_options")]
        public string[] FieldDropdownOptions { get; set; }

        [JsonProperty("document_position")]
        public CreateEnvelopeResponseDocumentsTypeItemDocumentFieldsTypeItemDocumentPositionType DocumentPosition { get; set; }
    }

    public class CreateEnvelopeResponseDocumentsTypeItemDocumentFieldsTypeItemDocumentPositionType
    {
        [JsonProperty("x")]
        public string X { get; set; }

        [JsonProperty("y")]
        public string Y { get; set; }

        [JsonProperty("width")]
        public string Width { get; set; }

        [JsonProperty("height")]
        public string Height { get; set; }

        [JsonProperty("size")]
        public string Size { get; set; }

        [JsonProperty("page")]
        public int Page { get; set; }
    }

    public class CreateEnvelopeResponseSignersTypeItem
    {
        [JsonProperty("id")]
        public string Id { get; set; }

        [JsonProperty("name")]
        public string Name { get; set; }

        [JsonProperty("email")]
        public string Email { get; set; }

        [JsonProperty("viewed")]
        public CreateEnvelopeResponseSignersTypeItemViewedType Viewed { get; set; }

        [JsonProperty("envelope_status")]
        public CreateEnvelopeResponseSignersTypeItemEnvelopeStatusType EnvelopeStatus { get; set; }

        [JsonProperty("individual_document_status")]
        public CreateEnvelopeResponseSignersTypeItemIndividualDocumentStatusTypeItem[] IndividualDocumentStatus { get; set; }

        [JsonProperty("signer_details")]
        public CreateEnvelopeResponseSignersTypeItemSignerDetailsType SignerDetails { get; set; }
    }

    public class CreateEnvelopeResponseSignersTypeItemViewedType
    {
        [JsonProperty("last")]
        public string Last { get; set; }

        [JsonProperty("amount_of_times")]
        public int AmountOfTimes { get; set; }
    }

    public class CreateEnvelopeResponseSignersTypeItemEnvelopeStatusType
    {
        [JsonProperty("status")]
        public string Status { get; set; }

        [JsonProperty("signed_at")]
        public string SignedAt { get; set; }

        [JsonProperty("declined_at")]
        public string DeclinedAt { get; set; }
    }

    public class CreateEnvelopeResponseSignersTypeItemIndividualDocumentStatusTypeItem
    {
        [JsonProperty("document_id")]
        public string DocumentId { get; set; }

        [JsonProperty("status")]
        public string Status { get; set; }

        [JsonProperty("signed_at")]
        public string SignedAt { get; set; }

        [JsonProperty("declined_at")]
        public string DeclinedAt { get; set; }

        [JsonProperty("declined_reason")]
        public string DeclinedReason { get; set; }
    }

    public class CreateEnvelopeResponseSignersTypeItemSignerDetailsType
    {
        [JsonProperty("authenticated_user")]
        public bool AuthenticatedUser { get; set; }

        [JsonProperty("current_sequential_signer")]
        public bool CurrentSequentialSigner { get; set; }

        [JsonProperty("registered_user")]
        public bool RegisteredUser { get; set; }

        [JsonProperty("id_checker_document")]
        public string IdCheckerDocument { get; set; }
    }

    public class CreateEnvelopeResponseEnvelopeOptionsType
    {
        [JsonProperty("dont_send_signing_emails")]
        public bool DontSendSigningEmails { get; set; }

        [JsonProperty("sign_in_sequential_order")]
        public bool SignInSequentialOrder { get; set; }
    }

    public class CreateEnvelopeResponseEnvelopeMetaType
    {
        [JsonProperty("last_interaction")]
        public string LastInteraction { get; set; }

        [JsonProperty("created_at")]
        public string CreatedAt { get; set; }

        [JsonProperty("audit_trail")]
        public CreateEnvelopeResponseEnvelopeMetaTypeAuditTrailTypeItem[] AuditTrail { get; set; }

        [JsonProperty("author")]
        public CreateEnvelopeResponseEnvelopeMetaTypeAuthorType Author { get; set; }
    }

    public class CreateEnvelopeResponseEnvelopeMetaTypeAuditTrailTypeItem
    {
        [JsonProperty("type")]
        public string Type { get; set; }

        [JsonProperty("datetime")]
        public string Datetime { get; set; }

        [JsonProperty("action")]
        public string Action { get; set; }

        [JsonProperty("concern")]
        public CreateEnvelopeResponseEnvelopeMetaTypeAuditTrailTypeItemConcernType Concern { get; set; }

        [JsonProperty("resource")]
        public CreateEnvelopeResponseEnvelopeMetaTypeAuditTrailTypeItemResourceType Resource { get; set; }
    }

    public class CreateEnvelopeResponseEnvelopeMetaTypeAuditTrailTypeItemConcernType
    {
        [JsonProperty("name")]
        public string Name { get; set; }

        [JsonProperty("email_address")]
        public string EmailAddress { get; set; }
    }

    public class CreateEnvelopeResponseEnvelopeMetaTypeAuditTrailTypeItemResourceType
    {
        [JsonProperty("instance")]
        public string Instance { get; set; }

        [JsonProperty("name")]
        public string Name { get; set; }

        [JsonProperty("id")]
        public string Id { get; set; }
    }

    public class CreateEnvelopeResponseEnvelopeMetaTypeAuthorType
    {
        [JsonProperty("name")]
        public string Name { get; set; }

        [JsonProperty("email")]
        public string Email { get; set; }
    }

    public class CreateEnvelopeResponseTagsTypeItem
    {
        [JsonProperty("id")]
        public string Id { get; set; }

        [JsonProperty("name")]
        public string Name { get; set; }
    }

    public class CreateEnvelopeBodyInput
    {
        public CreateEnvelopeBodyInput(string title, BodyInputDocumentsTypeItem[] documents, CreateEnvelopeBodyInputSignersTypeItem[] signers)
        {
            this.Title = title;
            this.Documents = documents;
            this.Signers = signers;
        }

        [JsonProperty("title", DefaultValueHandling = DefaultValueHandling.Include)]
        public string Title { get; set; }

        [JsonProperty("subject")]
        public string Subject { get; set; }

        [JsonProperty("description")]
        public string Description { get; set; }

        [JsonProperty("documents", DefaultValueHandling = DefaultValueHandling.Include)]
        public BodyInputDocumentsTypeItem[] Documents { get; set; }

        [JsonProperty("signers", DefaultValueHandling = DefaultValueHandling.Include)]
        public CreateEnvelopeBodyInputSignersTypeItem[] Signers { get; set; }

        [JsonProperty("envelope_options")]
        public BodyInputEnvelopeOptionsType EnvelopeOptions { get; set; }

        [JsonProperty("carbon_copies")]
        public BodyInputCarbonCopiesTypeItem[] CarbonCopies { get; set; }
    }

    public class BodyInputDocumentsTypeItem
    {
        public BodyInputDocumentsTypeItem(string title, BodyInputDocumentsTypeItemUploadFileType uploadFile)
        {
            this.Title = title;
            this.UploadFile = uploadFile;
        }

        [JsonProperty("title", DefaultValueHandling = DefaultValueHandling.Include)]
        public string Title { get; set; }

        [JsonProperty("upload_file", DefaultValueHandling = DefaultValueHandling.Include)]
        public BodyInputDocumentsTypeItemUploadFileType UploadFile { get; set; }

        [JsonProperty("attachment_files")]
        public BodyInputDocumentsTypeItemAttachmentFilesTypeItem[] AttachmentFiles { get; set; }

        [JsonProperty("document_fields")]
        public BodyInputDocumentsTypeItemDocumentFieldsTypeItem[] DocumentFields { get; set; }
    }

    public class BodyInputDocumentsTypeItemUploadFileType
    {
        public BodyInputDocumentsTypeItemUploadFileType(string id)
        {
            this.Id = id;
        }

        [JsonProperty("id", DefaultValueHandling = DefaultValueHandling.Include)]
        public string Id { get; set; }
    }

    public class BodyInputDocumentsTypeItemAttachmentFilesTypeItem
    {
        [JsonProperty("id")]
        public string Id { get; set; }
    }

    public class BodyInputDocumentsTypeItemDocumentFieldsTypeItem
    {
        [JsonProperty("signer_email")]
        public string SignerEmail { get; set; }

        [JsonProperty("field_type")]
        public BodyInputDocumentsTypeItemDocumentFieldsTypeItemFieldTypeType? FieldType { get; set; }

        [JsonProperty("field_required")]
        public bool? FieldRequired { get; set; }

        [JsonProperty("field_placeholder")]
        public string FieldPlaceholder { get; set; }

        [JsonProperty("field_value")]
        public string FieldValue { get; set; }

        [JsonProperty("document_position")]
        public BodyInputDocumentsTypeItemDocumentFieldsTypeItemDocumentPositionType DocumentPosition { get; set; }
    }

    [Newtonsoft.Json.JsonConverter(typeof(Newtonsoft.Json.Converters.StringEnumConverter))]
    public enum BodyInputDocumentsTypeItemDocumentFieldsTypeItemFieldTypeType
    {
        [EnumMember(Value = "request-text")]
        RequestText,
        [EnumMember(Value = "checkbox")]
        Checkbox,
        [EnumMember(Value = "signature")]
        Signature,
        [EnumMember(Value = "initials")]
        Initials,
        [EnumMember(Value = "date")]
        Date,
        [EnumMember(Value = "dropdown")]
        Dropdown,
        [EnumMember(Value = "qrcode")]
        Qrcode,
        [EnumMember(Value = "add-text")]
        AddText,
        [EnumMember(Value = "payment")]
        Payment
    }

    public class BodyInputDocumentsTypeItemDocumentFieldsTypeItemDocumentPositionType
    {
        [JsonProperty("x")]
        public string X { get; set; }

        [JsonProperty("y")]
        public string Y { get; set; }

        [JsonProperty("page")]
        public int? Page { get; set; }
    }

    public class CreateEnvelopeBodyInputSignersTypeItem
    {
        public CreateEnvelopeBodyInputSignersTypeItem(string name, string email)
        {
            this.Name = name;
            this.Email = email;
        }

        [JsonProperty("name", DefaultValueHandling = DefaultValueHandling.Include)]
        public string Name { get; set; }

        [JsonProperty("email", DefaultValueHandling = DefaultValueHandling.Include)]
        public string Email { get; set; }
    }

    public class BodyInputEnvelopeOptionsType
    {
        [JsonProperty("sign_in_sequential_order")]
        public bool? SignInSequentialOrder { get; set; }
    }

    public class BodyInputCarbonCopiesTypeItem
    {
        [JsonProperty("name")]
        public string Name { get; set; }

        [JsonProperty("email")]
        public string Email { get; set; }
    }

    public class SignDocumentBodyInput
    {
        [JsonProperty("target_url", DefaultValueHandling = DefaultValueHandling.Include)]
        internal string TargetUrl { get; set; } = "#{listCallbackUrl()}";

        [JsonProperty("event", DefaultValueHandling = DefaultValueHandling.Include)]
        internal string Event { get; set; } = "document_signed";
    }

    public class CreatedEnvelopeBodyInput
    {
        [JsonProperty("target_url", DefaultValueHandling = DefaultValueHandling.Include)]
        internal string TargetUrl { get; set; } = "#{listCallbackUrl()}";

        [JsonProperty("event", DefaultValueHandling = DefaultValueHandling.Include)]
        internal string Event { get; set; } = "envelope_created";
    }

    public class CompletedEnvelopeBodyInput
    {
        [JsonProperty("target_url", DefaultValueHandling = DefaultValueHandling.Include)]
        internal string TargetUrl { get; set; } = "#{listCallbackUrl()}";

        [JsonProperty("event", DefaultValueHandling = DefaultValueHandling.Include)]
        internal string Event { get; set; } = "envelope_completed";
    }
}

namespace Microsoft.Azure.Workflows.Sdk
{
    using Microsoft.Azure.Workflows.Sdk.Connectors.Esign;

    public partial class WorkflowManagedActions
    {
        public EsignActions Esign(string connectionId) => new EsignActions(connectionId);
    }

    public partial class WorkflowManagedTriggers
    {
        public EsignTriggers Esign(string connectionId) => new EsignTriggers(connectionId);
    }
}