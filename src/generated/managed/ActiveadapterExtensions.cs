//------------------------------------------------------------
// Copyright (c) Microsoft Corporation.  All rights reserved.
//------------------------------------------------------------

namespace Microsoft.Azure.Workflows.Sdk.Connectors.Activeadapter
{
    using System.Linq.Expressions;
    using Microsoft.Azure.Workflows.Sdk.Expressions;
    using System.Runtime.Serialization;
    using Newtonsoft.Json;
    using Newtonsoft.Json.Linq;

    public class ActiveadapterActions([ConnectionName] string connectionId)
    {
        [ConnectorOperation(Type = ConnectorType.ApiManagement, ConnectorName = "activeadapter")]
        public IBodyWorkflowAction<WriteResult, ApiConnectionActionConfiguration> CreateUser(Expression<Func<CreateUserBodyInput>> body)
        {
            var __workflow_body = WorkflowExpression.Compile(body, nameof(body), required: true);
            return new DeferredBodyAction<WriteResult, ApiConnectionActionConfiguration>(() =>
            {
                var apiCallPath = "/create-user";
                var apiCallHttpMethod = "post";
                var callPayload = new ApiConnectionActionInput(apiCallPath, apiCallHttpMethod, connectionId);
                callPayload.Body = ExpressionConverter.ConvertO(__workflow_body);
                return new ApiConnectionAction<WriteResult>(callPayload);
            });
        }

        [ConnectorOperation(Type = ConnectorType.ApiManagement, ConnectorName = "activeadapter")]
        public IBodyWorkflowAction<WriteResult, ApiConnectionActionConfiguration> UpdateUser(Expression<Func<UpdateUserBodyInput>> body)
        {
            var __workflow_body = WorkflowExpression.Compile(body, nameof(body), required: true);
            return new DeferredBodyAction<WriteResult, ApiConnectionActionConfiguration>(() =>
            {
                var apiCallPath = "/update-user";
                var apiCallHttpMethod = "post";
                var callPayload = new ApiConnectionActionInput(apiCallPath, apiCallHttpMethod, connectionId);
                callPayload.Body = ExpressionConverter.ConvertO(__workflow_body);
                return new ApiConnectionAction<WriteResult>(callPayload);
            });
        }

        [ConnectorOperation(Type = ConnectorType.ApiManagement, ConnectorName = "activeadapter")]
        public IBodyWorkflowAction<UserObject, ApiConnectionActionConfiguration> GetUser(Expression<Func<string>> identity, Expression<Func<string>> attributes = null)
        {
            var __workflow_identity = WorkflowExpression.Compile(identity, nameof(identity), required: true);
            var __workflow_attributes = WorkflowExpression.Compile(attributes, nameof(attributes), required: false);
            return new DeferredBodyAction<UserObject, ApiConnectionActionConfiguration>(() =>
            {
                var apiCallPath = "/get-user";
                var apiCallHttpMethod = "get";
                var callPayload = new ApiConnectionActionInput(apiCallPath, apiCallHttpMethod, connectionId);
                callPayload.Queries["identity"] = ExpressionConverter.Convert(__workflow_identity);
                if (__workflow_attributes != null)
                    callPayload.Queries["attributes"] = ExpressionConverter.Convert(__workflow_attributes);
                return new ApiConnectionAction<UserObject>(callPayload);
            });
        }

        [ConnectorOperation(Type = ConnectorType.ApiManagement, ConnectorName = "activeadapter")]
        public IBodyWorkflowAction<FindUsersResult, ApiConnectionActionConfiguration> FindUsers(Expression<Func<FindContactsBodyInput>> body)
        {
            var __workflow_body = WorkflowExpression.Compile(body, nameof(body), required: true);
            return new DeferredBodyAction<FindUsersResult, ApiConnectionActionConfiguration>(() =>
            {
                var apiCallPath = "/find-users";
                var apiCallHttpMethod = "post";
                var callPayload = new ApiConnectionActionInput(apiCallPath, apiCallHttpMethod, connectionId);
                callPayload.Body = ExpressionConverter.ConvertO(__workflow_body);
                return new ApiConnectionAction<FindUsersResult>(callPayload);
            });
        }

        [ConnectorOperation(Type = ConnectorType.ApiManagement, ConnectorName = "activeadapter")]
        public IBodyWorkflowAction<WriteResult, ApiConnectionActionConfiguration> SetUserEnabled(Expression<Func<SetUserEnabledBodyInput>> body)
        {
            var __workflow_body = WorkflowExpression.Compile(body, nameof(body), required: true);
            return new DeferredBodyAction<WriteResult, ApiConnectionActionConfiguration>(() =>
            {
                var apiCallPath = "/set-user-enabled";
                var apiCallHttpMethod = "post";
                var callPayload = new ApiConnectionActionInput(apiCallPath, apiCallHttpMethod, connectionId);
                callPayload.Body = ExpressionConverter.ConvertO(__workflow_body);
                return new ApiConnectionAction<WriteResult>(callPayload);
            });
        }

        [ConnectorOperation(Type = ConnectorType.ApiManagement, ConnectorName = "activeadapter")]
        public IBodyWorkflowAction<WriteResult, ApiConnectionActionConfiguration> ResetUserPassword(Expression<Func<ResetUserPasswordBodyInput>> body)
        {
            var __workflow_body = WorkflowExpression.Compile(body, nameof(body), required: true);
            return new DeferredBodyAction<WriteResult, ApiConnectionActionConfiguration>(() =>
            {
                var apiCallPath = "/reset-user-password";
                var apiCallHttpMethod = "post";
                var callPayload = new ApiConnectionActionInput(apiCallPath, apiCallHttpMethod, connectionId);
                callPayload.Body = ExpressionConverter.ConvertO(__workflow_body);
                return new ApiConnectionAction<WriteResult>(callPayload);
            });
        }

        [ConnectorOperation(Type = ConnectorType.ApiManagement, ConnectorName = "activeadapter")]
        public IBodyWorkflowAction<WriteResult, ApiConnectionActionConfiguration> UnlockUser(Expression<Func<DeleteUserBodyInput>> body)
        {
            var __workflow_body = WorkflowExpression.Compile(body, nameof(body), required: true);
            return new DeferredBodyAction<WriteResult, ApiConnectionActionConfiguration>(() =>
            {
                var apiCallPath = "/unlock-user";
                var apiCallHttpMethod = "post";
                var callPayload = new ApiConnectionActionInput(apiCallPath, apiCallHttpMethod, connectionId);
                callPayload.Body = ExpressionConverter.ConvertO(__workflow_body);
                return new ApiConnectionAction<WriteResult>(callPayload);
            });
        }

        [ConnectorOperation(Type = ConnectorType.ApiManagement, ConnectorName = "activeadapter")]
        public IBodyWorkflowAction<WriteResult, ApiConnectionActionConfiguration> SetUserAttribute(Expression<Func<SetUserAttributeBodyInput>> body)
        {
            var __workflow_body = WorkflowExpression.Compile(body, nameof(body), required: true);
            return new DeferredBodyAction<WriteResult, ApiConnectionActionConfiguration>(() =>
            {
                var apiCallPath = "/set-user-attribute";
                var apiCallHttpMethod = "post";
                var callPayload = new ApiConnectionActionInput(apiCallPath, apiCallHttpMethod, connectionId);
                callPayload.Body = ExpressionConverter.ConvertO(__workflow_body);
                return new ApiConnectionAction<WriteResult>(callPayload);
            });
        }

        [ConnectorOperation(Type = ConnectorType.ApiManagement, ConnectorName = "activeadapter")]
        public IBodyWorkflowAction<WriteResult, ApiConnectionActionConfiguration> DeleteUser(Expression<Func<DeleteUserBodyInput>> body)
        {
            var __workflow_body = WorkflowExpression.Compile(body, nameof(body), required: true);
            return new DeferredBodyAction<WriteResult, ApiConnectionActionConfiguration>(() =>
            {
                var apiCallPath = "/delete-user";
                var apiCallHttpMethod = "post";
                var callPayload = new ApiConnectionActionInput(apiCallPath, apiCallHttpMethod, connectionId);
                callPayload.Body = ExpressionConverter.ConvertO(__workflow_body);
                return new ApiConnectionAction<WriteResult>(callPayload);
            });
        }

        [ConnectorOperation(Type = ConnectorType.ApiManagement, ConnectorName = "activeadapter")]
        public IBodyWorkflowAction<WriteResult, ApiConnectionActionConfiguration> MoveUser(Expression<Func<MoveUserBodyInput>> body)
        {
            var __workflow_body = WorkflowExpression.Compile(body, nameof(body), required: true);
            return new DeferredBodyAction<WriteResult, ApiConnectionActionConfiguration>(() =>
            {
                var apiCallPath = "/move-user";
                var apiCallHttpMethod = "post";
                var callPayload = new ApiConnectionActionInput(apiCallPath, apiCallHttpMethod, connectionId);
                callPayload.Body = ExpressionConverter.ConvertO(__workflow_body);
                return new ApiConnectionAction<WriteResult>(callPayload);
            });
        }

        [ConnectorOperation(Type = ConnectorType.ApiManagement, ConnectorName = "activeadapter")]
        public IBodyWorkflowAction<WriteResult, ApiConnectionActionConfiguration> AddGroupMember(Expression<Func<AddGroupMemberBodyInput>> body)
        {
            var __workflow_body = WorkflowExpression.Compile(body, nameof(body), required: true);
            return new DeferredBodyAction<WriteResult, ApiConnectionActionConfiguration>(() =>
            {
                var apiCallPath = "/add-group-member";
                var apiCallHttpMethod = "post";
                var callPayload = new ApiConnectionActionInput(apiCallPath, apiCallHttpMethod, connectionId);
                callPayload.Body = ExpressionConverter.ConvertO(__workflow_body);
                return new ApiConnectionAction<WriteResult>(callPayload);
            });
        }

        [ConnectorOperation(Type = ConnectorType.ApiManagement, ConnectorName = "activeadapter")]
        public IBodyWorkflowAction<WriteResult, ApiConnectionActionConfiguration> RemoveGroupMember(Expression<Func<AddGroupMemberBodyInput>> body)
        {
            var __workflow_body = WorkflowExpression.Compile(body, nameof(body), required: true);
            return new DeferredBodyAction<WriteResult, ApiConnectionActionConfiguration>(() =>
            {
                var apiCallPath = "/remove-group-member";
                var apiCallHttpMethod = "post";
                var callPayload = new ApiConnectionActionInput(apiCallPath, apiCallHttpMethod, connectionId);
                callPayload.Body = ExpressionConverter.ConvertO(__workflow_body);
                return new ApiConnectionAction<WriteResult>(callPayload);
            });
        }

        [ConnectorOperation(Type = ConnectorType.ApiManagement, ConnectorName = "activeadapter")]
        public IBodyWorkflowAction<WriteResult, ApiConnectionActionConfiguration> CreateGroup(Expression<Func<CreateGroupBodyInput>> body)
        {
            var __workflow_body = WorkflowExpression.Compile(body, nameof(body), required: true);
            return new DeferredBodyAction<WriteResult, ApiConnectionActionConfiguration>(() =>
            {
                var apiCallPath = "/create-group";
                var apiCallHttpMethod = "post";
                var callPayload = new ApiConnectionActionInput(apiCallPath, apiCallHttpMethod, connectionId);
                callPayload.Body = ExpressionConverter.ConvertO(__workflow_body);
                return new ApiConnectionAction<WriteResult>(callPayload);
            });
        }

        [ConnectorOperation(Type = ConnectorType.ApiManagement, ConnectorName = "activeadapter")]
        public IBodyWorkflowAction<WriteResult, ApiConnectionActionConfiguration> UpdateGroup(Expression<Func<UpdateGroupBodyInput>> body)
        {
            var __workflow_body = WorkflowExpression.Compile(body, nameof(body), required: true);
            return new DeferredBodyAction<WriteResult, ApiConnectionActionConfiguration>(() =>
            {
                var apiCallPath = "/update-group";
                var apiCallHttpMethod = "post";
                var callPayload = new ApiConnectionActionInput(apiCallPath, apiCallHttpMethod, connectionId);
                callPayload.Body = ExpressionConverter.ConvertO(__workflow_body);
                return new ApiConnectionAction<WriteResult>(callPayload);
            });
        }

        [ConnectorOperation(Type = ConnectorType.ApiManagement, ConnectorName = "activeadapter")]
        public IBodyWorkflowAction<GroupObject, ApiConnectionActionConfiguration> GetGroup(Expression<Func<string>> group, Expression<Func<bool>> includeMembers = null)
        {
            var __workflow_group = WorkflowExpression.Compile(group, nameof(group), required: true);
            var __workflow_includeMembers = WorkflowExpression.Compile(includeMembers, nameof(includeMembers), required: false);
            return new DeferredBodyAction<GroupObject, ApiConnectionActionConfiguration>(() =>
            {
                var apiCallPath = "/get-group";
                var apiCallHttpMethod = "get";
                var callPayload = new ApiConnectionActionInput(apiCallPath, apiCallHttpMethod, connectionId);
                callPayload.Queries["group"] = ExpressionConverter.Convert(__workflow_group);
                callPayload.Queries["includeMembers"] = Convert.ToString(false);
                if (__workflow_includeMembers != null)
                    callPayload.Queries["includeMembers"] = ExpressionConverter.Convert(__workflow_includeMembers);
                return new ApiConnectionAction<GroupObject>(callPayload);
            });
        }

        [ConnectorOperation(Type = ConnectorType.ApiManagement, ConnectorName = "activeadapter")]
        public IBodyWorkflowAction<FindGroupsResult, ApiConnectionActionConfiguration> FindGroups(Expression<Func<FindContactsBodyInput>> body)
        {
            var __workflow_body = WorkflowExpression.Compile(body, nameof(body), required: true);
            return new DeferredBodyAction<FindGroupsResult, ApiConnectionActionConfiguration>(() =>
            {
                var apiCallPath = "/find-groups";
                var apiCallHttpMethod = "post";
                var callPayload = new ApiConnectionActionInput(apiCallPath, apiCallHttpMethod, connectionId);
                callPayload.Body = ExpressionConverter.ConvertO(__workflow_body);
                return new ApiConnectionAction<FindGroupsResult>(callPayload);
            });
        }

        [ConnectorOperation(Type = ConnectorType.ApiManagement, ConnectorName = "activeadapter")]
        public IBodyWorkflowAction<WriteResult, ApiConnectionActionConfiguration> DeleteGroup(Expression<Func<DeleteGroupBodyInput>> body)
        {
            var __workflow_body = WorkflowExpression.Compile(body, nameof(body), required: true);
            return new DeferredBodyAction<WriteResult, ApiConnectionActionConfiguration>(() =>
            {
                var apiCallPath = "/delete-group";
                var apiCallHttpMethod = "post";
                var callPayload = new ApiConnectionActionInput(apiCallPath, apiCallHttpMethod, connectionId);
                callPayload.Body = ExpressionConverter.ConvertO(__workflow_body);
                return new ApiConnectionAction<WriteResult>(callPayload);
            });
        }

        [ConnectorOperation(Type = ConnectorType.ApiManagement, ConnectorName = "activeadapter")]
        public IBodyWorkflowAction<WriteResult, ApiConnectionActionConfiguration> CreateContact(Expression<Func<CreateContactBodyInput>> body)
        {
            var __workflow_body = WorkflowExpression.Compile(body, nameof(body), required: true);
            return new DeferredBodyAction<WriteResult, ApiConnectionActionConfiguration>(() =>
            {
                var apiCallPath = "/create-contact";
                var apiCallHttpMethod = "post";
                var callPayload = new ApiConnectionActionInput(apiCallPath, apiCallHttpMethod, connectionId);
                callPayload.Body = ExpressionConverter.ConvertO(__workflow_body);
                return new ApiConnectionAction<WriteResult>(callPayload);
            });
        }

        [ConnectorOperation(Type = ConnectorType.ApiManagement, ConnectorName = "activeadapter")]
        public IBodyWorkflowAction<WriteResult, ApiConnectionActionConfiguration> UpdateContact(Expression<Func<UpdateContactBodyInput>> body)
        {
            var __workflow_body = WorkflowExpression.Compile(body, nameof(body), required: true);
            return new DeferredBodyAction<WriteResult, ApiConnectionActionConfiguration>(() =>
            {
                var apiCallPath = "/update-contact";
                var apiCallHttpMethod = "post";
                var callPayload = new ApiConnectionActionInput(apiCallPath, apiCallHttpMethod, connectionId);
                callPayload.Body = ExpressionConverter.ConvertO(__workflow_body);
                return new ApiConnectionAction<WriteResult>(callPayload);
            });
        }

        [ConnectorOperation(Type = ConnectorType.ApiManagement, ConnectorName = "activeadapter")]
        public IBodyWorkflowAction<ContactObject, ApiConnectionActionConfiguration> GetContact(Expression<Func<string>> identity, Expression<Func<string>> attributes = null)
        {
            var __workflow_identity = WorkflowExpression.Compile(identity, nameof(identity), required: true);
            var __workflow_attributes = WorkflowExpression.Compile(attributes, nameof(attributes), required: false);
            return new DeferredBodyAction<ContactObject, ApiConnectionActionConfiguration>(() =>
            {
                var apiCallPath = "/get-contact";
                var apiCallHttpMethod = "get";
                var callPayload = new ApiConnectionActionInput(apiCallPath, apiCallHttpMethod, connectionId);
                callPayload.Queries["identity"] = ExpressionConverter.Convert(__workflow_identity);
                if (__workflow_attributes != null)
                    callPayload.Queries["attributes"] = ExpressionConverter.Convert(__workflow_attributes);
                return new ApiConnectionAction<ContactObject>(callPayload);
            });
        }

        [ConnectorOperation(Type = ConnectorType.ApiManagement, ConnectorName = "activeadapter")]
        public IBodyWorkflowAction<FindContactsResult, ApiConnectionActionConfiguration> FindContacts(Expression<Func<FindContactsBodyInput>> body)
        {
            var __workflow_body = WorkflowExpression.Compile(body, nameof(body), required: true);
            return new DeferredBodyAction<FindContactsResult, ApiConnectionActionConfiguration>(() =>
            {
                var apiCallPath = "/find-contacts";
                var apiCallHttpMethod = "post";
                var callPayload = new ApiConnectionActionInput(apiCallPath, apiCallHttpMethod, connectionId);
                callPayload.Body = ExpressionConverter.ConvertO(__workflow_body);
                return new ApiConnectionAction<FindContactsResult>(callPayload);
            });
        }

        [ConnectorOperation(Type = ConnectorType.ApiManagement, ConnectorName = "activeadapter")]
        public IBodyWorkflowAction<WriteResult, ApiConnectionActionConfiguration> DeleteContact(Expression<Func<DeleteContactBodyInput>> body)
        {
            var __workflow_body = WorkflowExpression.Compile(body, nameof(body), required: true);
            return new DeferredBodyAction<WriteResult, ApiConnectionActionConfiguration>(() =>
            {
                var apiCallPath = "/delete-contact";
                var apiCallHttpMethod = "post";
                var callPayload = new ApiConnectionActionInput(apiCallPath, apiCallHttpMethod, connectionId);
                callPayload.Body = ExpressionConverter.ConvertO(__workflow_body);
                return new ApiConnectionAction<WriteResult>(callPayload);
            });
        }

        [ConnectorOperation(Type = ConnectorType.ApiManagement, ConnectorName = "activeadapter")]
        public IBodyWorkflowAction<WriteResult, ApiConnectionActionConfiguration> MoveObject(Expression<Func<MoveObjectBodyInput>> body)
        {
            var __workflow_body = WorkflowExpression.Compile(body, nameof(body), required: true);
            return new DeferredBodyAction<WriteResult, ApiConnectionActionConfiguration>(() =>
            {
                var apiCallPath = "/move-object";
                var apiCallHttpMethod = "post";
                var callPayload = new ApiConnectionActionInput(apiCallPath, apiCallHttpMethod, connectionId);
                callPayload.Body = ExpressionConverter.ConvertO(__workflow_body);
                return new ApiConnectionAction<WriteResult>(callPayload);
            });
        }

        [ConnectorOperation(Type = ConnectorType.ApiManagement, ConnectorName = "activeadapter")]
        public IBodyWorkflowAction<WriteResult, ApiConnectionActionConfiguration> RenameObject(Expression<Func<RenameObjectBodyInput>> body)
        {
            var __workflow_body = WorkflowExpression.Compile(body, nameof(body), required: true);
            return new DeferredBodyAction<WriteResult, ApiConnectionActionConfiguration>(() =>
            {
                var apiCallPath = "/rename-object";
                var apiCallHttpMethod = "post";
                var callPayload = new ApiConnectionActionInput(apiCallPath, apiCallHttpMethod, connectionId);
                callPayload.Body = ExpressionConverter.ConvertO(__workflow_body);
                return new ApiConnectionAction<WriteResult>(callPayload);
            });
        }

        [ConnectorOperation(Type = ConnectorType.ApiManagement, ConnectorName = "activeadapter")]
        public IBodyWorkflowAction<WriteResult, ApiConnectionActionConfiguration> DeleteObject(Expression<Func<DeleteObjectBodyInput>> body)
        {
            var __workflow_body = WorkflowExpression.Compile(body, nameof(body), required: true);
            return new DeferredBodyAction<WriteResult, ApiConnectionActionConfiguration>(() =>
            {
                var apiCallPath = "/delete-object";
                var apiCallHttpMethod = "post";
                var callPayload = new ApiConnectionActionInput(apiCallPath, apiCallHttpMethod, connectionId);
                callPayload.Body = ExpressionConverter.ConvertO(__workflow_body);
                return new ApiConnectionAction<WriteResult>(callPayload);
            });
        }

        [ConnectorOperation(Type = ConnectorType.ApiManagement, ConnectorName = "activeadapter")]
        public IBodyWorkflowAction<WriteResult, ApiConnectionActionConfiguration> CreateObject(Expression<Func<CreateObjectBodyInput>> body)
        {
            var __workflow_body = WorkflowExpression.Compile(body, nameof(body), required: true);
            return new DeferredBodyAction<WriteResult, ApiConnectionActionConfiguration>(() =>
            {
                var apiCallPath = "/create-object";
                var apiCallHttpMethod = "post";
                var callPayload = new ApiConnectionActionInput(apiCallPath, apiCallHttpMethod, connectionId);
                callPayload.Body = ExpressionConverter.ConvertO(__workflow_body);
                return new ApiConnectionAction<WriteResult>(callPayload);
            });
        }

        [ConnectorOperation(Type = ConnectorType.ApiManagement, ConnectorName = "activeadapter")]
        public IBodyWorkflowAction<WriteResult, ApiConnectionActionConfiguration> UpdateObject(Expression<Func<UpdateObjectBodyInput>> body)
        {
            var __workflow_body = WorkflowExpression.Compile(body, nameof(body), required: true);
            return new DeferredBodyAction<WriteResult, ApiConnectionActionConfiguration>(() =>
            {
                var apiCallPath = "/update-object";
                var apiCallHttpMethod = "post";
                var callPayload = new ApiConnectionActionInput(apiCallPath, apiCallHttpMethod, connectionId);
                callPayload.Body = ExpressionConverter.ConvertO(__workflow_body);
                return new ApiConnectionAction<WriteResult>(callPayload);
            });
        }

        [ConnectorOperation(Type = ConnectorType.ApiManagement, ConnectorName = "activeadapter")]
        public IBodyWorkflowAction<DirectoryObject, ApiConnectionActionConfiguration> GetObject(Expression<Func<string>> identity, Expression<Func<string>> attributes = null)
        {
            var __workflow_identity = WorkflowExpression.Compile(identity, nameof(identity), required: true);
            var __workflow_attributes = WorkflowExpression.Compile(attributes, nameof(attributes), required: false);
            return new DeferredBodyAction<DirectoryObject, ApiConnectionActionConfiguration>(() =>
            {
                var apiCallPath = "/get-object";
                var apiCallHttpMethod = "get";
                var callPayload = new ApiConnectionActionInput(apiCallPath, apiCallHttpMethod, connectionId);
                callPayload.Queries["identity"] = ExpressionConverter.Convert(__workflow_identity);
                if (__workflow_attributes != null)
                    callPayload.Queries["attributes"] = ExpressionConverter.Convert(__workflow_attributes);
                return new ApiConnectionAction<DirectoryObject>(callPayload);
            });
        }

        [ConnectorOperation(Type = ConnectorType.ApiManagement, ConnectorName = "activeadapter")]
        public IBodyWorkflowAction<FindObjectsResult, ApiConnectionActionConfiguration> FindObjects(Expression<Func<FindObjectsBodyInput>> body)
        {
            var __workflow_body = WorkflowExpression.Compile(body, nameof(body), required: true);
            return new DeferredBodyAction<FindObjectsResult, ApiConnectionActionConfiguration>(() =>
            {
                var apiCallPath = "/find-objects";
                var apiCallHttpMethod = "post";
                var callPayload = new ApiConnectionActionInput(apiCallPath, apiCallHttpMethod, connectionId);
                callPayload.Body = ExpressionConverter.ConvertO(__workflow_body);
                return new ApiConnectionAction<FindObjectsResult>(callPayload);
            });
        }

        [ConnectorOperation(Type = ConnectorType.ApiManagement, ConnectorName = "activeadapter")]
        public IBodyWorkflowAction<TriggerStatusResult, ApiConnectionActionConfiguration> GetTriggerStatus()
        {
            return new DeferredBodyAction<TriggerStatusResult, ApiConnectionActionConfiguration>(() =>
            {
                var apiCallPath = "/get-trigger-status";
                var apiCallHttpMethod = "get";
                var callPayload = new ApiConnectionActionInput(apiCallPath, apiCallHttpMethod, connectionId);
                return new ApiConnectionAction<TriggerStatusResult>(callPayload);
            });
        }
    }

    public class ActiveadapterTriggers([ConnectionName] string connectionId)
    {
        [ConnectorOperation(Type = ConnectorType.ApiManagement, ConnectorName = "activeadapter")]
        public IBodyWorkflowTrigger<TriggerSubscription, ApiConnectionPollingTriggerConfiguration> WhenObjectAdded(Expression<Func<WhenObjectAddedBodyInput>> body)
        {
            var __workflow_body = WorkflowExpression.Compile(body, nameof(body), required: true);
            return new DeferredBodyTrigger<TriggerSubscription, ApiConnectionPollingTriggerConfiguration>(() =>
            {
                var apiCallPath = "/triggers/object-added/subscriptions";
                var apiCallHttpMethod = "post";
                var callPayload = new ApiConnectionActionInput(apiCallPath, apiCallHttpMethod, connectionId);
                callPayload.Body = ExpressionConverter.ConvertO(__workflow_body);
                return new ApiConnectionPollingTrigger<TriggerSubscription>(callPayload);
            });
        }

        [ConnectorOperation(Type = ConnectorType.ApiManagement, ConnectorName = "activeadapter")]
        public IBodyWorkflowTrigger<TriggerSubscription, ApiConnectionPollingTriggerConfiguration> WhenObjectChanged(Expression<Func<WhenObjectChangedBodyInput>> body)
        {
            var __workflow_body = WorkflowExpression.Compile(body, nameof(body), required: true);
            return new DeferredBodyTrigger<TriggerSubscription, ApiConnectionPollingTriggerConfiguration>(() =>
            {
                var apiCallPath = "/triggers/object-changed/subscriptions";
                var apiCallHttpMethod = "post";
                var callPayload = new ApiConnectionActionInput(apiCallPath, apiCallHttpMethod, connectionId);
                callPayload.Body = ExpressionConverter.ConvertO(__workflow_body);
                return new ApiConnectionPollingTrigger<TriggerSubscription>(callPayload);
            });
        }

        [ConnectorOperation(Type = ConnectorType.ApiManagement, ConnectorName = "activeadapter")]
        public IBodyWorkflowTrigger<TriggerSubscription, ApiConnectionPollingTriggerConfiguration> WhenObjectRemoved(Expression<Func<WhenObjectRemovedBodyInput>> body)
        {
            var __workflow_body = WorkflowExpression.Compile(body, nameof(body), required: true);
            return new DeferredBodyTrigger<TriggerSubscription, ApiConnectionPollingTriggerConfiguration>(() =>
            {
                var apiCallPath = "/triggers/object-removed/subscriptions";
                var apiCallHttpMethod = "post";
                var callPayload = new ApiConnectionActionInput(apiCallPath, apiCallHttpMethod, connectionId);
                callPayload.Body = ExpressionConverter.ConvertO(__workflow_body);
                return new ApiConnectionPollingTrigger<TriggerSubscription>(callPayload);
            });
        }

        [ConnectorOperation(Type = ConnectorType.ApiManagement, ConnectorName = "activeadapter")]
        public IBodyWorkflowTrigger<TriggerSubscription, ApiConnectionPollingTriggerConfiguration> WhenUserCreated(Expression<Func<WhenUserCreatedBodyInput>> body)
        {
            var __workflow_body = WorkflowExpression.Compile(body, nameof(body), required: true);
            return new DeferredBodyTrigger<TriggerSubscription, ApiConnectionPollingTriggerConfiguration>(() =>
            {
                var apiCallPath = "/triggers/user-created/subscriptions";
                var apiCallHttpMethod = "post";
                var callPayload = new ApiConnectionActionInput(apiCallPath, apiCallHttpMethod, connectionId);
                callPayload.Body = ExpressionConverter.ConvertO(__workflow_body);
                return new ApiConnectionPollingTrigger<TriggerSubscription>(callPayload);
            });
        }

        [ConnectorOperation(Type = ConnectorType.ApiManagement, ConnectorName = "activeadapter")]
        public IBodyWorkflowTrigger<TriggerSubscription, ApiConnectionPollingTriggerConfiguration> WhenUserEnabledOrDisabled(Expression<Func<WhenUserCreatedBodyInput>> body)
        {
            var __workflow_body = WorkflowExpression.Compile(body, nameof(body), required: true);
            return new DeferredBodyTrigger<TriggerSubscription, ApiConnectionPollingTriggerConfiguration>(() =>
            {
                var apiCallPath = "/triggers/user-enabled-disabled/subscriptions";
                var apiCallHttpMethod = "post";
                var callPayload = new ApiConnectionActionInput(apiCallPath, apiCallHttpMethod, connectionId);
                callPayload.Body = ExpressionConverter.ConvertO(__workflow_body);
                return new ApiConnectionPollingTrigger<TriggerSubscription>(callPayload);
            });
        }

        [ConnectorOperation(Type = ConnectorType.ApiManagement, ConnectorName = "activeadapter")]
        public IBodyWorkflowTrigger<TriggerSubscription, ApiConnectionPollingTriggerConfiguration> WhenUserJobDetailsChange(Expression<Func<WhenUserCreatedBodyInput>> body)
        {
            var __workflow_body = WorkflowExpression.Compile(body, nameof(body), required: true);
            return new DeferredBodyTrigger<TriggerSubscription, ApiConnectionPollingTriggerConfiguration>(() =>
            {
                var apiCallPath = "/triggers/user-job-details-changed/subscriptions";
                var apiCallHttpMethod = "post";
                var callPayload = new ApiConnectionActionInput(apiCallPath, apiCallHttpMethod, connectionId);
                callPayload.Body = ExpressionConverter.ConvertO(__workflow_body);
                return new ApiConnectionPollingTrigger<TriggerSubscription>(callPayload);
            });
        }

        [ConnectorOperation(Type = ConnectorType.ApiManagement, ConnectorName = "activeadapter")]
        public IBodyWorkflowTrigger<TriggerSubscription, ApiConnectionPollingTriggerConfiguration> WhenGroupMembershipChanges(Expression<Func<WhenGroupMembershipChangesBodyInput>> body)
        {
            var __workflow_body = WorkflowExpression.Compile(body, nameof(body), required: true);
            return new DeferredBodyTrigger<TriggerSubscription, ApiConnectionPollingTriggerConfiguration>(() =>
            {
                var apiCallPath = "/triggers/group-membership-changed/subscriptions";
                var apiCallHttpMethod = "post";
                var callPayload = new ApiConnectionActionInput(apiCallPath, apiCallHttpMethod, connectionId);
                callPayload.Body = ExpressionConverter.ConvertO(__workflow_body);
                return new ApiConnectionPollingTrigger<TriggerSubscription>(callPayload);
            });
        }

        [ConnectorOperation(Type = ConnectorType.ApiManagement, ConnectorName = "activeadapter")]
        public IBodyWorkflowTrigger<TriggerSubscription, ApiConnectionPollingTriggerConfiguration> WhenUserManagerChanges(Expression<Func<WhenUserCreatedBodyInput>> body)
        {
            var __workflow_body = WorkflowExpression.Compile(body, nameof(body), required: true);
            return new DeferredBodyTrigger<TriggerSubscription, ApiConnectionPollingTriggerConfiguration>(() =>
            {
                var apiCallPath = "/triggers/user-manager-changed/subscriptions";
                var apiCallHttpMethod = "post";
                var callPayload = new ApiConnectionActionInput(apiCallPath, apiCallHttpMethod, connectionId);
                callPayload.Body = ExpressionConverter.ConvertO(__workflow_body);
                return new ApiConnectionPollingTrigger<TriggerSubscription>(callPayload);
            });
        }

        [ConnectorOperation(Type = ConnectorType.ApiManagement, ConnectorName = "activeadapter")]
        public IBodyWorkflowTrigger<TriggerSubscription, ApiConnectionPollingTriggerConfiguration> WhenUserLockoutChanges(Expression<Func<WhenUserCreatedBodyInput>> body)
        {
            var __workflow_body = WorkflowExpression.Compile(body, nameof(body), required: true);
            return new DeferredBodyTrigger<TriggerSubscription, ApiConnectionPollingTriggerConfiguration>(() =>
            {
                var apiCallPath = "/triggers/user-lockout-changed/subscriptions";
                var apiCallHttpMethod = "post";
                var callPayload = new ApiConnectionActionInput(apiCallPath, apiCallHttpMethod, connectionId);
                callPayload.Body = ExpressionConverter.ConvertO(__workflow_body);
                return new ApiConnectionPollingTrigger<TriggerSubscription>(callPayload);
            });
        }

        [ConnectorOperation(Type = ConnectorType.ApiManagement, ConnectorName = "activeadapter")]
        public IBodyWorkflowTrigger<TriggerSubscription, ApiConnectionPollingTriggerConfiguration> WhenUserMovedOrRenamed(Expression<Func<WhenUserCreatedBodyInput>> body)
        {
            var __workflow_body = WorkflowExpression.Compile(body, nameof(body), required: true);
            return new DeferredBodyTrigger<TriggerSubscription, ApiConnectionPollingTriggerConfiguration>(() =>
            {
                var apiCallPath = "/triggers/user-moved-renamed/subscriptions";
                var apiCallHttpMethod = "post";
                var callPayload = new ApiConnectionActionInput(apiCallPath, apiCallHttpMethod, connectionId);
                callPayload.Body = ExpressionConverter.ConvertO(__workflow_body);
                return new ApiConnectionPollingTrigger<TriggerSubscription>(callPayload);
            });
        }

        [ConnectorOperation(Type = ConnectorType.ApiManagement, ConnectorName = "activeadapter")]
        public IBodyWorkflowTrigger<TriggerSubscription, ApiConnectionPollingTriggerConfiguration> WhenUserRemoved(Expression<Func<WhenUserCreatedBodyInput>> body)
        {
            var __workflow_body = WorkflowExpression.Compile(body, nameof(body), required: true);
            return new DeferredBodyTrigger<TriggerSubscription, ApiConnectionPollingTriggerConfiguration>(() =>
            {
                var apiCallPath = "/triggers/user-removed/subscriptions";
                var apiCallHttpMethod = "post";
                var callPayload = new ApiConnectionActionInput(apiCallPath, apiCallHttpMethod, connectionId);
                callPayload.Body = ExpressionConverter.ConvertO(__workflow_body);
                return new ApiConnectionPollingTrigger<TriggerSubscription>(callPayload);
            });
        }

        [ConnectorOperation(Type = ConnectorType.ApiManagement, ConnectorName = "activeadapter")]
        public IBodyWorkflowTrigger<TriggerSubscription, ApiConnectionPollingTriggerConfiguration> WhenUserPasswordChanged(Expression<Func<WhenUserCreatedBodyInput>> body)
        {
            var __workflow_body = WorkflowExpression.Compile(body, nameof(body), required: true);
            return new DeferredBodyTrigger<TriggerSubscription, ApiConnectionPollingTriggerConfiguration>(() =>
            {
                var apiCallPath = "/triggers/user-password-changed/subscriptions";
                var apiCallHttpMethod = "post";
                var callPayload = new ApiConnectionActionInput(apiCallPath, apiCallHttpMethod, connectionId);
                callPayload.Body = ExpressionConverter.ConvertO(__workflow_body);
                return new ApiConnectionPollingTrigger<TriggerSubscription>(callPayload);
            });
        }

        [ConnectorOperation(Type = ConnectorType.ApiManagement, ConnectorName = "activeadapter")]
        public IBodyWorkflowTrigger<TriggerSubscription, ApiConnectionPollingTriggerConfiguration> WhenUserEmailOrUpnChanges(Expression<Func<WhenUserCreatedBodyInput>> body)
        {
            var __workflow_body = WorkflowExpression.Compile(body, nameof(body), required: true);
            return new DeferredBodyTrigger<TriggerSubscription, ApiConnectionPollingTriggerConfiguration>(() =>
            {
                var apiCallPath = "/triggers/user-email-upn-changed/subscriptions";
                var apiCallHttpMethod = "post";
                var callPayload = new ApiConnectionActionInput(apiCallPath, apiCallHttpMethod, connectionId);
                callPayload.Body = ExpressionConverter.ConvertO(__workflow_body);
                return new ApiConnectionPollingTrigger<TriggerSubscription>(callPayload);
            });
        }
    }

    public class WriteResult
    {
        [JsonProperty("success")]
        public bool Success { get; set; }

        [JsonProperty("message")]
        public string Message { get; set; }

        [JsonProperty("dn")]
        public string DistinguishedName { get; set; }

        [JsonProperty("objectGUID")]
        public string ObjectGuidObjectGuid { get; set; }
    }

    public class CreateUserBodyInput
    {
        public CreateUserBodyInput(string createInContainer, string name)
        {
            this.CreateInContainer = createInContainer;
            this.Name = name;
        }

        [JsonProperty("parentOu", DefaultValueHandling = DefaultValueHandling.Include)]
        public string CreateInContainer { get; set; }

        [JsonProperty("name", DefaultValueHandling = DefaultValueHandling.Include)]
        public string Name { get; set; }

        [JsonProperty("sAMAccountName")]
        public string LogonNameSamAccountName { get; set; }

        [JsonProperty("password")]
        public string Password { get; set; }

        [JsonProperty("enabled", DefaultValueHandling = DefaultValueHandling.Include)]
        public bool? Enabled { get; set; } = true;

        [JsonProperty("givenName")]
        public string FirstNameGivenName { get; set; }

        [JsonProperty("sn")]
        public string LastNameSn { get; set; }

        [JsonProperty("displayName")]
        public string DisplayNameDisplayName { get; set; }

        [JsonProperty("mail")]
        public string EmailMail { get; set; }

        [JsonProperty("department")]
        public string Department { get; set; }

        [JsonProperty("title")]
        public string JobTitleTitle { get; set; }

        [JsonProperty("userPrincipalName")]
        public string UserPrincipalNameUserPrincipalName { get; set; }

        [JsonProperty("initials")]
        public string Initials { get; set; }

        [JsonProperty("company")]
        public string Company { get; set; }

        [JsonProperty("physicalDeliveryOfficeName")]
        public string OfficePhysicalDeliveryOfficeName { get; set; }

        [JsonProperty("telephoneNumber")]
        public string OfficePhoneTelephoneNumber { get; set; }

        [JsonProperty("mobile")]
        public string MobilePhoneMobile { get; set; }

        [JsonProperty("manager")]
        public string Manager { get; set; }

        [JsonProperty("employeeID")]
        public string EmployeeIdEmployeeId { get; set; }

        [JsonProperty("employeeNumber")]
        public string EmployeeNumberEmployeeNumber { get; set; }

        [JsonProperty("description")]
        public string Description { get; set; }

        [JsonProperty("streetAddress")]
        public string StreetAddressStreetAddress { get; set; }

        [JsonProperty("l")]
        public string CityL { get; set; }

        [JsonProperty("st")]
        public string StateOrProvinceSt { get; set; }

        [JsonProperty("postalCode")]
        public string PostalCodePostalCode { get; set; }

        [JsonProperty("c")]
        public string CountryCodeC { get; set; }

        [JsonProperty("homeDirectory")]
        public string HomeFolderHomeDirectory { get; set; }

        [JsonProperty("homeDrive")]
        public string HomeDriveHomeDrive { get; set; }

        [JsonProperty("scriptPath")]
        public string LogonScriptScriptPath { get; set; }

        [JsonProperty("accountExpires")]
        public string AccountExpiresAccountExpires { get; set; }

        [JsonProperty("extensionAttribute1")]
        public string ExtensionAttribute1ExtensionAttribute1 { get; set; }

        [JsonProperty("extensionAttribute2")]
        public string ExtensionAttribute2ExtensionAttribute2 { get; set; }

        [JsonProperty("extensionAttribute3")]
        public string ExtensionAttribute3ExtensionAttribute3 { get; set; }

        [JsonProperty("extensionAttribute4")]
        public string ExtensionAttribute4ExtensionAttribute4 { get; set; }

        [JsonProperty("extensionAttribute5")]
        public string ExtensionAttribute5ExtensionAttribute5 { get; set; }

        [JsonProperty("extensionAttribute6")]
        public string ExtensionAttribute6ExtensionAttribute6 { get; set; }

        [JsonProperty("extensionAttribute7")]
        public string ExtensionAttribute7ExtensionAttribute7 { get; set; }

        [JsonProperty("extensionAttribute8")]
        public string ExtensionAttribute8ExtensionAttribute8 { get; set; }

        [JsonProperty("extensionAttribute9")]
        public string ExtensionAttribute9ExtensionAttribute9 { get; set; }

        [JsonProperty("extensionAttribute10")]
        public string ExtensionAttribute10ExtensionAttribute10 { get; set; }

        [JsonProperty("extensionAttribute11")]
        public string ExtensionAttribute11ExtensionAttribute11 { get; set; }

        [JsonProperty("extensionAttribute12")]
        public string ExtensionAttribute12ExtensionAttribute12 { get; set; }

        [JsonProperty("extensionAttribute13")]
        public string ExtensionAttribute13ExtensionAttribute13 { get; set; }

        [JsonProperty("extensionAttribute14")]
        public string ExtensionAttribute14ExtensionAttribute14 { get; set; }

        [JsonProperty("extensionAttribute15")]
        public string ExtensionAttribute15ExtensionAttribute15 { get; set; }

        [JsonProperty("additionalAttributes")]
        public AdditionalAttribute[] AdditionalAttributes { get; set; }
    }

    public class AdditionalAttribute
    {
        public AdditionalAttribute(string attributeName)
        {
            this.AttributeName = attributeName;
        }

        [JsonProperty("name", DefaultValueHandling = DefaultValueHandling.Include)]
        public string AttributeName { get; set; }

        [JsonProperty("value")]
        public string Value { get; set; }

        [JsonProperty("action")]
        public string Action { get; set; }

        [JsonProperty("dataType")]
        public string DataType { get; set; }
    }

    public class UpdateUserBodyInput
    {
        public UpdateUserBodyInput(string userIdentity)
        {
            this.UserIdentity = userIdentity;
        }

        [JsonProperty("identity", DefaultValueHandling = DefaultValueHandling.Include)]
        public string UserIdentity { get; set; }

        [JsonProperty("sAMAccountName")]
        public string LogonNameSamAccountName { get; set; }

        [JsonProperty("givenName")]
        public string FirstNameGivenName { get; set; }

        [JsonProperty("sn")]
        public string LastNameSn { get; set; }

        [JsonProperty("displayName")]
        public string DisplayNameDisplayName { get; set; }

        [JsonProperty("mail")]
        public string EmailMail { get; set; }

        [JsonProperty("department")]
        public string Department { get; set; }

        [JsonProperty("title")]
        public string JobTitleTitle { get; set; }

        [JsonProperty("userPrincipalName")]
        public string UserPrincipalNameUserPrincipalName { get; set; }

        [JsonProperty("initials")]
        public string Initials { get; set; }

        [JsonProperty("company")]
        public string Company { get; set; }

        [JsonProperty("physicalDeliveryOfficeName")]
        public string OfficePhysicalDeliveryOfficeName { get; set; }

        [JsonProperty("telephoneNumber")]
        public string OfficePhoneTelephoneNumber { get; set; }

        [JsonProperty("mobile")]
        public string MobilePhoneMobile { get; set; }

        [JsonProperty("manager")]
        public string Manager { get; set; }

        [JsonProperty("employeeID")]
        public string EmployeeIdEmployeeId { get; set; }

        [JsonProperty("employeeNumber")]
        public string EmployeeNumberEmployeeNumber { get; set; }

        [JsonProperty("description")]
        public string Description { get; set; }

        [JsonProperty("streetAddress")]
        public string StreetAddressStreetAddress { get; set; }

        [JsonProperty("l")]
        public string CityL { get; set; }

        [JsonProperty("st")]
        public string StateOrProvinceSt { get; set; }

        [JsonProperty("postalCode")]
        public string PostalCodePostalCode { get; set; }

        [JsonProperty("c")]
        public string CountryCodeC { get; set; }

        [JsonProperty("homeDirectory")]
        public string HomeFolderHomeDirectory { get; set; }

        [JsonProperty("homeDrive")]
        public string HomeDriveHomeDrive { get; set; }

        [JsonProperty("scriptPath")]
        public string LogonScriptScriptPath { get; set; }

        [JsonProperty("accountExpires")]
        public string AccountExpiresAccountExpires { get; set; }

        [JsonProperty("extensionAttribute1")]
        public string ExtensionAttribute1ExtensionAttribute1 { get; set; }

        [JsonProperty("extensionAttribute2")]
        public string ExtensionAttribute2ExtensionAttribute2 { get; set; }

        [JsonProperty("extensionAttribute3")]
        public string ExtensionAttribute3ExtensionAttribute3 { get; set; }

        [JsonProperty("extensionAttribute4")]
        public string ExtensionAttribute4ExtensionAttribute4 { get; set; }

        [JsonProperty("extensionAttribute5")]
        public string ExtensionAttribute5ExtensionAttribute5 { get; set; }

        [JsonProperty("extensionAttribute6")]
        public string ExtensionAttribute6ExtensionAttribute6 { get; set; }

        [JsonProperty("extensionAttribute7")]
        public string ExtensionAttribute7ExtensionAttribute7 { get; set; }

        [JsonProperty("extensionAttribute8")]
        public string ExtensionAttribute8ExtensionAttribute8 { get; set; }

        [JsonProperty("extensionAttribute9")]
        public string ExtensionAttribute9ExtensionAttribute9 { get; set; }

        [JsonProperty("extensionAttribute10")]
        public string ExtensionAttribute10ExtensionAttribute10 { get; set; }

        [JsonProperty("extensionAttribute11")]
        public string ExtensionAttribute11ExtensionAttribute11 { get; set; }

        [JsonProperty("extensionAttribute12")]
        public string ExtensionAttribute12ExtensionAttribute12 { get; set; }

        [JsonProperty("extensionAttribute13")]
        public string ExtensionAttribute13ExtensionAttribute13 { get; set; }

        [JsonProperty("extensionAttribute14")]
        public string ExtensionAttribute14ExtensionAttribute14 { get; set; }

        [JsonProperty("extensionAttribute15")]
        public string ExtensionAttribute15ExtensionAttribute15 { get; set; }

        [JsonProperty("additionalAttributes")]
        public AdditionalAttribute[] AdditionalAttributes { get; set; }
    }

    public class UserObject
    {
        [JsonProperty("dn")]
        public string DistinguishedName { get; set; }

        [JsonProperty("objectGUID")]
        public string ObjectGuidObjectGuid { get; set; }

        [JsonProperty("name")]
        public string Name { get; set; }

        [JsonProperty("sAMAccountName")]
        public string LogonNameSamAccountName { get; set; }

        [JsonProperty("userPrincipalName")]
        public string UserPrincipalNameUserPrincipalName { get; set; }

        [JsonProperty("displayName")]
        public string DisplayNameDisplayName { get; set; }

        [JsonProperty("givenName")]
        public string FirstNameGivenName { get; set; }

        [JsonProperty("sn")]
        public string LastNameSn { get; set; }

        [JsonProperty("mail")]
        public string EmailMail { get; set; }

        [JsonProperty("department")]
        public string Department { get; set; }

        [JsonProperty("title")]
        public string JobTitleTitle { get; set; }

        [JsonProperty("company")]
        public string Company { get; set; }

        [JsonProperty("telephoneNumber")]
        public string OfficePhoneTelephoneNumber { get; set; }

        [JsonProperty("mobile")]
        public string MobilePhoneMobile { get; set; }

        [JsonProperty("physicalDeliveryOfficeName")]
        public string OfficePhysicalDeliveryOfficeName { get; set; }

        [JsonProperty("manager")]
        public string Manager { get; set; }

        [JsonProperty("employeeID")]
        public string EmployeeIdEmployeeId { get; set; }

        [JsonProperty("description")]
        public string Description { get; set; }

        [JsonProperty("enabled")]
        public bool Enabled { get; set; }

        [JsonProperty("memberOf")]
        public string[] MemberOfMemberOf { get; set; }

        [JsonProperty("attributes")]
        public JToken OtherAttributes { get; set; }
    }

    public class FindUsersResult
    {
        [JsonProperty("items")]
        public UserObject[] Items { get; set; }

        [JsonProperty("count")]
        public int Count { get; set; }

        [JsonProperty("hasMore")]
        public bool HasMore { get; set; }
    }

    public class FindContactsBodyInput
    {
        [JsonProperty("searchBase")]
        public string SearchInContainer { get; set; }

        [JsonProperty("filter")]
        public string Filter { get; set; }

        [JsonProperty("ldapFilter")]
        public string LdapFilter { get; set; }

        [JsonProperty("searchScope", DefaultValueHandling = DefaultValueHandling.Include)]
        public BodyInputSearchScopeType? SearchScope { get; set; } = global::Microsoft.Azure.Workflows.Sdk.Connectors.Activeadapter.BodyInputSearchScopeType.Subtree;

        [JsonProperty("maxResults", DefaultValueHandling = DefaultValueHandling.Include)]
        public int? MaximumResults { get; set; } = 1000;

        [JsonProperty("pageSize", DefaultValueHandling = DefaultValueHandling.Include)]
        public int? PageSize { get; set; } = 1000;

        [JsonProperty("attributes")]
        public string AttributesToReturn { get; set; }
    }

    [Newtonsoft.Json.JsonConverter(typeof(Newtonsoft.Json.Converters.StringEnumConverter))]
    public enum BodyInputSearchScopeType
    {
        OneLevel,
        Subtree
    }

    public class SetUserEnabledBodyInput
    {
        public SetUserEnabledBodyInput(string userIdentity)
        {
            this.UserIdentity = userIdentity;
        }

        [JsonProperty("identity", DefaultValueHandling = DefaultValueHandling.Include)]
        public string UserIdentity { get; set; }

        [JsonProperty("enabled", DefaultValueHandling = DefaultValueHandling.Include)]
        public bool Enabled { get; set; } = true;
    }

    public class ResetUserPasswordBodyInput
    {
        public ResetUserPasswordBodyInput(string userIdentity, string newPassword)
        {
            this.UserIdentity = userIdentity;
            this.NewPassword = newPassword;
        }

        [JsonProperty("identity", DefaultValueHandling = DefaultValueHandling.Include)]
        public string UserIdentity { get; set; }

        [JsonProperty("newPassword", DefaultValueHandling = DefaultValueHandling.Include)]
        public string NewPassword { get; set; }

        [JsonProperty("mustChangeAtNextLogon", DefaultValueHandling = DefaultValueHandling.Include)]
        public bool? MustChangeAtNextLogon { get; set; } = true;
    }

    public class DeleteUserBodyInput
    {
        public DeleteUserBodyInput(string userIdentity)
        {
            this.UserIdentity = userIdentity;
        }

        [JsonProperty("identity", DefaultValueHandling = DefaultValueHandling.Include)]
        public string UserIdentity { get; set; }
    }

    public class SetUserAttributeBodyInput
    {
        public SetUserAttributeBodyInput(string userIdentity, BodyInputAttributeType attribute)
        {
            this.UserIdentity = userIdentity;
            this.Attribute = attribute;
        }

        [JsonProperty("identity", DefaultValueHandling = DefaultValueHandling.Include)]
        public string UserIdentity { get; set; }

        [JsonProperty("attribute", DefaultValueHandling = DefaultValueHandling.Include)]
        public BodyInputAttributeType Attribute { get; set; }

        [JsonProperty("value")]
        public string Value { get; set; }

        [JsonProperty("operation", DefaultValueHandling = DefaultValueHandling.Include)]
        public BodyInputOperationType? Operation { get; set; } = global::Microsoft.Azure.Workflows.Sdk.Connectors.Activeadapter.BodyInputOperationType.Update;

        [JsonProperty("dataType", DefaultValueHandling = DefaultValueHandling.Include)]
        public BodyInputDataTypeType? DataType { get; set; } = global::Microsoft.Azure.Workflows.Sdk.Connectors.Activeadapter.BodyInputDataTypeType.Text;
    }

    [Newtonsoft.Json.JsonConverter(typeof(Newtonsoft.Json.Converters.StringEnumConverter))]
    public enum BodyInputAttributeType
    {
        [EnumMember(Value = "givenName")]
        GivenName,
        [EnumMember(Value = "sn")]
        Sn,
        [EnumMember(Value = "displayName")]
        DisplayName,
        [EnumMember(Value = "mail")]
        Mail,
        [EnumMember(Value = "department")]
        Department,
        [EnumMember(Value = "title")]
        Title,
        [EnumMember(Value = "company")]
        Company,
        [EnumMember(Value = "manager")]
        Manager,
        [EnumMember(Value = "telephoneNumber")]
        TelephoneNumber,
        [EnumMember(Value = "mobile")]
        Mobile,
        [EnumMember(Value = "physicalDeliveryOfficeName")]
        PhysicalDeliveryOfficeName,
        [EnumMember(Value = "streetAddress")]
        StreetAddress,
        [EnumMember(Value = "l")]
        L,
        [EnumMember(Value = "st")]
        St,
        [EnumMember(Value = "postalCode")]
        PostalCode,
        [EnumMember(Value = "c")]
        C,
        [EnumMember(Value = "description")]
        Description,
        [EnumMember(Value = "employeeID")]
        EmployeeId,
        [EnumMember(Value = "employeeNumber")]
        EmployeeNumber,
        [EnumMember(Value = "homeDirectory")]
        HomeDirectory,
        [EnumMember(Value = "homeDrive")]
        HomeDrive,
        [EnumMember(Value = "scriptPath")]
        ScriptPath,
        [EnumMember(Value = "userPrincipalName")]
        UserPrincipalName,
        [EnumMember(Value = "otherTelephone")]
        OtherTelephone,
        [EnumMember(Value = "info")]
        Info
    }

    [Newtonsoft.Json.JsonConverter(typeof(Newtonsoft.Json.Converters.StringEnumConverter))]
    public enum BodyInputOperationType
    {
        [EnumMember(Value = "update")]
        Update,
        [EnumMember(Value = "add")]
        Add,
        [EnumMember(Value = "clear")]
        Clear
    }

    [Newtonsoft.Json.JsonConverter(typeof(Newtonsoft.Json.Converters.StringEnumConverter))]
    public enum BodyInputDataTypeType
    {
        [EnumMember(Value = "text")]
        Text,
        [EnumMember(Value = "hex")]
        Hex,
        [EnumMember(Value = "base64")]
        Base64
    }

    public class MoveUserBodyInput
    {
        public MoveUserBodyInput(string userIdentity, string moveToContainer)
        {
            this.UserIdentity = userIdentity;
            this.MoveToContainer = moveToContainer;
        }

        [JsonProperty("identity", DefaultValueHandling = DefaultValueHandling.Include)]
        public string UserIdentity { get; set; }

        [JsonProperty("targetOu", DefaultValueHandling = DefaultValueHandling.Include)]
        public string MoveToContainer { get; set; }
    }

    public class AddGroupMemberBodyInput
    {
        public AddGroupMemberBodyInput(string group, string member)
        {
            this.Group = group;
            this.Member = member;
        }

        [JsonProperty("group", DefaultValueHandling = DefaultValueHandling.Include)]
        public string Group { get; set; }

        [JsonProperty("member", DefaultValueHandling = DefaultValueHandling.Include)]
        public string Member { get; set; }
    }

    public class CreateGroupBodyInput
    {
        public CreateGroupBodyInput(string createInContainer, string name)
        {
            this.CreateInContainer = createInContainer;
            this.Name = name;
        }

        [JsonProperty("parentOu", DefaultValueHandling = DefaultValueHandling.Include)]
        public string CreateInContainer { get; set; }

        [JsonProperty("name", DefaultValueHandling = DefaultValueHandling.Include)]
        public string Name { get; set; }

        [JsonProperty("sAMAccountName")]
        public string GroupNameSamAccountName { get; set; }

        [JsonProperty("scope", DefaultValueHandling = DefaultValueHandling.Include)]
        public BodyInputScopeType? Scope { get; set; } = global::Microsoft.Azure.Workflows.Sdk.Connectors.Activeadapter.BodyInputScopeType.Global;

        [JsonProperty("type", DefaultValueHandling = DefaultValueHandling.Include)]
        public BodyInputTypeType? Type { get; set; } = global::Microsoft.Azure.Workflows.Sdk.Connectors.Activeadapter.BodyInputTypeType.Security;

        [JsonProperty("description")]
        public string Description { get; set; }

        [JsonProperty("managedBy")]
        public string ManagedByManagedBy { get; set; }

        [JsonProperty("mail")]
        public string EmailMail { get; set; }

        [JsonProperty("displayName")]
        public string DisplayNameDisplayName { get; set; }

        [JsonProperty("info")]
        public string NotesInfo { get; set; }

        [JsonProperty("additionalAttributes")]
        public AdditionalAttribute[] AdditionalAttributes { get; set; }
    }

    [Newtonsoft.Json.JsonConverter(typeof(Newtonsoft.Json.Converters.StringEnumConverter))]
    public enum BodyInputScopeType
    {
        DomainLocal,
        Global,
        Universal
    }

    [Newtonsoft.Json.JsonConverter(typeof(Newtonsoft.Json.Converters.StringEnumConverter))]
    public enum BodyInputTypeType
    {
        Security,
        Distribution
    }

    public class UpdateGroupBodyInput
    {
        public UpdateGroupBodyInput(string group)
        {
            this.Group = group;
        }

        [JsonProperty("group", DefaultValueHandling = DefaultValueHandling.Include)]
        public string Group { get; set; }

        [JsonProperty("sAMAccountName")]
        public string GroupNameSamAccountName { get; set; }

        [JsonProperty("description")]
        public string Description { get; set; }

        [JsonProperty("managedBy")]
        public string ManagedByManagedBy { get; set; }

        [JsonProperty("mail")]
        public string EmailMail { get; set; }

        [JsonProperty("displayName")]
        public string DisplayNameDisplayName { get; set; }

        [JsonProperty("info")]
        public string NotesInfo { get; set; }

        [JsonProperty("additionalAttributes")]
        public AdditionalAttribute[] AdditionalAttributes { get; set; }
    }

    public class GroupObject
    {
        [JsonProperty("dn")]
        public string DistinguishedName { get; set; }

        [JsonProperty("objectGUID")]
        public string ObjectGuidObjectGuid { get; set; }

        [JsonProperty("name")]
        public string Name { get; set; }

        [JsonProperty("sAMAccountName")]
        public string LogonNameSamAccountName { get; set; }

        [JsonProperty("displayName")]
        public string DisplayNameDisplayName { get; set; }

        [JsonProperty("description")]
        public string Description { get; set; }

        [JsonProperty("mail")]
        public string EmailMail { get; set; }

        [JsonProperty("managedBy")]
        public string ManagedByManagedBy { get; set; }

        [JsonProperty("info")]
        public string NotesInfo { get; set; }

        [JsonProperty("groupScope")]
        public string ScopeGroupScope { get; set; }

        [JsonProperty("groupType")]
        public string TypeGroupType { get; set; }

        [JsonProperty("memberOf")]
        public string[] MemberOfMemberOf { get; set; }

        [JsonProperty("member")]
        public string[] MembersMember { get; set; }

        [JsonProperty("attributes")]
        public JToken OtherAttributes { get; set; }
    }

    public class FindGroupsResult
    {
        [JsonProperty("items")]
        public GroupObject[] Items { get; set; }

        [JsonProperty("count")]
        public int Count { get; set; }

        [JsonProperty("hasMore")]
        public bool HasMore { get; set; }
    }

    public class DeleteGroupBodyInput
    {
        public DeleteGroupBodyInput(string group)
        {
            this.Group = group;
        }

        [JsonProperty("group", DefaultValueHandling = DefaultValueHandling.Include)]
        public string Group { get; set; }
    }

    public class CreateContactBodyInput
    {
        public CreateContactBodyInput(string createInContainer, string name)
        {
            this.CreateInContainer = createInContainer;
            this.Name = name;
        }

        [JsonProperty("parentOu", DefaultValueHandling = DefaultValueHandling.Include)]
        public string CreateInContainer { get; set; }

        [JsonProperty("name", DefaultValueHandling = DefaultValueHandling.Include)]
        public string Name { get; set; }

        [JsonProperty("displayName")]
        public string DisplayNameDisplayName { get; set; }

        [JsonProperty("mail")]
        public string EmailMail { get; set; }

        [JsonProperty("givenName")]
        public string FirstNameGivenName { get; set; }

        [JsonProperty("sn")]
        public string LastNameSn { get; set; }

        [JsonProperty("initials")]
        public string Initials { get; set; }

        [JsonProperty("company")]
        public string Company { get; set; }

        [JsonProperty("department")]
        public string Department { get; set; }

        [JsonProperty("title")]
        public string JobTitleTitle { get; set; }

        [JsonProperty("physicalDeliveryOfficeName")]
        public string OfficePhysicalDeliveryOfficeName { get; set; }

        [JsonProperty("telephoneNumber")]
        public string OfficePhoneTelephoneNumber { get; set; }

        [JsonProperty("mobile")]
        public string MobilePhoneMobile { get; set; }

        [JsonProperty("description")]
        public string Description { get; set; }

        [JsonProperty("streetAddress")]
        public string StreetAddressStreetAddress { get; set; }

        [JsonProperty("l")]
        public string CityL { get; set; }

        [JsonProperty("st")]
        public string StateOrProvinceSt { get; set; }

        [JsonProperty("postalCode")]
        public string PostalCodePostalCode { get; set; }

        [JsonProperty("c")]
        public string CountryCodeC { get; set; }

        [JsonProperty("info")]
        public string NotesInfo { get; set; }

        [JsonProperty("additionalAttributes")]
        public AdditionalAttribute[] AdditionalAttributes { get; set; }
    }

    public class UpdateContactBodyInput
    {
        public UpdateContactBodyInput(string contactIdentity)
        {
            this.ContactIdentity = contactIdentity;
        }

        [JsonProperty("identity", DefaultValueHandling = DefaultValueHandling.Include)]
        public string ContactIdentity { get; set; }

        [JsonProperty("displayName")]
        public string DisplayNameDisplayName { get; set; }

        [JsonProperty("mail")]
        public string EmailMail { get; set; }

        [JsonProperty("givenName")]
        public string FirstNameGivenName { get; set; }

        [JsonProperty("sn")]
        public string LastNameSn { get; set; }

        [JsonProperty("initials")]
        public string Initials { get; set; }

        [JsonProperty("company")]
        public string Company { get; set; }

        [JsonProperty("department")]
        public string Department { get; set; }

        [JsonProperty("title")]
        public string JobTitleTitle { get; set; }

        [JsonProperty("physicalDeliveryOfficeName")]
        public string OfficePhysicalDeliveryOfficeName { get; set; }

        [JsonProperty("telephoneNumber")]
        public string OfficePhoneTelephoneNumber { get; set; }

        [JsonProperty("mobile")]
        public string MobilePhoneMobile { get; set; }

        [JsonProperty("description")]
        public string Description { get; set; }

        [JsonProperty("streetAddress")]
        public string StreetAddressStreetAddress { get; set; }

        [JsonProperty("l")]
        public string CityL { get; set; }

        [JsonProperty("st")]
        public string StateOrProvinceSt { get; set; }

        [JsonProperty("postalCode")]
        public string PostalCodePostalCode { get; set; }

        [JsonProperty("c")]
        public string CountryCodeC { get; set; }

        [JsonProperty("info")]
        public string NotesInfo { get; set; }

        [JsonProperty("additionalAttributes")]
        public AdditionalAttribute[] AdditionalAttributes { get; set; }
    }

    public class ContactObject
    {
        [JsonProperty("dn")]
        public string DistinguishedName { get; set; }

        [JsonProperty("objectGUID")]
        public string ObjectGuidObjectGuid { get; set; }

        [JsonProperty("name")]
        public string Name { get; set; }

        [JsonProperty("displayName")]
        public string DisplayNameDisplayName { get; set; }

        [JsonProperty("givenName")]
        public string FirstNameGivenName { get; set; }

        [JsonProperty("sn")]
        public string LastNameSn { get; set; }

        [JsonProperty("mail")]
        public string EmailMail { get; set; }

        [JsonProperty("company")]
        public string Company { get; set; }

        [JsonProperty("department")]
        public string Department { get; set; }

        [JsonProperty("title")]
        public string JobTitleTitle { get; set; }

        [JsonProperty("telephoneNumber")]
        public string OfficePhoneTelephoneNumber { get; set; }

        [JsonProperty("mobile")]
        public string MobilePhoneMobile { get; set; }

        [JsonProperty("physicalDeliveryOfficeName")]
        public string OfficePhysicalDeliveryOfficeName { get; set; }

        [JsonProperty("description")]
        public string Description { get; set; }

        [JsonProperty("attributes")]
        public JToken OtherAttributes { get; set; }
    }

    public class FindContactsResult
    {
        [JsonProperty("items")]
        public ContactObject[] Items { get; set; }

        [JsonProperty("count")]
        public int Count { get; set; }

        [JsonProperty("hasMore")]
        public bool HasMore { get; set; }
    }

    public class DeleteContactBodyInput
    {
        public DeleteContactBodyInput(string contactIdentity)
        {
            this.ContactIdentity = contactIdentity;
        }

        [JsonProperty("identity", DefaultValueHandling = DefaultValueHandling.Include)]
        public string ContactIdentity { get; set; }
    }

    public class MoveObjectBodyInput
    {
        public MoveObjectBodyInput(string objectIdentity)
        {
            this.ObjectIdentity = objectIdentity;
        }

        [JsonProperty("identity", DefaultValueHandling = DefaultValueHandling.Include)]
        public string ObjectIdentity { get; set; }

        [JsonProperty("targetOu")]
        public string MoveToContainer { get; set; }

        [JsonProperty("newName")]
        public string NewName { get; set; }
    }

    public class RenameObjectBodyInput
    {
        public RenameObjectBodyInput(string objectIdentity, string newName)
        {
            this.ObjectIdentity = objectIdentity;
            this.NewName = newName;
        }

        [JsonProperty("identity", DefaultValueHandling = DefaultValueHandling.Include)]
        public string ObjectIdentity { get; set; }

        [JsonProperty("newName", DefaultValueHandling = DefaultValueHandling.Include)]
        public string NewName { get; set; }
    }

    public class DeleteObjectBodyInput
    {
        public DeleteObjectBodyInput(string objectIdentity)
        {
            this.ObjectIdentity = objectIdentity;
        }

        [JsonProperty("identity", DefaultValueHandling = DefaultValueHandling.Include)]
        public string ObjectIdentity { get; set; }
    }

    public class CreateObjectBodyInput
    {
        public CreateObjectBodyInput(string createInContainer, BodyInputObjectClassType objectClass, string name)
        {
            this.CreateInContainer = createInContainer;
            this.ObjectClass = objectClass;
            this.Name = name;
        }

        [JsonProperty("parentOu", DefaultValueHandling = DefaultValueHandling.Include)]
        public string CreateInContainer { get; set; }

        [JsonProperty("objectClass", DefaultValueHandling = DefaultValueHandling.Include)]
        public BodyInputObjectClassType ObjectClass { get; set; }

        [JsonProperty("name", DefaultValueHandling = DefaultValueHandling.Include)]
        public string Name { get; set; }

        [JsonProperty("attributes")]
        public AdditionalAttribute[] AttributesToSet { get; set; }
    }

    [Newtonsoft.Json.JsonConverter(typeof(Newtonsoft.Json.Converters.StringEnumConverter))]
    public enum BodyInputObjectClassType
    {
        [EnumMember(Value = "user")]
        User,
        [EnumMember(Value = "group")]
        Group,
        [EnumMember(Value = "contact")]
        Contact,
        [EnumMember(Value = "computer")]
        Computer,
        [EnumMember(Value = "organizationalUnit")]
        OrganizationalUnit
    }

    public class UpdateObjectBodyInput
    {
        public UpdateObjectBodyInput(string objectIdentity)
        {
            this.ObjectIdentity = objectIdentity;
        }

        [JsonProperty("identity", DefaultValueHandling = DefaultValueHandling.Include)]
        public string ObjectIdentity { get; set; }

        [JsonProperty("attributes")]
        public AdditionalAttribute[] AttributesToSet { get; set; }
    }

    public class DirectoryObject
    {
        [JsonProperty("dn")]
        public string DistinguishedName { get; set; }

        [JsonProperty("objectGUID")]
        public string ObjectGuidObjectGuid { get; set; }

        [JsonProperty("name")]
        public string Name { get; set; }

        [JsonProperty("objectClass")]
        public string ObjectClassObjectClass { get; set; }

        [JsonProperty("sAMAccountName")]
        public string LogonNameSamAccountName { get; set; }

        [JsonProperty("userPrincipalName")]
        public string UserPrincipalNameUserPrincipalName { get; set; }

        [JsonProperty("displayName")]
        public string DisplayNameDisplayName { get; set; }

        [JsonProperty("mail")]
        public string EmailMail { get; set; }

        [JsonProperty("description")]
        public string Description { get; set; }

        [JsonProperty("enabled")]
        public bool Enabled { get; set; }

        [JsonProperty("attributes")]
        public JToken OtherAttributes { get; set; }
    }

    public class FindObjectsResult
    {
        [JsonProperty("items")]
        public DirectoryObject[] Items { get; set; }

        [JsonProperty("count")]
        public int Count { get; set; }

        [JsonProperty("hasMore")]
        public bool HasMore { get; set; }

        [JsonProperty("continuationToken")]
        public string ContinuationToken { get; set; }
    }

    public class FindObjectsBodyInput
    {
        [JsonProperty("searchBase")]
        public string SearchInContainer { get; set; }

        [JsonProperty("ldapFilter")]
        public string LdapFilter { get; set; }

        [JsonProperty("objectClass")]
        public BodyInputObjectClassType? ObjectClass { get; set; }

        [JsonProperty("attributes")]
        public string AttributesToReturn { get; set; }

        [JsonProperty("searchScope", DefaultValueHandling = DefaultValueHandling.Include)]
        public BodyInputSearchScopeType? SearchScope { get; set; } = global::Microsoft.Azure.Workflows.Sdk.Connectors.Activeadapter.BodyInputSearchScopeType.Subtree;

        [JsonProperty("maxResults", DefaultValueHandling = DefaultValueHandling.Include)]
        public int? MaximumResults { get; set; } = 1000;

        [JsonProperty("pageSize", DefaultValueHandling = DefaultValueHandling.Include)]
        public int? PageSize { get; set; } = 1000;

        [JsonProperty("continuationToken")]
        public string ContinuationToken { get; set; }
    }

    public class TriggerStatusResult
    {
        [JsonProperty("state")]
        public string ServiceState { get; set; }

        [JsonProperty("tickIntervalSeconds")]
        public int LooksEverySeconds { get; set; }

        [JsonProperty("lastTickUtc")]
        public string LastLook { get; set; }

        [JsonProperty("lastReconcileUtc")]
        public string LastReconcile { get; set; }

        [JsonProperty("subscriptionCount")]
        public int Triggers { get; set; }

        [JsonProperty("faultedCount")]
        public int TriggersNotActive { get; set; }

        [JsonProperty("subscriptions")]
        public TriggerStatusItem[] Triggers2 { get; set; }
    }

    public class TriggerStatusItem
    {
        [JsonProperty("id")]
        public string SubscriptionId { get; set; }

        [JsonProperty("trigger")]
        public string Trigger { get; set; }

        [JsonProperty("status")]
        public string Status { get; set; }

        [JsonProperty("faultReason")]
        public string FaultReason { get; set; }

        [JsonProperty("baseDn")]
        public string WatchedContainer { get; set; }

        [JsonProperty("outboxDepth")]
        public int EventsWaiting { get; set; }

        [JsonProperty("lastActivityUtc")]
        public string LastActivity { get; set; }

        [JsonProperty("lastReconcileUtc")]
        public string LastReconcile { get; set; }

        [JsonProperty("failCount")]
        public int FailedDeliveries { get; set; }

        [JsonProperty("eventTypes")]
        public string EventTypes { get; set; }

        [JsonProperty("deliverEverySeconds")]
        public int DeliversEverySeconds { get; set; }

        [JsonProperty("deleteCheck")]
        public string DeleteCheck { get; set; }

        [JsonProperty("identityState")]
        public string DirectoryAccount { get; set; }
    }

    public class TriggerSubscription
    {
        [JsonProperty("id")]
        public string SubscriptionId { get; set; }

        [JsonProperty("status")]
        public string Status { get; set; }
    }

    public class WhenObjectAddedBodyInput
    {
        public WhenObjectAddedBodyInput(string watchInContainer, BodyInputObjectClassType objectClass)
        {
            this.WatchInContainer = watchInContainer;
            this.ObjectClass = objectClass;
        }

        [JsonProperty("scope", DefaultValueHandling = DefaultValueHandling.Include)]
        public string WatchInContainer { get; set; }

        [JsonProperty("objectClass", DefaultValueHandling = DefaultValueHandling.Include)]
        public BodyInputObjectClassType ObjectClass { get; set; }

        [JsonProperty("attributes")]
        public string[] AttributesToReturn { get; set; }

        [JsonProperty("callbackUrl", DefaultValueHandling = DefaultValueHandling.Include)]
        internal string CallbackUrl { get; set; } = "#{listCallbackUrl()}";
    }

    public class WhenObjectChangedBodyInput
    {
        public WhenObjectChangedBodyInput(string watchInContainer, BodyInputObjectClassType objectClass)
        {
            this.WatchInContainer = watchInContainer;
            this.ObjectClass = objectClass;
        }

        [JsonProperty("scope", DefaultValueHandling = DefaultValueHandling.Include)]
        public string WatchInContainer { get; set; }

        [JsonProperty("objectClass", DefaultValueHandling = DefaultValueHandling.Include)]
        public BodyInputObjectClassType ObjectClass { get; set; }

        [JsonProperty("attributes")]
        public string[] AttributesToWatch { get; set; }

        [JsonProperty("hashOnlyAttributes")]
        public string[] AttributesToWatchWithoutValues { get; set; }

        [JsonProperty("callbackUrl", DefaultValueHandling = DefaultValueHandling.Include)]
        internal string CallbackUrl { get; set; } = "#{listCallbackUrl()}";
    }

    public class WhenObjectRemovedBodyInput
    {
        public WhenObjectRemovedBodyInput(string watchInContainer, BodyInputObjectClassType objectClass)
        {
            this.WatchInContainer = watchInContainer;
            this.ObjectClass = objectClass;
        }

        [JsonProperty("scope", DefaultValueHandling = DefaultValueHandling.Include)]
        public string WatchInContainer { get; set; }

        [JsonProperty("objectClass", DefaultValueHandling = DefaultValueHandling.Include)]
        public BodyInputObjectClassType ObjectClass { get; set; }

        [JsonProperty("callbackUrl", DefaultValueHandling = DefaultValueHandling.Include)]
        internal string CallbackUrl { get; set; } = "#{listCallbackUrl()}";
    }

    public class WhenUserCreatedBodyInput
    {
        [JsonProperty("scope")]
        public string WatchInContainer { get; set; }

        [JsonProperty("callbackUrl", DefaultValueHandling = DefaultValueHandling.Include)]
        internal string CallbackUrl { get; set; } = "#{listCallbackUrl()}";
    }

    public class WhenGroupMembershipChangesBodyInput
    {
        public WhenGroupMembershipChangesBodyInput(string group)
        {
            this.Group = group;
        }

        [JsonProperty("group", DefaultValueHandling = DefaultValueHandling.Include)]
        public string Group { get; set; }

        [JsonProperty("callbackUrl", DefaultValueHandling = DefaultValueHandling.Include)]
        internal string CallbackUrl { get; set; } = "#{listCallbackUrl()}";
    }
}

namespace Microsoft.Azure.Workflows.Sdk
{
    using Microsoft.Azure.Workflows.Sdk.Connectors.Activeadapter;

    public partial class WorkflowManagedActions
    {
        public ActiveadapterActions Activeadapter(string connectionId) => new ActiveadapterActions(connectionId);
    }

    public partial class WorkflowManagedTriggers
    {
        public ActiveadapterTriggers Activeadapter(string connectionId) => new ActiveadapterTriggers(connectionId);
    }
}