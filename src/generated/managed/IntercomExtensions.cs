//------------------------------------------------------------
// Copyright (c) Microsoft Corporation.  All rights reserved.
//------------------------------------------------------------

namespace Microsoft.Azure.Workflows.Sdk.Connectors.Intercom
{
    using System.Linq.Expressions;
    using Microsoft.Azure.Workflows.Sdk.Expressions;
    using System.Runtime.Serialization;
    using Newtonsoft.Json;
    using Newtonsoft.Json.Linq;

    public class IntercomActions([ConnectionName] string connectionId)
    {
        [ConnectorOperation(Type = ConnectorType.ApiManagement, ConnectorName = "intercom")]
        public IBodyWorkflowAction<UserResponse, ApiConnectionActionConfiguration> CreateUser(Expression<Func<CreateUserBodyInput>> body)
        {
            var __workflow_body = WorkflowExpression.Compile(body, nameof(body), required: true);
            return new DeferredBodyAction<UserResponse, ApiConnectionActionConfiguration>(() =>
            {
                var apiCallPath = "/users";
                var apiCallHttpMethod = "post";
                var callPayload = new ApiConnectionActionInput(apiCallPath, apiCallHttpMethod, connectionId);
                callPayload.Body = ExpressionConverter.ConvertO(__workflow_body);
                return new ApiConnectionAction<UserResponse>(callPayload);
            });
        }

        [ConnectorOperation(Type = ConnectorType.ApiManagement, ConnectorName = "intercom")]
        public IBodyWorkflowAction<LeadResponse[], ApiConnectionActionConfiguration> ListLeads()
        {
            return new DeferredBodyAction<LeadResponse[], ApiConnectionActionConfiguration>(() =>
            {
                var apiCallPath = "/contacts";
                var apiCallHttpMethod = "get";
                var callPayload = new ApiConnectionActionInput(apiCallPath, apiCallHttpMethod, connectionId);
                return new ApiConnectionAction<LeadResponse[]>(callPayload);
            });
        }

        [ConnectorOperation(Type = ConnectorType.ApiManagement, ConnectorName = "intercom")]
        public IBodyWorkflowAction<LeadResponse, ApiConnectionActionConfiguration> CreateLead(Expression<Func<CreateLeadBodyInput>> body)
        {
            var __workflow_body = WorkflowExpression.Compile(body, nameof(body), required: true);
            return new DeferredBodyAction<LeadResponse, ApiConnectionActionConfiguration>(() =>
            {
                var apiCallPath = "/contacts";
                var apiCallHttpMethod = "post";
                var callPayload = new ApiConnectionActionInput(apiCallPath, apiCallHttpMethod, connectionId);
                callPayload.Body = ExpressionConverter.ConvertO(__workflow_body);
                return new ApiConnectionAction<LeadResponse>(callPayload);
            });
        }

        [ConnectorOperation(Type = ConnectorType.ApiManagement, ConnectorName = "intercom")]
        public IBodyWorkflowAction<UserResponse, ApiConnectionActionConfiguration> GetUser(Expression<Func<string>> userId)
        {
            var __workflow_userId = WorkflowExpression.Compile(userId, nameof(userId), required: true);
            return new DeferredBodyAction<UserResponse, ApiConnectionActionConfiguration>(() =>
            {
                var apiCallPath = ExpressionConverter.Convert(WorkflowExpression.GeneratedPath("/users/{0}", __workflow_userId.WithUrlEncoding(1)));
                var apiCallHttpMethod = "get";
                var callPayload = new ApiConnectionActionInput(apiCallPath, apiCallHttpMethod, connectionId);
                return new ApiConnectionAction<UserResponse>(callPayload);
            });
        }

        [ConnectorOperation(Type = ConnectorType.ApiManagement, ConnectorName = "intercom")]
        public IBodyWorkflowAction<LeadResponse, ApiConnectionActionConfiguration> GetLead(Expression<Func<string>> contactId)
        {
            var __workflow_contactId = WorkflowExpression.Compile(contactId, nameof(contactId), required: true);
            return new DeferredBodyAction<LeadResponse, ApiConnectionActionConfiguration>(() =>
            {
                var apiCallPath = ExpressionConverter.Convert(WorkflowExpression.GeneratedPath("/contacts/{0}", __workflow_contactId.WithUrlEncoding(1)));
                var apiCallHttpMethod = "get";
                var callPayload = new ApiConnectionActionInput(apiCallPath, apiCallHttpMethod, connectionId);
                return new ApiConnectionAction<LeadResponse>(callPayload);
            });
        }
    }

    public class IntercomTriggers([ConnectionName] string connectionId)
    {
        [ConnectorOperation(Type = ConnectorType.ApiManagement, ConnectorName = "intercom")]
        public IBodyWorkflowTrigger<TrigLeadResponse[], ApiConnectionPollingTriggerConfiguration> TrigNewLead()
        {
            return new DeferredBodyTrigger<TrigLeadResponse[], ApiConnectionPollingTriggerConfiguration>(() =>
            {
                var apiCallPath = "/create_lead_trigger/contacts";
                var apiCallHttpMethod = "get";
                var callPayload = new ApiConnectionActionInput(apiCallPath, apiCallHttpMethod, connectionId);
                return new ApiConnectionPollingTrigger<TrigLeadResponse[]>(callPayload);
            });
        }

        [ConnectorOperation(Type = ConnectorType.ApiManagement, ConnectorName = "intercom")]
        public IBodyWorkflowTrigger<TrigUserResponse[], ApiConnectionPollingTriggerConfiguration> TrigNewUser()
        {
            return new DeferredBodyTrigger<TrigUserResponse[], ApiConnectionPollingTriggerConfiguration>(() =>
            {
                var apiCallPath = "/create_user_trigger/users";
                var apiCallHttpMethod = "get";
                var callPayload = new ApiConnectionActionInput(apiCallPath, apiCallHttpMethod, connectionId);
                return new ApiConnectionPollingTrigger<TrigUserResponse[]>(callPayload);
            });
        }

        [ConnectorOperation(Type = ConnectorType.ApiManagement, ConnectorName = "intercom")]
        public IBodyWorkflowTrigger<TrigUserResponse[], ApiConnectionPollingTriggerConfiguration> TrigUpdateUser()
        {
            return new DeferredBodyTrigger<TrigUserResponse[], ApiConnectionPollingTriggerConfiguration>(() =>
            {
                var apiCallPath = "/update_user_trigger/users";
                var apiCallHttpMethod = "get";
                var callPayload = new ApiConnectionActionInput(apiCallPath, apiCallHttpMethod, connectionId);
                return new ApiConnectionPollingTrigger<TrigUserResponse[]>(callPayload);
            });
        }

        [ConnectorOperation(Type = ConnectorType.ApiManagement, ConnectorName = "intercom")]
        public IBodyWorkflowTrigger<TrigConversationResponse[], ApiConnectionPollingTriggerConfiguration> TrigNewConversation()
        {
            return new DeferredBodyTrigger<TrigConversationResponse[], ApiConnectionPollingTriggerConfiguration>(() =>
            {
                var apiCallPath = "/create_conversation_trigger/conversations";
                var apiCallHttpMethod = "get";
                var callPayload = new ApiConnectionActionInput(apiCallPath, apiCallHttpMethod, connectionId);
                return new ApiConnectionPollingTrigger<TrigConversationResponse[]>(callPayload);
            });
        }
    }

    public class UserResponse
    {
        [JsonProperty("id")]
        public string Id { get; set; }

        [JsonProperty("created_at")]
        public string CreatedDateTime { get; set; }

        [JsonProperty("user_id")]
        public string UserId { get; set; }

        [JsonProperty("email")]
        public string Email { get; set; }

        [JsonProperty("phone")]
        public string Phone { get; set; }

        [JsonProperty("name")]
        public string Name { get; set; }

        [JsonProperty("session_count")]
        public int SessionCount { get; set; }

        [JsonProperty("avatar")]
        public UserResponseAvatarType Avatar { get; set; }

        [JsonProperty("unsubscribed_from_emails")]
        public bool IsUnsubscribed { get; set; }

        [JsonProperty("location_data")]
        public UserResponseLocationDataType LocationData { get; set; }

        [JsonProperty("pseudonym")]
        public string Pseudonym { get; set; }
    }

    public class UserResponseAvatarType
    {
        [JsonProperty("image_url")]
        public string ImageUrl { get; set; }
    }

    public class UserResponseLocationDataType
    {
        [JsonProperty("city_name")]
        public string CityName { get; set; }

        [JsonProperty("country_name")]
        public string CountryName { get; set; }

        [JsonProperty("latitude")]
        public double Latitude { get; set; }

        [JsonProperty("longitude")]
        public double Longitude { get; set; }

        [JsonProperty("postal_code")]
        public string PostalCode { get; set; }

        [JsonProperty("region_name")]
        public string RegionName { get; set; }

        [JsonProperty("timezone")]
        public string TimeZone { get; set; }
    }

    public class CreateUserBodyInput
    {
        public CreateUserBodyInput(string email)
        {
            this.Email = email;
        }

        [JsonProperty("email", DefaultValueHandling = DefaultValueHandling.Include)]
        public string Email { get; set; }

        [JsonProperty("name")]
        public string Name { get; set; }

        [JsonProperty("phone")]
        public string Phone { get; set; }

        [JsonProperty("companies")]
        public string CompanyId { get; set; }
    }

    public class LeadResponse
    {
        [JsonProperty("id")]
        public string Id { get; set; }

        [JsonProperty("created_at")]
        public string CreatedDateTime { get; set; }

        [JsonProperty("user_id")]
        public string LeadId { get; set; }

        [JsonProperty("email")]
        public string Email { get; set; }

        [JsonProperty("phone")]
        public string Phone { get; set; }

        [JsonProperty("name")]
        public string Name { get; set; }

        [JsonProperty("avatar")]
        public LeadResponseAvatarType Avatar { get; set; }

        [JsonProperty("unsubscribed_from_emails")]
        public bool IsUnsubscribed { get; set; }

        [JsonProperty("location_data")]
        public LeadResponseLocationDataType LocationData { get; set; }
    }

    public class LeadResponseAvatarType
    {
        [JsonProperty("image_url")]
        public string ImageUrl { get; set; }
    }

    public class LeadResponseLocationDataType
    {
        [JsonProperty("city_name")]
        public string CityName { get; set; }

        [JsonProperty("country_name")]
        public string CountryName { get; set; }

        [JsonProperty("latitude")]
        public double Latitude { get; set; }

        [JsonProperty("longitude")]
        public double Longitude { get; set; }

        [JsonProperty("postal_code")]
        public string PostalCode { get; set; }

        [JsonProperty("region_name")]
        public string RegionName { get; set; }

        [JsonProperty("timezone")]
        public string TimeZone { get; set; }
    }

    public class CreateLeadBodyInput
    {
        public CreateLeadBodyInput(string email)
        {
            this.Email = email;
        }

        [JsonProperty("email", DefaultValueHandling = DefaultValueHandling.Include)]
        public string Email { get; set; }

        [JsonProperty("name")]
        public string Name { get; set; }

        [JsonProperty("phone")]
        public string Phone { get; set; }

        [JsonProperty("avatar")]
        public BodyInputAvatarType Avatar { get; set; }

        [JsonProperty("companies")]
        public string CompanyId { get; set; }
    }

    public class BodyInputAvatarType
    {
        [JsonProperty("image_url")]
        public string ImageUrl { get; set; }
    }

    public class TrigLeadResponse
    {
        [JsonProperty("id")]
        public string Id { get; set; }

        [JsonProperty("created_at")]
        public string CreatedDateTime { get; set; }

        [JsonProperty("user_id")]
        public string UserId { get; set; }

        [JsonProperty("email")]
        public string Email { get; set; }

        [JsonProperty("phone")]
        public string Phone { get; set; }

        [JsonProperty("name")]
        public string Name { get; set; }

        [JsonProperty("avatar")]
        public TrigLeadResponseAvatarType Avatar { get; set; }

        [JsonProperty("unsubscribed_from_emails")]
        public bool IsUnsubscribed { get; set; }

        [JsonProperty("location_data")]
        public TrigLeadResponseLocationDataType LocationData { get; set; }

        [JsonProperty("companies")]
        public TrigLeadResponseCompaniesType Companies { get; set; }

        [JsonProperty("tags")]
        public TrigLeadResponseTagsType Tags { get; set; }
    }

    public class TrigLeadResponseAvatarType
    {
        [JsonProperty("image_url")]
        public string ImageUrl { get; set; }
    }

    public class TrigLeadResponseLocationDataType
    {
        [JsonProperty("city_name")]
        public string CityName { get; set; }

        [JsonProperty("country_name")]
        public string CountryName { get; set; }

        [JsonProperty("latitude")]
        public double Latitude { get; set; }

        [JsonProperty("longitude")]
        public double Longitude { get; set; }

        [JsonProperty("postal_code")]
        public string PostalCode { get; set; }

        [JsonProperty("region_name")]
        public string RegionName { get; set; }

        [JsonProperty("timezone")]
        public string TimeZone { get; set; }
    }

    public class TrigLeadResponseCompaniesType
    {
        [JsonProperty("companies")]
        public TrigLeadResponseCompaniesTypeCompaniesTypeItem[] Companies { get; set; }
    }

    public class TrigLeadResponseCompaniesTypeCompaniesTypeItem
    {
        [JsonProperty("name")]
        public string CompanyName { get; set; }
    }

    public class TrigLeadResponseTagsType
    {
        [JsonProperty("companies")]
        public TrigLeadResponseTagsTypeCompaniesTypeItem[] Companies { get; set; }
    }

    public class TrigLeadResponseTagsTypeCompaniesTypeItem
    {
        [JsonProperty("name")]
        public string TagName { get; set; }
    }

    public class TrigUserResponse
    {
        [JsonProperty("id")]
        public string Id { get; set; }

        [JsonProperty("created_at")]
        public string CreatedDateTime { get; set; }

        [JsonProperty("user_id")]
        public string UserId { get; set; }

        [JsonProperty("email")]
        public string Email { get; set; }

        [JsonProperty("phone")]
        public string Phone { get; set; }

        [JsonProperty("name")]
        public string Name { get; set; }

        [JsonProperty("session_count")]
        public int SessionCount { get; set; }

        [JsonProperty("avatar")]
        public TrigUserResponseAvatarType Avatar { get; set; }

        [JsonProperty("unsubscribed_from_emails")]
        public bool IsUnsubscribed { get; set; }

        [JsonProperty("location_data")]
        public TrigUserResponseLocationDataType LocationData { get; set; }

        [JsonProperty("pseudonym")]
        public string Pseudonym { get; set; }

        [JsonProperty("companies")]
        public TrigUserResponseCompaniesType Companies { get; set; }

        [JsonProperty("tags")]
        public TrigUserResponseTagsType Tags { get; set; }
    }

    public class TrigUserResponseAvatarType
    {
        [JsonProperty("image_url")]
        public string ImageUrl { get; set; }
    }

    public class TrigUserResponseLocationDataType
    {
        [JsonProperty("city_name")]
        public string CityName { get; set; }

        [JsonProperty("country_name")]
        public string CountryName { get; set; }

        [JsonProperty("latitude")]
        public double Latitude { get; set; }

        [JsonProperty("longitude")]
        public double Longitude { get; set; }

        [JsonProperty("postal_code")]
        public string PostalCode { get; set; }

        [JsonProperty("region_name")]
        public string RegionName { get; set; }

        [JsonProperty("timezone")]
        public string TimeZone { get; set; }
    }

    public class TrigUserResponseCompaniesType
    {
        [JsonProperty("companies")]
        public TrigUserResponseCompaniesTypeCompaniesTypeItem[] Companies { get; set; }
    }

    public class TrigUserResponseCompaniesTypeCompaniesTypeItem
    {
        [JsonProperty("name")]
        public string CompanyName { get; set; }
    }

    public class TrigUserResponseTagsType
    {
        [JsonProperty("companies")]
        public TrigUserResponseTagsTypeCompaniesTypeItem[] Companies { get; set; }
    }

    public class TrigUserResponseTagsTypeCompaniesTypeItem
    {
        [JsonProperty("name")]
        public string TagName { get; set; }
    }

    public class TrigConversationResponse
    {
        [JsonProperty("assignee")]
        public TrigConversationResponseAssigneeType Assignee { get; set; }

        [JsonProperty("conversation_message")]
        public TrigConversationResponseConversationMessageType ConversationMessage { get; set; }

        [JsonProperty("created_at")]
        public string CreatedDateTime { get; set; }

        [JsonProperty("id")]
        public string Id { get; set; }

        [JsonProperty("updated_at")]
        public string UpdatedDateTime { get; set; }

        [JsonProperty("user")]
        public TrigConversationResponseUserType User { get; set; }
    }

    public class TrigConversationResponseAssigneeType
    {
        [JsonProperty("id")]
        public string AdminId { get; set; }
    }

    public class TrigConversationResponseConversationMessageType
    {
        [JsonProperty("author")]
        public TrigConversationResponseConversationMessageTypeAuthorType Author { get; set; }

        [JsonProperty("body")]
        public string Text { get; set; }

        [JsonProperty("subject")]
        public string Subject { get; set; }

        [JsonProperty("url")]
        public string MessageUrl { get; set; }
    }

    public class TrigConversationResponseConversationMessageTypeAuthorType
    {
        [JsonProperty("id")]
        public string AuthorId { get; set; }

        [JsonProperty("type")]
        public string AuthorType { get; set; }
    }

    public class TrigConversationResponseUserType
    {
        [JsonProperty("id")]
        public string UserId { get; set; }

        [JsonProperty("type")]
        public string UserType { get; set; }
    }
}

namespace Microsoft.Azure.Workflows.Sdk
{
    using Microsoft.Azure.Workflows.Sdk.Connectors.Intercom;

    public partial class WorkflowManagedActions
    {
        public IntercomActions Intercom(string connectionId) => new IntercomActions(connectionId);
    }

    public partial class WorkflowManagedTriggers
    {
        public IntercomTriggers Intercom(string connectionId) => new IntercomTriggers(connectionId);
    }
}