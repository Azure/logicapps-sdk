//------------------------------------------------------------
// Copyright (c) Microsoft Corporation.  All rights reserved.
//------------------------------------------------------------

namespace Microsoft.Azure.Workflows.Sdk.Connectors.Eventbrite
{
    using System.Linq.Expressions;
    using Microsoft.Azure.Workflows.Sdk.Expressions;
    using System.Runtime.Serialization;
    using Newtonsoft.Json;
    using Newtonsoft.Json.Linq;

    public class EventbriteActions([ConnectionName] string connectionId)
    {
        [ConnectorOperation(Type = ConnectorType.ApiManagement, ConnectorName = "eventbrite")]
        public IBodyWorkflowAction<CreateEventResponse, ApiConnectionActionConfiguration> CreateEvent(Expression<Func<string>> organizationId, Expression<Func<string>> eventNameHtml, Expression<Func<string>> eventDescriptionHtml, Expression<Func<string>> eventStartUtc, Expression<Func<string>> eventEndUtc, Expression<Func<EventStartTimezoneInput>> eventStartTimezone, Expression<Func<EventEndTimezoneInput>> eventEndTimezone, Expression<Func<EventCurrencyInput>> eventCurrency, Expression<Func<string>> eventOrganizerId = null, Expression<Func<string>> eventVenueId = null, Expression<Func<string>> eventCategoryId = null, Expression<Func<string>> eventPassword = null, Expression<Func<string>> eventCapacity = null, Expression<Func<bool>> eventShareable = null, Expression<Func<bool>> eventInviteOnly = null, Expression<Func<bool>> eventOnlineEvent = null, Expression<Func<bool>> eventListed = null, Expression<Func<bool>> eventHideStartDate = null, Expression<Func<bool>> eventHideEndDate = null, Expression<Func<bool>> eventShowRemaining = null)
        {
            var __workflow_organizationId = WorkflowExpression.Compile(organizationId, nameof(organizationId), required: true);
            var __workflow_eventNameHtml = WorkflowExpression.Compile(eventNameHtml, nameof(eventNameHtml), required: true);
            var __workflow_eventDescriptionHtml = WorkflowExpression.Compile(eventDescriptionHtml, nameof(eventDescriptionHtml), required: true);
            var __workflow_eventStartUtc = WorkflowExpression.Compile(eventStartUtc, nameof(eventStartUtc), required: true);
            var __workflow_eventEndUtc = WorkflowExpression.Compile(eventEndUtc, nameof(eventEndUtc), required: true);
            var __workflow_eventStartTimezone = WorkflowExpression.Compile(eventStartTimezone, nameof(eventStartTimezone), required: true);
            var __workflow_eventEndTimezone = WorkflowExpression.Compile(eventEndTimezone, nameof(eventEndTimezone), required: true);
            var __workflow_eventCurrency = WorkflowExpression.Compile(eventCurrency, nameof(eventCurrency), required: true);
            var __workflow_eventOrganizerId = WorkflowExpression.Compile(eventOrganizerId, nameof(eventOrganizerId), required: false);
            var __workflow_eventVenueId = WorkflowExpression.Compile(eventVenueId, nameof(eventVenueId), required: false);
            var __workflow_eventCategoryId = WorkflowExpression.Compile(eventCategoryId, nameof(eventCategoryId), required: false);
            var __workflow_eventPassword = WorkflowExpression.Compile(eventPassword, nameof(eventPassword), required: false);
            var __workflow_eventCapacity = WorkflowExpression.Compile(eventCapacity, nameof(eventCapacity), required: false);
            var __workflow_eventShareable = WorkflowExpression.Compile(eventShareable, nameof(eventShareable), required: false);
            var __workflow_eventInviteOnly = WorkflowExpression.Compile(eventInviteOnly, nameof(eventInviteOnly), required: false);
            var __workflow_eventOnlineEvent = WorkflowExpression.Compile(eventOnlineEvent, nameof(eventOnlineEvent), required: false);
            var __workflow_eventListed = WorkflowExpression.Compile(eventListed, nameof(eventListed), required: false);
            var __workflow_eventHideStartDate = WorkflowExpression.Compile(eventHideStartDate, nameof(eventHideStartDate), required: false);
            var __workflow_eventHideEndDate = WorkflowExpression.Compile(eventHideEndDate, nameof(eventHideEndDate), required: false);
            var __workflow_eventShowRemaining = WorkflowExpression.Compile(eventShowRemaining, nameof(eventShowRemaining), required: false);
            return new DeferredBodyAction<CreateEventResponse, ApiConnectionActionConfiguration>(() =>
            {
                var apiCallPath = ExpressionConverter.Convert(WorkflowExpression.GeneratedPath("/v3/organizations/{0}/events/", __workflow_organizationId.WithUrlEncoding(1)));
                var apiCallHttpMethod = "post";
                var callPayload = new ApiConnectionActionInput(apiCallPath, apiCallHttpMethod, connectionId);
                callPayload.Queries["event.name.html"] = ExpressionConverter.Convert(__workflow_eventNameHtml);
                callPayload.Queries["event.description.html"] = ExpressionConverter.Convert(__workflow_eventDescriptionHtml);
                callPayload.Queries["event.start.utc"] = ExpressionConverter.Convert(__workflow_eventStartUtc);
                callPayload.Queries["event.end.utc"] = ExpressionConverter.Convert(__workflow_eventEndUtc);
                callPayload.Queries["event.start.timezone"] = ExpressionConverter.Convert(__workflow_eventStartTimezone);
                callPayload.Queries["event.end.timezone"] = ExpressionConverter.Convert(__workflow_eventEndTimezone);
                callPayload.Queries["event.currency"] = ExpressionConverter.Convert(__workflow_eventCurrency);
                if (__workflow_eventOrganizerId != null)
                    callPayload.Queries["event.organizer_id"] = ExpressionConverter.Convert(__workflow_eventOrganizerId);
                if (__workflow_eventVenueId != null)
                    callPayload.Queries["event.venue_id"] = ExpressionConverter.Convert(__workflow_eventVenueId);
                if (__workflow_eventCategoryId != null)
                    callPayload.Queries["event.category_id"] = ExpressionConverter.Convert(__workflow_eventCategoryId);
                if (__workflow_eventPassword != null)
                    callPayload.Queries["event.password"] = ExpressionConverter.Convert(__workflow_eventPassword);
                if (__workflow_eventCapacity != null)
                    callPayload.Queries["event.capacity"] = ExpressionConverter.Convert(__workflow_eventCapacity);
                if (__workflow_eventShareable != null)
                    callPayload.Queries["event.shareable"] = ExpressionConverter.Convert(__workflow_eventShareable);
                if (__workflow_eventInviteOnly != null)
                    callPayload.Queries["event.invite_only"] = ExpressionConverter.Convert(__workflow_eventInviteOnly);
                if (__workflow_eventOnlineEvent != null)
                    callPayload.Queries["event.online_event"] = ExpressionConverter.Convert(__workflow_eventOnlineEvent);
                if (__workflow_eventListed != null)
                    callPayload.Queries["event.listed"] = ExpressionConverter.Convert(__workflow_eventListed);
                if (__workflow_eventHideStartDate != null)
                    callPayload.Queries["event.hide_start_date"] = ExpressionConverter.Convert(__workflow_eventHideStartDate);
                if (__workflow_eventHideEndDate != null)
                    callPayload.Queries["event.hide_end_date"] = ExpressionConverter.Convert(__workflow_eventHideEndDate);
                if (__workflow_eventShowRemaining != null)
                    callPayload.Queries["event.show_remaining"] = ExpressionConverter.Convert(__workflow_eventShowRemaining);
                return new ApiConnectionAction<CreateEventResponse>(callPayload);
            });
        }

        [ConnectorOperation(Type = ConnectorType.ApiManagement, ConnectorName = "eventbrite")]
        public IBodyWorkflowAction<CreateEventResponse, ApiConnectionActionConfiguration> UpdateEvent(Expression<Func<string>> organizationId, Expression<Func<string>> id, Expression<Func<EventStartTimezoneInput>> eventStartTimezone, Expression<Func<EventEndTimezoneInput>> eventEndTimezone, Expression<Func<EventCurrencyInput>> eventCurrency, Expression<Func<string>> eventNameHtml = null, Expression<Func<string>> eventDescriptionHtml = null, Expression<Func<string>> eventStartUtc = null, Expression<Func<string>> eventEndUtc = null, Expression<Func<string>> eventOrganizerId = null, Expression<Func<string>> eventVenueId = null, Expression<Func<string>> eventCategoryId = null, Expression<Func<string>> eventPassword = null, Expression<Func<string>> eventCapacity = null, Expression<Func<bool>> eventShareable = null, Expression<Func<bool>> eventInviteOnly = null, Expression<Func<bool>> eventOnlineEvent = null, Expression<Func<bool>> eventListed = null, Expression<Func<bool>> eventHideStartDate = null, Expression<Func<bool>> eventHideEndDate = null, Expression<Func<bool>> eventShowRemaining = null)
        {
            var __workflow_organizationId = WorkflowExpression.Compile(organizationId, nameof(organizationId), required: true);
            var __workflow_id = WorkflowExpression.Compile(id, nameof(id), required: true);
            var __workflow_eventStartTimezone = WorkflowExpression.Compile(eventStartTimezone, nameof(eventStartTimezone), required: true);
            var __workflow_eventEndTimezone = WorkflowExpression.Compile(eventEndTimezone, nameof(eventEndTimezone), required: true);
            var __workflow_eventCurrency = WorkflowExpression.Compile(eventCurrency, nameof(eventCurrency), required: true);
            var __workflow_eventNameHtml = WorkflowExpression.Compile(eventNameHtml, nameof(eventNameHtml), required: false);
            var __workflow_eventDescriptionHtml = WorkflowExpression.Compile(eventDescriptionHtml, nameof(eventDescriptionHtml), required: false);
            var __workflow_eventStartUtc = WorkflowExpression.Compile(eventStartUtc, nameof(eventStartUtc), required: false);
            var __workflow_eventEndUtc = WorkflowExpression.Compile(eventEndUtc, nameof(eventEndUtc), required: false);
            var __workflow_eventOrganizerId = WorkflowExpression.Compile(eventOrganizerId, nameof(eventOrganizerId), required: false);
            var __workflow_eventVenueId = WorkflowExpression.Compile(eventVenueId, nameof(eventVenueId), required: false);
            var __workflow_eventCategoryId = WorkflowExpression.Compile(eventCategoryId, nameof(eventCategoryId), required: false);
            var __workflow_eventPassword = WorkflowExpression.Compile(eventPassword, nameof(eventPassword), required: false);
            var __workflow_eventCapacity = WorkflowExpression.Compile(eventCapacity, nameof(eventCapacity), required: false);
            var __workflow_eventShareable = WorkflowExpression.Compile(eventShareable, nameof(eventShareable), required: false);
            var __workflow_eventInviteOnly = WorkflowExpression.Compile(eventInviteOnly, nameof(eventInviteOnly), required: false);
            var __workflow_eventOnlineEvent = WorkflowExpression.Compile(eventOnlineEvent, nameof(eventOnlineEvent), required: false);
            var __workflow_eventListed = WorkflowExpression.Compile(eventListed, nameof(eventListed), required: false);
            var __workflow_eventHideStartDate = WorkflowExpression.Compile(eventHideStartDate, nameof(eventHideStartDate), required: false);
            var __workflow_eventHideEndDate = WorkflowExpression.Compile(eventHideEndDate, nameof(eventHideEndDate), required: false);
            var __workflow_eventShowRemaining = WorkflowExpression.Compile(eventShowRemaining, nameof(eventShowRemaining), required: false);
            return new DeferredBodyAction<CreateEventResponse, ApiConnectionActionConfiguration>(() =>
            {
                var apiCallPath = ExpressionConverter.Convert(WorkflowExpression.GeneratedPath("/v2/v3/events/{0}/", __workflow_id.WithUrlEncoding(1)));
                var apiCallHttpMethod = "post";
                var callPayload = new ApiConnectionActionInput(apiCallPath, apiCallHttpMethod, connectionId);
                callPayload.Queries["organization_id"] = ExpressionConverter.Convert(__workflow_organizationId);
                if (__workflow_eventNameHtml != null)
                    callPayload.Queries["event.name.html"] = ExpressionConverter.Convert(__workflow_eventNameHtml);
                if (__workflow_eventDescriptionHtml != null)
                    callPayload.Queries["event.description.html"] = ExpressionConverter.Convert(__workflow_eventDescriptionHtml);
                if (__workflow_eventStartUtc != null)
                    callPayload.Queries["event.start.utc"] = ExpressionConverter.Convert(__workflow_eventStartUtc);
                if (__workflow_eventEndUtc != null)
                    callPayload.Queries["event.end.utc"] = ExpressionConverter.Convert(__workflow_eventEndUtc);
                callPayload.Queries["event.start.timezone"] = ExpressionConverter.Convert(__workflow_eventStartTimezone);
                callPayload.Queries["event.end.timezone"] = ExpressionConverter.Convert(__workflow_eventEndTimezone);
                callPayload.Queries["event.currency"] = ExpressionConverter.Convert(__workflow_eventCurrency);
                if (__workflow_eventOrganizerId != null)
                    callPayload.Queries["event.organizer_id"] = ExpressionConverter.Convert(__workflow_eventOrganizerId);
                if (__workflow_eventVenueId != null)
                    callPayload.Queries["event.venue_id"] = ExpressionConverter.Convert(__workflow_eventVenueId);
                if (__workflow_eventCategoryId != null)
                    callPayload.Queries["event.category_id"] = ExpressionConverter.Convert(__workflow_eventCategoryId);
                if (__workflow_eventPassword != null)
                    callPayload.Queries["event.password"] = ExpressionConverter.Convert(__workflow_eventPassword);
                if (__workflow_eventCapacity != null)
                    callPayload.Queries["event.capacity"] = ExpressionConverter.Convert(__workflow_eventCapacity);
                if (__workflow_eventShareable != null)
                    callPayload.Queries["event.shareable"] = ExpressionConverter.Convert(__workflow_eventShareable);
                if (__workflow_eventInviteOnly != null)
                    callPayload.Queries["event.invite_only"] = ExpressionConverter.Convert(__workflow_eventInviteOnly);
                if (__workflow_eventOnlineEvent != null)
                    callPayload.Queries["event.online_event"] = ExpressionConverter.Convert(__workflow_eventOnlineEvent);
                if (__workflow_eventListed != null)
                    callPayload.Queries["event.listed"] = ExpressionConverter.Convert(__workflow_eventListed);
                if (__workflow_eventHideStartDate != null)
                    callPayload.Queries["event.hide_start_date"] = ExpressionConverter.Convert(__workflow_eventHideStartDate);
                if (__workflow_eventHideEndDate != null)
                    callPayload.Queries["event.hide_end_date"] = ExpressionConverter.Convert(__workflow_eventHideEndDate);
                if (__workflow_eventShowRemaining != null)
                    callPayload.Queries["event.show_remaining"] = ExpressionConverter.Convert(__workflow_eventShowRemaining);
                return new ApiConnectionAction<CreateEventResponse>(callPayload);
            });
        }
    }

    public class EventbriteTriggers([ConnectionName] string connectionId)
    {
        [ConnectorOperation(Type = ConnectorType.ApiManagement, ConnectorName = "eventbrite")]
        public IBodyWorkflowTrigger<GetEventsForOrganizationResponseItem[], ApiConnectionPollingTriggerConfiguration> OnNewEvent(Expression<Func<string>> organizationId, Expression<Func<string>> organizerFilter)
        {
            var __workflow_organizationId = WorkflowExpression.Compile(organizationId, nameof(organizationId), required: true);
            var __workflow_organizerFilter = WorkflowExpression.Compile(organizerFilter, nameof(organizerFilter), required: true);
            return new DeferredBodyTrigger<GetEventsForOrganizationResponseItem[], ApiConnectionPollingTriggerConfiguration>(() =>
            {
                var apiCallPath = ExpressionConverter.Convert(WorkflowExpression.GeneratedPath("/v2/trigger/v3/organizations/{0}/events/", __workflow_organizationId.WithUrlEncoding(1)));
                var apiCallHttpMethod = "get";
                var callPayload = new ApiConnectionActionInput(apiCallPath, apiCallHttpMethod, connectionId);
                callPayload.Queries["organizer_filter"] = ExpressionConverter.Convert(__workflow_organizerFilter);
                callPayload.Queries["order_by"] = Convert.ToString("created_desc");
                return new ApiConnectionPollingTrigger<GetEventsForOrganizationResponseItem[]>(callPayload);
            });
        }

        [ConnectorOperation(Type = ConnectorType.ApiManagement, ConnectorName = "eventbrite")]
        public IBodyWorkflowTrigger<GetOrdersResponseItem[], ApiConnectionPollingTriggerConfiguration> OnOrderChanged(Expression<Func<string>> organizationId, Expression<Func<string>> id)
        {
            var __workflow_organizationId = WorkflowExpression.Compile(organizationId, nameof(organizationId), required: true);
            var __workflow_id = WorkflowExpression.Compile(id, nameof(id), required: true);
            return new DeferredBodyTrigger<GetOrdersResponseItem[], ApiConnectionPollingTriggerConfiguration>(() =>
            {
                var apiCallPath = ExpressionConverter.Convert(WorkflowExpression.GeneratedPath("/v2/trigger/v3/events/{0}/orders/", __workflow_id.WithUrlEncoding(1)));
                var apiCallHttpMethod = "get";
                var callPayload = new ApiConnectionActionInput(apiCallPath, apiCallHttpMethod, connectionId);
                callPayload.Queries["organization_id"] = ExpressionConverter.Convert(__workflow_organizationId);
                return new ApiConnectionPollingTrigger<GetOrdersResponseItem[]>(callPayload);
            });
        }
    }

    public class CreateEventResponse
    {
        [JsonProperty("name")]
        public CreateEventResponseNameType Name { get; set; }

        [JsonProperty("description")]
        public CreateEventResponseDescriptionType Description { get; set; }

        [JsonProperty("id")]
        public string Id { get; set; }

        [JsonProperty("url")]
        public string Url { get; set; }

        [JsonProperty("start")]
        public CreateEventResponseStartType Start { get; set; }

        [JsonProperty("end")]
        public CreateEventResponseEndType End { get; set; }

        [JsonProperty("created")]
        public string CreatedDateTime { get; set; }

        [JsonProperty("changed")]
        public string ChagedDateTime { get; set; }

        [JsonProperty("capacity")]
        public int Capacity { get; set; }

        [JsonProperty("online_event")]
        public bool IsOnlineEvent { get; set; }

        [JsonProperty("organizer_id")]
        public string OrganizerId { get; set; }

        [JsonProperty("venue_id")]
        public string VenueId { get; set; }

        [JsonProperty("category_id")]
        public string CategoryId { get; set; }
    }

    public class CreateEventResponseNameType
    {
        [JsonProperty("text")]
        public string Name { get; set; }
    }

    public class CreateEventResponseDescriptionType
    {
        [JsonProperty("text")]
        public string Description { get; set; }
    }

    public class CreateEventResponseStartType
    {
        [JsonProperty("timezone")]
        public string Timezone { get; set; }

        [JsonProperty("local")]
        public string Local { get; set; }

        [JsonProperty("utc")]
        public string Utc { get; set; }
    }

    public class CreateEventResponseEndType
    {
        [JsonProperty("timezone")]
        public string Timezone { get; set; }

        [JsonProperty("local")]
        public string Local { get; set; }

        [JsonProperty("utc")]
        public string Utc { get; set; }
    }

    [Newtonsoft.Json.JsonConverter(typeof(Newtonsoft.Json.Converters.StringEnumConverter))]
    public enum EventStartTimezoneInput
    {
        [EnumMember(Value = "Pacific/Midway")]
        PacificMidway,
        [EnumMember(Value = "Pacific/Honolulu")]
        PacificHonolulu,
        [EnumMember(Value = "America/Anchorage")]
        AmericaAnchorage,
        [EnumMember(Value = "America/Los_Angeles")]
        AmericaLosAngeles,
        [EnumMember(Value = "America/Denver")]
        AmericaDenver,
        [EnumMember(Value = "America/Chicago")]
        AmericaChicago,
        [EnumMember(Value = "America/New_York")]
        AmericaNewYork,
        [EnumMember(Value = "America/Santiago")]
        AmericaSantiago,
        [EnumMember(Value = "America/Halifax")]
        AmericaHalifax,
        [EnumMember(Value = "America/Curacao")]
        AmericaCuracao,
        [EnumMember(Value = "America/St_Johns")]
        AmericaStJohns,
        [EnumMember(Value = "America/Sao_Paulo")]
        AmericaSaoPaulo,
        [EnumMember(Value = "America/Argentina/Buenos_Aires")]
        AmericaArgentinaBuenosAires,
        [EnumMember(Value = "America/Noronha")]
        AmericaNoronha,
        [EnumMember(Value = "Atlantic/Azores")]
        AtlanticAzores,
        [EnumMember(Value = "Europe/London")]
        EuropeLondon,
        [EnumMember(Value = "Africa/Casablanca")]
        AfricaCasablanca,
        [EnumMember(Value = "Europe/Paris")]
        EuropeParis,
        [EnumMember(Value = "Europe/Copenhagen")]
        EuropeCopenhagen,
        [EnumMember(Value = "Europe/Madrid")]
        EuropeMadrid,
        [EnumMember(Value = "Europe/Rome")]
        EuropeRome,
        [EnumMember(Value = "Africa/Cairo")]
        AfricaCairo,
        [EnumMember(Value = "Africa/Johannesburg")]
        AfricaJohannesburg,
        [EnumMember(Value = "Europe/Athens")]
        EuropeAthens,
        [EnumMember(Value = "Africa/Nairobi")]
        AfricaNairobi,
        [EnumMember(Value = "Europe/Istanbul")]
        EuropeIstanbul,
        [EnumMember(Value = "Europe/Moscow")]
        EuropeMoscow,
        [EnumMember(Value = "Asia/Tehran")]
        AsiaTehran,
        [EnumMember(Value = "Asia/Dubai")]
        AsiaDubai,
        [EnumMember(Value = "Asia/Ashgabat")]
        AsiaAshgabat,
        [EnumMember(Value = "Asia/Kolkata")]
        AsiaKolkata,
        [EnumMember(Value = "Asia/Kathmandu")]
        AsiaKathmandu,
        [EnumMember(Value = "Asia/Almaty")]
        AsiaAlmaty,
        [EnumMember(Value = "Asia/Bangkok")]
        AsiaBangkok,
        [EnumMember(Value = "Asia/Jakarta")]
        AsiaJakarta,
        [EnumMember(Value = "Asia/Hong_Kong")]
        AsiaHongKong,
        [EnumMember(Value = "Asia/Shanghai")]
        AsiaShanghai,
        [EnumMember(Value = "Australia/Perth")]
        AustraliaPerth,
        [EnumMember(Value = "Asia/Pyongyang")]
        AsiaPyongyang,
        [EnumMember(Value = "Asia/Seoul")]
        AsiaSeoul,
        [EnumMember(Value = "Asia/Tokyo")]
        AsiaTokyo,
        [EnumMember(Value = "Australia/Darwin")]
        AustraliaDarwin,
        [EnumMember(Value = "Australia/Sydney")]
        AustraliaSydney,
        [EnumMember(Value = "Asia/Magadan")]
        AsiaMagadan,
        [EnumMember(Value = "Pacific/Auckland")]
        PacificAuckland
    }

    [Newtonsoft.Json.JsonConverter(typeof(Newtonsoft.Json.Converters.StringEnumConverter))]
    public enum EventEndTimezoneInput
    {
        [EnumMember(Value = "Pacific/Midway")]
        PacificMidway,
        [EnumMember(Value = "Pacific/Honolulu")]
        PacificHonolulu,
        [EnumMember(Value = "America/Anchorage")]
        AmericaAnchorage,
        [EnumMember(Value = "America/Los_Angeles")]
        AmericaLosAngeles,
        [EnumMember(Value = "America/Denver")]
        AmericaDenver,
        [EnumMember(Value = "America/Chicago")]
        AmericaChicago,
        [EnumMember(Value = "America/New_York")]
        AmericaNewYork,
        [EnumMember(Value = "America/Santiago")]
        AmericaSantiago,
        [EnumMember(Value = "America/Halifax")]
        AmericaHalifax,
        [EnumMember(Value = "America/Curacao")]
        AmericaCuracao,
        [EnumMember(Value = "America/St_Johns")]
        AmericaStJohns,
        [EnumMember(Value = "America/Sao_Paulo")]
        AmericaSaoPaulo,
        [EnumMember(Value = "America/Argentina/Buenos_Aires")]
        AmericaArgentinaBuenosAires,
        [EnumMember(Value = "America/Noronha")]
        AmericaNoronha,
        [EnumMember(Value = "Atlantic/Azores")]
        AtlanticAzores,
        [EnumMember(Value = "Europe/London")]
        EuropeLondon,
        [EnumMember(Value = "Africa/Casablanca")]
        AfricaCasablanca,
        [EnumMember(Value = "Europe/Paris")]
        EuropeParis,
        [EnumMember(Value = "Europe/Copenhagen")]
        EuropeCopenhagen,
        [EnumMember(Value = "Europe/Madrid")]
        EuropeMadrid,
        [EnumMember(Value = "Europe/Rome")]
        EuropeRome,
        [EnumMember(Value = "Africa/Cairo")]
        AfricaCairo,
        [EnumMember(Value = "Africa/Johannesburg")]
        AfricaJohannesburg,
        [EnumMember(Value = "Europe/Athens")]
        EuropeAthens,
        [EnumMember(Value = "Africa/Nairobi")]
        AfricaNairobi,
        [EnumMember(Value = "Europe/Istanbul")]
        EuropeIstanbul,
        [EnumMember(Value = "Europe/Moscow")]
        EuropeMoscow,
        [EnumMember(Value = "Asia/Tehran")]
        AsiaTehran,
        [EnumMember(Value = "Asia/Dubai")]
        AsiaDubai,
        [EnumMember(Value = "Asia/Ashgabat")]
        AsiaAshgabat,
        [EnumMember(Value = "Asia/Kolkata")]
        AsiaKolkata,
        [EnumMember(Value = "Asia/Kathmandu")]
        AsiaKathmandu,
        [EnumMember(Value = "Asia/Almaty")]
        AsiaAlmaty,
        [EnumMember(Value = "Asia/Bangkok")]
        AsiaBangkok,
        [EnumMember(Value = "Asia/Jakarta")]
        AsiaJakarta,
        [EnumMember(Value = "Asia/Hong_Kong")]
        AsiaHongKong,
        [EnumMember(Value = "Asia/Shanghai")]
        AsiaShanghai,
        [EnumMember(Value = "Australia/Perth")]
        AustraliaPerth,
        [EnumMember(Value = "Asia/Pyongyang")]
        AsiaPyongyang,
        [EnumMember(Value = "Asia/Seoul")]
        AsiaSeoul,
        [EnumMember(Value = "Asia/Tokyo")]
        AsiaTokyo,
        [EnumMember(Value = "Australia/Darwin")]
        AustraliaDarwin,
        [EnumMember(Value = "Australia/Sydney")]
        AustraliaSydney,
        [EnumMember(Value = "Asia/Magadan")]
        AsiaMagadan,
        [EnumMember(Value = "Pacific/Auckland")]
        PacificAuckland
    }

    [Newtonsoft.Json.JsonConverter(typeof(Newtonsoft.Json.Converters.StringEnumConverter))]
    public enum EventCurrencyInput
    {
        [EnumMember(Value = "USD")]
        Usd,
        [EnumMember(Value = "AUD")]
        Aud,
        [EnumMember(Value = "CAD")]
        Cad,
        [EnumMember(Value = "CHF")]
        Chf,
        [EnumMember(Value = "DKK")]
        Dkk,
        [EnumMember(Value = "EUR")]
        Eur,
        [EnumMember(Value = "GBP")]
        Gbp,
        [EnumMember(Value = "HKD")]
        Hkd,
        [EnumMember(Value = "IDR")]
        Idr,
        [EnumMember(Value = "INR")]
        Inr,
        [EnumMember(Value = "JPY")]
        Jpy,
        [EnumMember(Value = "KRW")]
        Krw,
        [EnumMember(Value = "MXN")]
        Mxn,
        [EnumMember(Value = "MYR")]
        Myr,
        [EnumMember(Value = "NOK")]
        Nok,
        [EnumMember(Value = "NZD")]
        Nzd,
        [EnumMember(Value = "RUB")]
        Rub,
        [EnumMember(Value = "SAR")]
        Sar,
        [EnumMember(Value = "SEK")]
        Sek,
        [EnumMember(Value = "TRY")]
        Try,
        [EnumMember(Value = "TWD")]
        Twd,
        [EnumMember(Value = "ZAR")]
        Zar
    }

    public class GetEventsForOrganizationResponseItem
    {
        [JsonProperty("name")]
        public GetEventsForOrganizationResponseItemNameType Name { get; set; }

        [JsonProperty("description")]
        public GetEventsForOrganizationResponseItemDescriptionType Description { get; set; }

        [JsonProperty("id")]
        public string Id { get; set; }

        [JsonProperty("url")]
        public string Url { get; set; }

        [JsonProperty("start")]
        public GetEventsForOrganizationResponseItemStartType Start { get; set; }

        [JsonProperty("end")]
        public GetEventsForOrganizationResponseItemEndType End { get; set; }

        [JsonProperty("created")]
        public string CreatedDateTime { get; set; }

        [JsonProperty("changed")]
        public string ChagedDateTime { get; set; }

        [JsonProperty("capacity")]
        public int Capacity { get; set; }

        [JsonProperty("online_event")]
        public bool IsOnlineEvent { get; set; }

        [JsonProperty("organizer_id")]
        public string OrganizerId { get; set; }

        [JsonProperty("organization_id")]
        public string OrganizationId { get; set; }

        [JsonProperty("venue_id")]
        public string VenueId { get; set; }

        [JsonProperty("category_id")]
        public string CategoryId { get; set; }
    }

    public class GetEventsForOrganizationResponseItemNameType
    {
        [JsonProperty("text")]
        public string Name { get; set; }
    }

    public class GetEventsForOrganizationResponseItemDescriptionType
    {
        [JsonProperty("text")]
        public string Description { get; set; }
    }

    public class GetEventsForOrganizationResponseItemStartType
    {
        [JsonProperty("timezone")]
        public string Timezone { get; set; }

        [JsonProperty("local")]
        public string Local { get; set; }

        [JsonProperty("utc")]
        public string Utc { get; set; }
    }

    public class GetEventsForOrganizationResponseItemEndType
    {
        [JsonProperty("timezone")]
        public string Timezone { get; set; }

        [JsonProperty("local")]
        public string Local { get; set; }

        [JsonProperty("utc")]
        public string Utc { get; set; }
    }

    public class GetOrdersResponseItem
    {
        [JsonProperty("id")]
        public string Id { get; set; }

        [JsonProperty("name")]
        public string Name { get; set; }

        [JsonProperty("first_name")]
        public string FirstName { get; set; }

        [JsonProperty("last_name")]
        public string LastName { get; set; }

        [JsonProperty("email")]
        public string Email { get; set; }

        [JsonProperty("status")]
        public string Status { get; set; }
    }
}

namespace Microsoft.Azure.Workflows.Sdk
{
    using Microsoft.Azure.Workflows.Sdk.Connectors.Eventbrite;

    public partial class WorkflowManagedActions
    {
        public EventbriteActions Eventbrite(string connectionId) => new EventbriteActions(connectionId);
    }

    public partial class WorkflowManagedTriggers
    {
        public EventbriteTriggers Eventbrite(string connectionId) => new EventbriteTriggers(connectionId);
    }
}