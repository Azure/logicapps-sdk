//------------------------------------------------------------
// Copyright (c) Microsoft Corporation.  All rights reserved.
//------------------------------------------------------------

namespace Microsoft.Azure.Workflows.Sdk.Connectors.Surveymonkeycanada
{
    using System.Linq.Expressions;
    using Microsoft.Azure.Workflows.Sdk.Expressions;
    using System.Runtime.Serialization;
    using Newtonsoft.Json;
    using Newtonsoft.Json.Linq;

    public class SurveymonkeycanadaActions([ConnectionName] string connectionId)
    {
        [ConnectorOperation(Type = ConnectorType.ApiManagement, ConnectorName = "surveymonkeycanada")]
        public IBodyWorkflowAction<Survey, ApiConnectionActionConfiguration> GetSurvey(Expression<Func<string>> surveyId)
        {
            var __workflow_surveyId = WorkflowExpression.Compile(surveyId, nameof(surveyId), required: true);
            return new DeferredBodyAction<Survey, ApiConnectionActionConfiguration>(() =>
            {
                var apiCallPath = ExpressionConverter.Convert(WorkflowExpression.GeneratedPath("/surveys/{0}", __workflow_surveyId.WithUrlEncoding(1)));
                var apiCallHttpMethod = "get";
                var callPayload = new ApiConnectionActionInput(apiCallPath, apiCallHttpMethod, connectionId);
                return new ApiConnectionAction<Survey>(callPayload);
            });
        }

        [ConnectorOperation(Type = ConnectorType.ApiManagement, ConnectorName = "surveymonkeycanada")]
        public IBodyWorkflowAction<SurveyMessageResponse, ApiConnectionActionConfiguration> SendMessage(Expression<Func<string>> surveyId, Expression<Func<string>> collectorId, Expression<Func<string>> messageId, Expression<Func<BodyInput>> body = null)
        {
            var __workflow_surveyId = WorkflowExpression.Compile(surveyId, nameof(surveyId), required: true);
            var __workflow_collectorId = WorkflowExpression.Compile(collectorId, nameof(collectorId), required: true);
            var __workflow_messageId = WorkflowExpression.Compile(messageId, nameof(messageId), required: true);
            var __workflow_body = WorkflowExpression.Compile(body, nameof(body), required: false);
            return new DeferredBodyAction<SurveyMessageResponse, ApiConnectionActionConfiguration>(() =>
            {
                var apiCallPath = ExpressionConverter.Convert(WorkflowExpression.GeneratedPath("/collectors/{0}/messages/{1}/send", __workflow_collectorId.WithUrlEncoding(1), __workflow_messageId.WithUrlEncoding(1)));
                var apiCallHttpMethod = "post";
                var callPayload = new ApiConnectionActionInput(apiCallPath, apiCallHttpMethod, connectionId);
                callPayload.Queries["surveyId"] = ExpressionConverter.Convert(__workflow_surveyId);
                if (__workflow_body != null)
                    callPayload.Body = ExpressionConverter.ConvertO(__workflow_body);
                return new ApiConnectionAction<SurveyMessageResponse>(callPayload);
            });
        }

        [ConnectorOperation(Type = ConnectorType.ApiManagement, ConnectorName = "surveymonkeycanada")]
        public IBodyWorkflowAction<GetResponseDetailsResponse, ApiConnectionActionConfiguration> GetResponseDetails(Expression<Func<string>> surveyId, Expression<Func<string>> responseId, Expression<Func<string>> questionIds = null)
        {
            var __workflow_surveyId = WorkflowExpression.Compile(surveyId, nameof(surveyId), required: true);
            var __workflow_responseId = WorkflowExpression.Compile(responseId, nameof(responseId), required: true);
            var __workflow_questionIds = WorkflowExpression.Compile(questionIds, nameof(questionIds), required: false);
            return new DeferredBodyAction<GetResponseDetailsResponse, ApiConnectionActionConfiguration>(() =>
            {
                var apiCallPath = ExpressionConverter.Convert(WorkflowExpression.GeneratedPath("/actions1/surveys/{0}/responses/{1}/details", __workflow_surveyId.WithUrlEncoding(1), __workflow_responseId.WithUrlEncoding(1)));
                var apiCallHttpMethod = "get";
                var callPayload = new ApiConnectionActionInput(apiCallPath, apiCallHttpMethod, connectionId);
                callPayload.Queries["simple"] = Convert.ToString(true);
                if (__workflow_questionIds != null)
                    callPayload.Queries["question_ids"] = ExpressionConverter.Convert(__workflow_questionIds);
                return new ApiConnectionAction<GetResponseDetailsResponse>(callPayload);
            });
        }

        [ConnectorOperation(Type = ConnectorType.ApiManagement, ConnectorName = "surveymonkeycanada")]
        public IBodyWorkflowAction<GetResponseDetailsNoPagesResponse, ApiConnectionActionConfiguration> GetResponseDetailsNoPages(Expression<Func<string>> surveyId, Expression<Func<string>> responseId, Expression<Func<string>> questionIds = null)
        {
            var __workflow_surveyId = WorkflowExpression.Compile(surveyId, nameof(surveyId), required: true);
            var __workflow_responseId = WorkflowExpression.Compile(responseId, nameof(responseId), required: true);
            var __workflow_questionIds = WorkflowExpression.Compile(questionIds, nameof(questionIds), required: false);
            return new DeferredBodyAction<GetResponseDetailsNoPagesResponse, ApiConnectionActionConfiguration>(() =>
            {
                var apiCallPath = ExpressionConverter.Convert(WorkflowExpression.GeneratedPath("/actions2/surveys/{0}/responses/{1}/details", __workflow_surveyId.WithUrlEncoding(1), __workflow_responseId.WithUrlEncoding(1)));
                var apiCallHttpMethod = "get";
                var callPayload = new ApiConnectionActionInput(apiCallPath, apiCallHttpMethod, connectionId);
                callPayload.Queries["simple"] = Convert.ToString(true);
                if (__workflow_questionIds != null)
                    callPayload.Queries["question_ids"] = ExpressionConverter.Convert(__workflow_questionIds);
                return new ApiConnectionAction<GetResponseDetailsNoPagesResponse>(callPayload);
            });
        }
    }

    public class SurveymonkeycanadaTriggers([ConnectionName] string connectionId)
    {
        [ConnectorOperation(Type = ConnectorType.ApiManagement, ConnectorName = "surveymonkeycanada")]
        public IBodyWorkflowTrigger<NewSurveysItem[], ApiConnectionPollingTriggerConfiguration> OnSurveyCreated()
        {
            return new DeferredBodyTrigger<NewSurveysItem[], ApiConnectionPollingTriggerConfiguration>(() =>
            {
                var apiCallPath = "/trigger1/surveys";
                var apiCallHttpMethod = "get";
                var callPayload = new ApiConnectionActionInput(apiCallPath, apiCallHttpMethod, connectionId);
                return new ApiConnectionPollingTrigger<NewSurveysItem[]>(callPayload);
            });
        }

        [ConnectorOperation(Type = ConnectorType.ApiManagement, ConnectorName = "surveymonkeycanada")]
        public IBodyWorkflowTrigger<NewCollectorsItem[], ApiConnectionPollingTriggerConfiguration> OnSurveyCollectorCreated(Expression<Func<string>> surveyId)
        {
            var __workflow_surveyId = WorkflowExpression.Compile(surveyId, nameof(surveyId), required: true);
            return new DeferredBodyTrigger<NewCollectorsItem[], ApiConnectionPollingTriggerConfiguration>(() =>
            {
                var apiCallPath = ExpressionConverter.Convert(WorkflowExpression.GeneratedPath("/trigger2/surveys/{0}/collectors", __workflow_surveyId.WithUrlEncoding(1)));
                var apiCallHttpMethod = "get";
                var callPayload = new ApiConnectionActionInput(apiCallPath, apiCallHttpMethod, connectionId);
                return new ApiConnectionPollingTrigger<NewCollectorsItem[]>(callPayload);
            });
        }

        [ConnectorOperation(Type = ConnectorType.ApiManagement, ConnectorName = "surveymonkeycanada")]
        public IBodyWorkflowTrigger<SurveyResponsesItem[], ApiConnectionPollingTriggerConfiguration> OnNewResponseAddedCollector(Expression<Func<string>> surveyId, Expression<Func<string>> collectorId)
        {
            var __workflow_surveyId = WorkflowExpression.Compile(surveyId, nameof(surveyId), required: true);
            var __workflow_collectorId = WorkflowExpression.Compile(collectorId, nameof(collectorId), required: true);
            return new DeferredBodyTrigger<SurveyResponsesItem[], ApiConnectionPollingTriggerConfiguration>(() =>
            {
                var apiCallPath = ExpressionConverter.Convert(WorkflowExpression.GeneratedPath("/trigger3/collectors/{0}/responses/bulk", __workflow_collectorId.WithUrlEncoding(1)));
                var apiCallHttpMethod = "get";
                var callPayload = new ApiConnectionActionInput(apiCallPath, apiCallHttpMethod, connectionId);
                callPayload.Queries["surveyId"] = ExpressionConverter.Convert(__workflow_surveyId);
                return new ApiConnectionPollingTrigger<SurveyResponsesItem[]>(callPayload);
            });
        }

        [ConnectorOperation(Type = ConnectorType.ApiManagement, ConnectorName = "surveymonkeycanada")]
        public IBodyWorkflowTrigger<SurveyResponsesItem[], ApiConnectionPollingTriggerConfiguration> OnNewResponseAddedSurvey(Expression<Func<string>> surveyId)
        {
            var __workflow_surveyId = WorkflowExpression.Compile(surveyId, nameof(surveyId), required: true);
            return new DeferredBodyTrigger<SurveyResponsesItem[], ApiConnectionPollingTriggerConfiguration>(() =>
            {
                var apiCallPath = ExpressionConverter.Convert(WorkflowExpression.GeneratedPath("/trigger4/surveys/{0}/responses/bulk", __workflow_surveyId.WithUrlEncoding(1)));
                var apiCallHttpMethod = "get";
                var callPayload = new ApiConnectionActionInput(apiCallPath, apiCallHttpMethod, connectionId);
                return new ApiConnectionPollingTrigger<SurveyResponsesItem[]>(callPayload);
            });
        }

        [ConnectorOperation(Type = ConnectorType.ApiManagement, ConnectorName = "surveymonkeycanada")]
        public IBodyWorkflowTrigger<SurveyResponsesItem[], ApiConnectionPollingTriggerConfiguration> OnNewResponseToQuestionAdded(Expression<Func<string>> surveyId, Expression<Func<string>> pageIds = null, Expression<Func<string>> questionIds = null)
        {
            var __workflow_surveyId = WorkflowExpression.Compile(surveyId, nameof(surveyId), required: true);
            var __workflow_pageIds = WorkflowExpression.Compile(pageIds, nameof(pageIds), required: false);
            var __workflow_questionIds = WorkflowExpression.Compile(questionIds, nameof(questionIds), required: false);
            return new DeferredBodyTrigger<SurveyResponsesItem[], ApiConnectionPollingTriggerConfiguration>(() =>
            {
                var apiCallPath = ExpressionConverter.Convert(WorkflowExpression.GeneratedPath("/trigger5/surveys/{0}/responses/bulk", __workflow_surveyId.WithUrlEncoding(1)));
                var apiCallHttpMethod = "get";
                var callPayload = new ApiConnectionActionInput(apiCallPath, apiCallHttpMethod, connectionId);
                if (__workflow_pageIds != null)
                    callPayload.Queries["page_ids"] = ExpressionConverter.Convert(__workflow_pageIds);
                if (__workflow_questionIds != null)
                    callPayload.Queries["question_ids"] = ExpressionConverter.Convert(__workflow_questionIds);
                return new ApiConnectionPollingTrigger<SurveyResponsesItem[]>(callPayload);
            });
        }
    }

    public class Survey
    {
        [JsonProperty("response_count")]
        public int ResponseCount { get; set; }

        [JsonProperty("page_count")]
        public int PageCount { get; set; }

        [JsonProperty("id")]
        public string SurveyId { get; set; }

        [JsonProperty("question_count")]
        public int QuestionCount { get; set; }

        [JsonProperty("category")]
        public string SurveyCategory { get; set; }

        [JsonProperty("preview")]
        public string PreviewUrl { get; set; }

        [JsonProperty("language")]
        public string Language { get; set; }

        [JsonProperty("date_modified")]
        public string ModifiedDate { get; set; }

        [JsonProperty("title")]
        public string Title { get; set; }

        [JsonProperty("analyze_url")]
        public string AnalyzeUrl { get; set; }

        [JsonProperty("summary_url")]
        public string SummaryUrl { get; set; }

        [JsonProperty("date_created")]
        public string CreatedDate { get; set; }

        [JsonProperty("collect_url")]
        public string CollectUrl { get; set; }

        [JsonProperty("edit_url")]
        public string EditUrl { get; set; }
    }

    public class SurveyMessageResponse
    {
        [JsonProperty("is_scheduled")]
        public string Link { get; set; }

        [JsonProperty("scheduled_date")]
        public string ScheduledDate { get; set; }

        [JsonProperty("body")]
        public string MessageBody { get; set; }

        [JsonProperty("subject")]
        public string Subject { get; set; }

        [JsonProperty("recipients")]
        public string[] Recipients { get; set; }

        [JsonProperty("recipient_status")]
        public string States { get; set; }

        [JsonProperty("type")]
        public string Type { get; set; }
    }

    public class BodyInput
    {
        [JsonProperty("scheduled_date")]
        public string ScheduledDate { get; set; }
    }

    public class GetResponseDetailsResponse
    {
        [JsonProperty("id")]
        public string ResponseId { get; set; }

        [JsonProperty("recipient_id")]
        public string RecipientId { get; set; }

        [JsonProperty("collection_mode")]
        public string CollectionMode { get; set; }

        [JsonProperty("response_status")]
        public string ResponseStatus { get; set; }

        [JsonProperty("custom_value")]
        public string CustomValue { get; set; }

        [JsonProperty("first_name")]
        public string FirstName { get; set; }

        [JsonProperty("last_name")]
        public string LastName { get; set; }

        [JsonProperty("email_address")]
        public string EmailAddress { get; set; }

        [JsonProperty("ip_address")]
        public string IpAddress { get; set; }

        [JsonProperty("collector_id")]
        public string CollectorId { get; set; }

        [JsonProperty("survey_id")]
        public string SurveyId { get; set; }

        [JsonProperty("edit_url")]
        public string EditUrl { get; set; }

        [JsonProperty("analyze_url")]
        public string AnalyzeUrl { get; set; }

        [JsonProperty("total_time")]
        public int TotalTime { get; set; }

        [JsonProperty("date_modified")]
        public string DateModified { get; set; }

        [JsonProperty("date_created")]
        public string DateCreated { get; set; }

        [JsonProperty("href")]
        public string Href { get; set; }
        public string RawResponseData { get; set; }
    }

    public class GetResponseDetailsNoPagesResponse
    {
        [JsonProperty("id")]
        public string ResponseId { get; set; }

        [JsonProperty("recipient_id")]
        public string RecipientId { get; set; }

        [JsonProperty("collection_mode")]
        public string CollectionMode { get; set; }

        [JsonProperty("response_status")]
        public string ResponseStatus { get; set; }

        [JsonProperty("custom_value")]
        public string CustomValue { get; set; }

        [JsonProperty("first_name")]
        public string FirstName { get; set; }

        [JsonProperty("last_name")]
        public string LastName { get; set; }

        [JsonProperty("email_address")]
        public string EmailAddress { get; set; }

        [JsonProperty("ip_address")]
        public string IpAddress { get; set; }

        [JsonProperty("collector_id")]
        public string CollectorId { get; set; }

        [JsonProperty("survey_id")]
        public string SurveyId { get; set; }

        [JsonProperty("edit_url")]
        public string EditUrl { get; set; }

        [JsonProperty("analyze_url")]
        public string AnalyzeUrl { get; set; }

        [JsonProperty("total_time")]
        public int TotalTime { get; set; }

        [JsonProperty("date_modified")]
        public string DateModified { get; set; }

        [JsonProperty("date_created")]
        public string DateCreated { get; set; }

        [JsonProperty("href")]
        public string Href { get; set; }

        [JsonProperty("questions")]
        public GetResponseDetailsNoPagesResponseQuestionsTypeItem[] Questions { get; set; }
    }

    public class GetResponseDetailsNoPagesResponseQuestionsTypeItem
    {
        [JsonProperty("id")]
        public string Id { get; set; }

        [JsonProperty("answers")]
        public GetResponseDetailsNoPagesResponseQuestionsTypeItemAnswersTypeItem[] Answers { get; set; }

        [JsonProperty("family")]
        public string Family { get; set; }

        [JsonProperty("subtype")]
        public string Subtype { get; set; }

        [JsonProperty("heading")]
        public string Heading { get; set; }
    }

    public class GetResponseDetailsNoPagesResponseQuestionsTypeItemAnswersTypeItem
    {
        [JsonProperty("tag_data")]
        public JToken[] TagData { get; set; }

        [JsonProperty("text")]
        public string Text { get; set; }

        [JsonProperty("simple_text")]
        public string SimpleText { get; set; }
    }

    public class NewSurveysItem
    {
        [JsonProperty("href")]
        public string Link { get; set; }

        [JsonProperty("id")]
        public string SurveyId { get; set; }

        [JsonProperty("title")]
        public string Title { get; set; }
    }

    public class NewCollectorsItem
    {
        [JsonProperty("href")]
        public string Link { get; set; }

        [JsonProperty("id")]
        public string CollectorId { get; set; }

        [JsonProperty("name")]
        public string Name { get; set; }
    }

    public class SurveyResponsesItem
    {
        [JsonProperty("total_time")]
        public int TimeSpent { get; set; }

        [JsonProperty("href")]
        public string Link { get; set; }

        [JsonProperty("ip_address")]
        public string IPAddress { get; set; }

        [JsonProperty("id")]
        public string ResponseId { get; set; }

        [JsonProperty("date_modified")]
        public string ModifiedDate { get; set; }

        [JsonProperty("response_status")]
        public string ResponseStatus { get; set; }

        [JsonProperty("custom_value")]
        public string CustomValue { get; set; }

        [JsonProperty("analyze_url")]
        public string AnalyzeUrl { get; set; }

        [JsonProperty("recipient_id")]
        public string RecipientId { get; set; }

        [JsonProperty("collector_id")]
        public string CollectorId { get; set; }

        [JsonProperty("date_created")]
        public string CreatedDate { get; set; }

        [JsonProperty("survey_id")]
        public string SurveyId { get; set; }

        [JsonProperty("collection_mode")]
        public string CollectionMode { get; set; }

        [JsonProperty("first_name")]
        public string FirstName { get; set; }

        [JsonProperty("last_name")]
        public string LastName { get; set; }

        [JsonProperty("email_address")]
        public string EmailAddress { get; set; }

        [JsonProperty("logic_path")]
        public JToken LogicPath { get; set; }

        [JsonProperty("metadata")]
        public SurveyResponsesItemMetadataType Metadata { get; set; }

        [JsonProperty("page_path")]
        public JToken[] PagePath { get; set; }

        [JsonProperty("pages")]
        public SurveyResponsesItemPagesTypeItem[] Pages { get; set; }

        [JsonProperty("edit_url")]
        public string EditUrl { get; set; }
    }

    public class SurveyResponsesItemMetadataType
    {
        [JsonProperty("contact")]
        public JToken Contact { get; set; }
    }

    public class SurveyResponsesItemPagesTypeItem
    {
        [JsonProperty("id")]
        public string PageId { get; set; }

        [JsonProperty("questions")]
        public SurveyResponsesItemPagesTypeItemQuestionsTypeItem[] Questions { get; set; }
    }

    public class SurveyResponsesItemPagesTypeItemQuestionsTypeItem
    {
        [JsonProperty("id")]
        public string QuestionId { get; set; }

        [JsonProperty("answers")]
        public SurveyResponsesItemPagesTypeItemQuestionsTypeItemAnswersTypeItem[] Answers { get; set; }
    }

    public class SurveyResponsesItemPagesTypeItemQuestionsTypeItemAnswersTypeItem
    {
        [JsonProperty("choice_id")]
        public string ChoiceId { get; set; }
    }
}

namespace Microsoft.Azure.Workflows.Sdk
{
    using Microsoft.Azure.Workflows.Sdk.Connectors.Surveymonkeycanada;

    public partial class WorkflowManagedActions
    {
        public SurveymonkeycanadaActions Surveymonkeycanada(string connectionId) => new SurveymonkeycanadaActions(connectionId);
    }

    public partial class WorkflowManagedTriggers
    {
        public SurveymonkeycanadaTriggers Surveymonkeycanada(string connectionId) => new SurveymonkeycanadaTriggers(connectionId);
    }
}