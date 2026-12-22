//------------------------------------------------------------
// Copyright (c) Microsoft Corporation.  All rights reserved.
//------------------------------------------------------------

namespace Microsoft.Azure.Workflows.Sdk.Connectors.Businessbox
{
    using System.Linq.Expressions;
    using Microsoft.Azure.Workflows.Sdk.Expressions;
    using System.Runtime.Serialization;
    using Newtonsoft.Json;
    using Newtonsoft.Json.Linq;

    public class BusinessboxActions([ConnectionName] string connectionId)
    {
        [ConnectorOperation(Type = ConnectorType.ApiManagement, ConnectorName = "businessbox")]
        public IBodyWorkflowAction<Account, ApiConnectionActionConfiguration> GetCurrentAccount()
        {
            return new DeferredBodyAction<Account, ApiConnectionActionConfiguration>(() =>
            {
                var apiCallPath = "/me";
                var apiCallHttpMethod = "get";
                var callPayload = new ApiConnectionActionInput(apiCallPath, apiCallHttpMethod, connectionId);
                return new ApiConnectionAction<Account>(callPayload);
            });
        }

        [ConnectorOperation(Type = ConnectorType.ApiManagement, ConnectorName = "businessbox")]
        public IBodyWorkflowAction<EventTypeList, ApiConnectionActionConfiguration> ListEventTypes(Expression<Func<ActiveInput>> active = null, Expression<Func<int>> limit = null, Expression<Func<string>> cursor = null)
        {
            var __workflow_active = WorkflowExpression.Compile(active, nameof(active), required: false);
            var __workflow_limit = WorkflowExpression.Compile(limit, nameof(limit), required: false);
            var __workflow_cursor = WorkflowExpression.Compile(cursor, nameof(cursor), required: false);
            return new DeferredBodyAction<EventTypeList, ApiConnectionActionConfiguration>(() =>
            {
                var apiCallPath = "/event-types";
                var apiCallHttpMethod = "get";
                var callPayload = new ApiConnectionActionInput(apiCallPath, apiCallHttpMethod, connectionId);
                callPayload.Queries["active"] = Convert.ToString("true");
                if (__workflow_active != null)
                    callPayload.Queries["active"] = ExpressionConverter.Convert(__workflow_active);
                callPayload.Queries["limit"] = Convert.ToString(50);
                if (__workflow_limit != null)
                    callPayload.Queries["limit"] = ExpressionConverter.Convert(__workflow_limit);
                if (__workflow_cursor != null)
                    callPayload.Queries["cursor"] = ExpressionConverter.Convert(__workflow_cursor);
                return new ApiConnectionAction<EventTypeList>(callPayload);
            });
        }

        [ConnectorOperation(Type = ConnectorType.ApiManagement, ConnectorName = "businessbox")]
        public IBodyWorkflowAction<Slots, ApiConnectionActionConfiguration> ListAvailableStartTimes(Expression<Func<string>> id, Expression<Func<string>> from, Expression<Func<string>> to)
        {
            var __workflow_id = WorkflowExpression.Compile(id, nameof(id), required: true);
            var __workflow_from = WorkflowExpression.Compile(from, nameof(from), required: true);
            var __workflow_to = WorkflowExpression.Compile(to, nameof(to), required: true);
            return new DeferredBodyAction<Slots, ApiConnectionActionConfiguration>(() =>
            {
                var apiCallPath = ExpressionConverter.Convert(WorkflowExpression.GeneratedPath("/event-types/{0}/slots", __workflow_id.WithUrlEncoding(1)));
                var apiCallHttpMethod = "get";
                var callPayload = new ApiConnectionActionInput(apiCallPath, apiCallHttpMethod, connectionId);
                callPayload.Queries["from"] = ExpressionConverter.Convert(__workflow_from);
                callPayload.Queries["to"] = ExpressionConverter.Convert(__workflow_to);
                return new ApiConnectionAction<Slots>(callPayload);
            });
        }

        [ConnectorOperation(Type = ConnectorType.ApiManagement, ConnectorName = "businessbox")]
        public IBodyWorkflowAction<BookingList, ApiConnectionActionConfiguration> ListBookings(Expression<Func<string>> status = null, Expression<Func<string>> eventTypeId = null, Expression<Func<string>> email = null, Expression<Func<string>> startFrom = null, Expression<Func<string>> startTo = null, Expression<Func<string>> updatedSince = null, Expression<Func<SortInput>> sort = null, Expression<Func<int>> limit = null, Expression<Func<string>> cursor = null)
        {
            var __workflow_status = WorkflowExpression.Compile(status, nameof(status), required: false);
            var __workflow_eventTypeId = WorkflowExpression.Compile(eventTypeId, nameof(eventTypeId), required: false);
            var __workflow_email = WorkflowExpression.Compile(email, nameof(email), required: false);
            var __workflow_startFrom = WorkflowExpression.Compile(startFrom, nameof(startFrom), required: false);
            var __workflow_startTo = WorkflowExpression.Compile(startTo, nameof(startTo), required: false);
            var __workflow_updatedSince = WorkflowExpression.Compile(updatedSince, nameof(updatedSince), required: false);
            var __workflow_sort = WorkflowExpression.Compile(sort, nameof(sort), required: false);
            var __workflow_limit = WorkflowExpression.Compile(limit, nameof(limit), required: false);
            var __workflow_cursor = WorkflowExpression.Compile(cursor, nameof(cursor), required: false);
            return new DeferredBodyAction<BookingList, ApiConnectionActionConfiguration>(() =>
            {
                var apiCallPath = "/bookings";
                var apiCallHttpMethod = "get";
                var callPayload = new ApiConnectionActionInput(apiCallPath, apiCallHttpMethod, connectionId);
                if (__workflow_status != null)
                    callPayload.Queries["status"] = ExpressionConverter.Convert(__workflow_status);
                if (__workflow_eventTypeId != null)
                    callPayload.Queries["eventTypeId"] = ExpressionConverter.Convert(__workflow_eventTypeId);
                if (__workflow_email != null)
                    callPayload.Queries["email"] = ExpressionConverter.Convert(__workflow_email);
                if (__workflow_startFrom != null)
                    callPayload.Queries["startFrom"] = ExpressionConverter.Convert(__workflow_startFrom);
                if (__workflow_startTo != null)
                    callPayload.Queries["startTo"] = ExpressionConverter.Convert(__workflow_startTo);
                if (__workflow_updatedSince != null)
                    callPayload.Queries["updatedSince"] = ExpressionConverter.Convert(__workflow_updatedSince);
                callPayload.Queries["sort"] = Convert.ToString("-createdAt");
                if (__workflow_sort != null)
                    callPayload.Queries["sort"] = ExpressionConverter.Convert(__workflow_sort);
                callPayload.Queries["limit"] = Convert.ToString(50);
                if (__workflow_limit != null)
                    callPayload.Queries["limit"] = ExpressionConverter.Convert(__workflow_limit);
                if (__workflow_cursor != null)
                    callPayload.Queries["cursor"] = ExpressionConverter.Convert(__workflow_cursor);
                return new ApiConnectionAction<BookingList>(callPayload);
            });
        }

        [ConnectorOperation(Type = ConnectorType.ApiManagement, ConnectorName = "businessbox")]
        public IBodyWorkflowAction<Booking, ApiConnectionActionConfiguration> CreateBooking(Expression<Func<CreateBookingBodyInput>> body, Expression<Func<string>> idempotencyKey = null)
        {
            var __workflow_body = WorkflowExpression.Compile(body, nameof(body), required: true);
            var __workflow_idempotencyKey = WorkflowExpression.Compile(idempotencyKey, nameof(idempotencyKey), required: false);
            return new DeferredBodyAction<Booking, ApiConnectionActionConfiguration>(() =>
            {
                var apiCallPath = "/bookings";
                var apiCallHttpMethod = "post";
                var callPayload = new ApiConnectionActionInput(apiCallPath, apiCallHttpMethod, connectionId);
                if (__workflow_idempotencyKey != null)
                    callPayload.Headers["Idempotency-Key"] = ExpressionConverter.Convert(__workflow_idempotencyKey);
                callPayload.Body = ExpressionConverter.ConvertO(__workflow_body);
                return new ApiConnectionAction<Booking>(callPayload);
            });
        }

        [ConnectorOperation(Type = ConnectorType.ApiManagement, ConnectorName = "businessbox")]
        public IBodyWorkflowAction<Booking, ApiConnectionActionConfiguration> GetBooking(Expression<Func<string>> id)
        {
            var __workflow_id = WorkflowExpression.Compile(id, nameof(id), required: true);
            return new DeferredBodyAction<Booking, ApiConnectionActionConfiguration>(() =>
            {
                var apiCallPath = ExpressionConverter.Convert(WorkflowExpression.GeneratedPath("/bookings/{0}", __workflow_id.WithUrlEncoding(1)));
                var apiCallHttpMethod = "get";
                var callPayload = new ApiConnectionActionInput(apiCallPath, apiCallHttpMethod, connectionId);
                return new ApiConnectionAction<Booking>(callPayload);
            });
        }

        [ConnectorOperation(Type = ConnectorType.ApiManagement, ConnectorName = "businessbox")]
        public IBodyWorkflowAction<Booking, ApiConnectionActionConfiguration> CancelBooking(Expression<Func<string>> id, Expression<Func<CancelBookingBodyInput>> body = null)
        {
            var __workflow_id = WorkflowExpression.Compile(id, nameof(id), required: true);
            var __workflow_body = WorkflowExpression.Compile(body, nameof(body), required: false);
            return new DeferredBodyAction<Booking, ApiConnectionActionConfiguration>(() =>
            {
                var apiCallPath = ExpressionConverter.Convert(WorkflowExpression.GeneratedPath("/bookings/{0}/cancel", __workflow_id.WithUrlEncoding(1)));
                var apiCallHttpMethod = "post";
                var callPayload = new ApiConnectionActionInput(apiCallPath, apiCallHttpMethod, connectionId);
                if (__workflow_body != null)
                    callPayload.Body = ExpressionConverter.ConvertO(__workflow_body);
                return new ApiConnectionAction<Booking>(callPayload);
            });
        }

        [ConnectorOperation(Type = ConnectorType.ApiManagement, ConnectorName = "businessbox")]
        public IBodyWorkflowAction<Invite, ApiConnectionActionConfiguration> CreateInviteLink(Expression<Func<CreateInviteLinkBodyInput>> body, Expression<Func<string>> idempotencyKey = null)
        {
            var __workflow_body = WorkflowExpression.Compile(body, nameof(body), required: true);
            var __workflow_idempotencyKey = WorkflowExpression.Compile(idempotencyKey, nameof(idempotencyKey), required: false);
            return new DeferredBodyAction<Invite, ApiConnectionActionConfiguration>(() =>
            {
                var apiCallPath = "/invites";
                var apiCallHttpMethod = "post";
                var callPayload = new ApiConnectionActionInput(apiCallPath, apiCallHttpMethod, connectionId);
                if (__workflow_idempotencyKey != null)
                    callPayload.Headers["Idempotency-Key"] = ExpressionConverter.Convert(__workflow_idempotencyKey);
                callPayload.Body = ExpressionConverter.ConvertO(__workflow_body);
                return new ApiConnectionAction<Invite>(callPayload);
            });
        }
    }

    public class BusinessboxTriggers([ConnectionName] string connectionId)
    {
        [ConnectorOperation(Type = ConnectorType.ApiManagement, ConnectorName = "businessbox")]
        public IBodyWorkflowTrigger<WebhookSubscription, ApiConnectionPollingTriggerConfiguration> OnBookingEvent(Expression<Func<OnBookingEventBodyInput>> body)
        {
            var __workflow_body = WorkflowExpression.Compile(body, nameof(body), required: true);
            return new DeferredBodyTrigger<WebhookSubscription, ApiConnectionPollingTriggerConfiguration>(() =>
            {
                var apiCallPath = "/webhooks";
                var apiCallHttpMethod = "post";
                var callPayload = new ApiConnectionActionInput(apiCallPath, apiCallHttpMethod, connectionId);
                callPayload.Body = ExpressionConverter.ConvertO(__workflow_body);
                return new ApiConnectionPollingTrigger<WebhookSubscription>(callPayload);
            });
        }
    }

    public class Account
    {
        [JsonProperty("id")]
        public string AccountId { get; set; }

        [JsonProperty("name")]
        public string AccountName { get; set; }

        [JsonProperty("email")]
        public string AccountEmail { get; set; }

        [JsonProperty("handle")]
        public string Handle { get; set; }

        [JsonProperty("locale")]
        public AccountLanguageType Language { get; set; }

        [JsonProperty("timezone")]
        public string TimeZone { get; set; }

        [JsonProperty("bookingPageUrl")]
        public string BookingPageUrl { get; set; }

        [JsonProperty("plan")]
        public AccountPlanType Plan { get; set; }

        [JsonProperty("scopes")]
        public AccountScopesTypeItem[] Scopes { get; set; }
    }

    [Newtonsoft.Json.JsonConverter(typeof(Newtonsoft.Json.Converters.StringEnumConverter))]
    public enum AccountLanguageType
    {
        [EnumMember(Value = "en")]
        En,
        [EnumMember(Value = "ja")]
        Ja
    }

    [Newtonsoft.Json.JsonConverter(typeof(Newtonsoft.Json.Converters.StringEnumConverter))]
    public enum AccountPlanType
    {
        [EnumMember(Value = "free")]
        Free,
        [EnumMember(Value = "standard")]
        Standard
    }

    [Newtonsoft.Json.JsonConverter(typeof(Newtonsoft.Json.Converters.StringEnumConverter))]
    public enum AccountScopesTypeItem
    {
        [EnumMember(Value = "event_types:read")]
        EventTypesRead,
        [EnumMember(Value = "bookings:read")]
        BookingsRead,
        [EnumMember(Value = "bookings:write")]
        BookingsWrite,
        [EnumMember(Value = "webhooks:manage")]
        WebhooksManage
    }

    public class EventTypeList
    {
        [JsonProperty("items")]
        public EventType[] EventTypes { get; set; }

        [JsonProperty("nextCursor")]
        public string NextCursor { get; set; }
    }

    public class EventType
    {
        [JsonProperty("id")]
        public string EventTypeId { get; set; }

        [JsonProperty("name")]
        public string EventTypeName { get; set; }

        [JsonProperty("nameI18n")]
        public EventTypeEventTypeNamesType EventTypeNames { get; set; }

        [JsonProperty("description")]
        public string EventTypeDescription { get; set; }

        [JsonProperty("slug")]
        public string EventTypeSlug { get; set; }

        [JsonProperty("durationMinutes")]
        public int DurationInMinutes { get; set; }

        [JsonProperty("visibility")]
        public EventTypeVisibilityType Visibility { get; set; }

        [JsonProperty("active")]
        public bool Active { get; set; }

        [JsonProperty("bookingUrl")]
        public string BookingUrl { get; set; }

        [JsonProperty("price")]
        public JToken Price { get; set; }

        [JsonProperty("payOnArrival")]
        public bool PayOnArrival { get; set; }

        [JsonProperty("locationKind")]
        public string LocationType { get; set; }

        [JsonProperty("createdAt")]
        public string CreatedAt { get; set; }

        [JsonProperty("updatedAt")]
        public string UpdatedAt { get; set; }
    }

    public class EventTypeEventTypeNamesType
    {
        [JsonProperty("en")]
        public string English { get; set; }

        [JsonProperty("ja")]
        public string Japanese { get; set; }
    }

    [Newtonsoft.Json.JsonConverter(typeof(Newtonsoft.Json.Converters.StringEnumConverter))]
    public enum EventTypeVisibilityType
    {
        [EnumMember(Value = "public")]
        Public,
        [EnumMember(Value = "invite_only")]
        InviteOnly
    }

    [Newtonsoft.Json.JsonConverter(typeof(Newtonsoft.Json.Converters.StringEnumConverter))]
    public enum ActiveInput
    {
        [EnumMember(Value = "true")]
        True,
        [EnumMember(Value = "false")]
        False
    }

    public class Slots
    {
        [JsonProperty("slots")]
        public string[] AvailableStartTimes { get; set; }

        [JsonProperty("calendarBlocked")]
        public bool CalendarUnavailable { get; set; }
    }

    public class BookingList
    {
        [JsonProperty("items")]
        public Booking[] Bookings { get; set; }

        [JsonProperty("nextCursor")]
        public string NextCursor { get; set; }
    }

    public class Booking
    {
        [JsonProperty("id")]
        public string BookingId { get; set; }

        [JsonProperty("status")]
        public BookingStatusType Status { get; set; }

        [JsonProperty("start")]
        public string StartTime { get; set; }

        [JsonProperty("end")]
        public string EndTime { get; set; }

        [JsonProperty("hostTimezone")]
        public string HostTimeZone { get; set; }

        [JsonProperty("eventType")]
        public BookingEventTypeType EventType { get; set; }

        [JsonProperty("booker")]
        public BookingCustomerType Customer { get; set; }

        [JsonProperty("answers")]
        public BookingAnswersTypeItem[] Answers { get; set; }

        [JsonProperty("bookerNotes")]
        public string CustomerNotes { get; set; }

        [JsonProperty("location")]
        public BookingLocationType Location { get; set; }

        [JsonProperty("joinUrl")]
        public string JoinUrl { get; set; }

        [JsonProperty("source")]
        public BookingSourceType Source { get; set; }

        [JsonProperty("payment")]
        public JToken Payment { get; set; }

        [JsonProperty("cancellation")]
        public JToken Cancellation { get; set; }

        [JsonProperty("manageUrl")]
        public string ManageUrl { get; set; }

        [JsonProperty("createdAt")]
        public string CreatedAt { get; set; }

        [JsonProperty("updatedAt")]
        public string UpdatedAt { get; set; }
    }

    [Newtonsoft.Json.JsonConverter(typeof(Newtonsoft.Json.Converters.StringEnumConverter))]
    public enum BookingStatusType
    {
        [EnumMember(Value = "held")]
        Held,
        [EnumMember(Value = "awaiting_payment")]
        AwaitingPayment,
        [EnumMember(Value = "confirmed")]
        Confirmed,
        [EnumMember(Value = "cancelled")]
        Cancelled,
        [EnumMember(Value = "completed")]
        Completed,
        [EnumMember(Value = "no_show")]
        NoShow
    }

    public class BookingEventTypeType
    {
        [JsonProperty("id")]
        public string EventTypeId { get; set; }

        [JsonProperty("name")]
        public string EventTypeName { get; set; }

        [JsonProperty("nameI18n")]
        public BookingEventTypeTypeEventTypeNamesType EventTypeNames { get; set; }

        [JsonProperty("slug")]
        public string EventTypeSlug { get; set; }
    }

    public class BookingEventTypeTypeEventTypeNamesType
    {
        [JsonProperty("en")]
        public string English { get; set; }

        [JsonProperty("ja")]
        public string Japanese { get; set; }
    }

    public class BookingCustomerType
    {
        [JsonProperty("name")]
        public string CustomerName { get; set; }

        [JsonProperty("email")]
        public string CustomerEmail { get; set; }

        [JsonProperty("phone")]
        public string CustomerPhone { get; set; }

        [JsonProperty("locale")]
        public BookingCustomerTypeCustomerLanguageType CustomerLanguage { get; set; }

        [JsonProperty("timezone")]
        public string CustomerTimeZone { get; set; }
    }

    [Newtonsoft.Json.JsonConverter(typeof(Newtonsoft.Json.Converters.StringEnumConverter))]
    public enum BookingCustomerTypeCustomerLanguageType
    {
        [EnumMember(Value = "en")]
        En,
        [EnumMember(Value = "ja")]
        Ja
    }

    public class BookingAnswersTypeItem
    {
        [JsonProperty("questionId")]
        public string QuestionId { get; set; }

        [JsonProperty("label")]
        public string Question { get; set; }

        [JsonProperty("labelI18n")]
        public BookingAnswersTypeItemQuestionLabelsType QuestionLabels { get; set; }

        [JsonProperty("value")]
        public string Answer { get; set; }
    }

    public class BookingAnswersTypeItemQuestionLabelsType
    {
        [JsonProperty("en")]
        public string English { get; set; }

        [JsonProperty("ja")]
        public string Japanese { get; set; }
    }

    public class BookingLocationType
    {
        [JsonProperty("kind")]
        public string LocationType { get; set; }

        [JsonProperty("direction")]
        public string PhoneDirection { get; set; }

        [JsonProperty("hostPhone")]
        public string HostPhone { get; set; }

        [JsonProperty("address")]
        public string Address { get; set; }

        [JsonProperty("text")]
        public BookingLocationTypeCustomLocationTextType CustomLocationText { get; set; }
    }

    public class BookingLocationTypeCustomLocationTextType
    {
        [JsonProperty("en")]
        public string English { get; set; }

        [JsonProperty("ja")]
        public string Japanese { get; set; }
    }

    [Newtonsoft.Json.JsonConverter(typeof(Newtonsoft.Json.Converters.StringEnumConverter))]
    public enum BookingSourceType
    {
        [EnumMember(Value = "public")]
        Public,
        [EnumMember(Value = "manual")]
        Manual,
        [EnumMember(Value = "reschedule")]
        Reschedule
    }

    [Newtonsoft.Json.JsonConverter(typeof(Newtonsoft.Json.Converters.StringEnumConverter))]
    public enum SortInput
    {
        [EnumMember(Value = "-createdAt")]
        CreatedAt,
        [EnumMember(Value = "start")]
        Start2,
        [EnumMember(Value = "-start")]
        Start,
        [EnumMember(Value = "-updatedAt")]
        UpdatedAt
    }

    public class CreateBookingBodyInput
    {
        public CreateBookingBodyInput(string eventType, string startTime, BodyInputBookerType booker)
        {
            this.EventType = eventType;
            this.StartTime = startTime;
            this.Booker = booker;
        }

        [JsonProperty("eventTypeId", DefaultValueHandling = DefaultValueHandling.Include)]
        public string EventType { get; set; }

        [JsonProperty("start", DefaultValueHandling = DefaultValueHandling.Include)]
        public string StartTime { get; set; }

        [JsonProperty("booker", DefaultValueHandling = DefaultValueHandling.Include)]
        public BodyInputBookerType Booker { get; set; }

        [JsonProperty("notes")]
        public string Notes { get; set; }

        [JsonProperty("notify", DefaultValueHandling = DefaultValueHandling.Include)]
        public bool? SendConfirmation { get; set; } = true;
    }

    public class BodyInputBookerType
    {
        public BodyInputBookerType(string customerName, string customerEmail)
        {
            this.CustomerName = customerName;
            this.CustomerEmail = customerEmail;
        }

        [JsonProperty("name", DefaultValueHandling = DefaultValueHandling.Include)]
        public string CustomerName { get; set; }

        [JsonProperty("email", DefaultValueHandling = DefaultValueHandling.Include)]
        public string CustomerEmail { get; set; }

        [JsonProperty("phone")]
        public string CustomerPhone { get; set; }

        [JsonProperty("locale", DefaultValueHandling = DefaultValueHandling.Include)]
        public BodyInputBookerTypeCustomerLanguageType? CustomerLanguage { get; set; } = global::Microsoft.Azure.Workflows.Sdk.Connectors.Businessbox.BodyInputBookerTypeCustomerLanguageType.Ja;

        [JsonProperty("timezone", DefaultValueHandling = DefaultValueHandling.Include)]
        public string CustomerTimeZone { get; set; } = "Asia/Tokyo";
    }

    [Newtonsoft.Json.JsonConverter(typeof(Newtonsoft.Json.Converters.StringEnumConverter))]
    public enum BodyInputBookerTypeCustomerLanguageType
    {
        [EnumMember(Value = "en")]
        En,
        [EnumMember(Value = "ja")]
        Ja
    }

    public class CancelBookingBodyInput
    {
        [JsonProperty("message")]
        public string MessageToCustomer { get; set; }
    }

    public class Invite
    {
        [JsonProperty("id")]
        public string InviteId { get; set; }

        [JsonProperty("eventTypeId")]
        public string EventTypeId { get; set; }

        [JsonProperty("url")]
        public string InviteUrl { get; set; }

        [JsonProperty("name")]
        public string InviteeName { get; set; }

        [JsonProperty("email")]
        public string InviteeEmail { get; set; }

        [JsonProperty("expiresAt")]
        public string ExpiresAt { get; set; }

        [JsonProperty("usedAt")]
        public string UsedAt { get; set; }

        [JsonProperty("bookingId")]
        public string BookingId { get; set; }

        [JsonProperty("createdAt")]
        public string CreatedAt { get; set; }
    }

    public class CreateInviteLinkBodyInput
    {
        public CreateInviteLinkBodyInput(string eventType)
        {
            this.EventType = eventType;
        }

        [JsonProperty("eventTypeId", DefaultValueHandling = DefaultValueHandling.Include)]
        public string EventType { get; set; }

        [JsonProperty("name")]
        public string InviteeName { get; set; }

        [JsonProperty("email")]
        public string InviteeEmail { get; set; }

        [JsonProperty("expiresInDays", DefaultValueHandling = DefaultValueHandling.Include)]
        public int? ExpiresInDays { get; set; } = 14;
    }

    public class WebhookSubscription
    {
        [JsonProperty("id")]
        public string SubscriptionId { get; set; }

        [JsonProperty("url")]
        public string CallbackUrl { get; set; }

        [JsonProperty("events")]
        public string[] Events { get; set; }

        [JsonProperty("status")]
        public string SubscriptionStatus { get; set; }

        [JsonProperty("createdAt")]
        public string CreatedAt { get; set; }
    }

    public class OnBookingEventBodyInput
    {
        public OnBookingEventBodyInput(BodyInputEventsTypeItem[] events)
        {
            this.Events = events;
        }

        [JsonProperty("url", DefaultValueHandling = DefaultValueHandling.Include)]
        internal string CallbackUrl { get; set; } = "#{listCallbackUrl()}";

        [JsonProperty("events", DefaultValueHandling = DefaultValueHandling.Include)]
        public BodyInputEventsTypeItem[] Events { get; set; }

        [JsonProperty("description", DefaultValueHandling = DefaultValueHandling.Include)]
        internal string SubscriptionLabel { get; set; } = "Microsoft Power Platform";
    }

    [Newtonsoft.Json.JsonConverter(typeof(Newtonsoft.Json.Converters.StringEnumConverter))]
    public enum BodyInputEventsTypeItem
    {
        [EnumMember(Value = "booking.created")]
        BookingCreated,
        [EnumMember(Value = "booking.rescheduled")]
        BookingRescheduled,
        [EnumMember(Value = "booking.cancelled")]
        BookingCancelled,
        [EnumMember(Value = "booking.no_show")]
        BookingNoShow,
        [EnumMember(Value = "*")]
        Unnamed
    }
}

namespace Microsoft.Azure.Workflows.Sdk
{
    using Microsoft.Azure.Workflows.Sdk.Connectors.Businessbox;

    public partial class WorkflowManagedActions
    {
        public BusinessboxActions Businessbox(string connectionId) => new BusinessboxActions(connectionId);
    }

    public partial class WorkflowManagedTriggers
    {
        public BusinessboxTriggers Businessbox(string connectionId) => new BusinessboxTriggers(connectionId);
    }
}