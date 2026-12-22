//------------------------------------------------------------
// Copyright (c) Microsoft Corporation.  All rights reserved.
//------------------------------------------------------------

namespace Microsoft.Azure.Workflows.Sdk.Connectors.Cloro
{
    using System.Linq.Expressions;
    using Microsoft.Azure.Workflows.Sdk.Expressions;
    using System.Runtime.Serialization;
    using Newtonsoft.Json;
    using Newtonsoft.Json.Linq;

    public class CloroActions([ConnectionName] string connectionId)
    {
        [ConnectorOperation(Type = ConnectorType.ApiManagement, ConnectorName = "cloro")]
        public IBodyWorkflowAction<GoogleSearchResponse, ApiConnectionActionConfiguration> SearchGoogle(Expression<Func<SearchGoogleBodyInput>> body)
        {
            var __workflow_body = WorkflowExpression.Compile(body, nameof(body), required: true);
            return new DeferredBodyAction<GoogleSearchResponse, ApiConnectionActionConfiguration>(() =>
            {
                var apiCallPath = "/v1/monitor/google";
                var apiCallHttpMethod = "post";
                var callPayload = new ApiConnectionActionInput(apiCallPath, apiCallHttpMethod, connectionId);
                callPayload.Body = ExpressionConverter.ConvertO(__workflow_body);
                return new ApiConnectionAction<GoogleSearchResponse>(callPayload);
            });
        }

        [ConnectorOperation(Type = ConnectorType.ApiManagement, ConnectorName = "cloro")]
        public IBodyWorkflowAction<GoogleNewsResponse, ApiConnectionActionConfiguration> SearchGoogleNews(Expression<Func<SearchGoogleNewsBodyInput>> body)
        {
            var __workflow_body = WorkflowExpression.Compile(body, nameof(body), required: true);
            return new DeferredBodyAction<GoogleNewsResponse, ApiConnectionActionConfiguration>(() =>
            {
                var apiCallPath = "/v1/monitor/google/news";
                var apiCallHttpMethod = "post";
                var callPayload = new ApiConnectionActionInput(apiCallPath, apiCallHttpMethod, connectionId);
                callPayload.Body = ExpressionConverter.ConvertO(__workflow_body);
                return new ApiConnectionAction<GoogleNewsResponse>(callPayload);
            });
        }

        [ConnectorOperation(Type = ConnectorType.ApiManagement, ConnectorName = "cloro")]
        public IBodyWorkflowAction<ChatGptResponse, ApiConnectionActionConfiguration> GetChatGptAnswer(Expression<Func<GetChatGptAnswerBodyInput>> body)
        {
            var __workflow_body = WorkflowExpression.Compile(body, nameof(body), required: true);
            return new DeferredBodyAction<ChatGptResponse, ApiConnectionActionConfiguration>(() =>
            {
                var apiCallPath = "/v1/monitor/chatgpt";
                var apiCallHttpMethod = "post";
                var callPayload = new ApiConnectionActionInput(apiCallPath, apiCallHttpMethod, connectionId);
                callPayload.Body = ExpressionConverter.ConvertO(__workflow_body);
                return new ApiConnectionAction<ChatGptResponse>(callPayload);
            });
        }

        [ConnectorOperation(Type = ConnectorType.ApiManagement, ConnectorName = "cloro")]
        public IBodyWorkflowAction<GeminiResponse, ApiConnectionActionConfiguration> GetGeminiAnswer(Expression<Func<GetBingAiModeAnswerBodyInput>> body)
        {
            var __workflow_body = WorkflowExpression.Compile(body, nameof(body), required: true);
            return new DeferredBodyAction<GeminiResponse, ApiConnectionActionConfiguration>(() =>
            {
                var apiCallPath = "/v1/monitor/gemini";
                var apiCallHttpMethod = "post";
                var callPayload = new ApiConnectionActionInput(apiCallPath, apiCallHttpMethod, connectionId);
                callPayload.Body = ExpressionConverter.ConvertO(__workflow_body);
                return new ApiConnectionAction<GeminiResponse>(callPayload);
            });
        }

        [ConnectorOperation(Type = ConnectorType.ApiManagement, ConnectorName = "cloro")]
        public IBodyWorkflowAction<AiModeResponse, ApiConnectionActionConfiguration> GetGoogleAiModeAnswer(Expression<Func<GetGoogleAiModeAnswerBodyInput>> body)
        {
            var __workflow_body = WorkflowExpression.Compile(body, nameof(body), required: true);
            return new DeferredBodyAction<AiModeResponse, ApiConnectionActionConfiguration>(() =>
            {
                var apiCallPath = "/v1/monitor/aimode";
                var apiCallHttpMethod = "post";
                var callPayload = new ApiConnectionActionInput(apiCallPath, apiCallHttpMethod, connectionId);
                callPayload.Body = ExpressionConverter.ConvertO(__workflow_body);
                return new ApiConnectionAction<AiModeResponse>(callPayload);
            });
        }

        [ConnectorOperation(Type = ConnectorType.ApiManagement, ConnectorName = "cloro")]
        public IBodyWorkflowAction<BingAiModeResponse, ApiConnectionActionConfiguration> GetBingAiModeAnswer(Expression<Func<GetBingAiModeAnswerBodyInput>> body)
        {
            var __workflow_body = WorkflowExpression.Compile(body, nameof(body), required: true);
            return new DeferredBodyAction<BingAiModeResponse, ApiConnectionActionConfiguration>(() =>
            {
                var apiCallPath = "/v1/monitor/bing/aimode";
                var apiCallHttpMethod = "post";
                var callPayload = new ApiConnectionActionInput(apiCallPath, apiCallHttpMethod, connectionId);
                callPayload.Body = ExpressionConverter.ConvertO(__workflow_body);
                return new ApiConnectionAction<BingAiModeResponse>(callPayload);
            });
        }
    }

    public class CloroTriggers([ConnectionName] string connectionId)
    {
    }

    public class GoogleSearchResponse
    {
        [JsonProperty("success")]
        public bool Success { get; set; }

        [JsonProperty("result")]
        public GoogleSearchResponseResultType Result { get; set; }
    }

    public class GoogleSearchResponseResultType
    {
        [JsonProperty("organicResults")]
        public GoogleSearchResponseResultTypeOrganicResultsTypeItem[] OrganicResults { get; set; }

        [JsonProperty("peopleAlsoAsk")]
        public GoogleSearchResponseResultTypePeopleAlsoAskTypeItem[] PeopleAlsoAsk { get; set; }

        [JsonProperty("relatedSearches")]
        public GoogleSearchResponseResultTypeRelatedSearchesTypeItem[] RelatedSearches { get; set; }

        [JsonProperty("aioverview")]
        public GoogleSearchResponseResultTypeAIOverviewType AIOverview { get; set; }

        [JsonProperty("ads")]
        public GoogleSearchResponseResultTypeAdsTypeItem[] Ads { get; set; }

        [JsonProperty("knowledgeGraph")]
        public GoogleSearchResponseResultTypeKnowledgeGraphType KnowledgeGraph { get; set; }

        [JsonProperty("localResults")]
        public GoogleSearchResponseResultTypeLocalResultsTypeItem[] LocalResults { get; set; }

        [JsonProperty("localResultsMoreLink")]
        public string LocalResultsMoreLink { get; set; }

        [JsonProperty("peopleAreSaying")]
        public GoogleSearchResponseResultTypePeopleAreSayingTypeItem[] PeopleAreSaying { get; set; }

        [JsonProperty("productResults")]
        public GoogleSearchResponseResultTypeProductResultsTypeItem[] ProductResults { get; set; }

        [JsonProperty("recipes")]
        public GoogleSearchResponseResultTypeRecipesTypeItem[] Recipes { get; set; }

        [JsonProperty("shoppingCards")]
        public GoogleSearchResponseResultTypeShoppingCardsTypeItem[] ShoppingCards { get; set; }
    }

    public class GoogleSearchResponseResultTypeOrganicResultsTypeItem
    {
        [JsonProperty("position")]
        public int ResultPosition { get; set; }

        [JsonProperty("title")]
        public string ResultTitle { get; set; }

        [JsonProperty("link")]
        public string ResultLink { get; set; }

        [JsonProperty("displayedLink")]
        public string DisplayedLink { get; set; }

        [JsonProperty("snippet")]
        public string ResultSnippet { get; set; }

        [JsonProperty("date")]
        public string ResultDate { get; set; }

        [JsonProperty("page")]
        public int ResultPage { get; set; }

        [JsonProperty("redirectLink")]
        public string ResultRedirectLink { get; set; }

        [JsonProperty("extensions")]
        public string[] ResultExtensions { get; set; }
    }

    public class GoogleSearchResponseResultTypePeopleAlsoAskTypeItem
    {
        [JsonProperty("question")]
        public string QuestionText { get; set; }

        [JsonProperty("type")]
        public string QuestionType { get; set; }

        [JsonProperty("title")]
        public string AnswerTitle { get; set; }

        [JsonProperty("link")]
        public string AnswerLink { get; set; }

        [JsonProperty("snippet")]
        public string AnswerSnippet { get; set; }
    }

    public class GoogleSearchResponseResultTypeRelatedSearchesTypeItem
    {
        [JsonProperty("query")]
        public string RelatedQuery { get; set; }

        [JsonProperty("link")]
        public string RelatedSearchLink { get; set; }
    }

    public class GoogleSearchResponseResultTypeAIOverviewType
    {
        [JsonProperty("text")]
        public string AIOverviewText { get; set; }

        [JsonProperty("sources")]
        public GoogleSearchResponseResultTypeAIOverviewTypeAIOverviewSourcesTypeItem[] AIOverviewSources { get; set; }
    }

    public class GoogleSearchResponseResultTypeAIOverviewTypeAIOverviewSourcesTypeItem
    {
        [JsonProperty("position")]
        public int SourcePosition { get; set; }

        [JsonProperty("url")]
        public string SourceUrl { get; set; }

        [JsonProperty("label")]
        public string SourceTitle { get; set; }

        [JsonProperty("description")]
        public string SourceDescription { get; set; }
    }

    public class GoogleSearchResponseResultTypeAdsTypeItem
    {
        [JsonProperty("position")]
        public double Position { get; set; }

        [JsonProperty("blockPosition")]
        public string BlockPosition { get; set; }

        [JsonProperty("type")]
        public string Type { get; set; }

        [JsonProperty("title")]
        public string Title { get; set; }

        [JsonProperty("url")]
        public string Url { get; set; }

        [JsonProperty("page")]
        public double Page { get; set; }

        [JsonProperty("displayedUrl")]
        public string DisplayedUrl { get; set; }

        [JsonProperty("domain")]
        public string Domain { get; set; }

        [JsonProperty("description")]
        public string Description { get; set; }

        [JsonProperty("category")]
        public string Category { get; set; }

        [JsonProperty("price")]
        public GoogleSearchResponseResultTypeAdsTypeItemPriceType Price { get; set; }

        [JsonProperty("oldPrice")]
        public GoogleSearchResponseResultTypeAdsTypeItemOldPriceType OldPrice { get; set; }

        [JsonProperty("store")]
        public string Store { get; set; }

        [JsonProperty("imageUrl")]
        public string ImageUrl { get; set; }

        [JsonProperty("sitelinks")]
        public GoogleSearchResponseResultTypeAdsTypeItemSitelinksTypeItem[] Sitelinks { get; set; }
    }

    public class GoogleSearchResponseResultTypeAdsTypeItemPriceType
    {
        [JsonProperty("value")]
        public double Value { get; set; }

        [JsonProperty("currency")]
        public string Currency { get; set; }

        [JsonProperty("raw")]
        public string Raw { get; set; }
    }

    public class GoogleSearchResponseResultTypeAdsTypeItemOldPriceType
    {
        [JsonProperty("value")]
        public double Value { get; set; }

        [JsonProperty("currency")]
        public string Currency { get; set; }

        [JsonProperty("raw")]
        public string Raw { get; set; }
    }

    public class GoogleSearchResponseResultTypeAdsTypeItemSitelinksTypeItem
    {
        [JsonProperty("url")]
        public string Url { get; set; }

        [JsonProperty("title")]
        public string Title { get; set; }

        [JsonProperty("description")]
        public string Description { get; set; }
    }

    public class GoogleSearchResponseResultTypeKnowledgeGraphType
    {
        [JsonProperty("title")]
        public string Title { get; set; }

        [JsonProperty("type")]
        public string Type { get; set; }

        [JsonProperty("kgmid")]
        public string Kgmid { get; set; }

        [JsonProperty("description")]
        public string Description { get; set; }

        [JsonProperty("imageUrl")]
        public string ImageUrl { get; set; }

        [JsonProperty("website")]
        public string Website { get; set; }

        [JsonProperty("menu")]
        public string Menu { get; set; }

        [JsonProperty("trailer")]
        public string Trailer { get; set; }

        [JsonProperty("source")]
        public GoogleSearchResponseResultTypeKnowledgeGraphTypeSourceType Source { get; set; }

        [JsonProperty("attributes")]
        public GoogleSearchResponseResultTypeKnowledgeGraphTypeAttributesTypeItem[] Attributes { get; set; }

        [JsonProperty("profiles")]
        public GoogleSearchResponseResultTypeKnowledgeGraphTypeProfilesTypeItem[] Profiles { get; set; }

        [JsonProperty("peopleAlsoSearchFor")]
        public GoogleSearchResponseResultTypeKnowledgeGraphTypePeopleAlsoSearchForTypeItem[] PeopleAlsoSearchFor { get; set; }

        [JsonProperty("thingsToKnow")]
        public GoogleSearchResponseResultTypeKnowledgeGraphTypeThingsToKnowTypeItem[] ThingsToKnow { get; set; }

        [JsonProperty("ratings")]
        public GoogleSearchResponseResultTypeKnowledgeGraphTypeRatingsTypeItem[] Ratings { get; set; }

        [JsonProperty("streamingOptions")]
        public GoogleSearchResponseResultTypeKnowledgeGraphTypeStreamingOptionsTypeItem[] StreamingOptions { get; set; }

        [JsonProperty("webRatings")]
        public GoogleSearchResponseResultTypeKnowledgeGraphTypeWebRatingsTypeItem[] WebRatings { get; set; }

        [JsonProperty("statsCard")]
        public GoogleSearchResponseResultTypeKnowledgeGraphTypeStatsCardType StatsCard { get; set; }

        [JsonProperty("socialPosts")]
        public GoogleSearchResponseResultTypeKnowledgeGraphTypeSocialPostsTypeItem[] SocialPosts { get; set; }

        [JsonProperty("notableAlumni")]
        public GoogleSearchResponseResultTypeKnowledgeGraphTypeNotableAlumniTypeItem[] NotableAlumni { get; set; }

        [JsonProperty("contact")]
        public GoogleSearchResponseResultTypeKnowledgeGraphTypeContactTypeItem[] Contact { get; set; }

        [JsonProperty("weather")]
        public GoogleSearchResponseResultTypeKnowledgeGraphTypeWeatherType Weather { get; set; }

        [JsonProperty("rating")]
        public GoogleSearchResponseResultTypeKnowledgeGraphTypeRatingType Rating { get; set; }

        [JsonProperty("admission")]
        public GoogleSearchResponseResultTypeKnowledgeGraphTypeAdmissionTypeItem[] Admission { get; set; }

        [JsonProperty("artworks")]
        public GoogleSearchResponseResultTypeKnowledgeGraphTypeArtworksTypeItem[] Artworks { get; set; }

        [JsonProperty("has3dModel")]
        public bool Has3dModel { get; set; }

        [JsonProperty("hotelOptions")]
        public GoogleSearchResponseResultTypeKnowledgeGraphTypeHotelOptionsTypeItem[] HotelOptions { get; set; }

        [JsonProperty("trendingProducts")]
        public GoogleSearchResponseResultTypeKnowledgeGraphTypeTrendingProductsTypeItem[] TrendingProducts { get; set; }

        [JsonProperty("merchantVideos")]
        public GoogleSearchResponseResultTypeKnowledgeGraphTypeMerchantVideosTypeItem[] MerchantVideos { get; set; }

        [JsonProperty("listenOn")]
        public GoogleSearchResponseResultTypeKnowledgeGraphTypeListenOnTypeItem[] ListenOn { get; set; }

        [JsonProperty("redirectLink")]
        public string RedirectLink { get; set; }
    }

    public class GoogleSearchResponseResultTypeKnowledgeGraphTypeSourceType
    {
        [JsonProperty("name")]
        public string Name { get; set; }

        [JsonProperty("link")]
        public string Link { get; set; }

        [JsonProperty("redirectLink")]
        public string RedirectLink { get; set; }
    }

    public class GoogleSearchResponseResultTypeKnowledgeGraphTypeAttributesTypeItem
    {
        [JsonProperty("key")]
        public string Key { get; set; }

        [JsonProperty("value")]
        public string Value { get; set; }
    }

    public class GoogleSearchResponseResultTypeKnowledgeGraphTypeProfilesTypeItem
    {
        [JsonProperty("name")]
        public string Name { get; set; }

        [JsonProperty("link")]
        public string Link { get; set; }

        [JsonProperty("redirectLink")]
        public string RedirectLink { get; set; }
    }

    public class GoogleSearchResponseResultTypeKnowledgeGraphTypePeopleAlsoSearchForTypeItem
    {
        [JsonProperty("name")]
        public string Name { get; set; }

        [JsonProperty("link")]
        public string Link { get; set; }

        [JsonProperty("redirectLink")]
        public string RedirectLink { get; set; }
    }

    public class GoogleSearchResponseResultTypeKnowledgeGraphTypeThingsToKnowTypeItem
    {
        [JsonProperty("label")]
        public string Label { get; set; }

        [JsonProperty("subtitle")]
        public string Subtitle { get; set; }
    }

    public class GoogleSearchResponseResultTypeKnowledgeGraphTypeRatingsTypeItem
    {
        [JsonProperty("platform")]
        public string Platform { get; set; }

        [JsonProperty("rating")]
        public string Rating { get; set; }

        [JsonProperty("link")]
        public string Link { get; set; }

        [JsonProperty("redirectLink")]
        public string RedirectLink { get; set; }
    }

    public class GoogleSearchResponseResultTypeKnowledgeGraphTypeStreamingOptionsTypeItem
    {
        [JsonProperty("platform")]
        public string Platform { get; set; }

        [JsonProperty("link")]
        public string Link { get; set; }

        [JsonProperty("redirectLink")]
        public string RedirectLink { get; set; }
    }

    public class GoogleSearchResponseResultTypeKnowledgeGraphTypeWebRatingsTypeItem
    {
        [JsonProperty("platform")]
        public string Platform { get; set; }

        [JsonProperty("rating")]
        public string Rating { get; set; }

        [JsonProperty("link")]
        public string Link { get; set; }

        [JsonProperty("votes")]
        public string Votes { get; set; }

        [JsonProperty("redirectLink")]
        public string RedirectLink { get; set; }
    }

    public class GoogleSearchResponseResultTypeKnowledgeGraphTypeStatsCardType
    {
        [JsonProperty("context")]
        public string Context { get; set; }

        [JsonProperty("stats")]
        public GoogleSearchResponseResultTypeKnowledgeGraphTypeStatsCardTypeStatsTypeItem[] Stats { get; set; }
    }

    public class GoogleSearchResponseResultTypeKnowledgeGraphTypeStatsCardTypeStatsTypeItem
    {
        [JsonProperty("label")]
        public string Label { get; set; }

        [JsonProperty("value")]
        public string Value { get; set; }
    }

    public class GoogleSearchResponseResultTypeKnowledgeGraphTypeSocialPostsTypeItem
    {
        [JsonProperty("platform")]
        public string Platform { get; set; }

        [JsonProperty("text")]
        public string Text { get; set; }

        [JsonProperty("link")]
        public string Link { get; set; }

        [JsonProperty("date")]
        public string Date { get; set; }

        [JsonProperty("redirectLink")]
        public string RedirectLink { get; set; }
    }

    public class GoogleSearchResponseResultTypeKnowledgeGraphTypeNotableAlumniTypeItem
    {
        [JsonProperty("name")]
        public string Name { get; set; }

        [JsonProperty("link")]
        public string Link { get; set; }

        [JsonProperty("redirectLink")]
        public string RedirectLink { get; set; }
    }

    public class GoogleSearchResponseResultTypeKnowledgeGraphTypeContactTypeItem
    {
        [JsonProperty("label")]
        public string Label { get; set; }

        [JsonProperty("url")]
        public string Url { get; set; }

        [JsonProperty("redirectLink")]
        public string RedirectLink { get; set; }
    }

    public class GoogleSearchResponseResultTypeKnowledgeGraphTypeWeatherType
    {
        [JsonProperty("temperature")]
        public string Temperature { get; set; }

        [JsonProperty("condition")]
        public string Condition { get; set; }
    }

    public class GoogleSearchResponseResultTypeKnowledgeGraphTypeRatingType
    {
        [JsonProperty("rating")]
        public string Rating { get; set; }

        [JsonProperty("count")]
        public string Count { get; set; }
    }

    public class GoogleSearchResponseResultTypeKnowledgeGraphTypeAdmissionTypeItem
    {
        [JsonProperty("provider")]
        public string Provider { get; set; }

        [JsonProperty("price")]
        public string Price { get; set; }

        [JsonProperty("link")]
        public string Link { get; set; }

        [JsonProperty("badge")]
        public string Badge { get; set; }

        [JsonProperty("redirectLink")]
        public string RedirectLink { get; set; }
    }

    public class GoogleSearchResponseResultTypeKnowledgeGraphTypeArtworksTypeItem
    {
        [JsonProperty("title")]
        public string Title { get; set; }

        [JsonProperty("link")]
        public string Link { get; set; }

        [JsonProperty("author")]
        public string Author { get; set; }

        [JsonProperty("redirectLink")]
        public string RedirectLink { get; set; }
    }

    public class GoogleSearchResponseResultTypeKnowledgeGraphTypeHotelOptionsTypeItem
    {
        [JsonProperty("provider")]
        public string Provider { get; set; }

        [JsonProperty("price")]
        public string Price { get; set; }

        [JsonProperty("link")]
        public string Link { get; set; }

        [JsonProperty("note")]
        public string Note { get; set; }

        [JsonProperty("redirectLink")]
        public string RedirectLink { get; set; }
    }

    public class GoogleSearchResponseResultTypeKnowledgeGraphTypeTrendingProductsTypeItem
    {
        [JsonProperty("title")]
        public string Title { get; set; }

        [JsonProperty("price")]
        public string Price { get; set; }

        [JsonProperty("link")]
        public string Link { get; set; }

        [JsonProperty("redirectLink")]
        public string RedirectLink { get; set; }
    }

    public class GoogleSearchResponseResultTypeKnowledgeGraphTypeMerchantVideosTypeItem
    {
        [JsonProperty("title")]
        public string Title { get; set; }

        [JsonProperty("link")]
        public string Link { get; set; }

        [JsonProperty("platform")]
        public string Platform { get; set; }

        [JsonProperty("duration")]
        public string Duration { get; set; }

        [JsonProperty("redirectLink")]
        public string RedirectLink { get; set; }
    }

    public class GoogleSearchResponseResultTypeKnowledgeGraphTypeListenOnTypeItem
    {
        [JsonProperty("platform")]
        public string Platform { get; set; }

        [JsonProperty("link")]
        public string Link { get; set; }

        [JsonProperty("redirectLink")]
        public string RedirectLink { get; set; }
    }

    public class GoogleSearchResponseResultTypeLocalResultsTypeItem
    {
        [JsonProperty("position")]
        public double Position { get; set; }

        [JsonProperty("title")]
        public string Title { get; set; }

        [JsonProperty("placeId")]
        public string PlaceId { get; set; }

        [JsonProperty("cid")]
        public string Cid { get; set; }

        [JsonProperty("link")]
        public string Link { get; set; }

        [JsonProperty("rating")]
        public double Rating { get; set; }

        [JsonProperty("reviews")]
        public string Reviews { get; set; }

        [JsonProperty("price")]
        public string Price { get; set; }

        [JsonProperty("type")]
        public string Type { get; set; }

        [JsonProperty("yearsInBusiness")]
        public string YearsInBusiness { get; set; }

        [JsonProperty("address")]
        public string Address { get; set; }

        [JsonProperty("phone")]
        public string Phone { get; set; }

        [JsonProperty("hours")]
        public string Hours { get; set; }

        [JsonProperty("description")]
        public string Description { get; set; }

        [JsonProperty("links")]
        public GoogleSearchResponseResultTypeLocalResultsTypeItemLinksType Links { get; set; }
    }

    public class GoogleSearchResponseResultTypeLocalResultsTypeItemLinksType
    {
        [JsonProperty("website")]
        public string Website { get; set; }

        [JsonProperty("directions")]
        public string Directions { get; set; }

        [JsonProperty("redirectLink")]
        public string RedirectLink { get; set; }
    }

    public class GoogleSearchResponseResultTypePeopleAreSayingTypeItem
    {
        [JsonProperty("position")]
        public double Position { get; set; }

        [JsonProperty("title")]
        public string Title { get; set; }

        [JsonProperty("link")]
        public string Link { get; set; }

        [JsonProperty("date")]
        public string Date { get; set; }

        [JsonProperty("redirectLink")]
        public string RedirectLink { get; set; }
    }

    public class GoogleSearchResponseResultTypeProductResultsTypeItem
    {
        [JsonProperty("title")]
        public string Title { get; set; }

        [JsonProperty("stores")]
        public GoogleSearchResponseResultTypeProductResultsTypeItemStoresTypeItem[] Stores { get; set; }

        [JsonProperty("aboutTheProduct")]
        public GoogleSearchResponseResultTypeProductResultsTypeItemAboutTheProductType AboutTheProduct { get; set; }

        [JsonProperty("specifications")]
        public JToken Specifications { get; set; }

        [JsonProperty("images")]
        public GoogleSearchResponseResultTypeProductResultsTypeItemImagesTypeItem[] Images { get; set; }

        [JsonProperty("rating")]
        public double Rating { get; set; }

        [JsonProperty("reviews")]
        public string Reviews { get; set; }

        [JsonProperty("variants")]
        public JToken[] Variants { get; set; }

        [JsonProperty("userReviews")]
        public JToken[] UserReviews { get; set; }

        [JsonProperty("relatedProducts")]
        public JToken[] RelatedProducts { get; set; }

        [JsonProperty("productDocid")]
        public string ProductDocid { get; set; }
    }

    public class GoogleSearchResponseResultTypeProductResultsTypeItemStoresTypeItem
    {
        [JsonProperty("name")]
        public string Name { get; set; }

        [JsonProperty("link")]
        public string Link { get; set; }

        [JsonProperty("redirectLink")]
        public string RedirectLink { get; set; }

        [JsonProperty("price")]
        public GoogleSearchResponseResultTypeProductResultsTypeItemStoresTypeItemPriceType Price { get; set; }

        [JsonProperty("installments")]
        public string Installments { get; set; }

        [JsonProperty("description")]
        public string Description { get; set; }

        [JsonProperty("buyingOptions")]
        public string[] BuyingOptions { get; set; }

        [JsonProperty("logo")]
        public string Logo { get; set; }

        [JsonProperty("shipping")]
        public string Shipping { get; set; }

        [JsonProperty("condition")]
        public string Condition { get; set; }

        [JsonProperty("rating")]
        public double Rating { get; set; }

        [JsonProperty("reviews")]
        public string Reviews { get; set; }
    }

    public class GoogleSearchResponseResultTypeProductResultsTypeItemStoresTypeItemPriceType
    {
        [JsonProperty("value")]
        public double Value { get; set; }

        [JsonProperty("currency")]
        public string Currency { get; set; }

        [JsonProperty("raw")]
        public string Raw { get; set; }
    }

    public class GoogleSearchResponseResultTypeProductResultsTypeItemAboutTheProductType
    {
        [JsonProperty("description")]
        public string Description { get; set; }

        [JsonProperty("features")]
        public string[] Features { get; set; }
    }

    public class GoogleSearchResponseResultTypeProductResultsTypeItemImagesTypeItem
    {
        [JsonProperty("mainUrl")]
        public string MainUrl { get; set; }

        [JsonProperty("thumbnailUrl")]
        public string ThumbnailUrl { get; set; }

        [JsonProperty("title")]
        public string Title { get; set; }
    }

    public class GoogleSearchResponseResultTypeRecipesTypeItem
    {
        [JsonProperty("position")]
        public double Position { get; set; }

        [JsonProperty("title")]
        public string Title { get; set; }

        [JsonProperty("link")]
        public string Link { get; set; }

        [JsonProperty("source")]
        public string Source { get; set; }

        [JsonProperty("rating")]
        public double Rating { get; set; }

        [JsonProperty("reviews")]
        public string Reviews { get; set; }

        [JsonProperty("totalTime")]
        public string TotalTime { get; set; }

        [JsonProperty("ingredients")]
        public string[] Ingredients { get; set; }

        [JsonProperty("thumbnail")]
        public string Thumbnail { get; set; }

        [JsonProperty("redirectLink")]
        public string RedirectLink { get; set; }
    }

    public class GoogleSearchResponseResultTypeShoppingCardsTypeItem
    {
        [JsonProperty("title")]
        public string Title { get; set; }

        [JsonProperty("position")]
        public int Position { get; set; }

        [JsonProperty("productResultToken")]
        public string ProductResultToken { get; set; }

        [JsonProperty("promoLabel")]
        public string PromoLabel { get; set; }

        [JsonProperty("category")]
        public string Category { get; set; }

        [JsonProperty("price")]
        public GoogleSearchResponseResultTypeShoppingCardsTypeItemPriceType Price { get; set; }

        [JsonProperty("oldPrice")]
        public GoogleSearchResponseResultTypeShoppingCardsTypeItemOldPriceType OldPrice { get; set; }

        [JsonProperty("store")]
        public string Store { get; set; }

        [JsonProperty("rating")]
        public double Rating { get; set; }

        [JsonProperty("reviews")]
        public string Reviews { get; set; }

        [JsonProperty("thumbnail")]
        public string Thumbnail { get; set; }
    }

    public class GoogleSearchResponseResultTypeShoppingCardsTypeItemPriceType
    {
        [JsonProperty("value")]
        public double Value { get; set; }

        [JsonProperty("currency")]
        public string Currency { get; set; }

        [JsonProperty("raw")]
        public string Raw { get; set; }
    }

    public class GoogleSearchResponseResultTypeShoppingCardsTypeItemOldPriceType
    {
        [JsonProperty("value")]
        public double Value { get; set; }

        [JsonProperty("currency")]
        public string Currency { get; set; }

        [JsonProperty("raw")]
        public string Raw { get; set; }
    }

    public class SearchGoogleBodyInput
    {
        public SearchGoogleBodyInput(string query)
        {
            this.Query = query;
        }

        [JsonProperty("query", DefaultValueHandling = DefaultValueHandling.Include)]
        public string Query { get; set; }

        [JsonProperty("country", DefaultValueHandling = DefaultValueHandling.Include)]
        public string Country { get; set; } = "US";

        [JsonProperty("hl")]
        public string Language { get; set; }

        [JsonProperty("location")]
        public string Location { get; set; }

        [JsonProperty("device")]
        public SearchGoogleBodyInputDeviceType? Device { get; set; }

        [JsonProperty("pages")]
        public int? Pages { get; set; }

        [JsonProperty("include")]
        public SearchGoogleBodyInputOptionsType Options { get; set; }
    }

    [Newtonsoft.Json.JsonConverter(typeof(Newtonsoft.Json.Converters.StringEnumConverter))]
    public enum SearchGoogleBodyInputDeviceType
    {
        [EnumMember(Value = "desktop")]
        Desktop,
        [EnumMember(Value = "mobile")]
        Mobile,
        [EnumMember(Value = "ios")]
        Ios,
        [EnumMember(Value = "android")]
        Android
    }

    public class SearchGoogleBodyInputOptionsType
    {
        [JsonProperty("aioverview")]
        public bool? IncludeAIOverview { get; set; }
    }

    public class GoogleNewsResponse
    {
        [JsonProperty("success")]
        public bool Success { get; set; }

        [JsonProperty("result")]
        public GoogleNewsResponseResultType Result { get; set; }
    }

    public class GoogleNewsResponseResultType
    {
        [JsonProperty("newsResults")]
        public GoogleNewsResponseResultTypeNewsResultsTypeItem[] NewsResults { get; set; }
    }

    public class GoogleNewsResponseResultTypeNewsResultsTypeItem
    {
        [JsonProperty("position")]
        public int ArticlePosition { get; set; }

        [JsonProperty("title")]
        public string ArticleTitle { get; set; }

        [JsonProperty("link")]
        public string ArticleLink { get; set; }

        [JsonProperty("snippet")]
        public string ArticleSnippet { get; set; }

        [JsonProperty("source")]
        public string Publisher { get; set; }

        [JsonProperty("date")]
        public string ArticleDate { get; set; }

        [JsonProperty("page")]
        public int ArticlePage { get; set; }

        [JsonProperty("thumbnail")]
        public string Thumbnail { get; set; }

        [JsonProperty("redirectLink")]
        public string GoogleRedirectLink { get; set; }
    }

    public class SearchGoogleNewsBodyInput
    {
        public SearchGoogleNewsBodyInput(string query)
        {
            this.Query = query;
        }

        [JsonProperty("query", DefaultValueHandling = DefaultValueHandling.Include)]
        public string Query { get; set; }

        [JsonProperty("country", DefaultValueHandling = DefaultValueHandling.Include)]
        public string Country { get; set; } = "US";

        [JsonProperty("hl")]
        public string Language { get; set; }

        [JsonProperty("device")]
        public SearchGoogleBodyInputDeviceType? Device { get; set; }

        [JsonProperty("pages")]
        public int? Pages { get; set; }
    }

    public class ChatGptResponse
    {
        [JsonProperty("success")]
        public bool Success { get; set; }

        [JsonProperty("result")]
        public ChatGptResponseResultType Result { get; set; }
    }

    public class ChatGptResponseResultType
    {
        [JsonProperty("text")]
        public string AnswerText { get; set; }

        [JsonProperty("markdown")]
        public string AnswerMarkdown { get; set; }

        [JsonProperty("sources")]
        public ChatGptResponseResultTypeSourcesTypeItem[] Sources { get; set; }

        [JsonProperty("searchQueries")]
        public string[] SearchQueries { get; set; }

        [JsonProperty("model")]
        public string Model { get; set; }

        [JsonProperty("citationPills")]
        public ChatGptResponseResultTypeCitationChipsTypeItem[] CitationChips { get; set; }

        [JsonProperty("entities")]
        public ChatGptResponseResultTypeEntitiesTypeItem[] Entities { get; set; }

        [JsonProperty("followUpForm")]
        public ChatGptResponseResultTypeFollowUpFormType FollowUpForm { get; set; }

        [JsonProperty("map")]
        public ChatGptResponseResultTypeMapPlacesTypeItem[] MapPlaces { get; set; }

        [JsonProperty("mapSearchQueries")]
        public string[] MapSearchQueries { get; set; }
    }

    public class ChatGptResponseResultTypeSourcesTypeItem
    {
        [JsonProperty("position")]
        public int SourcePosition { get; set; }

        [JsonProperty("url")]
        public string SourceUrl { get; set; }

        [JsonProperty("label")]
        public string SourceTitle { get; set; }

        [JsonProperty("description")]
        public string SourceDescription { get; set; }

        [JsonProperty("footnote")]
        public bool FootnoteSource { get; set; }
    }

    public class ChatGptResponseResultTypeCitationChipsTypeItem
    {
        [JsonProperty("citationPillId")]
        public int CitationChipId { get; set; }

        [JsonProperty("position")]
        public int CitedSourcePosition { get; set; }

        [JsonProperty("url")]
        public string CitedSourceUrl { get; set; }

        [JsonProperty("label")]
        public string CitedSourceTitle { get; set; }

        [JsonProperty("domain")]
        public string CitedSourceDomain { get; set; }

        [JsonProperty("description")]
        public string CitedSourceDescription { get; set; }

        [JsonProperty("type")]
        public string CitationType { get; set; }
    }

    public class ChatGptResponseResultTypeEntitiesTypeItem
    {
        [JsonProperty("type")]
        public string EntityType { get; set; }

        [JsonProperty("name")]
        public string EntityName { get; set; }
    }

    public class ChatGptResponseResultTypeFollowUpFormType
    {
        [JsonProperty("questions")]
        public ChatGptResponseResultTypeFollowUpFormTypeFormQuestionsTypeItem[] FormQuestions { get; set; }

        [JsonProperty("submitLabel")]
        public string SubmitButtonLabel { get; set; }

        [JsonProperty("followUpPrompt")]
        public string FollowUpPrompt { get; set; }
    }

    public class ChatGptResponseResultTypeFollowUpFormTypeFormQuestionsTypeItem
    {
        [JsonProperty("label")]
        public string QuestionText { get; set; }

        [JsonProperty("type")]
        public string QuestionControl { get; set; }

        [JsonProperty("name")]
        public string QuestionVariable { get; set; }

        [JsonProperty("placeholder")]
        public string QuestionPlaceholder { get; set; }

        [JsonProperty("options")]
        public ChatGptResponseResultTypeFollowUpFormTypeFormQuestionsTypeItemQuestionOptionsTypeItem[] QuestionOptions { get; set; }
    }

    public class ChatGptResponseResultTypeFollowUpFormTypeFormQuestionsTypeItemQuestionOptionsTypeItem
    {
        [JsonProperty("label")]
        public string OptionLabel { get; set; }

        [JsonProperty("value")]
        public JToken OptionValue { get; set; }

        [JsonProperty("selected")]
        public bool OptionSelected { get; set; }
    }

    public class ChatGptResponseResultTypeMapPlacesTypeItem
    {
        [JsonProperty("id")]
        public string PlaceId { get; set; }

        [JsonProperty("provider")]
        public string PlaceDataProvider { get; set; }

        [JsonProperty("name")]
        public string PlaceName { get; set; }

        [JsonProperty("position")]
        public int PlacePosition { get; set; }

        [JsonProperty("address")]
        public string PlaceAddress { get; set; }

        [JsonProperty("latitude")]
        public double PlaceLatitude { get; set; }

        [JsonProperty("longitude")]
        public double PlaceLongitude { get; set; }

        [JsonProperty("categories")]
        public string[] PlaceCategories { get; set; }

        [JsonProperty("rating")]
        public double PlaceRating { get; set; }

        [JsonProperty("reviewCount")]
        public int PlaceReviewCount { get; set; }

        [JsonProperty("description")]
        public string PlaceDescription { get; set; }

        [JsonProperty("phone")]
        public string PlacePhone { get; set; }

        [JsonProperty("websiteUrl")]
        public string PlaceWebsite { get; set; }
    }

    public class GetChatGptAnswerBodyInput
    {
        public GetChatGptAnswerBodyInput(string prompt)
        {
            this.Prompt = prompt;
        }

        [JsonProperty("prompt", DefaultValueHandling = DefaultValueHandling.Include)]
        public string Prompt { get; set; }

        [JsonProperty("country", DefaultValueHandling = DefaultValueHandling.Include)]
        public string Country { get; set; } = "US";

        [JsonProperty("state")]
        public string USState { get; set; }

        [JsonProperty("include")]
        public GetChatGptAnswerBodyInputOptionsType Options { get; set; }
    }

    public class GetChatGptAnswerBodyInputOptionsType
    {
        [JsonProperty("markdown")]
        public bool? IncludeMarkdown { get; set; }

        [JsonProperty("searchQueries")]
        public bool? IncludeSearchQueries { get; set; }
    }

    public class GeminiResponse
    {
        [JsonProperty("success")]
        public bool Success { get; set; }

        [JsonProperty("result")]
        public GeminiResponseResultType Result { get; set; }
    }

    public class GeminiResponseResultType
    {
        [JsonProperty("text")]
        public string AnswerText { get; set; }

        [JsonProperty("markdown")]
        public string AnswerMarkdown { get; set; }

        [JsonProperty("sources")]
        public GeminiResponseResultTypeSourcesTypeItem[] Sources { get; set; }

        [JsonProperty("citationPills")]
        public GeminiResponseResultTypeCitationChipsTypeItem[] CitationChips { get; set; }

        [JsonProperty("places")]
        public GeminiResponseResultTypePlacesTypeItem[] Places { get; set; }

        [JsonProperty("shoppingCards")]
        public GeminiResponseResultTypeShoppingCardsTypeItem[] ShoppingCards { get; set; }
    }

    public class GeminiResponseResultTypeSourcesTypeItem
    {
        [JsonProperty("position")]
        public int SourcePosition { get; set; }

        [JsonProperty("url")]
        public string SourceUrl { get; set; }

        [JsonProperty("label")]
        public string SourceTitle { get; set; }

        [JsonProperty("description")]
        public string SourceDescription { get; set; }
    }

    public class GeminiResponseResultTypeCitationChipsTypeItem
    {
        [JsonProperty("citationPillId")]
        public int CitationChipId { get; set; }

        [JsonProperty("position")]
        public int CitedSourcePosition { get; set; }

        [JsonProperty("url")]
        public string CitedSourceUrl { get; set; }

        [JsonProperty("label")]
        public string CitedSourceTitle { get; set; }

        [JsonProperty("domain")]
        public string CitedSourceDomain { get; set; }

        [JsonProperty("description")]
        public string CitedSourceDescription { get; set; }
    }

    public class GeminiResponseResultTypePlacesTypeItem
    {
        [JsonProperty("index")]
        public int Index { get; set; }

        [JsonProperty("title")]
        public string Title { get; set; }

        [JsonProperty("link")]
        public string Link { get; set; }

        [JsonProperty("thumbnail")]
        public string Thumbnail { get; set; }

        [JsonProperty("rating")]
        public double Rating { get; set; }

        [JsonProperty("reviews")]
        public int Reviews { get; set; }

        [JsonProperty("type")]
        public string Type { get; set; }

        [JsonProperty("description")]
        public string Description { get; set; }

        [JsonProperty("price")]
        public string Price { get; set; }
    }

    public class GeminiResponseResultTypeShoppingCardsTypeItem
    {
        [JsonProperty("position")]
        public int Position { get; set; }

        [JsonProperty("title")]
        public string Title { get; set; }

        [JsonProperty("productLink")]
        public string ProductLink { get; set; }

        [JsonProperty("productId")]
        public string ProductId { get; set; }

        [JsonProperty("price")]
        public GeminiResponseResultTypeShoppingCardsTypeItemPriceType Price { get; set; }

        [JsonProperty("oldPrice")]
        public GeminiResponseResultTypeShoppingCardsTypeItemOldPriceType OldPrice { get; set; }

        [JsonProperty("store")]
        public string Store { get; set; }

        [JsonProperty("storeLink")]
        public string StoreLink { get; set; }

        [JsonProperty("storeCount")]
        public int StoreCount { get; set; }

        [JsonProperty("shipping")]
        public string Shipping { get; set; }

        [JsonProperty("deliveryTime")]
        public string DeliveryTime { get; set; }

        [JsonProperty("rating")]
        public double Rating { get; set; }

        [JsonProperty("reviews")]
        public int Reviews { get; set; }

        [JsonProperty("brand")]
        public string Brand { get; set; }

        [JsonProperty("description")]
        public string Description { get; set; }

        [JsonProperty("thumbnail")]
        public string Thumbnail { get; set; }

        [JsonProperty("images")]
        public string[] Images { get; set; }

        [JsonProperty("catalogId")]
        public string CatalogId { get; set; }

        [JsonProperty("gpcId")]
        public string GpcId { get; set; }
    }

    public class GeminiResponseResultTypeShoppingCardsTypeItemPriceType
    {
        [JsonProperty("value")]
        public double Value { get; set; }

        [JsonProperty("currency")]
        public string Currency { get; set; }

        [JsonProperty("raw")]
        public string Raw { get; set; }
    }

    public class GeminiResponseResultTypeShoppingCardsTypeItemOldPriceType
    {
        [JsonProperty("value")]
        public double Value { get; set; }

        [JsonProperty("currency")]
        public string Currency { get; set; }

        [JsonProperty("raw")]
        public string Raw { get; set; }
    }

    public class GetBingAiModeAnswerBodyInput
    {
        public GetBingAiModeAnswerBodyInput(string prompt)
        {
            this.Prompt = prompt;
        }

        [JsonProperty("prompt", DefaultValueHandling = DefaultValueHandling.Include)]
        public string Prompt { get; set; }

        [JsonProperty("country", DefaultValueHandling = DefaultValueHandling.Include)]
        public string Country { get; set; } = "US";

        [JsonProperty("state")]
        public string USState { get; set; }

        [JsonProperty("include")]
        public GetBingAiModeAnswerBodyInputOptionsType Options { get; set; }
    }

    public class GetBingAiModeAnswerBodyInputOptionsType
    {
        [JsonProperty("markdown")]
        public bool? IncludeMarkdown { get; set; }
    }

    public class AiModeResponse
    {
        [JsonProperty("success")]
        public bool Success { get; set; }

        [JsonProperty("result")]
        public AiModeResponseResultType Result { get; set; }
    }

    public class AiModeResponseResultType
    {
        [JsonProperty("text")]
        public string AnswerText { get; set; }

        [JsonProperty("markdown")]
        public string AnswerMarkdown { get; set; }

        [JsonProperty("sources")]
        public AiModeResponseResultTypeSourcesTypeItem[] Sources { get; set; }

        [JsonProperty("citationPills")]
        public AiModeResponseResultTypeCitationChipsTypeItem[] CitationChips { get; set; }

        [JsonProperty("ads")]
        public AiModeResponseResultTypeAdsType Ads { get; set; }

        [JsonProperty("inlineProducts")]
        public AiModeResponseResultTypeInlineProductsTypeItem[] InlineProducts { get; set; }

        [JsonProperty("map")]
        public AiModeResponseResultTypeMapTypeItem[] Map { get; set; }

        [JsonProperty("places")]
        public AiModeResponseResultTypePlacesTypeItem[] Places { get; set; }

        [JsonProperty("shoppingCards")]
        public AiModeResponseResultTypeShoppingCardsTypeItem[] ShoppingCards { get; set; }

        [JsonProperty("videos")]
        public AiModeResponseResultTypeVideosTypeItem[] Videos { get; set; }
    }

    public class AiModeResponseResultTypeSourcesTypeItem
    {
        [JsonProperty("position")]
        public int SourcePosition { get; set; }

        [JsonProperty("url")]
        public string SourceUrl { get; set; }

        [JsonProperty("label")]
        public string SourceTitle { get; set; }

        [JsonProperty("description")]
        public string SourceDescription { get; set; }

        [JsonProperty("redirectLink")]
        public string GoogleRedirectLink { get; set; }
    }

    public class AiModeResponseResultTypeCitationChipsTypeItem
    {
        [JsonProperty("citationPillId")]
        public int CitationChipId { get; set; }

        [JsonProperty("position")]
        public int CitedSourcePosition { get; set; }

        [JsonProperty("url")]
        public string CitedSourceUrl { get; set; }

        [JsonProperty("label")]
        public string CitedSourceTitle { get; set; }

        [JsonProperty("domain")]
        public string CitedSourceDomain { get; set; }

        [JsonProperty("description")]
        public string CitedSourceDescription { get; set; }

        [JsonProperty("redirectLink")]
        public string GoogleRedirectLink { get; set; }
    }

    public class AiModeResponseResultTypeAdsType
    {
        [JsonProperty("title")]
        public string Title { get; set; }

        [JsonProperty("ads")]
        public AiModeResponseResultTypeAdsTypeAdsTypeItem[] Ads { get; set; }
    }

    public class AiModeResponseResultTypeAdsTypeAdsTypeItem
    {
        [JsonProperty("title")]
        public string Title { get; set; }

        [JsonProperty("url")]
        public string Url { get; set; }

        [JsonProperty("position")]
        public int Position { get; set; }

        [JsonProperty("price")]
        public AiModeResponseResultTypeAdsTypeAdsTypeItemPriceType Price { get; set; }

        [JsonProperty("store")]
        public string Store { get; set; }

        [JsonProperty("rating")]
        public double Rating { get; set; }

        [JsonProperty("reviews")]
        public string Reviews { get; set; }

        [JsonProperty("redirectLink")]
        public string RedirectLink { get; set; }
    }

    public class AiModeResponseResultTypeAdsTypeAdsTypeItemPriceType
    {
        [JsonProperty("value")]
        public double Value { get; set; }

        [JsonProperty("currency")]
        public string Currency { get; set; }

        [JsonProperty("raw")]
        public string Raw { get; set; }
    }

    public class AiModeResponseResultTypeInlineProductsTypeItem
    {
        [JsonProperty("title")]
        public string Title { get; set; }

        [JsonProperty("position")]
        public int Position { get; set; }

        [JsonProperty("price")]
        public AiModeResponseResultTypeInlineProductsTypeItemPriceType Price { get; set; }

        [JsonProperty("oldPrice")]
        public AiModeResponseResultTypeInlineProductsTypeItemOldPriceType OldPrice { get; set; }

        [JsonProperty("store")]
        public string Store { get; set; }

        [JsonProperty("thumbnail")]
        public string Thumbnail { get; set; }

        [JsonProperty("productLink")]
        public string ProductLink { get; set; }

        [JsonProperty("productResultToken")]
        public string ProductResultToken { get; set; }

        [JsonProperty("productDocid")]
        public string ProductDocid { get; set; }
    }

    public class AiModeResponseResultTypeInlineProductsTypeItemPriceType
    {
        [JsonProperty("value")]
        public double Value { get; set; }

        [JsonProperty("currency")]
        public string Currency { get; set; }

        [JsonProperty("raw")]
        public string Raw { get; set; }
    }

    public class AiModeResponseResultTypeInlineProductsTypeItemOldPriceType
    {
        [JsonProperty("value")]
        public double Value { get; set; }

        [JsonProperty("currency")]
        public string Currency { get; set; }

        [JsonProperty("raw")]
        public string Raw { get; set; }
    }

    public class AiModeResponseResultTypeMapTypeItem
    {
        [JsonProperty("title")]
        public string Title { get; set; }

        [JsonProperty("index")]
        public int Index { get; set; }

        [JsonProperty("thumbnail")]
        public string Thumbnail { get; set; }

        [JsonProperty("rating")]
        public double Rating { get; set; }

        [JsonProperty("reviews")]
        public int Reviews { get; set; }

        [JsonProperty("type")]
        public string Type { get; set; }

        [JsonProperty("address")]
        public string Address { get; set; }

        [JsonProperty("status")]
        public string Status { get; set; }

        [JsonProperty("placeId")]
        public string PlaceId { get; set; }

        [JsonProperty("phone")]
        public string Phone { get; set; }

        [JsonProperty("website")]
        public string Website { get; set; }

        [JsonProperty("link")]
        public string Link { get; set; }

        [JsonProperty("gpsCoordinates")]
        public AiModeResponseResultTypeMapTypeItemGpsCoordinatesType GpsCoordinates { get; set; }
    }

    public class AiModeResponseResultTypeMapTypeItemGpsCoordinatesType
    {
        [JsonProperty("latitude")]
        public double Latitude { get; set; }

        [JsonProperty("longitude")]
        public double Longitude { get; set; }
    }

    public class AiModeResponseResultTypePlacesTypeItem
    {
        [JsonProperty("title")]
        public string Title { get; set; }

        [JsonProperty("index")]
        public int Index { get; set; }

        [JsonProperty("thumbnail")]
        public string Thumbnail { get; set; }

        [JsonProperty("rating")]
        public double Rating { get; set; }

        [JsonProperty("reviews")]
        public int Reviews { get; set; }

        [JsonProperty("type")]
        public string Type { get; set; }

        [JsonProperty("address")]
        public string Address { get; set; }

        [JsonProperty("status")]
        public string Status { get; set; }

        [JsonProperty("placeId")]
        public string PlaceId { get; set; }

        [JsonProperty("phone")]
        public string Phone { get; set; }

        [JsonProperty("website")]
        public string Website { get; set; }

        [JsonProperty("link")]
        public string Link { get; set; }

        [JsonProperty("priceLevel")]
        public string PriceLevel { get; set; }
    }

    public class AiModeResponseResultTypeShoppingCardsTypeItem
    {
        [JsonProperty("title")]
        public string Title { get; set; }

        [JsonProperty("price")]
        public AiModeResponseResultTypeShoppingCardsTypeItemPriceType Price { get; set; }

        [JsonProperty("store")]
        public string Store { get; set; }

        [JsonProperty("rating")]
        public double Rating { get; set; }

        [JsonProperty("reviews")]
        public string Reviews { get; set; }

        [JsonProperty("thumbnail")]
        public string Thumbnail { get; set; }

        [JsonProperty("productLink")]
        public string ProductLink { get; set; }

        [JsonProperty("productResultToken")]
        public string ProductResultToken { get; set; }

        [JsonProperty("productDocid")]
        public string ProductDocid { get; set; }

        [JsonProperty("oldPrice")]
        public AiModeResponseResultTypeShoppingCardsTypeItemOldPriceType OldPrice { get; set; }

        [JsonProperty("snippet")]
        public string Snippet { get; set; }

        [JsonProperty("snippetLinks")]
        public AiModeResponseResultTypeShoppingCardsTypeItemSnippetLinksTypeItem[] SnippetLinks { get; set; }

        [JsonProperty("position")]
        public int Position { get; set; }
    }

    public class AiModeResponseResultTypeShoppingCardsTypeItemPriceType
    {
        [JsonProperty("value")]
        public double Value { get; set; }

        [JsonProperty("currency")]
        public string Currency { get; set; }

        [JsonProperty("raw")]
        public string Raw { get; set; }
    }

    public class AiModeResponseResultTypeShoppingCardsTypeItemOldPriceType
    {
        [JsonProperty("value")]
        public double Value { get; set; }

        [JsonProperty("currency")]
        public string Currency { get; set; }

        [JsonProperty("raw")]
        public string Raw { get; set; }
    }

    public class AiModeResponseResultTypeShoppingCardsTypeItemSnippetLinksTypeItem
    {
        [JsonProperty("text")]
        public string Text { get; set; }

        [JsonProperty("link")]
        public string Link { get; set; }

        [JsonProperty("redirectLink")]
        public string RedirectLink { get; set; }
    }

    public class AiModeResponseResultTypeVideosTypeItem
    {
        [JsonProperty("title")]
        public string Title { get; set; }

        [JsonProperty("link")]
        public string Link { get; set; }

        [JsonProperty("platform")]
        public string Platform { get; set; }

        [JsonProperty("channel")]
        public string Channel { get; set; }

        [JsonProperty("duration")]
        public string Duration { get; set; }

        [JsonProperty("thumbnail")]
        public string Thumbnail { get; set; }

        [JsonProperty("redirectLink")]
        public string RedirectLink { get; set; }
    }

    public class GetGoogleAiModeAnswerBodyInput
    {
        public GetGoogleAiModeAnswerBodyInput(string prompt)
        {
            this.Prompt = prompt;
        }

        [JsonProperty("prompt", DefaultValueHandling = DefaultValueHandling.Include)]
        public string Prompt { get; set; }

        [JsonProperty("country", DefaultValueHandling = DefaultValueHandling.Include)]
        public string Country { get; set; } = "US";

        [JsonProperty("hl")]
        public string Language { get; set; }

        [JsonProperty("location")]
        public string Location { get; set; }

        [JsonProperty("device")]
        public GetGoogleAiModeAnswerBodyInputDeviceType? Device { get; set; }

        [JsonProperty("include")]
        public GetBingAiModeAnswerBodyInputOptionsType Options { get; set; }
    }

    [Newtonsoft.Json.JsonConverter(typeof(Newtonsoft.Json.Converters.StringEnumConverter))]
    public enum GetGoogleAiModeAnswerBodyInputDeviceType
    {
        [EnumMember(Value = "desktop")]
        Desktop,
        [EnumMember(Value = "mobile")]
        Mobile
    }

    public class BingAiModeResponse
    {
        [JsonProperty("success")]
        public bool Success { get; set; }

        [JsonProperty("result")]
        public BingAiModeResponseResultType Result { get; set; }
    }

    public class BingAiModeResponseResultType
    {
        [JsonProperty("text")]
        public string AnswerText { get; set; }

        [JsonProperty("markdown")]
        public string AnswerMarkdown { get; set; }

        [JsonProperty("sources")]
        public BingAiModeResponseResultTypeSourcesTypeItem[] Sources { get; set; }

        [JsonProperty("citationPills")]
        public BingAiModeResponseResultTypeCitationChipsTypeItem[] CitationChips { get; set; }
    }

    public class BingAiModeResponseResultTypeSourcesTypeItem
    {
        [JsonProperty("position")]
        public int SourcePosition { get; set; }

        [JsonProperty("url")]
        public string SourceUrl { get; set; }

        [JsonProperty("label")]
        public string SourceTitle { get; set; }

        [JsonProperty("description")]
        public string SourceDescription { get; set; }
    }

    public class BingAiModeResponseResultTypeCitationChipsTypeItem
    {
        [JsonProperty("citationPillId")]
        public int CitationChipId { get; set; }

        [JsonProperty("position")]
        public int CitedSourcePosition { get; set; }

        [JsonProperty("url")]
        public string CitedSourceUrl { get; set; }

        [JsonProperty("label")]
        public string CitedSourceTitle { get; set; }

        [JsonProperty("domain")]
        public string CitedSourceDomain { get; set; }
    }
}

namespace Microsoft.Azure.Workflows.Sdk
{
    using Microsoft.Azure.Workflows.Sdk.Connectors.Cloro;

    public partial class WorkflowManagedActions
    {
        public CloroActions Cloro(string connectionId) => new CloroActions(connectionId);
    }

    public partial class WorkflowManagedTriggers
    {
        public CloroTriggers Cloro(string connectionId) => new CloroTriggers(connectionId);
    }
}