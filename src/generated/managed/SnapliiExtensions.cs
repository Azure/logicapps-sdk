//------------------------------------------------------------
// Copyright (c) Microsoft Corporation.  All rights reserved.
//------------------------------------------------------------

namespace Microsoft.Azure.Workflows.Sdk.Connectors.Snaplii
{
    using System.Linq.Expressions;
    using Microsoft.Azure.Workflows.Sdk.Expressions;
    using System.Runtime.Serialization;
    using Newtonsoft.Json;
    using Newtonsoft.Json.Linq;

    public class SnapliiActions([ConnectionName] string connectionId)
    {
        [ConnectorOperation(Type = ConnectorType.ApiManagement, ConnectorName = "snaplii")]
        public IBodyWorkflowAction<CatalogResponse, ApiConnectionActionConfiguration> ListCardBrands()
        {
            return new DeferredBodyAction<CatalogResponse, ApiConnectionActionConfiguration>(() =>
            {
                var apiCallPath = "/v2/card-brands";
                var apiCallHttpMethod = "get";
                var callPayload = new ApiConnectionActionInput(apiCallPath, apiCallHttpMethod, connectionId);
                callPayload.Queries["channel"] = Convert.ToString("HOME_PAGE");
                return new ApiConnectionAction<CatalogResponse>(callPayload);
            });
        }

        [ConnectorOperation(Type = ConnectorType.ApiManagement, ConnectorName = "snaplii")]
        public IBodyWorkflowAction<CardBrandResponse, ApiConnectionActionConfiguration> GetCardBrand(Expression<Func<string>> cardBrandId)
        {
            var __workflow_cardBrandId = WorkflowExpression.Compile(cardBrandId, nameof(cardBrandId), required: true);
            return new DeferredBodyAction<CardBrandResponse, ApiConnectionActionConfiguration>(() =>
            {
                var apiCallPath = ExpressionConverter.Convert(WorkflowExpression.GeneratedPath("/v2/card-brands/{0}", __workflow_cardBrandId.WithUrlEncoding(1)));
                var apiCallHttpMethod = "get";
                var callPayload = new ApiConnectionActionInput(apiCallPath, apiCallHttpMethod, connectionId);
                callPayload.Queries["showDetail"] = Convert.ToString(true);
                return new ApiConnectionAction<CardBrandResponse>(callPayload);
            });
        }

        [ConnectorOperation(Type = ConnectorType.ApiManagement, ConnectorName = "snaplii")]
        public IBodyWorkflowAction<BalanceResponse, ApiConnectionActionConfiguration> GetBalance()
        {
            return new DeferredBodyAction<BalanceResponse, ApiConnectionActionConfiguration>(() =>
            {
                var apiCallPath = "/v2/balance";
                var apiCallHttpMethod = "get";
                var callPayload = new ApiConnectionActionInput(apiCallPath, apiCallHttpMethod, connectionId);
                return new ApiConnectionAction<BalanceResponse>(callPayload);
            });
        }

        [ConnectorOperation(Type = ConnectorType.ApiManagement, ConnectorName = "snaplii")]
        public IBodyWorkflowAction<QuoteResponse, ApiConnectionActionConfiguration> QuoteOrder(Expression<Func<BodyInput>> body)
        {
            var __workflow_body = WorkflowExpression.Compile(body, nameof(body), required: true);
            return new DeferredBodyAction<QuoteResponse, ApiConnectionActionConfiguration>(() =>
            {
                var apiCallPath = "/v2/quote";
                var apiCallHttpMethod = "post";
                var callPayload = new ApiConnectionActionInput(apiCallPath, apiCallHttpMethod, connectionId);
                callPayload.Body = ExpressionConverter.ConvertO(__workflow_body);
                return new ApiConnectionAction<QuoteResponse>(callPayload);
            });
        }
    }

    public class SnapliiTriggers([ConnectionName] string connectionId)
    {
    }

    public class CatalogResponse
    {
        [JsonProperty("categories")]
        public JToken[] Categories { get; set; }
    }

    public class CardBrandResponse
    {
        [JsonProperty("cardBrandId")]
        public string CardBrandId { get; set; }

        [JsonProperty("cards")]
        public CardTemplate[] Cards { get; set; }

        [JsonProperty("data")]
        public CardBrand Data { get; set; }
    }

    public class CardTemplate
    {
        [JsonProperty("cardTemplateId")]
        public string CardTemplateId { get; set; }

        [JsonProperty("faceValueRules")]
        public FaceValueRules FaceValueRules { get; set; }

        [JsonProperty("discount")]
        public string Discount { get; set; }

        [JsonProperty("regularDiscount")]
        public string RegularDiscount { get; set; }
    }

    public class FaceValueRules
    {
        [JsonProperty("type")]
        public FaceValueRulesTypeType Type { get; set; }

        [JsonProperty("priceStart")]
        public string PriceStart { get; set; }

        [JsonProperty("priceEnd")]
        public string PriceEnd { get; set; }
    }

    [Newtonsoft.Json.JsonConverter(typeof(Newtonsoft.Json.Converters.StringEnumConverter))]
    public enum FaceValueRulesTypeType
    {
        [EnumMember(Value = "FIXED")]
        Fixed,
        [EnumMember(Value = "VARIABLE")]
        Variable
    }

    public class CardBrand
    {
        [JsonProperty("cardBrandId")]
        public string CardBrandId { get; set; }

        [JsonProperty("cards")]
        public CardTemplate[] Cards { get; set; }
    }

    public class BalanceResponse
    {
        [JsonProperty("balance")]
        public string Balance { get; set; }

        [JsonProperty("data")]
        public BalanceResponseDataType Data { get; set; }
    }

    public class BalanceResponseDataType
    {
        [JsonProperty("balance")]
        public string Balance { get; set; }
    }

    public class QuoteResponse
    {
        [JsonProperty("orderAmount")]
        public string OrderAmount { get; set; }

        [JsonProperty("primaryPayAmount")]
        public string PrimaryPayAmount { get; set; }

        [JsonProperty("voucherAmount")]
        public string VoucherAmount { get; set; }

        [JsonProperty("cashbackUseAmount")]
        public string CashbackUseAmount { get; set; }

        [JsonProperty("voucherName")]
        public string VoucherName { get; set; }
    }

    public class BodyInput
    {
        public BodyInput(OrderInfo orderInfo)
        {
            this.OrderInfo = orderInfo;
        }

        [JsonProperty("orderInfo", DefaultValueHandling = DefaultValueHandling.Include)]
        public OrderInfo OrderInfo { get; set; }

        [JsonProperty("paymentContext", DefaultValueHandling = DefaultValueHandling.Include)]
        public PaymentContext PaymentContext { get; set; } = new PaymentContext();
    }

    public class OrderInfo
    {
        public OrderInfo(OrderItem item)
        {
            this.Item = item;
        }

        [JsonProperty("orderType", DefaultValueHandling = DefaultValueHandling.Include)]
        internal OrderInfoOrderTypeType OrderType { get; set; } = global::Microsoft.Azure.Workflows.Sdk.Connectors.Snaplii.OrderInfoOrderTypeType.GiftCard;

        [JsonProperty("item", DefaultValueHandling = DefaultValueHandling.Include)]
        public OrderItem Item { get; set; }

        [JsonProperty("orderContext", DefaultValueHandling = DefaultValueHandling.Include)]
        public OrderContext OrderContext { get; set; } = new OrderContext();

        [JsonProperty("businessChannel", DefaultValueHandling = DefaultValueHandling.Include)]
        internal OrderInfoBusinessChannelType BusinessChannel { get; set; } = global::Microsoft.Azure.Workflows.Sdk.Connectors.Snaplii.OrderInfoBusinessChannelType.App;
    }

    [Newtonsoft.Json.JsonConverter(typeof(Newtonsoft.Json.Converters.StringEnumConverter))]
    public enum OrderInfoOrderTypeType
    {
        [EnumMember(Value = "GIFT_CARD")]
        GiftCard
    }

    public class OrderItem
    {
        public OrderItem(string itemId, string price)
        {
            this.ItemId = itemId;
            this.Price = price;
        }

        [JsonProperty("itemId", DefaultValueHandling = DefaultValueHandling.Include)]
        public string ItemId { get; set; }

        [JsonProperty("price", DefaultValueHandling = DefaultValueHandling.Include)]
        public string Price { get; set; }
    }

    public class OrderContext
    {
        [JsonProperty("giftOrder", DefaultValueHandling = DefaultValueHandling.Include)]
        internal OrderContextGiftOrderType GiftOrder { get; set; } = global::Microsoft.Azure.Workflows.Sdk.Connectors.Snaplii.OrderContextGiftOrderType.False;
    }

    [Newtonsoft.Json.JsonConverter(typeof(Newtonsoft.Json.Converters.StringEnumConverter))]
    public enum OrderContextGiftOrderType
    {
        [EnumMember(Value = "false")]
        False
    }

    [Newtonsoft.Json.JsonConverter(typeof(Newtonsoft.Json.Converters.StringEnumConverter))]
    public enum OrderInfoBusinessChannelType
    {
        [EnumMember(Value = "APP")]
        App
    }

    public class PaymentContext
    {
        [JsonProperty("specifiedPrimaryPaymentMethod", DefaultValueHandling = DefaultValueHandling.Include)]
        internal string SpecifiedPrimaryPaymentMethod { get; set; } = "SNAPLII_CREDIT";

        [JsonProperty("voucherOption", DefaultValueHandling = DefaultValueHandling.Include)]
        public PaymentContextVoucherOptionType VoucherOption { get; set; } = global::Microsoft.Azure.Workflows.Sdk.Connectors.Snaplii.PaymentContextVoucherOptionType.BestFit;

        [JsonProperty("cashbackOption", DefaultValueHandling = DefaultValueHandling.Include)]
        public PaymentContextCashbackOptionType CashbackOption { get; set; } = global::Microsoft.Azure.Workflows.Sdk.Connectors.Snaplii.PaymentContextCashbackOptionType.Use;

        [JsonProperty("specifiedVoucher")]
        public string SpecifiedVoucher { get; set; }
    }

    [Newtonsoft.Json.JsonConverter(typeof(Newtonsoft.Json.Converters.StringEnumConverter))]
    public enum PaymentContextVoucherOptionType
    {
        [EnumMember(Value = "BEST_FIT")]
        BestFit,
        [EnumMember(Value = "USE")]
        Use,
        [EnumMember(Value = "NOT_USE")]
        NotUse
    }

    [Newtonsoft.Json.JsonConverter(typeof(Newtonsoft.Json.Converters.StringEnumConverter))]
    public enum PaymentContextCashbackOptionType
    {
        [EnumMember(Value = "USE")]
        Use,
        [EnumMember(Value = "NOT_USE")]
        NotUse
    }
}

namespace Microsoft.Azure.Workflows.Sdk
{
    using Microsoft.Azure.Workflows.Sdk.Connectors.Snaplii;

    public partial class WorkflowManagedActions
    {
        public SnapliiActions Snaplii(string connectionId) => new SnapliiActions(connectionId);
    }

    public partial class WorkflowManagedTriggers
    {
        public SnapliiTriggers Snaplii(string connectionId) => new SnapliiTriggers(connectionId);
    }
}