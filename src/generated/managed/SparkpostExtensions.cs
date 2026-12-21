//------------------------------------------------------------
// Copyright (c) Microsoft Corporation.  All rights reserved.
//------------------------------------------------------------

namespace Microsoft.Azure.Workflows.Sdk.Connectors.Sparkpost
{
    using System.Linq.Expressions;
    using Microsoft.Azure.Workflows.Sdk.Expressions;
    using System.Runtime.Serialization;
    using Newtonsoft.Json;
    using Newtonsoft.Json.Linq;

    public class SparkpostActions([ConnectionName] string connectionId)
    {
        [ConnectorOperation(Type = ConnectorType.ApiManagement, ConnectorName = "sparkpost")]
        public IBodyWorkflowAction<JToken, ApiConnectionActionConfiguration> CreateRecipientList(Expression<Func<RecipientListInput>> recipientList)
        {
            var __workflow_recipientList = WorkflowExpression.Compile(recipientList, nameof(recipientList), required: true);
            return new DeferredBodyAction<JToken, ApiConnectionActionConfiguration>(() =>
            {
                var apiCallPath = "/recipient-lists";
                var apiCallHttpMethod = "post";
                var callPayload = new ApiConnectionActionInput(apiCallPath, apiCallHttpMethod, connectionId);
                callPayload.Body = ExpressionConverter.ConvertO(__workflow_recipientList);
                return new ApiConnectionAction<JToken>(callPayload);
            });
        }

        [ConnectorOperation(Type = ConnectorType.ApiManagement, ConnectorName = "sparkpost")]
        public IBodyWorkflowAction<JToken, ApiConnectionActionConfiguration> AddUserToRecipientList(Expression<Func<string>> recipientListId, Expression<Func<AddUserToRecipientListRequestInput>> addUserToRecipientListRequest)
        {
            var __workflow_recipientListId = WorkflowExpression.Compile(recipientListId, nameof(recipientListId), required: true);
            var __workflow_addUserToRecipientListRequest = WorkflowExpression.Compile(addUserToRecipientListRequest, nameof(addUserToRecipientListRequest), required: true);
            return new DeferredBodyAction<JToken, ApiConnectionActionConfiguration>(() =>
            {
                var apiCallPath = ExpressionConverter.Convert(WorkflowExpression.GeneratedPath("/add-user/recipient-lists/{0}", __workflow_recipientListId.WithUrlEncoding(1)));
                var apiCallHttpMethod = "put";
                var callPayload = new ApiConnectionActionInput(apiCallPath, apiCallHttpMethod, connectionId);
                callPayload.Body = ExpressionConverter.ConvertO(__workflow_addUserToRecipientListRequest);
                return new ApiConnectionAction<JToken>(callPayload);
            });
        }

        [ConnectorOperation(Type = ConnectorType.ApiManagement, ConnectorName = "sparkpost")]
        public IBodyWorkflowAction<JToken, ApiConnectionActionConfiguration> DeleteUserFromRecipientList(Expression<Func<string>> recipientListId, Expression<Func<DeleteUserRequestInput>> deleteUserRequest)
        {
            var __workflow_recipientListId = WorkflowExpression.Compile(recipientListId, nameof(recipientListId), required: true);
            var __workflow_deleteUserRequest = WorkflowExpression.Compile(deleteUserRequest, nameof(deleteUserRequest), required: true);
            return new DeferredBodyAction<JToken, ApiConnectionActionConfiguration>(() =>
            {
                var apiCallPath = ExpressionConverter.Convert(WorkflowExpression.GeneratedPath("/delete-user/recipient-lists/{0}", __workflow_recipientListId.WithUrlEncoding(1)));
                var apiCallHttpMethod = "put";
                var callPayload = new ApiConnectionActionInput(apiCallPath, apiCallHttpMethod, connectionId);
                callPayload.Body = ExpressionConverter.ConvertO(__workflow_deleteUserRequest);
                return new ApiConnectionAction<JToken>(callPayload);
            });
        }

        [ConnectorOperation(Type = ConnectorType.ApiManagement, ConnectorName = "sparkpost")]
        public IBodyWorkflowAction<JToken, ApiConnectionActionConfiguration> SendEmailToRecipientList(Expression<Func<SendEmailToRecipientListRequestInput>> request)
        {
            var __workflow_request = WorkflowExpression.Compile(request, nameof(request), required: true);
            return new DeferredBodyAction<JToken, ApiConnectionActionConfiguration>(() =>
            {
                var apiCallPath = "/transmissions";
                var apiCallHttpMethod = "post";
                var callPayload = new ApiConnectionActionInput(apiCallPath, apiCallHttpMethod, connectionId);
                callPayload.Body = ExpressionConverter.ConvertO(__workflow_request);
                return new ApiConnectionAction<JToken>(callPayload);
            });
        }

        [ConnectorOperation(Type = ConnectorType.ApiManagement, ConnectorName = "sparkpost")]
        public IBodyWorkflowAction<JToken, ApiConnectionActionConfiguration> SendEmailToRecipient(Expression<Func<SendEmailToRecipientRequestInput>> request)
        {
            var __workflow_request = WorkflowExpression.Compile(request, nameof(request), required: true);
            return new DeferredBodyAction<JToken, ApiConnectionActionConfiguration>(() =>
            {
                var apiCallPath = "/transmissions/singleRecipient";
                var apiCallHttpMethod = "post";
                var callPayload = new ApiConnectionActionInput(apiCallPath, apiCallHttpMethod, connectionId);
                callPayload.Body = ExpressionConverter.ConvertO(__workflow_request);
                return new ApiConnectionAction<JToken>(callPayload);
            });
        }
    }

    public class SparkpostTriggers([ConnectionName] string connectionId)
    {
        [ConnectorOperation(Type = ConnectorType.ApiManagement, ConnectorName = "sparkpost")]
        public IBodyWorkflowTrigger<ListRecipientListsResponse, ApiConnectionPollingTriggerConfiguration> OnNewRecipientList()
        {
            return new DeferredBodyTrigger<ListRecipientListsResponse, ApiConnectionPollingTriggerConfiguration>(() =>
            {
                var apiCallPath = "/trigger/recipient-lists";
                var apiCallHttpMethod = "get";
                var callPayload = new ApiConnectionActionInput(apiCallPath, apiCallHttpMethod, connectionId);
                return new ApiConnectionPollingTrigger<ListRecipientListsResponse>(callPayload);
            });
        }
    }

    public class RecipientListInput
    {
        [JsonProperty("id")]
        public string IdOfTheRecipientList { get; set; }

        [JsonProperty("name")]
        public string NameOfTheRecipientList { get; set; }

        [JsonProperty("description")]
        public string Description { get; set; }

        [JsonProperty("email")]
        public string EmailAddressOfFirstRecipient { get; set; }
    }

    public class AddUserToRecipientListRequestInput
    {
        public AddUserToRecipientListRequestInput(Recipient recipient)
        {
            this.Recipient = recipient;
        }

        [JsonProperty("recipient", DefaultValueHandling = DefaultValueHandling.Include)]
        public Recipient Recipient { get; set; }
    }

    public class Recipient
    {
        public Recipient(Address address)
        {
            this.Address = address;
        }

        [JsonProperty("address", DefaultValueHandling = DefaultValueHandling.Include)]
        public Address Address { get; set; }
    }

    public class Address
    {
        public Address(string emailAddress)
        {
            this.EmailAddress = emailAddress;
        }

        [JsonProperty("email", DefaultValueHandling = DefaultValueHandling.Include)]
        public string EmailAddress { get; set; }

        [JsonProperty("name")]
        public string Name { get; set; }
    }

    public class DeleteUserRequestInput
    {
        [JsonProperty("email_address")]
        public string EmailAddress { get; set; }
    }

    public class SendEmailToRecipientListRequestInput
    {
        public SendEmailToRecipientListRequestInput(EmailRecipientList recipients, EmailTemplateList content)
        {
            this.Recipients = recipients;
            this.Content = content;
        }

        [JsonProperty("recipients", DefaultValueHandling = DefaultValueHandling.Include)]
        public EmailRecipientList Recipients { get; set; }

        [JsonProperty("content", DefaultValueHandling = DefaultValueHandling.Include)]
        public EmailTemplateList Content { get; set; }

        [JsonProperty("campaign_id")]
        public string CampaignId { get; set; }
    }

    public class EmailRecipientList
    {
        public EmailRecipientList(string recipient)
        {
            this.Recipient = recipient;
        }

        [JsonProperty("list_id", DefaultValueHandling = DefaultValueHandling.Include)]
        public string Recipient { get; set; }
    }

    public class EmailTemplateList
    {
        public EmailTemplateList(string template)
        {
            this.Template = template;
        }

        [JsonProperty("template_id", DefaultValueHandling = DefaultValueHandling.Include)]
        public string Template { get; set; }
    }

    public class SendEmailToRecipientRequestInput
    {
        public SendEmailToRecipientRequestInput(EmailTemplateList content, EmailRecipient[] recipients)
        {
            this.Content = content;
            this.Recipients = recipients;
        }

        [JsonProperty("content", DefaultValueHandling = DefaultValueHandling.Include)]
        public EmailTemplateList Content { get; set; }

        [JsonProperty("recipients", DefaultValueHandling = DefaultValueHandling.Include)]
        public EmailRecipient[] Recipients { get; set; }
    }

    public class EmailRecipient
    {
        public EmailRecipient(string emailAddress)
        {
            this.EmailAddress = emailAddress;
        }

        [JsonProperty("address", DefaultValueHandling = DefaultValueHandling.Include)]
        public string EmailAddress { get; set; }
    }

    public class ListRecipientListsResponse
    {
        [JsonProperty("results")]
        public ListRecipientListsEntry[] Recipients { get; set; }
    }

    public class ListRecipientListsEntry
    {
        [JsonProperty("id")]
        public string ListId { get; set; }

        [JsonProperty("name")]
        public string ListName { get; set; }

        [JsonProperty("description")]
        public string ListDescription { get; set; }
    }
}

namespace Microsoft.Azure.Workflows.Sdk
{
    using Microsoft.Azure.Workflows.Sdk.Connectors.Sparkpost;

    public partial class WorkflowManagedActions
    {
        public SparkpostActions Sparkpost(string connectionId) => new SparkpostActions(connectionId);
    }

    public partial class WorkflowManagedTriggers
    {
        public SparkpostTriggers Sparkpost(string connectionId) => new SparkpostTriggers(connectionId);
    }
}