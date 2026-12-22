//------------------------------------------------------------
// Copyright (c) Microsoft Corporation.  All rights reserved.
//------------------------------------------------------------

namespace Microsoft.Azure.Workflows.Sdk.Connectors.Wordsmith
{
    using System.Linq.Expressions;
    using Microsoft.Azure.Workflows.Sdk.Expressions;
    using System.Runtime.Serialization;
    using Newtonsoft.Json;
    using Newtonsoft.Json.Linq;

    public class WordsmithActions([ConnectionName] string connectionId)
    {
        [ConnectorOperation(Type = ConnectorType.ApiManagement, ConnectorName = "wordsmith")]
        public IBodyWorkflowAction<Agent[], ApiConnectionActionConfiguration> ListAgents(Expression<Func<bool>> taskAssignable = null)
        {
            var __workflow_taskAssignable = WorkflowExpression.Compile(taskAssignable, nameof(taskAssignable), required: false);
            return new DeferredBodyAction<Agent[], ApiConnectionActionConfiguration>(() =>
            {
                var apiCallPath = "/agents";
                var apiCallHttpMethod = "get";
                var callPayload = new ApiConnectionActionInput(apiCallPath, apiCallHttpMethod, connectionId);
                if (__workflow_taskAssignable != null)
                    callPayload.Queries["task_assignable"] = ExpressionConverter.Convert(__workflow_taskAssignable);
                return new ApiConnectionAction<Agent[]>(callPayload);
            });
        }

        [ConnectorOperation(Type = ConnectorType.ApiManagement, ConnectorName = "wordsmith")]
        public IBodyWorkflowAction<Question, ApiConnectionActionConfiguration> AskAgent(Expression<Func<string>> agentId, Expression<Func<AskAgentBodyInput>> body, Expression<Func<string>> idempotencyKey = null)
        {
            var __workflow_agentId = WorkflowExpression.Compile(agentId, nameof(agentId), required: true);
            var __workflow_body = WorkflowExpression.Compile(body, nameof(body), required: true);
            var __workflow_idempotencyKey = WorkflowExpression.Compile(idempotencyKey, nameof(idempotencyKey), required: false);
            return new DeferredBodyAction<Question, ApiConnectionActionConfiguration>(() =>
            {
                var apiCallPath = ExpressionConverter.Convert(WorkflowExpression.GeneratedPath("/agents/{0}/questions", __workflow_agentId.WithUrlEncoding(1)));
                var apiCallHttpMethod = "post";
                var callPayload = new ApiConnectionActionInput(apiCallPath, apiCallHttpMethod, connectionId);
                callPayload.Queries["respond_async"] = Convert.ToString("true");
                if (__workflow_idempotencyKey != null)
                    callPayload.Headers["Idempotency-Key"] = ExpressionConverter.Convert(__workflow_idempotencyKey);
                callPayload.Body = ExpressionConverter.ConvertO(__workflow_body);
                return new ApiConnectionAction<Question>(callPayload);
            });
        }

        [ConnectorOperation(Type = ConnectorType.ApiManagement, ConnectorName = "wordsmith")]
        public IBodyWorkflowAction<Question, ApiConnectionActionConfiguration> GetQuestion(Expression<Func<string>> agentId, Expression<Func<string>> questionId)
        {
            var __workflow_agentId = WorkflowExpression.Compile(agentId, nameof(agentId), required: true);
            var __workflow_questionId = WorkflowExpression.Compile(questionId, nameof(questionId), required: true);
            return new DeferredBodyAction<Question, ApiConnectionActionConfiguration>(() =>
            {
                var apiCallPath = ExpressionConverter.Convert(WorkflowExpression.GeneratedPath("/agents/{0}/questions/{1}", __workflow_agentId.WithUrlEncoding(1), __workflow_questionId.WithUrlEncoding(1)));
                var apiCallHttpMethod = "get";
                var callPayload = new ApiConnectionActionInput(apiCallPath, apiCallHttpMethod, connectionId);
                return new ApiConnectionAction<Question>(callPayload);
            });
        }

        [ConnectorOperation(Type = ConnectorType.ApiManagement, ConnectorName = "wordsmith")]
        public IBodyWorkflowAction<File, ApiConnectionActionConfiguration> UploadFile(Expression<Func<UploadFileBodyInput>> body)
        {
            var __workflow_body = WorkflowExpression.Compile(body, nameof(body), required: true);
            return new DeferredBodyAction<File, ApiConnectionActionConfiguration>(() =>
            {
                var apiCallPath = "/files";
                var apiCallHttpMethod = "post";
                var callPayload = new ApiConnectionActionInput(apiCallPath, apiCallHttpMethod, connectionId);
                callPayload.Body = ExpressionConverter.ConvertO(__workflow_body);
                return new ApiConnectionAction<File>(callPayload);
            });
        }

        [ConnectorOperation(Type = ConnectorType.ApiManagement, ConnectorName = "wordsmith")]
        public IBodyWorkflowAction<TaskPage, ApiConnectionActionConfiguration> FindTask(Expression<Func<string>> query = null, Expression<Func<string>> status = null, Expression<Func<string>> assignedTo = null, Expression<Func<int>> limit = null, Expression<Func<string>> cursor = null)
        {
            var __workflow_query = WorkflowExpression.Compile(query, nameof(query), required: false);
            var __workflow_status = WorkflowExpression.Compile(status, nameof(status), required: false);
            var __workflow_assignedTo = WorkflowExpression.Compile(assignedTo, nameof(assignedTo), required: false);
            var __workflow_limit = WorkflowExpression.Compile(limit, nameof(limit), required: false);
            var __workflow_cursor = WorkflowExpression.Compile(cursor, nameof(cursor), required: false);
            return new DeferredBodyAction<TaskPage, ApiConnectionActionConfiguration>(() =>
            {
                var apiCallPath = "/tasks";
                var apiCallHttpMethod = "get";
                var callPayload = new ApiConnectionActionInput(apiCallPath, apiCallHttpMethod, connectionId);
                if (__workflow_query != null)
                    callPayload.Queries["query"] = ExpressionConverter.Convert(__workflow_query);
                if (__workflow_status != null)
                    callPayload.Queries["status"] = ExpressionConverter.Convert(__workflow_status);
                if (__workflow_assignedTo != null)
                    callPayload.Queries["assigned_to"] = ExpressionConverter.Convert(__workflow_assignedTo);
                if (__workflow_limit != null)
                    callPayload.Queries["limit"] = ExpressionConverter.Convert(__workflow_limit);
                if (__workflow_cursor != null)
                    callPayload.Queries["cursor"] = ExpressionConverter.Convert(__workflow_cursor);
                return new ApiConnectionAction<TaskPage>(callPayload);
            });
        }

        [ConnectorOperation(Type = ConnectorType.ApiManagement, ConnectorName = "wordsmith")]
        public IBodyWorkflowAction<TaskObject, ApiConnectionActionConfiguration> CreateTask(Expression<Func<CreateTaskBodyInput>> body)
        {
            var __workflow_body = WorkflowExpression.Compile(body, nameof(body), required: true);
            return new DeferredBodyAction<TaskObject, ApiConnectionActionConfiguration>(() =>
            {
                var apiCallPath = "/tasks";
                var apiCallHttpMethod = "post";
                var callPayload = new ApiConnectionActionInput(apiCallPath, apiCallHttpMethod, connectionId);
                callPayload.Body = ExpressionConverter.ConvertO(__workflow_body);
                return new ApiConnectionAction<TaskObject>(callPayload);
            });
        }

        [ConnectorOperation(Type = ConnectorType.ApiManagement, ConnectorName = "wordsmith")]
        public IBodyWorkflowAction<TaskObject, ApiConnectionActionConfiguration> GetTask(Expression<Func<string>> taskId)
        {
            var __workflow_taskId = WorkflowExpression.Compile(taskId, nameof(taskId), required: true);
            return new DeferredBodyAction<TaskObject, ApiConnectionActionConfiguration>(() =>
            {
                var apiCallPath = ExpressionConverter.Convert(WorkflowExpression.GeneratedPath("/tasks/{0}", __workflow_taskId.WithUrlEncoding(1)));
                var apiCallHttpMethod = "get";
                var callPayload = new ApiConnectionActionInput(apiCallPath, apiCallHttpMethod, connectionId);
                return new ApiConnectionAction<TaskObject>(callPayload);
            });
        }

        [ConnectorOperation(Type = ConnectorType.ApiManagement, ConnectorName = "wordsmith")]
        public IBodyWorkflowAction<TaskObject, ApiConnectionActionConfiguration> UpdateTask(Expression<Func<string>> taskId, Expression<Func<UpdateTaskBodyInput>> body)
        {
            var __workflow_taskId = WorkflowExpression.Compile(taskId, nameof(taskId), required: true);
            var __workflow_body = WorkflowExpression.Compile(body, nameof(body), required: true);
            return new DeferredBodyAction<TaskObject, ApiConnectionActionConfiguration>(() =>
            {
                var apiCallPath = ExpressionConverter.Convert(WorkflowExpression.GeneratedPath("/tasks/{0}", __workflow_taskId.WithUrlEncoding(1)));
                var apiCallHttpMethod = "patch";
                var callPayload = new ApiConnectionActionInput(apiCallPath, apiCallHttpMethod, connectionId);
                callPayload.Body = ExpressionConverter.ConvertO(__workflow_body);
                return new ApiConnectionAction<TaskObject>(callPayload);
            });
        }

        [ConnectorOperation(Type = ConnectorType.ApiManagement, ConnectorName = "wordsmith")]
        public IBodyWorkflowAction<TaskObject, ApiConnectionActionConfiguration> AttachFilesToTask(Expression<Func<string>> taskId, Expression<Func<AddReportRowsBodyInput>> body)
        {
            var __workflow_taskId = WorkflowExpression.Compile(taskId, nameof(taskId), required: true);
            var __workflow_body = WorkflowExpression.Compile(body, nameof(body), required: true);
            return new DeferredBodyAction<TaskObject, ApiConnectionActionConfiguration>(() =>
            {
                var apiCallPath = ExpressionConverter.Convert(WorkflowExpression.GeneratedPath("/tasks/{0}/files", __workflow_taskId.WithUrlEncoding(1)));
                var apiCallHttpMethod = "post";
                var callPayload = new ApiConnectionActionInput(apiCallPath, apiCallHttpMethod, connectionId);
                callPayload.Body = ExpressionConverter.ConvertO(__workflow_body);
                return new ApiConnectionAction<TaskObject>(callPayload);
            });
        }

        [ConnectorOperation(Type = ConnectorType.ApiManagement, ConnectorName = "wordsmith")]
        public IBodyWorkflowAction<TaskComment[], ApiConnectionActionConfiguration> ListTaskComments(Expression<Func<string>> taskId)
        {
            var __workflow_taskId = WorkflowExpression.Compile(taskId, nameof(taskId), required: true);
            return new DeferredBodyAction<TaskComment[], ApiConnectionActionConfiguration>(() =>
            {
                var apiCallPath = ExpressionConverter.Convert(WorkflowExpression.GeneratedPath("/tasks/{0}/comments", __workflow_taskId.WithUrlEncoding(1)));
                var apiCallHttpMethod = "get";
                var callPayload = new ApiConnectionActionInput(apiCallPath, apiCallHttpMethod, connectionId);
                return new ApiConnectionAction<TaskComment[]>(callPayload);
            });
        }

        [ConnectorOperation(Type = ConnectorType.ApiManagement, ConnectorName = "wordsmith")]
        public IBodyWorkflowAction<TaskComment, ApiConnectionActionConfiguration> AddTaskComment(Expression<Func<string>> taskId, Expression<Func<AddTaskCommentBodyInput>> body)
        {
            var __workflow_taskId = WorkflowExpression.Compile(taskId, nameof(taskId), required: true);
            var __workflow_body = WorkflowExpression.Compile(body, nameof(body), required: true);
            return new DeferredBodyAction<TaskComment, ApiConnectionActionConfiguration>(() =>
            {
                var apiCallPath = ExpressionConverter.Convert(WorkflowExpression.GeneratedPath("/tasks/{0}/comments", __workflow_taskId.WithUrlEncoding(1)));
                var apiCallHttpMethod = "post";
                var callPayload = new ApiConnectionActionInput(apiCallPath, apiCallHttpMethod, connectionId);
                callPayload.Body = ExpressionConverter.ConvertO(__workflow_body);
                return new ApiConnectionAction<TaskComment>(callPayload);
            });
        }

        [ConnectorOperation(Type = ConnectorType.ApiManagement, ConnectorName = "wordsmith")]
        public IBodyWorkflowAction<TaskReply, ApiConnectionActionConfiguration> ReplyToTaskRequester(Expression<Func<string>> taskId, Expression<Func<ReplyToTaskRequesterBodyInput>> body)
        {
            var __workflow_taskId = WorkflowExpression.Compile(taskId, nameof(taskId), required: true);
            var __workflow_body = WorkflowExpression.Compile(body, nameof(body), required: true);
            return new DeferredBodyAction<TaskReply, ApiConnectionActionConfiguration>(() =>
            {
                var apiCallPath = ExpressionConverter.Convert(WorkflowExpression.GeneratedPath("/tasks/{0}/thread", __workflow_taskId.WithUrlEncoding(1)));
                var apiCallHttpMethod = "post";
                var callPayload = new ApiConnectionActionInput(apiCallPath, apiCallHttpMethod, connectionId);
                callPayload.Body = ExpressionConverter.ConvertO(__workflow_body);
                return new ApiConnectionAction<TaskReply>(callPayload);
            });
        }

        [ConnectorOperation(Type = ConnectorType.ApiManagement, ConnectorName = "wordsmith")]
        public IBodyWorkflowAction<FileDownload, ApiConnectionActionConfiguration> GetTaskFile(Expression<Func<string>> taskId, Expression<Func<string>> fileId)
        {
            var __workflow_taskId = WorkflowExpression.Compile(taskId, nameof(taskId), required: true);
            var __workflow_fileId = WorkflowExpression.Compile(fileId, nameof(fileId), required: true);
            return new DeferredBodyAction<FileDownload, ApiConnectionActionConfiguration>(() =>
            {
                var apiCallPath = ExpressionConverter.Convert(WorkflowExpression.GeneratedPath("/tasks/{0}/files/{1}/download", __workflow_taskId.WithUrlEncoding(1), __workflow_fileId.WithUrlEncoding(1)));
                var apiCallHttpMethod = "get";
                var callPayload = new ApiConnectionActionInput(apiCallPath, apiCallHttpMethod, connectionId);
                return new ApiConnectionAction<FileDownload>(callPayload);
            });
        }

        [ConnectorOperation(Type = ConnectorType.ApiManagement, ConnectorName = "wordsmith")]
        public IBodyWorkflowAction<File, ApiConnectionActionConfiguration> ImportFileFromUrl(Expression<Func<ImportFileFromUrlBodyInput>> body)
        {
            var __workflow_body = WorkflowExpression.Compile(body, nameof(body), required: true);
            return new DeferredBodyAction<File, ApiConnectionActionConfiguration>(() =>
            {
                var apiCallPath = "/files/import";
                var apiCallHttpMethod = "post";
                var callPayload = new ApiConnectionActionInput(apiCallPath, apiCallHttpMethod, connectionId);
                callPayload.Body = ExpressionConverter.ConvertO(__workflow_body);
                return new ApiConnectionAction<File>(callPayload);
            });
        }

        [ConnectorOperation(Type = ConnectorType.ApiManagement, ConnectorName = "wordsmith")]
        public IBodyWorkflowAction<FileDownload, ApiConnectionActionConfiguration> GetFile(Expression<Func<string>> fileId)
        {
            var __workflow_fileId = WorkflowExpression.Compile(fileId, nameof(fileId), required: true);
            return new DeferredBodyAction<FileDownload, ApiConnectionActionConfiguration>(() =>
            {
                var apiCallPath = ExpressionConverter.Convert(WorkflowExpression.GeneratedPath("/files/{0}/download", __workflow_fileId.WithUrlEncoding(1)));
                var apiCallHttpMethod = "get";
                var callPayload = new ApiConnectionActionInput(apiCallPath, apiCallHttpMethod, connectionId);
                return new ApiConnectionAction<FileDownload>(callPayload);
            });
        }

        [ConnectorOperation(Type = ConnectorType.ApiManagement, ConnectorName = "wordsmith")]
        public IBodyWorkflowAction<FileText, ApiConnectionActionConfiguration> GetFileText(Expression<Func<string>> fileId, Expression<Func<int>> offset = null, Expression<Func<int>> maxChars = null)
        {
            var __workflow_fileId = WorkflowExpression.Compile(fileId, nameof(fileId), required: true);
            var __workflow_offset = WorkflowExpression.Compile(offset, nameof(offset), required: false);
            var __workflow_maxChars = WorkflowExpression.Compile(maxChars, nameof(maxChars), required: false);
            return new DeferredBodyAction<FileText, ApiConnectionActionConfiguration>(() =>
            {
                var apiCallPath = ExpressionConverter.Convert(WorkflowExpression.GeneratedPath("/files/{0}/text", __workflow_fileId.WithUrlEncoding(1)));
                var apiCallHttpMethod = "get";
                var callPayload = new ApiConnectionActionInput(apiCallPath, apiCallHttpMethod, connectionId);
                if (__workflow_offset != null)
                    callPayload.Queries["offset"] = ExpressionConverter.Convert(__workflow_offset);
                if (__workflow_maxChars != null)
                    callPayload.Queries["max_chars"] = ExpressionConverter.Convert(__workflow_maxChars);
                return new ApiConnectionAction<FileText>(callPayload);
            });
        }

        [ConnectorOperation(Type = ConnectorType.ApiManagement, ConnectorName = "wordsmith")]
        public IBodyWorkflowAction<ReviewPage, ApiConnectionActionConfiguration> FindReview(Expression<Func<string>> query = null, Expression<Func<FindReviewStatusInput>> status = null, Expression<Func<TypeInput>> type = null, Expression<Func<string>> fileId = null, Expression<Func<int>> limit = null, Expression<Func<string>> cursor = null)
        {
            var __workflow_query = WorkflowExpression.Compile(query, nameof(query), required: false);
            var __workflow_status = WorkflowExpression.Compile(status, nameof(status), required: false);
            var __workflow_type = WorkflowExpression.Compile(type, nameof(type), required: false);
            var __workflow_fileId = WorkflowExpression.Compile(fileId, nameof(fileId), required: false);
            var __workflow_limit = WorkflowExpression.Compile(limit, nameof(limit), required: false);
            var __workflow_cursor = WorkflowExpression.Compile(cursor, nameof(cursor), required: false);
            return new DeferredBodyAction<ReviewPage, ApiConnectionActionConfiguration>(() =>
            {
                var apiCallPath = "/reviews";
                var apiCallHttpMethod = "get";
                var callPayload = new ApiConnectionActionInput(apiCallPath, apiCallHttpMethod, connectionId);
                if (__workflow_query != null)
                    callPayload.Queries["query"] = ExpressionConverter.Convert(__workflow_query);
                if (__workflow_status != null)
                    callPayload.Queries["status"] = ExpressionConverter.Convert(__workflow_status);
                if (__workflow_type != null)
                    callPayload.Queries["type"] = ExpressionConverter.Convert(__workflow_type);
                if (__workflow_fileId != null)
                    callPayload.Queries["file_id"] = ExpressionConverter.Convert(__workflow_fileId);
                if (__workflow_limit != null)
                    callPayload.Queries["limit"] = ExpressionConverter.Convert(__workflow_limit);
                if (__workflow_cursor != null)
                    callPayload.Queries["cursor"] = ExpressionConverter.Convert(__workflow_cursor);
                return new ApiConnectionAction<ReviewPage>(callPayload);
            });
        }

        [ConnectorOperation(Type = ConnectorType.ApiManagement, ConnectorName = "wordsmith")]
        public IBodyWorkflowAction<ReviewJob, ApiConnectionActionConfiguration> RunReview(Expression<Func<RunReviewBodyInput>> body, Expression<Func<string>> idempotencyKey = null)
        {
            var __workflow_body = WorkflowExpression.Compile(body, nameof(body), required: true);
            var __workflow_idempotencyKey = WorkflowExpression.Compile(idempotencyKey, nameof(idempotencyKey), required: false);
            return new DeferredBodyAction<ReviewJob, ApiConnectionActionConfiguration>(() =>
            {
                var apiCallPath = "/reviews";
                var apiCallHttpMethod = "post";
                var callPayload = new ApiConnectionActionInput(apiCallPath, apiCallHttpMethod, connectionId);
                callPayload.Queries["respond_async"] = Convert.ToString("true");
                if (__workflow_idempotencyKey != null)
                    callPayload.Headers["Idempotency-Key"] = ExpressionConverter.Convert(__workflow_idempotencyKey);
                callPayload.Body = ExpressionConverter.ConvertO(__workflow_body);
                return new ApiConnectionAction<ReviewJob>(callPayload);
            });
        }

        [ConnectorOperation(Type = ConnectorType.ApiManagement, ConnectorName = "wordsmith")]
        public IBodyWorkflowAction<Review, ApiConnectionActionConfiguration> GetReview(Expression<Func<string>> reviewId)
        {
            var __workflow_reviewId = WorkflowExpression.Compile(reviewId, nameof(reviewId), required: true);
            return new DeferredBodyAction<Review, ApiConnectionActionConfiguration>(() =>
            {
                var apiCallPath = ExpressionConverter.Convert(WorkflowExpression.GeneratedPath("/reviews/{0}", __workflow_reviewId.WithUrlEncoding(1)));
                var apiCallHttpMethod = "get";
                var callPayload = new ApiConnectionActionInput(apiCallPath, apiCallHttpMethod, connectionId);
                return new ApiConnectionAction<Review>(callPayload);
            });
        }

        [ConnectorOperation(Type = ConnectorType.ApiManagement, ConnectorName = "wordsmith")]
        public IBodyWorkflowAction<Repository, ApiConnectionActionConfiguration> GetRepository(Expression<Func<string>> repositoryId)
        {
            var __workflow_repositoryId = WorkflowExpression.Compile(repositoryId, nameof(repositoryId), required: true);
            return new DeferredBodyAction<Repository, ApiConnectionActionConfiguration>(() =>
            {
                var apiCallPath = ExpressionConverter.Convert(WorkflowExpression.GeneratedPath("/repositories/{0}", __workflow_repositoryId.WithUrlEncoding(1)));
                var apiCallHttpMethod = "get";
                var callPayload = new ApiConnectionActionInput(apiCallPath, apiCallHttpMethod, connectionId);
                return new ApiConnectionAction<Repository>(callPayload);
            });
        }

        [ConnectorOperation(Type = ConnectorType.ApiManagement, ConnectorName = "wordsmith")]
        public IBodyWorkflowAction<Report, ApiConnectionActionConfiguration> GetReport(Expression<Func<string>> reportId)
        {
            var __workflow_reportId = WorkflowExpression.Compile(reportId, nameof(reportId), required: true);
            return new DeferredBodyAction<Report, ApiConnectionActionConfiguration>(() =>
            {
                var apiCallPath = ExpressionConverter.Convert(WorkflowExpression.GeneratedPath("/reports/{0}", __workflow_reportId.WithUrlEncoding(1)));
                var apiCallHttpMethod = "get";
                var callPayload = new ApiConnectionActionInput(apiCallPath, apiCallHttpMethod, connectionId);
                return new ApiConnectionAction<Report>(callPayload);
            });
        }

        [ConnectorOperation(Type = ConnectorType.ApiManagement, ConnectorName = "wordsmith")]
        public IBodyWorkflowAction<SearchDocumentsResults, ApiConnectionActionConfiguration> SearchDocuments(Expression<Func<SearchDocumentsBodyInput>> body)
        {
            var __workflow_body = WorkflowExpression.Compile(body, nameof(body), required: true);
            return new DeferredBodyAction<SearchDocumentsResults, ApiConnectionActionConfiguration>(() =>
            {
                var apiCallPath = "/search";
                var apiCallHttpMethod = "post";
                var callPayload = new ApiConnectionActionInput(apiCallPath, apiCallHttpMethod, connectionId);
                callPayload.Body = ExpressionConverter.ConvertO(__workflow_body);
                return new ApiConnectionAction<SearchDocumentsResults>(callPayload);
            });
        }

        [ConnectorOperation(Type = ConnectorType.ApiManagement, ConnectorName = "wordsmith")]
        public IBodyWorkflowAction<LegalSearchResults, ApiConnectionActionConfiguration> SearchLegalSources(Expression<Func<SearchLegalSourcesBodyInput>> body)
        {
            var __workflow_body = WorkflowExpression.Compile(body, nameof(body), required: true);
            return new DeferredBodyAction<LegalSearchResults, ApiConnectionActionConfiguration>(() =>
            {
                var apiCallPath = "/research/search";
                var apiCallHttpMethod = "post";
                var callPayload = new ApiConnectionActionInput(apiCallPath, apiCallHttpMethod, connectionId);
                callPayload.Body = ExpressionConverter.ConvertO(__workflow_body);
                return new ApiConnectionAction<LegalSearchResults>(callPayload);
            });
        }

        [ConnectorOperation(Type = ConnectorType.ApiManagement, ConnectorName = "wordsmith")]
        public IBodyWorkflowAction<User[], ApiConnectionActionConfiguration> ListUsers(Expression<Func<bool>> activeOnly = null, Expression<Func<bool>> humanOnly = null)
        {
            var __workflow_activeOnly = WorkflowExpression.Compile(activeOnly, nameof(activeOnly), required: false);
            var __workflow_humanOnly = WorkflowExpression.Compile(humanOnly, nameof(humanOnly), required: false);
            return new DeferredBodyAction<User[], ApiConnectionActionConfiguration>(() =>
            {
                var apiCallPath = "/users";
                var apiCallHttpMethod = "get";
                var callPayload = new ApiConnectionActionInput(apiCallPath, apiCallHttpMethod, connectionId);
                if (__workflow_activeOnly != null)
                    callPayload.Queries["active_only"] = ExpressionConverter.Convert(__workflow_activeOnly);
                if (__workflow_humanOnly != null)
                    callPayload.Queries["human_only"] = ExpressionConverter.Convert(__workflow_humanOnly);
                return new ApiConnectionAction<User[]>(callPayload);
            });
        }

        [ConnectorOperation(Type = ConnectorType.ApiManagement, ConnectorName = "wordsmith")]
        public IBodyWorkflowAction<File, ApiConnectionActionConfiguration> CreateDocument(Expression<Func<CreateDocumentBodyInput>> body)
        {
            var __workflow_body = WorkflowExpression.Compile(body, nameof(body), required: true);
            return new DeferredBodyAction<File, ApiConnectionActionConfiguration>(() =>
            {
                var apiCallPath = "/documents";
                var apiCallHttpMethod = "post";
                var callPayload = new ApiConnectionActionInput(apiCallPath, apiCallHttpMethod, connectionId);
                callPayload.Body = ExpressionConverter.ConvertO(__workflow_body);
                return new ApiConnectionAction<File>(callPayload);
            });
        }

        [ConnectorOperation(Type = ConnectorType.ApiManagement, ConnectorName = "wordsmith")]
        public IBodyWorkflowAction<FindingPage, ApiConnectionActionConfiguration> ListReviewFindings(Expression<Func<string>> reviewId, Expression<Func<ListReviewFindingsStatusInput>> status = null, Expression<Func<SeverityInput>> severity = null, Expression<Func<string>> cursor = null, Expression<Func<int>> limit = null)
        {
            var __workflow_reviewId = WorkflowExpression.Compile(reviewId, nameof(reviewId), required: true);
            var __workflow_status = WorkflowExpression.Compile(status, nameof(status), required: false);
            var __workflow_severity = WorkflowExpression.Compile(severity, nameof(severity), required: false);
            var __workflow_cursor = WorkflowExpression.Compile(cursor, nameof(cursor), required: false);
            var __workflow_limit = WorkflowExpression.Compile(limit, nameof(limit), required: false);
            return new DeferredBodyAction<FindingPage, ApiConnectionActionConfiguration>(() =>
            {
                var apiCallPath = ExpressionConverter.Convert(WorkflowExpression.GeneratedPath("/reviews/{0}/findings", __workflow_reviewId.WithUrlEncoding(1)));
                var apiCallHttpMethod = "get";
                var callPayload = new ApiConnectionActionInput(apiCallPath, apiCallHttpMethod, connectionId);
                if (__workflow_status != null)
                    callPayload.Queries["status"] = ExpressionConverter.Convert(__workflow_status);
                if (__workflow_severity != null)
                    callPayload.Queries["severity"] = ExpressionConverter.Convert(__workflow_severity);
                if (__workflow_cursor != null)
                    callPayload.Queries["cursor"] = ExpressionConverter.Convert(__workflow_cursor);
                if (__workflow_limit != null)
                    callPayload.Queries["limit"] = ExpressionConverter.Convert(__workflow_limit);
                return new ApiConnectionAction<FindingPage>(callPayload);
            });
        }

        [ConnectorOperation(Type = ConnectorType.ApiManagement, ConnectorName = "wordsmith")]
        public IBodyWorkflowAction<ReportPage, ApiConnectionActionConfiguration> FindReport(Expression<Func<string>> query = null, Expression<Func<string>> repositoryId = null, Expression<Func<string>> cursor = null, Expression<Func<int>> limit = null)
        {
            var __workflow_query = WorkflowExpression.Compile(query, nameof(query), required: false);
            var __workflow_repositoryId = WorkflowExpression.Compile(repositoryId, nameof(repositoryId), required: false);
            var __workflow_cursor = WorkflowExpression.Compile(cursor, nameof(cursor), required: false);
            var __workflow_limit = WorkflowExpression.Compile(limit, nameof(limit), required: false);
            return new DeferredBodyAction<ReportPage, ApiConnectionActionConfiguration>(() =>
            {
                var apiCallPath = "/reports";
                var apiCallHttpMethod = "get";
                var callPayload = new ApiConnectionActionInput(apiCallPath, apiCallHttpMethod, connectionId);
                if (__workflow_query != null)
                    callPayload.Queries["query"] = ExpressionConverter.Convert(__workflow_query);
                if (__workflow_repositoryId != null)
                    callPayload.Queries["repository_id"] = ExpressionConverter.Convert(__workflow_repositoryId);
                if (__workflow_cursor != null)
                    callPayload.Queries["cursor"] = ExpressionConverter.Convert(__workflow_cursor);
                if (__workflow_limit != null)
                    callPayload.Queries["limit"] = ExpressionConverter.Convert(__workflow_limit);
                return new ApiConnectionAction<ReportPage>(callPayload);
            });
        }

        [ConnectorOperation(Type = ConnectorType.ApiManagement, ConnectorName = "wordsmith")]
        public IBodyWorkflowAction<CreatedReport, ApiConnectionActionConfiguration> CreateReport(Expression<Func<CreateReportBodyInput>> body)
        {
            var __workflow_body = WorkflowExpression.Compile(body, nameof(body), required: true);
            return new DeferredBodyAction<CreatedReport, ApiConnectionActionConfiguration>(() =>
            {
                var apiCallPath = "/reports";
                var apiCallHttpMethod = "post";
                var callPayload = new ApiConnectionActionInput(apiCallPath, apiCallHttpMethod, connectionId);
                callPayload.Body = ExpressionConverter.ConvertO(__workflow_body);
                return new ApiConnectionAction<CreatedReport>(callPayload);
            });
        }

        [ConnectorOperation(Type = ConnectorType.ApiManagement, ConnectorName = "wordsmith")]
        public IBodyWorkflowAction<ReportRowPage, ApiConnectionActionConfiguration> ListReportRows(Expression<Func<string>> reportId, Expression<Func<string>> cursor = null, Expression<Func<int>> limit = null)
        {
            var __workflow_reportId = WorkflowExpression.Compile(reportId, nameof(reportId), required: true);
            var __workflow_cursor = WorkflowExpression.Compile(cursor, nameof(cursor), required: false);
            var __workflow_limit = WorkflowExpression.Compile(limit, nameof(limit), required: false);
            return new DeferredBodyAction<ReportRowPage, ApiConnectionActionConfiguration>(() =>
            {
                var apiCallPath = ExpressionConverter.Convert(WorkflowExpression.GeneratedPath("/reports/{0}/rows", __workflow_reportId.WithUrlEncoding(1)));
                var apiCallHttpMethod = "get";
                var callPayload = new ApiConnectionActionInput(apiCallPath, apiCallHttpMethod, connectionId);
                if (__workflow_cursor != null)
                    callPayload.Queries["cursor"] = ExpressionConverter.Convert(__workflow_cursor);
                if (__workflow_limit != null)
                    callPayload.Queries["limit"] = ExpressionConverter.Convert(__workflow_limit);
                return new ApiConnectionAction<ReportRowPage>(callPayload);
            });
        }

        [ConnectorOperation(Type = ConnectorType.ApiManagement, ConnectorName = "wordsmith")]
        public IBodyWorkflowAction<AddedReportRows, ApiConnectionActionConfiguration> AddReportRows(Expression<Func<string>> reportId, Expression<Func<AddReportRowsBodyInput>> body)
        {
            var __workflow_reportId = WorkflowExpression.Compile(reportId, nameof(reportId), required: true);
            var __workflow_body = WorkflowExpression.Compile(body, nameof(body), required: true);
            return new DeferredBodyAction<AddedReportRows, ApiConnectionActionConfiguration>(() =>
            {
                var apiCallPath = ExpressionConverter.Convert(WorkflowExpression.GeneratedPath("/reports/{0}/rows", __workflow_reportId.WithUrlEncoding(1)));
                var apiCallHttpMethod = "post";
                var callPayload = new ApiConnectionActionInput(apiCallPath, apiCallHttpMethod, connectionId);
                callPayload.Body = ExpressionConverter.ConvertO(__workflow_body);
                return new ApiConnectionAction<AddedReportRows>(callPayload);
            });
        }

        [ConnectorOperation(Type = ConnectorType.ApiManagement, ConnectorName = "wordsmith")]
        public IBodyWorkflowAction<ReportCellPage, ApiConnectionActionConfiguration> GetReportCells(Expression<Func<string>> reportId, Expression<Func<string>> rowId = null, Expression<Func<string>> columnId = null, Expression<Func<GetReportCellsStatusInput>> status = null, Expression<Func<string>> cursor = null, Expression<Func<int>> limit = null)
        {
            var __workflow_reportId = WorkflowExpression.Compile(reportId, nameof(reportId), required: true);
            var __workflow_rowId = WorkflowExpression.Compile(rowId, nameof(rowId), required: false);
            var __workflow_columnId = WorkflowExpression.Compile(columnId, nameof(columnId), required: false);
            var __workflow_status = WorkflowExpression.Compile(status, nameof(status), required: false);
            var __workflow_cursor = WorkflowExpression.Compile(cursor, nameof(cursor), required: false);
            var __workflow_limit = WorkflowExpression.Compile(limit, nameof(limit), required: false);
            return new DeferredBodyAction<ReportCellPage, ApiConnectionActionConfiguration>(() =>
            {
                var apiCallPath = ExpressionConverter.Convert(WorkflowExpression.GeneratedPath("/reports/{0}/cells", __workflow_reportId.WithUrlEncoding(1)));
                var apiCallHttpMethod = "get";
                var callPayload = new ApiConnectionActionInput(apiCallPath, apiCallHttpMethod, connectionId);
                if (__workflow_rowId != null)
                    callPayload.Queries["row_id"] = ExpressionConverter.Convert(__workflow_rowId);
                if (__workflow_columnId != null)
                    callPayload.Queries["column_id"] = ExpressionConverter.Convert(__workflow_columnId);
                if (__workflow_status != null)
                    callPayload.Queries["status"] = ExpressionConverter.Convert(__workflow_status);
                if (__workflow_cursor != null)
                    callPayload.Queries["cursor"] = ExpressionConverter.Convert(__workflow_cursor);
                if (__workflow_limit != null)
                    callPayload.Queries["limit"] = ExpressionConverter.Convert(__workflow_limit);
                return new ApiConnectionAction<ReportCellPage>(callPayload);
            });
        }

        [ConnectorOperation(Type = ConnectorType.ApiManagement, ConnectorName = "wordsmith")]
        public IBodyWorkflowAction<RepositoryPage, ApiConnectionActionConfiguration> FindRepository(Expression<Func<string>> query = null, Expression<Func<string>> cursor = null, Expression<Func<int>> limit = null)
        {
            var __workflow_query = WorkflowExpression.Compile(query, nameof(query), required: false);
            var __workflow_cursor = WorkflowExpression.Compile(cursor, nameof(cursor), required: false);
            var __workflow_limit = WorkflowExpression.Compile(limit, nameof(limit), required: false);
            return new DeferredBodyAction<RepositoryPage, ApiConnectionActionConfiguration>(() =>
            {
                var apiCallPath = "/repositories";
                var apiCallHttpMethod = "get";
                var callPayload = new ApiConnectionActionInput(apiCallPath, apiCallHttpMethod, connectionId);
                if (__workflow_query != null)
                    callPayload.Queries["query"] = ExpressionConverter.Convert(__workflow_query);
                if (__workflow_cursor != null)
                    callPayload.Queries["cursor"] = ExpressionConverter.Convert(__workflow_cursor);
                if (__workflow_limit != null)
                    callPayload.Queries["limit"] = ExpressionConverter.Convert(__workflow_limit);
                return new ApiConnectionAction<RepositoryPage>(callPayload);
            });
        }

        [ConnectorOperation(Type = ConnectorType.ApiManagement, ConnectorName = "wordsmith")]
        public IBodyWorkflowAction<Repository, ApiConnectionActionConfiguration> CreateRepository(Expression<Func<CreateRepositoryBodyInput>> body)
        {
            var __workflow_body = WorkflowExpression.Compile(body, nameof(body), required: true);
            return new DeferredBodyAction<Repository, ApiConnectionActionConfiguration>(() =>
            {
                var apiCallPath = "/repositories";
                var apiCallHttpMethod = "post";
                var callPayload = new ApiConnectionActionInput(apiCallPath, apiCallHttpMethod, connectionId);
                callPayload.Body = ExpressionConverter.ConvertO(__workflow_body);
                return new ApiConnectionAction<Repository>(callPayload);
            });
        }

        [ConnectorOperation(Type = ConnectorType.ApiManagement, ConnectorName = "wordsmith")]
        public IBodyWorkflowAction<LegalSourceDocument, ApiConnectionActionConfiguration> GetLegalSourceDocument(Expression<Func<SourceInput>> source, Expression<Func<string>> documentId, Expression<Func<int>> offset = null, Expression<Func<int>> maxChars = null)
        {
            var __workflow_source = WorkflowExpression.Compile(source, nameof(source), required: true);
            var __workflow_documentId = WorkflowExpression.Compile(documentId, nameof(documentId), required: true);
            var __workflow_offset = WorkflowExpression.Compile(offset, nameof(offset), required: false);
            var __workflow_maxChars = WorkflowExpression.Compile(maxChars, nameof(maxChars), required: false);
            return new DeferredBodyAction<LegalSourceDocument, ApiConnectionActionConfiguration>(() =>
            {
                var apiCallPath = ExpressionConverter.Convert(WorkflowExpression.GeneratedPath("/research/documents/{0}", __workflow_source.WithUrlEncoding(1)));
                var apiCallHttpMethod = "get";
                var callPayload = new ApiConnectionActionInput(apiCallPath, apiCallHttpMethod, connectionId);
                callPayload.Queries["document_id"] = ExpressionConverter.Convert(__workflow_documentId);
                if (__workflow_offset != null)
                    callPayload.Queries["offset"] = ExpressionConverter.Convert(__workflow_offset);
                if (__workflow_maxChars != null)
                    callPayload.Queries["max_chars"] = ExpressionConverter.Convert(__workflow_maxChars);
                return new ApiConnectionAction<LegalSourceDocument>(callPayload);
            });
        }

        [ConnectorOperation(Type = ConnectorType.ApiManagement, ConnectorName = "wordsmith")]
        public IBodyWorkflowAction<ConversationPage, ApiConnectionActionConfiguration> FindConversation(Expression<Func<string>> query = null, Expression<Func<string>> agentId = null, Expression<Func<string>> cursor = null, Expression<Func<int>> limit = null)
        {
            var __workflow_query = WorkflowExpression.Compile(query, nameof(query), required: false);
            var __workflow_agentId = WorkflowExpression.Compile(agentId, nameof(agentId), required: false);
            var __workflow_cursor = WorkflowExpression.Compile(cursor, nameof(cursor), required: false);
            var __workflow_limit = WorkflowExpression.Compile(limit, nameof(limit), required: false);
            return new DeferredBodyAction<ConversationPage, ApiConnectionActionConfiguration>(() =>
            {
                var apiCallPath = "/sessions";
                var apiCallHttpMethod = "get";
                var callPayload = new ApiConnectionActionInput(apiCallPath, apiCallHttpMethod, connectionId);
                if (__workflow_query != null)
                    callPayload.Queries["query"] = ExpressionConverter.Convert(__workflow_query);
                if (__workflow_agentId != null)
                    callPayload.Queries["agent_id"] = ExpressionConverter.Convert(__workflow_agentId);
                if (__workflow_cursor != null)
                    callPayload.Queries["cursor"] = ExpressionConverter.Convert(__workflow_cursor);
                if (__workflow_limit != null)
                    callPayload.Queries["limit"] = ExpressionConverter.Convert(__workflow_limit);
                return new ApiConnectionAction<ConversationPage>(callPayload);
            });
        }

        [ConnectorOperation(Type = ConnectorType.ApiManagement, ConnectorName = "wordsmith")]
        public IBodyWorkflowAction<MessagePage, ApiConnectionActionConfiguration> GetConversationMessages(Expression<Func<string>> sessionId, Expression<Func<string>> cursor = null, Expression<Func<int>> limit = null)
        {
            var __workflow_sessionId = WorkflowExpression.Compile(sessionId, nameof(sessionId), required: true);
            var __workflow_cursor = WorkflowExpression.Compile(cursor, nameof(cursor), required: false);
            var __workflow_limit = WorkflowExpression.Compile(limit, nameof(limit), required: false);
            return new DeferredBodyAction<MessagePage, ApiConnectionActionConfiguration>(() =>
            {
                var apiCallPath = ExpressionConverter.Convert(WorkflowExpression.GeneratedPath("/sessions/{0}/messages", __workflow_sessionId.WithUrlEncoding(1)));
                var apiCallHttpMethod = "get";
                var callPayload = new ApiConnectionActionInput(apiCallPath, apiCallHttpMethod, connectionId);
                if (__workflow_cursor != null)
                    callPayload.Queries["cursor"] = ExpressionConverter.Convert(__workflow_cursor);
                if (__workflow_limit != null)
                    callPayload.Queries["limit"] = ExpressionConverter.Convert(__workflow_limit);
                return new ApiConnectionAction<MessagePage>(callPayload);
            });
        }

        [ConnectorOperation(Type = ConnectorType.ApiManagement, ConnectorName = "wordsmith")]
        public IBodyWorkflowAction<FileJob, ApiConnectionActionConfiguration> GenerateReviewRedline(Expression<Func<string>> reviewId, Expression<Func<GenerateReviewRedlineBodyInput>> body, Expression<Func<string>> idempotencyKey = null)
        {
            var __workflow_reviewId = WorkflowExpression.Compile(reviewId, nameof(reviewId), required: true);
            var __workflow_body = WorkflowExpression.Compile(body, nameof(body), required: true);
            var __workflow_idempotencyKey = WorkflowExpression.Compile(idempotencyKey, nameof(idempotencyKey), required: false);
            return new DeferredBodyAction<FileJob, ApiConnectionActionConfiguration>(() =>
            {
                var apiCallPath = ExpressionConverter.Convert(WorkflowExpression.GeneratedPath("/reviews/{0}/redline", __workflow_reviewId.WithUrlEncoding(1)));
                var apiCallHttpMethod = "post";
                var callPayload = new ApiConnectionActionInput(apiCallPath, apiCallHttpMethod, connectionId);
                callPayload.Queries["respond_async"] = Convert.ToString("true");
                if (__workflow_idempotencyKey != null)
                    callPayload.Headers["Idempotency-Key"] = ExpressionConverter.Convert(__workflow_idempotencyKey);
                callPayload.Body = ExpressionConverter.ConvertO(__workflow_body);
                return new ApiConnectionAction<FileJob>(callPayload);
            });
        }

        [ConnectorOperation(Type = ConnectorType.ApiManagement, ConnectorName = "wordsmith")]
        public IBodyWorkflowAction<DraftJob, ApiConnectionActionConfiguration> DraftDocument(Expression<Func<DraftDocumentBodyInput>> body, Expression<Func<string>> idempotencyKey = null)
        {
            var __workflow_body = WorkflowExpression.Compile(body, nameof(body), required: true);
            var __workflow_idempotencyKey = WorkflowExpression.Compile(idempotencyKey, nameof(idempotencyKey), required: false);
            return new DeferredBodyAction<DraftJob, ApiConnectionActionConfiguration>(() =>
            {
                var apiCallPath = "/drafts";
                var apiCallHttpMethod = "post";
                var callPayload = new ApiConnectionActionInput(apiCallPath, apiCallHttpMethod, connectionId);
                callPayload.Queries["respond_async"] = Convert.ToString("true");
                if (__workflow_idempotencyKey != null)
                    callPayload.Headers["Idempotency-Key"] = ExpressionConverter.Convert(__workflow_idempotencyKey);
                callPayload.Body = ExpressionConverter.ConvertO(__workflow_body);
                return new ApiConnectionAction<DraftJob>(callPayload);
            });
        }

        [ConnectorOperation(Type = ConnectorType.ApiManagement, ConnectorName = "wordsmith")]
        public IBodyWorkflowAction<DocumentJob, ApiConnectionActionConfiguration> RedlineDocument(Expression<Func<string>> fileId, Expression<Func<RedlineDocumentBodyInput>> body, Expression<Func<string>> idempotencyKey = null)
        {
            var __workflow_fileId = WorkflowExpression.Compile(fileId, nameof(fileId), required: true);
            var __workflow_body = WorkflowExpression.Compile(body, nameof(body), required: true);
            var __workflow_idempotencyKey = WorkflowExpression.Compile(idempotencyKey, nameof(idempotencyKey), required: false);
            return new DeferredBodyAction<DocumentJob, ApiConnectionActionConfiguration>(() =>
            {
                var apiCallPath = ExpressionConverter.Convert(WorkflowExpression.GeneratedPath("/files/{0}/redline", __workflow_fileId.WithUrlEncoding(1)));
                var apiCallHttpMethod = "post";
                var callPayload = new ApiConnectionActionInput(apiCallPath, apiCallHttpMethod, connectionId);
                callPayload.Queries["respond_async"] = Convert.ToString("true");
                if (__workflow_idempotencyKey != null)
                    callPayload.Headers["Idempotency-Key"] = ExpressionConverter.Convert(__workflow_idempotencyKey);
                callPayload.Body = ExpressionConverter.ConvertO(__workflow_body);
                return new ApiConnectionAction<DocumentJob>(callPayload);
            });
        }

        [ConnectorOperation(Type = ConnectorType.ApiManagement, ConnectorName = "wordsmith")]
        public IBodyWorkflowAction<DocumentJob, ApiConnectionActionConfiguration> CompareDocuments(Expression<Func<CompareDocumentsBodyInput>> body, Expression<Func<string>> idempotencyKey = null)
        {
            var __workflow_body = WorkflowExpression.Compile(body, nameof(body), required: true);
            var __workflow_idempotencyKey = WorkflowExpression.Compile(idempotencyKey, nameof(idempotencyKey), required: false);
            return new DeferredBodyAction<DocumentJob, ApiConnectionActionConfiguration>(() =>
            {
                var apiCallPath = "/files/compare";
                var apiCallHttpMethod = "post";
                var callPayload = new ApiConnectionActionInput(apiCallPath, apiCallHttpMethod, connectionId);
                callPayload.Queries["respond_async"] = Convert.ToString("true");
                if (__workflow_idempotencyKey != null)
                    callPayload.Headers["Idempotency-Key"] = ExpressionConverter.Convert(__workflow_idempotencyKey);
                callPayload.Body = ExpressionConverter.ConvertO(__workflow_body);
                return new ApiConnectionAction<DocumentJob>(callPayload);
            });
        }

        [ConnectorOperation(Type = ConnectorType.ApiManagement, ConnectorName = "wordsmith")]
        public IBodyWorkflowAction<DocumentJob, ApiConnectionActionConfiguration> ConvertDocument(Expression<Func<string>> fileId, Expression<Func<ConvertDocumentBodyInput>> body, Expression<Func<string>> idempotencyKey = null)
        {
            var __workflow_fileId = WorkflowExpression.Compile(fileId, nameof(fileId), required: true);
            var __workflow_body = WorkflowExpression.Compile(body, nameof(body), required: true);
            var __workflow_idempotencyKey = WorkflowExpression.Compile(idempotencyKey, nameof(idempotencyKey), required: false);
            return new DeferredBodyAction<DocumentJob, ApiConnectionActionConfiguration>(() =>
            {
                var apiCallPath = ExpressionConverter.Convert(WorkflowExpression.GeneratedPath("/files/{0}/convert", __workflow_fileId.WithUrlEncoding(1)));
                var apiCallHttpMethod = "post";
                var callPayload = new ApiConnectionActionInput(apiCallPath, apiCallHttpMethod, connectionId);
                callPayload.Queries["respond_async"] = Convert.ToString("true");
                if (__workflow_idempotencyKey != null)
                    callPayload.Headers["Idempotency-Key"] = ExpressionConverter.Convert(__workflow_idempotencyKey);
                callPayload.Body = ExpressionConverter.ConvertO(__workflow_body);
                return new ApiConnectionAction<DocumentJob>(callPayload);
            });
        }

        [ConnectorOperation(Type = ConnectorType.ApiManagement, ConnectorName = "wordsmith")]
        public IBodyWorkflowAction<DocumentJob, ApiConnectionActionConfiguration> TranslateDocument(Expression<Func<string>> fileId, Expression<Func<TranslateDocumentBodyInput>> body, Expression<Func<string>> idempotencyKey = null)
        {
            var __workflow_fileId = WorkflowExpression.Compile(fileId, nameof(fileId), required: true);
            var __workflow_body = WorkflowExpression.Compile(body, nameof(body), required: true);
            var __workflow_idempotencyKey = WorkflowExpression.Compile(idempotencyKey, nameof(idempotencyKey), required: false);
            return new DeferredBodyAction<DocumentJob, ApiConnectionActionConfiguration>(() =>
            {
                var apiCallPath = ExpressionConverter.Convert(WorkflowExpression.GeneratedPath("/files/{0}/translate", __workflow_fileId.WithUrlEncoding(1)));
                var apiCallHttpMethod = "post";
                var callPayload = new ApiConnectionActionInput(apiCallPath, apiCallHttpMethod, connectionId);
                callPayload.Queries["respond_async"] = Convert.ToString("true");
                if (__workflow_idempotencyKey != null)
                    callPayload.Headers["Idempotency-Key"] = ExpressionConverter.Convert(__workflow_idempotencyKey);
                callPayload.Body = ExpressionConverter.ConvertO(__workflow_body);
                return new ApiConnectionAction<DocumentJob>(callPayload);
            });
        }

        [ConnectorOperation(Type = ConnectorType.ApiManagement, ConnectorName = "wordsmith")]
        public IBodyWorkflowAction<DocumentJob, ApiConnectionActionConfiguration> RedactDocument(Expression<Func<string>> fileId, Expression<Func<RedactDocumentBodyInput>> body, Expression<Func<string>> idempotencyKey = null)
        {
            var __workflow_fileId = WorkflowExpression.Compile(fileId, nameof(fileId), required: true);
            var __workflow_body = WorkflowExpression.Compile(body, nameof(body), required: true);
            var __workflow_idempotencyKey = WorkflowExpression.Compile(idempotencyKey, nameof(idempotencyKey), required: false);
            return new DeferredBodyAction<DocumentJob, ApiConnectionActionConfiguration>(() =>
            {
                var apiCallPath = ExpressionConverter.Convert(WorkflowExpression.GeneratedPath("/files/{0}/redact", __workflow_fileId.WithUrlEncoding(1)));
                var apiCallHttpMethod = "post";
                var callPayload = new ApiConnectionActionInput(apiCallPath, apiCallHttpMethod, connectionId);
                callPayload.Queries["respond_async"] = Convert.ToString("true");
                if (__workflow_idempotencyKey != null)
                    callPayload.Headers["Idempotency-Key"] = ExpressionConverter.Convert(__workflow_idempotencyKey);
                callPayload.Body = ExpressionConverter.ConvertO(__workflow_body);
                return new ApiConnectionAction<DocumentJob>(callPayload);
            });
        }

        [ConnectorOperation(Type = ConnectorType.ApiManagement, ConnectorName = "wordsmith")]
        public IBodyWorkflowAction<DocumentJob, ApiConnectionActionConfiguration> AcceptAllChanges(Expression<Func<string>> fileId, Expression<Func<AcceptAllChangesBodyInput>> body, Expression<Func<string>> idempotencyKey = null)
        {
            var __workflow_fileId = WorkflowExpression.Compile(fileId, nameof(fileId), required: true);
            var __workflow_body = WorkflowExpression.Compile(body, nameof(body), required: true);
            var __workflow_idempotencyKey = WorkflowExpression.Compile(idempotencyKey, nameof(idempotencyKey), required: false);
            return new DeferredBodyAction<DocumentJob, ApiConnectionActionConfiguration>(() =>
            {
                var apiCallPath = ExpressionConverter.Convert(WorkflowExpression.GeneratedPath("/files/{0}/accept-changes", __workflow_fileId.WithUrlEncoding(1)));
                var apiCallHttpMethod = "post";
                var callPayload = new ApiConnectionActionInput(apiCallPath, apiCallHttpMethod, connectionId);
                callPayload.Queries["respond_async"] = Convert.ToString("true");
                if (__workflow_idempotencyKey != null)
                    callPayload.Headers["Idempotency-Key"] = ExpressionConverter.Convert(__workflow_idempotencyKey);
                callPayload.Body = ExpressionConverter.ConvertO(__workflow_body);
                return new ApiConnectionAction<DocumentJob>(callPayload);
            });
        }

        [ConnectorOperation(Type = ConnectorType.ApiManagement, ConnectorName = "wordsmith")]
        public IBodyWorkflowAction<DocumentJob, ApiConnectionActionConfiguration> MergePdfs(Expression<Func<MergePdfsBodyInput>> body, Expression<Func<string>> idempotencyKey = null)
        {
            var __workflow_body = WorkflowExpression.Compile(body, nameof(body), required: true);
            var __workflow_idempotencyKey = WorkflowExpression.Compile(idempotencyKey, nameof(idempotencyKey), required: false);
            return new DeferredBodyAction<DocumentJob, ApiConnectionActionConfiguration>(() =>
            {
                var apiCallPath = "/files/merge";
                var apiCallHttpMethod = "post";
                var callPayload = new ApiConnectionActionInput(apiCallPath, apiCallHttpMethod, connectionId);
                callPayload.Queries["respond_async"] = Convert.ToString("true");
                if (__workflow_idempotencyKey != null)
                    callPayload.Headers["Idempotency-Key"] = ExpressionConverter.Convert(__workflow_idempotencyKey);
                callPayload.Body = ExpressionConverter.ConvertO(__workflow_body);
                return new ApiConnectionAction<DocumentJob>(callPayload);
            });
        }

        [ConnectorOperation(Type = ConnectorType.ApiManagement, ConnectorName = "wordsmith")]
        public IBodyWorkflowAction<ReportRunJob, ApiConnectionActionConfiguration> RunReport(Expression<Func<string>> reportId, Expression<Func<RunReportBodyInput>> body, Expression<Func<string>> idempotencyKey = null)
        {
            var __workflow_reportId = WorkflowExpression.Compile(reportId, nameof(reportId), required: true);
            var __workflow_body = WorkflowExpression.Compile(body, nameof(body), required: true);
            var __workflow_idempotencyKey = WorkflowExpression.Compile(idempotencyKey, nameof(idempotencyKey), required: false);
            return new DeferredBodyAction<ReportRunJob, ApiConnectionActionConfiguration>(() =>
            {
                var apiCallPath = ExpressionConverter.Convert(WorkflowExpression.GeneratedPath("/reports/{0}/runs", __workflow_reportId.WithUrlEncoding(1)));
                var apiCallHttpMethod = "post";
                var callPayload = new ApiConnectionActionInput(apiCallPath, apiCallHttpMethod, connectionId);
                callPayload.Queries["respond_async"] = Convert.ToString("true");
                if (__workflow_idempotencyKey != null)
                    callPayload.Headers["Idempotency-Key"] = ExpressionConverter.Convert(__workflow_idempotencyKey);
                callPayload.Body = ExpressionConverter.ConvertO(__workflow_body);
                return new ApiConnectionAction<ReportRunJob>(callPayload);
            });
        }

        [ConnectorOperation(Type = ConnectorType.ApiManagement, ConnectorName = "wordsmith")]
        public IBodyWorkflowAction<FileJob, ApiConnectionActionConfiguration> ExportReport(Expression<Func<string>> reportId, Expression<Func<ExportReportBodyInput>> body, Expression<Func<string>> idempotencyKey = null)
        {
            var __workflow_reportId = WorkflowExpression.Compile(reportId, nameof(reportId), required: true);
            var __workflow_body = WorkflowExpression.Compile(body, nameof(body), required: true);
            var __workflow_idempotencyKey = WorkflowExpression.Compile(idempotencyKey, nameof(idempotencyKey), required: false);
            return new DeferredBodyAction<FileJob, ApiConnectionActionConfiguration>(() =>
            {
                var apiCallPath = ExpressionConverter.Convert(WorkflowExpression.GeneratedPath("/reports/{0}/exports", __workflow_reportId.WithUrlEncoding(1)));
                var apiCallHttpMethod = "post";
                var callPayload = new ApiConnectionActionInput(apiCallPath, apiCallHttpMethod, connectionId);
                callPayload.Queries["respond_async"] = Convert.ToString("true");
                if (__workflow_idempotencyKey != null)
                    callPayload.Headers["Idempotency-Key"] = ExpressionConverter.Convert(__workflow_idempotencyKey);
                callPayload.Body = ExpressionConverter.ConvertO(__workflow_body);
                return new ApiConnectionAction<FileJob>(callPayload);
            });
        }

        [ConnectorOperation(Type = ConnectorType.ApiManagement, ConnectorName = "wordsmith")]
        public IBodyWorkflowAction<IndexingJob, ApiConnectionActionConfiguration> AddDocumentsToRepository(Expression<Func<string>> repositoryId, Expression<Func<AddDocumentsToRepositoryBodyInput>> body, Expression<Func<string>> idempotencyKey = null)
        {
            var __workflow_repositoryId = WorkflowExpression.Compile(repositoryId, nameof(repositoryId), required: true);
            var __workflow_body = WorkflowExpression.Compile(body, nameof(body), required: true);
            var __workflow_idempotencyKey = WorkflowExpression.Compile(idempotencyKey, nameof(idempotencyKey), required: false);
            return new DeferredBodyAction<IndexingJob, ApiConnectionActionConfiguration>(() =>
            {
                var apiCallPath = ExpressionConverter.Convert(WorkflowExpression.GeneratedPath("/repositories/{0}/documents", __workflow_repositoryId.WithUrlEncoding(1)));
                var apiCallHttpMethod = "post";
                var callPayload = new ApiConnectionActionInput(apiCallPath, apiCallHttpMethod, connectionId);
                callPayload.Queries["respond_async"] = Convert.ToString("true");
                if (__workflow_idempotencyKey != null)
                    callPayload.Headers["Idempotency-Key"] = ExpressionConverter.Convert(__workflow_idempotencyKey);
                callPayload.Body = ExpressionConverter.ConvertO(__workflow_body);
                return new ApiConnectionAction<IndexingJob>(callPayload);
            });
        }

        [ConnectorOperation(Type = ConnectorType.ApiManagement, ConnectorName = "wordsmith")]
        public IBodyWorkflowAction<Job, ApiConnectionActionConfiguration> GetOperation(Expression<Func<string>> operationId)
        {
            var __workflow_operationId = WorkflowExpression.Compile(operationId, nameof(operationId), required: true);
            return new DeferredBodyAction<Job, ApiConnectionActionConfiguration>(() =>
            {
                var apiCallPath = ExpressionConverter.Convert(WorkflowExpression.GeneratedPath("/operations/{0}", __workflow_operationId.WithUrlEncoding(1)));
                var apiCallHttpMethod = "get";
                var callPayload = new ApiConnectionActionInput(apiCallPath, apiCallHttpMethod, connectionId);
                return new ApiConnectionAction<Job>(callPayload);
            });
        }

        [ConnectorOperation(Type = ConnectorType.ApiManagement, ConnectorName = "wordsmith")]
        public IBodyWorkflowAction<Job, ApiConnectionActionConfiguration> CancelOperation(Expression<Func<string>> operationId)
        {
            var __workflow_operationId = WorkflowExpression.Compile(operationId, nameof(operationId), required: true);
            return new DeferredBodyAction<Job, ApiConnectionActionConfiguration>(() =>
            {
                var apiCallPath = ExpressionConverter.Convert(WorkflowExpression.GeneratedPath("/operations/{0}/cancel", __workflow_operationId.WithUrlEncoding(1)));
                var apiCallHttpMethod = "post";
                var callPayload = new ApiConnectionActionInput(apiCallPath, apiCallHttpMethod, connectionId);
                return new ApiConnectionAction<Job>(callPayload);
            });
        }

        [ConnectorOperation(Type = ConnectorType.ApiManagement, ConnectorName = "wordsmith")]
        public IBodyWorkflowAction<Playbook[], ApiConnectionActionConfiguration> ListPlaybooks()
        {
            return new DeferredBodyAction<Playbook[], ApiConnectionActionConfiguration>(() =>
            {
                var apiCallPath = "/playbooks";
                var apiCallHttpMethod = "get";
                var callPayload = new ApiConnectionActionInput(apiCallPath, apiCallHttpMethod, connectionId);
                return new ApiConnectionAction<Playbook[]>(callPayload);
            });
        }

        [ConnectorOperation(Type = ConnectorType.ApiManagement, ConnectorName = "wordsmith")]
        public IBodyWorkflowAction<BlueprintPage, ApiConnectionActionConfiguration> ListBlueprints(Expression<Func<bool>> published = null, Expression<Func<string>> query = null, Expression<Func<string>> cursor = null)
        {
            var __workflow_published = WorkflowExpression.Compile(published, nameof(published), required: false);
            var __workflow_query = WorkflowExpression.Compile(query, nameof(query), required: false);
            var __workflow_cursor = WorkflowExpression.Compile(cursor, nameof(cursor), required: false);
            return new DeferredBodyAction<BlueprintPage, ApiConnectionActionConfiguration>(() =>
            {
                var apiCallPath = "/blueprints";
                var apiCallHttpMethod = "get";
                var callPayload = new ApiConnectionActionInput(apiCallPath, apiCallHttpMethod, connectionId);
                if (__workflow_published != null)
                    callPayload.Queries["published"] = ExpressionConverter.Convert(__workflow_published);
                if (__workflow_query != null)
                    callPayload.Queries["query"] = ExpressionConverter.Convert(__workflow_query);
                if (__workflow_cursor != null)
                    callPayload.Queries["cursor"] = ExpressionConverter.Convert(__workflow_cursor);
                return new ApiConnectionAction<BlueprintPage>(callPayload);
            });
        }

        [ConnectorOperation(Type = ConnectorType.ApiManagement, ConnectorName = "wordsmith")]
        public IBodyWorkflowAction<BlueprintDetail, ApiConnectionActionConfiguration> GetBlueprint(Expression<Func<string>> blueprintId)
        {
            var __workflow_blueprintId = WorkflowExpression.Compile(blueprintId, nameof(blueprintId), required: true);
            return new DeferredBodyAction<BlueprintDetail, ApiConnectionActionConfiguration>(() =>
            {
                var apiCallPath = ExpressionConverter.Convert(WorkflowExpression.GeneratedPath("/blueprints/{0}", __workflow_blueprintId.WithUrlEncoding(1)));
                var apiCallHttpMethod = "get";
                var callPayload = new ApiConnectionActionInput(apiCallPath, apiCallHttpMethod, connectionId);
                return new ApiConnectionAction<BlueprintDetail>(callPayload);
            });
        }
    }

    public class WordsmithTriggers([ConnectionName] string connectionId)
    {
        [ConnectorOperation(Type = ConnectorType.ApiManagement, ConnectorName = "wordsmith")]
        public IBodyWorkflowTrigger<TriggerSubscription, ApiConnectionPollingTriggerConfiguration> TaskCreated(Expression<Func<TaskCreatedBodyInput>> body)
        {
            var __workflow_body = WorkflowExpression.Compile(body, nameof(body), required: true);
            return new DeferredBodyTrigger<TriggerSubscription, ApiConnectionPollingTriggerConfiguration>(() =>
            {
                var apiCallPath = "/triggers/task_created";
                var apiCallHttpMethod = "post";
                var callPayload = new ApiConnectionActionInput(apiCallPath, apiCallHttpMethod, connectionId);
                callPayload.Body = ExpressionConverter.ConvertO(__workflow_body);
                return new ApiConnectionPollingTrigger<TriggerSubscription>(callPayload);
            });
        }

        [ConnectorOperation(Type = ConnectorType.ApiManagement, ConnectorName = "wordsmith")]
        public IBodyWorkflowTrigger<TriggerSubscription, ApiConnectionPollingTriggerConfiguration> TaskAssigned(Expression<Func<TaskAssignedBodyInput>> body)
        {
            var __workflow_body = WorkflowExpression.Compile(body, nameof(body), required: true);
            return new DeferredBodyTrigger<TriggerSubscription, ApiConnectionPollingTriggerConfiguration>(() =>
            {
                var apiCallPath = "/triggers/task_assigned";
                var apiCallHttpMethod = "post";
                var callPayload = new ApiConnectionActionInput(apiCallPath, apiCallHttpMethod, connectionId);
                callPayload.Body = ExpressionConverter.ConvertO(__workflow_body);
                return new ApiConnectionPollingTrigger<TriggerSubscription>(callPayload);
            });
        }

        [ConnectorOperation(Type = ConnectorType.ApiManagement, ConnectorName = "wordsmith")]
        public IBodyWorkflowTrigger<TriggerSubscription, ApiConnectionPollingTriggerConfiguration> TaskStatusChanged(Expression<Func<TaskStatusChangedBodyInput>> body)
        {
            var __workflow_body = WorkflowExpression.Compile(body, nameof(body), required: true);
            return new DeferredBodyTrigger<TriggerSubscription, ApiConnectionPollingTriggerConfiguration>(() =>
            {
                var apiCallPath = "/triggers/task_status_changed";
                var apiCallHttpMethod = "post";
                var callPayload = new ApiConnectionActionInput(apiCallPath, apiCallHttpMethod, connectionId);
                callPayload.Body = ExpressionConverter.ConvertO(__workflow_body);
                return new ApiConnectionPollingTrigger<TriggerSubscription>(callPayload);
            });
        }

        [ConnectorOperation(Type = ConnectorType.ApiManagement, ConnectorName = "wordsmith")]
        public IBodyWorkflowTrigger<TriggerSubscription, ApiConnectionPollingTriggerConfiguration> ReviewCompleted(Expression<Func<ReviewCompletedBodyInput>> body)
        {
            var __workflow_body = WorkflowExpression.Compile(body, nameof(body), required: true);
            return new DeferredBodyTrigger<TriggerSubscription, ApiConnectionPollingTriggerConfiguration>(() =>
            {
                var apiCallPath = "/triggers/review_completed";
                var apiCallHttpMethod = "post";
                var callPayload = new ApiConnectionActionInput(apiCallPath, apiCallHttpMethod, connectionId);
                callPayload.Body = ExpressionConverter.ConvertO(__workflow_body);
                return new ApiConnectionPollingTrigger<TriggerSubscription>(callPayload);
            });
        }

        [ConnectorOperation(Type = ConnectorType.ApiManagement, ConnectorName = "wordsmith")]
        public IBodyWorkflowTrigger<TriggerSubscription, ApiConnectionPollingTriggerConfiguration> AgentWaitingForInput(Expression<Func<AgentWaitingForInputBodyInput>> body)
        {
            var __workflow_body = WorkflowExpression.Compile(body, nameof(body), required: true);
            return new DeferredBodyTrigger<TriggerSubscription, ApiConnectionPollingTriggerConfiguration>(() =>
            {
                var apiCallPath = "/triggers/agent_waiting_for_input";
                var apiCallHttpMethod = "post";
                var callPayload = new ApiConnectionActionInput(apiCallPath, apiCallHttpMethod, connectionId);
                callPayload.Body = ExpressionConverter.ConvertO(__workflow_body);
                return new ApiConnectionPollingTrigger<TriggerSubscription>(callPayload);
            });
        }

        [ConnectorOperation(Type = ConnectorType.ApiManagement, ConnectorName = "wordsmith")]
        public IBodyWorkflowTrigger<TriggerSubscription, ApiConnectionPollingTriggerConfiguration> AgentInputResolved(Expression<Func<AgentInputResolvedBodyInput>> body)
        {
            var __workflow_body = WorkflowExpression.Compile(body, nameof(body), required: true);
            return new DeferredBodyTrigger<TriggerSubscription, ApiConnectionPollingTriggerConfiguration>(() =>
            {
                var apiCallPath = "/triggers/agent_input_resolved";
                var apiCallHttpMethod = "post";
                var callPayload = new ApiConnectionActionInput(apiCallPath, apiCallHttpMethod, connectionId);
                callPayload.Body = ExpressionConverter.ConvertO(__workflow_body);
                return new ApiConnectionPollingTrigger<TriggerSubscription>(callPayload);
            });
        }

        [ConnectorOperation(Type = ConnectorType.ApiManagement, ConnectorName = "wordsmith")]
        public IBodyWorkflowTrigger<TriggerSubscription, ApiConnectionPollingTriggerConfiguration> TaskCommentAdded(Expression<Func<TaskCommentAddedBodyInput>> body)
        {
            var __workflow_body = WorkflowExpression.Compile(body, nameof(body), required: true);
            return new DeferredBodyTrigger<TriggerSubscription, ApiConnectionPollingTriggerConfiguration>(() =>
            {
                var apiCallPath = "/triggers/task_comment_added";
                var apiCallHttpMethod = "post";
                var callPayload = new ApiConnectionActionInput(apiCallPath, apiCallHttpMethod, connectionId);
                callPayload.Body = ExpressionConverter.ConvertO(__workflow_body);
                return new ApiConnectionPollingTrigger<TriggerSubscription>(callPayload);
            });
        }

        [ConnectorOperation(Type = ConnectorType.ApiManagement, ConnectorName = "wordsmith")]
        public IBodyWorkflowTrigger<TriggerSubscription, ApiConnectionPollingTriggerConfiguration> RepositoryDocumentsAdded(Expression<Func<RepositoryDocumentsAddedBodyInput>> body)
        {
            var __workflow_body = WorkflowExpression.Compile(body, nameof(body), required: true);
            return new DeferredBodyTrigger<TriggerSubscription, ApiConnectionPollingTriggerConfiguration>(() =>
            {
                var apiCallPath = "/triggers/repository_documents_added";
                var apiCallHttpMethod = "post";
                var callPayload = new ApiConnectionActionInput(apiCallPath, apiCallHttpMethod, connectionId);
                callPayload.Body = ExpressionConverter.ConvertO(__workflow_body);
                return new ApiConnectionPollingTrigger<TriggerSubscription>(callPayload);
            });
        }

        [ConnectorOperation(Type = ConnectorType.ApiManagement, ConnectorName = "wordsmith")]
        public IBodyWorkflowTrigger<TriggerSubscription, ApiConnectionPollingTriggerConfiguration> RepositoryIndexingCompleted(Expression<Func<RepositoryIndexingCompletedBodyInput>> body)
        {
            var __workflow_body = WorkflowExpression.Compile(body, nameof(body), required: true);
            return new DeferredBodyTrigger<TriggerSubscription, ApiConnectionPollingTriggerConfiguration>(() =>
            {
                var apiCallPath = "/triggers/repository_indexing_completed";
                var apiCallHttpMethod = "post";
                var callPayload = new ApiConnectionActionInput(apiCallPath, apiCallHttpMethod, connectionId);
                callPayload.Body = ExpressionConverter.ConvertO(__workflow_body);
                return new ApiConnectionPollingTrigger<TriggerSubscription>(callPayload);
            });
        }

        [ConnectorOperation(Type = ConnectorType.ApiManagement, ConnectorName = "wordsmith")]
        public IBodyWorkflowTrigger<TriggerSubscription, ApiConnectionPollingTriggerConfiguration> ReportRunCompleted(Expression<Func<ReportRunCompletedBodyInput>> body)
        {
            var __workflow_body = WorkflowExpression.Compile(body, nameof(body), required: true);
            return new DeferredBodyTrigger<TriggerSubscription, ApiConnectionPollingTriggerConfiguration>(() =>
            {
                var apiCallPath = "/triggers/report_run_completed";
                var apiCallHttpMethod = "post";
                var callPayload = new ApiConnectionActionInput(apiCallPath, apiCallHttpMethod, connectionId);
                callPayload.Body = ExpressionConverter.ConvertO(__workflow_body);
                return new ApiConnectionPollingTrigger<TriggerSubscription>(callPayload);
            });
        }

        [ConnectorOperation(Type = ConnectorType.ApiManagement, ConnectorName = "wordsmith")]
        public IBodyWorkflowTrigger<TriggerSubscription, ApiConnectionPollingTriggerConfiguration> JobFinished(Expression<Func<JobFinishedBodyInput>> body)
        {
            var __workflow_body = WorkflowExpression.Compile(body, nameof(body), required: true);
            return new DeferredBodyTrigger<TriggerSubscription, ApiConnectionPollingTriggerConfiguration>(() =>
            {
                var apiCallPath = "/triggers/job_finished";
                var apiCallHttpMethod = "post";
                var callPayload = new ApiConnectionActionInput(apiCallPath, apiCallHttpMethod, connectionId);
                callPayload.Body = ExpressionConverter.ConvertO(__workflow_body);
                return new ApiConnectionPollingTrigger<TriggerSubscription>(callPayload);
            });
        }

        [ConnectorOperation(Type = ConnectorType.ApiManagement, ConnectorName = "wordsmith")]
        public IBodyWorkflowTrigger<TriggerSubscription, ApiConnectionPollingTriggerConfiguration> AnyEvent(Expression<Func<AnyEventBodyInput>> body)
        {
            var __workflow_body = WorkflowExpression.Compile(body, nameof(body), required: true);
            return new DeferredBodyTrigger<TriggerSubscription, ApiConnectionPollingTriggerConfiguration>(() =>
            {
                var apiCallPath = "/triggers/any_event";
                var apiCallHttpMethod = "post";
                var callPayload = new ApiConnectionActionInput(apiCallPath, apiCallHttpMethod, connectionId);
                callPayload.Body = ExpressionConverter.ConvertO(__workflow_body);
                return new ApiConnectionPollingTrigger<TriggerSubscription>(callPayload);
            });
        }
    }

    public class Agent
    {
        [JsonProperty("id")]
        public string AgentId { get; set; }

        [JsonProperty("name")]
        public string AgentName { get; set; }

        [JsonProperty("description")]
        public string AgentDescription { get; set; }

        [JsonProperty("url")]
        public string AgentLink { get; set; }
    }

    public class Question
    {
        [JsonProperty("id")]
        public string QuestionId { get; set; }

        [JsonProperty("status")]
        public string Status { get; set; }

        [JsonProperty("answer")]
        public string Answer { get; set; }

        [JsonProperty("answer_html")]
        public string AnswerHtml { get; set; }

        [JsonProperty("reason")]
        public string DeclineReason { get; set; }

        [JsonProperty("session_id")]
        public string SessionId { get; set; }

        [JsonProperty("session_url")]
        public string SessionLink { get; set; }

        [JsonProperty("attachments")]
        public QuestionAnswerFilesTypeItem[] AnswerFiles { get; set; }
    }

    public class QuestionAnswerFilesTypeItem
    {
        [JsonProperty("file_id")]
        public string FileId { get; set; }

        [JsonProperty("file_name")]
        public string FileName { get; set; }

        [JsonProperty("content_type")]
        public string FileType { get; set; }

        [JsonProperty("content_length")]
        public int FileSize { get; set; }

        [JsonProperty("url")]
        public string DownloadUrl { get; set; }

        [JsonProperty("web_url")]
        public string Link { get; set; }
    }

    public class AskAgentBodyInput
    {
        public AskAgentBodyInput(string question)
        {
            this.Question = question;
        }

        [JsonProperty("question", DefaultValueHandling = DefaultValueHandling.Include)]
        public string Question { get; set; }

        [JsonProperty("attachments")]
        public BodyInputFilesTypeItem[] Files { get; set; }

        [JsonProperty("session_id")]
        public string SessionId { get; set; }

        [JsonProperty("permissions")]
        public BodyInputSessionPermissionsType SessionPermissions { get; set; }
    }

    public class BodyInputFilesTypeItem
    {
        [JsonProperty("file_id")]
        public string FileId { get; set; }

        [JsonProperty("url")]
        public string PublicFileUrl { get; set; }
    }

    public class BodyInputSessionPermissionsType
    {
        [JsonProperty("visibility")]
        public BodyInputSessionPermissionsTypeSessionVisibilityType? SessionVisibility { get; set; }
    }

    [Newtonsoft.Json.JsonConverter(typeof(Newtonsoft.Json.Converters.StringEnumConverter))]
    public enum BodyInputSessionPermissionsTypeSessionVisibilityType
    {
        [EnumMember(Value = "private")]
        Private,
        [EnumMember(Value = "organization")]
        Organization,
        [EnumMember(Value = "public")]
        Public
    }

    public class File
    {
        [JsonProperty("id")]
        public string FileId { get; set; }

        [JsonProperty("file_name")]
        public string FileName { get; set; }

        [JsonProperty("content_type")]
        public string FileType { get; set; }

        [JsonProperty("content_length")]
        public int FileSize { get; set; }
    }

    public class UploadFileBodyInput
    {
        public UploadFileBodyInput(string fileName, global::Microsoft.Azure.Workflows.Sdk.WorkflowBinaryContent fileContent)
        {
            this.FileName = fileName;
            this.FileContent = fileContent;
        }

        [JsonProperty("file_name", DefaultValueHandling = DefaultValueHandling.Include)]
        public string FileName { get; set; }

        [JsonProperty("file_content", DefaultValueHandling = DefaultValueHandling.Include)]
        public global::Microsoft.Azure.Workflows.Sdk.WorkflowBinaryContent FileContent { get; set; }
    }

    public class TaskPage
    {
        [JsonProperty("items")]
        public TaskObject[] Tasks { get; set; }

        [JsonProperty("cursor")]
        public string Cursor { get; set; }
    }

    public class TaskObject
    {
        [JsonProperty("id")]
        public string TaskId { get; set; }

        [JsonProperty("display_id")]
        public string TaskNumber { get; set; }

        [JsonProperty("title")]
        public string TaskTitle { get; set; }

        [JsonProperty("description")]
        public string TaskInstructions { get; set; }

        [JsonProperty("status")]
        public string TaskStatus { get; set; }

        [JsonProperty("priority")]
        public string TaskPriority { get; set; }

        [JsonProperty("url")]
        public string TaskLink { get; set; }

        [JsonProperty("assigned_to")]
        public Person AssignedTo { get; set; }

        [JsonProperty("assigned_agent")]
        public TaskObjectAssignedAgentType AssignedAgent { get; set; }

        [JsonProperty("complete_by")]
        public string TaskDueDate { get; set; }

        [JsonProperty("created_at")]
        public string TaskCreatedAt { get; set; }

        [JsonProperty("updated_at")]
        public string TaskUpdatedAt { get; set; }

        [JsonProperty("input_files")]
        public TaskObjectTaskInputFilesTypeItem[] TaskInputFiles { get; set; }

        [JsonProperty("output_files")]
        public TaskObjectTaskOutputFilesTypeItem[] TaskOutputFiles { get; set; }
    }

    public class Person
    {
        [JsonProperty("id")]
        public string Id { get; set; }

        [JsonProperty("name")]
        public string Name { get; set; }

        [JsonProperty("email")]
        public string Email { get; set; }
    }

    public class TaskObjectAssignedAgentType
    {
        [JsonProperty("id")]
        public string AssignedAgentRecordId { get; set; }

        [JsonProperty("counsel_id")]
        public string AssignedAgentId { get; set; }

        [JsonProperty("name")]
        public string AssignedAgentName { get; set; }
    }

    public class TaskObjectTaskInputFilesTypeItem
    {
        [JsonProperty("id")]
        public string FileId { get; set; }

        [JsonProperty("file_name")]
        public string FileName { get; set; }
    }

    public class TaskObjectTaskOutputFilesTypeItem
    {
        [JsonProperty("id")]
        public string FileId { get; set; }

        [JsonProperty("file_name")]
        public string FileName { get; set; }
    }

    public class CreateTaskBodyInput
    {
        public CreateTaskBodyInput(string title)
        {
            this.Title = title;
        }

        [JsonProperty("title", DefaultValueHandling = DefaultValueHandling.Include)]
        public string Title { get; set; }

        [JsonProperty("description")]
        public string Instructions { get; set; }

        [JsonProperty("assigned_agent")]
        public string Agent { get; set; }

        [JsonProperty("assigned_to")]
        public string AssignedTo { get; set; }

        [JsonProperty("priority")]
        public BodyInputPriorityType? Priority { get; set; }

        [JsonProperty("complete_by")]
        public string DueDate { get; set; }

        [JsonProperty("tags")]
        public string[] Tags { get; set; }
    }

    [Newtonsoft.Json.JsonConverter(typeof(Newtonsoft.Json.Converters.StringEnumConverter))]
    public enum BodyInputPriorityType
    {
        [EnumMember(Value = "no_priority")]
        NoPriority,
        [EnumMember(Value = "urgent")]
        Urgent,
        [EnumMember(Value = "high")]
        High,
        [EnumMember(Value = "medium")]
        Medium,
        [EnumMember(Value = "low")]
        Low
    }

    public class UpdateTaskBodyInput
    {
        [JsonProperty("status")]
        public BodyInputStatusType? Status { get; set; }

        [JsonProperty("assigned_to")]
        public string AssignedTo { get; set; }

        [JsonProperty("assigned_agent")]
        public string Agent { get; set; }

        [JsonProperty("priority")]
        public BodyInputPriorityType? Priority { get; set; }

        [JsonProperty("complete_by")]
        public string DueDate { get; set; }

        [JsonProperty("title")]
        public string Title { get; set; }

        [JsonProperty("description")]
        public string Instructions { get; set; }

        [JsonProperty("tags")]
        public string[] Tags { get; set; }
    }

    [Newtonsoft.Json.JsonConverter(typeof(Newtonsoft.Json.Converters.StringEnumConverter))]
    public enum BodyInputStatusType
    {
        [EnumMember(Value = "not_started")]
        NotStarted,
        [EnumMember(Value = "in_progress")]
        InProgress,
        [EnumMember(Value = "waiting_on_external")]
        WaitingOnExternal,
        [EnumMember(Value = "completed")]
        Completed,
        [EnumMember(Value = "cancelled")]
        Cancelled
    }

    public class AddReportRowsBodyInput
    {
        public AddReportRowsBodyInput(string[] fileIds)
        {
            this.FileIds = fileIds;
        }

        [JsonProperty("file_ids", DefaultValueHandling = DefaultValueHandling.Include)]
        public string[] FileIds { get; set; }
    }

    public class TaskComment
    {
        [JsonProperty("id")]
        public string CommentId { get; set; }

        [JsonProperty("task_id")]
        public string TaskId { get; set; }

        [JsonProperty("content")]
        public string Comment { get; set; }

        [JsonProperty("author")]
        public Person Author { get; set; }

        [JsonProperty("parent_comment_id")]
        public string ReplyTo { get; set; }

        [JsonProperty("file_ids")]
        public string[] CommentFileIds { get; set; }

        [JsonProperty("created_at")]
        public string CommentedAt { get; set; }
    }

    public class AddTaskCommentBodyInput
    {
        public AddTaskCommentBodyInput(string comment)
        {
            this.Comment = comment;
        }

        [JsonProperty("content", DefaultValueHandling = DefaultValueHandling.Include)]
        public string Comment { get; set; }

        [JsonProperty("file_ids")]
        public string[] FileIds { get; set; }
    }

    public class TaskReply
    {
        [JsonProperty("id")]
        public string ReplyId { get; set; }

        [JsonProperty("task_id")]
        public string TaskId { get; set; }

        [JsonProperty("content")]
        public string Reply { get; set; }

        [JsonProperty("delivery_status")]
        public string DeliveryStatus { get; set; }

        [JsonProperty("created_at")]
        public string SentAt { get; set; }
    }

    public class ReplyToTaskRequesterBodyInput
    {
        public ReplyToTaskRequesterBodyInput(string reply)
        {
            this.Reply = reply;
        }

        [JsonProperty("content", DefaultValueHandling = DefaultValueHandling.Include)]
        public string Reply { get; set; }

        [JsonProperty("file_ids")]
        public string[] FileIds { get; set; }
    }

    public class FileDownload
    {
        [JsonProperty("file_id")]
        public string FileId { get; set; }

        [JsonProperty("file_name")]
        public string FileName { get; set; }

        [JsonProperty("content_type")]
        public string FileType { get; set; }

        [JsonProperty("web_url")]
        public string Link { get; set; }

        [JsonProperty("url")]
        public string DownloadUrl { get; set; }

        [JsonProperty("expires_at")]
        public string DownloadUrlExpires { get; set; }
    }

    public class ImportFileFromUrlBodyInput
    {
        public ImportFileFromUrlBodyInput(string link)
        {
            this.Link = link;
        }

        [JsonProperty("url", DefaultValueHandling = DefaultValueHandling.Include)]
        public string Link { get; set; }

        [JsonProperty("file_name")]
        public string FileName { get; set; }
    }

    public class FileText
    {
        [JsonProperty("file_id")]
        public string FileId { get; set; }

        [JsonProperty("text")]
        public string Text { get; set; }

        [JsonProperty("offset")]
        public int Offset { get; set; }

        [JsonProperty("next_offset")]
        public int NextOffset { get; set; }

        [JsonProperty("total_chars")]
        public int TotalCharacters { get; set; }
    }

    public class ReviewPage
    {
        [JsonProperty("items")]
        public Review[] Reviews { get; set; }

        [JsonProperty("cursor")]
        public string Cursor { get; set; }
    }

    public class Review
    {
        [JsonProperty("id")]
        public string ReviewId { get; set; }

        [JsonProperty("name")]
        public string ReviewName { get; set; }

        [JsonProperty("type")]
        public string ReviewType { get; set; }

        [JsonProperty("status")]
        public string ReviewStatus { get; set; }

        [JsonProperty("url")]
        public string ReviewLink { get; set; }

        [JsonProperty("file_ids")]
        public string[] ReviewedFileIds { get; set; }

        [JsonProperty("playbook_id")]
        public string PlaybookId { get; set; }

        [JsonProperty("findings")]
        public ReviewFindingsType Findings { get; set; }

        [JsonProperty("redline_file_id")]
        public string RedlineFileId { get; set; }

        [JsonProperty("created_at")]
        public string ReviewCreatedAt { get; set; }

        [JsonProperty("updated_at")]
        public string ReviewUpdatedAt { get; set; }
    }

    public class ReviewFindingsType
    {
        [JsonProperty("total")]
        public int Findings { get; set; }

        [JsonProperty("issues")]
        public int Issues { get; set; }

        [JsonProperty("ok")]
        public int PassedChecks { get; set; }

        [JsonProperty("high")]
        public int HighSeverityIssues { get; set; }

        [JsonProperty("medium")]
        public int MediumSeverityIssues { get; set; }

        [JsonProperty("low")]
        public int LowSeverityIssues { get; set; }
    }

    [Newtonsoft.Json.JsonConverter(typeof(Newtonsoft.Json.Converters.StringEnumConverter))]
    public enum FindReviewStatusInput
    {
        [EnumMember(Value = "queued")]
        Queued,
        [EnumMember(Value = "running")]
        Running,
        [EnumMember(Value = "completed")]
        Completed,
        [EnumMember(Value = "failed")]
        Failed,
        [EnumMember(Value = "cancelled")]
        Cancelled
    }

    [Newtonsoft.Json.JsonConverter(typeof(Newtonsoft.Json.Converters.StringEnumConverter))]
    public enum TypeInput
    {
        [EnumMember(Value = "playbook")]
        Playbook,
        [EnumMember(Value = "instructions")]
        Instructions,
        [EnumMember(Value = "counterparty_edits")]
        CounterpartyEdits
    }

    public class ReviewJob
    {
        [JsonProperty("id")]
        public string JobId { get; set; }

        [JsonProperty("type")]
        public string JobType { get; set; }

        [JsonProperty("status")]
        public string JobStatus { get; set; }

        [JsonProperty("resource")]
        public ReviewJobJobResourceType JobResource { get; set; }

        [JsonProperty("result")]
        public ReviewJobResultType Result { get; set; }

        [JsonProperty("error")]
        public ReviewJobJobErrorType JobError { get; set; }

        [JsonProperty("created_at")]
        public string JobStartedAt { get; set; }

        [JsonProperty("completed_at")]
        public string JobEndedAt { get; set; }
    }

    public class ReviewJobJobResourceType
    {
        [JsonProperty("type")]
        public string JobResourceType { get; set; }

        [JsonProperty("id")]
        public string JobResourceId { get; set; }
    }

    public class ReviewJobResultType
    {
        [JsonProperty("review_id")]
        public string ReviewId { get; set; }

        [JsonProperty("findings")]
        public ReviewJobResultTypeFindingsType Findings { get; set; }

        [JsonProperty("redline_file_id")]
        public string RedlineFileId { get; set; }
    }

    public class ReviewJobResultTypeFindingsType
    {
        [JsonProperty("total")]
        public int Findings { get; set; }

        [JsonProperty("issues")]
        public int Issues { get; set; }

        [JsonProperty("ok")]
        public int PassedChecks { get; set; }

        [JsonProperty("high")]
        public int HighSeverityIssues { get; set; }

        [JsonProperty("medium")]
        public int MediumSeverityIssues { get; set; }

        [JsonProperty("low")]
        public int LowSeverityIssues { get; set; }
    }

    public class ReviewJobJobErrorType
    {
        [JsonProperty("code")]
        public string JobErrorCode { get; set; }

        [JsonProperty("message")]
        public string JobErrorMessage { get; set; }
    }

    public class RunReviewBodyInput
    {
        public RunReviewBodyInput(string[] fileIds)
        {
            this.FileIds = fileIds;
        }

        [JsonProperty("type", DefaultValueHandling = DefaultValueHandling.Include)]
        public BodyInputReviewTypeType ReviewType { get; set; } = global::Microsoft.Azure.Workflows.Sdk.Connectors.Wordsmith.BodyInputReviewTypeType.Playbook;

        [JsonProperty("file_ids", DefaultValueHandling = DefaultValueHandling.Include)]
        public string[] FileIds { get; set; }

        [JsonProperty("playbook_id")]
        public string Playbook { get; set; }

        [JsonProperty("instructions")]
        public string Instructions { get; set; }

        [JsonProperty("party")]
        public string ActingFor { get; set; }
    }

    [Newtonsoft.Json.JsonConverter(typeof(Newtonsoft.Json.Converters.StringEnumConverter))]
    public enum BodyInputReviewTypeType
    {
        [EnumMember(Value = "playbook")]
        Playbook,
        [EnumMember(Value = "instructions")]
        Instructions,
        [EnumMember(Value = "counterparty_edits")]
        CounterpartyEdits
    }

    public class Repository
    {
        [JsonProperty("id")]
        public string RepositoryId { get; set; }

        [JsonProperty("name")]
        public string RepositoryName { get; set; }

        [JsonProperty("description")]
        public string RepositoryDescription { get; set; }

        [JsonProperty("document_count")]
        public int Documents { get; set; }

        [JsonProperty("indexing_status")]
        public string IndexingStatus { get; set; }

        [JsonProperty("url")]
        public string RepositoryLink { get; set; }

        [JsonProperty("created_at")]
        public string RepositoryCreatedAt { get; set; }

        [JsonProperty("updated_at")]
        public string RepositoryUpdatedAt { get; set; }
    }

    public class Report
    {
        [JsonProperty("id")]
        public string ReportId { get; set; }

        [JsonProperty("name")]
        public string ReportName { get; set; }

        [JsonProperty("description")]
        public string ReportDescription { get; set; }

        [JsonProperty("row_count")]
        public int Rows { get; set; }

        [JsonProperty("column_count")]
        public int Columns { get; set; }

        [JsonProperty("status")]
        public string ReportStatus { get; set; }

        [JsonProperty("url")]
        public string ReportLink { get; set; }

        [JsonProperty("columns")]
        public ReportReportColumnsTypeItem[] ReportColumns { get; set; }

        [JsonProperty("created_at")]
        public string ReportCreatedAt { get; set; }

        [JsonProperty("updated_at")]
        public string ReportUpdatedAt { get; set; }
    }

    public class ReportReportColumnsTypeItem
    {
        [JsonProperty("id")]
        public string ColumnId { get; set; }

        [JsonProperty("name")]
        public string ColumnName { get; set; }

        [JsonProperty("prompt")]
        public string ColumnPrompt { get; set; }

        [JsonProperty("type")]
        public string ColumnType { get; set; }
    }

    public class SearchDocumentsResults
    {
        [JsonProperty("items")]
        public SearchDocumentsResultsResultsTypeItem[] Results { get; set; }

        [JsonProperty("searched_repository_ids")]
        public string[] SearchedRepositoryIds { get; set; }
    }

    public class SearchDocumentsResultsResultsTypeItem
    {
        [JsonProperty("snippet")]
        public string Passage { get; set; }

        [JsonProperty("file_name")]
        public string FileName { get; set; }

        [JsonProperty("file_id")]
        public string FileId { get; set; }

        [JsonProperty("repository_id")]
        public string RepositoryId { get; set; }

        [JsonProperty("document_id")]
        public string DocumentId { get; set; }

        [JsonProperty("score")]
        public double Score { get; set; }
    }

    public class SearchDocumentsBodyInput
    {
        public SearchDocumentsBodyInput(string searchFor)
        {
            this.SearchFor = searchFor;
        }

        [JsonProperty("query", DefaultValueHandling = DefaultValueHandling.Include)]
        public string SearchFor { get; set; }

        [JsonProperty("repository_ids")]
        public string[] RepositoryIds { get; set; }

        [JsonProperty("limit", DefaultValueHandling = DefaultValueHandling.Include)]
        public int? MaximumResults { get; set; } = 10;
    }

    public class LegalSearchResults
    {
        [JsonProperty("items")]
        public LegalSearchResultsResultsTypeItem[] Results { get; set; }

        [JsonProperty("sources")]
        public LegalSearchResultsSourcesTypeItem[] Sources { get; set; }
    }

    public class LegalSearchResultsResultsTypeItem
    {
        [JsonProperty("title")]
        public string Title { get; set; }

        [JsonProperty("citation")]
        public string Citation { get; set; }

        [JsonProperty("court_or_issuer")]
        public string CourtOrIssuer { get; set; }

        [JsonProperty("jurisdiction")]
        public string Jurisdiction { get; set; }

        [JsonProperty("date")]
        public string Date { get; set; }

        [JsonProperty("snippet")]
        public string Passage { get; set; }

        [JsonProperty("url")]
        public string SourceLink { get; set; }

        [JsonProperty("source")]
        public string Source { get; set; }

        [JsonProperty("document_id")]
        public string DocumentId { get; set; }
    }

    public class LegalSearchResultsSourcesTypeItem
    {
        [JsonProperty("source")]
        public string Source { get; set; }

        [JsonProperty("status")]
        public string SourceStatus { get; set; }

        [JsonProperty("count")]
        public int SourceResults { get; set; }
    }

    public class SearchLegalSourcesBodyInput
    {
        public SearchLegalSourcesBodyInput(string searchFor)
        {
            this.SearchFor = searchFor;
        }

        [JsonProperty("query", DefaultValueHandling = DefaultValueHandling.Include)]
        public string SearchFor { get; set; }

        [JsonProperty("jurisdictions")]
        public string[] Jurisdictions { get; set; }

        [JsonProperty("sources")]
        public BodyInputSourcesTypeItem[] Sources { get; set; }

        [JsonProperty("date_from")]
        public string From { get; set; }

        [JsonProperty("date_to")]
        public string To { get; set; }

        [JsonProperty("limit")]
        public int? MaximumResults { get; set; }
    }

    [Newtonsoft.Json.JsonConverter(typeof(Newtonsoft.Json.Converters.StringEnumConverter))]
    public enum BodyInputSourcesTypeItem
    {
        [EnumMember(Value = "moonlit")]
        Moonlit,
        [EnumMember(Value = "courtlistener")]
        Courtlistener,
        [EnumMember(Value = "uk_case_law")]
        UkCaseLaw,
        [EnumMember(Value = "uk_legislation")]
        UkLegislation,
        [EnumMember(Value = "nz_legislation")]
        NzLegislation,
        [EnumMember(Value = "eur_lex")]
        EurLex,
        [EnumMember(Value = "federal_register")]
        FederalRegister,
        [EnumMember(Value = "regulations_gov")]
        RegulationsGov,
        [EnumMember(Value = "sec_edgar")]
        SecEdgar
    }

    public class User
    {
        [JsonProperty("id")]
        public string UserId { get; set; }

        [JsonProperty("name")]
        public string UserName { get; set; }

        [JsonProperty("email")]
        public string UserEmail { get; set; }

        [JsonProperty("kind")]
        public string UserKind { get; set; }
    }

    public class CreateDocumentBodyInput
    {
        public CreateDocumentBodyInput(string fileName, string text)
        {
            this.FileName = fileName;
            this.Text = text;
        }

        [JsonProperty("file_name", DefaultValueHandling = DefaultValueHandling.Include)]
        public string FileName { get; set; }

        [JsonProperty("content", DefaultValueHandling = DefaultValueHandling.Include)]
        public string Text { get; set; }

        [JsonProperty("format", DefaultValueHandling = DefaultValueHandling.Include)]
        public CreateDocumentBodyInputFormatType Format { get; set; } = global::Microsoft.Azure.Workflows.Sdk.Connectors.Wordsmith.CreateDocumentBodyInputFormatType.Docx;
    }

    [Newtonsoft.Json.JsonConverter(typeof(Newtonsoft.Json.Converters.StringEnumConverter))]
    public enum CreateDocumentBodyInputFormatType
    {
        [EnumMember(Value = "docx")]
        Docx,
        [EnumMember(Value = "md")]
        Md,
        [EnumMember(Value = "txt")]
        Txt
    }

    public class FindingPage
    {
        [JsonProperty("items")]
        public FindingPageFindingsTypeItem[] Findings { get; set; }

        [JsonProperty("cursor")]
        public string Cursor { get; set; }
    }

    public class FindingPageFindingsTypeItem
    {
        [JsonProperty("id")]
        public string FindingId { get; set; }

        [JsonProperty("name")]
        public string Check { get; set; }

        [JsonProperty("status")]
        public string FindingStatus { get; set; }

        [JsonProperty("severity")]
        public string Severity { get; set; }

        [JsonProperty("explanation")]
        public string Explanation { get; set; }

        [JsonProperty("description")]
        public string CheckDescription { get; set; }

        [JsonProperty("recommendation")]
        public string Recommendation { get; set; }

        [JsonProperty("suggested_reply")]
        public string SuggestedReply { get; set; }
    }

    [Newtonsoft.Json.JsonConverter(typeof(Newtonsoft.Json.Converters.StringEnumConverter))]
    public enum ListReviewFindingsStatusInput
    {
        [EnumMember(Value = "issue")]
        Issue,
        [EnumMember(Value = "ok")]
        Ok,
        [EnumMember(Value = "not_applicable")]
        NotApplicable,
        [EnumMember(Value = "error")]
        Error
    }

    [Newtonsoft.Json.JsonConverter(typeof(Newtonsoft.Json.Converters.StringEnumConverter))]
    public enum SeverityInput
    {
        [EnumMember(Value = "high")]
        High,
        [EnumMember(Value = "medium")]
        Medium,
        [EnumMember(Value = "low")]
        Low
    }

    public class ReportPage
    {
        [JsonProperty("items")]
        public ReportSummary[] Reports { get; set; }

        [JsonProperty("cursor")]
        public string Cursor { get; set; }
    }

    public class ReportSummary
    {
        [JsonProperty("id")]
        public string ReportId { get; set; }

        [JsonProperty("name")]
        public string ReportName { get; set; }

        [JsonProperty("description")]
        public string ReportDescription { get; set; }

        [JsonProperty("row_count")]
        public int Rows { get; set; }

        [JsonProperty("column_count")]
        public int Columns { get; set; }

        [JsonProperty("status")]
        public string ReportStatus { get; set; }

        [JsonProperty("url")]
        public string ReportLink { get; set; }

        [JsonProperty("created_at")]
        public string ReportCreatedAt { get; set; }

        [JsonProperty("updated_at")]
        public string ReportUpdatedAt { get; set; }
    }

    public class CreatedReport
    {
        [JsonProperty("id")]
        public string ReportId { get; set; }

        [JsonProperty("name")]
        public string ReportName { get; set; }

        [JsonProperty("description")]
        public string ReportDescription { get; set; }

        [JsonProperty("row_count")]
        public int Rows { get; set; }

        [JsonProperty("column_count")]
        public int Columns { get; set; }

        [JsonProperty("status")]
        public string ReportStatus { get; set; }

        [JsonProperty("url")]
        public string ReportLink { get; set; }

        [JsonProperty("columns")]
        public CreatedReportReportColumnsTypeItem[] ReportColumns { get; set; }

        [JsonProperty("created_at")]
        public string ReportCreatedAt { get; set; }

        [JsonProperty("updated_at")]
        public string ReportUpdatedAt { get; set; }

        [JsonProperty("operation_id")]
        public string RunJobId { get; set; }
    }

    public class CreatedReportReportColumnsTypeItem
    {
        [JsonProperty("id")]
        public string ColumnId { get; set; }

        [JsonProperty("name")]
        public string ColumnName { get; set; }

        [JsonProperty("prompt")]
        public string ColumnPrompt { get; set; }

        [JsonProperty("type")]
        public string ColumnType { get; set; }
    }

    public class CreateReportBodyInput
    {
        public CreateReportBodyInput(string name)
        {
            this.Name = name;
        }

        [JsonProperty("name", DefaultValueHandling = DefaultValueHandling.Include)]
        public string Name { get; set; }

        [JsonProperty("file_ids")]
        public string[] FileIds { get; set; }

        [JsonProperty("columns")]
        public BodyInputColumnsTypeItem[] Columns { get; set; }

        [JsonProperty("run")]
        public bool? RunNow { get; set; }

        [JsonProperty("repository_id")]
        public string RepositoryId { get; set; }

        [JsonProperty("description")]
        public string Description { get; set; }
    }

    public class BodyInputColumnsTypeItem
    {
        public BodyInputColumnsTypeItem(string columnName, string columnQuestion)
        {
            this.ColumnName = columnName;
            this.ColumnQuestion = columnQuestion;
        }

        [JsonProperty("name", DefaultValueHandling = DefaultValueHandling.Include)]
        public string ColumnName { get; set; }

        [JsonProperty("prompt", DefaultValueHandling = DefaultValueHandling.Include)]
        public string ColumnQuestion { get; set; }

        [JsonProperty("type")]
        public BodyInputColumnsTypeItemColumnTypeType? ColumnType { get; set; }

        [JsonProperty("options")]
        public string[] ColumnOptions { get; set; }
    }

    [Newtonsoft.Json.JsonConverter(typeof(Newtonsoft.Json.Converters.StringEnumConverter))]
    public enum BodyInputColumnsTypeItemColumnTypeType
    {
        [EnumMember(Value = "text")]
        Text,
        [EnumMember(Value = "number")]
        Number,
        [EnumMember(Value = "date")]
        Date,
        [EnumMember(Value = "boolean")]
        Boolean,
        [EnumMember(Value = "single_select")]
        SingleSelect,
        [EnumMember(Value = "multi_select")]
        MultiSelect
    }

    public class ReportRowPage
    {
        [JsonProperty("items")]
        public ReportRowPageRowsTypeItem[] Rows { get; set; }

        [JsonProperty("cursor")]
        public string Cursor { get; set; }
    }

    public class ReportRowPageRowsTypeItem
    {
        [JsonProperty("id")]
        public string RowId { get; set; }

        [JsonProperty("file_id")]
        public string RowFileId { get; set; }

        [JsonProperty("name")]
        public string RowName { get; set; }
    }

    public class AddedReportRows
    {
        [JsonProperty("items")]
        public AddedReportRowsAddedRowsTypeItem[] AddedRows { get; set; }

        [JsonProperty("failed_file_ids")]
        public string[] FilesNotAdded { get; set; }
    }

    public class AddedReportRowsAddedRowsTypeItem
    {
        [JsonProperty("id")]
        public string RowId { get; set; }

        [JsonProperty("file_id")]
        public string RowFileId { get; set; }

        [JsonProperty("name")]
        public string RowName { get; set; }
    }

    public class ReportCellPage
    {
        [JsonProperty("items")]
        public ReportCellPageCellsTypeItem[] Cells { get; set; }

        [JsonProperty("cursor")]
        public string Cursor { get; set; }
    }

    public class ReportCellPageCellsTypeItem
    {
        [JsonProperty("row_id")]
        public string CellRowId { get; set; }

        [JsonProperty("column_id")]
        public string CellColumnId { get; set; }

        [JsonProperty("display_value")]
        public string Answer { get; set; }

        [JsonProperty("status")]
        public string CellStatus { get; set; }

        [JsonProperty("updated_at")]
        public string CellUpdatedAt { get; set; }
    }

    [Newtonsoft.Json.JsonConverter(typeof(Newtonsoft.Json.Converters.StringEnumConverter))]
    public enum GetReportCellsStatusInput
    {
        [EnumMember(Value = "empty")]
        Empty,
        [EnumMember(Value = "pending")]
        Pending,
        [EnumMember(Value = "computing")]
        Computing,
        [EnumMember(Value = "done")]
        Done,
        [EnumMember(Value = "failed")]
        Failed
    }

    public class RepositoryPage
    {
        [JsonProperty("items")]
        public RepositorySummary[] Repositories { get; set; }

        [JsonProperty("cursor")]
        public string Cursor { get; set; }
    }

    public class RepositorySummary
    {
        [JsonProperty("id")]
        public string RepositoryId { get; set; }

        [JsonProperty("name")]
        public string RepositoryName { get; set; }

        [JsonProperty("description")]
        public string RepositoryDescription { get; set; }

        [JsonProperty("document_count")]
        public int Documents { get; set; }

        [JsonProperty("url")]
        public string RepositoryLink { get; set; }

        [JsonProperty("created_at")]
        public string RepositoryCreatedAt { get; set; }

        [JsonProperty("updated_at")]
        public string RepositoryUpdatedAt { get; set; }
    }

    public class CreateRepositoryBodyInput
    {
        public CreateRepositoryBodyInput(string name)
        {
            this.Name = name;
        }

        [JsonProperty("name", DefaultValueHandling = DefaultValueHandling.Include)]
        public string Name { get; set; }

        [JsonProperty("description")]
        public string Description { get; set; }
    }

    public class LegalSourceDocument
    {
        [JsonProperty("title")]
        public string Title { get; set; }

        [JsonProperty("citation")]
        public string Citation { get; set; }

        [JsonProperty("date")]
        public string Date { get; set; }

        [JsonProperty("url")]
        public string SourceLink { get; set; }

        [JsonProperty("text")]
        public string Text { get; set; }

        [JsonProperty("text_truncated")]
        public bool MoreText { get; set; }

        [JsonProperty("next_offset")]
        public int NextOffset { get; set; }

        [JsonProperty("source")]
        public string Source { get; set; }

        [JsonProperty("document_id")]
        public string DocumentId { get; set; }
    }

    [Newtonsoft.Json.JsonConverter(typeof(Newtonsoft.Json.Converters.StringEnumConverter))]
    public enum SourceInput
    {
        [EnumMember(Value = "moonlit")]
        Moonlit,
        [EnumMember(Value = "courtlistener")]
        Courtlistener,
        [EnumMember(Value = "uk_case_law")]
        UkCaseLaw,
        [EnumMember(Value = "uk_legislation")]
        UkLegislation,
        [EnumMember(Value = "nz_legislation")]
        NzLegislation,
        [EnumMember(Value = "eur_lex")]
        EurLex,
        [EnumMember(Value = "federal_register")]
        FederalRegister,
        [EnumMember(Value = "regulations_gov")]
        RegulationsGov,
        [EnumMember(Value = "sec_edgar")]
        SecEdgar
    }

    public class ConversationPage
    {
        [JsonProperty("items")]
        public ConversationPageConversationsTypeItem[] Conversations { get; set; }

        [JsonProperty("cursor")]
        public string Cursor { get; set; }
    }

    public class ConversationPageConversationsTypeItem
    {
        [JsonProperty("id")]
        public string SessionId { get; set; }

        [JsonProperty("title")]
        public string ConversationTitle { get; set; }

        [JsonProperty("agent_id")]
        public string ConversationAgentId { get; set; }

        [JsonProperty("url")]
        public string ConversationLink { get; set; }

        [JsonProperty("created_at")]
        public string ConversationStartedAt { get; set; }

        [JsonProperty("updated_at")]
        public string ConversationUpdatedAt { get; set; }
    }

    public class MessagePage
    {
        [JsonProperty("items")]
        public MessagePageMessagesTypeItem[] Messages { get; set; }

        [JsonProperty("cursor")]
        public string Cursor { get; set; }
    }

    public class MessagePageMessagesTypeItem
    {
        [JsonProperty("id")]
        public string MessageId { get; set; }

        [JsonProperty("role")]
        public string Role { get; set; }

        [JsonProperty("content")]
        public string Message { get; set; }

        [JsonProperty("status")]
        public string MessageStatus { get; set; }

        [JsonProperty("created_at")]
        public string SentAt { get; set; }
    }

    public class FileJob
    {
        [JsonProperty("id")]
        public string JobId { get; set; }

        [JsonProperty("type")]
        public string JobType { get; set; }

        [JsonProperty("status")]
        public string JobStatus { get; set; }

        [JsonProperty("resource")]
        public FileJobJobResourceType JobResource { get; set; }

        [JsonProperty("result")]
        public FileJobResultType Result { get; set; }

        [JsonProperty("error")]
        public FileJobJobErrorType JobError { get; set; }

        [JsonProperty("created_at")]
        public string JobStartedAt { get; set; }

        [JsonProperty("completed_at")]
        public string JobEndedAt { get; set; }
    }

    public class FileJobJobResourceType
    {
        [JsonProperty("type")]
        public string JobResourceType { get; set; }

        [JsonProperty("id")]
        public string JobResourceId { get; set; }
    }

    public class FileJobResultType
    {
        [JsonProperty("file_id")]
        public string FileId { get; set; }
    }

    public class FileJobJobErrorType
    {
        [JsonProperty("code")]
        public string JobErrorCode { get; set; }

        [JsonProperty("message")]
        public string JobErrorMessage { get; set; }
    }

    public class GenerateReviewRedlineBodyInput
    {
        [JsonProperty("finding_ids")]
        public string[] FindingIds { get; set; }
    }

    public class DraftJob
    {
        [JsonProperty("id")]
        public string JobId { get; set; }

        [JsonProperty("type")]
        public string JobType { get; set; }

        [JsonProperty("status")]
        public string JobStatus { get; set; }

        [JsonProperty("resource")]
        public DraftJobJobResourceType JobResource { get; set; }

        [JsonProperty("result")]
        public DraftJobResultType Result { get; set; }

        [JsonProperty("error")]
        public DraftJobJobErrorType JobError { get; set; }

        [JsonProperty("created_at")]
        public string JobStartedAt { get; set; }

        [JsonProperty("completed_at")]
        public string JobEndedAt { get; set; }
    }

    public class DraftJobJobResourceType
    {
        [JsonProperty("type")]
        public string JobResourceType { get; set; }

        [JsonProperty("id")]
        public string JobResourceId { get; set; }
    }

    public class DraftJobResultType
    {
        [JsonProperty("file_id")]
        public string FileId { get; set; }

        [JsonProperty("url")]
        public string DraftLink { get; set; }

        [JsonProperty("values")]
        public JToken BlueprintValues { get; set; }
    }

    public class DraftJobJobErrorType
    {
        [JsonProperty("code")]
        public string JobErrorCode { get; set; }

        [JsonProperty("message")]
        public string JobErrorMessage { get; set; }
    }

    public class DraftDocumentBodyInput
    {
        [JsonProperty("instructions")]
        public string Instructions { get; set; }

        [JsonProperty("blueprint_id")]
        public string Blueprint { get; set; }

        [JsonProperty("values")]
        public JToken BlueprintFields { get; set; }

        [JsonProperty("context")]
        public string Background { get; set; }

        [JsonProperty("file_ids")]
        public string[] ReferenceFileIds { get; set; }

        [JsonProperty("output_format", DefaultValueHandling = DefaultValueHandling.Include)]
        public BodyInputOutputFormatType? OutputFormat { get; set; } = global::Microsoft.Azure.Workflows.Sdk.Connectors.Wordsmith.BodyInputOutputFormatType.Docx;

        [JsonProperty("file_name")]
        public string FileName { get; set; }
    }

    [Newtonsoft.Json.JsonConverter(typeof(Newtonsoft.Json.Converters.StringEnumConverter))]
    public enum BodyInputOutputFormatType
    {
        [EnumMember(Value = "docx")]
        Docx,
        [EnumMember(Value = "pdf")]
        Pdf
    }

    public class DocumentJob
    {
        [JsonProperty("id")]
        public string JobId { get; set; }

        [JsonProperty("type")]
        public string JobType { get; set; }

        [JsonProperty("status")]
        public string JobStatus { get; set; }

        [JsonProperty("resource")]
        public DocumentJobJobResourceType JobResource { get; set; }

        [JsonProperty("result")]
        public DocumentJobResultType Result { get; set; }

        [JsonProperty("error")]
        public DocumentJobJobErrorType JobError { get; set; }

        [JsonProperty("created_at")]
        public string JobStartedAt { get; set; }

        [JsonProperty("completed_at")]
        public string JobEndedAt { get; set; }
    }

    public class DocumentJobJobResourceType
    {
        [JsonProperty("type")]
        public string JobResourceType { get; set; }

        [JsonProperty("id")]
        public string JobResourceId { get; set; }
    }

    public class DocumentJobResultType
    {
        [JsonProperty("action")]
        public string Action { get; set; }

        [JsonProperty("file_ids")]
        public string[] FileIds { get; set; }

        [JsonProperty("summary")]
        public JToken Summary { get; set; }
    }

    public class DocumentJobJobErrorType
    {
        [JsonProperty("code")]
        public string JobErrorCode { get; set; }

        [JsonProperty("message")]
        public string JobErrorMessage { get; set; }
    }

    public class RedlineDocumentBodyInput
    {
        public RedlineDocumentBodyInput(string instructions)
        {
            this.Instructions = instructions;
        }

        [JsonProperty("instructions", DefaultValueHandling = DefaultValueHandling.Include)]
        public string Instructions { get; set; }

        [JsonProperty("author_name")]
        public string AuthorName { get; set; }

        [JsonProperty("acting_party")]
        public string ActingFor { get; set; }
    }

    public class CompareDocumentsBodyInput
    {
        public CompareDocumentsBodyInput(string original, string revisedVersion)
        {
            this.Original = original;
            this.RevisedVersion = revisedVersion;
        }

        [JsonProperty("original_file_id", DefaultValueHandling = DefaultValueHandling.Include)]
        public string Original { get; set; }

        [JsonProperty("revised_file_id", DefaultValueHandling = DefaultValueHandling.Include)]
        public string RevisedVersion { get; set; }

        [JsonProperty("output_format", DefaultValueHandling = DefaultValueHandling.Include)]
        public BodyInputOutputFormatType? OutputFormat { get; set; } = global::Microsoft.Azure.Workflows.Sdk.Connectors.Wordsmith.BodyInputOutputFormatType.Docx;
    }

    public class ConvertDocumentBodyInput
    {
        public ConvertDocumentBodyInput(BodyInputConvertToType convertTo)
        {
            this.ConvertTo = convertTo;
        }

        [JsonProperty("target_format", DefaultValueHandling = DefaultValueHandling.Include)]
        public BodyInputConvertToType ConvertTo { get; set; }
    }

    [Newtonsoft.Json.JsonConverter(typeof(Newtonsoft.Json.Converters.StringEnumConverter))]
    public enum BodyInputConvertToType
    {
        [EnumMember(Value = "pdf")]
        Pdf,
        [EnumMember(Value = "docx")]
        Docx
    }

    public class TranslateDocumentBodyInput
    {
        public TranslateDocumentBodyInput(string translateInto)
        {
            this.TranslateInto = translateInto;
        }

        [JsonProperty("target_language", DefaultValueHandling = DefaultValueHandling.Include)]
        public string TranslateInto { get; set; }
    }

    public class RedactDocumentBodyInput
    {
        [JsonProperty("categories")]
        public BodyInputWhatToRedactTypeItem[] WhatToRedact { get; set; }

        [JsonProperty("terms")]
        public string[] TermsToRedact { get; set; }
    }

    [Newtonsoft.Json.JsonConverter(typeof(Newtonsoft.Json.Converters.StringEnumConverter))]
    public enum BodyInputWhatToRedactTypeItem
    {
        [EnumMember(Value = "names")]
        Names,
        [EnumMember(Value = "emails")]
        Emails,
        [EnumMember(Value = "phone_numbers")]
        PhoneNumbers,
        [EnumMember(Value = "addresses")]
        Addresses,
        [EnumMember(Value = "financial")]
        Financial,
        [EnumMember(Value = "identifiers")]
        Identifiers
    }

    public class AcceptAllChangesBodyInput
    {
        [JsonProperty("remove_protection")]
        public bool? RemoveEditingRestrictions { get; set; }
    }

    public class MergePdfsBodyInput
    {
        public MergePdfsBodyInput(string[] fileIds)
        {
            this.FileIds = fileIds;
        }

        [JsonProperty("file_ids", DefaultValueHandling = DefaultValueHandling.Include)]
        public string[] FileIds { get; set; }

        [JsonProperty("file_name")]
        public string FileName { get; set; }
    }

    public class ReportRunJob
    {
        [JsonProperty("id")]
        public string JobId { get; set; }

        [JsonProperty("type")]
        public string JobType { get; set; }

        [JsonProperty("status")]
        public string JobStatus { get; set; }

        [JsonProperty("resource")]
        public ReportRunJobJobResourceType JobResource { get; set; }

        [JsonProperty("result")]
        public ReportRunJobResultType Result { get; set; }

        [JsonProperty("error")]
        public ReportRunJobJobErrorType JobError { get; set; }

        [JsonProperty("created_at")]
        public string JobStartedAt { get; set; }

        [JsonProperty("completed_at")]
        public string JobEndedAt { get; set; }
    }

    public class ReportRunJobJobResourceType
    {
        [JsonProperty("type")]
        public string JobResourceType { get; set; }

        [JsonProperty("id")]
        public string JobResourceId { get; set; }
    }

    public class ReportRunJobResultType
    {
        [JsonProperty("cells_completed")]
        public int CellsProcessed { get; set; }

        [JsonProperty("cells_total")]
        public int CellsInTheRun { get; set; }
    }

    public class ReportRunJobJobErrorType
    {
        [JsonProperty("code")]
        public string JobErrorCode { get; set; }

        [JsonProperty("message")]
        public string JobErrorMessage { get; set; }
    }

    public class RunReportBodyInput
    {
        [JsonProperty("only_empty", DefaultValueHandling = DefaultValueHandling.Include)]
        public bool? OnlyEmptyCells { get; set; } = true;

        [JsonProperty("row_ids")]
        public string[] RowIds { get; set; }

        [JsonProperty("column_ids")]
        public string[] ColumnIds { get; set; }
    }

    public class ExportReportBodyInput
    {
        [JsonProperty("format", DefaultValueHandling = DefaultValueHandling.Include)]
        public ExportReportBodyInputFormatType Format { get; set; } = global::Microsoft.Azure.Workflows.Sdk.Connectors.Wordsmith.ExportReportBodyInputFormatType.Xlsx;
    }

    [Newtonsoft.Json.JsonConverter(typeof(Newtonsoft.Json.Converters.StringEnumConverter))]
    public enum ExportReportBodyInputFormatType
    {
        [EnumMember(Value = "xlsx")]
        Xlsx,
        [EnumMember(Value = "csv")]
        Csv,
        [EnumMember(Value = "json")]
        Json
    }

    public class IndexingJob
    {
        [JsonProperty("id")]
        public string JobId { get; set; }

        [JsonProperty("type")]
        public string JobType { get; set; }

        [JsonProperty("status")]
        public string JobStatus { get; set; }

        [JsonProperty("resource")]
        public IndexingJobJobResourceType JobResource { get; set; }

        [JsonProperty("result")]
        public IndexingJobResultType Result { get; set; }

        [JsonProperty("error")]
        public IndexingJobJobErrorType JobError { get; set; }

        [JsonProperty("created_at")]
        public string JobStartedAt { get; set; }

        [JsonProperty("completed_at")]
        public string JobEndedAt { get; set; }
    }

    public class IndexingJobJobResourceType
    {
        [JsonProperty("type")]
        public string JobResourceType { get; set; }

        [JsonProperty("id")]
        public string JobResourceId { get; set; }
    }

    public class IndexingJobResultType
    {
        [JsonProperty("indexed")]
        public int DocumentsIndexed { get; set; }

        [JsonProperty("failed")]
        public int DocumentsFailed { get; set; }
    }

    public class IndexingJobJobErrorType
    {
        [JsonProperty("code")]
        public string JobErrorCode { get; set; }

        [JsonProperty("message")]
        public string JobErrorMessage { get; set; }
    }

    public class AddDocumentsToRepositoryBodyInput
    {
        public AddDocumentsToRepositoryBodyInput(string[] fileIds)
        {
            this.FileIds = fileIds;
        }

        [JsonProperty("file_ids", DefaultValueHandling = DefaultValueHandling.Include)]
        public string[] FileIds { get; set; }

        [JsonProperty("folder_id")]
        public string FolderId { get; set; }
    }

    public class Job
    {
        [JsonProperty("id")]
        public string JobId { get; set; }

        [JsonProperty("type")]
        public string JobType { get; set; }

        [JsonProperty("status")]
        public string JobStatus { get; set; }

        [JsonProperty("resource")]
        public JobJobResourceType JobResource { get; set; }

        [JsonProperty("result")]
        public JToken JobResult { get; set; }

        [JsonProperty("error")]
        public JobJobErrorType JobError { get; set; }

        [JsonProperty("created_at")]
        public string JobStartedAt { get; set; }

        [JsonProperty("completed_at")]
        public string JobEndedAt { get; set; }
    }

    public class JobJobResourceType
    {
        [JsonProperty("type")]
        public string JobResourceType { get; set; }

        [JsonProperty("id")]
        public string JobResourceId { get; set; }
    }

    public class JobJobErrorType
    {
        [JsonProperty("code")]
        public string JobErrorCode { get; set; }

        [JsonProperty("message")]
        public string JobErrorMessage { get; set; }
    }

    public class Playbook
    {
        [JsonProperty("id")]
        public string PlaybookId { get; set; }

        [JsonProperty("name")]
        public string PlaybookName { get; set; }

        [JsonProperty("description")]
        public string PlaybookDescription { get; set; }

        [JsonProperty("url")]
        public string PlaybookLink { get; set; }
    }

    public class BlueprintPage
    {
        [JsonProperty("items")]
        public BlueprintPageBlueprintsTypeItem[] Blueprints { get; set; }

        [JsonProperty("cursor")]
        public string Cursor { get; set; }
    }

    public class BlueprintPageBlueprintsTypeItem
    {
        [JsonProperty("id")]
        public string BlueprintId { get; set; }

        [JsonProperty("name")]
        public string BlueprintName { get; set; }

        [JsonProperty("description")]
        public string BlueprintDescription { get; set; }

        [JsonProperty("url")]
        public string BlueprintLink { get; set; }

        [JsonProperty("published")]
        public bool Published { get; set; }
    }

    public class BlueprintDetail
    {
        [JsonProperty("id")]
        public string BlueprintId { get; set; }

        [JsonProperty("name")]
        public string BlueprintName { get; set; }

        [JsonProperty("description")]
        public string BlueprintDescription { get; set; }

        [JsonProperty("url")]
        public string BlueprintLink { get; set; }

        [JsonProperty("placeholders")]
        public BlueprintDetailPlaceholdersTypeItem[] Placeholders { get; set; }
    }

    public class BlueprintDetailPlaceholdersTypeItem
    {
        [JsonProperty("key")]
        public string PlaceholderKey { get; set; }

        [JsonProperty("label")]
        public string PlaceholderLabel { get; set; }

        [JsonProperty("type")]
        public string PlaceholderType { get; set; }

        [JsonProperty("required")]
        public bool Required { get; set; }

        [JsonProperty("description")]
        public string PlaceholderHelp { get; set; }

        [JsonProperty("options")]
        public string[] PlaceholderOptions { get; set; }
    }

    public class TriggerSubscription
    {
        [JsonProperty("id")]
        public string SubscriptionId { get; set; }

        [JsonProperty("status")]
        public string SubscriptionStatus { get; set; }

        [JsonProperty("event_types")]
        public string[] SubscribedEvents { get; set; }
    }

    public class TaskCreatedBodyInput
    {
        [JsonProperty("url", DefaultValueHandling = DefaultValueHandling.Include)]
        internal string NotificationUrl { get; set; } = "#{listCallbackUrl()}";

        [JsonProperty("event_types", DefaultValueHandling = DefaultValueHandling.Include)]
        internal string[] EventTypes { get; set; } = new string[]
        {
            "task.created"
        };

        [JsonProperty("description", DefaultValueHandling = DefaultValueHandling.Include)]
        internal string Description { get; set; } = "Flow trigger: When a task is created";

        [JsonProperty("send_test_event", DefaultValueHandling = DefaultValueHandling.Include)]
        internal bool SendATestEvent { get; set; } = false;

        [JsonProperty("integration", DefaultValueHandling = DefaultValueHandling.Include)]
        public TriggerIntegration Integration { get; set; } = new TriggerIntegration();
    }

    public class TriggerIntegration
    {
        [JsonProperty("platform", DefaultValueHandling = DefaultValueHandling.Include)]
        internal TriggerIntegrationPlatformType Platform { get; set; } = global::Microsoft.Azure.Workflows.Sdk.Connectors.Wordsmith.TriggerIntegrationPlatformType.PowerAutomate;

        [JsonProperty("flow_name")]
        public string FlowName { get; set; }
    }

    [Newtonsoft.Json.JsonConverter(typeof(Newtonsoft.Json.Converters.StringEnumConverter))]
    public enum TriggerIntegrationPlatformType
    {
        [EnumMember(Value = "power_automate")]
        PowerAutomate
    }

    public class TaskAssignedBodyInput
    {
        [JsonProperty("url", DefaultValueHandling = DefaultValueHandling.Include)]
        internal string NotificationUrl { get; set; } = "#{listCallbackUrl()}";

        [JsonProperty("event_types", DefaultValueHandling = DefaultValueHandling.Include)]
        internal string[] EventTypes { get; set; } = new string[]
        {
            "task.created",
            "task.assigned"
        };

        [JsonProperty("description", DefaultValueHandling = DefaultValueHandling.Include)]
        internal string Description { get; set; } = "Flow trigger: When a task is assigned";

        [JsonProperty("send_test_event", DefaultValueHandling = DefaultValueHandling.Include)]
        internal bool SendATestEvent { get; set; } = false;

        [JsonProperty("integration", DefaultValueHandling = DefaultValueHandling.Include)]
        public TriggerIntegration Integration { get; set; } = new TriggerIntegration();
    }

    public class TaskStatusChangedBodyInput
    {
        [JsonProperty("url", DefaultValueHandling = DefaultValueHandling.Include)]
        internal string NotificationUrl { get; set; } = "#{listCallbackUrl()}";

        [JsonProperty("event_types", DefaultValueHandling = DefaultValueHandling.Include)]
        internal string[] EventTypes { get; set; } = new string[]
        {
            "task.status_changed"
        };

        [JsonProperty("description", DefaultValueHandling = DefaultValueHandling.Include)]
        internal string Description { get; set; } = "Flow trigger: When a task status changes";

        [JsonProperty("send_test_event", DefaultValueHandling = DefaultValueHandling.Include)]
        internal bool SendATestEvent { get; set; } = false;

        [JsonProperty("integration", DefaultValueHandling = DefaultValueHandling.Include)]
        public TriggerIntegration Integration { get; set; } = new TriggerIntegration();
    }

    public class ReviewCompletedBodyInput
    {
        [JsonProperty("url", DefaultValueHandling = DefaultValueHandling.Include)]
        internal string NotificationUrl { get; set; } = "#{listCallbackUrl()}";

        [JsonProperty("event_types", DefaultValueHandling = DefaultValueHandling.Include)]
        internal string[] EventTypes { get; set; } = new string[]
        {
            "review.completed"
        };

        [JsonProperty("description", DefaultValueHandling = DefaultValueHandling.Include)]
        internal string Description { get; set; } = "Flow trigger: When a review is completed";

        [JsonProperty("send_test_event", DefaultValueHandling = DefaultValueHandling.Include)]
        internal bool SendATestEvent { get; set; } = false;

        [JsonProperty("integration", DefaultValueHandling = DefaultValueHandling.Include)]
        public TriggerIntegration Integration { get; set; } = new TriggerIntegration();
    }

    public class AgentWaitingForInputBodyInput
    {
        [JsonProperty("url", DefaultValueHandling = DefaultValueHandling.Include)]
        internal string NotificationUrl { get; set; } = "#{listCallbackUrl()}";

        [JsonProperty("event_types", DefaultValueHandling = DefaultValueHandling.Include)]
        internal string[] EventTypes { get; set; } = new string[]
        {
            "input_request.created"
        };

        [JsonProperty("description", DefaultValueHandling = DefaultValueHandling.Include)]
        internal string Description { get; set; } = "Flow trigger: When an agent is waiting for input";

        [JsonProperty("send_test_event", DefaultValueHandling = DefaultValueHandling.Include)]
        internal bool SendATestEvent { get; set; } = false;

        [JsonProperty("integration", DefaultValueHandling = DefaultValueHandling.Include)]
        public TriggerIntegration Integration { get; set; } = new TriggerIntegration();
    }

    public class AgentInputResolvedBodyInput
    {
        [JsonProperty("url", DefaultValueHandling = DefaultValueHandling.Include)]
        internal string NotificationUrl { get; set; } = "#{listCallbackUrl()}";

        [JsonProperty("event_types", DefaultValueHandling = DefaultValueHandling.Include)]
        internal string[] EventTypes { get; set; } = new string[]
        {
            "input_request.resolved"
        };

        [JsonProperty("description", DefaultValueHandling = DefaultValueHandling.Include)]
        internal string Description { get; set; } = "Flow trigger: When an agent input request is answered";

        [JsonProperty("send_test_event", DefaultValueHandling = DefaultValueHandling.Include)]
        internal bool SendATestEvent { get; set; } = false;

        [JsonProperty("integration", DefaultValueHandling = DefaultValueHandling.Include)]
        public TriggerIntegration Integration { get; set; } = new TriggerIntegration();
    }

    public class TaskCommentAddedBodyInput
    {
        [JsonProperty("url", DefaultValueHandling = DefaultValueHandling.Include)]
        internal string NotificationUrl { get; set; } = "#{listCallbackUrl()}";

        [JsonProperty("event_types", DefaultValueHandling = DefaultValueHandling.Include)]
        internal string[] EventTypes { get; set; } = new string[]
        {
            "task.comment_added"
        };

        [JsonProperty("description", DefaultValueHandling = DefaultValueHandling.Include)]
        internal string Description { get; set; } = "Flow trigger: When a task gets a comment";

        [JsonProperty("send_test_event", DefaultValueHandling = DefaultValueHandling.Include)]
        internal bool SendATestEvent { get; set; } = false;

        [JsonProperty("integration", DefaultValueHandling = DefaultValueHandling.Include)]
        public TriggerIntegration Integration { get; set; } = new TriggerIntegration();
    }

    public class RepositoryDocumentsAddedBodyInput
    {
        [JsonProperty("url", DefaultValueHandling = DefaultValueHandling.Include)]
        internal string NotificationUrl { get; set; } = "#{listCallbackUrl()}";

        [JsonProperty("event_types", DefaultValueHandling = DefaultValueHandling.Include)]
        internal string[] EventTypes { get; set; } = new string[]
        {
            "repository.documents_added"
        };

        [JsonProperty("description", DefaultValueHandling = DefaultValueHandling.Include)]
        internal string Description { get; set; } = "Flow trigger: When documents are added to a repository";

        [JsonProperty("send_test_event", DefaultValueHandling = DefaultValueHandling.Include)]
        internal bool SendATestEvent { get; set; } = false;

        [JsonProperty("integration", DefaultValueHandling = DefaultValueHandling.Include)]
        public TriggerIntegration Integration { get; set; } = new TriggerIntegration();
    }

    public class RepositoryIndexingCompletedBodyInput
    {
        [JsonProperty("url", DefaultValueHandling = DefaultValueHandling.Include)]
        internal string NotificationUrl { get; set; } = "#{listCallbackUrl()}";

        [JsonProperty("event_types", DefaultValueHandling = DefaultValueHandling.Include)]
        internal string[] EventTypes { get; set; } = new string[]
        {
            "repository.indexing_completed"
        };

        [JsonProperty("description", DefaultValueHandling = DefaultValueHandling.Include)]
        internal string Description { get; set; } = "Flow trigger: When a repository finishes indexing";

        [JsonProperty("send_test_event", DefaultValueHandling = DefaultValueHandling.Include)]
        internal bool SendATestEvent { get; set; } = false;

        [JsonProperty("integration", DefaultValueHandling = DefaultValueHandling.Include)]
        public TriggerIntegration Integration { get; set; } = new TriggerIntegration();
    }

    public class ReportRunCompletedBodyInput
    {
        [JsonProperty("url", DefaultValueHandling = DefaultValueHandling.Include)]
        internal string NotificationUrl { get; set; } = "#{listCallbackUrl()}";

        [JsonProperty("event_types", DefaultValueHandling = DefaultValueHandling.Include)]
        internal string[] EventTypes { get; set; } = new string[]
        {
            "report.run_completed"
        };

        [JsonProperty("description", DefaultValueHandling = DefaultValueHandling.Include)]
        internal string Description { get; set; } = "Flow trigger: When a report run finishes";

        [JsonProperty("send_test_event", DefaultValueHandling = DefaultValueHandling.Include)]
        internal bool SendATestEvent { get; set; } = false;

        [JsonProperty("integration", DefaultValueHandling = DefaultValueHandling.Include)]
        public TriggerIntegration Integration { get; set; } = new TriggerIntegration();
    }

    public class JobFinishedBodyInput
    {
        [JsonProperty("url", DefaultValueHandling = DefaultValueHandling.Include)]
        internal string NotificationUrl { get; set; } = "#{listCallbackUrl()}";

        [JsonProperty("event_types", DefaultValueHandling = DefaultValueHandling.Include)]
        internal string[] EventTypes { get; set; } = new string[]
        {
            "operation.succeeded",
            "operation.failed",
            "operation.cancelled"
        };

        [JsonProperty("description", DefaultValueHandling = DefaultValueHandling.Include)]
        internal string Description { get; set; } = "Flow trigger: When a job finishes";

        [JsonProperty("send_test_event", DefaultValueHandling = DefaultValueHandling.Include)]
        internal bool SendATestEvent { get; set; } = false;

        [JsonProperty("integration", DefaultValueHandling = DefaultValueHandling.Include)]
        public TriggerIntegration Integration { get; set; } = new TriggerIntegration();
    }

    public class AnyEventBodyInput
    {
        public AnyEventBodyInput(BodyInputEventsTypeItem[] events)
        {
            this.Events = events;
        }

        [JsonProperty("url", DefaultValueHandling = DefaultValueHandling.Include)]
        internal string NotificationUrl { get; set; } = "#{listCallbackUrl()}";

        [JsonProperty("event_types", DefaultValueHandling = DefaultValueHandling.Include)]
        public BodyInputEventsTypeItem[] Events { get; set; }

        [JsonProperty("description", DefaultValueHandling = DefaultValueHandling.Include)]
        internal string Description { get; set; } = "Flow trigger: When any Wordsmith event happens";

        [JsonProperty("send_test_event", DefaultValueHandling = DefaultValueHandling.Include)]
        internal bool SendATestEvent { get; set; } = false;

        [JsonProperty("integration", DefaultValueHandling = DefaultValueHandling.Include)]
        public TriggerIntegration Integration { get; set; } = new TriggerIntegration();
    }

    [Newtonsoft.Json.JsonConverter(typeof(Newtonsoft.Json.Converters.StringEnumConverter))]
    public enum BodyInputEventsTypeItem
    {
        [EnumMember(Value = "task.created")]
        TaskCreated,
        [EnumMember(Value = "task.assigned")]
        TaskAssigned,
        [EnumMember(Value = "task.status_changed")]
        TaskStatusChanged,
        [EnumMember(Value = "task.comment_added")]
        TaskCommentAdded,
        [EnumMember(Value = "review.completed")]
        ReviewCompleted,
        [EnumMember(Value = "input_request.created")]
        InputRequestCreated,
        [EnumMember(Value = "input_request.resolved")]
        InputRequestResolved,
        [EnumMember(Value = "repository.documents_added")]
        RepositoryDocumentsAdded,
        [EnumMember(Value = "repository.indexing_completed")]
        RepositoryIndexingCompleted,
        [EnumMember(Value = "report.run_completed")]
        ReportRunCompleted,
        [EnumMember(Value = "operation.succeeded")]
        OperationSucceeded,
        [EnumMember(Value = "operation.failed")]
        OperationFailed,
        [EnumMember(Value = "operation.cancelled")]
        OperationCancelled
    }
}

namespace Microsoft.Azure.Workflows.Sdk
{
    using Microsoft.Azure.Workflows.Sdk.Connectors.Wordsmith;

    public partial class WorkflowManagedActions
    {
        public WordsmithActions Wordsmith(string connectionId) => new WordsmithActions(connectionId);
    }

    public partial class WorkflowManagedTriggers
    {
        public WordsmithTriggers Wordsmith(string connectionId) => new WordsmithTriggers(connectionId);
    }
}