//------------------------------------------------------------
// Copyright (c) Microsoft Corporation.  All rights reserved.
//------------------------------------------------------------

namespace Microsoft.Azure.Workflows.Sdk.Connectors.Microsoftschooldatasync
{
    using System.Linq.Expressions;
    using Microsoft.Azure.Workflows.Sdk.Expressions;
    using System.Runtime.Serialization;
    using Newtonsoft.Json;
    using Newtonsoft.Json.Linq;

    public class MicrosoftschooldatasyncActions([ConnectionName] string connectionId)
    {
        [ConnectorOperation(Type = ConnectorType.ApiManagement, ConnectorName = "microsoftschooldatasync")]
        public IBodyWorkflowAction<GetUploadUrlResponse, ApiConnectionActionConfiguration> GetUploadUrl(Expression<Func<string>> instanceId)
        {
            var __workflow_instanceId = WorkflowExpression.Compile(instanceId, nameof(instanceId), required: true);
            return new DeferredBodyAction<GetUploadUrlResponse, ApiConnectionActionConfiguration>(() =>
            {
                var apiCallPath = ExpressionConverter.Convert(WorkflowExpression.GeneratedPath("/synchronizationProfiles/{0}/uploadUrl", __workflow_instanceId.WithUrlEncoding(1)));
                var apiCallHttpMethod = "get";
                var callPayload = new ApiConnectionActionInput(apiCallPath, apiCallHttpMethod, connectionId);
                return new ApiConnectionAction<GetUploadUrlResponse>(callPayload);
            });
        }

        [ConnectorOperation(Type = ConnectorType.ApiManagement, ConnectorName = "microsoftschooldatasync")]
        public IBodyWorkflowAction<GetSynchronizationprofilesResponse, ApiConnectionActionConfiguration> GetSynchronizationprofiles()
        {
            return new DeferredBodyAction<GetSynchronizationprofilesResponse, ApiConnectionActionConfiguration>(() =>
            {
                var apiCallPath = "/synchronizationProfiles";
                var apiCallHttpMethod = "get";
                var callPayload = new ApiConnectionActionInput(apiCallPath, apiCallHttpMethod, connectionId);
                return new ApiConnectionAction<GetSynchronizationprofilesResponse>(callPayload);
            });
        }

        [ConnectorOperation(Type = ConnectorType.ApiManagement, ConnectorName = "microsoftschooldatasync")]
        public IBodyWorkflowAction<PostStartSyncResponse, ApiConnectionActionConfiguration> PostStartSync(Expression<Func<string>> instanceId)
        {
            var __workflow_instanceId = WorkflowExpression.Compile(instanceId, nameof(instanceId), required: true);
            return new DeferredBodyAction<PostStartSyncResponse, ApiConnectionActionConfiguration>(() =>
            {
                var apiCallPath = ExpressionConverter.Convert(WorkflowExpression.GeneratedPath("/synchronizationProfiles/{0}/start", __workflow_instanceId.WithUrlEncoding(1)));
                var apiCallHttpMethod = "post";
                var callPayload = new ApiConnectionActionInput(apiCallPath, apiCallHttpMethod, connectionId);
                return new ApiConnectionAction<PostStartSyncResponse>(callPayload);
            });
        }
    }

    public class MicrosoftschooldatasyncTriggers([ConnectionName] string connectionId)
    {
    }

    public class GetUploadUrlResponse
    {
        [JsonProperty("@odata.context")]
        public string Context { get; set; }

        [JsonProperty("value")]
        public string Value { get; set; }
    }

    public class GetSynchronizationprofilesResponse
    {
        [JsonProperty("@odata.context")]
        public string Context { get; set; }

        [JsonProperty("value")]
        public GetSynchronizationprofilesResponseValueTypeItem[] Value { get; set; }
    }

    public class GetSynchronizationprofilesResponseValueTypeItem
    {
        [JsonProperty("displayName")]
        public string DisplayName { get; set; }

        [JsonProperty("state")]
        public string State { get; set; }

        [JsonProperty("handleSpecialCharacterConstraint")]
        public bool HandleSpecialCharacterConstraint { get; set; }

        [JsonProperty("termStartDate")]
        public string TermStartDate { get; set; }

        [JsonProperty("termEndDate")]
        public string TermEndDate { get; set; }

        [JsonProperty("dateFormat")]
        public string DateFormat { get; set; }

        [JsonProperty("id")]
        public string Id { get; set; }

        [JsonProperty("dataProvider")]
        public GetSynchronizationprofilesResponseValueTypeItemDataProviderType DataProvider { get; set; }

        [JsonProperty("identitySynchronizationConfiguration")]
        public GetSynchronizationprofilesResponseValueTypeItemIdentitySynchronizationConfigurationType IdentitySynchronizationConfiguration { get; set; }

        [JsonProperty("licensesToAssign")]
        public GetSynchronizationprofilesResponseValueTypeItemLicensesToAssignTypeItem[] LicensesToAssign { get; set; }
    }

    public class GetSynchronizationprofilesResponseValueTypeItemDataProviderType
    {
        [JsonProperty("@odata.type")]
        public string Type { get; set; }

        [JsonProperty("customizations")]
        public GetSynchronizationprofilesResponseValueTypeItemDataProviderTypeCustomizationsType Customizations { get; set; }
    }

    public class GetSynchronizationprofilesResponseValueTypeItemDataProviderTypeCustomizationsType
    {
        [JsonProperty("school")]
        public GetSynchronizationprofilesResponseValueTypeItemDataProviderTypeCustomizationsTypeSchoolType School { get; set; }

        [JsonProperty("section")]
        public GetSynchronizationprofilesResponseValueTypeItemDataProviderTypeCustomizationsTypeSectionType Section { get; set; }

        [JsonProperty("student")]
        public GetSynchronizationprofilesResponseValueTypeItemDataProviderTypeCustomizationsTypeStudentType Student { get; set; }

        [JsonProperty("teacher")]
        public GetSynchronizationprofilesResponseValueTypeItemDataProviderTypeCustomizationsTypeTeacherType Teacher { get; set; }

        [JsonProperty("studentEnrollment")]
        public GetSynchronizationprofilesResponseValueTypeItemDataProviderTypeCustomizationsTypeStudentEnrollmentType StudentEnrollment { get; set; }

        [JsonProperty("teacherRoster")]
        public GetSynchronizationprofilesResponseValueTypeItemDataProviderTypeCustomizationsTypeTeacherRosterType TeacherRoster { get; set; }
    }

    public class GetSynchronizationprofilesResponseValueTypeItemDataProviderTypeCustomizationsTypeSchoolType
    {
        [JsonProperty("optionalPropertiesToSync")]
        public string[] OptionalPropertiesToSync { get; set; }

        [JsonProperty("synchronizationStartDate")]
        public string SynchronizationStartDate { get; set; }

        [JsonProperty("isSyncDeferred")]
        public bool IsSyncDeferred { get; set; }

        [JsonProperty("allowDisplayNameUpdate")]
        public bool AllowDisplayNameUpdate { get; set; }
    }

    public class GetSynchronizationprofilesResponseValueTypeItemDataProviderTypeCustomizationsTypeSectionType
    {
        [JsonProperty("optionalPropertiesToSync")]
        public string[] OptionalPropertiesToSync { get; set; }

        [JsonProperty("synchronizationStartDate")]
        public string SynchronizationStartDate { get; set; }

        [JsonProperty("isSyncDeferred")]
        public bool IsSyncDeferred { get; set; }

        [JsonProperty("allowDisplayNameUpdate")]
        public bool AllowDisplayNameUpdate { get; set; }
    }

    public class GetSynchronizationprofilesResponseValueTypeItemDataProviderTypeCustomizationsTypeStudentType
    {
        [JsonProperty("optionalPropertiesToSync")]
        public string[] OptionalPropertiesToSync { get; set; }

        [JsonProperty("synchronizationStartDate")]
        public string SynchronizationStartDate { get; set; }

        [JsonProperty("isSyncDeferred")]
        public bool IsSyncDeferred { get; set; }

        [JsonProperty("allowDisplayNameUpdate")]
        public bool AllowDisplayNameUpdate { get; set; }
    }

    public class GetSynchronizationprofilesResponseValueTypeItemDataProviderTypeCustomizationsTypeTeacherType
    {
        [JsonProperty("optionalPropertiesToSync")]
        public string[] OptionalPropertiesToSync { get; set; }

        [JsonProperty("synchronizationStartDate")]
        public string SynchronizationStartDate { get; set; }

        [JsonProperty("isSyncDeferred")]
        public bool IsSyncDeferred { get; set; }

        [JsonProperty("allowDisplayNameUpdate")]
        public bool AllowDisplayNameUpdate { get; set; }
    }

    public class GetSynchronizationprofilesResponseValueTypeItemDataProviderTypeCustomizationsTypeStudentEnrollmentType
    {
        [JsonProperty("optionalPropertiesToSync")]
        public string[] OptionalPropertiesToSync { get; set; }

        [JsonProperty("synchronizationStartDate")]
        public string SynchronizationStartDate { get; set; }

        [JsonProperty("isSyncDeferred")]
        public bool IsSyncDeferred { get; set; }

        [JsonProperty("allowDisplayNameUpdate")]
        public bool AllowDisplayNameUpdate { get; set; }
    }

    public class GetSynchronizationprofilesResponseValueTypeItemDataProviderTypeCustomizationsTypeTeacherRosterType
    {
        [JsonProperty("optionalPropertiesToSync")]
        public string[] OptionalPropertiesToSync { get; set; }

        [JsonProperty("synchronizationStartDate")]
        public string SynchronizationStartDate { get; set; }

        [JsonProperty("isSyncDeferred")]
        public bool IsSyncDeferred { get; set; }

        [JsonProperty("allowDisplayNameUpdate")]
        public bool AllowDisplayNameUpdate { get; set; }
    }

    public class GetSynchronizationprofilesResponseValueTypeItemIdentitySynchronizationConfigurationType
    {
        [JsonProperty("@odata.type")]
        public string Type { get; set; }

        [JsonProperty("userDomains")]
        public GetSynchronizationprofilesResponseValueTypeItemIdentitySynchronizationConfigurationTypeUserDomainsTypeItem[] UserDomains { get; set; }

        [JsonProperty("matchingOptions")]
        public GetSynchronizationprofilesResponseValueTypeItemIdentitySynchronizationConfigurationTypeMatchingOptionsTypeItem[] MatchingOptions { get; set; }
    }

    public class GetSynchronizationprofilesResponseValueTypeItemIdentitySynchronizationConfigurationTypeUserDomainsTypeItem
    {
        [JsonProperty("appliesTo")]
        public string AppliesTo { get; set; }

        [JsonProperty("name")]
        public string Name { get; set; }
    }

    public class GetSynchronizationprofilesResponseValueTypeItemIdentitySynchronizationConfigurationTypeMatchingOptionsTypeItem
    {
        [JsonProperty("appliesTo")]
        public string AppliesTo { get; set; }

        [JsonProperty("sourcePropertyName")]
        public string SourcePropertyName { get; set; }

        [JsonProperty("targetPropertyName")]
        public string TargetPropertyName { get; set; }

        [JsonProperty("targetDomain")]
        public string TargetDomain { get; set; }
    }

    public class GetSynchronizationprofilesResponseValueTypeItemLicensesToAssignTypeItem
    {
        [JsonProperty("appliesTo")]
        public string AppliesTo { get; set; }

        [JsonProperty("skuIds")]
        public string[] SkuIds { get; set; }
    }

    public class PostStartSyncResponse
    {
        [JsonProperty("@odata.context")]
        public string Context { get; set; }

        [JsonProperty("value")]
        public JToken[] Value { get; set; }
    }
}

namespace Microsoft.Azure.Workflows.Sdk
{
    using Microsoft.Azure.Workflows.Sdk.Connectors.Microsoftschooldatasync;

    public partial class WorkflowManagedActions
    {
        public MicrosoftschooldatasyncActions Microsoftschooldatasync(string connectionId) => new MicrosoftschooldatasyncActions(connectionId);
    }

    public partial class WorkflowManagedTriggers
    {
        public MicrosoftschooldatasyncTriggers Microsoftschooldatasync(string connectionId) => new MicrosoftschooldatasyncTriggers(connectionId);
    }
}