//------------------------------------------------------------
// Copyright (c) Microsoft Corporation.  All rights reserved.
//------------------------------------------------------------

namespace Microsoft.Azure.Workflows.Sdk.Connectors.Adobesign
{
    using System.Linq.Expressions;
    using Microsoft.Azure.Workflows.Sdk.Expressions;
    using System.Runtime.Serialization;
    using Newtonsoft.Json;
    using Newtonsoft.Json.Linq;

    public class AdobesignActions([ConnectionName] string connectionId)
    {
        [ConnectorOperation(Type = ConnectorType.ApiManagement, ConnectorName = "adobesign")]
        public IBodyWorkflowAction<AgreementCreationResponseV6, ApiConnectionActionConfiguration> CreateAgreementByFileStream(Expression<Func<AgreementCreationInfoIdFileStreamInput>> agreementCreationInfoIdFileStream, Expression<Func<string>> xApiUser = null)
        {
            var __workflow_agreementCreationInfoIdFileStream = WorkflowExpression.Compile(agreementCreationInfoIdFileStream, nameof(agreementCreationInfoIdFileStream), required: true);
            var __workflow_xApiUser = WorkflowExpression.Compile(xApiUser, nameof(xApiUser), required: false);
            return new DeferredBodyAction<AgreementCreationResponseV6, ApiConnectionActionConfiguration>(() =>
            {
                var apiCallPath = "/v6/agreementsByFileStream";
                var apiCallHttpMethod = "post";
                var callPayload = new ApiConnectionActionInput(apiCallPath, apiCallHttpMethod, connectionId);
                if (__workflow_xApiUser != null)
                    callPayload.Headers["x-api-user"] = ExpressionConverter.Convert(__workflow_xApiUser);
                callPayload.Body = ExpressionConverter.ConvertO(__workflow_agreementCreationInfoIdFileStream);
                return new ApiConnectionAction<AgreementCreationResponseV6>(callPayload);
            });
        }

        [ConnectorOperation(Type = ConnectorType.ApiManagement, ConnectorName = "adobesign")]
        public IBodyWorkflowAction<AgreementCreationResponseV6, ApiConnectionActionConfiguration> CreateAgreementFromWorkflow(Expression<Func<string>> xApiUser, Expression<Func<string>> groupId, Expression<Func<string>> workflowIdParam, Expression<Func<object>> agreementWorkflowSchema)
        {
            var __workflow_xApiUser = WorkflowExpression.Compile(xApiUser, nameof(xApiUser), required: true);
            var __workflow_groupId = WorkflowExpression.Compile(groupId, nameof(groupId), required: true);
            var __workflow_workflowIdParam = WorkflowExpression.Compile(workflowIdParam, nameof(workflowIdParam), required: true);
            var __workflow_agreementWorkflowSchema = WorkflowExpression.Compile(agreementWorkflowSchema, nameof(agreementWorkflowSchema), required: true);
            return new DeferredBodyAction<AgreementCreationResponseV6, ApiConnectionActionConfiguration>(() =>
            {
                var apiCallPath = "/createagreementfromworkflow_custom/v6/agreements";
                var apiCallHttpMethod = "post";
                var callPayload = new ApiConnectionActionInput(apiCallPath, apiCallHttpMethod, connectionId);
                callPayload.Queries["groupId"] = ExpressionConverter.Convert(__workflow_groupId);
                callPayload.Queries["workflowIdParam"] = ExpressionConverter.Convert(__workflow_workflowIdParam);
                callPayload.Headers["x-api-user"] = ExpressionConverter.Convert(__workflow_xApiUser);
                callPayload.Body = ExpressionConverter.ConvertO(__workflow_agreementWorkflowSchema);
                return new ApiConnectionAction<AgreementCreationResponseV6>(callPayload);
            });
        }

        [ConnectorOperation(Type = ConnectorType.ApiManagement, ConnectorName = "adobesign")]
        public IWorkflowAction<ApiConnectionActionConfiguration> CancelAgreement(Expression<Func<string>> agreementId, Expression<Func<CancelAgreementInput>> cancelAgreement, Expression<Func<string>> xApiUser = null)
        {
            var __workflow_agreementId = WorkflowExpression.Compile(agreementId, nameof(agreementId), required: true);
            var __workflow_cancelAgreement = WorkflowExpression.Compile(cancelAgreement, nameof(cancelAgreement), required: true);
            var __workflow_xApiUser = WorkflowExpression.Compile(xApiUser, nameof(xApiUser), required: false);
            return new DeferredWorkflowAction<ApiConnectionActionConfiguration>(() =>
            {
                var apiCallPath = ExpressionConverter.Convert(WorkflowExpression.GeneratedPath("/v6/agreements/{0}/state", __workflow_agreementId.WithUrlEncoding(1)));
                var apiCallHttpMethod = "put";
                var callPayload = new ApiConnectionActionInput(apiCallPath, apiCallHttpMethod, connectionId);
                if (__workflow_xApiUser != null)
                    callPayload.Headers["x-api-user"] = ExpressionConverter.Convert(__workflow_xApiUser);
                callPayload.Body = ExpressionConverter.ConvertO(__workflow_cancelAgreement);
                return new ApiConnectionAction(callPayload);
            });
        }

        [ConnectorOperation(Type = ConnectorType.ApiManagement, ConnectorName = "adobesign")]
        public IBodyWorkflowAction<SigningUrlResponse, ApiConnectionActionConfiguration> GetSigningUrls(Expression<Func<string>> agreementId, Expression<Func<string>> xApiUser = null)
        {
            var __workflow_agreementId = WorkflowExpression.Compile(agreementId, nameof(agreementId), required: true);
            var __workflow_xApiUser = WorkflowExpression.Compile(xApiUser, nameof(xApiUser), required: false);
            return new DeferredBodyAction<SigningUrlResponse, ApiConnectionActionConfiguration>(() =>
            {
                var apiCallPath = ExpressionConverter.Convert(WorkflowExpression.GeneratedPath("/v6/agreements/{0}/signingUrls", __workflow_agreementId.WithUrlEncoding(1)));
                var apiCallHttpMethod = "get";
                var callPayload = new ApiConnectionActionInput(apiCallPath, apiCallHttpMethod, connectionId);
                if (__workflow_xApiUser != null)
                    callPayload.Headers["x-api-user"] = ExpressionConverter.Convert(__workflow_xApiUser);
                return new ApiConnectionAction<SigningUrlResponse>(callPayload);
            });
        }

        [ConnectorOperation(Type = ConnectorType.ApiManagement, ConnectorName = "adobesign")]
        public IBodyWorkflowAction<UserWidgetListV6, ApiConnectionActionConfiguration> GetAllWebForms(Expression<Func<string>> cursor = null, Expression<Func<int>> pageSize = null, Expression<Func<string>> xApiUser = null, Expression<Func<string>> groupId = null)
        {
            var __workflow_cursor = WorkflowExpression.Compile(cursor, nameof(cursor), required: false);
            var __workflow_pageSize = WorkflowExpression.Compile(pageSize, nameof(pageSize), required: false);
            var __workflow_xApiUser = WorkflowExpression.Compile(xApiUser, nameof(xApiUser), required: false);
            var __workflow_groupId = WorkflowExpression.Compile(groupId, nameof(groupId), required: false);
            return new DeferredBodyAction<UserWidgetListV6, ApiConnectionActionConfiguration>(() =>
            {
                var apiCallPath = "/v6/widgets";
                var apiCallHttpMethod = "get";
                var callPayload = new ApiConnectionActionInput(apiCallPath, apiCallHttpMethod, connectionId);
                if (__workflow_cursor != null)
                    callPayload.Queries["cursor"] = ExpressionConverter.Convert(__workflow_cursor);
                if (__workflow_pageSize != null)
                    callPayload.Queries["pageSize"] = ExpressionConverter.Convert(__workflow_pageSize);
                if (__workflow_groupId != null)
                    callPayload.Queries["groupId"] = ExpressionConverter.Convert(__workflow_groupId);
                if (__workflow_xApiUser != null)
                    callPayload.Headers["x-api-user"] = ExpressionConverter.Convert(__workflow_xApiUser);
                return new ApiConnectionAction<UserWidgetListV6>(callPayload);
            });
        }

        [ConnectorOperation(Type = ConnectorType.ApiManagement, ConnectorName = "adobesign")]
        public IBodyWorkflowAction<UserWorkflowListV6, ApiConnectionActionConfiguration> GetAllWorkflows(Expression<Func<bool>> includeDraftWorkflows = null, Expression<Func<bool>> includeInactiveWorkflows = null, Expression<Func<string>> xApiUser = null, Expression<Func<string>> groupId = null)
        {
            var __workflow_includeDraftWorkflows = WorkflowExpression.Compile(includeDraftWorkflows, nameof(includeDraftWorkflows), required: false);
            var __workflow_includeInactiveWorkflows = WorkflowExpression.Compile(includeInactiveWorkflows, nameof(includeInactiveWorkflows), required: false);
            var __workflow_xApiUser = WorkflowExpression.Compile(xApiUser, nameof(xApiUser), required: false);
            var __workflow_groupId = WorkflowExpression.Compile(groupId, nameof(groupId), required: false);
            return new DeferredBodyAction<UserWorkflowListV6, ApiConnectionActionConfiguration>(() =>
            {
                var apiCallPath = "/v6/workflows";
                var apiCallHttpMethod = "get";
                var callPayload = new ApiConnectionActionInput(apiCallPath, apiCallHttpMethod, connectionId);
                callPayload.Queries["includeDraftWorkflows"] = Convert.ToString(false);
                if (__workflow_includeDraftWorkflows != null)
                    callPayload.Queries["includeDraftWorkflows"] = ExpressionConverter.Convert(__workflow_includeDraftWorkflows);
                callPayload.Queries["includeInactiveWorkflows"] = Convert.ToString(false);
                if (__workflow_includeInactiveWorkflows != null)
                    callPayload.Queries["includeInactiveWorkflows"] = ExpressionConverter.Convert(__workflow_includeInactiveWorkflows);
                if (__workflow_groupId != null)
                    callPayload.Queries["groupId"] = ExpressionConverter.Convert(__workflow_groupId);
                if (__workflow_xApiUser != null)
                    callPayload.Headers["x-api-user"] = ExpressionConverter.Convert(__workflow_xApiUser);
                return new ApiConnectionAction<UserWorkflowListV6>(callPayload);
            });
        }

        [ConnectorOperation(Type = ConnectorType.ApiManagement, ConnectorName = "adobesign")]
        public IBodyWorkflowAction<WorkflowDescriptionV6, ApiConnectionActionConfiguration> GetWorkflowInfo(Expression<Func<string>> workflowId, Expression<Func<string>> xApiUser = null, Expression<Func<string>> groupId = null)
        {
            var __workflow_workflowId = WorkflowExpression.Compile(workflowId, nameof(workflowId), required: true);
            var __workflow_xApiUser = WorkflowExpression.Compile(xApiUser, nameof(xApiUser), required: false);
            var __workflow_groupId = WorkflowExpression.Compile(groupId, nameof(groupId), required: false);
            return new DeferredBodyAction<WorkflowDescriptionV6, ApiConnectionActionConfiguration>(() =>
            {
                var apiCallPath = ExpressionConverter.Convert(WorkflowExpression.GeneratedPath("/v6/workflows/{0}", __workflow_workflowId.WithUrlEncoding(1)));
                var apiCallHttpMethod = "get";
                var callPayload = new ApiConnectionActionInput(apiCallPath, apiCallHttpMethod, connectionId);
                if (__workflow_groupId != null)
                    callPayload.Queries["groupId"] = ExpressionConverter.Convert(__workflow_groupId);
                if (__workflow_xApiUser != null)
                    callPayload.Headers["x-api-user"] = ExpressionConverter.Convert(__workflow_xApiUser);
                return new ApiConnectionAction<WorkflowDescriptionV6>(callPayload);
            });
        }

        [ConnectorOperation(Type = ConnectorType.ApiManagement, ConnectorName = "adobesign")]
        public IBodyWorkflowAction<string, ApiConnectionActionConfiguration> GetAgreementAuditTrail(Expression<Func<string>> agreementId, Expression<Func<string>> xApiUser = null)
        {
            var __workflow_agreementId = WorkflowExpression.Compile(agreementId, nameof(agreementId), required: true);
            var __workflow_xApiUser = WorkflowExpression.Compile(xApiUser, nameof(xApiUser), required: false);
            return new DeferredBodyAction<string, ApiConnectionActionConfiguration>(() =>
            {
                var apiCallPath = ExpressionConverter.Convert(WorkflowExpression.GeneratedPath("/v6/agreements/{0}/auditTrail", __workflow_agreementId.WithUrlEncoding(1)));
                var apiCallHttpMethod = "get";
                var callPayload = new ApiConnectionActionInput(apiCallPath, apiCallHttpMethod, connectionId);
                if (__workflow_xApiUser != null)
                    callPayload.Headers["x-api-user"] = ExpressionConverter.Convert(__workflow_xApiUser);
                return new ApiConnectionAction<string>(callPayload);
            });
        }

        [ConnectorOperation(Type = ConnectorType.ApiManagement, ConnectorName = "adobesign")]
        public IBodyWorkflowAction<UserGroupsInfoV6, ApiConnectionActionConfiguration> GetAllUserGroups(Expression<Func<string>> userId, Expression<Func<string>> xApiUser = null)
        {
            var __workflow_userId = WorkflowExpression.Compile(userId, nameof(userId), required: true);
            var __workflow_xApiUser = WorkflowExpression.Compile(xApiUser, nameof(xApiUser), required: false);
            return new DeferredBodyAction<UserGroupsInfoV6, ApiConnectionActionConfiguration>(() =>
            {
                var apiCallPath = ExpressionConverter.Convert(WorkflowExpression.GeneratedPath("/v6/users/{0}/groups", __workflow_userId.WithUrlEncoding(1)));
                var apiCallHttpMethod = "get";
                var callPayload = new ApiConnectionActionInput(apiCallPath, apiCallHttpMethod, connectionId);
                if (__workflow_xApiUser != null)
                    callPayload.Headers["x-api-user"] = ExpressionConverter.Convert(__workflow_xApiUser);
                return new ApiConnectionAction<UserGroupsInfoV6>(callPayload);
            });
        }

        [ConnectorOperation(Type = ConnectorType.ApiManagement, ConnectorName = "adobesign")]
        public IBodyWorkflowAction<UserAgreementListV6, ApiConnectionActionConfiguration> SearchAgreements(Expression<Func<SearchRequestBodyInput>> searchRequestBody, Expression<Func<string>> xApiUser = null)
        {
            var __workflow_searchRequestBody = WorkflowExpression.Compile(searchRequestBody, nameof(searchRequestBody), required: true);
            var __workflow_xApiUser = WorkflowExpression.Compile(xApiUser, nameof(xApiUser), required: false);
            return new DeferredBodyAction<UserAgreementListV6, ApiConnectionActionConfiguration>(() =>
            {
                var apiCallPath = "/v6/agreements/search";
                var apiCallHttpMethod = "post";
                var callPayload = new ApiConnectionActionInput(apiCallPath, apiCallHttpMethod, connectionId);
                if (__workflow_xApiUser != null)
                    callPayload.Headers["x-api-user"] = ExpressionConverter.Convert(__workflow_xApiUser);
                callPayload.Body = ExpressionConverter.ConvertO(__workflow_searchRequestBody);
                return new ApiConnectionAction<UserAgreementListV6>(callPayload);
            });
        }

        [ConnectorOperation(Type = ConnectorType.ApiManagement, ConnectorName = "adobesign")]
        public IBodyWorkflowAction<AgreementViews, ApiConnectionActionConfiguration> PostAgreementViews(Expression<Func<string>> agreementId, Expression<Func<AgreementViewInfoInput>> agreementViewInfo, Expression<Func<string>> xApiUser = null)
        {
            var __workflow_agreementId = WorkflowExpression.Compile(agreementId, nameof(agreementId), required: true);
            var __workflow_agreementViewInfo = WorkflowExpression.Compile(agreementViewInfo, nameof(agreementViewInfo), required: true);
            var __workflow_xApiUser = WorkflowExpression.Compile(xApiUser, nameof(xApiUser), required: false);
            return new DeferredBodyAction<AgreementViews, ApiConnectionActionConfiguration>(() =>
            {
                var apiCallPath = ExpressionConverter.Convert(WorkflowExpression.GeneratedPath("/v6/agreements/{0}/views", __workflow_agreementId.WithUrlEncoding(1)));
                var apiCallHttpMethod = "post";
                var callPayload = new ApiConnectionActionInput(apiCallPath, apiCallHttpMethod, connectionId);
                if (__workflow_xApiUser != null)
                    callPayload.Headers["x-api-user"] = ExpressionConverter.Convert(__workflow_xApiUser);
                callPayload.Body = ExpressionConverter.ConvertO(__workflow_agreementViewInfo);
                return new ApiConnectionAction<AgreementViews>(callPayload);
            });
        }

        [ConnectorOperation(Type = ConnectorType.ApiManagement, ConnectorName = "adobesign")]
        public IBodyWorkflowAction<AgreementCreationResponseV6, ApiConnectionActionConfiguration> CreateAgreementById(Expression<Func<AgreementCreationInfoIdV6Input>> agreementCreationInfoIdV6, Expression<Func<string>> xApiUser = null)
        {
            var __workflow_agreementCreationInfoIdV6 = WorkflowExpression.Compile(agreementCreationInfoIdV6, nameof(agreementCreationInfoIdV6), required: true);
            var __workflow_xApiUser = WorkflowExpression.Compile(xApiUser, nameof(xApiUser), required: false);
            return new DeferredBodyAction<AgreementCreationResponseV6, ApiConnectionActionConfiguration>(() =>
            {
                var apiCallPath = "/createagreementbyid_custom/v6/agreements";
                var apiCallHttpMethod = "post";
                var callPayload = new ApiConnectionActionInput(apiCallPath, apiCallHttpMethod, connectionId);
                if (__workflow_xApiUser != null)
                    callPayload.Headers["x-api-user"] = ExpressionConverter.Convert(__workflow_xApiUser);
                callPayload.Body = ExpressionConverter.ConvertO(__workflow_agreementCreationInfoIdV6);
                return new ApiConnectionAction<AgreementCreationResponseV6>(callPayload);
            });
        }

        [ConnectorOperation(Type = ConnectorType.ApiManagement, ConnectorName = "adobesign")]
        public IBodyWorkflowAction<AgreementCreationResponseV6, ApiConnectionActionConfiguration> CreateAgreementByTemplate(Expression<Func<AgreementCreationInfoTemplateV6Input>> agreementCreationInfoTemplateV6, Expression<Func<string>> xApiUser = null)
        {
            var __workflow_agreementCreationInfoTemplateV6 = WorkflowExpression.Compile(agreementCreationInfoTemplateV6, nameof(agreementCreationInfoTemplateV6), required: true);
            var __workflow_xApiUser = WorkflowExpression.Compile(xApiUser, nameof(xApiUser), required: false);
            return new DeferredBodyAction<AgreementCreationResponseV6, ApiConnectionActionConfiguration>(() =>
            {
                var apiCallPath = "/createagreementbytemplate_custom/v6/agreements";
                var apiCallHttpMethod = "post";
                var callPayload = new ApiConnectionActionInput(apiCallPath, apiCallHttpMethod, connectionId);
                if (__workflow_xApiUser != null)
                    callPayload.Headers["x-api-user"] = ExpressionConverter.Convert(__workflow_xApiUser);
                callPayload.Body = ExpressionConverter.ConvertO(__workflow_agreementCreationInfoTemplateV6);
                return new ApiConnectionAction<AgreementCreationResponseV6>(callPayload);
            });
        }

        [ConnectorOperation(Type = ConnectorType.ApiManagement, ConnectorName = "adobesign")]
        public IBodyWorkflowAction<AgreementCreationResponseV6, ApiConnectionActionConfiguration> CreateAgreementByUrl(Expression<Func<AgreementCreationInfoUrlV6Input>> agreementCreationInfoUrlV6, Expression<Func<string>> xApiUser = null)
        {
            var __workflow_agreementCreationInfoUrlV6 = WorkflowExpression.Compile(agreementCreationInfoUrlV6, nameof(agreementCreationInfoUrlV6), required: true);
            var __workflow_xApiUser = WorkflowExpression.Compile(xApiUser, nameof(xApiUser), required: false);
            return new DeferredBodyAction<AgreementCreationResponseV6, ApiConnectionActionConfiguration>(() =>
            {
                var apiCallPath = "/createagreementbyurl_custom/v6/agreements";
                var apiCallHttpMethod = "post";
                var callPayload = new ApiConnectionActionInput(apiCallPath, apiCallHttpMethod, connectionId);
                if (__workflow_xApiUser != null)
                    callPayload.Headers["x-api-user"] = ExpressionConverter.Convert(__workflow_xApiUser);
                callPayload.Body = ExpressionConverter.ConvertO(__workflow_agreementCreationInfoUrlV6);
                return new ApiConnectionAction<AgreementCreationResponseV6>(callPayload);
            });
        }

        [ConnectorOperation(Type = ConnectorType.ApiManagement, ConnectorName = "adobesign")]
        public IBodyWorkflowAction<LibraryDocumentCreationResponseV6, ApiConnectionActionConfiguration> CreateLibraryDocumentById(Expression<Func<LibraryDocumentInfoIdInput>> libraryDocumentInfoId, Expression<Func<string>> xApiUser = null)
        {
            var __workflow_libraryDocumentInfoId = WorkflowExpression.Compile(libraryDocumentInfoId, nameof(libraryDocumentInfoId), required: true);
            var __workflow_xApiUser = WorkflowExpression.Compile(xApiUser, nameof(xApiUser), required: false);
            return new DeferredBodyAction<LibraryDocumentCreationResponseV6, ApiConnectionActionConfiguration>(() =>
            {
                var apiCallPath = "/createlibrarydocumentbyid_custom/v6/libraryDocuments";
                var apiCallHttpMethod = "post";
                var callPayload = new ApiConnectionActionInput(apiCallPath, apiCallHttpMethod, connectionId);
                if (__workflow_xApiUser != null)
                    callPayload.Headers["x-api-user"] = ExpressionConverter.Convert(__workflow_xApiUser);
                callPayload.Body = ExpressionConverter.ConvertO(__workflow_libraryDocumentInfoId);
                return new ApiConnectionAction<LibraryDocumentCreationResponseV6>(callPayload);
            });
        }

        [ConnectorOperation(Type = ConnectorType.ApiManagement, ConnectorName = "adobesign")]
        public IBodyWorkflowAction<LibraryDocumentCreationResponseV6, ApiConnectionActionConfiguration> CreateLibraryDocumentByUrl(Expression<Func<LibraryDocumentInfoUrlInput>> libraryDocumentInfoUrl, Expression<Func<string>> xApiUser = null)
        {
            var __workflow_libraryDocumentInfoUrl = WorkflowExpression.Compile(libraryDocumentInfoUrl, nameof(libraryDocumentInfoUrl), required: true);
            var __workflow_xApiUser = WorkflowExpression.Compile(xApiUser, nameof(xApiUser), required: false);
            return new DeferredBodyAction<LibraryDocumentCreationResponseV6, ApiConnectionActionConfiguration>(() =>
            {
                var apiCallPath = "/createlibrarydocumentbyurl_custom/v6/libraryDocuments";
                var apiCallHttpMethod = "post";
                var callPayload = new ApiConnectionActionInput(apiCallPath, apiCallHttpMethod, connectionId);
                if (__workflow_xApiUser != null)
                    callPayload.Headers["x-api-user"] = ExpressionConverter.Convert(__workflow_xApiUser);
                callPayload.Body = ExpressionConverter.ConvertO(__workflow_libraryDocumentInfoUrl);
                return new ApiConnectionAction<LibraryDocumentCreationResponseV6>(callPayload);
            });
        }

        [ConnectorOperation(Type = ConnectorType.ApiManagement, ConnectorName = "adobesign")]
        public IBodyWorkflowAction<JToken, ApiConnectionActionConfiguration> GetAgreementFormFieldData(Expression<Func<string>> agreementId, Expression<Func<string>> xApiUser = null)
        {
            var __workflow_agreementId = WorkflowExpression.Compile(agreementId, nameof(agreementId), required: true);
            var __workflow_xApiUser = WorkflowExpression.Compile(xApiUser, nameof(xApiUser), required: false);
            return new DeferredBodyAction<JToken, ApiConnectionActionConfiguration>(() =>
            {
                var apiCallPath = ExpressionConverter.Convert(WorkflowExpression.GeneratedPath("/custom_json/v6/agreements/{0}/formData", __workflow_agreementId.WithUrlEncoding(1)));
                var apiCallHttpMethod = "get";
                var callPayload = new ApiConnectionActionInput(apiCallPath, apiCallHttpMethod, connectionId);
                if (__workflow_xApiUser != null)
                    callPayload.Headers["x-api-user"] = ExpressionConverter.Convert(__workflow_xApiUser);
                callPayload.Headers["Accept"] = Convert.ToString("application/json");
                return new ApiConnectionAction<JToken>(callPayload);
            });
        }

        [ConnectorOperation(Type = ConnectorType.ApiManagement, ConnectorName = "adobesign")]
        public IBodyWorkflowAction<AgreementInfoV6, ApiConnectionActionConfiguration> GetAgreementInfo(Expression<Func<string>> agreementId, Expression<Func<string>> xApiUser = null)
        {
            var __workflow_agreementId = WorkflowExpression.Compile(agreementId, nameof(agreementId), required: true);
            var __workflow_xApiUser = WorkflowExpression.Compile(xApiUser, nameof(xApiUser), required: false);
            return new DeferredBodyAction<AgreementInfoV6, ApiConnectionActionConfiguration>(() =>
            {
                var apiCallPath = ExpressionConverter.Convert(WorkflowExpression.GeneratedPath("/v6/agreements/{0}", __workflow_agreementId.WithUrlEncoding(1)));
                var apiCallHttpMethod = "get";
                var callPayload = new ApiConnectionActionInput(apiCallPath, apiCallHttpMethod, connectionId);
                if (__workflow_xApiUser != null)
                    callPayload.Headers["x-api-user"] = ExpressionConverter.Convert(__workflow_xApiUser);
                return new ApiConnectionAction<AgreementInfoV6>(callPayload);
            });
        }

        [ConnectorOperation(Type = ConnectorType.ApiManagement, ConnectorName = "adobesign")]
        public IBodyWorkflowAction<UserAgreementListV6, ApiConnectionActionConfiguration> GetAllAgreements(Expression<Func<string>> cursor = null, Expression<Func<int>> pageSize = null, Expression<Func<string>> xApiUser = null, Expression<Func<string>> groupId = null)
        {
            var __workflow_cursor = WorkflowExpression.Compile(cursor, nameof(cursor), required: false);
            var __workflow_pageSize = WorkflowExpression.Compile(pageSize, nameof(pageSize), required: false);
            var __workflow_xApiUser = WorkflowExpression.Compile(xApiUser, nameof(xApiUser), required: false);
            var __workflow_groupId = WorkflowExpression.Compile(groupId, nameof(groupId), required: false);
            return new DeferredBodyAction<UserAgreementListV6, ApiConnectionActionConfiguration>(() =>
            {
                var apiCallPath = "/v6/agreements";
                var apiCallHttpMethod = "get";
                var callPayload = new ApiConnectionActionInput(apiCallPath, apiCallHttpMethod, connectionId);
                if (__workflow_cursor != null)
                    callPayload.Queries["cursor"] = ExpressionConverter.Convert(__workflow_cursor);
                if (__workflow_pageSize != null)
                    callPayload.Queries["pageSize"] = ExpressionConverter.Convert(__workflow_pageSize);
                if (__workflow_groupId != null)
                    callPayload.Queries["groupId"] = ExpressionConverter.Convert(__workflow_groupId);
                if (__workflow_xApiUser != null)
                    callPayload.Headers["x-api-user"] = ExpressionConverter.Convert(__workflow_xApiUser);
                return new ApiConnectionAction<UserAgreementListV6>(callPayload);
            });
        }

        [ConnectorOperation(Type = ConnectorType.ApiManagement, ConnectorName = "adobesign")]
        public IBodyWorkflowAction<AgreementDocumentsV6, ApiConnectionActionConfiguration> GetAllDocumentsofAnAgreement(Expression<Func<string>> agreementId, Expression<Func<SupportingDocumentContentFormatInput>> supportingDocumentContentFormat = null, Expression<Func<string>> xApiUser = null)
        {
            var __workflow_agreementId = WorkflowExpression.Compile(agreementId, nameof(agreementId), required: true);
            var __workflow_supportingDocumentContentFormat = WorkflowExpression.Compile(supportingDocumentContentFormat, nameof(supportingDocumentContentFormat), required: false);
            var __workflow_xApiUser = WorkflowExpression.Compile(xApiUser, nameof(xApiUser), required: false);
            return new DeferredBodyAction<AgreementDocumentsV6, ApiConnectionActionConfiguration>(() =>
            {
                var apiCallPath = ExpressionConverter.Convert(WorkflowExpression.GeneratedPath("/v6/agreements/{0}/documents", __workflow_agreementId.WithUrlEncoding(1)));
                var apiCallHttpMethod = "get";
                var callPayload = new ApiConnectionActionInput(apiCallPath, apiCallHttpMethod, connectionId);
                callPayload.Queries["supportingDocumentContentFormat"] = Convert.ToString("CONVERTED_PDF");
                if (__workflow_supportingDocumentContentFormat != null)
                    callPayload.Queries["supportingDocumentContentFormat"] = ExpressionConverter.Convert(__workflow_supportingDocumentContentFormat);
                if (__workflow_xApiUser != null)
                    callPayload.Headers["x-api-user"] = ExpressionConverter.Convert(__workflow_xApiUser);
                return new ApiConnectionAction<AgreementDocumentsV6>(callPayload);
            });
        }

        [ConnectorOperation(Type = ConnectorType.ApiManagement, ConnectorName = "adobesign")]
        public IBodyWorkflowAction<string, ApiConnectionActionConfiguration> GetCombinedDocument(Expression<Func<string>> agreementId, Expression<Func<bool>> attachSupportingDocuments = null, Expression<Func<bool>> attachAuditReport = null, Expression<Func<string>> xApiUser = null)
        {
            var __workflow_agreementId = WorkflowExpression.Compile(agreementId, nameof(agreementId), required: true);
            var __workflow_attachSupportingDocuments = WorkflowExpression.Compile(attachSupportingDocuments, nameof(attachSupportingDocuments), required: false);
            var __workflow_attachAuditReport = WorkflowExpression.Compile(attachAuditReport, nameof(attachAuditReport), required: false);
            var __workflow_xApiUser = WorkflowExpression.Compile(xApiUser, nameof(xApiUser), required: false);
            return new DeferredBodyAction<string, ApiConnectionActionConfiguration>(() =>
            {
                var apiCallPath = ExpressionConverter.Convert(WorkflowExpression.GeneratedPath("/v6/agreements/{0}/combinedDocument", __workflow_agreementId.WithUrlEncoding(1)));
                var apiCallHttpMethod = "get";
                var callPayload = new ApiConnectionActionInput(apiCallPath, apiCallHttpMethod, connectionId);
                if (__workflow_attachSupportingDocuments != null)
                    callPayload.Queries["attachSupportingDocuments"] = ExpressionConverter.Convert(__workflow_attachSupportingDocuments);
                if (__workflow_attachAuditReport != null)
                    callPayload.Queries["attachAuditReport"] = ExpressionConverter.Convert(__workflow_attachAuditReport);
                if (__workflow_xApiUser != null)
                    callPayload.Headers["x-api-user"] = ExpressionConverter.Convert(__workflow_xApiUser);
                return new ApiConnectionAction<string>(callPayload);
            });
        }

        [ConnectorOperation(Type = ConnectorType.ApiManagement, ConnectorName = "adobesign")]
        public IBodyWorkflowAction<string, ApiConnectionActionConfiguration> GetDocument(Expression<Func<string>> agreementId, Expression<Func<string>> documentId, Expression<Func<string>> xApiUser = null)
        {
            var __workflow_agreementId = WorkflowExpression.Compile(agreementId, nameof(agreementId), required: true);
            var __workflow_documentId = WorkflowExpression.Compile(documentId, nameof(documentId), required: true);
            var __workflow_xApiUser = WorkflowExpression.Compile(xApiUser, nameof(xApiUser), required: false);
            return new DeferredBodyAction<string, ApiConnectionActionConfiguration>(() =>
            {
                var apiCallPath = ExpressionConverter.Convert(WorkflowExpression.GeneratedPath("/v6/agreements/{0}/documents/{1}", __workflow_agreementId.WithUrlEncoding(1), __workflow_documentId.WithUrlEncoding(1)));
                var apiCallHttpMethod = "get";
                var callPayload = new ApiConnectionActionInput(apiCallPath, apiCallHttpMethod, connectionId);
                if (__workflow_xApiUser != null)
                    callPayload.Headers["x-api-user"] = ExpressionConverter.Convert(__workflow_xApiUser);
                return new ApiConnectionAction<string>(callPayload);
            });
        }

        [ConnectorOperation(Type = ConnectorType.ApiManagement, ConnectorName = "adobesign")]
        public IBodyWorkflowAction<LibraryDocuments, ApiConnectionActionConfiguration> GetLibraryDocuments(Expression<Func<string>> cursor = null, Expression<Func<int>> pageSize = null, Expression<Func<string>> xApiUser = null, Expression<Func<string>> groupId = null)
        {
            var __workflow_cursor = WorkflowExpression.Compile(cursor, nameof(cursor), required: false);
            var __workflow_pageSize = WorkflowExpression.Compile(pageSize, nameof(pageSize), required: false);
            var __workflow_xApiUser = WorkflowExpression.Compile(xApiUser, nameof(xApiUser), required: false);
            var __workflow_groupId = WorkflowExpression.Compile(groupId, nameof(groupId), required: false);
            return new DeferredBodyAction<LibraryDocuments, ApiConnectionActionConfiguration>(() =>
            {
                var apiCallPath = "/v6/libraryDocuments";
                var apiCallHttpMethod = "get";
                var callPayload = new ApiConnectionActionInput(apiCallPath, apiCallHttpMethod, connectionId);
                if (__workflow_cursor != null)
                    callPayload.Queries["cursor"] = ExpressionConverter.Convert(__workflow_cursor);
                if (__workflow_pageSize != null)
                    callPayload.Queries["pageSize"] = ExpressionConverter.Convert(__workflow_pageSize);
                if (__workflow_groupId != null)
                    callPayload.Queries["groupId"] = ExpressionConverter.Convert(__workflow_groupId);
                if (__workflow_xApiUser != null)
                    callPayload.Headers["x-api-user"] = ExpressionConverter.Convert(__workflow_xApiUser);
                return new ApiConnectionAction<LibraryDocuments>(callPayload);
            });
        }
    }

    public class AdobesignTriggers([ConnectionName] string connectionId)
    {
        [ConnectorOperation(Type = ConnectorType.ApiManagement, ConnectorName = "adobesign")]
        public IBodyWorkflowTrigger<WebhookCreationResponse, ApiConnectionPollingTriggerConfiguration> CreateWebhookForAgreementCreatedEvent(Expression<Func<CreateWebhookForAgreementCreatedEventWebhookCreationInfoInput>> webhookCreationInfo)
        {
            var __workflow_webhookCreationInfo = WorkflowExpression.Compile(webhookCreationInfo, nameof(webhookCreationInfo), required: true);
            return new DeferredBodyTrigger<WebhookCreationResponse, ApiConnectionPollingTriggerConfiguration>(() =>
            {
                var apiCallPath = "/createwebhookforAgreementCreatedEvent_custom/v6/webhooks";
                var apiCallHttpMethod = "post";
                var callPayload = new ApiConnectionActionInput(apiCallPath, apiCallHttpMethod, connectionId);
                callPayload.Body = ExpressionConverter.ConvertO(__workflow_webhookCreationInfo);
                return new ApiConnectionPollingTrigger<WebhookCreationResponse>(callPayload);
            });
        }

        [ConnectorOperation(Type = ConnectorType.ApiManagement, ConnectorName = "adobesign")]
        public IBodyWorkflowTrigger<WebhookCreationResponse, ApiConnectionPollingTriggerConfiguration> CreateWebhookForAgreementSignatureRequestedEvent(Expression<Func<CreateWebhookForAgreementSignatureRequestedEventWebhookCreationInfoInput>> webhookCreationInfo)
        {
            var __workflow_webhookCreationInfo = WorkflowExpression.Compile(webhookCreationInfo, nameof(webhookCreationInfo), required: true);
            return new DeferredBodyTrigger<WebhookCreationResponse, ApiConnectionPollingTriggerConfiguration>(() =>
            {
                var apiCallPath = "/createwebhookforSignatureRquestedEvent_custom/v6/webhooks";
                var apiCallHttpMethod = "post";
                var callPayload = new ApiConnectionActionInput(apiCallPath, apiCallHttpMethod, connectionId);
                callPayload.Body = ExpressionConverter.ConvertO(__workflow_webhookCreationInfo);
                return new ApiConnectionPollingTrigger<WebhookCreationResponse>(callPayload);
            });
        }

        [ConnectorOperation(Type = ConnectorType.ApiManagement, ConnectorName = "adobesign")]
        public IBodyWorkflowTrigger<WebhookCreationResponse, ApiConnectionPollingTriggerConfiguration> CreateWebhookForAgreementSignedEvent(Expression<Func<CreateWebhookForAgreementSignedEventWebhookCreationInfoInput>> webhookCreationInfo)
        {
            var __workflow_webhookCreationInfo = WorkflowExpression.Compile(webhookCreationInfo, nameof(webhookCreationInfo), required: true);
            return new DeferredBodyTrigger<WebhookCreationResponse, ApiConnectionPollingTriggerConfiguration>(() =>
            {
                var apiCallPath = "/createwebhookforSignedDocumentEvent_custom/v6/webhooks";
                var apiCallHttpMethod = "post";
                var callPayload = new ApiConnectionActionInput(apiCallPath, apiCallHttpMethod, connectionId);
                callPayload.Body = ExpressionConverter.ConvertO(__workflow_webhookCreationInfo);
                return new ApiConnectionPollingTrigger<WebhookCreationResponse>(callPayload);
            });
        }

        [ConnectorOperation(Type = ConnectorType.ApiManagement, ConnectorName = "adobesign")]
        public IBodyWorkflowTrigger<WebhookCreationResponse, ApiConnectionPollingTriggerConfiguration> CreateWebhookForAgreementStatusUpdated(Expression<Func<CreateWebhookForAgreementStatusUpdatedWebhookCreationInfoInput>> webhookCreationInfo)
        {
            var __workflow_webhookCreationInfo = WorkflowExpression.Compile(webhookCreationInfo, nameof(webhookCreationInfo), required: true);
            return new DeferredBodyTrigger<WebhookCreationResponse, ApiConnectionPollingTriggerConfiguration>(() =>
            {
                var apiCallPath = "/createwebhookforStatusChange_custom/v6/webhooks";
                var apiCallHttpMethod = "post";
                var callPayload = new ApiConnectionActionInput(apiCallPath, apiCallHttpMethod, connectionId);
                callPayload.Body = ExpressionConverter.ConvertO(__workflow_webhookCreationInfo);
                return new ApiConnectionPollingTrigger<WebhookCreationResponse>(callPayload);
            });
        }

        [ConnectorOperation(Type = ConnectorType.ApiManagement, ConnectorName = "adobesign")]
        public IBodyWorkflowTrigger<WebhookCreationResponse, ApiConnectionPollingTriggerConfiguration> CreateWebhookGeneric(Expression<Func<CreateWebhookGenericWebhookCreationInfoInput>> webhookCreationInfo)
        {
            var __workflow_webhookCreationInfo = WorkflowExpression.Compile(webhookCreationInfo, nameof(webhookCreationInfo), required: true);
            return new DeferredBodyTrigger<WebhookCreationResponse, ApiConnectionPollingTriggerConfiguration>(() =>
            {
                var apiCallPath = "/createwebhookGeneric_custom/v6/webhooks";
                var apiCallHttpMethod = "post";
                var callPayload = new ApiConnectionActionInput(apiCallPath, apiCallHttpMethod, connectionId);
                callPayload.Body = ExpressionConverter.ConvertO(__workflow_webhookCreationInfo);
                return new ApiConnectionPollingTrigger<WebhookCreationResponse>(callPayload);
            });
        }

        [ConnectorOperation(Type = ConnectorType.ApiManagement, ConnectorName = "adobesign")]
        public IBodyWorkflowTrigger<WebhookCreationResponse, ApiConnectionPollingTriggerConfiguration> CreateWebhookForWebFormAgreementEvent(Expression<Func<CreateWebhookForWebFormAgreementEventWebhookCreationInfoInput>> webhookCreationInfo)
        {
            var __workflow_webhookCreationInfo = WorkflowExpression.Compile(webhookCreationInfo, nameof(webhookCreationInfo), required: true);
            return new DeferredBodyTrigger<WebhookCreationResponse, ApiConnectionPollingTriggerConfiguration>(() =>
            {
                var apiCallPath = "/createwebhookforWebFormAgreementEvent_custom/v6/webhooks";
                var apiCallHttpMethod = "post";
                var callPayload = new ApiConnectionActionInput(apiCallPath, apiCallHttpMethod, connectionId);
                callPayload.Body = ExpressionConverter.ConvertO(__workflow_webhookCreationInfo);
                return new ApiConnectionPollingTrigger<WebhookCreationResponse>(callPayload);
            });
        }

        [ConnectorOperation(Type = ConnectorType.ApiManagement, ConnectorName = "adobesign")]
        public IBodyWorkflowTrigger<WebhookCreationResponse, ApiConnectionPollingTriggerConfiguration> CreateWebhookForGroupEvent(Expression<Func<CreateWebhookForGroupEventWebhookCreationInfoInput>> webhookCreationInfo)
        {
            var __workflow_webhookCreationInfo = WorkflowExpression.Compile(webhookCreationInfo, nameof(webhookCreationInfo), required: true);
            return new DeferredBodyTrigger<WebhookCreationResponse, ApiConnectionPollingTriggerConfiguration>(() =>
            {
                var apiCallPath = "/createwebhookForGroupEvent_custom/v6/webhooks";
                var apiCallHttpMethod = "post";
                var callPayload = new ApiConnectionActionInput(apiCallPath, apiCallHttpMethod, connectionId);
                callPayload.Body = ExpressionConverter.ConvertO(__workflow_webhookCreationInfo);
                return new ApiConnectionPollingTrigger<WebhookCreationResponse>(callPayload);
            });
        }
    }

    public class AgreementCreationResponseV6
    {
        [JsonProperty("id")]
        public string Id { get; set; }
    }

    public class AgreementCreationInfoIdFileStreamInput
    {
        public AgreementCreationInfoIdFileStreamInput(string agreementName, DocumentFileInfoFileStream[] @file, ParticipantCreateSetInfoV6[] participant)
        {
            this.AgreementName = agreementName;
            this.File = @file;
            this.Participant = participant;
        }

        [JsonProperty("name", DefaultValueHandling = DefaultValueHandling.Include)]
        public string AgreementName { get; set; }

        [JsonProperty("fileInfos", DefaultValueHandling = DefaultValueHandling.Include)]
        public DocumentFileInfoFileStream[] File { get; set; }

        [JsonProperty("signatureType", DefaultValueHandling = DefaultValueHandling.Include)]
        public AgreementCreationInfoIdFileStreamInputSignatureTypeType SignatureType { get; set; } = global::Microsoft.Azure.Workflows.Sdk.Connectors.Adobesign.AgreementCreationInfoIdFileStreamInputSignatureTypeType.Esign;

        [JsonProperty("participantSetsInfo", DefaultValueHandling = DefaultValueHandling.Include)]
        public ParticipantCreateSetInfoV6[] Participant { get; set; }

        [JsonProperty("groupId")]
        public string GroupId { get; set; }

        [JsonProperty("message", DefaultValueHandling = DefaultValueHandling.Include)]
        public string Message { get; set; } = "Please review and complete this document";

        [JsonProperty("sendType")]
        public AgreementCreationInfoIdFileStreamInputSendTypeType? SendType { get; set; }

        [JsonProperty("ccs")]
        public AgreementCcInfo[] CCs { get; set; }

        [JsonProperty("expirationTime")]
        public string ExpirationTime { get; set; }

        [JsonProperty("externalId")]
        public string ExternalId { get; set; }

        [JsonProperty("reminderFrequency")]
        public AgreementCreationInfoIdFileStreamInputReminderFrequencyType? ReminderFrequency { get; set; }

        [JsonProperty("securityOption")]
        public AgreementCreationInfoIdFileStreamInputSecurityOptionType SecurityOption { get; set; }

        [JsonProperty("mergeFieldInfo")]
        public MergefieldInfo[] FormField { get; set; }

        [JsonProperty("postSignOption")]
        public PostSigningOption PostSignOption { get; set; }

        [JsonProperty("emailOption", DefaultValueHandling = DefaultValueHandling.Include)]
        public EmailOption EmailOption { get; set; } = new EmailOption();

        [JsonProperty("state", DefaultValueHandling = DefaultValueHandling.Include)]
        public AgreementCreationInfoIdFileStreamInputStateType State { get; set; } = global::Microsoft.Azure.Workflows.Sdk.Connectors.Adobesign.AgreementCreationInfoIdFileStreamInputStateType.InProcess;
    }

    public class DocumentFileInfoFileStream
    {
        public DocumentFileInfoFileStream(string name, global::Microsoft.Azure.Workflows.Sdk.WorkflowBinaryContent content)
        {
            this.Name = name;
            this.Content = content;
        }

        [JsonProperty("fileName", DefaultValueHandling = DefaultValueHandling.Include)]
        public string Name { get; set; }

        [JsonProperty("formData", DefaultValueHandling = DefaultValueHandling.Include)]
        public global::Microsoft.Azure.Workflows.Sdk.WorkflowBinaryContent Content { get; set; }
    }

    [Newtonsoft.Json.JsonConverter(typeof(Newtonsoft.Json.Converters.StringEnumConverter))]
    public enum AgreementCreationInfoIdFileStreamInputSignatureTypeType
    {
        [EnumMember(Value = "ESIGN")]
        Esign,
        [EnumMember(Value = "WRITTEN")]
        Written
    }

    public class ParticipantCreateSetInfoV6
    {
        public ParticipantCreateSetInfoV6(CreateAgreementByFileStreamMemberInfosV6[] member)
        {
            this.Member = member;
        }

        [JsonProperty("memberInfos", DefaultValueHandling = DefaultValueHandling.Include)]
        public CreateAgreementByFileStreamMemberInfosV6[] Member { get; set; }

        [JsonProperty("order", DefaultValueHandling = DefaultValueHandling.Include)]
        public int Order { get; set; } = 1;

        [JsonProperty("role", DefaultValueHandling = DefaultValueHandling.Include)]
        public ParticipantCreateSetInfoV6RoleType Role { get; set; } = global::Microsoft.Azure.Workflows.Sdk.Connectors.Adobesign.ParticipantCreateSetInfoV6RoleType.Signer;
    }

    public class CreateAgreementByFileStreamMemberInfosV6
    {
        public CreateAgreementByFileStreamMemberInfosV6(string email)
        {
            this.Email = email;
        }

        [JsonProperty("email", DefaultValueHandling = DefaultValueHandling.Include)]
        public string Email { get; set; }

        [JsonProperty("securityOption")]
        public CreateAgreementByFileStreamMemberInfosV6UnnamedType Unnamed { get; set; }
    }

    public class CreateAgreementByFileStreamMemberInfosV6UnnamedType
    {
        [JsonProperty("authenticationMethod")]
        public CreateAgreementByFileStreamMemberInfosV6UnnamedTypeAuthenticationType? Authentication { get; set; }

        [JsonProperty("password")]
        public string Password { get; set; }

        [JsonProperty("phoneInfo")]
        public CreateAgreementByFileStreamMemberInfosV6UnnamedTypeUnnamedType Unnamed { get; set; }

        [JsonProperty("digAuthInfo")]
        public CreateAgreementByFileStreamMemberInfosV6UnnamedTypeDigIdInfoType DigIdInfo { get; set; }
    }

    [Newtonsoft.Json.JsonConverter(typeof(Newtonsoft.Json.Converters.StringEnumConverter))]
    public enum CreateAgreementByFileStreamMemberInfosV6UnnamedTypeAuthenticationType
    {
        [EnumMember(Value = "NONE")]
        None,
        [EnumMember(Value = "PASSWORD")]
        Password,
        [EnumMember(Value = "PHONE")]
        Phone,
        [EnumMember(Value = "KBA")]
        Kba,
        [EnumMember(Value = "ADOBE_SIGN")]
        AdobeSign,
        [EnumMember(Value = "EMAIL_OTP")]
        EmailOtp,
        [EnumMember(Value = "DIG_ID")]
        DigId
    }

    public class CreateAgreementByFileStreamMemberInfosV6UnnamedTypeUnnamedType
    {
        [JsonProperty("countryCode")]
        public string CountryCode { get; set; }

        [JsonProperty("phone")]
        public string PhoneNo { get; set; }
    }

    public class CreateAgreementByFileStreamMemberInfosV6UnnamedTypeDigIdInfoType
    {
        [JsonProperty("providerId")]
        public string ProviderId { get; set; }
    }

    [Newtonsoft.Json.JsonConverter(typeof(Newtonsoft.Json.Converters.StringEnumConverter))]
    public enum ParticipantCreateSetInfoV6RoleType
    {
        [EnumMember(Value = "SIGNER")]
        Signer,
        [EnumMember(Value = "APPROVER")]
        Approver,
        [EnumMember(Value = "ACCEPTOR")]
        Acceptor,
        [EnumMember(Value = "CERTIFIED_RECIPIENT")]
        CertifiedRecipient,
        [EnumMember(Value = "FORM_FILLER")]
        FormFiller,
        [EnumMember(Value = "DELEGATE_TO_SIGNER")]
        DelegateToSigner,
        [EnumMember(Value = "DELEGATE_TO_APPROVER")]
        DelegateToApprover,
        [EnumMember(Value = "DELEGATE_TO_ACCEPTOR")]
        DelegateToAcceptor,
        [EnumMember(Value = "DELEGATE_TO_CERTIFIED_RECIPIENT")]
        DelegateToCertifiedRecipient,
        [EnumMember(Value = "DELEGATE_TO_FORM_FILLER")]
        DelegateToFormFiller
    }

    [Newtonsoft.Json.JsonConverter(typeof(Newtonsoft.Json.Converters.StringEnumConverter))]
    public enum AgreementCreationInfoIdFileStreamInputSendTypeType
    {
        [EnumMember(Value = "REGULAR_SEND")]
        RegularSend,
        [EnumMember(Value = "FILL_SIGN")]
        FillSign,
        [EnumMember(Value = "SELF_SIGN")]
        SelfSign
    }

    public class AgreementCcInfo
    {
        [JsonProperty("email")]
        public string Email { get; set; }
    }

    [Newtonsoft.Json.JsonConverter(typeof(Newtonsoft.Json.Converters.StringEnumConverter))]
    public enum AgreementCreationInfoIdFileStreamInputReminderFrequencyType
    {
        [EnumMember(Value = "DAILY_UNTIL_SIGNED")]
        DailyUntilSigned,
        [EnumMember(Value = "WEEKLY_UNTIL_SIGNED")]
        WeeklyUntilSigned
    }

    public class AgreementCreationInfoIdFileStreamInputSecurityOptionType
    {
        [JsonProperty("openPassword")]
        public string DocumentPassword { get; set; }
    }

    public class MergefieldInfo
    {
        [JsonProperty("fieldName")]
        public string FieldName { get; set; }

        [JsonProperty("defaultValue")]
        public string DefaultValue { get; set; }
    }

    public class PostSigningOption
    {
        [JsonProperty("redirectDelay")]
        public string RedirectDelay { get; set; }

        [JsonProperty("redirectUrl")]
        public string RedirectUrl { get; set; }
    }

    public class EmailOption
    {
        [JsonProperty("sendOptions", DefaultValueHandling = DefaultValueHandling.Include)]
        public EmailOptionSendOptionsType SendOptions { get; set; } = new EmailOptionSendOptionsType();
    }

    public class EmailOptionSendOptionsType
    {
        [JsonProperty("initEmails", DefaultValueHandling = DefaultValueHandling.Include)]
        public EmailOptionSendOptionsTypeInitialEmailsType? InitialEmails { get; set; } = global::Microsoft.Azure.Workflows.Sdk.Connectors.Adobesign.EmailOptionSendOptionsTypeInitialEmailsType.All;
    }

    [Newtonsoft.Json.JsonConverter(typeof(Newtonsoft.Json.Converters.StringEnumConverter))]
    public enum EmailOptionSendOptionsTypeInitialEmailsType
    {
        [EnumMember(Value = "ALL")]
        All,
        [EnumMember(Value = "NONE")]
        None
    }

    [Newtonsoft.Json.JsonConverter(typeof(Newtonsoft.Json.Converters.StringEnumConverter))]
    public enum AgreementCreationInfoIdFileStreamInputStateType
    {
        [EnumMember(Value = "AUTHORING")]
        Authoring,
        [EnumMember(Value = "DRAFT")]
        Draft,
        [EnumMember(Value = "IN_PROCESS")]
        InProcess
    }

    public class CancelAgreementInput
    {
        [JsonProperty("state", DefaultValueHandling = DefaultValueHandling.Include)]
        public string AgrementState { get; set; } = "CANCELLED";

        [JsonProperty("agreementCancellationInfo", DefaultValueHandling = DefaultValueHandling.Include)]
        public CancelAgreementInputNotifyType Notify { get; set; } = new CancelAgreementInputNotifyType();
    }

    public class CancelAgreementInputNotifyType
    {
        [JsonProperty("comment")]
        public string Comment { get; set; }

        [JsonProperty("notifyOthers", DefaultValueHandling = DefaultValueHandling.Include)]
        public bool? Others { get; set; } = false;
    }

    public class SigningUrlResponse
    {
        [JsonProperty("signingUrlSetInfos")]
        public SigningUrlSetInfo[] SigningUrlSetInfos { get; set; }
    }

    public class SigningUrlSetInfo
    {
        [JsonProperty("signingUrls")]
        public SigningUrl[] SigningUrls { get; set; }

        [JsonProperty("signingUrlSetName")]
        public string SigningUrlSetName { get; set; }
    }

    public class SigningUrl
    {
        [JsonProperty("email")]
        public string Email { get; set; }

        [JsonProperty("esignUrl")]
        public string EsignUrl { get; set; }
    }

    public class UserWidgetListV6
    {
        [JsonProperty("page")]
        public Page Page { get; set; }

        [JsonProperty("userWidgetList")]
        public UserWidgetV6[] UserWidgetList { get; set; }
    }

    public class Page
    {
        [JsonProperty("nextCursor")]
        public string NextCursor { get; set; }
    }

    public class UserWidgetV6
    {
        [JsonProperty("id")]
        public string Id { get; set; }

        [JsonProperty("modifiedDate")]
        public string ModifiedDate { get; set; }

        [JsonProperty("hidden")]
        public bool Hidden { get; set; }

        [JsonProperty("groupId")]
        public string GroupId { get; set; }

        [JsonProperty("name")]
        public string Name { get; set; }

        [JsonProperty("status")]
        public UserWidgetV6StatusType Status { get; set; }

        [JsonProperty("url")]
        public string Url { get; set; }

        [JsonProperty("javascript")]
        public string Javascript { get; set; }
    }

    [Newtonsoft.Json.JsonConverter(typeof(Newtonsoft.Json.Converters.StringEnumConverter))]
    public enum UserWidgetV6StatusType
    {
        [EnumMember(Value = "AUTHORING")]
        Authoring,
        [EnumMember(Value = "ACTIVE")]
        Active,
        [EnumMember(Value = "DRAFT")]
        Draft,
        [EnumMember(Value = "DISABLED")]
        Disabled
    }

    public class UserWorkflowListV6
    {
        [JsonProperty("userWorkflowList")]
        public UserWorkflowV6[] UserWorkflowList { get; set; }
    }

    public class UserWorkflowV6
    {
        [JsonProperty("id")]
        public string Id { get; set; }

        [JsonProperty("description")]
        public string Description { get; set; }

        [JsonProperty("created")]
        public string Created { get; set; }

        [JsonProperty("modified")]
        public string Modified { get; set; }

        [JsonProperty("name")]
        public string Name { get; set; }

        [JsonProperty("displayName")]
        public string DisplayName { get; set; }

        [JsonProperty("status")]
        public UserWorkflowV6StatusType Status { get; set; }

        [JsonProperty("scope")]
        public UserWorkflowV6ScopeType Scope { get; set; }

        [JsonProperty("originatorId")]
        public string OriginatorId { get; set; }

        [JsonProperty("scopeId")]
        public string ScopeId { get; set; }
    }

    [Newtonsoft.Json.JsonConverter(typeof(Newtonsoft.Json.Converters.StringEnumConverter))]
    public enum UserWorkflowV6StatusType
    {
        [EnumMember(Value = "ACTIVE")]
        Active,
        [EnumMember(Value = "DRAFT")]
        Draft,
        [EnumMember(Value = "INACTIVE")]
        Inactive,
        [EnumMember(Value = "HIDDEN")]
        Hidden,
        [EnumMember(Value = "OTHER")]
        Other
    }

    [Newtonsoft.Json.JsonConverter(typeof(Newtonsoft.Json.Converters.StringEnumConverter))]
    public enum UserWorkflowV6ScopeType
    {
        [EnumMember(Value = "ACCOUNT")]
        Account,
        [EnumMember(Value = "GROUP")]
        Group,
        [EnumMember(Value = "OTHER")]
        Other
    }

    public class WorkflowDescriptionV6
    {
        [JsonProperty("agreementNameInfo")]
        public JToken AgreementNameInfo { get; set; }

        [JsonProperty("authoringInfo")]
        public JToken AuthoringInfo { get; set; }

        [JsonProperty("ccsListInfo")]
        public CCsListInfoDescriptionV6[] CcsListInfo { get; set; }

        [JsonProperty("created")]
        public string Created { get; set; }

        [JsonProperty("description")]
        public string Description { get; set; }

        [JsonProperty("displayName")]
        public string DisplayName { get; set; }

        [JsonProperty("expirationInfo")]
        public JToken ExpirationInfo { get; set; }

        [JsonProperty("fileInfos")]
        public FileInfosDescriptionV6[] FileInfos { get; set; }

        [JsonProperty("localeInfo")]
        public JToken LocaleInfo { get; set; }

        [JsonProperty("mergeFieldsInfo")]
        public MergeFieldInfoDescriptionV6[] MergeFieldsInfo { get; set; }

        [JsonProperty("messageInfo")]
        public JToken MessageInfo { get; set; }

        [JsonProperty("modified")]
        public string Modified { get; set; }

        [JsonProperty("name")]
        public string Name { get; set; }

        [JsonProperty("passwordInfo")]
        public JToken PasswordInfo { get; set; }

        [JsonProperty("recipientsListInfo")]
        public RecipientsListInfoDescriptionV6[] RecipientsListInfo { get; set; }

        [JsonProperty("scope")]
        public WorkflowDescriptionV6ScopeType Scope { get; set; }

        [JsonProperty("status")]
        public WorkflowDescriptionV6StatusType Status { get; set; }

        [JsonProperty("originatorId")]
        public string OriginatorId { get; set; }

        [JsonProperty("scopeId")]
        public string ScopeId { get; set; }
    }

    public class CCsListInfoDescriptionV6
    {
        [JsonProperty("defaultValues")]
        public string[] DefaultValues { get; set; }

        [JsonProperty("editable")]
        public bool Editable { get; set; }

        [JsonProperty("label")]
        public string Label { get; set; }

        [JsonProperty("maxListCount")]
        public int MaxListCount { get; set; }

        [JsonProperty("minListCount")]
        public int MinListCount { get; set; }

        [JsonProperty("name")]
        public string Name { get; set; }

        [JsonProperty("required")]
        public bool Required { get; set; }

        [JsonProperty("visible")]
        public bool Visible { get; set; }
    }

    public class FileInfosDescriptionV6
    {
        [JsonProperty("label")]
        public string Label { get; set; }

        [JsonProperty("name")]
        public string Name { get; set; }

        [JsonProperty("required")]
        public bool Required { get; set; }

        [JsonProperty("workflowLibraryDocumentSelectorList")]
        public WorkflowLibraryDocumentV6[] WorkflowLibraryDocumentSelectorList { get; set; }
    }

    public class WorkflowLibraryDocumentV6
    {
        [JsonProperty("label")]
        public string Label { get; set; }

        [JsonProperty("modifiedDate")]
        public string ModifiedDate { get; set; }

        [JsonProperty("sharingMode")]
        public WorkflowLibraryDocumentV6SharingModeType SharingMode { get; set; }

        [JsonProperty("templateTypes")]
        public JToken[] TemplateTypes { get; set; }

        [JsonProperty("workflowLibDoc")]
        public string WorkflowLibDoc { get; set; }
    }

    [Newtonsoft.Json.JsonConverter(typeof(Newtonsoft.Json.Converters.StringEnumConverter))]
    public enum WorkflowLibraryDocumentV6SharingModeType
    {
        [EnumMember(Value = "USER")]
        User,
        [EnumMember(Value = "GROUP")]
        Group,
        [EnumMember(Value = "ACCOUNT")]
        Account,
        [EnumMember(Value = "GLOBAL")]
        Global
    }

    public class MergeFieldInfoDescriptionV6
    {
        [JsonProperty("defaultValue")]
        public string DefaultValue { get; set; }

        [JsonProperty("displayName")]
        public string DisplayName { get; set; }

        [JsonProperty("editable")]
        public bool Editable { get; set; }

        [JsonProperty("fieldName")]
        public string FieldName { get; set; }

        [JsonProperty("required")]
        public bool Required { get; set; }

        [JsonProperty("visible")]
        public bool Visible { get; set; }
    }

    public class RecipientsListInfoDescriptionV6
    {
        [JsonProperty("allowSender")]
        public bool AllowSender { get; set; }

        [JsonProperty("allowfax")]
        public bool Allowfax { get; set; }

        [JsonProperty("authenticationMethod")]
        public RecipientsListInfoDescriptionV6AuthenticationMethodType AuthenticationMethod { get; set; }

        [JsonProperty("defaultValue")]
        public string DefaultValue { get; set; }

        [JsonProperty("editable")]
        public bool Editable { get; set; }

        [JsonProperty("label")]
        public string Label { get; set; }

        [JsonProperty("maxListCount")]
        public int MaxListCount { get; set; }

        [JsonProperty("minListCount")]
        public int MinListCount { get; set; }

        [JsonProperty("name")]
        public string Name { get; set; }

        [JsonProperty("role")]
        public RecipientsListInfoDescriptionV6RoleType Role { get; set; }

        [JsonProperty("visible")]
        public bool Visible { get; set; }
    }

    [Newtonsoft.Json.JsonConverter(typeof(Newtonsoft.Json.Converters.StringEnumConverter))]
    public enum RecipientsListInfoDescriptionV6AuthenticationMethodType
    {
        [EnumMember(Value = "NONE")]
        None,
        [EnumMember(Value = "KBA")]
        Kba,
        [EnumMember(Value = "PASSWORD")]
        Password,
        [EnumMember(Value = "WEB_IDENTITY")]
        WebIdentity,
        [EnumMember(Value = "PHONE")]
        Phone,
        [EnumMember(Value = "ADOBE_SIGN")]
        AdobeSign,
        [EnumMember(Value = "EMAIL_OTP")]
        EmailOtp,
        [EnumMember(Value = "DIG_ID")]
        DigId
    }

    [Newtonsoft.Json.JsonConverter(typeof(Newtonsoft.Json.Converters.StringEnumConverter))]
    public enum RecipientsListInfoDescriptionV6RoleType
    {
        [EnumMember(Value = "SIGNER")]
        Signer,
        [EnumMember(Value = "APPROVER")]
        Approver,
        [EnumMember(Value = "ACCEPTOR")]
        Acceptor,
        [EnumMember(Value = "FORM_FILLER")]
        FormFiller,
        [EnumMember(Value = "CERTIFIED_RECIPIENT")]
        CertifiedRecipient,
        [EnumMember(Value = "DELEGATE_TO_SIGNER")]
        DelegateToSigner,
        [EnumMember(Value = "DELEGATE_TO_APPROVER")]
        DelegateToApprover,
        [EnumMember(Value = "DELEGATE_TO_ACCEPTOR")]
        DelegateToAcceptor,
        [EnumMember(Value = "DELEGATE_TO_FORM_FILLER")]
        DelegateToFormFiller,
        [EnumMember(Value = "DELEGATE_TO_CERTIFIED_RECIPIENT")]
        DelegateToCertifiedRecipient
    }

    [Newtonsoft.Json.JsonConverter(typeof(Newtonsoft.Json.Converters.StringEnumConverter))]
    public enum WorkflowDescriptionV6ScopeType
    {
        [EnumMember(Value = "ACCOUNT")]
        Account,
        [EnumMember(Value = "GROUP")]
        Group,
        [EnumMember(Value = "OTHER")]
        Other
    }

    [Newtonsoft.Json.JsonConverter(typeof(Newtonsoft.Json.Converters.StringEnumConverter))]
    public enum WorkflowDescriptionV6StatusType
    {
        [EnumMember(Value = "ACTIVE")]
        Active,
        [EnumMember(Value = "DRAFT")]
        Draft,
        [EnumMember(Value = "INACTIVE")]
        Inactive,
        [EnumMember(Value = "HIDDEN")]
        Hidden,
        [EnumMember(Value = "OTHER")]
        Other
    }

    public class UserGroupsInfoV6
    {
        [JsonProperty("groupInfoList")]
        public UserGroupInfoV6[] GroupInfoList { get; set; }
    }

    public class UserGroupInfoV6
    {
        [JsonProperty("id")]
        public string Id { get; set; }

        [JsonProperty("isGroupAdmin")]
        public bool IsGroupAdmin { get; set; }

        [JsonProperty("isPrimaryGroup")]
        public bool IsPrimaryGroup { get; set; }

        [JsonProperty("status")]
        public UserGroupInfoV6StatusType Status { get; set; }

        [JsonProperty("createdDate")]
        public string CreatedDate { get; set; }

        [JsonProperty("name")]
        public string Name { get; set; }

        [JsonProperty("settings")]
        public SettingsInfoV6 Settings { get; set; }
    }

    [Newtonsoft.Json.JsonConverter(typeof(Newtonsoft.Json.Converters.StringEnumConverter))]
    public enum UserGroupInfoV6StatusType
    {
        [EnumMember(Value = "ACTIVE")]
        Active,
        [EnumMember(Value = "DELETED")]
        Deleted
    }

    public class SettingsInfoV6
    {
        [JsonProperty("libaryDocumentCreationVisible")]
        public BooleanSettingInfoV6 LibaryDocumentCreationVisible { get; set; }

        [JsonProperty("sendRestrictedToWorkflows")]
        public BooleanSettingInfoV6 SendRestrictedToWorkflows { get; set; }

        [JsonProperty("userCanSend")]
        public BooleanSettingInfoV6 UserCanSend { get; set; }

        [JsonProperty("widgetCreationVisible")]
        public BooleanSettingInfoV6 WidgetCreationVisible { get; set; }
    }

    public class BooleanSettingInfoV6
    {
        [JsonProperty("value")]
        public bool Value { get; set; }

        [JsonProperty("inherited")]
        public bool Inherited { get; set; }
    }

    public class UserAgreementListV6
    {
        [JsonProperty("page")]
        public Page Page { get; set; }

        [JsonProperty("userAgreementList")]
        public UserAgreementV6[] UserAgreementList { get; set; }
    }

    public class UserAgreementV6
    {
        [JsonProperty("displayParticipantSetInfos")]
        public DisplayUserSetInfo[] DisplayParticipantSetInfos { get; set; }

        [JsonProperty("displayDate")]
        public string DisplayDate { get; set; }

        [JsonProperty("esign")]
        public bool Esign { get; set; }

        [JsonProperty("hidden")]
        public bool Hidden { get; set; }

        [JsonProperty("groupId")]
        public string GroupId { get; set; }

        [JsonProperty("latestVersionId")]
        public string LatestVersionId { get; set; }

        [JsonProperty("name")]
        public string Name { get; set; }

        [JsonProperty("parentId")]
        public string ParentId { get; set; }

        [JsonProperty("id")]
        public string Id { get; set; }

        [JsonProperty("status")]
        public UserAgreementV6StatusType Status { get; set; }

        [JsonProperty("type")]
        public UserAgreementV6TypeType Type { get; set; }
    }

    public class DisplayUserSetInfo
    {
        [JsonProperty("displayUserSetMemberInfos")]
        public DisplayUserInfo[] DisplayUserSetMemberInfos { get; set; }

        [JsonProperty("displayUserSetName")]
        public string DisplayUserSetName { get; set; }
    }

    public class DisplayUserInfo
    {
        [JsonProperty("company")]
        public string Company { get; set; }

        [JsonProperty("email")]
        public string Email { get; set; }

        [JsonProperty("fullName")]
        public string FullName { get; set; }
    }

    [Newtonsoft.Json.JsonConverter(typeof(Newtonsoft.Json.Converters.StringEnumConverter))]
    public enum UserAgreementV6StatusType
    {
        [EnumMember(Value = "WAITING_FOR_MY_SIGNATURE")]
        WaitingForMySignature,
        [EnumMember(Value = "WAITING_FOR_MY_APPROVAL")]
        WaitingForMyApproval,
        [EnumMember(Value = "WAITING_FOR_MY_DELEGATION")]
        WaitingForMyDelegation,
        [EnumMember(Value = "WAITING_FOR_MY_ACKNOWLEDGEMENT")]
        WaitingForMyAcknowledgement,
        [EnumMember(Value = "WAITING_FOR_MY_ACCEPTANCE")]
        WaitingForMyAcceptance,
        [EnumMember(Value = "WAITING_FOR_MY_FORM_FILLING")]
        WaitingForMyFormFilling,
        [EnumMember(Value = "OUT_FOR_SIGNATURE")]
        OutForSignature,
        [EnumMember(Value = "OUT_FOR_APPROVAL")]
        OutForApproval,
        [EnumMember(Value = "OUT_FOR_DELIVERY")]
        OutForDelivery,
        [EnumMember(Value = "OUT_FOR_ACCEPTANCE")]
        OutForAcceptance,
        [EnumMember(Value = "OUT_FOR_FORM_FILLING")]
        OutForFormFilling,
        [EnumMember(Value = "FORM_FILLED")]
        FormFilled,
        [EnumMember(Value = "DELIVERED")]
        Delivered,
        [EnumMember(Value = "CANCELLED")]
        Cancelled,
        [EnumMember(Value = "SIGNED")]
        Signed,
        [EnumMember(Value = "APPROVED")]
        Approved,
        [EnumMember(Value = "RECALLED")]
        Recalled,
        [EnumMember(Value = "WAITING_FOR_FAXIN")]
        WaitingForFaxin,
        [EnumMember(Value = "ARCHIVED")]
        Archived,
        [EnumMember(Value = "FORM")]
        Form,
        [EnumMember(Value = "EXPIRED")]
        Expired,
        [EnumMember(Value = "WIDGET")]
        Widget,
        [EnumMember(Value = "WAITING_FOR_PREFILL")]
        WaitingForPrefill,
        [EnumMember(Value = "DOCUMENTS_NOT_YET_PROCESSED")]
        DocumentsNotYetProcessed,
        [EnumMember(Value = "WAITING_FOR_MY_VERIFICATION")]
        WaitingForMyVerification,
        [EnumMember(Value = "WAITING_FOR_VERIFICATION")]
        WaitingForVerification,
        [EnumMember(Value = "WAITING_FOR_AUTHORING")]
        WaitingForAuthoring
    }

    [Newtonsoft.Json.JsonConverter(typeof(Newtonsoft.Json.Converters.StringEnumConverter))]
    public enum UserAgreementV6TypeType
    {
        [EnumMember(Value = "AGREEMENT")]
        Agreement,
        [EnumMember(Value = "MEGASIGN_CHILD")]
        MegasignChild,
        [EnumMember(Value = "WIDGET_INSTANCE")]
        WidgetInstance
    }

    public class SearchRequestBodyInput
    {
        [JsonProperty("groupId")]
        public string GroupNameId { get; set; }

        [JsonProperty("workflowId")]
        public string WorkflowNameId { get; set; }

        [JsonProperty("agreementAssetsCriteria")]
        public SearchRequestBodyInputAgreementAssetsCriteriaType AgreementAssetsCriteria { get; set; }
    }

    public class SearchRequestBodyInputAgreementAssetsCriteriaType
    {
        [JsonProperty("createdDate")]
        public SearchRequestBodyInputAgreementAssetsCriteriaTypeCreatedDateType CreatedDate { get; set; }

        [JsonProperty("pageSize")]
        public int? PageSize { get; set; }

        [JsonProperty("startIndex")]
        public int? StartIndex { get; set; }
    }

    public class SearchRequestBodyInputAgreementAssetsCriteriaTypeCreatedDateType
    {
        [JsonProperty("range")]
        public SearchRequestBodyInputAgreementAssetsCriteriaTypeCreatedDateTypeRangeType Range { get; set; }
    }

    public class SearchRequestBodyInputAgreementAssetsCriteriaTypeCreatedDateTypeRangeType
    {
        [JsonProperty("gt")]
        public string Gt { get; set; }

        [JsonProperty("lt")]
        public string Lt { get; set; }
    }

    public class AgreementViews
    {
        [JsonProperty("agreementViewList")]
        public AgreementView[] AgreementViewList { get; set; }
    }

    public class AgreementView
    {
        [JsonProperty("name")]
        public string Name { get; set; }

        [JsonProperty("url")]
        public string Url { get; set; }

        [JsonProperty("embeddedCode")]
        public string EmbeddedCode { get; set; }

        [JsonProperty("expiration")]
        public string Expiration { get; set; }

        [JsonProperty("isCurrent ")]
        public bool IsCurrent { get; set; }
    }

    public class AgreementViewInfoInput
    {
        [JsonProperty("name", DefaultValueHandling = DefaultValueHandling.Include)]
        public AgreementViewInfoInputNameType Name { get; set; } = global::Microsoft.Azure.Workflows.Sdk.Connectors.Adobesign.AgreementViewInfoInputNameType.Authoring;

        [JsonProperty("commonViewConfiguration", DefaultValueHandling = DefaultValueHandling.Include)]
        public AgreementViewInfoInputCommonViewType CommonView { get; set; } = new AgreementViewInfoInputCommonViewType();
    }

    [Newtonsoft.Json.JsonConverter(typeof(Newtonsoft.Json.Converters.StringEnumConverter))]
    public enum AgreementViewInfoInputNameType
    {
        [EnumMember(Value = "COMPOSE")]
        Compose,
        [EnumMember(Value = "MODIFY")]
        Modify,
        [EnumMember(Value = "PREFILL")]
        Prefill,
        [EnumMember(Value = "AUTHORING")]
        Authoring,
        [EnumMember(Value = "SEND_PROGRESS")]
        SendProgress,
        [EnumMember(Value = "POST_CREATE")]
        PostCreate,
        [EnumMember(Value = "DOCUMENT")]
        Document,
        [EnumMember(Value = "MANAGE")]
        Manage,
        [EnumMember(Value = "SIGNING")]
        Signing,
        [EnumMember(Value = "ALL")]
        All
    }

    public class AgreementViewInfoInputCommonViewType
    {
        [JsonProperty("autoLoginUser", DefaultValueHandling = DefaultValueHandling.Include)]
        public bool? AutoLoginUser { get; set; } = true;

        [JsonProperty("noChrome", DefaultValueHandling = DefaultValueHandling.Include)]
        public bool? NoChrome { get; set; } = true;

        [JsonProperty("frameParent")]
        public string FrameParent { get; set; }
    }

    public class AgreementCreationInfoIdV6Input
    {
        public AgreementCreationInfoIdV6Input(string agreementName, DocumentFileInfoId[] document, ParticipantCreateSetInfoV6[] participant)
        {
            this.AgreementName = agreementName;
            this.Document = document;
            this.Participant = participant;
        }

        [JsonProperty("name", DefaultValueHandling = DefaultValueHandling.Include)]
        public string AgreementName { get; set; }

        [JsonProperty("fileInfos", DefaultValueHandling = DefaultValueHandling.Include)]
        public DocumentFileInfoId[] Document { get; set; }

        [JsonProperty("signatureType", DefaultValueHandling = DefaultValueHandling.Include)]
        public AgreementCreationInfoIdV6InputSignatureTypeType SignatureType { get; set; } = global::Microsoft.Azure.Workflows.Sdk.Connectors.Adobesign.AgreementCreationInfoIdV6InputSignatureTypeType.Esign;

        [JsonProperty("participantSetsInfo", DefaultValueHandling = DefaultValueHandling.Include)]
        public ParticipantCreateSetInfoV6[] Participant { get; set; }

        [JsonProperty("groupId")]
        public string GroupId { get; set; }

        [JsonProperty("message", DefaultValueHandling = DefaultValueHandling.Include)]
        public string Message { get; set; } = "Please review and complete this document";

        [JsonProperty("sendType")]
        public AgreementCreationInfoIdV6InputSendTypeType? SendType { get; set; }

        [JsonProperty("ccs")]
        public AgreementCcInfo[] CCs { get; set; }

        [JsonProperty("expirationTime")]
        public string ExpirationTime { get; set; }

        [JsonProperty("externalId")]
        public string ExternalId { get; set; }

        [JsonProperty("reminderFrequency")]
        public AgreementCreationInfoIdV6InputReminderFrequencyType? ReminderFrequency { get; set; }

        [JsonProperty("securityOption")]
        public AgreementCreationInfoIdV6InputSecurityOptionType SecurityOption { get; set; }

        [JsonProperty("mergeFieldInfo")]
        public MergefieldInfo[] FormField { get; set; }

        [JsonProperty("postSignOption")]
        public PostSigningOption PostSignOption { get; set; }

        [JsonProperty("emailOption", DefaultValueHandling = DefaultValueHandling.Include)]
        public EmailOption EmailOption { get; set; } = new EmailOption();

        [JsonProperty("state", DefaultValueHandling = DefaultValueHandling.Include)]
        public AgreementCreationInfoIdV6InputStateType State { get; set; } = global::Microsoft.Azure.Workflows.Sdk.Connectors.Adobesign.AgreementCreationInfoIdV6InputStateType.InProcess;
    }

    public class DocumentFileInfoId
    {
        public DocumentFileInfoId(string id)
        {
            this.Id = id;
        }

        [JsonProperty("transientDocumentId", DefaultValueHandling = DefaultValueHandling.Include)]
        public string Id { get; set; }
    }

    [Newtonsoft.Json.JsonConverter(typeof(Newtonsoft.Json.Converters.StringEnumConverter))]
    public enum AgreementCreationInfoIdV6InputSignatureTypeType
    {
        [EnumMember(Value = "ESIGN")]
        Esign,
        [EnumMember(Value = "WRITTEN")]
        Written
    }

    [Newtonsoft.Json.JsonConverter(typeof(Newtonsoft.Json.Converters.StringEnumConverter))]
    public enum AgreementCreationInfoIdV6InputSendTypeType
    {
        [EnumMember(Value = "REGULAR_SEND")]
        RegularSend,
        [EnumMember(Value = "FILL_SIGN")]
        FillSign,
        [EnumMember(Value = "SELF_SIGN")]
        SelfSign
    }

    [Newtonsoft.Json.JsonConverter(typeof(Newtonsoft.Json.Converters.StringEnumConverter))]
    public enum AgreementCreationInfoIdV6InputReminderFrequencyType
    {
        [EnumMember(Value = "DAILY_UNTIL_SIGNED")]
        DailyUntilSigned,
        [EnumMember(Value = "WEEKLY_UNTIL_SIGNED")]
        WeeklyUntilSigned
    }

    public class AgreementCreationInfoIdV6InputSecurityOptionType
    {
        [JsonProperty("openPassword")]
        public string DocumentPassword { get; set; }
    }

    [Newtonsoft.Json.JsonConverter(typeof(Newtonsoft.Json.Converters.StringEnumConverter))]
    public enum AgreementCreationInfoIdV6InputStateType
    {
        [EnumMember(Value = "AUTHORING")]
        Authoring,
        [EnumMember(Value = "DRAFT")]
        Draft,
        [EnumMember(Value = "IN_PROCESS")]
        InProcess
    }

    public class AgreementCreationInfoTemplateV6Input
    {
        public AgreementCreationInfoTemplateV6Input(string agreementName, DocumentFileInfoTemplate[] library, ParticipantCreateSetInfoV6[] participant)
        {
            this.AgreementName = agreementName;
            this.Library = library;
            this.Participant = participant;
        }

        [JsonProperty("name", DefaultValueHandling = DefaultValueHandling.Include)]
        public string AgreementName { get; set; }

        [JsonProperty("fileInfos", DefaultValueHandling = DefaultValueHandling.Include)]
        public DocumentFileInfoTemplate[] Library { get; set; }

        [JsonProperty("signatureType", DefaultValueHandling = DefaultValueHandling.Include)]
        public AgreementCreationInfoTemplateV6InputSignatureTypeType SignatureType { get; set; } = global::Microsoft.Azure.Workflows.Sdk.Connectors.Adobesign.AgreementCreationInfoTemplateV6InputSignatureTypeType.Esign;

        [JsonProperty("participantSetsInfo", DefaultValueHandling = DefaultValueHandling.Include)]
        public ParticipantCreateSetInfoV6[] Participant { get; set; }

        [JsonProperty("groupId")]
        public string GroupId { get; set; }

        [JsonProperty("message", DefaultValueHandling = DefaultValueHandling.Include)]
        public string Message { get; set; } = "Please review and complete this document";

        [JsonProperty("sendType")]
        public AgreementCreationInfoTemplateV6InputSendTypeType? SendType { get; set; }

        [JsonProperty("ccs")]
        public AgreementCcInfo[] CCs { get; set; }

        [JsonProperty("expirationTime")]
        public string ExpirationTime { get; set; }

        [JsonProperty("externalId")]
        public string ExternalId { get; set; }

        [JsonProperty("reminderFrequency")]
        public AgreementCreationInfoTemplateV6InputReminderFrequencyType? ReminderFrequency { get; set; }

        [JsonProperty("securityOption")]
        public AgreementCreationInfoTemplateV6InputSecurityOptionType SecurityOption { get; set; }

        [JsonProperty("mergeFieldInfo")]
        public MergefieldInfo[] FormField { get; set; }

        [JsonProperty("postSignOption")]
        public PostSigningOption PostSignOption { get; set; }

        [JsonProperty("emailOption", DefaultValueHandling = DefaultValueHandling.Include)]
        public EmailOption EmailOption { get; set; } = new EmailOption();

        [JsonProperty("state", DefaultValueHandling = DefaultValueHandling.Include)]
        public AgreementCreationInfoTemplateV6InputStateType State { get; set; } = global::Microsoft.Azure.Workflows.Sdk.Connectors.Adobesign.AgreementCreationInfoTemplateV6InputStateType.InProcess;
    }

    public class DocumentFileInfoTemplate
    {
        public DocumentFileInfoTemplate(string libraryDocumentId)
        {
            this.LibraryDocumentId = libraryDocumentId;
        }

        [JsonProperty("libraryDocumentId", DefaultValueHandling = DefaultValueHandling.Include)]
        public string LibraryDocumentId { get; set; }
    }

    [Newtonsoft.Json.JsonConverter(typeof(Newtonsoft.Json.Converters.StringEnumConverter))]
    public enum AgreementCreationInfoTemplateV6InputSignatureTypeType
    {
        [EnumMember(Value = "ESIGN")]
        Esign,
        [EnumMember(Value = "WRITTEN")]
        Written
    }

    [Newtonsoft.Json.JsonConverter(typeof(Newtonsoft.Json.Converters.StringEnumConverter))]
    public enum AgreementCreationInfoTemplateV6InputSendTypeType
    {
        [EnumMember(Value = "REGULAR_SEND")]
        RegularSend,
        [EnumMember(Value = "FILL_SIGN")]
        FillSign,
        [EnumMember(Value = "SELF_SIGN")]
        SelfSign
    }

    [Newtonsoft.Json.JsonConverter(typeof(Newtonsoft.Json.Converters.StringEnumConverter))]
    public enum AgreementCreationInfoTemplateV6InputReminderFrequencyType
    {
        [EnumMember(Value = "DAILY_UNTIL_SIGNED")]
        DailyUntilSigned,
        [EnumMember(Value = "WEEKLY_UNTIL_SIGNED")]
        WeeklyUntilSigned
    }

    public class AgreementCreationInfoTemplateV6InputSecurityOptionType
    {
        [JsonProperty("openPassword")]
        public string DocumentPassword { get; set; }
    }

    [Newtonsoft.Json.JsonConverter(typeof(Newtonsoft.Json.Converters.StringEnumConverter))]
    public enum AgreementCreationInfoTemplateV6InputStateType
    {
        [EnumMember(Value = "AUTHORING")]
        Authoring,
        [EnumMember(Value = "DRAFT")]
        Draft,
        [EnumMember(Value = "IN_PROCESS")]
        InProcess
    }

    public class AgreementCreationInfoUrlV6Input
    {
        public AgreementCreationInfoUrlV6Input(string agreementName, DocumentFileInfoUrl[] document, ParticipantCreateSetInfoV6[] participant)
        {
            this.AgreementName = agreementName;
            this.Document = document;
            this.Participant = participant;
        }

        [JsonProperty("name", DefaultValueHandling = DefaultValueHandling.Include)]
        public string AgreementName { get; set; }

        [JsonProperty("fileInfos", DefaultValueHandling = DefaultValueHandling.Include)]
        public DocumentFileInfoUrl[] Document { get; set; }

        [JsonProperty("signatureType", DefaultValueHandling = DefaultValueHandling.Include)]
        public AgreementCreationInfoUrlV6InputSignatureTypeType SignatureType { get; set; } = global::Microsoft.Azure.Workflows.Sdk.Connectors.Adobesign.AgreementCreationInfoUrlV6InputSignatureTypeType.Esign;

        [JsonProperty("participantSetsInfo", DefaultValueHandling = DefaultValueHandling.Include)]
        public ParticipantCreateSetInfoV6[] Participant { get; set; }

        [JsonProperty("groupId")]
        public string GroupId { get; set; }

        [JsonProperty("message", DefaultValueHandling = DefaultValueHandling.Include)]
        public string Message { get; set; } = "Please review and complete this document";

        [JsonProperty("sendType")]
        public AgreementCreationInfoUrlV6InputSendTypeType? SendType { get; set; }

        [JsonProperty("ccs")]
        public AgreementCcInfo[] CCs { get; set; }

        [JsonProperty("expirationTime")]
        public string ExpirationTime { get; set; }

        [JsonProperty("externalId")]
        public string ExternalId { get; set; }

        [JsonProperty("reminderFrequency")]
        public AgreementCreationInfoUrlV6InputReminderFrequencyType? ReminderFrequency { get; set; }

        [JsonProperty("securityOption")]
        public AgreementCreationInfoUrlV6InputSecurityOptionType SecurityOption { get; set; }

        [JsonProperty("mergeFieldInfo")]
        public MergefieldInfo[] FormField { get; set; }

        [JsonProperty("postSignOption")]
        public PostSigningOption PostSignOption { get; set; }

        [JsonProperty("emailOption", DefaultValueHandling = DefaultValueHandling.Include)]
        public EmailOption EmailOption { get; set; } = new EmailOption();

        [JsonProperty("state", DefaultValueHandling = DefaultValueHandling.Include)]
        public AgreementCreationInfoUrlV6InputStateType State { get; set; } = global::Microsoft.Azure.Workflows.Sdk.Connectors.Adobesign.AgreementCreationInfoUrlV6InputStateType.InProcess;
    }

    public class DocumentFileInfoUrl
    {
        public DocumentFileInfoUrl(UrlFileInfo urlFileInfo)
        {
            this.UrlFileInfo = urlFileInfo;
        }

        [JsonProperty("urlFileInfo", DefaultValueHandling = DefaultValueHandling.Include)]
        public UrlFileInfo UrlFileInfo { get; set; }
    }

    public class UrlFileInfo
    {
        public UrlFileInfo(string url, string name, UrlFileInfoMimeTypeType mimeType)
        {
            this.Url = url;
            this.Name = name;
            this.MimeType = mimeType;
        }

        [JsonProperty("url", DefaultValueHandling = DefaultValueHandling.Include)]
        public string Url { get; set; }

        [JsonProperty("name", DefaultValueHandling = DefaultValueHandling.Include)]
        public string Name { get; set; }

        [JsonProperty("mimeType", DefaultValueHandling = DefaultValueHandling.Include)]
        public UrlFileInfoMimeTypeType MimeType { get; set; }
    }

    [Newtonsoft.Json.JsonConverter(typeof(Newtonsoft.Json.Converters.StringEnumConverter))]
    public enum UrlFileInfoMimeTypeType
    {
        [EnumMember(Value = "application/pdf")]
        ApplicationPdf,
        [EnumMember(Value = "application/msword")]
        ApplicationMsword,
        [EnumMember(Value = "application/vnd.openxmlformats-officedocument.wordprocessingml.document")]
        ApplicationVndOpenxmlformatsOfficedocumentWordprocessingmlDocument,
        [EnumMember(Value = "application/vnd.ms-excel")]
        ApplicationVndMsExcel,
        [EnumMember(Value = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet")]
        ApplicationVndOpenxmlformatsOfficedocumentSpreadsheetmlSheet,
        [EnumMember(Value = "application/vnd.ms-powerpoint")]
        ApplicationVndMsPowerpoint,
        [EnumMember(Value = "application/vnd.openxmlformats-officedocument.presentationml.presentation")]
        ApplicationVndOpenxmlformatsOfficedocumentPresentationmlPresentation,
        [EnumMember(Value = "text/plain")]
        TextPlain,
        [EnumMember(Value = "text/rtf")]
        TextRtf,
        [EnumMember(Value = "text/csv")]
        TextCsv,
        [EnumMember(Value = "text/html")]
        TextHtml,
        [EnumMember(Value = "image/tiff")]
        ImageTiff,
        [EnumMember(Value = "image/bmp")]
        ImageBmp,
        [EnumMember(Value = "image/gif")]
        ImageGif,
        [EnumMember(Value = "image/jpeg")]
        ImageJpeg,
        [EnumMember(Value = "image/png")]
        ImagePng
    }

    [Newtonsoft.Json.JsonConverter(typeof(Newtonsoft.Json.Converters.StringEnumConverter))]
    public enum AgreementCreationInfoUrlV6InputSignatureTypeType
    {
        [EnumMember(Value = "ESIGN")]
        Esign,
        [EnumMember(Value = "WRITTEN")]
        Written
    }

    [Newtonsoft.Json.JsonConverter(typeof(Newtonsoft.Json.Converters.StringEnumConverter))]
    public enum AgreementCreationInfoUrlV6InputSendTypeType
    {
        [EnumMember(Value = "REGULAR_SEND")]
        RegularSend,
        [EnumMember(Value = "FILL_SIGN")]
        FillSign,
        [EnumMember(Value = "SELF_SIGN")]
        SelfSign
    }

    [Newtonsoft.Json.JsonConverter(typeof(Newtonsoft.Json.Converters.StringEnumConverter))]
    public enum AgreementCreationInfoUrlV6InputReminderFrequencyType
    {
        [EnumMember(Value = "DAILY_UNTIL_SIGNED")]
        DailyUntilSigned,
        [EnumMember(Value = "WEEKLY_UNTIL_SIGNED")]
        WeeklyUntilSigned
    }

    public class AgreementCreationInfoUrlV6InputSecurityOptionType
    {
        [JsonProperty("openPassword")]
        public string DocumentPassword { get; set; }
    }

    [Newtonsoft.Json.JsonConverter(typeof(Newtonsoft.Json.Converters.StringEnumConverter))]
    public enum AgreementCreationInfoUrlV6InputStateType
    {
        [EnumMember(Value = "AUTHORING")]
        Authoring,
        [EnumMember(Value = "DRAFT")]
        Draft,
        [EnumMember(Value = "IN_PROCESS")]
        InProcess
    }

    public class LibraryDocumentCreationResponseV6
    {
        [JsonProperty("id")]
        public string Id { get; set; }
    }

    public class LibraryDocumentInfoIdInput
    {
        public LibraryDocumentInfoIdInput(string templateName, LibraryDocumentFileInfoId[] document)
        {
            this.TemplateName = templateName;
            this.Document = document;
        }

        [JsonProperty("name", DefaultValueHandling = DefaultValueHandling.Include)]
        public string TemplateName { get; set; }

        [JsonProperty("templateTypes", DefaultValueHandling = DefaultValueHandling.Include)]
        public LibraryDocumentInfoIdInputTemplateTypeTypeItem[] TemplateType { get; set; } = new LibraryDocumentInfoIdInputTemplateTypeTypeItem[]
        {
            global::Microsoft.Azure.Workflows.Sdk.Connectors.Adobesign.LibraryDocumentInfoIdInputTemplateTypeTypeItem.Document
        };

        [JsonProperty("sharingMode", DefaultValueHandling = DefaultValueHandling.Include)]
        public LibraryDocumentInfoIdInputSharingModeType SharingMode { get; set; } = global::Microsoft.Azure.Workflows.Sdk.Connectors.Adobesign.LibraryDocumentInfoIdInputSharingModeType.User;

        [JsonProperty("fileInfos", DefaultValueHandling = DefaultValueHandling.Include)]
        public LibraryDocumentFileInfoId[] Document { get; set; }

        [JsonProperty("state", DefaultValueHandling = DefaultValueHandling.Include)]
        public LibraryDocumentInfoIdInputTemplateStateType TemplateState { get; set; } = global::Microsoft.Azure.Workflows.Sdk.Connectors.Adobesign.LibraryDocumentInfoIdInputTemplateStateType.Active;

        [JsonProperty("groupId")]
        public string GroupId { get; set; }
    }

    [Newtonsoft.Json.JsonConverter(typeof(Newtonsoft.Json.Converters.StringEnumConverter))]
    public enum LibraryDocumentInfoIdInputTemplateTypeTypeItem
    {
        [EnumMember(Value = "DOCUMENT")]
        Document,
        [EnumMember(Value = "FORM_FIELD_LAYER")]
        FormFieldLayer
    }

    [Newtonsoft.Json.JsonConverter(typeof(Newtonsoft.Json.Converters.StringEnumConverter))]
    public enum LibraryDocumentInfoIdInputSharingModeType
    {
        [EnumMember(Value = "USER")]
        User,
        [EnumMember(Value = "GROUP")]
        Group,
        [EnumMember(Value = "ACCOUNT")]
        Account
    }

    public class LibraryDocumentFileInfoId
    {
        public LibraryDocumentFileInfoId(string id)
        {
            this.Id = id;
        }

        [JsonProperty("transientDocumentId", DefaultValueHandling = DefaultValueHandling.Include)]
        public string Id { get; set; }
    }

    [Newtonsoft.Json.JsonConverter(typeof(Newtonsoft.Json.Converters.StringEnumConverter))]
    public enum LibraryDocumentInfoIdInputTemplateStateType
    {
        [EnumMember(Value = "AUTHORING")]
        Authoring,
        [EnumMember(Value = "ACTIVE")]
        Active
    }

    public class LibraryDocumentInfoUrlInput
    {
        public LibraryDocumentInfoUrlInput(string templateName, LibraryDocumentFileInfoUrl[] document)
        {
            this.TemplateName = templateName;
            this.Document = document;
        }

        [JsonProperty("name", DefaultValueHandling = DefaultValueHandling.Include)]
        public string TemplateName { get; set; }

        [JsonProperty("templateTypes", DefaultValueHandling = DefaultValueHandling.Include)]
        public LibraryDocumentInfoUrlInputTemplateTypeTypeItem[] TemplateType { get; set; } = new LibraryDocumentInfoUrlInputTemplateTypeTypeItem[]
        {
            global::Microsoft.Azure.Workflows.Sdk.Connectors.Adobesign.LibraryDocumentInfoUrlInputTemplateTypeTypeItem.Document
        };

        [JsonProperty("sharingMode", DefaultValueHandling = DefaultValueHandling.Include)]
        public LibraryDocumentInfoUrlInputSharingModeType SharingMode { get; set; } = global::Microsoft.Azure.Workflows.Sdk.Connectors.Adobesign.LibraryDocumentInfoUrlInputSharingModeType.User;

        [JsonProperty("fileInfos", DefaultValueHandling = DefaultValueHandling.Include)]
        public LibraryDocumentFileInfoUrl[] Document { get; set; }

        [JsonProperty("state", DefaultValueHandling = DefaultValueHandling.Include)]
        public LibraryDocumentInfoUrlInputTemplateStateType TemplateState { get; set; } = global::Microsoft.Azure.Workflows.Sdk.Connectors.Adobesign.LibraryDocumentInfoUrlInputTemplateStateType.Active;

        [JsonProperty("groupId")]
        public string GroupNameId { get; set; }
    }

    [Newtonsoft.Json.JsonConverter(typeof(Newtonsoft.Json.Converters.StringEnumConverter))]
    public enum LibraryDocumentInfoUrlInputTemplateTypeTypeItem
    {
        [EnumMember(Value = "DOCUMENT")]
        Document,
        [EnumMember(Value = "FORM_FIELD_LAYER")]
        FormFieldLayer
    }

    [Newtonsoft.Json.JsonConverter(typeof(Newtonsoft.Json.Converters.StringEnumConverter))]
    public enum LibraryDocumentInfoUrlInputSharingModeType
    {
        [EnumMember(Value = "USER")]
        User,
        [EnumMember(Value = "GROUP")]
        Group,
        [EnumMember(Value = "ACCOUNT")]
        Account
    }

    public class LibraryDocumentFileInfoUrl
    {
        public LibraryDocumentFileInfoUrl(UrlFileInfo urlFileInfo)
        {
            this.UrlFileInfo = urlFileInfo;
        }

        [JsonProperty("urlFileInfo", DefaultValueHandling = DefaultValueHandling.Include)]
        public UrlFileInfo UrlFileInfo { get; set; }
    }

    [Newtonsoft.Json.JsonConverter(typeof(Newtonsoft.Json.Converters.StringEnumConverter))]
    public enum LibraryDocumentInfoUrlInputTemplateStateType
    {
        [EnumMember(Value = "AUTHORING")]
        Authoring,
        [EnumMember(Value = "ACTIVE")]
        Active
    }

    public class AgreementInfoV6
    {
        [JsonProperty("id")]
        public string AgreementId { get; set; }

        [JsonProperty("createdDate")]
        public string CreatedDate { get; set; }

        [JsonProperty("firstReminderDelay")]
        public int FirstReminderDelay { get; set; }

        [JsonProperty("reminderFrequency")]
        public AgreementInfoV6ReminderFrequencyType ReminderFrequency { get; set; }

        [JsonProperty("expiration")]
        public string ExpirationDate { get; set; }

        [JsonProperty("locale")]
        public string Locale { get; set; }

        [JsonProperty("message")]
        public string Message { get; set; }

        [JsonProperty("name")]
        public string AgreementName { get; set; }

        [JsonProperty("documentVisibilityEnabled")]
        public bool DocumentVisibility { get; set; }

        [JsonProperty("participantSetsInfo")]
        public ParticipantSetInfoV6[] ParticipantSets { get; set; }

        [JsonProperty("signatureType")]
        public AgreementInfoV6SignatureTypeType SignatureType { get; set; }

        [JsonProperty("securityOptions")]
        public string SecurityOptions { get; set; }

        [JsonProperty("status")]
        public AgreementInfoV6StatusType Status { get; set; }

        [JsonProperty("senderEmail")]
        public string SenderEmail { get; set; }

        [JsonProperty("workflowId")]
        public string WorkflowId { get; set; }

        [JsonProperty("ccs")]
        public CcInfo[] CCs { get; set; }

        [JsonProperty("groupId")]
        public string GroupId { get; set; }
    }

    [Newtonsoft.Json.JsonConverter(typeof(Newtonsoft.Json.Converters.StringEnumConverter))]
    public enum AgreementInfoV6ReminderFrequencyType
    {
        [EnumMember(Value = "DAILY_UNTIL_SIGNED")]
        DailyUntilSigned,
        [EnumMember(Value = "WEEKDAILY_UNTIL_SIGNED")]
        WeekdailyUntilSigned,
        [EnumMember(Value = "EVERY_OTHER_DAY_UNTIL_SIGNED")]
        EveryOtherDayUntilSigned,
        [EnumMember(Value = "EVERY_THIRD_DAY_UNTIL_SIGNED")]
        EveryThirdDayUntilSigned,
        [EnumMember(Value = "EVERY_FIFTH_DAY_UNTIL_SIGNED")]
        EveryFifthDayUntilSigned,
        [EnumMember(Value = "WEEKLY_UNTIL_SIGNED")]
        WeeklyUntilSigned
    }

    public class ParticipantSetInfoV6
    {
        [JsonProperty("memberInfos")]
        public GetAgreementInfoMemberInfosV6Response[] ParticipantSetMemberInfos { get; set; }

        [JsonProperty("order")]
        public int Order { get; set; }

        [JsonProperty("role")]
        public ParticipantSetInfoV6RoleType Role { get; set; }

        [JsonProperty("name")]
        public string ParticipantSetName { get; set; }

        [JsonProperty("privateMessage")]
        public string ParticipantSetPrivateMesssage { get; set; }

        [JsonProperty("visiblePages")]
        public string[] ParticipantSetVisiblePages { get; set; }
    }

    public class GetAgreementInfoMemberInfosV6Response
    {
        [JsonProperty("email")]
        public string Email { get; set; }

        [JsonProperty("securityOption")]
        public GetAgreementInfoMemberInfosV6UnnamedTypeResponse Unnamed { get; set; }
    }

    public class GetAgreementInfoMemberInfosV6UnnamedTypeResponse
    {
        [JsonProperty("authenticationMethod")]
        public GetAgreementInfoMemberInfosV6UnnamedTypeAuthenticationTypeResponse Authentication { get; set; }

        [JsonProperty("password")]
        public string Password { get; set; }

        [JsonProperty("phoneInfo")]
        public GetAgreementInfoMemberInfosV6UnnamedTypeUnnamedTypeResponse Unnamed { get; set; }

        [JsonProperty("digAuthInfo")]
        public GetAgreementInfoMemberInfosV6UnnamedTypeDigIdInfoTypeResponse DigIdInfo { get; set; }
    }

    [Newtonsoft.Json.JsonConverter(typeof(Newtonsoft.Json.Converters.StringEnumConverter))]
    public enum GetAgreementInfoMemberInfosV6UnnamedTypeAuthenticationTypeResponse
    {
        [EnumMember(Value = "NONE")]
        None,
        [EnumMember(Value = "PASSWORD")]
        Password,
        [EnumMember(Value = "PHONE")]
        Phone,
        [EnumMember(Value = "KBA")]
        Kba,
        [EnumMember(Value = "ADOBE_SIGN")]
        AdobeSign,
        [EnumMember(Value = "EMAIL_OTP")]
        EmailOtp,
        [EnumMember(Value = "DIG_ID")]
        DigId
    }

    public class GetAgreementInfoMemberInfosV6UnnamedTypeUnnamedTypeResponse
    {
        [JsonProperty("countryCode")]
        public string CountryCode { get; set; }

        [JsonProperty("phone")]
        public string PhoneNo { get; set; }
    }

    public class GetAgreementInfoMemberInfosV6UnnamedTypeDigIdInfoTypeResponse
    {
        [JsonProperty("providerId")]
        public string ProviderId { get; set; }
    }

    [Newtonsoft.Json.JsonConverter(typeof(Newtonsoft.Json.Converters.StringEnumConverter))]
    public enum ParticipantSetInfoV6RoleType
    {
        [EnumMember(Value = "SIGNER")]
        Signer,
        [EnumMember(Value = "APPROVER")]
        Approver,
        [EnumMember(Value = "ACCEPTOR")]
        Acceptor,
        [EnumMember(Value = "CERTIFIED_RECIPIENT")]
        CertifiedRecipient,
        [EnumMember(Value = "FORM_FILLER")]
        FormFiller,
        [EnumMember(Value = "DELEGATE_TO_SIGNER")]
        DelegateToSigner,
        [EnumMember(Value = "DELEGATE_TO_APPROVER")]
        DelegateToApprover,
        [EnumMember(Value = "DELEGATE_TO_ACCEPTOR")]
        DelegateToAcceptor,
        [EnumMember(Value = "DELEGATE_TO_CERTIFIED_RECIPIENT")]
        DelegateToCertifiedRecipient,
        [EnumMember(Value = "DELEGATE_TO_FORM_FILLER")]
        DelegateToFormFiller,
        [EnumMember(Value = "SHARE")]
        Share
    }

    [Newtonsoft.Json.JsonConverter(typeof(Newtonsoft.Json.Converters.StringEnumConverter))]
    public enum AgreementInfoV6SignatureTypeType
    {
        [EnumMember(Value = "ESIGN")]
        Esign,
        [EnumMember(Value = "WRITTEN")]
        Written
    }

    [Newtonsoft.Json.JsonConverter(typeof(Newtonsoft.Json.Converters.StringEnumConverter))]
    public enum AgreementInfoV6StatusType
    {
        [EnumMember(Value = "OUT_FOR_SIGNATURE")]
        OutForSignature,
        [EnumMember(Value = "OUT_FOR_DELIVERY")]
        OutForDelivery,
        [EnumMember(Value = "OUT_FOR_ACCEPTANCE")]
        OutForAcceptance,
        [EnumMember(Value = "OUT_FOR_FORM_FILLING")]
        OutForFormFilling,
        [EnumMember(Value = "OUT_FOR_APPROVAL")]
        OutForApproval,
        [EnumMember(Value = "AUTHORING")]
        Authoring,
        [EnumMember(Value = "CANCELLED")]
        Cancelled,
        [EnumMember(Value = "SIGNED")]
        Signed,
        [EnumMember(Value = "APPROVED")]
        Approved,
        [EnumMember(Value = "DELIVERED")]
        Delivered,
        [EnumMember(Value = "ACCEPTED")]
        Accepted,
        [EnumMember(Value = "FORM_FILLED")]
        FormFilled,
        [EnumMember(Value = "EXPIRED")]
        Expired,
        [EnumMember(Value = "ARCHIVED")]
        Archived,
        [EnumMember(Value = "PREFILL")]
        Prefill,
        [EnumMember(Value = "WIDGET_WAITING_FOR_VERIFICATION")]
        WidgetWaitingForVerification,
        [EnumMember(Value = "DRAFT")]
        Draft,
        [EnumMember(Value = "DOCUMENTS_NOT_YET_PROCESSED")]
        DocumentsNotYetProcessed,
        [EnumMember(Value = "WAITING_FOR_FAXIN")]
        WaitingForFaxin,
        [EnumMember(Value = "WAITING_FOR_VERIFICATION")]
        WaitingForVerification
    }

    public class CcInfo
    {
        [JsonProperty("email")]
        public string Email { get; set; }

        [JsonProperty("label")]
        public string Label { get; set; }

        [JsonProperty("visiblePages")]
        public string[] VisiblePages { get; set; }
    }

    public class AgreementDocumentsV6
    {
        [JsonProperty("documents")]
        public DocumentV6[] Documents { get; set; }

        [JsonProperty("supportingDocuments")]
        public SupportingDocumentV6[] SupportingDocuments { get; set; }
    }

    public class DocumentV6
    {
        [JsonProperty("id")]
        public string DocumentId { get; set; }

        [JsonProperty("mimeType")]
        public string MimeType { get; set; }

        [JsonProperty("name")]
        public string Name { get; set; }

        [JsonProperty("numPages")]
        public int NumPages { get; set; }
    }

    public class SupportingDocumentV6
    {
        [JsonProperty("displayLabel")]
        public string SupportingDocumentName { get; set; }

        [JsonProperty("fieldName")]
        public string SupportingDocumentFieldName { get; set; }

        [JsonProperty("mimeType")]
        public string SupportingDocumentMimeType { get; set; }

        [JsonProperty("numPages")]
        public int SupportingDocumentPages { get; set; }

        [JsonProperty("id")]
        public string SupportingDocumentId { get; set; }
    }

    [Newtonsoft.Json.JsonConverter(typeof(Newtonsoft.Json.Converters.StringEnumConverter))]
    public enum SupportingDocumentContentFormatInput
    {
        [EnumMember(Value = "ORIGINAL")]
        Original,
        [EnumMember(Value = "CONVERTED_PDF")]
        ConvertedPdf
    }

    public class LibraryDocuments
    {
        [JsonProperty("page")]
        public Page Page { get; set; }

        [JsonProperty("libraryDocumentList")]
        public LibraryDocument[] LibraryDocumentList { get; set; }
    }

    public class LibraryDocument
    {
        [JsonProperty("id")]
        public string Id { get; set; }

        [JsonProperty("hidden")]
        public bool Hidden { get; set; }

        [JsonProperty("templateTypes")]
        public LibraryDocumentTemplateTypeSTypeItem[] TemplateTypeS { get; set; }

        [JsonProperty("modifiedDate")]
        public string ModifiedDate { get; set; }

        [JsonProperty("name")]
        public string Name { get; set; }

        [JsonProperty("sharingMode")]
        public LibraryDocumentSharingModeType SharingMode { get; set; }

        [JsonProperty("creatorEmail")]
        public string CreatorEmail { get; set; }

        [JsonProperty("groupId")]
        public string GroupId { get; set; }

        [JsonProperty("status")]
        public LibraryDocumentStatusType Status { get; set; }
    }

    [Newtonsoft.Json.JsonConverter(typeof(Newtonsoft.Json.Converters.StringEnumConverter))]
    public enum LibraryDocumentTemplateTypeSTypeItem
    {
        [EnumMember(Value = "DOCUMENT")]
        Document,
        [EnumMember(Value = "FORM_FIELD_LAYER")]
        FormFieldLayer
    }

    [Newtonsoft.Json.JsonConverter(typeof(Newtonsoft.Json.Converters.StringEnumConverter))]
    public enum LibraryDocumentSharingModeType
    {
        [EnumMember(Value = "USER")]
        User,
        [EnumMember(Value = "GROUP")]
        Group,
        [EnumMember(Value = "ACCOUNT")]
        Account,
        [EnumMember(Value = "GLOBAL")]
        Global
    }

    [Newtonsoft.Json.JsonConverter(typeof(Newtonsoft.Json.Converters.StringEnumConverter))]
    public enum LibraryDocumentStatusType
    {
        [EnumMember(Value = "AUTHORING")]
        Authoring,
        [EnumMember(Value = "ACTIVE")]
        Active,
        [EnumMember(Value = "REMOVED")]
        Removed
    }

    public class WebhookCreationResponse
    {
        [JsonProperty("webhookId")]
        public string WebhookId { get; set; }
    }

    public class CreateWebhookForAgreementCreatedEventWebhookCreationInfoInput
    {
        public CreateWebhookForAgreementCreatedEventWebhookCreationInfoInput(string name, CreateWebhookForAgreementCreatedEventWebhookCreationInfoInputScopeType scope)
        {
            this.Name = name;
            this.Scope = scope;
        }

        [JsonProperty("webhookUrlInfo", DefaultValueHandling = DefaultValueHandling.Include)]
        public WebhookUrlInfo WebhookUrlInfo { get; set; } = new WebhookUrlInfo();

        [JsonProperty("state", DefaultValueHandling = DefaultValueHandling.Include)]
        internal string State { get; set; } = "ACTIVE";

        [JsonProperty("name", DefaultValueHandling = DefaultValueHandling.Include)]
        public string Name { get; set; }

        [JsonProperty("scope", DefaultValueHandling = DefaultValueHandling.Include)]
        public CreateWebhookForAgreementCreatedEventWebhookCreationInfoInputScopeType Scope { get; set; }

        [JsonProperty("webhookSubscriptionEvents", DefaultValueHandling = DefaultValueHandling.Include)]
        internal CreateWebhookForAgreementCreatedEventWebhookCreationInfoInputWebhookSubscriptionEventsTypeItem[] WebhookSubscriptionEvents { get; set; } = new CreateWebhookForAgreementCreatedEventWebhookCreationInfoInputWebhookSubscriptionEventsTypeItem[]
        {
            global::Microsoft.Azure.Workflows.Sdk.Connectors.Adobesign.CreateWebhookForAgreementCreatedEventWebhookCreationInfoInputWebhookSubscriptionEventsTypeItem.AgreementCreated
        };

        [JsonProperty("webhookConditionalParams", DefaultValueHandling = DefaultValueHandling.Include)]
        public WebhookConditionalParamsForAgreementCreatedEvent WebhookConditionalParams { get; set; } = new WebhookConditionalParamsForAgreementCreatedEvent();
    }

    public class WebhookUrlInfo
    {
        [JsonProperty("url", DefaultValueHandling = DefaultValueHandling.Include)]
        internal string Url { get; set; } = "#{listCallbackUrl()}";
    }

    [Newtonsoft.Json.JsonConverter(typeof(Newtonsoft.Json.Converters.StringEnumConverter))]
    public enum CreateWebhookForAgreementCreatedEventWebhookCreationInfoInputScopeType
    {
        [EnumMember(Value = "Any agreement in my account")]
        AnyAgreementInMyAccount,
        [EnumMember(Value = "Any agreement in my group")]
        AnyAgreementInMyGroup,
        [EnumMember(Value = "Any of my agreements")]
        AnyOfMyAgreements
    }

    [Newtonsoft.Json.JsonConverter(typeof(Newtonsoft.Json.Converters.StringEnumConverter))]
    public enum CreateWebhookForAgreementCreatedEventWebhookCreationInfoInputWebhookSubscriptionEventsTypeItem
    {
        [EnumMember(Value = "AGREEMENT_CREATED")]
        AgreementCreated
    }

    public class WebhookConditionalParamsForAgreementCreatedEvent
    {
        [JsonProperty("webhookAgreementEvents", DefaultValueHandling = DefaultValueHandling.Include)]
        public WebhookAgreementEventsForAgreementCreatedEvent WebhookAgreementEvents { get; set; } = new WebhookAgreementEventsForAgreementCreatedEvent();
    }

    public class WebhookAgreementEventsForAgreementCreatedEvent
    {
        [JsonProperty("includeDetailedInfo", DefaultValueHandling = DefaultValueHandling.Include)]
        public bool? IncludeDetailedInfo { get; set; } = false;

        [JsonProperty("includeParticipantsInfo", DefaultValueHandling = DefaultValueHandling.Include)]
        public bool? IncludeParticipantsInfo { get; set; } = false;
    }

    public class CreateWebhookForAgreementSignatureRequestedEventWebhookCreationInfoInput
    {
        public CreateWebhookForAgreementSignatureRequestedEventWebhookCreationInfoInput(string name, CreateWebhookForAgreementSignatureRequestedEventWebhookCreationInfoInputScopeType scope)
        {
            this.Name = name;
            this.Scope = scope;
        }

        [JsonProperty("state", DefaultValueHandling = DefaultValueHandling.Include)]
        internal string State { get; set; } = "ACTIVE";

        [JsonProperty("webhookUrlInfo", DefaultValueHandling = DefaultValueHandling.Include)]
        public WebhookUrlInfo WebhookUrlInfo { get; set; } = new WebhookUrlInfo();

        [JsonProperty("name", DefaultValueHandling = DefaultValueHandling.Include)]
        public string Name { get; set; }

        [JsonProperty("scope", DefaultValueHandling = DefaultValueHandling.Include)]
        public CreateWebhookForAgreementSignatureRequestedEventWebhookCreationInfoInputScopeType Scope { get; set; }

        [JsonProperty("resourceType", DefaultValueHandling = DefaultValueHandling.Include)]
        internal CreateWebhookForAgreementSignatureRequestedEventWebhookCreationInfoInputResourceTypeType ResourceType { get; set; } = global::Microsoft.Azure.Workflows.Sdk.Connectors.Adobesign.CreateWebhookForAgreementSignatureRequestedEventWebhookCreationInfoInputResourceTypeType.Agreement;

        [JsonProperty("resourceId")]
        public string ResourceId { get; set; }

        [JsonProperty("webhookSubscriptionEvents", DefaultValueHandling = DefaultValueHandling.Include)]
        internal CreateWebhookForAgreementSignatureRequestedEventWebhookCreationInfoInputWebhookSubscriptionEventsTypeItem[] WebhookSubscriptionEvents { get; set; } = new CreateWebhookForAgreementSignatureRequestedEventWebhookCreationInfoInputWebhookSubscriptionEventsTypeItem[]
        {
            global::Microsoft.Azure.Workflows.Sdk.Connectors.Adobesign.CreateWebhookForAgreementSignatureRequestedEventWebhookCreationInfoInputWebhookSubscriptionEventsTypeItem.AgreementActionRequested
        };

        [JsonProperty("webhookConditionalParams", DefaultValueHandling = DefaultValueHandling.Include)]
        public WebhookConditionalParams WebhookConditionalParams { get; set; } = new WebhookConditionalParams();
    }

    [Newtonsoft.Json.JsonConverter(typeof(Newtonsoft.Json.Converters.StringEnumConverter))]
    public enum CreateWebhookForAgreementSignatureRequestedEventWebhookCreationInfoInputScopeType
    {
        [EnumMember(Value = "Any agreement in my account")]
        AnyAgreementInMyAccount,
        [EnumMember(Value = "Any agreement in my group")]
        AnyAgreementInMyGroup,
        [EnumMember(Value = "Any of my agreements")]
        AnyOfMyAgreements,
        [EnumMember(Value = "A specific agreement")]
        ASpecificAgreement
    }

    [Newtonsoft.Json.JsonConverter(typeof(Newtonsoft.Json.Converters.StringEnumConverter))]
    public enum CreateWebhookForAgreementSignatureRequestedEventWebhookCreationInfoInputResourceTypeType
    {
        [EnumMember(Value = "AGREEMENT")]
        Agreement
    }

    [Newtonsoft.Json.JsonConverter(typeof(Newtonsoft.Json.Converters.StringEnumConverter))]
    public enum CreateWebhookForAgreementSignatureRequestedEventWebhookCreationInfoInputWebhookSubscriptionEventsTypeItem
    {
        [EnumMember(Value = "AGREEMENT_ACTION_REQUESTED")]
        AgreementActionRequested
    }

    public class WebhookConditionalParams
    {
        [JsonProperty("webhookAgreementEvents", DefaultValueHandling = DefaultValueHandling.Include)]
        public WebhookAgreementEvents WebhookAgreementEvents { get; set; } = new WebhookAgreementEvents();
    }

    public class WebhookAgreementEvents
    {
        [JsonProperty("includeDetailedInfo", DefaultValueHandling = DefaultValueHandling.Include)]
        public bool? IncludeDetailedInfo { get; set; } = false;

        [JsonProperty("includeParticipantsInfo", DefaultValueHandling = DefaultValueHandling.Include)]
        public bool? IncludeParticipantsInfo { get; set; } = false;

        [JsonProperty("includeDocumentsInfo", DefaultValueHandling = DefaultValueHandling.Include)]
        public bool? IncludeDocumentsInfo { get; set; } = false;
    }

    public class CreateWebhookForAgreementSignedEventWebhookCreationInfoInput
    {
        public CreateWebhookForAgreementSignedEventWebhookCreationInfoInput(string name, CreateWebhookForAgreementSignatureRequestedEventWebhookCreationInfoInputScopeType scope)
        {
            this.Name = name;
            this.Scope = scope;
        }

        [JsonProperty("state", DefaultValueHandling = DefaultValueHandling.Include)]
        internal string State { get; set; } = "ACTIVE";

        [JsonProperty("webhookUrlInfo", DefaultValueHandling = DefaultValueHandling.Include)]
        public WebhookUrlInfo WebhookUrlInfo { get; set; } = new WebhookUrlInfo();

        [JsonProperty("name", DefaultValueHandling = DefaultValueHandling.Include)]
        public string Name { get; set; }

        [JsonProperty("scope", DefaultValueHandling = DefaultValueHandling.Include)]
        public CreateWebhookForAgreementSignatureRequestedEventWebhookCreationInfoInputScopeType Scope { get; set; }

        [JsonProperty("resourceType", DefaultValueHandling = DefaultValueHandling.Include)]
        internal CreateWebhookForAgreementSignatureRequestedEventWebhookCreationInfoInputResourceTypeType ResourceType { get; set; } = global::Microsoft.Azure.Workflows.Sdk.Connectors.Adobesign.CreateWebhookForAgreementSignatureRequestedEventWebhookCreationInfoInputResourceTypeType.Agreement;

        [JsonProperty("resourceId")]
        public string ResourceId { get; set; }

        [JsonProperty("webhookSubscriptionEvents", DefaultValueHandling = DefaultValueHandling.Include)]
        internal CreateWebhookForAgreementSignedEventWebhookCreationInfoInputWebhookSubscriptionEventsTypeItem[] WebhookSubscriptionEvents { get; set; } = new CreateWebhookForAgreementSignedEventWebhookCreationInfoInputWebhookSubscriptionEventsTypeItem[]
        {
            global::Microsoft.Azure.Workflows.Sdk.Connectors.Adobesign.CreateWebhookForAgreementSignedEventWebhookCreationInfoInputWebhookSubscriptionEventsTypeItem.AgreementWorkflowCompleted
        };

        [JsonProperty("webhookConditionalParams", DefaultValueHandling = DefaultValueHandling.Include)]
        public WebhookConditionalParamsForAgreementSignedEvent WebhookConditionalParams { get; set; } = new WebhookConditionalParamsForAgreementSignedEvent();
    }

    [Newtonsoft.Json.JsonConverter(typeof(Newtonsoft.Json.Converters.StringEnumConverter))]
    public enum CreateWebhookForAgreementSignedEventWebhookCreationInfoInputWebhookSubscriptionEventsTypeItem
    {
        [EnumMember(Value = "AGREEMENT_WORKFLOW_COMPLETED")]
        AgreementWorkflowCompleted
    }

    public class WebhookConditionalParamsForAgreementSignedEvent
    {
        [JsonProperty("webhookAgreementEvents", DefaultValueHandling = DefaultValueHandling.Include)]
        public WebhookAgreementEventsForSignedEvent WebhookAgreementEvents { get; set; } = new WebhookAgreementEventsForSignedEvent();
    }

    public class WebhookAgreementEventsForSignedEvent
    {
        [JsonProperty("includeDetailedInfo", DefaultValueHandling = DefaultValueHandling.Include)]
        public bool? IncludeDetailedInfo { get; set; } = false;

        [JsonProperty("includeParticipantsInfo", DefaultValueHandling = DefaultValueHandling.Include)]
        public bool? IncludeParticipantsInfo { get; set; } = false;

        [JsonProperty("includeDocumentsInfo", DefaultValueHandling = DefaultValueHandling.Include)]
        public bool? IncludeDocumentsInfo { get; set; } = false;

        [JsonProperty("includeSignedDocuments", DefaultValueHandling = DefaultValueHandling.Include)]
        public bool? IncludeSignedDocuments { get; set; } = false;
    }

    public class CreateWebhookForAgreementStatusUpdatedWebhookCreationInfoInput
    {
        public CreateWebhookForAgreementStatusUpdatedWebhookCreationInfoInput(string name, CreateWebhookForAgreementSignatureRequestedEventWebhookCreationInfoInputScopeType scope, CreateWebhookForAgreementStatusUpdatedWebhookCreationInfoInputWebhookSubscriptionEventsTypeItem[] webhookSubscriptionEvents)
        {
            this.Name = name;
            this.Scope = scope;
            this.WebhookSubscriptionEvents = webhookSubscriptionEvents;
        }

        [JsonProperty("state", DefaultValueHandling = DefaultValueHandling.Include)]
        internal string State { get; set; } = "ACTIVE";

        [JsonProperty("webhookUrlInfo", DefaultValueHandling = DefaultValueHandling.Include)]
        public WebhookUrlInfo WebhookUrlInfo { get; set; } = new WebhookUrlInfo();

        [JsonProperty("name", DefaultValueHandling = DefaultValueHandling.Include)]
        public string Name { get; set; }

        [JsonProperty("scope", DefaultValueHandling = DefaultValueHandling.Include)]
        public CreateWebhookForAgreementSignatureRequestedEventWebhookCreationInfoInputScopeType Scope { get; set; }

        [JsonProperty("resourceType", DefaultValueHandling = DefaultValueHandling.Include)]
        internal CreateWebhookForAgreementSignatureRequestedEventWebhookCreationInfoInputResourceTypeType ResourceType { get; set; } = global::Microsoft.Azure.Workflows.Sdk.Connectors.Adobesign.CreateWebhookForAgreementSignatureRequestedEventWebhookCreationInfoInputResourceTypeType.Agreement;

        [JsonProperty("resourceId")]
        public string ResourceId { get; set; }

        [JsonProperty("webhookSubscriptionEvents", DefaultValueHandling = DefaultValueHandling.Include)]
        public CreateWebhookForAgreementStatusUpdatedWebhookCreationInfoInputWebhookSubscriptionEventsTypeItem[] WebhookSubscriptionEvents { get; set; }

        [JsonProperty("webhookConditionalParams", DefaultValueHandling = DefaultValueHandling.Include)]
        public WebhookConditionalParamsForAgreementStatusChange WebhookConditionalParams { get; set; } = new WebhookConditionalParamsForAgreementStatusChange();
    }

    [Newtonsoft.Json.JsonConverter(typeof(Newtonsoft.Json.Converters.StringEnumConverter))]
    public enum CreateWebhookForAgreementStatusUpdatedWebhookCreationInfoInputWebhookSubscriptionEventsTypeItem
    {
        [EnumMember(Value = "When an agreement is created")]
        WhenAnAgreementIsCreated,
        [EnumMember(Value = "When a participant completes their action")]
        WhenAParticipantCompletesTheirAction,
        [EnumMember(Value = "When an agreement workflow is completed successfully")]
        WhenAnAgreementWorkflowIsCompletedSuccessfully,
        [EnumMember(Value = "When an agreement is cancelled")]
        WhenAnAgreementIsCancelled,
        [EnumMember(Value = "When an agreement is rejected by a participant")]
        WhenAnAgreementIsRejectedByAParticipant,
        [EnumMember(Value = "When an agreement expires")]
        WhenAnAgreementExpires
    }

    public class WebhookConditionalParamsForAgreementStatusChange
    {
        [JsonProperty("webhookAgreementEvents", DefaultValueHandling = DefaultValueHandling.Include)]
        public WebhookAgreementEventsForStatusChange WebhookAgreementEvents { get; set; } = new WebhookAgreementEventsForStatusChange();
    }

    public class WebhookAgreementEventsForStatusChange
    {
        [JsonProperty("includeDetailedInfo", DefaultValueHandling = DefaultValueHandling.Include)]
        public bool? IncludeDetailedInfo { get; set; } = false;

        [JsonProperty("includeParticipantsInfo", DefaultValueHandling = DefaultValueHandling.Include)]
        public bool? IncludeParticipantsInfo { get; set; } = false;

        [JsonProperty("includeDocumentsInfo", DefaultValueHandling = DefaultValueHandling.Include)]
        public bool? IncludeDocumentsInfo { get; set; } = false;

        [JsonProperty("includeSignedDocuments", DefaultValueHandling = DefaultValueHandling.Include)]
        public bool? IncludeSignedDocuments { get; set; } = false;
    }

    public class CreateWebhookGenericWebhookCreationInfoInput
    {
        public CreateWebhookGenericWebhookCreationInfoInput(string name, CreateWebhookGenericWebhookCreationInfoInputScopeType scope, CreateWebhookForGroupEventWebhookCreationInfoInputWebhookSubscriptionEventsTypeItem[] webhookSubscriptionEvents)
        {
            this.Name = name;
            this.Scope = scope;
            this.WebhookSubscriptionEvents = webhookSubscriptionEvents;
        }

        [JsonProperty("state", DefaultValueHandling = DefaultValueHandling.Include)]
        internal string State { get; set; } = "ACTIVE";

        [JsonProperty("webhookUrlInfo", DefaultValueHandling = DefaultValueHandling.Include)]
        public WebhookUrlInfo WebhookUrlInfo { get; set; } = new WebhookUrlInfo();

        [JsonProperty("name", DefaultValueHandling = DefaultValueHandling.Include)]
        public string Name { get; set; }

        [JsonProperty("scope", DefaultValueHandling = DefaultValueHandling.Include)]
        public CreateWebhookGenericWebhookCreationInfoInputScopeType Scope { get; set; }

        [JsonProperty("resourceType")]
        public CreateWebhookGenericWebhookCreationInfoInputResourceTypeType? ResourceType { get; set; }

        [JsonProperty("resourceId")]
        public string ResourceId { get; set; }

        [JsonProperty("webhookSubscriptionEvents", DefaultValueHandling = DefaultValueHandling.Include)]
        public CreateWebhookForGroupEventWebhookCreationInfoInputWebhookSubscriptionEventsTypeItem[] WebhookSubscriptionEvents { get; set; }

        [JsonProperty("webhookConditionalParams")]
        public WebhookConditionalParamsGeneric WebhookConditionalParams { get; set; }
    }

    [Newtonsoft.Json.JsonConverter(typeof(Newtonsoft.Json.Converters.StringEnumConverter))]
    public enum CreateWebhookGenericWebhookCreationInfoInputScopeType
    {
        [EnumMember(Value = "Any resource in my account")]
        AnyResourceInMyAccount,
        [EnumMember(Value = "Any resource in my group")]
        AnyResourceInMyGroup,
        [EnumMember(Value = "Any of my resource")]
        AnyOfMyResource,
        [EnumMember(Value = "A specific resource")]
        ASpecificResource
    }

    [Newtonsoft.Json.JsonConverter(typeof(Newtonsoft.Json.Converters.StringEnumConverter))]
    public enum CreateWebhookGenericWebhookCreationInfoInputResourceTypeType
    {
        Agreement,
        [EnumMember(Value = "Mega Sign")]
        MegaSign,
        [EnumMember(Value = "Web Form")]
        WebForm
    }

    [Newtonsoft.Json.JsonConverter(typeof(Newtonsoft.Json.Converters.StringEnumConverter))]
    public enum CreateWebhookForGroupEventWebhookCreationInfoInputWebhookSubscriptionEventsTypeItem
    {
        [EnumMember(Value = "When any agreement event occurs")]
        WhenAnyAgreementEventOccurs,
        [EnumMember(Value = "When an agreement is created")]
        WhenAnAgreementIsCreated,
        [EnumMember(Value = "When an agreement is sent")]
        WhenAnAgreementIsSent,
        [EnumMember(Value = "When a participant completes their action")]
        WhenAParticipantCompletesTheirAction,
        [EnumMember(Value = "When an agreement workflow is completed successfully")]
        WhenAnAgreementWorkflowIsCompletedSuccessfully,
        [EnumMember(Value = "When an agreement expires")]
        WhenAnAgreementExpires,
        [EnumMember(Value = "When an agreement is deleted")]
        WhenAnAgreementIsDeleted,
        [EnumMember(Value = "When an agreement is cancelled")]
        WhenAnAgreementIsCancelled,
        [EnumMember(Value = "When an agreement is rejected by a participant")]
        WhenAnAgreementIsRejectedByAParticipant,
        [EnumMember(Value = "When an agreement is shared")]
        WhenAnAgreementIsShared,
        [EnumMember(Value = "When an agreement is delegated")]
        WhenAnAgreementIsDelegated,
        [EnumMember(Value = "When an agreement participant is replaced")]
        WhenAnAgreementParticipantIsReplaced,
        [EnumMember(Value = "When an agreement is modified")]
        WhenAnAgreementIsModified,
        [EnumMember(Value = "When an agreement modification is acknowledged")]
        WhenAnAgreementModificationIsAcknowledged,
        [EnumMember(Value = "When an agreement email is viewed by a participant")]
        WhenAnAgreementEmailIsViewedByAParticipant,
        [EnumMember(Value = "When an agreement email gets bounced")]
        WhenAnAgreementEmailGetsBounced,
        [EnumMember(Value = "When an agreement creation fails")]
        WhenAnAgreementCreationFails,
        [EnumMember(Value = "When an offline agreement is synced")]
        WhenAnOfflineAgreementIsSynced,
        [EnumMember(Value = "When an agreement is uploaded by sender")]
        WhenAnAgreementIsUploadedBySender,
        [EnumMember(Value = "When an agreement is vaulted")]
        WhenAnAgreementIsVaulted,
        [EnumMember(Value = "When an agreement participant is authenticated through social identity")]
        WhenAnAgreementParticipantIsAuthenticatedThroughSocialIdentity,
        [EnumMember(Value = "When an agreement participant is authenticated through KBA")]
        WhenAnAgreementParticipantIsAuthenticatedThroughKba,
        [EnumMember(Value = "When any mega sign event occurs")]
        WhenAnyMegaSignEventOccurs,
        [EnumMember(Value = "When a mega sign is created")]
        WhenAMegaSignIsCreated,
        [EnumMember(Value = "When a mega sign is shared")]
        WhenAMegaSignIsShared,
        [EnumMember(Value = "When a mega sign is recalled")]
        WhenAMegaSignIsRecalled,
        [EnumMember(Value = "When any web form event occurs")]
        WhenAnyWebFormEventOccurs,
        [EnumMember(Value = "When a web form is created")]
        WhenAWebFormIsCreated,
        [EnumMember(Value = "When a web form is enabled")]
        WhenAWebFormIsEnabled,
        [EnumMember(Value = "When a web form is disabled")]
        WhenAWebFormIsDisabled,
        [EnumMember(Value = "When a web form is modified")]
        WhenAWebFormIsModified,
        [EnumMember(Value = "When a web form is shared")]
        WhenAWebFormIsShared,
        [EnumMember(Value = "When a web form creation fails")]
        WhenAWebFormCreationFails
    }

    public class WebhookConditionalParamsGeneric
    {
        [JsonProperty("webhookAgreementEvents")]
        public WebhookAgreementEventsGeneric WebhookAgreementEvents { get; set; }

        [JsonProperty("webhookMegaSignEvents")]
        public WebhookMegaSignEventsGeneric WebhookMegaSignEvents { get; set; }

        [JsonProperty("webhookWidgetEvents")]
        public WebhookWidgetEventsGeneric WebhookWidgetEvents { get; set; }
    }

    public class WebhookAgreementEventsGeneric
    {
        [JsonProperty("includeDetailedInfo")]
        public bool? IncludeDetailedInfo { get; set; }

        [JsonProperty("includeParticipantsInfo")]
        public bool? IncludeParticipantsInfo { get; set; }

        [JsonProperty("includeDocumentsInfo")]
        public bool? IncludeDocumentsInfo { get; set; }

        [JsonProperty("includeSignedDocuments")]
        public bool? IncludeSignedDocuments { get; set; }
    }

    public class WebhookMegaSignEventsGeneric
    {
        [JsonProperty("includeDetailedInfo")]
        public bool? IncludeDetailedInfo { get; set; }
    }

    public class WebhookWidgetEventsGeneric
    {
        [JsonProperty("includeDetailedInfo")]
        public bool? IncludeDetailedInfo { get; set; }

        [JsonProperty("includeParticipantsInfo")]
        public bool? IncludeParticipantsInfo { get; set; }

        [JsonProperty("includeDocumentsInfo")]
        public bool? IncludeDocumentsInfo { get; set; }
    }

    public class CreateWebhookForWebFormAgreementEventWebhookCreationInfoInput
    {
        public CreateWebhookForWebFormAgreementEventWebhookCreationInfoInput(string name, string resourceId, CreateWebhookForWebFormAgreementEventWebhookCreationInfoInputWebhookSubscriptionEventsTypeItem[] webhookSubscriptionEvents)
        {
            this.Name = name;
            this.ResourceId = resourceId;
            this.WebhookSubscriptionEvents = webhookSubscriptionEvents;
        }

        [JsonProperty("state", DefaultValueHandling = DefaultValueHandling.Include)]
        internal string State { get; set; } = "ACTIVE";

        [JsonProperty("webhookUrlInfo", DefaultValueHandling = DefaultValueHandling.Include)]
        public WebhookUrlInfo WebhookUrlInfo { get; set; } = new WebhookUrlInfo();

        [JsonProperty("name", DefaultValueHandling = DefaultValueHandling.Include)]
        public string Name { get; set; }

        [JsonProperty("scope", DefaultValueHandling = DefaultValueHandling.Include)]
        internal CreateWebhookForWebFormAgreementEventWebhookCreationInfoInputScopeType Scope { get; set; } = global::Microsoft.Azure.Workflows.Sdk.Connectors.Adobesign.CreateWebhookForWebFormAgreementEventWebhookCreationInfoInputScopeType.Resource;

        [JsonProperty("pageSize", DefaultValueHandling = DefaultValueHandling.Include)]
        public WebhookCreationInfoInputPageSizeType? PageSize { get; set; } = global::Microsoft.Azure.Workflows.Sdk.Connectors.Adobesign.WebhookCreationInfoInputPageSizeType._50;

        [JsonProperty("resourceType", DefaultValueHandling = DefaultValueHandling.Include)]
        internal CreateWebhookForWebFormAgreementEventWebhookCreationInfoInputResourceTypeType ResourceType { get; set; } = global::Microsoft.Azure.Workflows.Sdk.Connectors.Adobesign.CreateWebhookForWebFormAgreementEventWebhookCreationInfoInputResourceTypeType.Widget;

        [JsonProperty("resourceId", DefaultValueHandling = DefaultValueHandling.Include)]
        public string ResourceId { get; set; }

        [JsonProperty("webhookSubscriptionEvents", DefaultValueHandling = DefaultValueHandling.Include)]
        public CreateWebhookForWebFormAgreementEventWebhookCreationInfoInputWebhookSubscriptionEventsTypeItem[] WebhookSubscriptionEvents { get; set; }

        [JsonProperty("webhookConditionalParams", DefaultValueHandling = DefaultValueHandling.Include)]
        public WebhookConditionalParamsForAgreementStatusChange WebhookConditionalParams { get; set; } = new WebhookConditionalParamsForAgreementStatusChange();
    }

    [Newtonsoft.Json.JsonConverter(typeof(Newtonsoft.Json.Converters.StringEnumConverter))]
    public enum CreateWebhookForWebFormAgreementEventWebhookCreationInfoInputScopeType
    {
        [EnumMember(Value = "RESOURCE")]
        Resource
    }

    public enum WebhookCreationInfoInputPageSizeType
    {
        _50 = 50,
        _100 = 100,
        _200 = 200,
        _300 = 300,
        _400 = 400,
        _500 = 500
    }

    [Newtonsoft.Json.JsonConverter(typeof(Newtonsoft.Json.Converters.StringEnumConverter))]
    public enum CreateWebhookForWebFormAgreementEventWebhookCreationInfoInputResourceTypeType
    {
        [EnumMember(Value = "WIDGET")]
        Widget
    }

    [Newtonsoft.Json.JsonConverter(typeof(Newtonsoft.Json.Converters.StringEnumConverter))]
    public enum CreateWebhookForWebFormAgreementEventWebhookCreationInfoInputWebhookSubscriptionEventsTypeItem
    {
        [EnumMember(Value = "When any web form agreement event occurs")]
        WhenAnyWebFormAgreementEventOccurs,
        [EnumMember(Value = "When a web form agreement is created")]
        WhenAWebFormAgreementIsCreated,
        [EnumMember(Value = "When a web form agreement is sent")]
        WhenAWebFormAgreementIsSent,
        [EnumMember(Value = "When a web form agreement participant completes their action")]
        WhenAWebFormAgreementParticipantCompletesTheirAction,
        [EnumMember(Value = "When a web form agreement workflow is completed successfully")]
        WhenAWebFormAgreementWorkflowIsCompletedSuccessfully,
        [EnumMember(Value = "When a web form agreement is cancelled")]
        WhenAWebFormAgreementIsCancelled,
        [EnumMember(Value = "When a web form agreement is rejected by a participant")]
        WhenAWebFormAgreementIsRejectedByAParticipant,
        [EnumMember(Value = "When a web form agreement expires")]
        WhenAWebFormAgreementExpires
    }

    public class CreateWebhookForGroupEventWebhookCreationInfoInput
    {
        public CreateWebhookForGroupEventWebhookCreationInfoInput(string name, CreateWebhookForGroupEventWebhookCreationInfoInputWebhookSubscriptionEventsTypeItem[] webhookSubscriptionEvents)
        {
            this.Name = name;
            this.WebhookSubscriptionEvents = webhookSubscriptionEvents;
        }

        [JsonProperty("state", DefaultValueHandling = DefaultValueHandling.Include)]
        internal string State { get; set; } = "ACTIVE";

        [JsonProperty("webhookUrlInfo", DefaultValueHandling = DefaultValueHandling.Include)]
        public WebhookUrlInfo WebhookUrlInfo { get; set; } = new WebhookUrlInfo();

        [JsonProperty("name", DefaultValueHandling = DefaultValueHandling.Include)]
        public string Name { get; set; }

        [JsonProperty("scope", DefaultValueHandling = DefaultValueHandling.Include)]
        internal CreateWebhookForGroupEventWebhookCreationInfoInputScopeType Scope { get; set; } = global::Microsoft.Azure.Workflows.Sdk.Connectors.Adobesign.CreateWebhookForGroupEventWebhookCreationInfoInputScopeType.AnyResourceInMyGroup;

        [JsonProperty("resourceId")]
        public string ResourceId { get; set; }

        [JsonProperty("webhookSubscriptionEvents", DefaultValueHandling = DefaultValueHandling.Include)]
        public CreateWebhookForGroupEventWebhookCreationInfoInputWebhookSubscriptionEventsTypeItem[] WebhookSubscriptionEvents { get; set; }

        [JsonProperty("webhookConditionalParams")]
        public WebhookConditionalParamsGeneric WebhookConditionalParams { get; set; }
    }

    [Newtonsoft.Json.JsonConverter(typeof(Newtonsoft.Json.Converters.StringEnumConverter))]
    public enum CreateWebhookForGroupEventWebhookCreationInfoInputScopeType
    {
        [EnumMember(Value = "Any resource in my group")]
        AnyResourceInMyGroup
    }
}

namespace Microsoft.Azure.Workflows.Sdk
{
    using Microsoft.Azure.Workflows.Sdk.Connectors.Adobesign;

    public partial class WorkflowManagedActions
    {
        public AdobesignActions Adobesign(string connectionId) => new AdobesignActions(connectionId);
    }

    public partial class WorkflowManagedTriggers
    {
        public AdobesignTriggers Adobesign(string connectionId) => new AdobesignTriggers(connectionId);
    }
}