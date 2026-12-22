//------------------------------------------------------------
// Copyright (c) Microsoft Corporation.  All rights reserved.
//------------------------------------------------------------

namespace Microsoft.Azure.Workflows.Sdk.Connectors.Foxinsights
{
    using System.Linq.Expressions;
    using Microsoft.Azure.Workflows.Sdk.Expressions;
    using System.Runtime.Serialization;
    using Newtonsoft.Json;
    using Newtonsoft.Json.Linq;

    public class FoxinsightsActions([ConnectionName] string connectionId)
    {
        [ConnectorOperation(Type = ConnectorType.ApiManagement, ConnectorName = "foxinsights")]
        public IBodyWorkflowAction<PartnerTree, ApiConnectionActionConfiguration> GetPartnerTree()
        {
            return new DeferredBodyAction<PartnerTree, ApiConnectionActionConfiguration>(() =>
            {
                var apiCallPath = "/external/v5/partner";
                var apiCallHttpMethod = "get";
                var callPayload = new ApiConnectionActionInput(apiCallPath, apiCallHttpMethod, connectionId);
                return new ApiConnectionAction<PartnerTree>(callPayload);
            });
        }

        [ConnectorOperation(Type = ConnectorType.ApiManagement, ConnectorName = "foxinsights")]
        public IBodyWorkflowAction<Partner, ApiConnectionActionConfiguration> CreatePartner(Expression<Func<CreatePartnerBodyInput>> body)
        {
            var __workflow_body = WorkflowExpression.Compile(body, nameof(body), required: true);
            return new DeferredBodyAction<Partner, ApiConnectionActionConfiguration>(() =>
            {
                var apiCallPath = "/external/v5/partner";
                var apiCallHttpMethod = "post";
                var callPayload = new ApiConnectionActionInput(apiCallPath, apiCallHttpMethod, connectionId);
                callPayload.Body = ExpressionConverter.ConvertO(__workflow_body);
                return new ApiConnectionAction<Partner>(callPayload);
            });
        }

        [ConnectorOperation(Type = ConnectorType.ApiManagement, ConnectorName = "foxinsights")]
        public IBodyWorkflowAction<PartnerListItem[], ApiConnectionActionConfiguration> ListPartners()
        {
            return new DeferredBodyAction<PartnerListItem[], ApiConnectionActionConfiguration>(() =>
            {
                var apiCallPath = "/connector/v5/partners";
                var apiCallHttpMethod = "get";
                var callPayload = new ApiConnectionActionInput(apiCallPath, apiCallHttpMethod, connectionId);
                return new ApiConnectionAction<PartnerListItem[]>(callPayload);
            });
        }

        [ConnectorOperation(Type = ConnectorType.ApiManagement, ConnectorName = "foxinsights")]
        public IBodyWorkflowAction<Device[], ApiConnectionActionConfiguration> GetPartnerDevices(Expression<Func<string>> partnerId)
        {
            var __workflow_partnerId = WorkflowExpression.Compile(partnerId, nameof(partnerId), required: true);
            return new DeferredBodyAction<Device[], ApiConnectionActionConfiguration>(() =>
            {
                var apiCallPath = ExpressionConverter.Convert(WorkflowExpression.GeneratedPath("/external/v5/partner/{0}/device", __workflow_partnerId.WithUrlEncoding(1)));
                var apiCallHttpMethod = "get";
                var callPayload = new ApiConnectionActionInput(apiCallPath, apiCallHttpMethod, connectionId);
                return new ApiConnectionAction<Device[]>(callPayload);
            });
        }

        [ConnectorOperation(Type = ConnectorType.ApiManagement, ConnectorName = "foxinsights")]
        public IBodyWorkflowAction<Device, ApiConnectionActionConfiguration> GetDevice(Expression<Func<string>> hwid)
        {
            var __workflow_hwid = WorkflowExpression.Compile(hwid, nameof(hwid), required: true);
            return new DeferredBodyAction<Device, ApiConnectionActionConfiguration>(() =>
            {
                var apiCallPath = ExpressionConverter.Convert(WorkflowExpression.GeneratedPath("/external/v5/device/{0}", __workflow_hwid.WithUrlEncoding(1)));
                var apiCallHttpMethod = "get";
                var callPayload = new ApiConnectionActionInput(apiCallPath, apiCallHttpMethod, connectionId);
                return new ApiConnectionAction<Device>(callPayload);
            });
        }

        [ConnectorOperation(Type = ConnectorType.ApiManagement, ConnectorName = "foxinsights")]
        public IBodyWorkflowAction<Device[], ApiConnectionActionConfiguration> SearchDevicesByInternalId(Expression<Func<string>> internalId)
        {
            var __workflow_internalId = WorkflowExpression.Compile(internalId, nameof(internalId), required: true);
            return new DeferredBodyAction<Device[], ApiConnectionActionConfiguration>(() =>
            {
                var apiCallPath = "/external/v5/device/search";
                var apiCallHttpMethod = "get";
                var callPayload = new ApiConnectionActionInput(apiCallPath, apiCallHttpMethod, connectionId);
                callPayload.Queries["internalId"] = ExpressionConverter.Convert(__workflow_internalId);
                return new ApiConnectionAction<Device[]>(callPayload);
            });
        }

        [ConnectorOperation(Type = ConnectorType.ApiManagement, ConnectorName = "foxinsights")]
        public IBodyWorkflowAction<Device[], ApiConnectionActionConfiguration> SearchDevicesByCompany(Expression<Func<string>> company)
        {
            var __workflow_company = WorkflowExpression.Compile(company, nameof(company), required: true);
            return new DeferredBodyAction<Device[], ApiConnectionActionConfiguration>(() =>
            {
                var apiCallPath = "/external/v5/device/search/company";
                var apiCallHttpMethod = "get";
                var callPayload = new ApiConnectionActionInput(apiCallPath, apiCallHttpMethod, connectionId);
                callPayload.Queries["company"] = ExpressionConverter.Convert(__workflow_company);
                return new ApiConnectionAction<Device[]>(callPayload);
            });
        }

        [ConnectorOperation(Type = ConnectorType.ApiManagement, ConnectorName = "foxinsights")]
        public IBodyWorkflowAction<CancellationState, ApiConnectionActionConfiguration> GetDeviceCancellationState(Expression<Func<string>> hwid)
        {
            var __workflow_hwid = WorkflowExpression.Compile(hwid, nameof(hwid), required: true);
            return new DeferredBodyAction<CancellationState, ApiConnectionActionConfiguration>(() =>
            {
                var apiCallPath = ExpressionConverter.Convert(WorkflowExpression.GeneratedPath("/external/v5/device/{0}/cancellation-state", __workflow_hwid.WithUrlEncoding(1)));
                var apiCallHttpMethod = "get";
                var callPayload = new ApiConnectionActionInput(apiCallPath, apiCallHttpMethod, connectionId);
                return new ApiConnectionAction<CancellationState>(callPayload);
            });
        }

        [ConnectorOperation(Type = ConnectorType.ApiManagement, ConnectorName = "foxinsights")]
        public IBodyWorkflowAction<Device[], ApiConnectionActionConfiguration> GetUserDevices(Expression<Func<string>> userId)
        {
            var __workflow_userId = WorkflowExpression.Compile(userId, nameof(userId), required: true);
            return new DeferredBodyAction<Device[], ApiConnectionActionConfiguration>(() =>
            {
                var apiCallPath = ExpressionConverter.Convert(WorkflowExpression.GeneratedPath("/external/v5/user/{0}/device", __workflow_userId.WithUrlEncoding(1)));
                var apiCallHttpMethod = "get";
                var callPayload = new ApiConnectionActionInput(apiCallPath, apiCallHttpMethod, connectionId);
                return new ApiConnectionAction<Device[]>(callPayload);
            });
        }

        [ConnectorOperation(Type = ConnectorType.ApiManagement, ConnectorName = "foxinsights")]
        public IBodyWorkflowAction<Device, ApiConnectionActionConfiguration> AssignDeviceToUser(Expression<Func<string>> userId, Expression<Func<AssignDeviceToUserBodyInput>> body)
        {
            var __workflow_userId = WorkflowExpression.Compile(userId, nameof(userId), required: true);
            var __workflow_body = WorkflowExpression.Compile(body, nameof(body), required: true);
            return new DeferredBodyAction<Device, ApiConnectionActionConfiguration>(() =>
            {
                var apiCallPath = ExpressionConverter.Convert(WorkflowExpression.GeneratedPath("/external/v5/user/{0}/device", __workflow_userId.WithUrlEncoding(1)));
                var apiCallHttpMethod = "put";
                var callPayload = new ApiConnectionActionInput(apiCallPath, apiCallHttpMethod, connectionId);
                callPayload.Body = ExpressionConverter.ConvertO(__workflow_body);
                return new ApiConnectionAction<Device>(callPayload);
            });
        }

        [ConnectorOperation(Type = ConnectorType.ApiManagement, ConnectorName = "foxinsights")]
        public IBodyWorkflowAction<Device, ApiConnectionActionConfiguration> UnassignDeviceFromUser(Expression<Func<string>> userId, Expression<Func<UnassignDeviceFromUserBodyInput>> body)
        {
            var __workflow_userId = WorkflowExpression.Compile(userId, nameof(userId), required: true);
            var __workflow_body = WorkflowExpression.Compile(body, nameof(body), required: true);
            return new DeferredBodyAction<Device, ApiConnectionActionConfiguration>(() =>
            {
                var apiCallPath = ExpressionConverter.Convert(WorkflowExpression.GeneratedPath("/external/v5/user/{0}/device", __workflow_userId.WithUrlEncoding(1)));
                var apiCallHttpMethod = "delete";
                var callPayload = new ApiConnectionActionInput(apiCallPath, apiCallHttpMethod, connectionId);
                callPayload.Body = ExpressionConverter.ConvertO(__workflow_body);
                return new ApiConnectionAction<Device>(callPayload);
            });
        }

        [ConnectorOperation(Type = ConnectorType.ApiManagement, ConnectorName = "foxinsights")]
        public IBodyWorkflowAction<Partner, ApiConnectionActionConfiguration> GetPartner(Expression<Func<string>> partnerId)
        {
            var __workflow_partnerId = WorkflowExpression.Compile(partnerId, nameof(partnerId), required: true);
            return new DeferredBodyAction<Partner, ApiConnectionActionConfiguration>(() =>
            {
                var apiCallPath = ExpressionConverter.Convert(WorkflowExpression.GeneratedPath("/external/v5/partner/{0}", __workflow_partnerId.WithUrlEncoding(1)));
                var apiCallHttpMethod = "get";
                var callPayload = new ApiConnectionActionInput(apiCallPath, apiCallHttpMethod, connectionId);
                return new ApiConnectionAction<Partner>(callPayload);
            });
        }

        [ConnectorOperation(Type = ConnectorType.ApiManagement, ConnectorName = "foxinsights")]
        public IBodyWorkflowAction<Partner[], ApiConnectionActionConfiguration> SearchPartnersByInternalId(Expression<Func<string>> internalId)
        {
            var __workflow_internalId = WorkflowExpression.Compile(internalId, nameof(internalId), required: true);
            return new DeferredBodyAction<Partner[], ApiConnectionActionConfiguration>(() =>
            {
                var apiCallPath = ExpressionConverter.Convert(WorkflowExpression.GeneratedPath("/external/v5/partner/internal-id/{0}", __workflow_internalId.WithUrlEncoding(1)));
                var apiCallHttpMethod = "get";
                var callPayload = new ApiConnectionActionInput(apiCallPath, apiCallHttpMethod, connectionId);
                return new ApiConnectionAction<Partner[]>(callPayload);
            });
        }

        [ConnectorOperation(Type = ConnectorType.ApiManagement, ConnectorName = "foxinsights")]
        public IBodyWorkflowAction<User, ApiConnectionActionConfiguration> GetUser(Expression<Func<string>> userId)
        {
            var __workflow_userId = WorkflowExpression.Compile(userId, nameof(userId), required: true);
            return new DeferredBodyAction<User, ApiConnectionActionConfiguration>(() =>
            {
                var apiCallPath = ExpressionConverter.Convert(WorkflowExpression.GeneratedPath("/external/v5/user/{0}", __workflow_userId.WithUrlEncoding(1)));
                var apiCallHttpMethod = "get";
                var callPayload = new ApiConnectionActionInput(apiCallPath, apiCallHttpMethod, connectionId);
                return new ApiConnectionAction<User>(callPayload);
            });
        }

        [ConnectorOperation(Type = ConnectorType.ApiManagement, ConnectorName = "foxinsights")]
        public IBodyWorkflowAction<User, ApiConnectionActionConfiguration> UpdateUser(Expression<Func<string>> userId, Expression<Func<CreateUserBodyInput>> body)
        {
            var __workflow_userId = WorkflowExpression.Compile(userId, nameof(userId), required: true);
            var __workflow_body = WorkflowExpression.Compile(body, nameof(body), required: true);
            return new DeferredBodyAction<User, ApiConnectionActionConfiguration>(() =>
            {
                var apiCallPath = ExpressionConverter.Convert(WorkflowExpression.GeneratedPath("/external/v5/user/{0}", __workflow_userId.WithUrlEncoding(1)));
                var apiCallHttpMethod = "put";
                var callPayload = new ApiConnectionActionInput(apiCallPath, apiCallHttpMethod, connectionId);
                callPayload.Body = ExpressionConverter.ConvertO(__workflow_body);
                return new ApiConnectionAction<User>(callPayload);
            });
        }

        [ConnectorOperation(Type = ConnectorType.ApiManagement, ConnectorName = "foxinsights")]
        public IBodyWorkflowAction<User[], ApiConnectionActionConfiguration> SearchUsersByInternalId(Expression<Func<string>> internalId)
        {
            var __workflow_internalId = WorkflowExpression.Compile(internalId, nameof(internalId), required: true);
            return new DeferredBodyAction<User[], ApiConnectionActionConfiguration>(() =>
            {
                var apiCallPath = ExpressionConverter.Convert(WorkflowExpression.GeneratedPath("/external/v5/user/internal-id/{0}", __workflow_internalId.WithUrlEncoding(1)));
                var apiCallHttpMethod = "get";
                var callPayload = new ApiConnectionActionInput(apiCallPath, apiCallHttpMethod, connectionId);
                return new ApiConnectionAction<User[]>(callPayload);
            });
        }

        [ConnectorOperation(Type = ConnectorType.ApiManagement, ConnectorName = "foxinsights")]
        public IBodyWorkflowAction<User[], ApiConnectionActionConfiguration> SearchUsersByCustomField(Expression<Func<string>> fieldName, Expression<Func<string>> fieldValue)
        {
            var __workflow_fieldName = WorkflowExpression.Compile(fieldName, nameof(fieldName), required: true);
            var __workflow_fieldValue = WorkflowExpression.Compile(fieldValue, nameof(fieldValue), required: true);
            return new DeferredBodyAction<User[], ApiConnectionActionConfiguration>(() =>
            {
                var apiCallPath = "/connector/v5/user/search";
                var apiCallHttpMethod = "get";
                var callPayload = new ApiConnectionActionInput(apiCallPath, apiCallHttpMethod, connectionId);
                callPayload.Queries["fieldName"] = ExpressionConverter.Convert(__workflow_fieldName);
                callPayload.Queries["fieldValue"] = ExpressionConverter.Convert(__workflow_fieldValue);
                return new ApiConnectionAction<User[]>(callPayload);
            });
        }

        [ConnectorOperation(Type = ConnectorType.ApiManagement, ConnectorName = "foxinsights")]
        public IBodyWorkflowAction<User, ApiConnectionActionConfiguration> GetUserByEmail(Expression<Func<string>> email)
        {
            var __workflow_email = WorkflowExpression.Compile(email, nameof(email), required: true);
            return new DeferredBodyAction<User, ApiConnectionActionConfiguration>(() =>
            {
                var apiCallPath = ExpressionConverter.Convert(WorkflowExpression.GeneratedPath("/external/v5/user/search/email/{0}", __workflow_email.WithUrlEncoding(1)));
                var apiCallHttpMethod = "get";
                var callPayload = new ApiConnectionActionInput(apiCallPath, apiCallHttpMethod, connectionId);
                return new ApiConnectionAction<User>(callPayload);
            });
        }

        [ConnectorOperation(Type = ConnectorType.ApiManagement, ConnectorName = "foxinsights")]
        public IBodyWorkflowAction<Product[], ApiConnectionActionConfiguration> SearchProductsByCode(Expression<Func<string>> productCode)
        {
            var __workflow_productCode = WorkflowExpression.Compile(productCode, nameof(productCode), required: true);
            return new DeferredBodyAction<Product[], ApiConnectionActionConfiguration>(() =>
            {
                var apiCallPath = "/external/v5/product/search";
                var apiCallHttpMethod = "get";
                var callPayload = new ApiConnectionActionInput(apiCallPath, apiCallHttpMethod, connectionId);
                callPayload.Queries["productCode"] = ExpressionConverter.Convert(__workflow_productCode);
                return new ApiConnectionAction<Product[]>(callPayload);
            });
        }

        [ConnectorOperation(Type = ConnectorType.ApiManagement, ConnectorName = "foxinsights")]
        public IBodyWorkflowAction<ProductTypeInfo[], ApiConnectionActionConfiguration> GetProductTypes()
        {
            return new DeferredBodyAction<ProductTypeInfo[], ApiConnectionActionConfiguration>(() =>
            {
                var apiCallPath = "/external/v5/product/type";
                var apiCallHttpMethod = "get";
                var callPayload = new ApiConnectionActionInput(apiCallPath, apiCallHttpMethod, connectionId);
                return new ApiConnectionAction<ProductTypeInfo[]>(callPayload);
            });
        }

        [ConnectorOperation(Type = ConnectorType.ApiManagement, ConnectorName = "foxinsights")]
        public IBodyWorkflowAction<PredefinedTankTypes, ApiConnectionActionConfiguration> GetPredefinedTankTypes(Expression<Func<string>> productId)
        {
            var __workflow_productId = WorkflowExpression.Compile(productId, nameof(productId), required: true);
            return new DeferredBodyAction<PredefinedTankTypes, ApiConnectionActionConfiguration>(() =>
            {
                var apiCallPath = ExpressionConverter.Convert(WorkflowExpression.GeneratedPath("/external/v5/product/{0}/tank-predefined", __workflow_productId.WithUrlEncoding(1)));
                var apiCallHttpMethod = "get";
                var callPayload = new ApiConnectionActionInput(apiCallPath, apiCallHttpMethod, connectionId);
                return new ApiConnectionAction<PredefinedTankTypes>(callPayload);
            });
        }

        [ConnectorOperation(Type = ConnectorType.ApiManagement, ConnectorName = "foxinsights")]
        public IBodyWorkflowAction<Device, ApiConnectionActionConfiguration> UpdateDeviceMetadata(Expression<Func<string>> hwid, Expression<Func<UpdateDeviceMetadataBodyInput>> body)
        {
            var __workflow_hwid = WorkflowExpression.Compile(hwid, nameof(hwid), required: true);
            var __workflow_body = WorkflowExpression.Compile(body, nameof(body), required: true);
            return new DeferredBodyAction<Device, ApiConnectionActionConfiguration>(() =>
            {
                var apiCallPath = ExpressionConverter.Convert(WorkflowExpression.GeneratedPath("/external/v5/device/{0}/metadata", __workflow_hwid.WithUrlEncoding(1)));
                var apiCallHttpMethod = "put";
                var callPayload = new ApiConnectionActionInput(apiCallPath, apiCallHttpMethod, connectionId);
                callPayload.Body = ExpressionConverter.ConvertO(__workflow_body);
                return new ApiConnectionAction<Device>(callPayload);
            });
        }

        [ConnectorOperation(Type = ConnectorType.ApiManagement, ConnectorName = "foxinsights")]
        public IBodyWorkflowAction<Device, ApiConnectionActionConfiguration> UpdateDeviceAddress(Expression<Func<string>> hwid, Expression<Func<UpdateDeviceAddressBodyInput>> body)
        {
            var __workflow_hwid = WorkflowExpression.Compile(hwid, nameof(hwid), required: true);
            var __workflow_body = WorkflowExpression.Compile(body, nameof(body), required: true);
            return new DeferredBodyAction<Device, ApiConnectionActionConfiguration>(() =>
            {
                var apiCallPath = ExpressionConverter.Convert(WorkflowExpression.GeneratedPath("/external/v5/device/{0}/address", __workflow_hwid.WithUrlEncoding(1)));
                var apiCallHttpMethod = "put";
                var callPayload = new ApiConnectionActionInput(apiCallPath, apiCallHttpMethod, connectionId);
                callPayload.Body = ExpressionConverter.ConvertO(__workflow_body);
                return new ApiConnectionAction<Device>(callPayload);
            });
        }

        [ConnectorOperation(Type = ConnectorType.ApiManagement, ConnectorName = "foxinsights")]
        public IBodyWorkflowAction<Device, ApiConnectionActionConfiguration> UpdateDeviceLabels(Expression<Func<string>> hwid, Expression<Func<UpdateDeviceLabelsBodyInput>> body)
        {
            var __workflow_hwid = WorkflowExpression.Compile(hwid, nameof(hwid), required: true);
            var __workflow_body = WorkflowExpression.Compile(body, nameof(body), required: true);
            return new DeferredBodyAction<Device, ApiConnectionActionConfiguration>(() =>
            {
                var apiCallPath = ExpressionConverter.Convert(WorkflowExpression.GeneratedPath("/external/v5/device/{0}/labels", __workflow_hwid.WithUrlEncoding(1)));
                var apiCallHttpMethod = "put";
                var callPayload = new ApiConnectionActionInput(apiCallPath, apiCallHttpMethod, connectionId);
                callPayload.Body = ExpressionConverter.ConvertO(__workflow_body);
                return new ApiConnectionAction<Device>(callPayload);
            });
        }

        [ConnectorOperation(Type = ConnectorType.ApiManagement, ConnectorName = "foxinsights")]
        public IBodyWorkflowAction<Device, ApiConnectionActionConfiguration> UpdateDeviceNotification(Expression<Func<string>> hwid, Expression<Func<UpdateDeviceNotificationBodyInput>> body)
        {
            var __workflow_hwid = WorkflowExpression.Compile(hwid, nameof(hwid), required: true);
            var __workflow_body = WorkflowExpression.Compile(body, nameof(body), required: true);
            return new DeferredBodyAction<Device, ApiConnectionActionConfiguration>(() =>
            {
                var apiCallPath = ExpressionConverter.Convert(WorkflowExpression.GeneratedPath("/external/v5/device/{0}/notification", __workflow_hwid.WithUrlEncoding(1)));
                var apiCallHttpMethod = "put";
                var callPayload = new ApiConnectionActionInput(apiCallPath, apiCallHttpMethod, connectionId);
                callPayload.Body = ExpressionConverter.ConvertO(__workflow_body);
                return new ApiConnectionAction<Device>(callPayload);
            });
        }

        [ConnectorOperation(Type = ConnectorType.ApiManagement, ConnectorName = "foxinsights")]
        public IBodyWorkflowAction<Device, ApiConnectionActionConfiguration> UpdateDeviceLock(Expression<Func<string>> hwid, Expression<Func<UpdateDeviceLockBodyInput>> body)
        {
            var __workflow_hwid = WorkflowExpression.Compile(hwid, nameof(hwid), required: true);
            var __workflow_body = WorkflowExpression.Compile(body, nameof(body), required: true);
            return new DeferredBodyAction<Device, ApiConnectionActionConfiguration>(() =>
            {
                var apiCallPath = ExpressionConverter.Convert(WorkflowExpression.GeneratedPath("/external/v5/device/{0}/is-locked", __workflow_hwid.WithUrlEncoding(1)));
                var apiCallHttpMethod = "put";
                var callPayload = new ApiConnectionActionInput(apiCallPath, apiCallHttpMethod, connectionId);
                callPayload.Body = ExpressionConverter.ConvertO(__workflow_body);
                return new ApiConnectionAction<Device>(callPayload);
            });
        }

        [ConnectorOperation(Type = ConnectorType.ApiManagement, ConnectorName = "foxinsights")]
        public IBodyWorkflowAction<Device, ApiConnectionActionConfiguration> MoveDeviceToPartner(Expression<Func<string>> hwid, Expression<Func<MoveDeviceToPartnerBodyInput>> body)
        {
            var __workflow_hwid = WorkflowExpression.Compile(hwid, nameof(hwid), required: true);
            var __workflow_body = WorkflowExpression.Compile(body, nameof(body), required: true);
            return new DeferredBodyAction<Device, ApiConnectionActionConfiguration>(() =>
            {
                var apiCallPath = ExpressionConverter.Convert(WorkflowExpression.GeneratedPath("/external/v5/device/{0}/partner", __workflow_hwid.WithUrlEncoding(1)));
                var apiCallHttpMethod = "put";
                var callPayload = new ApiConnectionActionInput(apiCallPath, apiCallHttpMethod, connectionId);
                callPayload.Body = ExpressionConverter.ConvertO(__workflow_body);
                return new ApiConnectionAction<Device>(callPayload);
            });
        }

        [ConnectorOperation(Type = ConnectorType.ApiManagement, ConnectorName = "foxinsights")]
        public IBodyWorkflowAction<CancelDeviceRequest, ApiConnectionActionConfiguration> CancelDevice(Expression<Func<string>> hwid, Expression<Func<CancelDeviceBodyInput>> body)
        {
            var __workflow_hwid = WorkflowExpression.Compile(hwid, nameof(hwid), required: true);
            var __workflow_body = WorkflowExpression.Compile(body, nameof(body), required: true);
            return new DeferredBodyAction<CancelDeviceRequest, ApiConnectionActionConfiguration>(() =>
            {
                var apiCallPath = ExpressionConverter.Convert(WorkflowExpression.GeneratedPath("/external/v5/device/{0}/cancel", __workflow_hwid.WithUrlEncoding(1)));
                var apiCallHttpMethod = "put";
                var callPayload = new ApiConnectionActionInput(apiCallPath, apiCallHttpMethod, connectionId);
                callPayload.Body = ExpressionConverter.ConvertO(__workflow_body);
                return new ApiConnectionAction<CancelDeviceRequest>(callPayload);
            });
        }

        [ConnectorOperation(Type = ConnectorType.ApiManagement, ConnectorName = "foxinsights")]
        public IBodyWorkflowAction<Device, ApiConnectionActionConfiguration> UpdateDeviceProduct(Expression<Func<string>> hwid, Expression<Func<UpdateDeviceProductBodyInput>> body)
        {
            var __workflow_hwid = WorkflowExpression.Compile(hwid, nameof(hwid), required: true);
            var __workflow_body = WorkflowExpression.Compile(body, nameof(body), required: true);
            return new DeferredBodyAction<Device, ApiConnectionActionConfiguration>(() =>
            {
                var apiCallPath = ExpressionConverter.Convert(WorkflowExpression.GeneratedPath("/external/v5/device/{0}/product", __workflow_hwid.WithUrlEncoding(1)));
                var apiCallHttpMethod = "put";
                var callPayload = new ApiConnectionActionInput(apiCallPath, apiCallHttpMethod, connectionId);
                callPayload.Body = ExpressionConverter.ConvertO(__workflow_body);
                return new ApiConnectionAction<Device>(callPayload);
            });
        }

        [ConnectorOperation(Type = ConnectorType.ApiManagement, ConnectorName = "foxinsights")]
        public IBodyWorkflowAction<Device, ApiConnectionActionConfiguration> SetDeviceTankCustom(Expression<Func<string>> hwid, Expression<Func<SetDeviceTankCustomBodyInput>> body)
        {
            var __workflow_hwid = WorkflowExpression.Compile(hwid, nameof(hwid), required: true);
            var __workflow_body = WorkflowExpression.Compile(body, nameof(body), required: true);
            return new DeferredBodyAction<Device, ApiConnectionActionConfiguration>(() =>
            {
                var apiCallPath = ExpressionConverter.Convert(WorkflowExpression.GeneratedPath("/external/v5/device/{0}/tank-custom", __workflow_hwid.WithUrlEncoding(1)));
                var apiCallHttpMethod = "put";
                var callPayload = new ApiConnectionActionInput(apiCallPath, apiCallHttpMethod, connectionId);
                callPayload.Body = ExpressionConverter.ConvertO(__workflow_body);
                return new ApiConnectionAction<Device>(callPayload);
            });
        }

        [ConnectorOperation(Type = ConnectorType.ApiManagement, ConnectorName = "foxinsights")]
        public IBodyWorkflowAction<Device, ApiConnectionActionConfiguration> SetDeviceTankPredefined(Expression<Func<string>> hwid, Expression<Func<SetDeviceTankPredefinedBodyInput>> body)
        {
            var __workflow_hwid = WorkflowExpression.Compile(hwid, nameof(hwid), required: true);
            var __workflow_body = WorkflowExpression.Compile(body, nameof(body), required: true);
            return new DeferredBodyAction<Device, ApiConnectionActionConfiguration>(() =>
            {
                var apiCallPath = ExpressionConverter.Convert(WorkflowExpression.GeneratedPath("/external/v5/device/{0}/tank-predefined", __workflow_hwid.WithUrlEncoding(1)));
                var apiCallHttpMethod = "put";
                var callPayload = new ApiConnectionActionInput(apiCallPath, apiCallHttpMethod, connectionId);
                callPayload.Body = ExpressionConverter.ConvertO(__workflow_body);
                return new ApiConnectionAction<Device>(callPayload);
            });
        }

        [ConnectorOperation(Type = ConnectorType.ApiManagement, ConnectorName = "foxinsights")]
        public IBodyWorkflowAction<Device, ApiConnectionActionConfiguration> SetDeviceSilo(Expression<Func<string>> hwid, Expression<Func<SetDeviceSiloBodyInput>> body)
        {
            var __workflow_hwid = WorkflowExpression.Compile(hwid, nameof(hwid), required: true);
            var __workflow_body = WorkflowExpression.Compile(body, nameof(body), required: true);
            return new DeferredBodyAction<Device, ApiConnectionActionConfiguration>(() =>
            {
                var apiCallPath = ExpressionConverter.Convert(WorkflowExpression.GeneratedPath("/external/v5/device/{0}/silo", __workflow_hwid.WithUrlEncoding(1)));
                var apiCallHttpMethod = "put";
                var callPayload = new ApiConnectionActionInput(apiCallPath, apiCallHttpMethod, connectionId);
                callPayload.Body = ExpressionConverter.ConvertO(__workflow_body);
                return new ApiConnectionAction<Device>(callPayload);
            });
        }

        [ConnectorOperation(Type = ConnectorType.ApiManagement, ConnectorName = "foxinsights")]
        public IBodyWorkflowAction<Device, ApiConnectionActionConfiguration> DeleteDeviceConfig(Expression<Func<string>> hwid)
        {
            var __workflow_hwid = WorkflowExpression.Compile(hwid, nameof(hwid), required: true);
            return new DeferredBodyAction<Device, ApiConnectionActionConfiguration>(() =>
            {
                var apiCallPath = ExpressionConverter.Convert(WorkflowExpression.GeneratedPath("/external/v5/device/{0}/config", __workflow_hwid.WithUrlEncoding(1)));
                var apiCallHttpMethod = "delete";
                var callPayload = new ApiConnectionActionInput(apiCallPath, apiCallHttpMethod, connectionId);
                return new ApiConnectionAction<Device>(callPayload);
            });
        }

        [ConnectorOperation(Type = ConnectorType.ApiManagement, ConnectorName = "foxinsights")]
        public IBodyWorkflowAction<Partner, ApiConnectionActionConfiguration> UpdatePartnerName(Expression<Func<string>> partnerId, Expression<Func<UpdatePartnerNameBodyInput>> body)
        {
            var __workflow_partnerId = WorkflowExpression.Compile(partnerId, nameof(partnerId), required: true);
            var __workflow_body = WorkflowExpression.Compile(body, nameof(body), required: true);
            return new DeferredBodyAction<Partner, ApiConnectionActionConfiguration>(() =>
            {
                var apiCallPath = ExpressionConverter.Convert(WorkflowExpression.GeneratedPath("/external/v5/partner/{0}/name", __workflow_partnerId.WithUrlEncoding(1)));
                var apiCallHttpMethod = "put";
                var callPayload = new ApiConnectionActionInput(apiCallPath, apiCallHttpMethod, connectionId);
                callPayload.Body = ExpressionConverter.ConvertO(__workflow_body);
                return new ApiConnectionAction<Partner>(callPayload);
            });
        }

        [ConnectorOperation(Type = ConnectorType.ApiManagement, ConnectorName = "foxinsights")]
        public IBodyWorkflowAction<Partner, ApiConnectionActionConfiguration> UpdatePartnerInternalId(Expression<Func<string>> partnerId, Expression<Func<UpdatePartnerInternalIdBodyInput>> body)
        {
            var __workflow_partnerId = WorkflowExpression.Compile(partnerId, nameof(partnerId), required: true);
            var __workflow_body = WorkflowExpression.Compile(body, nameof(body), required: true);
            return new DeferredBodyAction<Partner, ApiConnectionActionConfiguration>(() =>
            {
                var apiCallPath = ExpressionConverter.Convert(WorkflowExpression.GeneratedPath("/external/v5/partner/{0}/internal-id", __workflow_partnerId.WithUrlEncoding(1)));
                var apiCallHttpMethod = "put";
                var callPayload = new ApiConnectionActionInput(apiCallPath, apiCallHttpMethod, connectionId);
                callPayload.Body = ExpressionConverter.ConvertO(__workflow_body);
                return new ApiConnectionAction<Partner>(callPayload);
            });
        }

        [ConnectorOperation(Type = ConnectorType.ApiManagement, ConnectorName = "foxinsights")]
        public IBodyWorkflowAction<Partner, ApiConnectionActionConfiguration> UpdatePartnerNotificationEmails(Expression<Func<string>> partnerId, Expression<Func<UpdatePartnerNotificationEmailsBodyInput>> body)
        {
            var __workflow_partnerId = WorkflowExpression.Compile(partnerId, nameof(partnerId), required: true);
            var __workflow_body = WorkflowExpression.Compile(body, nameof(body), required: true);
            return new DeferredBodyAction<Partner, ApiConnectionActionConfiguration>(() =>
            {
                var apiCallPath = ExpressionConverter.Convert(WorkflowExpression.GeneratedPath("/external/v5/partner/{0}/notification-emails", __workflow_partnerId.WithUrlEncoding(1)));
                var apiCallHttpMethod = "put";
                var callPayload = new ApiConnectionActionInput(apiCallPath, apiCallHttpMethod, connectionId);
                callPayload.Body = ExpressionConverter.ConvertO(__workflow_body);
                return new ApiConnectionAction<Partner>(callPayload);
            });
        }

        [ConnectorOperation(Type = ConnectorType.ApiManagement, ConnectorName = "foxinsights")]
        public IBodyWorkflowAction<Partner, ApiConnectionActionConfiguration> UpdatePartnerProducts(Expression<Func<string>> partnerId, Expression<Func<UpdatePartnerProductsBodyInput>> body)
        {
            var __workflow_partnerId = WorkflowExpression.Compile(partnerId, nameof(partnerId), required: true);
            var __workflow_body = WorkflowExpression.Compile(body, nameof(body), required: true);
            return new DeferredBodyAction<Partner, ApiConnectionActionConfiguration>(() =>
            {
                var apiCallPath = ExpressionConverter.Convert(WorkflowExpression.GeneratedPath("/external/v5/partner/{0}/products", __workflow_partnerId.WithUrlEncoding(1)));
                var apiCallHttpMethod = "put";
                var callPayload = new ApiConnectionActionInput(apiCallPath, apiCallHttpMethod, connectionId);
                callPayload.Body = ExpressionConverter.ConvertO(__workflow_body);
                return new ApiConnectionAction<Partner>(callPayload);
            });
        }

        [ConnectorOperation(Type = ConnectorType.ApiManagement, ConnectorName = "foxinsights")]
        public IBodyWorkflowAction<User, ApiConnectionActionConfiguration> CreateUser(Expression<Func<CreateUserBodyInput>> body)
        {
            var __workflow_body = WorkflowExpression.Compile(body, nameof(body), required: true);
            return new DeferredBodyAction<User, ApiConnectionActionConfiguration>(() =>
            {
                var apiCallPath = "/external/v5/user";
                var apiCallHttpMethod = "post";
                var callPayload = new ApiConnectionActionInput(apiCallPath, apiCallHttpMethod, connectionId);
                callPayload.Body = ExpressionConverter.ConvertO(__workflow_body);
                return new ApiConnectionAction<User>(callPayload);
            });
        }

        [ConnectorOperation(Type = ConnectorType.ApiManagement, ConnectorName = "foxinsights")]
        public IBodyWorkflowAction<Product, ApiConnectionActionConfiguration> CreateProduct(Expression<Func<CreateProductBodyInput>> body)
        {
            var __workflow_body = WorkflowExpression.Compile(body, nameof(body), required: true);
            return new DeferredBodyAction<Product, ApiConnectionActionConfiguration>(() =>
            {
                var apiCallPath = "/external/v5/product";
                var apiCallHttpMethod = "post";
                var callPayload = new ApiConnectionActionInput(apiCallPath, apiCallHttpMethod, connectionId);
                callPayload.Body = ExpressionConverter.ConvertO(__workflow_body);
                return new ApiConnectionAction<Product>(callPayload);
            });
        }

        [ConnectorOperation(Type = ConnectorType.ApiManagement, ConnectorName = "foxinsights")]
        public IBodyWorkflowAction<Product, ApiConnectionActionConfiguration> UpdateProduct(Expression<Func<string>> productId, Expression<Func<CreateProductBodyInput>> body)
        {
            var __workflow_productId = WorkflowExpression.Compile(productId, nameof(productId), required: true);
            var __workflow_body = WorkflowExpression.Compile(body, nameof(body), required: true);
            return new DeferredBodyAction<Product, ApiConnectionActionConfiguration>(() =>
            {
                var apiCallPath = ExpressionConverter.Convert(WorkflowExpression.GeneratedPath("/external/v5/product/{0}", __workflow_productId.WithUrlEncoding(1)));
                var apiCallHttpMethod = "put";
                var callPayload = new ApiConnectionActionInput(apiCallPath, apiCallHttpMethod, connectionId);
                callPayload.Body = ExpressionConverter.ConvertO(__workflow_body);
                return new ApiConnectionAction<Product>(callPayload);
            });
        }
    }

    public class FoxinsightsTriggers([ConnectionName] string connectionId)
    {
    }

    public class PartnerTree
    {
        [JsonProperty("id")]
        public string PartnerId { get; set; }

        [JsonProperty("name")]
        public string PartnerName { get; set; }

        [JsonProperty("products")]
        public PartnerProduct[] Products { get; set; }

        [JsonProperty("children")]
        public JToken[] Subpartners { get; set; }
    }

    public class PartnerProduct
    {
        [JsonProperty("id")]
        public string ProductId { get; set; }

        [JsonProperty("name")]
        public string ProductName { get; set; }

        [JsonProperty("code")]
        public string ProductCode { get; set; }

        [JsonProperty("type")]
        public string ProductType { get; set; }
    }

    public class Partner
    {
        [JsonProperty("id")]
        public string PartnerId { get; set; }

        [JsonProperty("internalId")]
        public string PartnerInternalId { get; set; }

        [JsonProperty("name")]
        public string PartnerName { get; set; }

        [JsonProperty("products")]
        public PartnerProduct[] Products { get; set; }

        [JsonProperty("notificationEmails")]
        public string[] NotificationEmails { get; set; }
    }

    public class CreatePartnerBodyInput
    {
        public CreatePartnerBodyInput(string partnerName, string parentPartner, string[] productIds)
        {
            this.PartnerName = partnerName;
            this.ParentPartner = parentPartner;
            this.ProductIds = productIds;
        }

        [JsonProperty("name", DefaultValueHandling = DefaultValueHandling.Include)]
        public string PartnerName { get; set; }

        [JsonProperty("internalId")]
        public string PartnerInternalId { get; set; }

        [JsonProperty("parentId", DefaultValueHandling = DefaultValueHandling.Include)]
        public string ParentPartner { get; set; }

        [JsonProperty("productIds", DefaultValueHandling = DefaultValueHandling.Include)]
        public string[] ProductIds { get; set; }
    }

    public class PartnerListItem
    {
        [JsonProperty("id")]
        public string PartnerId { get; set; }

        [JsonProperty("name")]
        public string PartnerName { get; set; }

        [JsonProperty("parentId")]
        public string ParentPartnerId { get; set; }

        [JsonProperty("depth")]
        public int Depth { get; set; }

        [JsonProperty("products")]
        public PartnerProduct[] Products { get; set; }
    }

    public class Device
    {
        [JsonProperty("hwid")]
        public string HardwareId { get; set; }

        [JsonProperty("name")]
        public string DeviceName { get; set; }

        [JsonProperty("partnerId")]
        public string PartnerId { get; set; }

        [JsonProperty("internalId")]
        public string InternalId { get; set; }

        [JsonProperty("partnerNotes")]
        public string PartnerNotes { get; set; }

        [JsonProperty("productId")]
        public string ProductId { get; set; }

        [JsonProperty("productCode")]
        public string ProductCode { get; set; }

        [JsonProperty("userId")]
        public string UserId { get; set; }

        [JsonProperty("hasServiceAgreement")]
        public bool HasServiceAgreement { get; set; }

        [JsonProperty("maintenanceState")]
        public string MaintenanceState { get; set; }

        [JsonProperty("setupAt")]
        public int SetupTimeRaw { get; set; }

        [JsonProperty("address")]
        public Address Address { get; set; }

        [JsonProperty("maxVolume")]
        public int MaxVolumeLegacy { get; set; }

        [JsonProperty("lastMetering")]
        public Metering LastMetering { get; set; }

        [JsonProperty("notificationInfoEnabled")]
        public bool InfoNotificationEnabled { get; set; }

        [JsonProperty("notificationInfoPercentage")]
        public int InfoNotificationLevelPercent { get; set; }

        [JsonProperty("notificationAlertEnabled")]
        public bool AlertNotificationEnabled { get; set; }

        [JsonProperty("notificationAlertPercentage")]
        public int AlertNotificationLevelPercent { get; set; }

        [JsonProperty("isLocked")]
        public bool IsLocked { get; set; }

        [JsonProperty("computed")]
        public ComputedStorage Computed { get; set; }

        [JsonProperty("tankCustom")]
        public TankCustom TankCustom { get; set; }

        [JsonProperty("silo")]
        public Silo Silo { get; set; }

        [JsonProperty("tankPredefined")]
        public TankPredefined TankPredefined { get; set; }

        [JsonProperty("salesAssistantPrediction")]
        public SalesPrediction SalesAssistantPrediction { get; set; }

        [JsonProperty("labels")]
        public string[] Labels { get; set; }
    }

    public class Address
    {
        [JsonProperty("company")]
        public string AddressCompany { get; set; }

        [JsonProperty("streetLines")]
        public string AddressStreet { get; set; }

        [JsonProperty("city")]
        public string AddressCity { get; set; }

        [JsonProperty("zipCode")]
        public string AddressPostalCode { get; set; }

        [JsonProperty("country")]
        public string AddressCountry { get; set; }
    }

    public class Metering
    {
        [JsonProperty("quantity")]
        public int MeasuredQuantityL { get; set; }

        [JsonProperty("quantityUnit")]
        public string MeasuredQuantityUnit { get; set; }

        [JsonProperty("timestamp")]
        public int MeasuredAtUnixSeconds { get; set; }

        [JsonProperty("measuredAt")]
        public string MeasuredAt { get; set; }

        [JsonProperty("estimatedForecastDate")]
        public LocalDate EstimatedForecastDate { get; set; }

        [JsonProperty("batteryLevel")]
        public string BatteryLevel { get; set; }

        [JsonProperty("signalStrength")]
        public string SignalStrength { get; set; }

        [JsonProperty("distanceCm")]
        public double RawDistanceCm { get; set; }

        [JsonProperty("pressurePa")]
        public double RawPressurePa { get; set; }

        [JsonProperty("angleDeg")]
        public double RawAngleDeg { get; set; }
    }

    public class LocalDate
    {
        [JsonProperty("year")]
        public int ForecastYear { get; set; }

        [JsonProperty("month")]
        public int ForecastMonth { get; set; }

        [JsonProperty("day")]
        public int ForecastDay { get; set; }
    }

    public class ComputedStorage
    {
        [JsonProperty("currentQuantity")]
        public Quantity CurrentQuantity { get; set; }

        [JsonProperty("percentage")]
        public int FillLevelPercent { get; set; }

        [JsonProperty("usableQuantity")]
        public Quantity UsableQuantity { get; set; }

        [JsonProperty("totalQuantity")]
        public Quantity TotalQuantity { get; set; }

        [JsonProperty("productSafetyMargin")]
        public double ProductSafetyMargin { get; set; }

        [JsonProperty("displayAs100Percent")]
        public string _100PercentBasis { get; set; }

        [JsonProperty("productName")]
        public string ProductName { get; set; }

        [JsonProperty("isCollectingProduct")]
        public bool IsCollectingProduct { get; set; }
    }

    public class Quantity
    {
        [JsonProperty("value")]
        public int Value { get; set; }

        [JsonProperty("unit")]
        public string Unit { get; set; }
    }

    public class TankCustom
    {
        [JsonProperty("heightCm")]
        public double TankHeightCm { get; set; }

        [JsonProperty("offsetCm")]
        public double SensorOffsetCm { get; set; }

        [JsonProperty("volumeL")]
        public int TankVolumeL { get; set; }

        [JsonProperty("usableVolumeL")]
        public int UsableVolumeL { get; set; }

        [JsonProperty("isUsableVolume")]
        public bool VolumeIsUsableVolume { get; set; }

        [JsonProperty("shape")]
        public string TankShape { get; set; }

        [JsonProperty("mountingType")]
        public string MountingType { get; set; }

        [JsonProperty("productId")]
        public string TankProductId { get; set; }
    }

    public class Silo
    {
        [JsonProperty("heightCm")]
        public double SiloHeightCm { get; set; }

        [JsonProperty("widthCm")]
        public double SiloWidthCm { get; set; }

        [JsonProperty("lengthCm")]
        public double SiloLengthCm { get; set; }

        [JsonProperty("offsetTopCm")]
        public double SiloTopOffsetCm { get; set; }

        [JsonProperty("offsetSideCm")]
        public double SiloSideOffsetCm { get; set; }

        [JsonProperty("storeType")]
        public string SiloStoreType { get; set; }

        [JsonProperty("mounting")]
        public string SiloMounting { get; set; }

        [JsonProperty("massKg")]
        public int SiloCapacityKg { get; set; }

        [JsonProperty("productId")]
        public string SiloProductId { get; set; }
    }

    public class TankPredefined
    {
        [JsonProperty("offsetTopCm")]
        public double SensorOffsetCm { get; set; }

        [JsonProperty("storageCount")]
        public int NumberOfTanks { get; set; }

        [JsonProperty("mountingType")]
        public string MountingType { get; set; }

        [JsonProperty("productId")]
        public string TankProductId { get; set; }

        [JsonProperty("type")]
        public TankPredefinedType Type { get; set; }
    }

    public class TankPredefinedType
    {
        [JsonProperty("id")]
        public string TankTypeId { get; set; }

        [JsonProperty("manufacturerName")]
        public string TankManufacturer { get; set; }

        [JsonProperty("typeName")]
        public string TankType { get; set; }

        [JsonProperty("totalHeightCm")]
        public double TankTypeHeightCm { get; set; }

        [JsonProperty("offsetTopInternalCm")]
        public double TankTypeTopOffsetCm { get; set; }

        [JsonProperty("offsetBottomCm")]
        public double TankTypeBottomOffsetCm { get; set; }

        [JsonProperty("totalQuantity")]
        public Quantity TotalQuantity { get; set; }
    }

    public class SalesPrediction
    {
        [JsonProperty("indexRaw")]
        public double OrderProbabilityRaw { get; set; }

        [JsonProperty("index")]
        public string OrderProbability { get; set; }

        [JsonProperty("quantity")]
        public Quantity Quantity { get; set; }
    }

    public class CancellationState
    {
        [JsonProperty("hwid")]
        public string HardwareId { get; set; }

        [JsonProperty("isCancelled")]
        public bool IsCancelled { get; set; }

        [JsonProperty("cancellableAfter")]
        public CancellationStateCancellableAfterType CancellableAfter { get; set; }

        [JsonProperty("markedForCancellationOn")]
        public CancellationStateMarkedForCancellationOnType MarkedForCancellationOn { get; set; }
    }

    public class CancellationStateCancellableAfterType
    {
        [JsonProperty("year")]
        public int CancellableAfterYear { get; set; }

        [JsonProperty("month")]
        public int CancellableAfterMonth { get; set; }

        [JsonProperty("day")]
        public int CancellableAfterDay { get; set; }
    }

    public class CancellationStateMarkedForCancellationOnType
    {
        [JsonProperty("year")]
        public int CancellationYear { get; set; }

        [JsonProperty("month")]
        public int CancellationMonth { get; set; }

        [JsonProperty("day")]
        public int CancellationDay { get; set; }
    }

    public class AssignDeviceToUserBodyInput
    {
        public AssignDeviceToUserBodyInput(string hardwareId, bool keepDeviceSettings)
        {
            this.HardwareId = hardwareId;
            this.KeepDeviceSettings = keepDeviceSettings;
        }

        [JsonProperty("hwid", DefaultValueHandling = DefaultValueHandling.Include)]
        public string HardwareId { get; set; }

        [JsonProperty("keepData", DefaultValueHandling = DefaultValueHandling.Include)]
        public bool KeepDeviceSettings { get; set; }
    }

    public class UnassignDeviceFromUserBodyInput
    {
        public UnassignDeviceFromUserBodyInput(string hardwareId)
        {
            this.HardwareId = hardwareId;
        }

        [JsonProperty("hwid", DefaultValueHandling = DefaultValueHandling.Include)]
        public string HardwareId { get; set; }

        [JsonProperty("keepData")]
        public bool? KeepDeviceSettings { get; set; }
    }

    public class User
    {
        [JsonProperty("id")]
        public string UserId { get; set; }

        [JsonProperty("internalId")]
        public string UserInternalId { get; set; }

        [JsonProperty("partnerId")]
        public string UserPartnerId { get; set; }

        [JsonProperty("email")]
        public string Email { get; set; }

        [JsonProperty("phone")]
        public string Phone { get; set; }

        [JsonProperty("title")]
        public string Title { get; set; }

        [JsonProperty("firstName")]
        public string FirstName { get; set; }

        [JsonProperty("lastName")]
        public string LastName { get; set; }

        [JsonProperty("companyName")]
        public string CompanyName { get; set; }

        [JsonProperty("companyPosition")]
        public string CompanyPosition { get; set; }

        [JsonProperty("street")]
        public string Street { get; set; }

        [JsonProperty("zipCode")]
        public string PostalCode { get; set; }

        [JsonProperty("city")]
        public string City { get; set; }

        [JsonProperty("country")]
        public string Country { get; set; }

        [JsonProperty("locale")]
        public string Locale { get; set; }

        [JsonProperty("role")]
        public string Role { get; set; }

        [JsonProperty("customFields")]
        public JToken CustomFields { get; set; }
    }

    public class CreateUserBodyInput
    {
        public CreateUserBodyInput(string email, string firstName, string lastName, string companyName, CountryCode country, string locale, BodyInputRoleType role, JToken customFields)
        {
            this.Email = email;
            this.FirstName = firstName;
            this.LastName = lastName;
            this.CompanyName = companyName;
            this.Country = country;
            this.Locale = locale;
            this.Role = role;
            this.CustomFields = customFields;
        }

        [JsonProperty("email", DefaultValueHandling = DefaultValueHandling.Include)]
        public string Email { get; set; }

        [JsonProperty("firstName", DefaultValueHandling = DefaultValueHandling.Include)]
        public string FirstName { get; set; }

        [JsonProperty("lastName", DefaultValueHandling = DefaultValueHandling.Include)]
        public string LastName { get; set; }

        [JsonProperty("title")]
        public string Title { get; set; }

        [JsonProperty("phone")]
        public string Phone { get; set; }

        [JsonProperty("companyName", DefaultValueHandling = DefaultValueHandling.Include)]
        public string CompanyName { get; set; }

        [JsonProperty("companyPosition")]
        public BodyInputCompanyPositionType? CompanyPosition { get; set; }

        [JsonProperty("street")]
        public string Street { get; set; }

        [JsonProperty("zipCode")]
        public string PostalCode { get; set; }

        [JsonProperty("city")]
        public string City { get; set; }

        [JsonProperty("country", DefaultValueHandling = DefaultValueHandling.Include)]
        public CountryCode Country { get; set; }

        [JsonProperty("locale", DefaultValueHandling = DefaultValueHandling.Include)]
        public string Locale { get; set; }

        [JsonProperty("role", DefaultValueHandling = DefaultValueHandling.Include)]
        public BodyInputRoleType Role { get; set; }

        [JsonProperty("internalId")]
        public string UserInternalId { get; set; }

        [JsonProperty("partnerId")]
        public string UserPartner { get; set; }

        [JsonProperty("customFields", DefaultValueHandling = DefaultValueHandling.Include)]
        public JToken CustomFields { get; set; }
    }

    [Newtonsoft.Json.JsonConverter(typeof(Newtonsoft.Json.Converters.StringEnumConverter))]
    public enum BodyInputCompanyPositionType
    {
        [EnumMember(Value = "MANAGEMENT")]
        Management,
        [EnumMember(Value = "SALES")]
        Sales,
        [EnumMember(Value = "SALES_LEAD")]
        SalesLead,
        [EnumMember(Value = "DISPATCHING")]
        Dispatching,
        [EnumMember(Value = "MARKETING")]
        Marketing,
        [EnumMember(Value = "PROCUREMENT")]
        Procurement,
        IT,
        [EnumMember(Value = "TRUCKER")]
        Trucker,
        [EnumMember(Value = "PROPERTY_MANAGEMENT")]
        PropertyManagement,
        [EnumMember(Value = "FARMING")]
        Farming,
        [EnumMember(Value = "FREIGHT_FORWARDER")]
        FreightForwarder,
        [EnumMember(Value = "CONSTRUCTION")]
        Construction,
        [EnumMember(Value = "GARAGE")]
        Garage,
        [EnumMember(Value = "LUBES_RETAILER")]
        LubesRetailer
    }

    [Newtonsoft.Json.JsonConverter(typeof(Newtonsoft.Json.Converters.StringEnumConverter))]
    public enum CountryCode
    {
        AT,
        BE,
        BG,
        CH,
        CZ,
        DE,
        DK,
        EE,
        ES,
        FI,
        FR,
        GB,
        GR,
        HU,
        HR,
        IE,
        IT,
        LI,
        LT,
        LU,
        NL,
        NO,
        PL,
        PT,
        RO,
        RS,
        SE,
        SK,
        SI
    }

    [Newtonsoft.Json.JsonConverter(typeof(Newtonsoft.Json.Converters.StringEnumConverter))]
    public enum BodyInputRoleType
    {
        [EnumMember(Value = "USER")]
        User,
        [EnumMember(Value = "B2B_CUSTOMER")]
        B2BCustomer,
        [EnumMember(Value = "B2B_ADMIN")]
        B2BAdmin,
        [EnumMember(Value = "INACTIVE")]
        Inactive,
        [EnumMember(Value = "DEMO")]
        Demo
    }

    public class Product
    {
        [JsonProperty("id")]
        public string ProductId { get; set; }

        [JsonProperty("name")]
        public string ProductName { get; set; }

        [JsonProperty("code")]
        public string ProductCode { get; set; }

        [JsonProperty("type")]
        public string ProductType { get; set; }

        [JsonProperty("isCollecting")]
        public bool IsCollecting { get; set; }

        [JsonProperty("densityKgpl")]
        public double DensityKgPerL { get; set; }

        [JsonProperty("measurementInterval")]
        public int MeasurementInterval { get; set; }

        [JsonProperty("displayAs100Percent")]
        public string _100PercentBasis { get; set; }

        [JsonProperty("safetyMargin")]
        public double SafetyMargin { get; set; }

        [JsonProperty("imageUrl")]
        public string ImageUrl { get; set; }

        [JsonProperty("partnerIds")]
        public string[] PartnerIds { get; set; }

        [JsonProperty("offlineNotification")]
        public ProductOfflineNotificationType OfflineNotification { get; set; }

        [JsonProperty("qualityList")]
        public ProductQualityListType QualityList { get; set; }

        [JsonProperty("meteringTime")]
        public ProductMeteringTimeType MeteringTime { get; set; }
    }

    public class ProductOfflineNotificationType
    {
        [JsonProperty("enabled")]
        public bool OfflineNotificationEnabled { get; set; }

        [JsonProperty("countFirst")]
        public int OfflineNotificationFirstCount { get; set; }

        [JsonProperty("countSecond")]
        public int OfflineNotificationSecondCount { get; set; }

        [JsonProperty("countRecurring")]
        public int OfflineNotificationRecurringCount { get; set; }
    }

    public class ProductQualityListType
    {
        [JsonProperty("defaultIndex")]
        public int DefaultQualityIndex { get; set; }

        [JsonProperty("default")]
        public ProductQuality Default { get; set; }

        [JsonProperty("items")]
        public ProductQuality[] Qualities { get; set; }
    }

    public class ProductQuality
    {
        [JsonProperty("id")]
        public string QualityId { get; set; }

        [JsonProperty("name")]
        public string QualityName { get; set; }

        [JsonProperty("code")]
        public string QualityCode { get; set; }
    }

    public class ProductMeteringTimeType
    {
        [JsonProperty("hour")]
        public int MeteringHour { get; set; }

        [JsonProperty("minute")]
        public int MeteringMinute { get; set; }

        [JsonProperty("second")]
        public int MeteringSecond { get; set; }

        [JsonProperty("nano")]
        public int MeteringNanosecond { get; set; }
    }

    public class ProductTypeInfo
    {
        [JsonProperty("type")]
        public string ProductType { get; set; }

        [JsonProperty("defaultDensityKgpl")]
        public double DefaultDensityKgPerL { get; set; }

        [JsonProperty("measurementInterval")]
        public int DefaultMeasurementInterval { get; set; }

        [JsonProperty("safetyMargin")]
        public double DefaultSafetyMargin { get; set; }

        [JsonProperty("displayAs100Percent")]
        public string Default100PercentBasis { get; set; }

        [JsonProperty("imageUrl")]
        public string ImageUrl { get; set; }
    }

    public class PredefinedTankTypes
    {
        [JsonProperty("types")]
        public TankPredefinedType[] TankTypes { get; set; }
    }

    public class UpdateDeviceMetadataBodyInput
    {
        public UpdateDeviceMetadataBodyInput(string internalId, string partnerNotes)
        {
            this.InternalId = internalId;
            this.PartnerNotes = partnerNotes;
        }

        [JsonProperty("name")]
        public string DeviceName { get; set; }

        [JsonProperty("internalId", DefaultValueHandling = DefaultValueHandling.Include)]
        public string InternalId { get; set; }

        [JsonProperty("partnerNotes", DefaultValueHandling = DefaultValueHandling.Include)]
        public string PartnerNotes { get; set; }
    }

    public class UpdateDeviceAddressBodyInput
    {
        public UpdateDeviceAddressBodyInput(string company, string street, string postalCode, string city, CountryCode country)
        {
            this.Company = company;
            this.Street = street;
            this.PostalCode = postalCode;
            this.City = city;
            this.Country = country;
        }

        [JsonProperty("company", DefaultValueHandling = DefaultValueHandling.Include)]
        public string Company { get; set; }

        [JsonProperty("streetLines", DefaultValueHandling = DefaultValueHandling.Include)]
        public string Street { get; set; }

        [JsonProperty("zipCode", DefaultValueHandling = DefaultValueHandling.Include)]
        public string PostalCode { get; set; }

        [JsonProperty("city", DefaultValueHandling = DefaultValueHandling.Include)]
        public string City { get; set; }

        [JsonProperty("country", DefaultValueHandling = DefaultValueHandling.Include)]
        public CountryCode Country { get; set; }
    }

    public class UpdateDeviceLabelsBodyInput
    {
        public UpdateDeviceLabelsBodyInput(string[] labels)
        {
            this.Labels = labels;
        }

        [JsonProperty("labels", DefaultValueHandling = DefaultValueHandling.Include)]
        public string[] Labels { get; set; }
    }

    public class UpdateDeviceNotificationBodyInput
    {
        public UpdateDeviceNotificationBodyInput(bool infoNotificationEnabled, int infoNotificationLevelPercent, bool alertNotificationEnabled, int alertNotificationLevelPercent)
        {
            this.InfoNotificationEnabled = infoNotificationEnabled;
            this.InfoNotificationLevelPercent = infoNotificationLevelPercent;
            this.AlertNotificationEnabled = alertNotificationEnabled;
            this.AlertNotificationLevelPercent = alertNotificationLevelPercent;
        }

        [JsonProperty("notificationInfoEnabled", DefaultValueHandling = DefaultValueHandling.Include)]
        public bool InfoNotificationEnabled { get; set; }

        [JsonProperty("notificationInfoPercentage", DefaultValueHandling = DefaultValueHandling.Include)]
        public int InfoNotificationLevelPercent { get; set; }

        [JsonProperty("notificationAlertEnabled", DefaultValueHandling = DefaultValueHandling.Include)]
        public bool AlertNotificationEnabled { get; set; }

        [JsonProperty("notificationAlertPercentage", DefaultValueHandling = DefaultValueHandling.Include)]
        public int AlertNotificationLevelPercent { get; set; }
    }

    public class UpdateDeviceLockBodyInput
    {
        public UpdateDeviceLockBodyInput(bool locked)
        {
            this.Locked = locked;
        }

        [JsonProperty("isLocked", DefaultValueHandling = DefaultValueHandling.Include)]
        public bool Locked { get; set; }
    }

    public class MoveDeviceToPartnerBodyInput
    {
        public MoveDeviceToPartnerBodyInput(string targetPartner)
        {
            this.TargetPartner = targetPartner;
        }

        [JsonProperty("partnerId", DefaultValueHandling = DefaultValueHandling.Include)]
        public string TargetPartner { get; set; }
    }

    public class CancelDeviceRequest
    {
        [JsonProperty("cancelAt")]
        public CancelDeviceRequestCancelAtType CancelAt { get; set; }
    }

    public class CancelDeviceRequestCancelAtType
    {
        [JsonProperty("year")]
        public int CancelAtYear { get; set; }

        [JsonProperty("month")]
        public int CancelAtMonth { get; set; }

        [JsonProperty("day")]
        public int CancelAtDay { get; set; }
    }

    public class CancelDeviceBodyInput
    {
        public CancelDeviceBodyInput(BodyInputCancelAtType cancelAt)
        {
            this.CancelAt = cancelAt;
        }

        [JsonProperty("cancelAt", DefaultValueHandling = DefaultValueHandling.Include)]
        public BodyInputCancelAtType CancelAt { get; set; }
    }

    public class BodyInputCancelAtType
    {
        public BodyInputCancelAtType(int cancelAtYear, int cancelAtMonth, int cancelAtDay)
        {
            this.CancelAtYear = cancelAtYear;
            this.CancelAtMonth = cancelAtMonth;
            this.CancelAtDay = cancelAtDay;
        }

        [JsonProperty("year", DefaultValueHandling = DefaultValueHandling.Include)]
        public int CancelAtYear { get; set; }

        [JsonProperty("month", DefaultValueHandling = DefaultValueHandling.Include)]
        public int CancelAtMonth { get; set; }

        [JsonProperty("day", DefaultValueHandling = DefaultValueHandling.Include)]
        public int CancelAtDay { get; set; }
    }

    public class UpdateDeviceProductBodyInput
    {
        public UpdateDeviceProductBodyInput(string productId)
        {
            this.ProductId = productId;
        }

        [JsonProperty("productId", DefaultValueHandling = DefaultValueHandling.Include)]
        public string ProductId { get; set; }
    }

    public class SetDeviceTankCustomBodyInput
    {
        public SetDeviceTankCustomBodyInput(double tankHeightCm, double sensorOffsetCm, int tankVolumeL, bool volumeIsUsableVolume, BodyInputTankShapeType tankShape, MountingType mountingType, string productId)
        {
            this.TankHeightCm = tankHeightCm;
            this.SensorOffsetCm = sensorOffsetCm;
            this.TankVolumeL = tankVolumeL;
            this.VolumeIsUsableVolume = volumeIsUsableVolume;
            this.TankShape = tankShape;
            this.MountingType = mountingType;
            this.ProductId = productId;
        }

        [JsonProperty("heightCm", DefaultValueHandling = DefaultValueHandling.Include)]
        public double TankHeightCm { get; set; }

        [JsonProperty("offsetCm", DefaultValueHandling = DefaultValueHandling.Include)]
        public double SensorOffsetCm { get; set; }

        [JsonProperty("volumeL", DefaultValueHandling = DefaultValueHandling.Include)]
        public int TankVolumeL { get; set; }

        [JsonProperty("isUsableVolume", DefaultValueHandling = DefaultValueHandling.Include)]
        public bool VolumeIsUsableVolume { get; set; }

        [JsonProperty("shape", DefaultValueHandling = DefaultValueHandling.Include)]
        public BodyInputTankShapeType TankShape { get; set; }

        [JsonProperty("mountingType", DefaultValueHandling = DefaultValueHandling.Include)]
        public MountingType MountingType { get; set; }

        [JsonProperty("productId", DefaultValueHandling = DefaultValueHandling.Include)]
        public string ProductId { get; set; }
    }

    [Newtonsoft.Json.JsonConverter(typeof(Newtonsoft.Json.Converters.StringEnumConverter))]
    public enum BodyInputTankShapeType
    {
        [EnumMember(Value = "SQUARED")]
        Squared,
        [EnumMember(Value = "VERTICAL_CYLINDER")]
        VerticalCylinder,
        [EnumMember(Value = "ROUNDED")]
        Rounded,
        [EnumMember(Value = "CYLINDER")]
        Cylinder
    }

    [Newtonsoft.Json.JsonConverter(typeof(Newtonsoft.Json.Converters.StringEnumConverter))]
    public enum MountingType
    {
        [EnumMember(Value = "ADHESIVE")]
        Adhesive,
        [EnumMember(Value = "SCREW")]
        Screw
    }

    public class SetDeviceTankPredefinedBodyInput
    {
        public SetDeviceTankPredefinedBodyInput(string tankTypeId, int numberOfTanks, double sensorOffsetCm, MountingType mountingType, string productId)
        {
            this.TankTypeId = tankTypeId;
            this.NumberOfTanks = numberOfTanks;
            this.SensorOffsetCm = sensorOffsetCm;
            this.MountingType = mountingType;
            this.ProductId = productId;
        }

        [JsonProperty("storageTypeId", DefaultValueHandling = DefaultValueHandling.Include)]
        public string TankTypeId { get; set; }

        [JsonProperty("storageCount", DefaultValueHandling = DefaultValueHandling.Include)]
        public int NumberOfTanks { get; set; }

        [JsonProperty("offsetTopCm", DefaultValueHandling = DefaultValueHandling.Include)]
        public double SensorOffsetCm { get; set; }

        [JsonProperty("mountingType", DefaultValueHandling = DefaultValueHandling.Include)]
        public MountingType MountingType { get; set; }

        [JsonProperty("productId", DefaultValueHandling = DefaultValueHandling.Include)]
        public string ProductId { get; set; }
    }

    public class SetDeviceSiloBodyInput
    {
        public SetDeviceSiloBodyInput(double siloHeightCm, double siloWidthCm, double siloLengthCm, double siloTopOffsetCm, double siloSideOffsetCm, BodyInputSiloStoreTypeType siloStoreType, BodyInputSiloMountingType siloMounting, int siloCapacityKg, string productId)
        {
            this.SiloHeightCm = siloHeightCm;
            this.SiloWidthCm = siloWidthCm;
            this.SiloLengthCm = siloLengthCm;
            this.SiloTopOffsetCm = siloTopOffsetCm;
            this.SiloSideOffsetCm = siloSideOffsetCm;
            this.SiloStoreType = siloStoreType;
            this.SiloMounting = siloMounting;
            this.SiloCapacityKg = siloCapacityKg;
            this.ProductId = productId;
        }

        [JsonProperty("heightCm", DefaultValueHandling = DefaultValueHandling.Include)]
        public double SiloHeightCm { get; set; }

        [JsonProperty("widthCm", DefaultValueHandling = DefaultValueHandling.Include)]
        public double SiloWidthCm { get; set; }

        [JsonProperty("lengthCm", DefaultValueHandling = DefaultValueHandling.Include)]
        public double SiloLengthCm { get; set; }

        [JsonProperty("offsetTopCm", DefaultValueHandling = DefaultValueHandling.Include)]
        public double SiloTopOffsetCm { get; set; }

        [JsonProperty("offsetSideCm", DefaultValueHandling = DefaultValueHandling.Include)]
        public double SiloSideOffsetCm { get; set; }

        [JsonProperty("storeType", DefaultValueHandling = DefaultValueHandling.Include)]
        public BodyInputSiloStoreTypeType SiloStoreType { get; set; }

        [JsonProperty("mounting", DefaultValueHandling = DefaultValueHandling.Include)]
        public BodyInputSiloMountingType SiloMounting { get; set; }

        [JsonProperty("massKg", DefaultValueHandling = DefaultValueHandling.Include)]
        public int SiloCapacityKg { get; set; }

        [JsonProperty("productId", DefaultValueHandling = DefaultValueHandling.Include)]
        public string ProductId { get; set; }
    }

    [Newtonsoft.Json.JsonConverter(typeof(Newtonsoft.Json.Converters.StringEnumConverter))]
    public enum BodyInputSiloStoreTypeType
    {
        [EnumMember(Value = "SACK_SILO")]
        SackSilo,
        [EnumMember(Value = "BUNKER_CONVEYOR")]
        BunkerConveyor,
        [EnumMember(Value = "BUNKER_PROBE")]
        BunkerProbe
    }

    [Newtonsoft.Json.JsonConverter(typeof(Newtonsoft.Json.Converters.StringEnumConverter))]
    public enum BodyInputSiloMountingType
    {
        [EnumMember(Value = "CEILING_VERTICAL")]
        CeilingVertical,
        [EnumMember(Value = "CEILING_DIAGONAL")]
        CeilingDiagonal,
        [EnumMember(Value = "PIPE_DIAGONAL")]
        PipeDiagonal,
        [EnumMember(Value = "PIPE_VERTICAL")]
        PipeVertical
    }

    public class UpdatePartnerNameBodyInput
    {
        public UpdatePartnerNameBodyInput(string newPartnerName)
        {
            this.NewPartnerName = newPartnerName;
        }

        [JsonProperty("name", DefaultValueHandling = DefaultValueHandling.Include)]
        public string NewPartnerName { get; set; }
    }

    public class UpdatePartnerInternalIdBodyInput
    {
        public UpdatePartnerInternalIdBodyInput(string newPartnerInternalId)
        {
            this.NewPartnerInternalId = newPartnerInternalId;
        }

        [JsonProperty("internalId", DefaultValueHandling = DefaultValueHandling.Include)]
        public string NewPartnerInternalId { get; set; }
    }

    public class UpdatePartnerNotificationEmailsBodyInput
    {
        public UpdatePartnerNotificationEmailsBodyInput(string[] notificationEmails)
        {
            this.NotificationEmails = notificationEmails;
        }

        [JsonProperty("notificationEmails", DefaultValueHandling = DefaultValueHandling.Include)]
        public string[] NotificationEmails { get; set; }
    }

    public class UpdatePartnerProductsBodyInput
    {
        public UpdatePartnerProductsBodyInput(string[] productIds)
        {
            this.ProductIds = productIds;
        }

        [JsonProperty("productIds", DefaultValueHandling = DefaultValueHandling.Include)]
        public string[] ProductIds { get; set; }
    }

    public class CreateProductBodyInput
    {
        public CreateProductBodyInput(string productName, string productCode, BodyInputProductTypeType productType, string imageUrl, int measurementInterval, double safetyMargin, BodyInput_100PercentBasisType _100PercentBasis, string[] partnerIds)
        {
            this.ProductName = productName;
            this.ProductCode = productCode;
            this.ProductType = productType;
            this.ImageUrl = imageUrl;
            this.MeasurementInterval = measurementInterval;
            this.SafetyMargin = safetyMargin;
            this._100PercentBasis = _100PercentBasis;
            this.PartnerIds = partnerIds;
        }

        [JsonProperty("name", DefaultValueHandling = DefaultValueHandling.Include)]
        public string ProductName { get; set; }

        [JsonProperty("code", DefaultValueHandling = DefaultValueHandling.Include)]
        public string ProductCode { get; set; }

        [JsonProperty("type", DefaultValueHandling = DefaultValueHandling.Include)]
        public BodyInputProductTypeType ProductType { get; set; }

        [JsonProperty("densityKgpl")]
        public double? DensityKgPerL { get; set; }

        [JsonProperty("imageUrl", DefaultValueHandling = DefaultValueHandling.Include)]
        public string ImageUrl { get; set; }

        [JsonProperty("measurementInterval", DefaultValueHandling = DefaultValueHandling.Include)]
        public int MeasurementInterval { get; set; }

        [JsonProperty("safetyMargin", DefaultValueHandling = DefaultValueHandling.Include)]
        public double SafetyMargin { get; set; }

        [JsonProperty("displayAs100Percent", DefaultValueHandling = DefaultValueHandling.Include)]
        public BodyInput_100PercentBasisType _100PercentBasis { get; set; }

        [JsonProperty("partnerIds", DefaultValueHandling = DefaultValueHandling.Include)]
        public string[] PartnerIds { get; set; }

        [JsonProperty("offlineNotification")]
        public BodyInputOfflineNotificationType OfflineNotification { get; set; }

        [JsonProperty("meteringTime")]
        public BodyInputMeteringTimeType MeteringTime { get; set; }
    }

    [Newtonsoft.Json.JsonConverter(typeof(Newtonsoft.Json.Converters.StringEnumConverter))]
    public enum BodyInputProductTypeType
    {
        [EnumMember(Value = "HEATING_OIL")]
        HeatingOil,
        [EnumMember(Value = "LPG")]
        Lpg,
        [EnumMember(Value = "DIESEL")]
        Diesel,
        [EnumMember(Value = "LUBRICANT")]
        Lubricant,
        [EnumMember(Value = "PELLETS")]
        Pellets,
        [EnumMember(Value = "WASTE")]
        Waste,
        [EnumMember(Value = "WASTE_OIL")]
        WasteOil,
        [EnumMember(Value = "USED_COOKING_OIL")]
        UsedCookingOil,
        [EnumMember(Value = "WATER")]
        Water,
        [EnumMember(Value = "AD_BLUE")]
        ADBlue,
        [EnumMember(Value = "COOLANT")]
        Coolant,
        [EnumMember(Value = "HVO")]
        Hvo,
        [EnumMember(Value = "OTHER")]
        Other
    }

    [Newtonsoft.Json.JsonConverter(typeof(Newtonsoft.Json.Converters.StringEnumConverter))]
    public enum BodyInput_100PercentBasisType
    {
        [EnumMember(Value = "USABLE_VOLUME")]
        UsableVolume,
        [EnumMember(Value = "TOTAL_VOLUME")]
        TotalVolume
    }

    public class BodyInputOfflineNotificationType
    {
        [JsonProperty("enabled")]
        public bool? OfflineNotificationEnabled { get; set; }

        [JsonProperty("countFirst")]
        public int? OfflineNotificationFirstCount { get; set; }

        [JsonProperty("countSecond")]
        public int? OfflineNotificationSecondCount { get; set; }

        [JsonProperty("countRecurring")]
        public int? OfflineNotificationRecurringCount { get; set; }
    }

    public class BodyInputMeteringTimeType
    {
        [JsonProperty("hour")]
        public int? MeteringHour { get; set; }

        [JsonProperty("minute")]
        public int? MeteringMinute { get; set; }
    }
}

namespace Microsoft.Azure.Workflows.Sdk
{
    using Microsoft.Azure.Workflows.Sdk.Connectors.Foxinsights;

    public partial class WorkflowManagedActions
    {
        public FoxinsightsActions Foxinsights(string connectionId) => new FoxinsightsActions(connectionId);
    }

    public partial class WorkflowManagedTriggers
    {
        public FoxinsightsTriggers Foxinsights(string connectionId) => new FoxinsightsTriggers(connectionId);
    }
}