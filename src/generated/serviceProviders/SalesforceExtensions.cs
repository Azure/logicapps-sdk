//------------------------------------------------------------
// Copyright (c) Microsoft Corporation.  All rights reserved.
//------------------------------------------------------------

namespace Microsoft.Azure.Workflows.Sdk.ServiceProviders.Salesforce
{
    using System;
    using System.Collections.Generic;
    using System.Linq.Expressions;
    using Microsoft.Azure.Workflows.Sdk.Expressions;
    using System.Runtime.Serialization;
    using Newtonsoft.Json;
    using Newtonsoft.Json.Converters;
    using Newtonsoft.Json.Linq;

    public class SalesforceActions([ConnectionName] string connectionId)
    {
        [ConnectorOperation(Type = ConnectorType.ServiceProvider, ConnectorName = "salesforce")]
        public IBodyWorkflowAction<CreateRecordOutput, CreateRecordActionConfiguration> CreateRecord(Expression<Func<string>> sobjectType, Expression<Func<object>> @record)
        {
            var __workflow_sobjectType = WorkflowExpression.Compile(sobjectType, nameof(sobjectType), required: true);
            var __workflow_record = WorkflowExpression.Compile(@record, nameof(@record), required: true);
            return new DeferredBodyAction<CreateRecordOutput, CreateRecordActionConfiguration>(() =>
            {
                var serviceProviderParameters = new JObject();
                serviceProviderParameters["sobjectType"] = ExpressionConverter.ConvertO(__workflow_sobjectType);
                serviceProviderParameters["record"] = ExpressionConverter.ConvertO(__workflow_record);
                var serviceProviderInput = new ServiceProviderOperationInput
                {
                    ServiceProviderConfiguration = new ServiceProviderConfiguration(serviceProviderId: "/serviceProviders/salesforce", operationId: "createRecord", connectionName: connectionId),
                    Parameters = serviceProviderParameters
                };
                return new ServiceProviderBodyAction<CreateRecordOutput, CreateRecordActionConfiguration>(serviceProviderInput);
            });
        }

        [ConnectorOperation(Type = ConnectorType.ServiceProvider, ConnectorName = "salesforce")]
        public IBodyWorkflowAction<JToken, GetRecordActionConfiguration> GetRecord(Expression<Func<string>> sobjectType, Expression<Func<string>> recordId)
        {
            var __workflow_sobjectType = WorkflowExpression.Compile(sobjectType, nameof(sobjectType), required: true);
            var __workflow_recordId = WorkflowExpression.Compile(recordId, nameof(recordId), required: true);
            return new DeferredBodyAction<JToken, GetRecordActionConfiguration>(() =>
            {
                var serviceProviderParameters = new JObject();
                serviceProviderParameters["sobjectType"] = ExpressionConverter.ConvertO(__workflow_sobjectType);
                serviceProviderParameters["recordId"] = ExpressionConverter.ConvertO(__workflow_recordId);
                var serviceProviderInput = new ServiceProviderOperationInput
                {
                    ServiceProviderConfiguration = new ServiceProviderConfiguration(serviceProviderId: "/serviceProviders/salesforce", operationId: "getRecord", connectionName: connectionId),
                    Parameters = serviceProviderParameters
                };
                return new ServiceProviderBodyAction<JToken, GetRecordActionConfiguration>(serviceProviderInput);
            });
        }

        [ConnectorOperation(Type = ConnectorType.ServiceProvider, ConnectorName = "salesforce")]
        public IBodyWorkflowAction<GetRecordsOutput, GetRecordsActionConfiguration> GetRecords(Expression<Func<string>> sobjectType, Expression<Func<string>> selectedFields = null, Expression<Func<string>> filter = null, Expression<Func<string>> orderBy = null, Expression<Func<int>> top = null)
        {
            var __workflow_sobjectType = WorkflowExpression.Compile(sobjectType, nameof(sobjectType), required: true);
            var __workflow_selectedFields = WorkflowExpression.Compile(selectedFields, nameof(selectedFields), required: false);
            var __workflow_filter = WorkflowExpression.Compile(filter, nameof(filter), required: false);
            var __workflow_orderBy = WorkflowExpression.Compile(orderBy, nameof(orderBy), required: false);
            var __workflow_top = WorkflowExpression.Compile(top, nameof(top), required: false);
            return new DeferredBodyAction<GetRecordsOutput, GetRecordsActionConfiguration>(() =>
            {
                var serviceProviderParameters = new JObject();
                serviceProviderParameters["sobjectType"] = ExpressionConverter.ConvertO(__workflow_sobjectType);
                if (__workflow_selectedFields != null)
                {
                    serviceProviderParameters["selectedFields"] = ExpressionConverter.ConvertO(__workflow_selectedFields);
                }

                if (__workflow_filter != null)
                {
                    serviceProviderParameters["filter"] = ExpressionConverter.ConvertO(__workflow_filter);
                }

                if (__workflow_orderBy != null)
                {
                    serviceProviderParameters["orderBy"] = ExpressionConverter.ConvertO(__workflow_orderBy);
                }

                if (__workflow_top != null)
                {
                    serviceProviderParameters["top"] = ExpressionConverter.ConvertO(__workflow_top);
                }

                var serviceProviderInput = new ServiceProviderOperationInput
                {
                    ServiceProviderConfiguration = new ServiceProviderConfiguration(serviceProviderId: "/serviceProviders/salesforce", operationId: "getRecords", connectionName: connectionId),
                    Parameters = serviceProviderParameters
                };
                return new ServiceProviderBodyAction<GetRecordsOutput, GetRecordsActionConfiguration>(serviceProviderInput);
            });
        }

        [ConnectorOperation(Type = ConnectorType.ServiceProvider, ConnectorName = "salesforce")]
        public IBodyWorkflowAction<ExecuteSoqlQueryOutput, ExecuteSoqlQueryActionConfiguration> ExecuteSoqlQuery(Expression<Func<string>> query)
        {
            var __workflow_query = WorkflowExpression.Compile(query, nameof(query), required: true);
            return new DeferredBodyAction<ExecuteSoqlQueryOutput, ExecuteSoqlQueryActionConfiguration>(() =>
            {
                var serviceProviderParameters = new JObject();
                serviceProviderParameters["query"] = ExpressionConverter.ConvertO(__workflow_query);
                var serviceProviderInput = new ServiceProviderOperationInput
                {
                    ServiceProviderConfiguration = new ServiceProviderConfiguration(serviceProviderId: "/serviceProviders/salesforce", operationId: "executeSoqlQuery", connectionName: connectionId),
                    Parameters = serviceProviderParameters
                };
                return new ServiceProviderBodyAction<ExecuteSoqlQueryOutput, ExecuteSoqlQueryActionConfiguration>(serviceProviderInput);
            });
        }

        [ConnectorOperation(Type = ConnectorType.ServiceProvider, ConnectorName = "salesforce")]
        public IBodyWorkflowAction<JToken, UpdateRecordActionConfiguration> UpdateRecord(Expression<Func<string>> sobjectType, Expression<Func<string>> recordId, Expression<Func<object>> @record)
        {
            var __workflow_sobjectType = WorkflowExpression.Compile(sobjectType, nameof(sobjectType), required: true);
            var __workflow_recordId = WorkflowExpression.Compile(recordId, nameof(recordId), required: true);
            var __workflow_record = WorkflowExpression.Compile(@record, nameof(@record), required: true);
            return new DeferredBodyAction<JToken, UpdateRecordActionConfiguration>(() =>
            {
                var serviceProviderParameters = new JObject();
                serviceProviderParameters["sobjectType"] = ExpressionConverter.ConvertO(__workflow_sobjectType);
                serviceProviderParameters["recordId"] = ExpressionConverter.ConvertO(__workflow_recordId);
                serviceProviderParameters["record"] = ExpressionConverter.ConvertO(__workflow_record);
                var serviceProviderInput = new ServiceProviderOperationInput
                {
                    ServiceProviderConfiguration = new ServiceProviderConfiguration(serviceProviderId: "/serviceProviders/salesforce", operationId: "updateRecord", connectionName: connectionId),
                    Parameters = serviceProviderParameters
                };
                return new ServiceProviderBodyAction<JToken, UpdateRecordActionConfiguration>(serviceProviderInput);
            });
        }

        [ConnectorOperation(Type = ConnectorType.ServiceProvider, ConnectorName = "salesforce")]
        public IBodyWorkflowAction<JToken, DeleteRecordActionConfiguration> DeleteRecord(Expression<Func<string>> sobjectType, Expression<Func<string>> recordId)
        {
            var __workflow_sobjectType = WorkflowExpression.Compile(sobjectType, nameof(sobjectType), required: true);
            var __workflow_recordId = WorkflowExpression.Compile(recordId, nameof(recordId), required: true);
            return new DeferredBodyAction<JToken, DeleteRecordActionConfiguration>(() =>
            {
                var serviceProviderParameters = new JObject();
                serviceProviderParameters["sobjectType"] = ExpressionConverter.ConvertO(__workflow_sobjectType);
                serviceProviderParameters["recordId"] = ExpressionConverter.ConvertO(__workflow_recordId);
                var serviceProviderInput = new ServiceProviderOperationInput
                {
                    ServiceProviderConfiguration = new ServiceProviderConfiguration(serviceProviderId: "/serviceProviders/salesforce", operationId: "deleteRecord", connectionName: connectionId),
                    Parameters = serviceProviderParameters
                };
                return new ServiceProviderBodyAction<JToken, DeleteRecordActionConfiguration>(serviceProviderInput);
            });
        }

        [ConnectorOperation(Type = ConnectorType.ServiceProvider, ConnectorName = "salesforce")]
        public IBodyWorkflowAction<UpsertRecordOutput, UpsertRecordActionConfiguration> UpsertRecord(Expression<Func<string>> sobjectType, Expression<Func<string>> externalIdField, Expression<Func<string>> externalIdValue, Expression<Func<object>> @record)
        {
            var __workflow_sobjectType = WorkflowExpression.Compile(sobjectType, nameof(sobjectType), required: true);
            var __workflow_externalIdField = WorkflowExpression.Compile(externalIdField, nameof(externalIdField), required: true);
            var __workflow_externalIdValue = WorkflowExpression.Compile(externalIdValue, nameof(externalIdValue), required: true);
            var __workflow_record = WorkflowExpression.Compile(@record, nameof(@record), required: true);
            return new DeferredBodyAction<UpsertRecordOutput, UpsertRecordActionConfiguration>(() =>
            {
                var serviceProviderParameters = new JObject();
                serviceProviderParameters["sobjectType"] = ExpressionConverter.ConvertO(__workflow_sobjectType);
                serviceProviderParameters["externalIdField"] = ExpressionConverter.ConvertO(__workflow_externalIdField);
                serviceProviderParameters["externalIdValue"] = ExpressionConverter.ConvertO(__workflow_externalIdValue);
                serviceProviderParameters["record"] = ExpressionConverter.ConvertO(__workflow_record);
                var serviceProviderInput = new ServiceProviderOperationInput
                {
                    ServiceProviderConfiguration = new ServiceProviderConfiguration(serviceProviderId: "/serviceProviders/salesforce", operationId: "upsertRecord", connectionName: connectionId),
                    Parameters = serviceProviderParameters
                };
                return new ServiceProviderBodyAction<UpsertRecordOutput, UpsertRecordActionConfiguration>(serviceProviderInput);
            });
        }
    }

    public sealed class CreateRecordActionConfiguration : ISecureInputsConfiguration, ISecureOutputsConfiguration
    {
        bool ISecureInputsConfiguration.SecureInputs { get; set; }

        bool ISecureOutputsConfiguration.SecureOutputs { get; set; }
    }

    public sealed class GetRecordActionConfiguration : ISecureInputsConfiguration, ISecureOutputsConfiguration
    {
        bool ISecureInputsConfiguration.SecureInputs { get; set; }

        bool ISecureOutputsConfiguration.SecureOutputs { get; set; }
    }

    public sealed class GetRecordsActionConfiguration : ISecureInputsConfiguration, ISecureOutputsConfiguration
    {
        bool ISecureInputsConfiguration.SecureInputs { get; set; }

        bool ISecureOutputsConfiguration.SecureOutputs { get; set; }
    }

    public sealed class ExecuteSoqlQueryActionConfiguration : ISecureInputsConfiguration, ISecureOutputsConfiguration
    {
        bool ISecureInputsConfiguration.SecureInputs { get; set; }

        bool ISecureOutputsConfiguration.SecureOutputs { get; set; }
    }

    public sealed class UpdateRecordActionConfiguration : ISecureInputsConfiguration, ISecureOutputsConfiguration
    {
        bool ISecureInputsConfiguration.SecureInputs { get; set; }

        bool ISecureOutputsConfiguration.SecureOutputs { get; set; }
    }

    public sealed class DeleteRecordActionConfiguration : ISecureInputsConfiguration, ISecureOutputsConfiguration
    {
        bool ISecureInputsConfiguration.SecureInputs { get; set; }

        bool ISecureOutputsConfiguration.SecureOutputs { get; set; }
    }

    public sealed class UpsertRecordActionConfiguration : ISecureInputsConfiguration, ISecureOutputsConfiguration
    {
        bool ISecureInputsConfiguration.SecureInputs { get; set; }

        bool ISecureOutputsConfiguration.SecureOutputs { get; set; }
    }

    public class CreateRecordOutput
    {
        [JsonProperty("id")]
        public string Id { get; set; }

        [JsonProperty("success")]
        public bool Success { get; set; }

        [JsonProperty("errors")]
        public JToken[] Errors { get; set; }
    }

    public class GetRecordsOutput
    {
        [JsonProperty("value")]
        public JToken[] Value { get; set; }
    }

    public class ExecuteSoqlQueryOutput
    {
        [JsonProperty("value")]
        public JToken[] Value { get; set; }
    }

    public class UpsertRecordOutput
    {
        [JsonProperty("created")]
        public bool Created { get; set; }

        [JsonProperty("success")]
        public bool Success { get; set; }

        [JsonProperty("id")]
        public string Id { get; set; }
    }
}

namespace Microsoft.Azure.Workflows.Sdk
{
    using Microsoft.Azure.Workflows.Sdk.ServiceProviders.Salesforce;

    public partial class WorkflowServiceProviderActions
    {
        public SalesforceActions Salesforce(string connectionId) => new SalesforceActions(connectionId);
    }
}