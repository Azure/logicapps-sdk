//------------------------------------------------------------
// Copyright (c) Microsoft Corporation.  All rights reserved.
//------------------------------------------------------------

namespace Microsoft.Azure.Workflows.Sdk.ServiceProviders.Mq
{
    using System;
    using System.Collections.Generic;
    using System.Linq.Expressions;
    using Microsoft.Azure.Workflows.Sdk.Expressions;
    using System.Runtime.Serialization;
    using Newtonsoft.Json;
    using Newtonsoft.Json.Converters;
    using Newtonsoft.Json.Linq;

    public class MqActions([ConnectionName] string connectionId)
    {
        [ConnectorOperation(Type = ConnectorType.ServiceProvider, ConnectorName = "mq")]
        public IBodyWorkflowAction<BrowseMessageOutput, BrowseMessageActionConfiguration> BrowseMessage(Expression<Func<string>> queueName, Expression<Func<bool>> includeInfo, Expression<Func<BrowseMessageInputGetMessageOptionsType>> getMessageOptions = null)
        {
            var __workflow_queueName = WorkflowExpression.Compile(queueName, nameof(queueName), required: true);
            var __workflow_includeInfo = WorkflowExpression.Compile(includeInfo, nameof(includeInfo), required: true);
            var __workflow_getMessageOptions = WorkflowExpression.Compile(getMessageOptions, nameof(getMessageOptions), required: false);
            return new DeferredBodyAction<BrowseMessageOutput, BrowseMessageActionConfiguration>(() =>
            {
                var serviceProviderParameters = new JObject();
                serviceProviderParameters["queueName"] = ExpressionConverter.ConvertO(__workflow_queueName);
                serviceProviderParameters["includeInfo"] = ExpressionConverter.ConvertO(__workflow_includeInfo);
                if (__workflow_getMessageOptions != null)
                {
                    serviceProviderParameters["getMessageOptions"] = ExpressionConverter.ConvertO(__workflow_getMessageOptions);
                }

                var serviceProviderInput = new ServiceProviderOperationInput
                {
                    ServiceProviderConfiguration = new ServiceProviderConfiguration(serviceProviderId: "/serviceProviders/mq", operationId: "browseMessage", connectionName: connectionId),
                    Parameters = serviceProviderParameters
                };
                return new ServiceProviderBodyAction<BrowseMessageOutput, BrowseMessageActionConfiguration>(serviceProviderInput);
            });
        }

        [ConnectorOperation(Type = ConnectorType.ServiceProvider, ConnectorName = "mq")]
        public IBodyWorkflowAction<BrowseBatchOutput, BrowseBatchActionConfiguration> BrowseBatch(Expression<Func<string>> queueName, Expression<Func<bool>> includeInfo, Expression<Func<BrowseBatchInputGetMessageOptionsType>> getMessageOptions = null)
        {
            var __workflow_queueName = WorkflowExpression.Compile(queueName, nameof(queueName), required: true);
            var __workflow_includeInfo = WorkflowExpression.Compile(includeInfo, nameof(includeInfo), required: true);
            var __workflow_getMessageOptions = WorkflowExpression.Compile(getMessageOptions, nameof(getMessageOptions), required: false);
            return new DeferredBodyAction<BrowseBatchOutput, BrowseBatchActionConfiguration>(() =>
            {
                var serviceProviderParameters = new JObject();
                serviceProviderParameters["queueName"] = ExpressionConverter.ConvertO(__workflow_queueName);
                serviceProviderParameters["includeInfo"] = ExpressionConverter.ConvertO(__workflow_includeInfo);
                if (__workflow_getMessageOptions != null)
                {
                    serviceProviderParameters["getMessageOptions"] = ExpressionConverter.ConvertO(__workflow_getMessageOptions);
                }

                var serviceProviderInput = new ServiceProviderOperationInput
                {
                    ServiceProviderConfiguration = new ServiceProviderConfiguration(serviceProviderId: "/serviceProviders/mq", operationId: "browseBatch", connectionName: connectionId),
                    Parameters = serviceProviderParameters
                };
                return new ServiceProviderBodyAction<BrowseBatchOutput, BrowseBatchActionConfiguration>(serviceProviderInput);
            });
        }

        [ConnectorOperation(Type = ConnectorType.ServiceProvider, ConnectorName = "mq")]
        public IBodyWorkflowAction<ReceiveMessageOutput, ReceiveMessageActionConfiguration> ReceiveMessage(Expression<Func<string>> queueName, Expression<Func<bool>> includeInfo, Expression<Func<ReceiveMessageInputGetMessageOptionsType>> getMessageOptions = null)
        {
            var __workflow_queueName = WorkflowExpression.Compile(queueName, nameof(queueName), required: true);
            var __workflow_includeInfo = WorkflowExpression.Compile(includeInfo, nameof(includeInfo), required: true);
            var __workflow_getMessageOptions = WorkflowExpression.Compile(getMessageOptions, nameof(getMessageOptions), required: false);
            return new DeferredBodyAction<ReceiveMessageOutput, ReceiveMessageActionConfiguration>(() =>
            {
                var serviceProviderParameters = new JObject();
                serviceProviderParameters["queueName"] = ExpressionConverter.ConvertO(__workflow_queueName);
                serviceProviderParameters["includeInfo"] = ExpressionConverter.ConvertO(__workflow_includeInfo);
                if (__workflow_getMessageOptions != null)
                {
                    serviceProviderParameters["getMessageOptions"] = ExpressionConverter.ConvertO(__workflow_getMessageOptions);
                }

                var serviceProviderInput = new ServiceProviderOperationInput
                {
                    ServiceProviderConfiguration = new ServiceProviderConfiguration(serviceProviderId: "/serviceProviders/mq", operationId: "receiveMessage", connectionName: connectionId),
                    Parameters = serviceProviderParameters
                };
                return new ServiceProviderBodyAction<ReceiveMessageOutput, ReceiveMessageActionConfiguration>(serviceProviderInput);
            });
        }

        [ConnectorOperation(Type = ConnectorType.ServiceProvider, ConnectorName = "mq")]
        public IBodyWorkflowAction<ReceiveBatchOutput, ReceiveBatchActionConfiguration> ReceiveBatch(Expression<Func<string>> queueName, Expression<Func<bool>> includeInfo, Expression<Func<ReceiveBatchInputGetMessageOptionsType>> getMessageOptions = null)
        {
            var __workflow_queueName = WorkflowExpression.Compile(queueName, nameof(queueName), required: true);
            var __workflow_includeInfo = WorkflowExpression.Compile(includeInfo, nameof(includeInfo), required: true);
            var __workflow_getMessageOptions = WorkflowExpression.Compile(getMessageOptions, nameof(getMessageOptions), required: false);
            return new DeferredBodyAction<ReceiveBatchOutput, ReceiveBatchActionConfiguration>(() =>
            {
                var serviceProviderParameters = new JObject();
                serviceProviderParameters["queueName"] = ExpressionConverter.ConvertO(__workflow_queueName);
                serviceProviderParameters["includeInfo"] = ExpressionConverter.ConvertO(__workflow_includeInfo);
                if (__workflow_getMessageOptions != null)
                {
                    serviceProviderParameters["getMessageOptions"] = ExpressionConverter.ConvertO(__workflow_getMessageOptions);
                }

                var serviceProviderInput = new ServiceProviderOperationInput
                {
                    ServiceProviderConfiguration = new ServiceProviderConfiguration(serviceProviderId: "/serviceProviders/mq", operationId: "receiveBatch", connectionName: connectionId),
                    Parameters = serviceProviderParameters
                };
                return new ServiceProviderBodyAction<ReceiveBatchOutput, ReceiveBatchActionConfiguration>(serviceProviderInput);
            });
        }

        [ConnectorOperation(Type = ConnectorType.ServiceProvider, ConnectorName = "mq")]
        public IBodyWorkflowAction<SendMessageOutput, SendMessageActionConfiguration> SendMessage(Expression<Func<string>> queueName, Expression<Func<string>> message, Expression<Func<SendMessageInputSendMessageOptionsType>> sendMessageOptions = null)
        {
            var __workflow_queueName = WorkflowExpression.Compile(queueName, nameof(queueName), required: true);
            var __workflow_message = WorkflowExpression.Compile(message, nameof(message), required: true);
            var __workflow_sendMessageOptions = WorkflowExpression.Compile(sendMessageOptions, nameof(sendMessageOptions), required: false);
            return new DeferredBodyAction<SendMessageOutput, SendMessageActionConfiguration>(() =>
            {
                var serviceProviderParameters = new JObject();
                serviceProviderParameters["queueName"] = ExpressionConverter.ConvertO(__workflow_queueName);
                serviceProviderParameters["message"] = ExpressionConverter.ConvertO(__workflow_message);
                if (__workflow_sendMessageOptions != null)
                {
                    serviceProviderParameters["sendMessageOptions"] = ExpressionConverter.ConvertO(__workflow_sendMessageOptions);
                }

                var serviceProviderInput = new ServiceProviderOperationInput
                {
                    ServiceProviderConfiguration = new ServiceProviderConfiguration(serviceProviderId: "/serviceProviders/mq", operationId: "sendMessage", connectionName: connectionId),
                    Parameters = serviceProviderParameters
                };
                return new ServiceProviderBodyAction<SendMessageOutput, SendMessageActionConfiguration>(serviceProviderInput);
            });
        }

        [ConnectorOperation(Type = ConnectorType.ServiceProvider, ConnectorName = "mq")]
        public IBodyWorkflowAction<SendBatchOutput, SendBatchActionConfiguration> SendBatch(Expression<Func<string>> queueName, Expression<Func<SendBatchInputMessageListTypeItem[]>> messageList, Expression<Func<SendBatchInputSendMessageOptionsType>> sendMessageOptions = null)
        {
            var __workflow_queueName = WorkflowExpression.Compile(queueName, nameof(queueName), required: true);
            var __workflow_messageList = WorkflowExpression.Compile(messageList, nameof(messageList), required: true);
            var __workflow_sendMessageOptions = WorkflowExpression.Compile(sendMessageOptions, nameof(sendMessageOptions), required: false);
            return new DeferredBodyAction<SendBatchOutput, SendBatchActionConfiguration>(() =>
            {
                var serviceProviderParameters = new JObject();
                serviceProviderParameters["queueName"] = ExpressionConverter.ConvertO(__workflow_queueName);
                serviceProviderParameters["messageList"] = ExpressionConverter.ConvertO(__workflow_messageList);
                if (__workflow_sendMessageOptions != null)
                {
                    serviceProviderParameters["sendMessageOptions"] = ExpressionConverter.ConvertO(__workflow_sendMessageOptions);
                }

                var serviceProviderInput = new ServiceProviderOperationInput
                {
                    ServiceProviderConfiguration = new ServiceProviderConfiguration(serviceProviderId: "/serviceProviders/mq", operationId: "sendBatch", connectionName: connectionId),
                    Parameters = serviceProviderParameters
                };
                return new ServiceProviderBodyAction<SendBatchOutput, SendBatchActionConfiguration>(serviceProviderInput);
            });
        }

        [ConnectorOperation(Type = ConnectorType.ServiceProvider, ConnectorName = "mq")]
        public IBodyWorkflowAction<CompleteMessageOutput, CompleteMessageActionConfiguration> CompleteMessage(Expression<Func<string>> operationConnectionId, Expression<Func<string>> queueName, Expression<Func<string>> uniqueId, Expression<Func<string>> messageId, Expression<Func<CompleteMessageInputCompleteActionType>> completeAction)
        {
            var __workflow_operationConnectionId = WorkflowExpression.Compile(operationConnectionId, nameof(operationConnectionId), required: true);
            var __workflow_queueName = WorkflowExpression.Compile(queueName, nameof(queueName), required: true);
            var __workflow_uniqueId = WorkflowExpression.Compile(uniqueId, nameof(uniqueId), required: true);
            var __workflow_messageId = WorkflowExpression.Compile(messageId, nameof(messageId), required: true);
            var __workflow_completeAction = WorkflowExpression.Compile(completeAction, nameof(completeAction), required: true);
            return new DeferredBodyAction<CompleteMessageOutput, CompleteMessageActionConfiguration>(() =>
            {
                var serviceProviderParameters = new JObject();
                serviceProviderParameters["connectionId"] = ExpressionConverter.ConvertO(__workflow_operationConnectionId);
                serviceProviderParameters["queueName"] = ExpressionConverter.ConvertO(__workflow_queueName);
                serviceProviderParameters["uniqueId"] = ExpressionConverter.ConvertO(__workflow_uniqueId);
                serviceProviderParameters["messageId"] = ExpressionConverter.ConvertO(__workflow_messageId);
                serviceProviderParameters["completeAction"] = ExpressionConverter.ConvertO(__workflow_completeAction);
                var serviceProviderInput = new ServiceProviderOperationInput
                {
                    ServiceProviderConfiguration = new ServiceProviderConfiguration(serviceProviderId: "/serviceProviders/mq", operationId: "completeMessage", connectionName: connectionId),
                    Parameters = serviceProviderParameters
                };
                return new ServiceProviderBodyAction<CompleteMessageOutput, CompleteMessageActionConfiguration>(serviceProviderInput);
            });
        }

        [ConnectorOperation(Type = ConnectorType.ServiceProvider, ConnectorName = "mq")]
        public IBodyWorkflowAction<CompleteBatchOutput, CompleteBatchActionConfiguration> CompleteBatch(Expression<Func<string>> operationConnectionId, Expression<Func<string>> queueName, Expression<Func<CompleteBatchInputCompleteActionType>> completeAction)
        {
            var __workflow_operationConnectionId = WorkflowExpression.Compile(operationConnectionId, nameof(operationConnectionId), required: true);
            var __workflow_queueName = WorkflowExpression.Compile(queueName, nameof(queueName), required: true);
            var __workflow_completeAction = WorkflowExpression.Compile(completeAction, nameof(completeAction), required: true);
            return new DeferredBodyAction<CompleteBatchOutput, CompleteBatchActionConfiguration>(() =>
            {
                var serviceProviderParameters = new JObject();
                serviceProviderParameters["connectionId"] = ExpressionConverter.ConvertO(__workflow_operationConnectionId);
                serviceProviderParameters["queueName"] = ExpressionConverter.ConvertO(__workflow_queueName);
                serviceProviderParameters["completeAction"] = ExpressionConverter.ConvertO(__workflow_completeAction);
                var serviceProviderInput = new ServiceProviderOperationInput
                {
                    ServiceProviderConfiguration = new ServiceProviderConfiguration(serviceProviderId: "/serviceProviders/mq", operationId: "completeBatch", connectionName: connectionId),
                    Parameters = serviceProviderParameters
                };
                return new ServiceProviderBodyAction<CompleteBatchOutput, CompleteBatchActionConfiguration>(serviceProviderInput);
            });
        }

        [ConnectorOperation(Type = ConnectorType.ServiceProvider, ConnectorName = "mq")]
        public IBodyWorkflowAction<MoveMessageToDeadLetterQueueOutput, MoveMessageToDeadLetterQueueActionConfiguration> MoveMessageToDeadLetterQueue(Expression<Func<object>> message, Expression<Func<int>> reasonCode, Expression<Func<string>> deadLetterQueueName = null, Expression<Func<MoveMessageToDeadLetterQueueInputSendMessageOptionsType>> sendMessageOptions = null)
        {
            var __workflow_message = WorkflowExpression.Compile(message, nameof(message), required: true);
            var __workflow_reasonCode = WorkflowExpression.Compile(reasonCode, nameof(reasonCode), required: true);
            var __workflow_deadLetterQueueName = WorkflowExpression.Compile(deadLetterQueueName, nameof(deadLetterQueueName), required: false);
            var __workflow_sendMessageOptions = WorkflowExpression.Compile(sendMessageOptions, nameof(sendMessageOptions), required: false);
            return new DeferredBodyAction<MoveMessageToDeadLetterQueueOutput, MoveMessageToDeadLetterQueueActionConfiguration>(() =>
            {
                var serviceProviderParameters = new JObject();
                serviceProviderParameters["message"] = ExpressionConverter.ConvertO(__workflow_message);
                serviceProviderParameters["reasonCode"] = ExpressionConverter.ConvertO(__workflow_reasonCode);
                if (__workflow_deadLetterQueueName != null)
                {
                    serviceProviderParameters["deadLetterQueueName"] = ExpressionConverter.ConvertO(__workflow_deadLetterQueueName);
                }

                if (__workflow_sendMessageOptions != null)
                {
                    serviceProviderParameters["sendMessageOptions"] = ExpressionConverter.ConvertO(__workflow_sendMessageOptions);
                }
                else
                {
                    serviceProviderParameters["sendMessageOptions"] = new MoveMessageToDeadLetterQueueInputSendMessageOptionsType().ToJToken();
                }

                var serviceProviderInput = new ServiceProviderOperationInput
                {
                    ServiceProviderConfiguration = new ServiceProviderConfiguration(serviceProviderId: "/serviceProviders/mq", operationId: "moveMessageToDeadLetterQueue", connectionName: connectionId),
                    Parameters = serviceProviderParameters
                };
                return new ServiceProviderBodyAction<MoveMessageToDeadLetterQueueOutput, MoveMessageToDeadLetterQueueActionConfiguration>(serviceProviderInput);
            });
        }
    }

    public sealed class BrowseMessageActionConfiguration : IRetryPolicyConfiguration, ITrackedPropertiesConfiguration, ISecureInputsConfiguration, ISecureOutputsConfiguration
    {
        RetryPolicy IRetryPolicyConfiguration.RetryPolicy { get; set; }

        IDictionary<string, Func<JToken>> ITrackedPropertiesConfiguration.TrackedProperties { get; } = new Dictionary<string, Func<JToken>>(StringComparer.Ordinal);

        bool ISecureInputsConfiguration.SecureInputs { get; set; }

        bool ISecureOutputsConfiguration.SecureOutputs { get; set; }
    }

    public sealed class BrowseBatchActionConfiguration : IRetryPolicyConfiguration, ITrackedPropertiesConfiguration, ISecureInputsConfiguration, ISecureOutputsConfiguration
    {
        RetryPolicy IRetryPolicyConfiguration.RetryPolicy { get; set; }

        IDictionary<string, Func<JToken>> ITrackedPropertiesConfiguration.TrackedProperties { get; } = new Dictionary<string, Func<JToken>>(StringComparer.Ordinal);

        bool ISecureInputsConfiguration.SecureInputs { get; set; }

        bool ISecureOutputsConfiguration.SecureOutputs { get; set; }
    }

    public sealed class ReceiveMessageActionConfiguration : IRetryPolicyConfiguration, ITrackedPropertiesConfiguration, ISecureInputsConfiguration, ISecureOutputsConfiguration
    {
        RetryPolicy IRetryPolicyConfiguration.RetryPolicy { get; set; }

        IDictionary<string, Func<JToken>> ITrackedPropertiesConfiguration.TrackedProperties { get; } = new Dictionary<string, Func<JToken>>(StringComparer.Ordinal);

        bool ISecureInputsConfiguration.SecureInputs { get; set; }

        bool ISecureOutputsConfiguration.SecureOutputs { get; set; }
    }

    public sealed class ReceiveBatchActionConfiguration : IRetryPolicyConfiguration, ITrackedPropertiesConfiguration, ISecureInputsConfiguration, ISecureOutputsConfiguration
    {
        RetryPolicy IRetryPolicyConfiguration.RetryPolicy { get; set; }

        IDictionary<string, Func<JToken>> ITrackedPropertiesConfiguration.TrackedProperties { get; } = new Dictionary<string, Func<JToken>>(StringComparer.Ordinal);

        bool ISecureInputsConfiguration.SecureInputs { get; set; }

        bool ISecureOutputsConfiguration.SecureOutputs { get; set; }
    }

    public sealed class SendMessageActionConfiguration : IRetryPolicyConfiguration, ITrackedPropertiesConfiguration, ISecureInputsConfiguration, ISecureOutputsConfiguration
    {
        RetryPolicy IRetryPolicyConfiguration.RetryPolicy { get; set; }

        IDictionary<string, Func<JToken>> ITrackedPropertiesConfiguration.TrackedProperties { get; } = new Dictionary<string, Func<JToken>>(StringComparer.Ordinal);

        bool ISecureInputsConfiguration.SecureInputs { get; set; }

        bool ISecureOutputsConfiguration.SecureOutputs { get; set; }
    }

    public sealed class SendBatchActionConfiguration : IRetryPolicyConfiguration, ITrackedPropertiesConfiguration, ISecureInputsConfiguration, ISecureOutputsConfiguration
    {
        RetryPolicy IRetryPolicyConfiguration.RetryPolicy { get; set; }

        IDictionary<string, Func<JToken>> ITrackedPropertiesConfiguration.TrackedProperties { get; } = new Dictionary<string, Func<JToken>>(StringComparer.Ordinal);

        bool ISecureInputsConfiguration.SecureInputs { get; set; }

        bool ISecureOutputsConfiguration.SecureOutputs { get; set; }
    }

    public sealed class CompleteMessageActionConfiguration : IRetryPolicyConfiguration, ITrackedPropertiesConfiguration, ISecureInputsConfiguration, ISecureOutputsConfiguration
    {
        RetryPolicy IRetryPolicyConfiguration.RetryPolicy { get; set; }

        IDictionary<string, Func<JToken>> ITrackedPropertiesConfiguration.TrackedProperties { get; } = new Dictionary<string, Func<JToken>>(StringComparer.Ordinal);

        bool ISecureInputsConfiguration.SecureInputs { get; set; }

        bool ISecureOutputsConfiguration.SecureOutputs { get; set; }
    }

    public sealed class CompleteBatchActionConfiguration : IRetryPolicyConfiguration, ITrackedPropertiesConfiguration, ISecureInputsConfiguration, ISecureOutputsConfiguration
    {
        RetryPolicy IRetryPolicyConfiguration.RetryPolicy { get; set; }

        IDictionary<string, Func<JToken>> ITrackedPropertiesConfiguration.TrackedProperties { get; } = new Dictionary<string, Func<JToken>>(StringComparer.Ordinal);

        bool ISecureInputsConfiguration.SecureInputs { get; set; }

        bool ISecureOutputsConfiguration.SecureOutputs { get; set; }
    }

    public sealed class MoveMessageToDeadLetterQueueActionConfiguration : IRetryPolicyConfiguration, ITrackedPropertiesConfiguration, ISecureInputsConfiguration, ISecureOutputsConfiguration
    {
        RetryPolicy IRetryPolicyConfiguration.RetryPolicy { get; set; }

        IDictionary<string, Func<JToken>> ITrackedPropertiesConfiguration.TrackedProperties { get; } = new Dictionary<string, Func<JToken>>(StringComparer.Ordinal);

        bool ISecureInputsConfiguration.SecureInputs { get; set; }

        bool ISecureOutputsConfiguration.SecureOutputs { get; set; }
    }

    public class MqTriggers([ConnectionName] string connectionId)
    {
        [ConnectorOperation(Type = ConnectorType.ServiceProvider, ConnectorName = "mq")]
        public IBodyWorkflowTrigger<PollAvailableOutput, PollAvailableTriggerConfiguration> PollAvailable(Expression<Func<string>> queueName, Expression<Func<int>> waitIntervalInSeconds = null)
        {
            var __workflow_queueName = WorkflowExpression.Compile(queueName, nameof(queueName), required: true);
            var __workflow_waitIntervalInSeconds = WorkflowExpression.Compile(waitIntervalInSeconds, nameof(waitIntervalInSeconds), required: false);
            return new DeferredBodyTrigger<PollAvailableOutput, PollAvailableTriggerConfiguration>(() =>
            {
                var serviceProviderParameters = new JObject();
                serviceProviderParameters["queueName"] = ExpressionConverter.ConvertO(__workflow_queueName);
                if (__workflow_waitIntervalInSeconds != null)
                {
                    serviceProviderParameters["waitIntervalInSeconds"] = ExpressionConverter.ConvertO(__workflow_waitIntervalInSeconds);
                }

                var serviceProviderInput = new ServiceProviderOperationInput
                {
                    ServiceProviderConfiguration = new ServiceProviderConfiguration(serviceProviderId: "/serviceProviders/mq", operationId: "pollAvailable", connectionName: connectionId),
                    Parameters = serviceProviderParameters
                };
                return new ServiceProviderBodyTrigger<PollAvailableOutput, PollAvailableTriggerConfiguration>(serviceProviderInput, isPolling: true);
            });
        }

        [ConnectorOperation(Type = ConnectorType.ServiceProvider, ConnectorName = "mq")]
        public IBodyWorkflowTrigger<PollBrowseMessagesOutput, PollBrowseMessagesTriggerConfiguration> PollBrowseMessages(Expression<Func<string>> queueName, Expression<Func<bool>> includeInfo, Expression<Func<PollBrowseMessagesInputGetMessageOptionsType>> getMessageOptions = null)
        {
            var __workflow_queueName = WorkflowExpression.Compile(queueName, nameof(queueName), required: true);
            var __workflow_includeInfo = WorkflowExpression.Compile(includeInfo, nameof(includeInfo), required: true);
            var __workflow_getMessageOptions = WorkflowExpression.Compile(getMessageOptions, nameof(getMessageOptions), required: false);
            return new DeferredBodyTrigger<PollBrowseMessagesOutput, PollBrowseMessagesTriggerConfiguration>(() =>
            {
                var serviceProviderParameters = new JObject();
                serviceProviderParameters["queueName"] = ExpressionConverter.ConvertO(__workflow_queueName);
                serviceProviderParameters["includeInfo"] = ExpressionConverter.ConvertO(__workflow_includeInfo);
                if (__workflow_getMessageOptions != null)
                {
                    serviceProviderParameters["getMessageOptions"] = ExpressionConverter.ConvertO(__workflow_getMessageOptions);
                }

                var serviceProviderInput = new ServiceProviderOperationInput
                {
                    ServiceProviderConfiguration = new ServiceProviderConfiguration(serviceProviderId: "/serviceProviders/mq", operationId: "pollBrowseMessages", connectionName: connectionId),
                    Parameters = serviceProviderParameters
                };
                return new ServiceProviderBodyTrigger<PollBrowseMessagesOutput, PollBrowseMessagesTriggerConfiguration>(serviceProviderInput);
            });
        }

        [ConnectorOperation(Type = ConnectorType.ServiceProvider, ConnectorName = "mq")]
        public IBodyWorkflowTrigger<PollMessagesOutput, PollMessagesTriggerConfiguration> PollMessages(Expression<Func<string>> queueName, Expression<Func<bool>> includeInfo, Expression<Func<PollMessagesInputGetMessageOptionsType>> getMessageOptions = null)
        {
            var __workflow_queueName = WorkflowExpression.Compile(queueName, nameof(queueName), required: true);
            var __workflow_includeInfo = WorkflowExpression.Compile(includeInfo, nameof(includeInfo), required: true);
            var __workflow_getMessageOptions = WorkflowExpression.Compile(getMessageOptions, nameof(getMessageOptions), required: false);
            return new DeferredBodyTrigger<PollMessagesOutput, PollMessagesTriggerConfiguration>(() =>
            {
                var serviceProviderParameters = new JObject();
                serviceProviderParameters["queueName"] = ExpressionConverter.ConvertO(__workflow_queueName);
                serviceProviderParameters["includeInfo"] = ExpressionConverter.ConvertO(__workflow_includeInfo);
                if (__workflow_getMessageOptions != null)
                {
                    serviceProviderParameters["getMessageOptions"] = ExpressionConverter.ConvertO(__workflow_getMessageOptions);
                }

                var serviceProviderInput = new ServiceProviderOperationInput
                {
                    ServiceProviderConfiguration = new ServiceProviderConfiguration(serviceProviderId: "/serviceProviders/mq", operationId: "pollMessages", connectionName: connectionId),
                    Parameters = serviceProviderParameters
                };
                return new ServiceProviderBodyTrigger<PollMessagesOutput, PollMessagesTriggerConfiguration>(serviceProviderInput, isPolling: true);
            });
        }
    }

    public sealed class PollAvailableTriggerConfiguration : IRetryPolicyConfiguration, ISecureInputsConfiguration, ISecureOutputsConfiguration, IRecurrenceConfiguration
    {
        RetryPolicy IRetryPolicyConfiguration.RetryPolicy { get; set; }

        bool ISecureInputsConfiguration.SecureInputs { get; set; }

        bool ISecureOutputsConfiguration.SecureOutputs { get; set; }

        FlowRecurrence IRecurrenceConfiguration.Recurrence { get; set; }
    }

    public sealed class PollBrowseMessagesTriggerConfiguration : IRetryPolicyConfiguration, ISecureInputsConfiguration, ISecureOutputsConfiguration
    {
        RetryPolicy IRetryPolicyConfiguration.RetryPolicy { get; set; }

        bool ISecureInputsConfiguration.SecureInputs { get; set; }

        bool ISecureOutputsConfiguration.SecureOutputs { get; set; }
    }

    public sealed class PollMessagesTriggerConfiguration : IRetryPolicyConfiguration, ISecureInputsConfiguration, ISecureOutputsConfiguration, IRecurrenceConfiguration
    {
        RetryPolicy IRetryPolicyConfiguration.RetryPolicy { get; set; }

        bool ISecureInputsConfiguration.SecureInputs { get; set; }

        bool ISecureOutputsConfiguration.SecureOutputs { get; set; }

        FlowRecurrence IRecurrenceConfiguration.Recurrence { get; set; }
    }

    public class PollAvailableOutput
    {
        [JsonProperty("queueName")]
        public string QueueName { get; set; }

        [JsonProperty("reasonCode")]
        public int ReasonCode { get; set; }

        [JsonProperty("reasonCodeDescription")]
        public string ReasonCodeDescription { get; set; }

        [JsonProperty("timestamp")]
        public string Timestamp { get; set; }
    }

    public class PollBrowseMessagesOutput
    {
        [JsonProperty("connectionId")]
        public string ConnectionId { get; set; }

        [JsonProperty("queueName")]
        public string QueueName { get; set; }

        [JsonProperty("reasonCode")]
        public int ReasonCode { get; set; }

        [JsonProperty("reasonCodeDescription")]
        public string ReasonCodeDescription { get; set; }

        [JsonProperty("count")]
        public int Count { get; set; }

        [JsonProperty("timestamp")]
        public string Timestamp { get; set; }

        [JsonProperty("messages")]
        public PollBrowseMessagesOutputMessagesTypeItem[] Messages { get; set; }
    }

    public class PollBrowseMessagesOutputMessagesTypeItem
    {
        [JsonProperty("uniqueId")]
        public string UniqueId { get; set; }

        [JsonProperty("contentData")]
        public string ContentData { get; set; }

        [JsonProperty("binaryContentData")]
        public JToken BinaryContentData { get; set; }

        [JsonProperty("report")]
        public PollBrowseMessagesOutputMessagesTypeItemReportType Report { get; set; }

        [JsonProperty("messageType")]
        public PollBrowseMessagesOutputMessagesTypeItemMessageTypeType MessageType { get; set; }

        [JsonProperty("expiry")]
        public int Expiry { get; set; }

        [JsonProperty("encoding")]
        public int Encoding { get; set; }

        [JsonProperty("codePage")]
        public int CodePage { get; set; }

        [JsonProperty("format")]
        public string Format { get; set; }

        [JsonProperty("priority")]
        public PollBrowseMessagesOutputMessagesTypeItemPriorityType Priority { get; set; }

        [JsonProperty("persistence")]
        public PollBrowseMessagesOutputMessagesTypeItemPersistenceType Persistence { get; set; }

        [JsonProperty("messageId")]
        public string MessageId { get; set; }

        [JsonProperty("correlationId")]
        public string CorrelationId { get; set; }

        [JsonProperty("replyToQueue")]
        public string ReplyToQueue { get; set; }

        [JsonProperty("replyToQueueManager")]
        public string ReplyToQueueManager { get; set; }

        [JsonProperty("userIdentifier")]
        public string UserIdentifier { get; set; }

        [JsonProperty("accountingToken")]
        public string AccountingToken { get; set; }

        [JsonProperty("applicationIdData")]
        public string ApplicationIdData { get; set; }

        [JsonProperty("putApplicationType")]
        public string PutApplicationType { get; set; }

        [JsonProperty("putApplicationName")]
        public string PutApplicationName { get; set; }

        [JsonProperty("putDate")]
        public string PutDate { get; set; }

        [JsonProperty("putTime")]
        public string PutTime { get; set; }

        [JsonProperty("applicationOriginData")]
        public string ApplicationOriginData { get; set; }

        [JsonProperty("groupId")]
        public string GroupId { get; set; }

        [JsonProperty("sequenceNumber")]
        public int SequenceNumber { get; set; }

        [JsonProperty("offset")]
        public int Offset { get; set; }

        [JsonProperty("flags")]
        public PollBrowseMessagesOutputMessagesTypeItemFlagsType Flags { get; set; }

        [JsonProperty("originalLength")]
        public int OriginalLength { get; set; }
        public string OriginalConnectionId { get; set; }

        [JsonProperty("originalQueueManagerName")]
        public string OriginalQueueManagerName { get; set; }

        [JsonProperty("originalQueueName")]
        public string OriginalQueueName { get; set; }

        [JsonProperty("cicsBridgeHeader")]
        public JToken CicsBridgeHeader { get; set; }

        [JsonProperty("imsBridgeHeader")]
        public JToken ImsBridgeHeader { get; set; }

        [JsonProperty("ruleAndFormattingVersion2Header")]
        public JToken RuleAndFormattingVersion2Header { get; set; }
    }

    [JsonConverter(typeof(StringEnumConverter))]
    public enum PollBrowseMessagesOutputMessagesTypeItemReportType
    {
        None,
        [EnumMember(Value = "Pass Message ID")]
        PassMessageId,
        [EnumMember(Value = "Pass Correlator ID")]
        PassCorrelatorId,
        [EnumMember(Value = "Pass Discard and Expiry")]
        PassDiscardAndExpiry,
        [EnumMember(Value = "Discard Message")]
        DiscardMessage
    }

    [JsonConverter(typeof(StringEnumConverter))]
    public enum PollBrowseMessagesOutputMessagesTypeItemMessageTypeType
    {
        Datagram,
        Request,
        Reply
    }

    [JsonConverter(typeof(StringEnumConverter))]
    public enum PollBrowseMessagesOutputMessagesTypeItemPriorityType
    {
        [EnumMember(Value = "As Published")]
        AsPublished,
        [EnumMember(Value = "As Queue Defined")]
        AsQueueDefined,
        [EnumMember(Value = "As Parent")]
        AsParent
    }

    [JsonConverter(typeof(StringEnumConverter))]
    public enum PollBrowseMessagesOutputMessagesTypeItemPersistenceType
    {
        None,
        Persistent,
        [EnumMember(Value = "As Queue Defined")]
        AsQueueDefined
    }

    [JsonConverter(typeof(StringEnumConverter))]
    public enum PollBrowseMessagesOutputMessagesTypeItemFlagsType
    {
        None,
        [EnumMember(Value = "Segmentation Inhibited")]
        SegmentationInhibited,
        [EnumMember(Value = "Segmentation Allowed")]
        SegmentationAllowed,
        Segment,
        [EnumMember(Value = "Last Segment")]
        LastSegment,
        [EnumMember(Value = "Message In Group")]
        MessageInGroup,
        [EnumMember(Value = "Last Message In Group")]
        LastMessageInGroup
    }

    public class PollBrowseMessagesInputGetMessageOptionsType
    {
        [JsonProperty("format")]
        public PollBrowseMessagesInputGetMessageOptionsTypeFormatType? Format { get; set; }

        [JsonProperty("maximumMessagesInBatch")]
        public int? MaximumMessagesInBatch { get; set; }

        [JsonProperty("maximumBatchSizeInMB")]
        public int? MaximumBatchSizeInMB { get; set; }

        [JsonProperty("waitIntervalInSeconds")]
        public int? WaitIntervalInSeconds { get; set; }

        [JsonProperty("browseLockedTimeoutInSeconds")]
        public int? BrowseLockedTimeoutInSeconds { get; set; }

        [JsonProperty("pollingIntervalInSeconds")]
        public int? PollingIntervalInSeconds { get; set; }
    }

    [JsonConverter(typeof(StringEnumConverter))]
    public enum PollBrowseMessagesInputGetMessageOptionsTypeFormatType
    {
        String,
        Binary
    }

    public class PollMessagesOutput
    {
        [JsonProperty("queueName")]
        public string QueueName { get; set; }

        [JsonProperty("reasonCode")]
        public int ReasonCode { get; set; }

        [JsonProperty("reasonCodeDescription")]
        public string ReasonCodeDescription { get; set; }

        [JsonProperty("count")]
        public int Count { get; set; }

        [JsonProperty("timestamp")]
        public string Timestamp { get; set; }

        [JsonProperty("messages")]
        public PollMessagesOutputMessagesTypeItem[] Messages { get; set; }
    }

    public class PollMessagesOutputMessagesTypeItem
    {
        [JsonProperty("uniqueId")]
        public string UniqueId { get; set; }

        [JsonProperty("contentData")]
        public string ContentData { get; set; }

        [JsonProperty("binaryContentData")]
        public JToken BinaryContentData { get; set; }

        [JsonProperty("report")]
        public PollMessagesOutputMessagesTypeItemReportType Report { get; set; }

        [JsonProperty("messageType")]
        public PollMessagesOutputMessagesTypeItemMessageTypeType MessageType { get; set; }

        [JsonProperty("expiry")]
        public int Expiry { get; set; }

        [JsonProperty("encoding")]
        public int Encoding { get; set; }

        [JsonProperty("codePage")]
        public int CodePage { get; set; }

        [JsonProperty("format")]
        public string Format { get; set; }

        [JsonProperty("priority")]
        public PollMessagesOutputMessagesTypeItemPriorityType Priority { get; set; }

        [JsonProperty("persistence")]
        public PollMessagesOutputMessagesTypeItemPersistenceType Persistence { get; set; }

        [JsonProperty("messageId")]
        public string MessageId { get; set; }

        [JsonProperty("correlationId")]
        public string CorrelationId { get; set; }

        [JsonProperty("replyToQueue")]
        public string ReplyToQueue { get; set; }

        [JsonProperty("replyToQueueManager")]
        public string ReplyToQueueManager { get; set; }

        [JsonProperty("userIdentifier")]
        public string UserIdentifier { get; set; }

        [JsonProperty("accountingToken")]
        public string AccountingToken { get; set; }

        [JsonProperty("applicationIdData")]
        public string ApplicationIdData { get; set; }

        [JsonProperty("putApplicationType")]
        public string PutApplicationType { get; set; }

        [JsonProperty("putApplicationName")]
        public string PutApplicationName { get; set; }

        [JsonProperty("putDate")]
        public string PutDate { get; set; }

        [JsonProperty("putTime")]
        public string PutTime { get; set; }

        [JsonProperty("applicationOriginData")]
        public string ApplicationOriginData { get; set; }

        [JsonProperty("groupId")]
        public string GroupId { get; set; }

        [JsonProperty("sequenceNumber")]
        public int SequenceNumber { get; set; }

        [JsonProperty("offset")]
        public int Offset { get; set; }

        [JsonProperty("flags")]
        public PollMessagesOutputMessagesTypeItemFlagsType Flags { get; set; }

        [JsonProperty("originalLength")]
        public int OriginalLength { get; set; }
        public string OriginalConnectionId { get; set; }

        [JsonProperty("originalQueueManagerName")]
        public string OriginalQueueManagerName { get; set; }

        [JsonProperty("originalQueueName")]
        public string OriginalQueueName { get; set; }

        [JsonProperty("cicsBridgeHeader")]
        public JToken CicsBridgeHeader { get; set; }

        [JsonProperty("imsBridgeHeader")]
        public JToken ImsBridgeHeader { get; set; }

        [JsonProperty("ruleAndFormattingVersion2Header")]
        public JToken RuleAndFormattingVersion2Header { get; set; }
    }

    [JsonConverter(typeof(StringEnumConverter))]
    public enum PollMessagesOutputMessagesTypeItemReportType
    {
        None,
        [EnumMember(Value = "Pass Message ID")]
        PassMessageId,
        [EnumMember(Value = "Pass Correlator ID")]
        PassCorrelatorId,
        [EnumMember(Value = "Pass Discard and Expiry")]
        PassDiscardAndExpiry,
        [EnumMember(Value = "Discard Message")]
        DiscardMessage
    }

    [JsonConverter(typeof(StringEnumConverter))]
    public enum PollMessagesOutputMessagesTypeItemMessageTypeType
    {
        Datagram,
        Request,
        Reply
    }

    [JsonConverter(typeof(StringEnumConverter))]
    public enum PollMessagesOutputMessagesTypeItemPriorityType
    {
        [EnumMember(Value = "As Published")]
        AsPublished,
        [EnumMember(Value = "As Queue Defined")]
        AsQueueDefined,
        [EnumMember(Value = "As Parent")]
        AsParent
    }

    [JsonConverter(typeof(StringEnumConverter))]
    public enum PollMessagesOutputMessagesTypeItemPersistenceType
    {
        None,
        Persistent,
        [EnumMember(Value = "As Queue Defined")]
        AsQueueDefined
    }

    [JsonConverter(typeof(StringEnumConverter))]
    public enum PollMessagesOutputMessagesTypeItemFlagsType
    {
        None,
        [EnumMember(Value = "Segmentation Inhibited")]
        SegmentationInhibited,
        [EnumMember(Value = "Segmentation Allowed")]
        SegmentationAllowed,
        Segment,
        [EnumMember(Value = "Last Segment")]
        LastSegment,
        [EnumMember(Value = "Message In Group")]
        MessageInGroup,
        [EnumMember(Value = "Last Message In Group")]
        LastMessageInGroup
    }

    public class PollMessagesInputGetMessageOptionsType
    {
        [JsonProperty("format")]
        public PollMessagesInputGetMessageOptionsTypeFormatType? Format { get; set; }

        [JsonProperty("maximumMessagesInBatch")]
        public int? MaximumMessagesInBatch { get; set; }

        [JsonProperty("maximumBatchSizeInMB")]
        public int? MaximumBatchSizeInMB { get; set; }

        [JsonProperty("waitIntervalInSeconds")]
        public int? WaitIntervalInSeconds { get; set; }

        [JsonProperty("maximizeThroughput")]
        public bool? MaximizeThroughput { get; set; }
    }

    [JsonConverter(typeof(StringEnumConverter))]
    public enum PollMessagesInputGetMessageOptionsTypeFormatType
    {
        String,
        Binary
    }

    public class BrowseMessageOutput
    {
        [JsonProperty("connectionId")]
        public string ConnectionId { get; set; }

        [JsonProperty("queueName")]
        public string QueueName { get; set; }

        [JsonProperty("count")]
        public int Count { get; set; }

        [JsonProperty("reasonCode")]
        public int ReasonCode { get; set; }

        [JsonProperty("reasonCodeDescription")]
        public string ReasonCodeDescription { get; set; }

        [JsonProperty("timestamp")]
        public string Timestamp { get; set; }

        [JsonProperty("message")]
        public BrowseMessageOutputMessageType Message { get; set; }
    }

    public class BrowseMessageOutputMessageType
    {
        [JsonProperty("uniqueId")]
        public string UniqueId { get; set; }

        [JsonProperty("contentData")]
        public string ContentData { get; set; }

        [JsonProperty("binaryContentData")]
        public JToken BinaryContentData { get; set; }

        [JsonProperty("report")]
        public BrowseMessageOutputMessageTypeReportType Report { get; set; }

        [JsonProperty("messageType")]
        public BrowseMessageOutputMessageTypeMessageTypeType MessageType { get; set; }

        [JsonProperty("expiry")]
        public int Expiry { get; set; }

        [JsonProperty("encoding")]
        public int Encoding { get; set; }

        [JsonProperty("codePage")]
        public int CodePage { get; set; }

        [JsonProperty("format")]
        public string Format { get; set; }

        [JsonProperty("priority")]
        public BrowseMessageOutputMessageTypePriorityType Priority { get; set; }

        [JsonProperty("persistence")]
        public BrowseMessageOutputMessageTypePersistenceType Persistence { get; set; }

        [JsonProperty("messageId")]
        public string MessageId { get; set; }

        [JsonProperty("correlationId")]
        public string CorrelationId { get; set; }

        [JsonProperty("replyToQueue")]
        public string ReplyToQueue { get; set; }

        [JsonProperty("replyToQueueManager")]
        public string ReplyToQueueManager { get; set; }

        [JsonProperty("userIdentifier")]
        public string UserIdentifier { get; set; }

        [JsonProperty("accountingToken")]
        public string AccountingToken { get; set; }

        [JsonProperty("applicationIdData")]
        public string ApplicationIdData { get; set; }

        [JsonProperty("putApplicationType")]
        public string PutApplicationType { get; set; }

        [JsonProperty("putApplicationName")]
        public string PutApplicationName { get; set; }

        [JsonProperty("putDate")]
        public string PutDate { get; set; }

        [JsonProperty("putTime")]
        public string PutTime { get; set; }

        [JsonProperty("applicationOriginData")]
        public string ApplicationOriginData { get; set; }

        [JsonProperty("groupId")]
        public string GroupId { get; set; }

        [JsonProperty("sequenceNumber")]
        public int SequenceNumber { get; set; }

        [JsonProperty("offset")]
        public int Offset { get; set; }

        [JsonProperty("flags")]
        public BrowseMessageOutputMessageTypeFlagsType Flags { get; set; }

        [JsonProperty("originalLength")]
        public int OriginalLength { get; set; }
        public string OriginalConnectionId { get; set; }

        [JsonProperty("originalQueueManagerName")]
        public string OriginalQueueManagerName { get; set; }

        [JsonProperty("originalQueueName")]
        public string OriginalQueueName { get; set; }

        [JsonProperty("cicsBridgeHeader")]
        public JToken CicsBridgeHeader { get; set; }

        [JsonProperty("imsBridgeHeader")]
        public JToken ImsBridgeHeader { get; set; }

        [JsonProperty("ruleAndFormattingVersion2Header")]
        public JToken RuleAndFormattingVersion2Header { get; set; }
    }

    [JsonConverter(typeof(StringEnumConverter))]
    public enum BrowseMessageOutputMessageTypeReportType
    {
        None,
        [EnumMember(Value = "Pass Message ID")]
        PassMessageId,
        [EnumMember(Value = "Pass Correlator ID")]
        PassCorrelatorId,
        [EnumMember(Value = "Pass Discard and Expiry")]
        PassDiscardAndExpiry,
        [EnumMember(Value = "Discard Message")]
        DiscardMessage
    }

    [JsonConverter(typeof(StringEnumConverter))]
    public enum BrowseMessageOutputMessageTypeMessageTypeType
    {
        Datagram,
        Request,
        Reply
    }

    [JsonConverter(typeof(StringEnumConverter))]
    public enum BrowseMessageOutputMessageTypePriorityType
    {
        [EnumMember(Value = "As Published")]
        AsPublished,
        [EnumMember(Value = "As Queue Defined")]
        AsQueueDefined,
        [EnumMember(Value = "As Parent")]
        AsParent
    }

    [JsonConverter(typeof(StringEnumConverter))]
    public enum BrowseMessageOutputMessageTypePersistenceType
    {
        None,
        Persistent,
        [EnumMember(Value = "As Queue Defined")]
        AsQueueDefined
    }

    [JsonConverter(typeof(StringEnumConverter))]
    public enum BrowseMessageOutputMessageTypeFlagsType
    {
        None,
        [EnumMember(Value = "Segmentation Inhibited")]
        SegmentationInhibited,
        [EnumMember(Value = "Segmentation Allowed")]
        SegmentationAllowed,
        Segment,
        [EnumMember(Value = "Last Segment")]
        LastSegment,
        [EnumMember(Value = "Message In Group")]
        MessageInGroup,
        [EnumMember(Value = "Last Message In Group")]
        LastMessageInGroup
    }

    public class BrowseMessageInputGetMessageOptionsType
    {
        [JsonProperty("format")]
        public BrowseMessageInputGetMessageOptionsTypeFormatType? Format { get; set; }

        [JsonProperty("messageId")]
        public global::Microsoft.Azure.Workflows.Sdk.WorkflowBinaryContent MessageId { get; set; }

        [JsonProperty("correlationId")]
        public global::Microsoft.Azure.Workflows.Sdk.WorkflowBinaryContent CorrelationId { get; set; }

        [JsonProperty("waitIntervalInSeconds")]
        public int? WaitIntervalInSeconds { get; set; }

        [JsonProperty("browseLockedTimeoutInSeconds")]
        public int? BrowseLockedTimeoutInSeconds { get; set; }
    }

    [JsonConverter(typeof(StringEnumConverter))]
    public enum BrowseMessageInputGetMessageOptionsTypeFormatType
    {
        String,
        Binary
    }

    public class BrowseBatchOutput
    {
        [JsonProperty("connectionId")]
        public string ConnectionId { get; set; }

        [JsonProperty("queueName")]
        public string QueueName { get; set; }

        [JsonProperty("reasonCode")]
        public int ReasonCode { get; set; }

        [JsonProperty("reasonCodeDescription")]
        public string ReasonCodeDescription { get; set; }

        [JsonProperty("count")]
        public int Count { get; set; }

        [JsonProperty("timestamp")]
        public string Timestamp { get; set; }

        [JsonProperty("messages")]
        public BrowseBatchOutputMessagesTypeItem[] Messages { get; set; }
    }

    public class BrowseBatchOutputMessagesTypeItem
    {
        [JsonProperty("uniqueId")]
        public string UniqueId { get; set; }

        [JsonProperty("contentData")]
        public string ContentData { get; set; }

        [JsonProperty("binaryContentData")]
        public JToken BinaryContentData { get; set; }

        [JsonProperty("report")]
        public BrowseBatchOutputMessagesTypeItemReportType Report { get; set; }

        [JsonProperty("messageType")]
        public BrowseBatchOutputMessagesTypeItemMessageTypeType MessageType { get; set; }

        [JsonProperty("expiry")]
        public int Expiry { get; set; }

        [JsonProperty("encoding")]
        public int Encoding { get; set; }

        [JsonProperty("codePage")]
        public int CodePage { get; set; }

        [JsonProperty("format")]
        public string Format { get; set; }

        [JsonProperty("priority")]
        public BrowseBatchOutputMessagesTypeItemPriorityType Priority { get; set; }

        [JsonProperty("persistence")]
        public BrowseBatchOutputMessagesTypeItemPersistenceType Persistence { get; set; }

        [JsonProperty("messageId")]
        public string MessageId { get; set; }

        [JsonProperty("correlationId")]
        public string CorrelationId { get; set; }

        [JsonProperty("replyToQueue")]
        public string ReplyToQueue { get; set; }

        [JsonProperty("replyToQueueManager")]
        public string ReplyToQueueManager { get; set; }

        [JsonProperty("userIdentifier")]
        public string UserIdentifier { get; set; }

        [JsonProperty("accountingToken")]
        public string AccountingToken { get; set; }

        [JsonProperty("applicationIdData")]
        public string ApplicationIdData { get; set; }

        [JsonProperty("putApplicationType")]
        public string PutApplicationType { get; set; }

        [JsonProperty("putApplicationName")]
        public string PutApplicationName { get; set; }

        [JsonProperty("putDate")]
        public string PutDate { get; set; }

        [JsonProperty("putTime")]
        public string PutTime { get; set; }

        [JsonProperty("applicationOriginData")]
        public string ApplicationOriginData { get; set; }

        [JsonProperty("groupId")]
        public string GroupId { get; set; }

        [JsonProperty("sequenceNumber")]
        public int SequenceNumber { get; set; }

        [JsonProperty("offset")]
        public int Offset { get; set; }

        [JsonProperty("flags")]
        public BrowseBatchOutputMessagesTypeItemFlagsType Flags { get; set; }

        [JsonProperty("originalLength")]
        public int OriginalLength { get; set; }
        public string OriginalConnectionId { get; set; }

        [JsonProperty("originalQueueManagerName")]
        public string OriginalQueueManagerName { get; set; }

        [JsonProperty("originalQueueName")]
        public string OriginalQueueName { get; set; }

        [JsonProperty("cicsBridgeHeader")]
        public JToken CicsBridgeHeader { get; set; }

        [JsonProperty("imsBridgeHeader")]
        public JToken ImsBridgeHeader { get; set; }

        [JsonProperty("ruleAndFormattingVersion2Header")]
        public JToken RuleAndFormattingVersion2Header { get; set; }
    }

    [JsonConverter(typeof(StringEnumConverter))]
    public enum BrowseBatchOutputMessagesTypeItemReportType
    {
        None,
        [EnumMember(Value = "Pass Message ID")]
        PassMessageId,
        [EnumMember(Value = "Pass Correlator ID")]
        PassCorrelatorId,
        [EnumMember(Value = "Pass Discard and Expiry")]
        PassDiscardAndExpiry,
        [EnumMember(Value = "Discard Message")]
        DiscardMessage
    }

    [JsonConverter(typeof(StringEnumConverter))]
    public enum BrowseBatchOutputMessagesTypeItemMessageTypeType
    {
        Datagram,
        Request,
        Reply
    }

    [JsonConverter(typeof(StringEnumConverter))]
    public enum BrowseBatchOutputMessagesTypeItemPriorityType
    {
        [EnumMember(Value = "As Published")]
        AsPublished,
        [EnumMember(Value = "As Queue Defined")]
        AsQueueDefined,
        [EnumMember(Value = "As Parent")]
        AsParent
    }

    [JsonConverter(typeof(StringEnumConverter))]
    public enum BrowseBatchOutputMessagesTypeItemPersistenceType
    {
        None,
        Persistent,
        [EnumMember(Value = "As Queue Defined")]
        AsQueueDefined
    }

    [JsonConverter(typeof(StringEnumConverter))]
    public enum BrowseBatchOutputMessagesTypeItemFlagsType
    {
        None,
        [EnumMember(Value = "Segmentation Inhibited")]
        SegmentationInhibited,
        [EnumMember(Value = "Segmentation Allowed")]
        SegmentationAllowed,
        Segment,
        [EnumMember(Value = "Last Segment")]
        LastSegment,
        [EnumMember(Value = "Message In Group")]
        MessageInGroup,
        [EnumMember(Value = "Last Message In Group")]
        LastMessageInGroup
    }

    public class BrowseBatchInputGetMessageOptionsType
    {
        [JsonProperty("format")]
        public BrowseBatchInputGetMessageOptionsTypeFormatType? Format { get; set; }

        [JsonProperty("maximumMessagesInBatch")]
        public int? MaximumMessagesInBatch { get; set; }

        [JsonProperty("maximumBatchSizeInMB")]
        public int? MaximumBatchSizeInMB { get; set; }

        [JsonProperty("waitIntervalInSeconds")]
        public int? WaitIntervalInSeconds { get; set; }

        [JsonProperty("browseLockedTimeoutInSeconds")]
        public int? BrowseLockedTimeoutInSeconds { get; set; }
    }

    [JsonConverter(typeof(StringEnumConverter))]
    public enum BrowseBatchInputGetMessageOptionsTypeFormatType
    {
        String,
        Binary
    }

    public class ReceiveMessageOutput
    {
        [JsonProperty("queueName")]
        public string QueueName { get; set; }

        [JsonProperty("count")]
        public int Count { get; set; }

        [JsonProperty("reasonCode")]
        public int ReasonCode { get; set; }

        [JsonProperty("reasonCodeDescription")]
        public string ReasonCodeDescription { get; set; }

        [JsonProperty("timestamp")]
        public string Timestamp { get; set; }

        [JsonProperty("message")]
        public ReceiveMessageOutputMessageType Message { get; set; }
    }

    public class ReceiveMessageOutputMessageType
    {
        [JsonProperty("uniqueId")]
        public string UniqueId { get; set; }

        [JsonProperty("contentData")]
        public string ContentData { get; set; }

        [JsonProperty("binaryContentData")]
        public JToken BinaryContentData { get; set; }

        [JsonProperty("report")]
        public ReceiveMessageOutputMessageTypeReportType Report { get; set; }

        [JsonProperty("messageType")]
        public ReceiveMessageOutputMessageTypeMessageTypeType MessageType { get; set; }

        [JsonProperty("expiry")]
        public int Expiry { get; set; }

        [JsonProperty("encoding")]
        public int Encoding { get; set; }

        [JsonProperty("codePage")]
        public int CodePage { get; set; }

        [JsonProperty("format")]
        public string Format { get; set; }

        [JsonProperty("priority")]
        public ReceiveMessageOutputMessageTypePriorityType Priority { get; set; }

        [JsonProperty("persistence")]
        public ReceiveMessageOutputMessageTypePersistenceType Persistence { get; set; }

        [JsonProperty("messageId")]
        public string MessageId { get; set; }

        [JsonProperty("correlationId")]
        public string CorrelationId { get; set; }

        [JsonProperty("replyToQueue")]
        public string ReplyToQueue { get; set; }

        [JsonProperty("replyToQueueManager")]
        public string ReplyToQueueManager { get; set; }

        [JsonProperty("userIdentifier")]
        public string UserIdentifier { get; set; }

        [JsonProperty("accountingToken")]
        public string AccountingToken { get; set; }

        [JsonProperty("applicationIdData")]
        public string ApplicationIdData { get; set; }

        [JsonProperty("putApplicationType")]
        public string PutApplicationType { get; set; }

        [JsonProperty("putApplicationName")]
        public string PutApplicationName { get; set; }

        [JsonProperty("putDate")]
        public string PutDate { get; set; }

        [JsonProperty("putTime")]
        public string PutTime { get; set; }

        [JsonProperty("applicationOriginData")]
        public string ApplicationOriginData { get; set; }

        [JsonProperty("groupId")]
        public string GroupId { get; set; }

        [JsonProperty("sequenceNumber")]
        public int SequenceNumber { get; set; }

        [JsonProperty("offset")]
        public int Offset { get; set; }

        [JsonProperty("flags")]
        public ReceiveMessageOutputMessageTypeFlagsType Flags { get; set; }

        [JsonProperty("originalLength")]
        public int OriginalLength { get; set; }
        public string OriginalConnectionId { get; set; }

        [JsonProperty("originalQueueManagerName")]
        public string OriginalQueueManagerName { get; set; }

        [JsonProperty("originalQueueName")]
        public string OriginalQueueName { get; set; }

        [JsonProperty("cicsBridgeHeader")]
        public JToken CicsBridgeHeader { get; set; }

        [JsonProperty("imsBridgeHeader")]
        public JToken ImsBridgeHeader { get; set; }

        [JsonProperty("ruleAndFormattingVersion2Header")]
        public JToken RuleAndFormattingVersion2Header { get; set; }
    }

    [JsonConverter(typeof(StringEnumConverter))]
    public enum ReceiveMessageOutputMessageTypeReportType
    {
        None,
        [EnumMember(Value = "Pass Message ID")]
        PassMessageId,
        [EnumMember(Value = "Pass Correlator ID")]
        PassCorrelatorId,
        [EnumMember(Value = "Pass Discard and Expiry")]
        PassDiscardAndExpiry,
        [EnumMember(Value = "Discard Message")]
        DiscardMessage
    }

    [JsonConverter(typeof(StringEnumConverter))]
    public enum ReceiveMessageOutputMessageTypeMessageTypeType
    {
        Datagram,
        Request,
        Reply
    }

    [JsonConverter(typeof(StringEnumConverter))]
    public enum ReceiveMessageOutputMessageTypePriorityType
    {
        [EnumMember(Value = "As Published")]
        AsPublished,
        [EnumMember(Value = "As Queue Defined")]
        AsQueueDefined,
        [EnumMember(Value = "As Parent")]
        AsParent
    }

    [JsonConverter(typeof(StringEnumConverter))]
    public enum ReceiveMessageOutputMessageTypePersistenceType
    {
        None,
        Persistent,
        [EnumMember(Value = "As Queue Defined")]
        AsQueueDefined
    }

    [JsonConverter(typeof(StringEnumConverter))]
    public enum ReceiveMessageOutputMessageTypeFlagsType
    {
        None,
        [EnumMember(Value = "Segmentation Inhibited")]
        SegmentationInhibited,
        [EnumMember(Value = "Segmentation Allowed")]
        SegmentationAllowed,
        Segment,
        [EnumMember(Value = "Last Segment")]
        LastSegment,
        [EnumMember(Value = "Message In Group")]
        MessageInGroup,
        [EnumMember(Value = "Last Message In Group")]
        LastMessageInGroup
    }

    public class ReceiveMessageInputGetMessageOptionsType
    {
        [JsonProperty("format")]
        public ReceiveMessageInputGetMessageOptionsTypeFormatType? Format { get; set; }

        [JsonProperty("messageId")]
        public global::Microsoft.Azure.Workflows.Sdk.WorkflowBinaryContent MessageId { get; set; }

        [JsonProperty("correlationId")]
        public global::Microsoft.Azure.Workflows.Sdk.WorkflowBinaryContent CorrelationId { get; set; }

        [JsonProperty("waitIntervalInSeconds")]
        public int? WaitIntervalInSeconds { get; set; }
    }

    [JsonConverter(typeof(StringEnumConverter))]
    public enum ReceiveMessageInputGetMessageOptionsTypeFormatType
    {
        String,
        Binary
    }

    public class ReceiveBatchOutput
    {
        [JsonProperty("queueName")]
        public string QueueName { get; set; }

        [JsonProperty("reasonCode")]
        public int ReasonCode { get; set; }

        [JsonProperty("reasonCodeDescription")]
        public string ReasonCodeDescription { get; set; }

        [JsonProperty("count")]
        public int Count { get; set; }

        [JsonProperty("timestamp")]
        public string Timestamp { get; set; }

        [JsonProperty("messages")]
        public ReceiveBatchOutputMessagesTypeItem[] Messages { get; set; }
    }

    public class ReceiveBatchOutputMessagesTypeItem
    {
        [JsonProperty("uniqueId")]
        public string UniqueId { get; set; }

        [JsonProperty("contentData")]
        public string ContentData { get; set; }

        [JsonProperty("binaryContentData")]
        public JToken BinaryContentData { get; set; }

        [JsonProperty("report")]
        public ReceiveBatchOutputMessagesTypeItemReportType Report { get; set; }

        [JsonProperty("messageType")]
        public ReceiveBatchOutputMessagesTypeItemMessageTypeType MessageType { get; set; }

        [JsonProperty("expiry")]
        public int Expiry { get; set; }

        [JsonProperty("encoding")]
        public int Encoding { get; set; }

        [JsonProperty("codePage")]
        public int CodePage { get; set; }

        [JsonProperty("format")]
        public string Format { get; set; }

        [JsonProperty("priority")]
        public ReceiveBatchOutputMessagesTypeItemPriorityType Priority { get; set; }

        [JsonProperty("persistence")]
        public ReceiveBatchOutputMessagesTypeItemPersistenceType Persistence { get; set; }

        [JsonProperty("messageId")]
        public string MessageId { get; set; }

        [JsonProperty("correlationId")]
        public string CorrelationId { get; set; }

        [JsonProperty("replyToQueue")]
        public string ReplyToQueue { get; set; }

        [JsonProperty("replyToQueueManager")]
        public string ReplyToQueueManager { get; set; }

        [JsonProperty("userIdentifier")]
        public string UserIdentifier { get; set; }

        [JsonProperty("accountingToken")]
        public string AccountingToken { get; set; }

        [JsonProperty("applicationIdData")]
        public string ApplicationIdData { get; set; }

        [JsonProperty("putApplicationType")]
        public string PutApplicationType { get; set; }

        [JsonProperty("putApplicationName")]
        public string PutApplicationName { get; set; }

        [JsonProperty("putDate")]
        public string PutDate { get; set; }

        [JsonProperty("putTime")]
        public string PutTime { get; set; }

        [JsonProperty("applicationOriginData")]
        public string ApplicationOriginData { get; set; }

        [JsonProperty("groupId")]
        public string GroupId { get; set; }

        [JsonProperty("sequenceNumber")]
        public int SequenceNumber { get; set; }

        [JsonProperty("offset")]
        public int Offset { get; set; }

        [JsonProperty("flags")]
        public ReceiveBatchOutputMessagesTypeItemFlagsType Flags { get; set; }

        [JsonProperty("originalLength")]
        public int OriginalLength { get; set; }
        public string OriginalConnectionId { get; set; }

        [JsonProperty("originalQueueManagerName")]
        public string OriginalQueueManagerName { get; set; }

        [JsonProperty("originalQueueName")]
        public string OriginalQueueName { get; set; }

        [JsonProperty("cicsBridgeHeader")]
        public JToken CicsBridgeHeader { get; set; }

        [JsonProperty("imsBridgeHeader")]
        public JToken ImsBridgeHeader { get; set; }

        [JsonProperty("ruleAndFormattingVersion2Header")]
        public JToken RuleAndFormattingVersion2Header { get; set; }
    }

    [JsonConverter(typeof(StringEnumConverter))]
    public enum ReceiveBatchOutputMessagesTypeItemReportType
    {
        None,
        [EnumMember(Value = "Pass Message ID")]
        PassMessageId,
        [EnumMember(Value = "Pass Correlator ID")]
        PassCorrelatorId,
        [EnumMember(Value = "Pass Discard and Expiry")]
        PassDiscardAndExpiry,
        [EnumMember(Value = "Discard Message")]
        DiscardMessage
    }

    [JsonConverter(typeof(StringEnumConverter))]
    public enum ReceiveBatchOutputMessagesTypeItemMessageTypeType
    {
        Datagram,
        Request,
        Reply
    }

    [JsonConverter(typeof(StringEnumConverter))]
    public enum ReceiveBatchOutputMessagesTypeItemPriorityType
    {
        [EnumMember(Value = "As Published")]
        AsPublished,
        [EnumMember(Value = "As Queue Defined")]
        AsQueueDefined,
        [EnumMember(Value = "As Parent")]
        AsParent
    }

    [JsonConverter(typeof(StringEnumConverter))]
    public enum ReceiveBatchOutputMessagesTypeItemPersistenceType
    {
        None,
        Persistent,
        [EnumMember(Value = "As Queue Defined")]
        AsQueueDefined
    }

    [JsonConverter(typeof(StringEnumConverter))]
    public enum ReceiveBatchOutputMessagesTypeItemFlagsType
    {
        None,
        [EnumMember(Value = "Segmentation Inhibited")]
        SegmentationInhibited,
        [EnumMember(Value = "Segmentation Allowed")]
        SegmentationAllowed,
        Segment,
        [EnumMember(Value = "Last Segment")]
        LastSegment,
        [EnumMember(Value = "Message In Group")]
        MessageInGroup,
        [EnumMember(Value = "Last Message In Group")]
        LastMessageInGroup
    }

    public class ReceiveBatchInputGetMessageOptionsType
    {
        [JsonProperty("format")]
        public ReceiveBatchInputGetMessageOptionsTypeFormatType? Format { get; set; }

        [JsonProperty("maximumMessagesInBatch")]
        public int? MaximumMessagesInBatch { get; set; }

        [JsonProperty("maximumBatchSizeInMB")]
        public int? MaximumBatchSizeInMB { get; set; }

        [JsonProperty("waitIntervalInSeconds")]
        public int? WaitIntervalInSeconds { get; set; }
    }

    [JsonConverter(typeof(StringEnumConverter))]
    public enum ReceiveBatchInputGetMessageOptionsTypeFormatType
    {
        String,
        Binary
    }

    public class SendMessageOutput
    {
        [JsonProperty("queueName")]
        public string QueueName { get; set; }

        [JsonProperty("count")]
        public int Count { get; set; }

        [JsonProperty("reasonCode")]
        public int ReasonCode { get; set; }

        [JsonProperty("reasonCodeDescription")]
        public string ReasonCodeDescription { get; set; }

        [JsonProperty("timestamp")]
        public string Timestamp { get; set; }

        [JsonProperty("message")]
        public JToken Message { get; set; }
    }

    public class SendMessageInputSendMessageOptionsType
    {
        [JsonProperty("messageItem")]
        public JToken MessageItem { get; set; }

        [JsonProperty("binaryContentData")]
        public JToken BinaryContentData { get; set; }

        [JsonProperty("messageType")]
        public SendMessageInputSendMessageOptionsTypeMessageTypeType? MessageType { get; set; }

        [JsonProperty("format")]
        public SendMessageInputSendMessageOptionsTypeFormatType? Format { get; set; }

        [JsonProperty("encoding")]
        public int? Encoding { get; set; }

        [JsonProperty("codePage")]
        public int? CodePage { get; set; }

        [JsonProperty("messageId")]
        public global::Microsoft.Azure.Workflows.Sdk.WorkflowBinaryContent MessageId { get; set; }

        [JsonProperty("correlationId")]
        public global::Microsoft.Azure.Workflows.Sdk.WorkflowBinaryContent CorrelationId { get; set; }

        [JsonProperty("priority")]
        public SendMessageInputSendMessageOptionsTypePriorityType? Priority { get; set; }

        [JsonProperty("persistence")]
        public SendMessageInputSendMessageOptionsTypePersistenceType? Persistence { get; set; }

        [JsonProperty("replyToQueue")]
        public string ReplyToQueue { get; set; }

        [JsonProperty("replyToQueueManager")]
        public string ReplyToQueueManager { get; set; }

        [JsonProperty("report")]
        public SendMessageInputSendMessageOptionsTypeReportType? Report { get; set; }

        [JsonProperty("flags")]
        public SendMessageInputSendMessageOptionsTypeFlagsType? Flags { get; set; }

        [JsonProperty("groupId")]
        public global::Microsoft.Azure.Workflows.Sdk.WorkflowBinaryContent GroupId { get; set; }

        [JsonProperty("putApplicationName")]
        public string PutApplicationName { get; set; }

        [JsonProperty("putApplicationType")]
        public SendMessageInputSendMessageOptionsTypePutApplicationTypeType? PutApplicationType { get; set; }

        [JsonProperty("putDateTime")]
        public string PutDateTime { get; set; }

        [JsonProperty("cicsBridgeHeader")]
        public JToken CicsBridgeHeader { get; set; }

        [JsonProperty("imsBridgeHeader")]
        public JToken ImsBridgeHeader { get; set; }

        [JsonProperty("ruleAndFormattingVersion2Header")]
        public JToken RuleAndFormattingVersion2Header { get; set; }
    }

    [JsonConverter(typeof(StringEnumConverter))]
    public enum SendMessageInputSendMessageOptionsTypeMessageTypeType
    {
        Request,
        Reply,
        Datagram
    }

    [JsonConverter(typeof(StringEnumConverter))]
    public enum SendMessageInputSendMessageOptionsTypeFormatType
    {
        String,
        Binary
    }

    [JsonConverter(typeof(StringEnumConverter))]
    public enum SendMessageInputSendMessageOptionsTypePriorityType
    {
        AsPublished,
        AsParent,
        AsQueueDefined
    }

    [JsonConverter(typeof(StringEnumConverter))]
    public enum SendMessageInputSendMessageOptionsTypePersistenceType
    {
        Persistent,
        AsQueueDefinition,
        AsParent
    }

    [JsonConverter(typeof(StringEnumConverter))]
    public enum SendMessageInputSendMessageOptionsTypeReportType
    {
        None,
        PassCorrelator,
        PassMessageId,
        PassDiscardAndExpiry,
        DiscardMessage
    }

    [JsonConverter(typeof(StringEnumConverter))]
    public enum SendMessageInputSendMessageOptionsTypeFlagsType
    {
        None,
        SegmentationAllowed,
        Segment,
        LastSegment,
        MessageInAGroup,
        LastMessageInAGroup
    }

    [JsonConverter(typeof(StringEnumConverter))]
    public enum SendMessageInputSendMessageOptionsTypePutApplicationTypeType
    {
        Cics,
        ZOs,
        Ims,
        Os2,
        Dos,
        Unix,
        QueueManager,
        ISeries,
        Windows,
        CiscVse,
        Nt,
        Vms,
        Guardian,
        Vos,
        OpenTp1,
        Vm,
        ImsBridge,
        Xcf,
        CicsBridge,
        NotesAgent,
        Tpf,
        User,
        Broker,
        Java,
        Dqm,
        ChannelInitiator,
        Wlm,
        Batch,
        RrsBatch,
        Sib
    }

    public class SendBatchOutput
    {
        [JsonProperty("queueName")]
        public string QueueName { get; set; }

        [JsonProperty("reasonCode")]
        public int ReasonCode { get; set; }

        [JsonProperty("reasonCodeDescription")]
        public string ReasonCodeDescription { get; set; }

        [JsonProperty("count")]
        public int Count { get; set; }

        [JsonProperty("timestamp")]
        public string Timestamp { get; set; }

        [JsonProperty("messages")]
        public JToken[] Messages { get; set; }
    }

    public class SendBatchInputMessageListTypeItem
    {
        [JsonProperty("contentData")]
        public string ContentData { get; set; }

        [JsonProperty("binaryContentData")]
        public JToken BinaryContentData { get; set; }

        [JsonProperty("format")]
        public SendBatchInputMessageListTypeItemFormatType? Format { get; set; }

        [JsonProperty("messageId")]
        public global::Microsoft.Azure.Workflows.Sdk.WorkflowBinaryContent MessageId { get; set; }

        [JsonProperty("correlationId")]
        public global::Microsoft.Azure.Workflows.Sdk.WorkflowBinaryContent CorrelationId { get; set; }

        [JsonProperty("cicsBridgeHeader")]
        public JToken CicsBridgeHeader { get; set; }

        [JsonProperty("imsBridgeHeader")]
        public JToken ImsBridgeHeader { get; set; }

        [JsonProperty("ruleAndFormattingVersion2Header")]
        public JToken RuleAndFormattingVersion2Header { get; set; }
    }

    [JsonConverter(typeof(StringEnumConverter))]
    public enum SendBatchInputMessageListTypeItemFormatType
    {
        String,
        Binary
    }

    public class SendBatchInputSendMessageOptionsType
    {
        [JsonProperty("messageType")]
        public SendBatchInputSendMessageOptionsTypeMessageTypeType? MessageType { get; set; }

        [JsonProperty("encoding")]
        public int? Encoding { get; set; }

        [JsonProperty("codePage")]
        public int? CodePage { get; set; }

        [JsonProperty("persistence")]
        public SendBatchInputSendMessageOptionsTypePersistenceType? Persistence { get; set; }

        [JsonProperty("priority")]
        public SendBatchInputSendMessageOptionsTypePriorityType? Priority { get; set; }

        [JsonProperty("replyToQueue")]
        public string ReplyToQueue { get; set; }

        [JsonProperty("replyToQueueManager")]
        public string ReplyToQueueManager { get; set; }

        [JsonProperty("report")]
        public SendBatchInputSendMessageOptionsTypeReportType? Report { get; set; }

        [JsonProperty("flags")]
        public SendBatchInputSendMessageOptionsTypeFlagsType? Flags { get; set; }

        [JsonProperty("groupId")]
        public global::Microsoft.Azure.Workflows.Sdk.WorkflowBinaryContent GroupId { get; set; }

        [JsonProperty("putApplicationName")]
        public string PutApplicationName { get; set; }

        [JsonProperty("putApplicationType")]
        public SendBatchInputSendMessageOptionsTypePutApplicationTypeType? PutApplicationType { get; set; }

        [JsonProperty("putDateTime")]
        public string PutDateTime { get; set; }
    }

    [JsonConverter(typeof(StringEnumConverter))]
    public enum SendBatchInputSendMessageOptionsTypeMessageTypeType
    {
        Request,
        Reply,
        Datagram
    }

    [JsonConverter(typeof(StringEnumConverter))]
    public enum SendBatchInputSendMessageOptionsTypePersistenceType
    {
        Persistent,
        AsQueueDefinition,
        AsParent
    }

    [JsonConverter(typeof(StringEnumConverter))]
    public enum SendBatchInputSendMessageOptionsTypePriorityType
    {
        AsPublished,
        AsParent,
        AsQueueDefined
    }

    [JsonConverter(typeof(StringEnumConverter))]
    public enum SendBatchInputSendMessageOptionsTypeReportType
    {
        None,
        PassCorrelator,
        PassMessageId,
        PassDiscardAndExpiry,
        DiscardMessage
    }

    [JsonConverter(typeof(StringEnumConverter))]
    public enum SendBatchInputSendMessageOptionsTypeFlagsType
    {
        None,
        SegmentationAllowed,
        Segment,
        LastSegment,
        MessageInAGroup,
        LastMessageInAGroup
    }

    [JsonConverter(typeof(StringEnumConverter))]
    public enum SendBatchInputSendMessageOptionsTypePutApplicationTypeType
    {
        Cics,
        ZOs,
        Ims,
        Os2,
        Dos,
        Unix,
        QueueManager,
        ISeries,
        Windows,
        CiscVse,
        Nt,
        Vms,
        Guardian,
        Vos,
        OpenTp1,
        Vm,
        ImsBridge,
        Xcf,
        CicsBridge,
        NotesAgent,
        Tpf,
        User,
        Broker,
        Java,
        Dqm,
        ChannelInitiator,
        Wlm,
        Batch,
        RrsBatch,
        Sib
    }

    public class CompleteMessageOutput
    {
        [JsonProperty("connectionId")]
        public string ConnectionId { get; set; }

        [JsonProperty("queueName")]
        public string QueueName { get; set; }

        [JsonProperty("count")]
        public int Count { get; set; }

        [JsonProperty("reasonCode")]
        public int ReasonCode { get; set; }

        [JsonProperty("reasonCodeDescription")]
        public string ReasonCodeDescription { get; set; }

        [JsonProperty("timestamp")]
        public string Timestamp { get; set; }

        [JsonProperty("message")]
        public CompleteMessageOutputMessageType Message { get; set; }
    }

    public class CompleteMessageOutputMessageType
    {
        [JsonProperty("uniqueId")]
        public string UniqueId { get; set; }

        [JsonProperty("messageId")]
        public string MessageId { get; set; }

        [JsonProperty("timestamp")]
        public string Timestamp { get; set; }

        [JsonProperty("status")]
        public string Status { get; set; }
    }

    [JsonConverter(typeof(StringEnumConverter))]
    public enum CompleteMessageInputCompleteActionType
    {
        Commit,
        Abort
    }

    public class CompleteBatchOutput
    {
        [JsonProperty("connectionId")]
        public string ConnectionId { get; set; }

        [JsonProperty("queueName")]
        public string QueueName { get; set; }

        [JsonProperty("count")]
        public int Count { get; set; }

        [JsonProperty("reasonCode")]
        public int ReasonCode { get; set; }

        [JsonProperty("reasonCodeDescription")]
        public string ReasonCodeDescription { get; set; }

        [JsonProperty("timestamp")]
        public string Timestamp { get; set; }

        [JsonProperty("messages")]
        public CompleteBatchOutputMessagesTypeItem[] Messages { get; set; }
    }

    public class CompleteBatchOutputMessagesTypeItem
    {
        [JsonProperty("uniqueId")]
        public string UniqueId { get; set; }

        [JsonProperty("messageId")]
        public string MessageId { get; set; }

        [JsonProperty("timestamp")]
        public string Timestamp { get; set; }

        [JsonProperty("status")]
        public string Status { get; set; }
    }

    [JsonConverter(typeof(StringEnumConverter))]
    public enum CompleteBatchInputCompleteActionType
    {
        Commit,
        Abort
    }

    public class MoveMessageToDeadLetterQueueOutput
    {
        [JsonProperty("queueName")]
        public string QueueName { get; set; }

        [JsonProperty("reasonCode")]
        public int ReasonCode { get; set; }

        [JsonProperty("reasonCodeDescription")]
        public string ReasonCodeDescription { get; set; }

        [JsonProperty("count")]
        public int Count { get; set; }

        [JsonProperty("timestamp")]
        public string Timestamp { get; set; }

        [JsonProperty("message")]
        public JToken Message { get; set; }
    }

    public class MoveMessageToDeadLetterQueueInputSendMessageOptionsType
    {
        [JsonProperty("putApplicationName")]
        public string PutApplicationName { get; set; }

        [JsonProperty("putApplicationType", DefaultValueHandling = DefaultValueHandling.Include)]
        public MoveMessageToDeadLetterQueueInputSendMessageOptionsTypePutApplicationTypeType? PutApplicationType { get; set; } = global::Microsoft.Azure.Workflows.Sdk.ServiceProviders.Mq.MoveMessageToDeadLetterQueueInputSendMessageOptionsTypePutApplicationTypeType.NoContext;

        [JsonProperty("putDateTime")]
        public string PutDateTime { get; set; }
    }

    [JsonConverter(typeof(StringEnumConverter))]
    public enum MoveMessageToDeadLetterQueueInputSendMessageOptionsTypePutApplicationTypeType
    {
        Cics,
        ZOs,
        Ims,
        Os2,
        Dos,
        Unix,
        QueueManager,
        ISeries,
        Windows,
        CiscVse,
        Nt,
        Vms,
        Guardian,
        Vos,
        OpenTp1,
        Vm,
        ImsBridge,
        Xcf,
        CicsBridge,
        NotesAgent,
        Tpf,
        User,
        Broker,
        Java,
        Dqm,
        ChannelInitiator,
        Wlm,
        Batch,
        RrsBatch,
        Sib,
        NoContext
    }
}

namespace Microsoft.Azure.Workflows.Sdk
{
    using Microsoft.Azure.Workflows.Sdk.ServiceProviders.Mq;

    public partial class WorkflowServiceProviderActions
    {
        public MqActions Mq(string connectionId) => new MqActions(connectionId);
    }

    public partial class WorkflowServiceProviderTriggers
    {
        public MqTriggers Mq(string connectionId) => new MqTriggers(connectionId);
    }
}