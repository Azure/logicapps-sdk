//------------------------------------------------------------
// Copyright (c) Microsoft Corporation.  All rights reserved.
//------------------------------------------------------------

namespace Microsoft.Azure.Workflows.Sdk.Connectors.Tomba
{
    using System.Linq.Expressions;
    using Microsoft.Azure.Workflows.Sdk.Expressions;
    using System.Runtime.Serialization;
    using Newtonsoft.Json;
    using Newtonsoft.Json.Linq;

    public class TombaActions([ConnectionName] string connectionId)
    {
        [ConnectorOperation(Type = ConnectorType.ApiManagement, ConnectorName = "tomba")]
        public IBodyWorkflowAction<DomainSearch, ApiConnectionActionConfiguration> DomainSearch(Expression<Func<string>> domain = null, Expression<Func<string>> company = null, Expression<Func<int>> page = null, Expression<Func<DomainSearchLimitInput>> limit = null, Expression<Func<string>> country = null, Expression<Func<string>> department = null, Expression<Func<TypeInput>> type = null, Expression<Func<bool>> enrichMobile = null, Expression<Func<string>> webhookUrl = null)
        {
            var __workflow_domain = WorkflowExpression.Compile(domain, nameof(domain), required: false);
            var __workflow_company = WorkflowExpression.Compile(company, nameof(company), required: false);
            var __workflow_page = WorkflowExpression.Compile(page, nameof(page), required: false);
            var __workflow_limit = WorkflowExpression.Compile(limit, nameof(limit), required: false);
            var __workflow_country = WorkflowExpression.Compile(country, nameof(country), required: false);
            var __workflow_department = WorkflowExpression.Compile(department, nameof(department), required: false);
            var __workflow_type = WorkflowExpression.Compile(type, nameof(type), required: false);
            var __workflow_enrichMobile = WorkflowExpression.Compile(enrichMobile, nameof(enrichMobile), required: false);
            var __workflow_webhookUrl = WorkflowExpression.Compile(webhookUrl, nameof(webhookUrl), required: false);
            return new DeferredBodyAction<DomainSearch, ApiConnectionActionConfiguration>(() =>
            {
                var apiCallPath = "/domain-search";
                var apiCallHttpMethod = "get";
                var callPayload = new ApiConnectionActionInput(apiCallPath, apiCallHttpMethod, connectionId);
                if (__workflow_domain != null)
                    callPayload.Queries["domain"] = ExpressionConverter.Convert(__workflow_domain);
                if (__workflow_company != null)
                    callPayload.Queries["company"] = ExpressionConverter.Convert(__workflow_company);
                callPayload.Queries["page"] = Convert.ToString(1);
                if (__workflow_page != null)
                    callPayload.Queries["page"] = ExpressionConverter.Convert(__workflow_page);
                callPayload.Queries["limit"] = Convert.ToString(10);
                if (__workflow_limit != null)
                    callPayload.Queries["limit"] = ExpressionConverter.Convert(__workflow_limit);
                if (__workflow_country != null)
                    callPayload.Queries["country"] = ExpressionConverter.Convert(__workflow_country);
                if (__workflow_department != null)
                    callPayload.Queries["department"] = ExpressionConverter.Convert(__workflow_department);
                callPayload.Queries["type"] = Convert.ToString("all");
                if (__workflow_type != null)
                    callPayload.Queries["type"] = ExpressionConverter.Convert(__workflow_type);
                callPayload.Queries["enrich_mobile"] = Convert.ToString(false);
                if (__workflow_enrichMobile != null)
                    callPayload.Queries["enrich_mobile"] = ExpressionConverter.Convert(__workflow_enrichMobile);
                if (__workflow_webhookUrl != null)
                    callPayload.Queries["webhook_url"] = ExpressionConverter.Convert(__workflow_webhookUrl);
                return new ApiConnectionAction<DomainSearch>(callPayload);
            });
        }

        [ConnectorOperation(Type = ConnectorType.ApiManagement, ConnectorName = "tomba")]
        public IBodyWorkflowAction<EmailFinder, ApiConnectionActionConfiguration> EmailFinder(Expression<Func<string>> domain = null, Expression<Func<string>> company = null, Expression<Func<string>> firstName = null, Expression<Func<string>> lastName = null, Expression<Func<string>> fullName = null, Expression<Func<bool>> enrichMobile = null, Expression<Func<string>> webhookUrl = null)
        {
            var __workflow_domain = WorkflowExpression.Compile(domain, nameof(domain), required: false);
            var __workflow_company = WorkflowExpression.Compile(company, nameof(company), required: false);
            var __workflow_firstName = WorkflowExpression.Compile(firstName, nameof(firstName), required: false);
            var __workflow_lastName = WorkflowExpression.Compile(lastName, nameof(lastName), required: false);
            var __workflow_fullName = WorkflowExpression.Compile(fullName, nameof(fullName), required: false);
            var __workflow_enrichMobile = WorkflowExpression.Compile(enrichMobile, nameof(enrichMobile), required: false);
            var __workflow_webhookUrl = WorkflowExpression.Compile(webhookUrl, nameof(webhookUrl), required: false);
            return new DeferredBodyAction<EmailFinder, ApiConnectionActionConfiguration>(() =>
            {
                var apiCallPath = "/email-finder";
                var apiCallHttpMethod = "get";
                var callPayload = new ApiConnectionActionInput(apiCallPath, apiCallHttpMethod, connectionId);
                if (__workflow_domain != null)
                    callPayload.Queries["domain"] = ExpressionConverter.Convert(__workflow_domain);
                if (__workflow_company != null)
                    callPayload.Queries["company"] = ExpressionConverter.Convert(__workflow_company);
                if (__workflow_firstName != null)
                    callPayload.Queries["first_name"] = ExpressionConverter.Convert(__workflow_firstName);
                if (__workflow_lastName != null)
                    callPayload.Queries["last_name"] = ExpressionConverter.Convert(__workflow_lastName);
                if (__workflow_fullName != null)
                    callPayload.Queries["full_name"] = ExpressionConverter.Convert(__workflow_fullName);
                callPayload.Queries["enrich_mobile"] = Convert.ToString(false);
                if (__workflow_enrichMobile != null)
                    callPayload.Queries["enrich_mobile"] = ExpressionConverter.Convert(__workflow_enrichMobile);
                if (__workflow_webhookUrl != null)
                    callPayload.Queries["webhook_url"] = ExpressionConverter.Convert(__workflow_webhookUrl);
                return new ApiConnectionAction<EmailFinder>(callPayload);
            });
        }

        [ConnectorOperation(Type = ConnectorType.ApiManagement, ConnectorName = "tomba")]
        public IBodyWorkflowAction<AuthorFinder, ApiConnectionActionConfiguration> AuthorFinder(Expression<Func<string>> url, Expression<Func<string>> webhookUrl = null)
        {
            var __workflow_url = WorkflowExpression.Compile(url, nameof(url), required: true);
            var __workflow_webhookUrl = WorkflowExpression.Compile(webhookUrl, nameof(webhookUrl), required: false);
            return new DeferredBodyAction<AuthorFinder, ApiConnectionActionConfiguration>(() =>
            {
                var apiCallPath = "/author-finder";
                var apiCallHttpMethod = "get";
                var callPayload = new ApiConnectionActionInput(apiCallPath, apiCallHttpMethod, connectionId);
                callPayload.Queries["url"] = ExpressionConverter.Convert(__workflow_url);
                if (__workflow_webhookUrl != null)
                    callPayload.Queries["webhook_url"] = ExpressionConverter.Convert(__workflow_webhookUrl);
                return new ApiConnectionAction<AuthorFinder>(callPayload);
            });
        }

        [ConnectorOperation(Type = ConnectorType.ApiManagement, ConnectorName = "tomba")]
        public IBodyWorkflowAction<LinkedinFinder, ApiConnectionActionConfiguration> LinkedinFinder(Expression<Func<string>> url, Expression<Func<bool>> enrichMobile = null, Expression<Func<string>> webhookUrl = null)
        {
            var __workflow_url = WorkflowExpression.Compile(url, nameof(url), required: true);
            var __workflow_enrichMobile = WorkflowExpression.Compile(enrichMobile, nameof(enrichMobile), required: false);
            var __workflow_webhookUrl = WorkflowExpression.Compile(webhookUrl, nameof(webhookUrl), required: false);
            return new DeferredBodyAction<LinkedinFinder, ApiConnectionActionConfiguration>(() =>
            {
                var apiCallPath = "/linkedin";
                var apiCallHttpMethod = "get";
                var callPayload = new ApiConnectionActionInput(apiCallPath, apiCallHttpMethod, connectionId);
                callPayload.Queries["url"] = ExpressionConverter.Convert(__workflow_url);
                callPayload.Queries["enrich_mobile"] = Convert.ToString(false);
                if (__workflow_enrichMobile != null)
                    callPayload.Queries["enrich_mobile"] = ExpressionConverter.Convert(__workflow_enrichMobile);
                if (__workflow_webhookUrl != null)
                    callPayload.Queries["webhook_url"] = ExpressionConverter.Convert(__workflow_webhookUrl);
                return new ApiConnectionAction<LinkedinFinder>(callPayload);
            });
        }

        [ConnectorOperation(Type = ConnectorType.ApiManagement, ConnectorName = "tomba")]
        public IBodyWorkflowAction<EmailCount, ApiConnectionActionConfiguration> EmailCount(Expression<Func<string>> domain, Expression<Func<TypeInput>> type = null)
        {
            var __workflow_domain = WorkflowExpression.Compile(domain, nameof(domain), required: true);
            var __workflow_type = WorkflowExpression.Compile(type, nameof(type), required: false);
            return new DeferredBodyAction<EmailCount, ApiConnectionActionConfiguration>(() =>
            {
                var apiCallPath = "/email-count";
                var apiCallHttpMethod = "get";
                var callPayload = new ApiConnectionActionInput(apiCallPath, apiCallHttpMethod, connectionId);
                callPayload.Queries["domain"] = ExpressionConverter.Convert(__workflow_domain);
                callPayload.Queries["type"] = Convert.ToString("all");
                if (__workflow_type != null)
                    callPayload.Queries["type"] = ExpressionConverter.Convert(__workflow_type);
                return new ApiConnectionAction<EmailCount>(callPayload);
            });
        }

        [ConnectorOperation(Type = ConnectorType.ApiManagement, ConnectorName = "tomba")]
        public IBodyWorkflowAction<EmailFormat, ApiConnectionActionConfiguration> EmailFormat(Expression<Func<string>> domain)
        {
            var __workflow_domain = WorkflowExpression.Compile(domain, nameof(domain), required: true);
            return new DeferredBodyAction<EmailFormat, ApiConnectionActionConfiguration>(() =>
            {
                var apiCallPath = "/email-format";
                var apiCallHttpMethod = "get";
                var callPayload = new ApiConnectionActionInput(apiCallPath, apiCallHttpMethod, connectionId);
                callPayload.Queries["domain"] = ExpressionConverter.Convert(__workflow_domain);
                return new ApiConnectionAction<EmailFormat>(callPayload);
            });
        }

        [ConnectorOperation(Type = ConnectorType.ApiManagement, ConnectorName = "tomba")]
        public IBodyWorkflowAction<EmailSources, ApiConnectionActionConfiguration> EmailSources(Expression<Func<string>> email)
        {
            var __workflow_email = WorkflowExpression.Compile(email, nameof(email), required: true);
            return new DeferredBodyAction<EmailSources, ApiConnectionActionConfiguration>(() =>
            {
                var apiCallPath = "/email-sources";
                var apiCallHttpMethod = "get";
                var callPayload = new ApiConnectionActionInput(apiCallPath, apiCallHttpMethod, connectionId);
                callPayload.Queries["email"] = ExpressionConverter.Convert(__workflow_email);
                return new ApiConnectionAction<EmailSources>(callPayload);
            });
        }

        [ConnectorOperation(Type = ConnectorType.ApiManagement, ConnectorName = "tomba")]
        public IBodyWorkflowAction<EmailVerifier, ApiConnectionActionConfiguration> EmailVerifier(Expression<Func<string>> email, Expression<Func<bool>> enrichMobile = null, Expression<Func<string>> webhookUrl = null)
        {
            var __workflow_email = WorkflowExpression.Compile(email, nameof(email), required: true);
            var __workflow_enrichMobile = WorkflowExpression.Compile(enrichMobile, nameof(enrichMobile), required: false);
            var __workflow_webhookUrl = WorkflowExpression.Compile(webhookUrl, nameof(webhookUrl), required: false);
            return new DeferredBodyAction<EmailVerifier, ApiConnectionActionConfiguration>(() =>
            {
                var apiCallPath = "/email-verifier";
                var apiCallHttpMethod = "get";
                var callPayload = new ApiConnectionActionInput(apiCallPath, apiCallHttpMethod, connectionId);
                callPayload.Queries["email"] = ExpressionConverter.Convert(__workflow_email);
                callPayload.Queries["enrich_mobile"] = Convert.ToString(false);
                if (__workflow_enrichMobile != null)
                    callPayload.Queries["enrich_mobile"] = ExpressionConverter.Convert(__workflow_enrichMobile);
                if (__workflow_webhookUrl != null)
                    callPayload.Queries["webhook_url"] = ExpressionConverter.Convert(__workflow_webhookUrl);
                return new ApiConnectionAction<EmailVerifier>(callPayload);
            });
        }

        [ConnectorOperation(Type = ConnectorType.ApiManagement, ConnectorName = "tomba")]
        public IBodyWorkflowAction<DomainStatusResponse, ApiConnectionActionConfiguration> DomainStatus(Expression<Func<string>> domain = null, Expression<Func<string>> email = null)
        {
            var __workflow_domain = WorkflowExpression.Compile(domain, nameof(domain), required: false);
            var __workflow_email = WorkflowExpression.Compile(email, nameof(email), required: false);
            return new DeferredBodyAction<DomainStatusResponse, ApiConnectionActionConfiguration>(() =>
            {
                var apiCallPath = "/domain-status";
                var apiCallHttpMethod = "get";
                var callPayload = new ApiConnectionActionInput(apiCallPath, apiCallHttpMethod, connectionId);
                if (__workflow_domain != null)
                    callPayload.Queries["domain"] = ExpressionConverter.Convert(__workflow_domain);
                if (__workflow_email != null)
                    callPayload.Queries["email"] = ExpressionConverter.Convert(__workflow_email);
                return new ApiConnectionAction<DomainStatusResponse>(callPayload);
            });
        }

        [ConnectorOperation(Type = ConnectorType.ApiManagement, ConnectorName = "tomba")]
        public IBodyWorkflowAction<EmailFinder, ApiConnectionActionConfiguration> EmailEnrichment(Expression<Func<string>> email, Expression<Func<bool>> enrichMobile = null, Expression<Func<string>> webhookUrl = null)
        {
            var __workflow_email = WorkflowExpression.Compile(email, nameof(email), required: true);
            var __workflow_enrichMobile = WorkflowExpression.Compile(enrichMobile, nameof(enrichMobile), required: false);
            var __workflow_webhookUrl = WorkflowExpression.Compile(webhookUrl, nameof(webhookUrl), required: false);
            return new DeferredBodyAction<EmailFinder, ApiConnectionActionConfiguration>(() =>
            {
                var apiCallPath = "/enrich";
                var apiCallHttpMethod = "get";
                var callPayload = new ApiConnectionActionInput(apiCallPath, apiCallHttpMethod, connectionId);
                callPayload.Queries["email"] = ExpressionConverter.Convert(__workflow_email);
                callPayload.Queries["enrich_mobile"] = Convert.ToString(false);
                if (__workflow_enrichMobile != null)
                    callPayload.Queries["enrich_mobile"] = ExpressionConverter.Convert(__workflow_enrichMobile);
                if (__workflow_webhookUrl != null)
                    callPayload.Queries["webhook_url"] = ExpressionConverter.Convert(__workflow_webhookUrl);
                return new ApiConnectionAction<EmailFinder>(callPayload);
            });
        }

        [ConnectorOperation(Type = ConnectorType.ApiManagement, ConnectorName = "tomba")]
        public IBodyWorkflowAction<PersonEnrichmentResponse, ApiConnectionActionConfiguration> PersonEnrichment(Expression<Func<string>> email, Expression<Func<string>> webhookUrl = null)
        {
            var __workflow_email = WorkflowExpression.Compile(email, nameof(email), required: true);
            var __workflow_webhookUrl = WorkflowExpression.Compile(webhookUrl, nameof(webhookUrl), required: false);
            return new DeferredBodyAction<PersonEnrichmentResponse, ApiConnectionActionConfiguration>(() =>
            {
                var apiCallPath = "/people/find";
                var apiCallHttpMethod = "get";
                var callPayload = new ApiConnectionActionInput(apiCallPath, apiCallHttpMethod, connectionId);
                callPayload.Queries["email"] = ExpressionConverter.Convert(__workflow_email);
                if (__workflow_webhookUrl != null)
                    callPayload.Queries["webhook_url"] = ExpressionConverter.Convert(__workflow_webhookUrl);
                return new ApiConnectionAction<PersonEnrichmentResponse>(callPayload);
            });
        }

        [ConnectorOperation(Type = ConnectorType.ApiManagement, ConnectorName = "tomba")]
        public IBodyWorkflowAction<CompanyEnrichmentResponse, ApiConnectionActionConfiguration> CompanyEnrichment(Expression<Func<string>> domain)
        {
            var __workflow_domain = WorkflowExpression.Compile(domain, nameof(domain), required: true);
            return new DeferredBodyAction<CompanyEnrichmentResponse, ApiConnectionActionConfiguration>(() =>
            {
                var apiCallPath = "/companies/find";
                var apiCallHttpMethod = "get";
                var callPayload = new ApiConnectionActionInput(apiCallPath, apiCallHttpMethod, connectionId);
                callPayload.Queries["domain"] = ExpressionConverter.Convert(__workflow_domain);
                return new ApiConnectionAction<CompanyEnrichmentResponse>(callPayload);
            });
        }

        [ConnectorOperation(Type = ConnectorType.ApiManagement, ConnectorName = "tomba")]
        public IBodyWorkflowAction<CombinedEnrichmentResponse, ApiConnectionActionConfiguration> CombinedEnrichment(Expression<Func<string>> email, Expression<Func<string>> webhookUrl = null)
        {
            var __workflow_email = WorkflowExpression.Compile(email, nameof(email), required: true);
            var __workflow_webhookUrl = WorkflowExpression.Compile(webhookUrl, nameof(webhookUrl), required: false);
            return new DeferredBodyAction<CombinedEnrichmentResponse, ApiConnectionActionConfiguration>(() =>
            {
                var apiCallPath = "/combined/find";
                var apiCallHttpMethod = "get";
                var callPayload = new ApiConnectionActionInput(apiCallPath, apiCallHttpMethod, connectionId);
                callPayload.Queries["email"] = ExpressionConverter.Convert(__workflow_email);
                if (__workflow_webhookUrl != null)
                    callPayload.Queries["webhook_url"] = ExpressionConverter.Convert(__workflow_webhookUrl);
                return new ApiConnectionAction<CombinedEnrichmentResponse>(callPayload);
            });
        }

        [ConnectorOperation(Type = ConnectorType.ApiManagement, ConnectorName = "tomba")]
        public IBodyWorkflowAction<PhoneFinder, ApiConnectionActionConfiguration> PhoneFinder(Expression<Func<string>> email = null, Expression<Func<string>> domain = null, Expression<Func<string>> linkedin = null, Expression<Func<string>> webhookUrl = null)
        {
            var __workflow_email = WorkflowExpression.Compile(email, nameof(email), required: false);
            var __workflow_domain = WorkflowExpression.Compile(domain, nameof(domain), required: false);
            var __workflow_linkedin = WorkflowExpression.Compile(linkedin, nameof(linkedin), required: false);
            var __workflow_webhookUrl = WorkflowExpression.Compile(webhookUrl, nameof(webhookUrl), required: false);
            return new DeferredBodyAction<PhoneFinder, ApiConnectionActionConfiguration>(() =>
            {
                var apiCallPath = "/phone-finder";
                var apiCallHttpMethod = "get";
                var callPayload = new ApiConnectionActionInput(apiCallPath, apiCallHttpMethod, connectionId);
                if (__workflow_email != null)
                    callPayload.Queries["email"] = ExpressionConverter.Convert(__workflow_email);
                if (__workflow_domain != null)
                    callPayload.Queries["domain"] = ExpressionConverter.Convert(__workflow_domain);
                if (__workflow_linkedin != null)
                    callPayload.Queries["linkedin"] = ExpressionConverter.Convert(__workflow_linkedin);
                if (__workflow_webhookUrl != null)
                    callPayload.Queries["webhook_url"] = ExpressionConverter.Convert(__workflow_webhookUrl);
                return new ApiConnectionAction<PhoneFinder>(callPayload);
            });
        }

        [ConnectorOperation(Type = ConnectorType.ApiManagement, ConnectorName = "tomba")]
        public IBodyWorkflowAction<PhoneValidator, ApiConnectionActionConfiguration> PhoneValidator(Expression<Func<string>> phone, Expression<Func<string>> countryCode = null)
        {
            var __workflow_phone = WorkflowExpression.Compile(phone, nameof(phone), required: true);
            var __workflow_countryCode = WorkflowExpression.Compile(countryCode, nameof(countryCode), required: false);
            return new DeferredBodyAction<PhoneValidator, ApiConnectionActionConfiguration>(() =>
            {
                var apiCallPath = "/phone-validator";
                var apiCallHttpMethod = "get";
                var callPayload = new ApiConnectionActionInput(apiCallPath, apiCallHttpMethod, connectionId);
                callPayload.Queries["phone"] = ExpressionConverter.Convert(__workflow_phone);
                if (__workflow_countryCode != null)
                    callPayload.Queries["country_code"] = ExpressionConverter.Convert(__workflow_countryCode);
                return new ApiConnectionAction<PhoneValidator>(callPayload);
            });
        }

        [ConnectorOperation(Type = ConnectorType.ApiManagement, ConnectorName = "tomba")]
        public IBodyWorkflowAction<RevealSearchResponse, ApiConnectionActionConfiguration> CompaniesSearch(Expression<Func<CompaniesSearchBodyInput>> body)
        {
            var __workflow_body = WorkflowExpression.Compile(body, nameof(body), required: true);
            return new DeferredBodyAction<RevealSearchResponse, ApiConnectionActionConfiguration>(() =>
            {
                var apiCallPath = "/reveal/search";
                var apiCallHttpMethod = "post";
                var callPayload = new ApiConnectionActionInput(apiCallPath, apiCallHttpMethod, connectionId);
                callPayload.Body = ExpressionConverter.ConvertO(__workflow_body);
                return new ApiConnectionAction<RevealSearchResponse>(callPayload);
            });
        }

        [ConnectorOperation(Type = ConnectorType.ApiManagement, ConnectorName = "tomba")]
        public IBodyWorkflowAction<DomainSimilar, ApiConnectionActionConfiguration> SimilarFinder(Expression<Func<string>> domain = null, Expression<Func<string>> company = null, Expression<Func<int>> page = null, Expression<Func<SimilarFinderLimitInput>> limit = null)
        {
            var __workflow_domain = WorkflowExpression.Compile(domain, nameof(domain), required: false);
            var __workflow_company = WorkflowExpression.Compile(company, nameof(company), required: false);
            var __workflow_page = WorkflowExpression.Compile(page, nameof(page), required: false);
            var __workflow_limit = WorkflowExpression.Compile(limit, nameof(limit), required: false);
            return new DeferredBodyAction<DomainSimilar, ApiConnectionActionConfiguration>(() =>
            {
                var apiCallPath = "/similar";
                var apiCallHttpMethod = "get";
                var callPayload = new ApiConnectionActionInput(apiCallPath, apiCallHttpMethod, connectionId);
                if (__workflow_domain != null)
                    callPayload.Queries["domain"] = ExpressionConverter.Convert(__workflow_domain);
                if (__workflow_company != null)
                    callPayload.Queries["company"] = ExpressionConverter.Convert(__workflow_company);
                callPayload.Queries["page"] = Convert.ToString(1);
                if (__workflow_page != null)
                    callPayload.Queries["page"] = ExpressionConverter.Convert(__workflow_page);
                callPayload.Queries["limit"] = Convert.ToString(10);
                if (__workflow_limit != null)
                    callPayload.Queries["limit"] = ExpressionConverter.Convert(__workflow_limit);
                return new ApiConnectionAction<DomainSimilar>(callPayload);
            });
        }

        [ConnectorOperation(Type = ConnectorType.ApiManagement, ConnectorName = "tomba")]
        public IBodyWorkflowAction<DomainTechnology, ApiConnectionActionConfiguration> TechnologyFinder(Expression<Func<string>> domain)
        {
            var __workflow_domain = WorkflowExpression.Compile(domain, nameof(domain), required: true);
            return new DeferredBodyAction<DomainTechnology, ApiConnectionActionConfiguration>(() =>
            {
                var apiCallPath = "/technology";
                var apiCallHttpMethod = "get";
                var callPayload = new ApiConnectionActionInput(apiCallPath, apiCallHttpMethod, connectionId);
                callPayload.Queries["domain"] = ExpressionConverter.Convert(__workflow_domain);
                return new ApiConnectionAction<DomainTechnology>(callPayload);
            });
        }

        [ConnectorOperation(Type = ConnectorType.ApiManagement, ConnectorName = "tomba")]
        public IBodyWorkflowAction<DomainSuggestionsResponse, ApiConnectionActionConfiguration> Autocomplete(Expression<Func<string>> query)
        {
            var __workflow_query = WorkflowExpression.Compile(query, nameof(query), required: true);
            return new DeferredBodyAction<DomainSuggestionsResponse, ApiConnectionActionConfiguration>(() =>
            {
                var apiCallPath = "/domain-suggestions";
                var apiCallHttpMethod = "get";
                var callPayload = new ApiConnectionActionInput(apiCallPath, apiCallHttpMethod, connectionId);
                callPayload.Queries["query"] = ExpressionConverter.Convert(__workflow_query);
                return new ApiConnectionAction<DomainSuggestionsResponse>(callPayload);
            });
        }

        [ConnectorOperation(Type = ConnectorType.ApiManagement, ConnectorName = "tomba")]
        public IBodyWorkflowAction<Location, ApiConnectionActionConfiguration> Location(Expression<Func<string>> domain)
        {
            var __workflow_domain = WorkflowExpression.Compile(domain, nameof(domain), required: true);
            return new DeferredBodyAction<Location, ApiConnectionActionConfiguration>(() =>
            {
                var apiCallPath = "/location";
                var apiCallHttpMethod = "get";
                var callPayload = new ApiConnectionActionInput(apiCallPath, apiCallHttpMethod, connectionId);
                callPayload.Queries["domain"] = ExpressionConverter.Convert(__workflow_domain);
                return new ApiConnectionAction<Location>(callPayload);
            });
        }

        [ConnectorOperation(Type = ConnectorType.ApiManagement, ConnectorName = "tomba")]
        public IBodyWorkflowAction<Usage, ApiConnectionActionConfiguration> UsageInfo(Expression<Func<ScopeInput>> scope = null, Expression<Func<int>> memberId = null, Expression<Func<DurationInput>> duration = null)
        {
            var __workflow_scope = WorkflowExpression.Compile(scope, nameof(scope), required: false);
            var __workflow_memberId = WorkflowExpression.Compile(memberId, nameof(memberId), required: false);
            var __workflow_duration = WorkflowExpression.Compile(duration, nameof(duration), required: false);
            return new DeferredBodyAction<Usage, ApiConnectionActionConfiguration>(() =>
            {
                var apiCallPath = "/usage";
                var apiCallHttpMethod = "get";
                var callPayload = new ApiConnectionActionInput(apiCallPath, apiCallHttpMethod, connectionId);
                callPayload.Queries["scope"] = Convert.ToString("user");
                if (__workflow_scope != null)
                    callPayload.Queries["scope"] = ExpressionConverter.Convert(__workflow_scope);
                if (__workflow_memberId != null)
                    callPayload.Queries["member_id"] = ExpressionConverter.Convert(__workflow_memberId);
                callPayload.Queries["duration"] = Convert.ToString(7);
                if (__workflow_duration != null)
                    callPayload.Queries["duration"] = ExpressionConverter.Convert(__workflow_duration);
                return new ApiConnectionAction<Usage>(callPayload);
            });
        }

        [ConnectorOperation(Type = ConnectorType.ApiManagement, ConnectorName = "tomba")]
        public IBodyWorkflowAction<GetLogsResponse, ApiConnectionActionConfiguration> GetLogs(Expression<Func<int>> page = null, Expression<Func<int>> limit = null, Expression<Func<DirectionInput>> direction = null, Expression<Func<int>> memberId = null, Expression<Func<string>> type = null, Expression<Func<string>> source = null, Expression<Func<CostInput>> cost = null, Expression<Func<int>> statusCode = null, Expression<Func<string>> httpMethod = null, Expression<Func<string>> ipAddress = null, Expression<Func<string>> start = null, Expression<Func<string>> end = null, Expression<Func<string>> q = null)
        {
            var __workflow_page = WorkflowExpression.Compile(page, nameof(page), required: false);
            var __workflow_limit = WorkflowExpression.Compile(limit, nameof(limit), required: false);
            var __workflow_direction = WorkflowExpression.Compile(direction, nameof(direction), required: false);
            var __workflow_memberId = WorkflowExpression.Compile(memberId, nameof(memberId), required: false);
            var __workflow_type = WorkflowExpression.Compile(type, nameof(type), required: false);
            var __workflow_source = WorkflowExpression.Compile(source, nameof(source), required: false);
            var __workflow_cost = WorkflowExpression.Compile(cost, nameof(cost), required: false);
            var __workflow_statusCode = WorkflowExpression.Compile(statusCode, nameof(statusCode), required: false);
            var __workflow_httpMethod = WorkflowExpression.Compile(httpMethod, nameof(httpMethod), required: false);
            var __workflow_ipAddress = WorkflowExpression.Compile(ipAddress, nameof(ipAddress), required: false);
            var __workflow_start = WorkflowExpression.Compile(start, nameof(start), required: false);
            var __workflow_end = WorkflowExpression.Compile(end, nameof(end), required: false);
            var __workflow_q = WorkflowExpression.Compile(q, nameof(q), required: false);
            return new DeferredBodyAction<GetLogsResponse, ApiConnectionActionConfiguration>(() =>
            {
                var apiCallPath = "/logs";
                var apiCallHttpMethod = "get";
                var callPayload = new ApiConnectionActionInput(apiCallPath, apiCallHttpMethod, connectionId);
                callPayload.Queries["page"] = Convert.ToString(1);
                if (__workflow_page != null)
                    callPayload.Queries["page"] = ExpressionConverter.Convert(__workflow_page);
                callPayload.Queries["limit"] = Convert.ToString(20);
                if (__workflow_limit != null)
                    callPayload.Queries["limit"] = ExpressionConverter.Convert(__workflow_limit);
                callPayload.Queries["direction"] = Convert.ToString("desc");
                if (__workflow_direction != null)
                    callPayload.Queries["direction"] = ExpressionConverter.Convert(__workflow_direction);
                if (__workflow_memberId != null)
                    callPayload.Queries["member_id"] = ExpressionConverter.Convert(__workflow_memberId);
                if (__workflow_type != null)
                    callPayload.Queries["type"] = ExpressionConverter.Convert(__workflow_type);
                if (__workflow_source != null)
                    callPayload.Queries["source"] = ExpressionConverter.Convert(__workflow_source);
                callPayload.Queries["cost"] = Convert.ToString("all");
                if (__workflow_cost != null)
                    callPayload.Queries["cost"] = ExpressionConverter.Convert(__workflow_cost);
                if (__workflow_statusCode != null)
                    callPayload.Queries["status_code"] = ExpressionConverter.Convert(__workflow_statusCode);
                if (__workflow_httpMethod != null)
                    callPayload.Queries["http_method"] = ExpressionConverter.Convert(__workflow_httpMethod);
                if (__workflow_ipAddress != null)
                    callPayload.Queries["ip_address"] = ExpressionConverter.Convert(__workflow_ipAddress);
                if (__workflow_start != null)
                    callPayload.Queries["start"] = ExpressionConverter.Convert(__workflow_start);
                if (__workflow_end != null)
                    callPayload.Queries["end"] = ExpressionConverter.Convert(__workflow_end);
                if (__workflow_q != null)
                    callPayload.Queries["q"] = ExpressionConverter.Convert(__workflow_q);
                return new ApiConnectionAction<GetLogsResponse>(callPayload);
            });
        }

        [ConnectorOperation(Type = ConnectorType.ApiManagement, ConnectorName = "tomba")]
        public IBodyWorkflowAction<ListLeadsResponse, ApiConnectionActionConfiguration> ListLeads(Expression<Func<int>> page = null, Expression<Func<int>> limit = null, Expression<Func<int>> list = null, Expression<Func<SortInput>> sort = null, Expression<Func<DirectionInput>> direction = null)
        {
            var __workflow_page = WorkflowExpression.Compile(page, nameof(page), required: false);
            var __workflow_limit = WorkflowExpression.Compile(limit, nameof(limit), required: false);
            var __workflow_list = WorkflowExpression.Compile(list, nameof(list), required: false);
            var __workflow_sort = WorkflowExpression.Compile(sort, nameof(sort), required: false);
            var __workflow_direction = WorkflowExpression.Compile(direction, nameof(direction), required: false);
            return new DeferredBodyAction<ListLeadsResponse, ApiConnectionActionConfiguration>(() =>
            {
                var apiCallPath = "/leads";
                var apiCallHttpMethod = "get";
                var callPayload = new ApiConnectionActionInput(apiCallPath, apiCallHttpMethod, connectionId);
                callPayload.Queries["page"] = Convert.ToString(1);
                if (__workflow_page != null)
                    callPayload.Queries["page"] = ExpressionConverter.Convert(__workflow_page);
                callPayload.Queries["limit"] = Convert.ToString(10);
                if (__workflow_limit != null)
                    callPayload.Queries["limit"] = ExpressionConverter.Convert(__workflow_limit);
                if (__workflow_list != null)
                    callPayload.Queries["list"] = ExpressionConverter.Convert(__workflow_list);
                callPayload.Queries["sort"] = Convert.ToString("created_at");
                if (__workflow_sort != null)
                    callPayload.Queries["sort"] = ExpressionConverter.Convert(__workflow_sort);
                callPayload.Queries["direction"] = Convert.ToString("desc");
                if (__workflow_direction != null)
                    callPayload.Queries["direction"] = ExpressionConverter.Convert(__workflow_direction);
                return new ApiConnectionAction<ListLeadsResponse>(callPayload);
            });
        }

        [ConnectorOperation(Type = ConnectorType.ApiManagement, ConnectorName = "tomba")]
        public IBodyWorkflowAction<CreateLeadResponse, ApiConnectionActionConfiguration> CreateLead(Expression<Func<CreateLeadBodyInput>> body)
        {
            var __workflow_body = WorkflowExpression.Compile(body, nameof(body), required: true);
            return new DeferredBodyAction<CreateLeadResponse, ApiConnectionActionConfiguration>(() =>
            {
                var apiCallPath = "/leads";
                var apiCallHttpMethod = "post";
                var callPayload = new ApiConnectionActionInput(apiCallPath, apiCallHttpMethod, connectionId);
                callPayload.Body = ExpressionConverter.ConvertO(__workflow_body);
                return new ApiConnectionAction<CreateLeadResponse>(callPayload);
            });
        }

        [ConnectorOperation(Type = ConnectorType.ApiManagement, ConnectorName = "tomba")]
        public IBodyWorkflowAction<FlagListResponse, ApiConnectionActionConfiguration> ListFlags(Expression<Func<int>> page = null, Expression<Func<int>> limit = null, Expression<Func<DirectionInput>> direction = null)
        {
            var __workflow_page = WorkflowExpression.Compile(page, nameof(page), required: false);
            var __workflow_limit = WorkflowExpression.Compile(limit, nameof(limit), required: false);
            var __workflow_direction = WorkflowExpression.Compile(direction, nameof(direction), required: false);
            return new DeferredBodyAction<FlagListResponse, ApiConnectionActionConfiguration>(() =>
            {
                var apiCallPath = "/flag";
                var apiCallHttpMethod = "get";
                var callPayload = new ApiConnectionActionInput(apiCallPath, apiCallHttpMethod, connectionId);
                callPayload.Queries["page"] = Convert.ToString(1);
                if (__workflow_page != null)
                    callPayload.Queries["page"] = ExpressionConverter.Convert(__workflow_page);
                callPayload.Queries["limit"] = Convert.ToString(10);
                if (__workflow_limit != null)
                    callPayload.Queries["limit"] = ExpressionConverter.Convert(__workflow_limit);
                callPayload.Queries["direction"] = Convert.ToString("desc");
                if (__workflow_direction != null)
                    callPayload.Queries["direction"] = ExpressionConverter.Convert(__workflow_direction);
                return new ApiConnectionAction<FlagListResponse>(callPayload);
            });
        }

        [ConnectorOperation(Type = ConnectorType.ApiManagement, ConnectorName = "tomba")]
        public IBodyWorkflowAction<FlagResponse, ApiConnectionActionConfiguration> CreateFlag(Expression<Func<CreateFlagBodyInput>> body)
        {
            var __workflow_body = WorkflowExpression.Compile(body, nameof(body), required: true);
            return new DeferredBodyAction<FlagResponse, ApiConnectionActionConfiguration>(() =>
            {
                var apiCallPath = "/flag";
                var apiCallHttpMethod = "post";
                var callPayload = new ApiConnectionActionInput(apiCallPath, apiCallHttpMethod, connectionId);
                callPayload.Body = ExpressionConverter.ConvertO(__workflow_body);
                return new ApiConnectionAction<FlagResponse>(callPayload);
            });
        }
    }

    public class TombaTriggers([ConnectionName] string connectionId)
    {
    }

    public class DomainSearch
    {
        [JsonProperty("data")]
        public DomainSearchDataType Data { get; set; }

        [JsonProperty("meta")]
        public DomainSearchMetaType Meta { get; set; }
    }

    public class DomainSearchDataType
    {
        [JsonProperty("organization")]
        public DomainSearchDataTypeOrganizationType Organization { get; set; }

        [JsonProperty("emails")]
        public DomainSearchDataTypeEmailsTypeItem[] Emails { get; set; }
    }

    public class DomainSearchDataTypeOrganizationType
    {
        [JsonProperty("website_url")]
        public string WebsiteUrl { get; set; }

        [JsonProperty("organization")]
        public string Organization { get; set; }

        [JsonProperty("location")]
        public DomainSearchDataTypeOrganizationTypeLocationType Location { get; set; }

        [JsonProperty("social_links")]
        public DomainSearchDataTypeOrganizationTypeSocialLinksType SocialLinks { get; set; }

        [JsonProperty("disposable")]
        public bool Disposable { get; set; }

        [JsonProperty("webmail")]
        public bool Webmail { get; set; }

        [JsonProperty("phone_number")]
        public bool PhoneNumber { get; set; }

        [JsonProperty("industries")]
        public string Industries { get; set; }

        [JsonProperty("founded")]
        public string Founded { get; set; }

        [JsonProperty("company_size")]
        public string CompanySize { get; set; }

        [JsonProperty("company_type")]
        public string CompanyType { get; set; }

        [JsonProperty("revenue")]
        public string Revenue { get; set; }

        [JsonProperty("accept_all")]
        public bool AcceptAll { get; set; }

        [JsonProperty("description")]
        public string Description { get; set; }

        [JsonProperty("pattern")]
        public string Pattern { get; set; }

        [JsonProperty("total_similar")]
        public int TotalSimilar { get; set; }

        [JsonProperty("keywords")]
        public string[] Keywords { get; set; }

        [JsonProperty("ranking")]
        public int Ranking { get; set; }

        [JsonProperty("whois")]
        public DomainSearchDataTypeOrganizationTypeWhoisType Whois { get; set; }

        [JsonProperty("last_updated")]
        public string LastUpdated { get; set; }
    }

    public class DomainSearchDataTypeOrganizationTypeLocationType
    {
        [JsonProperty("country")]
        public string Country { get; set; }

        [JsonProperty("city")]
        public string City { get; set; }

        [JsonProperty("state")]
        public string State { get; set; }

        [JsonProperty("street_address")]
        public string StreetAddress { get; set; }

        [JsonProperty("postal_code")]
        public string PostalCode { get; set; }
    }

    public class DomainSearchDataTypeOrganizationTypeSocialLinksType
    {
        [JsonProperty("twitter_url")]
        public string TwitterUrl { get; set; }

        [JsonProperty("facebook_url")]
        public string FacebookUrl { get; set; }

        [JsonProperty("linkedin_url")]
        public string LinkedinUrl { get; set; }

        [JsonProperty("instagram_url")]
        public string InstagramUrl { get; set; }

        [JsonProperty("github_url")]
        public string GithubUrl { get; set; }

        [JsonProperty("youtube_url")]
        public string YoutubeUrl { get; set; }

        [JsonProperty("pinterest_url")]
        public string PinterestUrl { get; set; }

        [JsonProperty("tiktok_url")]
        public string TiktokUrl { get; set; }
    }

    public class DomainSearchDataTypeOrganizationTypeWhoisType
    {
        [JsonProperty("registrar_name")]
        public string RegistrarName { get; set; }

        [JsonProperty("created_date")]
        public string CreatedDate { get; set; }

        [JsonProperty("referral_url")]
        public string ReferralUrl { get; set; }
    }

    public class DomainSearchDataTypeEmailsTypeItem
    {
        [JsonProperty("email")]
        public string Email { get; set; }

        [JsonProperty("first_name")]
        public string FirstName { get; set; }

        [JsonProperty("last_name")]
        public string LastName { get; set; }

        [JsonProperty("full_name")]
        public string FullName { get; set; }

        [JsonProperty("gender")]
        public string Gender { get; set; }

        [JsonProperty("phone_number")]
        public bool PhoneNumber { get; set; }

        [JsonProperty("type")]
        public string Type { get; set; }

        [JsonProperty("country")]
        public string Country { get; set; }

        [JsonProperty("position")]
        public string Position { get; set; }

        [JsonProperty("department")]
        public string Department { get; set; }

        [JsonProperty("seniority")]
        public string Seniority { get; set; }

        [JsonProperty("twitter")]
        public string Twitter { get; set; }

        [JsonProperty("linkedin")]
        public string Linkedin { get; set; }

        [JsonProperty("score")]
        public int Score { get; set; }

        [JsonProperty("verification")]
        public FinderVerification Verification { get; set; }

        [JsonProperty("phone_data")]
        public PhoneData[] PhoneData { get; set; }

        [JsonProperty("sources")]
        public EmailSource[] Sources { get; set; }
    }

    public class FinderVerification
    {
        [JsonProperty("date")]
        public string Date { get; set; }

        [JsonProperty("status")]
        public string Status { get; set; }
    }

    public class PhoneData
    {
        [JsonProperty("email")]
        public string Email { get; set; }

        [JsonProperty("domain")]
        public string Domain { get; set; }

        [JsonProperty("linkedin")]
        public string Linkedin { get; set; }

        [JsonProperty("valid")]
        public bool Valid { get; set; }

        [JsonProperty("local_format")]
        public string LocalFormat { get; set; }

        [JsonProperty("intl_format")]
        public string IntlFormat { get; set; }

        [JsonProperty("e164_format")]
        public string E164Format { get; set; }

        [JsonProperty("rfc3966_format")]
        public string Rfc3966Format { get; set; }

        [JsonProperty("country_code")]
        public string CountryCode { get; set; }

        [JsonProperty("line_type")]
        public string LineType { get; set; }

        [JsonProperty("carrier")]
        public string Carrier { get; set; }

        [JsonProperty("region")]
        public PhoneDataRegionType Region { get; set; }

        [JsonProperty("timezones")]
        public string[] Timezones { get; set; }
    }

    public class PhoneDataRegionType
    {
        [JsonProperty("name")]
        public string Name { get; set; }

        [JsonProperty("code")]
        public string Code { get; set; }
    }

    public class EmailSource
    {
        [JsonProperty("uri")]
        public string Uri { get; set; }

        [JsonProperty("website_url")]
        public string WebsiteUrl { get; set; }

        [JsonProperty("extracted_on")]
        public string ExtractedOn { get; set; }

        [JsonProperty("last_seen_on")]
        public string LastSeenOn { get; set; }

        [JsonProperty("still_on_page")]
        public bool StillOnPage { get; set; }
    }

    public class DomainSearchMetaType
    {
        [JsonProperty("total")]
        public int Total { get; set; }

        [JsonProperty("pageSize")]
        public int PageSize { get; set; }

        [JsonProperty("current")]
        public int Current { get; set; }

        [JsonProperty("total_pages")]
        public int TotalPages { get; set; }

        [JsonProperty("params")]
        public DomainSearchMetaTypeParamsType Params { get; set; }
    }

    public class DomainSearchMetaTypeParamsType
    {
        [JsonProperty("domain")]
        public string Domain { get; set; }

        [JsonProperty("company")]
        public string Company { get; set; }

        [JsonProperty("page")]
        public int Page { get; set; }

        [JsonProperty("limit")]
        public int Limit { get; set; }

        [JsonProperty("department")]
        public string Department { get; set; }

        [JsonProperty("country")]
        public string Country { get; set; }

        [JsonProperty("type")]
        public string Type { get; set; }

        [JsonProperty("live")]
        public bool Live { get; set; }

        [JsonProperty("enrich_mobile")]
        public bool EnrichMobile { get; set; }

        [JsonProperty("webhook_url")]
        public string WebhookUrl { get; set; }
    }

    public enum DomainSearchLimitInput
    {
        _1 = 1,
        _5 = 5,
        _10 = 10,
        _20 = 20,
        _50 = 50,
        _100 = 100,
        _150 = 150,
        _200 = 200,
        _250 = 250,
        _300 = 300,
        _350 = 350,
        _400 = 400,
        _450 = 450,
        _500 = 500,
        _5000 = 5000
    }

    [Newtonsoft.Json.JsonConverter(typeof(Newtonsoft.Json.Converters.StringEnumConverter))]
    public enum TypeInput
    {
        [EnumMember(Value = "all")]
        All,
        [EnumMember(Value = "personal")]
        Personal,
        [EnumMember(Value = "generic")]
        Generic
    }

    public class EmailFinder
    {
        [JsonProperty("data")]
        public EmailFinderDataType Data { get; set; }
    }

    public class EmailFinderDataType
    {
        [JsonProperty("email")]
        public string Email { get; set; }

        [JsonProperty("first_name")]
        public string FirstName { get; set; }

        [JsonProperty("last_name")]
        public string LastName { get; set; }

        [JsonProperty("full_name")]
        public string FullName { get; set; }

        [JsonProperty("website_url")]
        public string WebsiteUrl { get; set; }

        [JsonProperty("company")]
        public string Company { get; set; }

        [JsonProperty("pattern")]
        public string Pattern { get; set; }

        [JsonProperty("department")]
        public string Department { get; set; }

        [JsonProperty("type")]
        public string Type { get; set; }

        [JsonProperty("position")]
        public string Position { get; set; }

        [JsonProperty("country")]
        public string Country { get; set; }

        [JsonProperty("gender")]
        public string Gender { get; set; }

        [JsonProperty("twitter")]
        public string Twitter { get; set; }

        [JsonProperty("linkedin")]
        public string Linkedin { get; set; }

        [JsonProperty("score")]
        public int Score { get; set; }

        [JsonProperty("accept_all")]
        public bool AcceptAll { get; set; }

        [JsonProperty("phone_number")]
        public bool PhoneNumber { get; set; }

        [JsonProperty("disposable")]
        public bool Disposable { get; set; }

        [JsonProperty("webmail")]
        public bool Webmail { get; set; }

        [JsonProperty("verification")]
        public FinderVerification Verification { get; set; }

        [JsonProperty("sources")]
        public EmailSource[] Sources { get; set; }

        [JsonProperty("phone_data")]
        public PhoneData[] PhoneData { get; set; }
    }

    public class AuthorFinder
    {
        [JsonProperty("data")]
        public AuthorFinderDataType Data { get; set; }
    }

    public class AuthorFinderDataType
    {
        [JsonProperty("email")]
        public string Email { get; set; }

        [JsonProperty("first_name")]
        public string FirstName { get; set; }

        [JsonProperty("last_name")]
        public string LastName { get; set; }

        [JsonProperty("full_name")]
        public string FullName { get; set; }

        [JsonProperty("website_url")]
        public string WebsiteUrl { get; set; }

        [JsonProperty("company")]
        public string Company { get; set; }

        [JsonProperty("pattern")]
        public string Pattern { get; set; }

        [JsonProperty("department")]
        public string Department { get; set; }

        [JsonProperty("type")]
        public string Type { get; set; }

        [JsonProperty("position")]
        public string Position { get; set; }

        [JsonProperty("country")]
        public string Country { get; set; }

        [JsonProperty("gender")]
        public string Gender { get; set; }

        [JsonProperty("twitter")]
        public string Twitter { get; set; }

        [JsonProperty("linkedin")]
        public string Linkedin { get; set; }

        [JsonProperty("score")]
        public int Score { get; set; }

        [JsonProperty("accept_all")]
        public bool AcceptAll { get; set; }

        [JsonProperty("phone_number")]
        public bool PhoneNumber { get; set; }

        [JsonProperty("verification")]
        public FinderVerification Verification { get; set; }

        [JsonProperty("sources")]
        public EmailSource[] Sources { get; set; }

        [JsonProperty("info")]
        public AuthorInfo Info { get; set; }
    }

    public class AuthorInfo
    {
        [JsonProperty("url")]
        public string Url { get; set; }

        [JsonProperty("title")]
        public string Title { get; set; }

        [JsonProperty("og_image")]
        public string OgImage { get; set; }

        [JsonProperty("description")]
        public string Description { get; set; }

        [JsonProperty("article_domain")]
        public string ArticleDomain { get; set; }

        [JsonProperty("publisher_name")]
        public string PublisherName { get; set; }

        [JsonProperty("publish_date")]
        public string PublishDate { get; set; }

        [JsonProperty("candidates")]
        public AuthorInfoCandidatesTypeItem[] Candidates { get; set; }
    }

    public class AuthorInfoCandidatesTypeItem
    {
        [JsonProperty("full_name")]
        public string FullName { get; set; }

        [JsonProperty("first_name")]
        public string FirstName { get; set; }

        [JsonProperty("last_name")]
        public string LastName { get; set; }

        [JsonProperty("email")]
        public string Email { get; set; }

        [JsonProperty("image")]
        public string Image { get; set; }

        [JsonProperty("gravatar")]
        public bool Gravatar { get; set; }

        [JsonProperty("linkedin")]
        public string Linkedin { get; set; }

        [JsonProperty("twitter")]
        public string Twitter { get; set; }

        [JsonProperty("facebook")]
        public string Facebook { get; set; }

        [JsonProperty("github")]
        public string Github { get; set; }

        [JsonProperty("instagram")]
        public string Instagram { get; set; }

        [JsonProperty("youtube")]
        public string Youtube { get; set; }

        [JsonProperty("mastodon")]
        public string Mastodon { get; set; }

        [JsonProperty("bluesky")]
        public string Bluesky { get; set; }

        [JsonProperty("author_url")]
        public string AuthorUrl { get; set; }

        [JsonProperty("website")]
        public string Website { get; set; }

        [JsonProperty("job_title")]
        public string JobTitle { get; set; }

        [JsonProperty("bio")]
        public string Bio { get; set; }

        [JsonProperty("sources")]
        public string[] Sources { get; set; }

        [JsonProperty("name_confidence")]
        public double NameConfidence { get; set; }

        [JsonProperty("score")]
        public double Score { get; set; }

        [JsonProperty("count")]
        public int Count { get; set; }
    }

    public class LinkedinFinder
    {
        [JsonProperty("data")]
        public LinkedinFinderDataType Data { get; set; }
    }

    public class LinkedinFinderDataType
    {
        [JsonProperty("email")]
        public string Email { get; set; }

        [JsonProperty("first_name")]
        public string FirstName { get; set; }

        [JsonProperty("last_name")]
        public string LastName { get; set; }

        [JsonProperty("full_name")]
        public string FullName { get; set; }

        [JsonProperty("website_url")]
        public string WebsiteUrl { get; set; }

        [JsonProperty("company")]
        public string Company { get; set; }

        [JsonProperty("pattern")]
        public string Pattern { get; set; }

        [JsonProperty("department")]
        public string Department { get; set; }

        [JsonProperty("type")]
        public string Type { get; set; }

        [JsonProperty("position")]
        public string Position { get; set; }

        [JsonProperty("country")]
        public string Country { get; set; }

        [JsonProperty("gender")]
        public string Gender { get; set; }

        [JsonProperty("twitter")]
        public string Twitter { get; set; }

        [JsonProperty("linkedin")]
        public string Linkedin { get; set; }

        [JsonProperty("score")]
        public int Score { get; set; }

        [JsonProperty("accept_all")]
        public bool AcceptAll { get; set; }

        [JsonProperty("phone_number")]
        public bool PhoneNumber { get; set; }

        [JsonProperty("webmail")]
        public bool Webmail { get; set; }

        [JsonProperty("verification")]
        public FinderVerification Verification { get; set; }

        [JsonProperty("sources")]
        public EmailSource[] Sources { get; set; }

        [JsonProperty("phone_data")]
        public PhoneData[] PhoneData { get; set; }
    }

    public class EmailCount
    {
        [JsonProperty("data")]
        public EmailCountDataType Data { get; set; }

        [JsonProperty("website_id")]
        public int WebsiteId { get; set; }
    }

    public class EmailCountDataType
    {
        [JsonProperty("total")]
        public int Total { get; set; }

        [JsonProperty("personal_emails")]
        public int PersonalEmails { get; set; }

        [JsonProperty("generic_emails")]
        public int GenericEmails { get; set; }

        [JsonProperty("department")]
        public EmailCountDataTypeDepartmentType Department { get; set; }

        [JsonProperty("seniority")]
        public EmailCountDataTypeSeniorityType Seniority { get; set; }
    }

    public class EmailCountDataTypeDepartmentType
    {
        [JsonProperty("engineering")]
        public int Engineering { get; set; }

        [JsonProperty("finance")]
        public int Finance { get; set; }

        [JsonProperty("hr")]
        public int Hr { get; set; }

        [JsonProperty("it")]
        public int It { get; set; }

        [JsonProperty("marketing")]
        public int Marketing { get; set; }

        [JsonProperty("operations")]
        public int Operations { get; set; }

        [JsonProperty("management")]
        public int Management { get; set; }

        [JsonProperty("sales")]
        public int Sales { get; set; }

        [JsonProperty("legal")]
        public int Legal { get; set; }

        [JsonProperty("support")]
        public int Support { get; set; }

        [JsonProperty("communication")]
        public int Communication { get; set; }

        [JsonProperty("executive")]
        public int Executive { get; set; }

        [JsonProperty("accounting")]
        public int Accounting { get; set; }

        [JsonProperty("administrative")]
        public int Administrative { get; set; }

        [JsonProperty("diversity")]
        public int Diversity { get; set; }

        [JsonProperty("facilities")]
        public int Facilities { get; set; }

        [JsonProperty("pr")]
        public int Pr { get; set; }

        [JsonProperty("security")]
        public int Security { get; set; }

        [JsonProperty("software")]
        public int Software { get; set; }

        [JsonProperty("warehouse")]
        public int Warehouse { get; set; }

        [JsonProperty("healthcare")]
        public int Healthcare { get; set; }

        [JsonProperty("education")]
        public int Education { get; set; }
    }

    public class EmailCountDataTypeSeniorityType
    {
        [JsonProperty("junior")]
        public int Junior { get; set; }

        [JsonProperty("senior")]
        public int Senior { get; set; }

        [JsonProperty("executive")]
        public int Executive { get; set; }
    }

    public class EmailFormat
    {
        [JsonProperty("data")]
        public EmailFormatDataTypeItem[] Data { get; set; }
    }

    public class EmailFormatDataTypeItem
    {
        [JsonProperty("format")]
        public string Format { get; set; }

        [JsonProperty("percentage")]
        public int Percentage { get; set; }
    }

    public class EmailSources
    {
        [JsonProperty("data")]
        public EmailSource[] Data { get; set; }

        [JsonProperty("email")]
        public string Email { get; set; }
    }

    public class EmailVerifier
    {
        [JsonProperty("data")]
        public EmailVerifierDataType Data { get; set; }
    }

    public class EmailVerifierDataType
    {
        [JsonProperty("email")]
        public EmailVerifierDataTypeEmailType Email { get; set; }

        [JsonProperty("sources")]
        public EmailSource[] Sources { get; set; }

        [JsonProperty("phone_data")]
        public PhoneData[] PhoneData { get; set; }
    }

    public class EmailVerifierDataTypeEmailType
    {
        [JsonProperty("email")]
        public string Email { get; set; }

        [JsonProperty("result")]
        public string Result { get; set; }

        [JsonProperty("status")]
        public string Status { get; set; }

        [JsonProperty("score")]
        public int Score { get; set; }

        [JsonProperty("smtp_provider")]
        public string SmtpProvider { get; set; }

        [JsonProperty("mx")]
        public EmailVerifierDataTypeEmailTypeMxType Mx { get; set; }

        [JsonProperty("mx_check")]
        public bool MxCheck { get; set; }

        [JsonProperty("smtp_server")]
        public bool SmtpServer { get; set; }

        [JsonProperty("smtp_check")]
        public bool SmtpCheck { get; set; }

        [JsonProperty("accept_all")]
        public bool AcceptAll { get; set; }

        [JsonProperty("greylisted")]
        public bool Greylisted { get; set; }

        [JsonProperty("block")]
        public bool Block { get; set; }

        [JsonProperty("gibberish")]
        public bool Gibberish { get; set; }

        [JsonProperty("disposable")]
        public bool Disposable { get; set; }

        [JsonProperty("webmail")]
        public bool Webmail { get; set; }

        [JsonProperty("phone_number")]
        public bool PhoneNumber { get; set; }

        [JsonProperty("regex")]
        public bool Regex { get; set; }

        [JsonProperty("whois")]
        public EmailVerifierDataTypeEmailTypeWhoisType Whois { get; set; }
    }

    public class EmailVerifierDataTypeEmailTypeMxType
    {
        [JsonProperty("records")]
        public string[] Records { get; set; }
    }

    public class EmailVerifierDataTypeEmailTypeWhoisType
    {
        [JsonProperty("registrar_name")]
        public string RegistrarName { get; set; }

        [JsonProperty("referral_url")]
        public string ReferralUrl { get; set; }

        [JsonProperty("created_date")]
        public string CreatedDate { get; set; }
    }

    public class DomainStatusResponse
    {
        [JsonProperty("domain")]
        public string Domain { get; set; }

        [JsonProperty("email")]
        public string Email { get; set; }

        [JsonProperty("webmail")]
        public bool Webmail { get; set; }

        [JsonProperty("disposable")]
        public bool Disposable { get; set; }
    }

    public class PersonEnrichmentResponse
    {
        [JsonProperty("data")]
        public EnrichmentPersonData Data { get; set; }

        [JsonProperty("meta")]
        public PersonEnrichmentResponseMetaType Meta { get; set; }

        [JsonProperty("errors")]
        public PersonEnrichmentResponseErrorsType Errors { get; set; }
    }

    public class EnrichmentPersonData
    {
        [JsonProperty("name")]
        public EnrichmentPersonDataNameType Name { get; set; }

        [JsonProperty("email")]
        public string Email { get; set; }

        [JsonProperty("location")]
        public string Location { get; set; }

        [JsonProperty("gender")]
        public string Gender { get; set; }

        [JsonProperty("timeZone")]
        public string TimeZone { get; set; }

        [JsonProperty("utcOffset")]
        public int UtcOffset { get; set; }

        [JsonProperty("geo")]
        public EnrichmentPersonDataGeoType Geo { get; set; }

        [JsonProperty("bio")]
        public string Bio { get; set; }

        [JsonProperty("site")]
        public string Site { get; set; }

        [JsonProperty("avatar")]
        public string Avatar { get; set; }

        [JsonProperty("employment")]
        public EnrichmentPersonDataEmploymentType Employment { get; set; }

        [JsonProperty("facebook")]
        public EnrichmentPersonDataFacebookType Facebook { get; set; }

        [JsonProperty("github")]
        public EnrichmentPersonDataGithubType Github { get; set; }

        [JsonProperty("twitter")]
        public EnrichmentPersonDataTwitterType Twitter { get; set; }

        [JsonProperty("linkedin")]
        public EnrichmentPersonDataLinkedinType Linkedin { get; set; }

        [JsonProperty("gravatar")]
        public EnrichmentPersonDataGravatarType Gravatar { get; set; }

        [JsonProperty("verification")]
        public FinderVerification Verification { get; set; }

        [JsonProperty("phone")]
        public bool Phone { get; set; }

        [JsonProperty("fuzzy")]
        public bool Fuzzy { get; set; }

        [JsonProperty("emailProvider")]
        public string EmailProvider { get; set; }

        [JsonProperty("indexedAt")]
        public string IndexedAt { get; set; }

        [JsonProperty("activeAt")]
        public string ActiveAt { get; set; }

        [JsonProperty("inactiveAt")]
        public string InactiveAt { get; set; }
    }

    public class EnrichmentPersonDataNameType
    {
        [JsonProperty("fullName")]
        public string FullName { get; set; }

        [JsonProperty("givenName")]
        public string GivenName { get; set; }

        [JsonProperty("familyName")]
        public string FamilyName { get; set; }
    }

    public class EnrichmentPersonDataGeoType
    {
        [JsonProperty("city")]
        public string City { get; set; }

        [JsonProperty("state")]
        public string State { get; set; }

        [JsonProperty("stateCode")]
        public string StateCode { get; set; }

        [JsonProperty("country")]
        public string Country { get; set; }

        [JsonProperty("countryCode")]
        public string CountryCode { get; set; }

        [JsonProperty("lat")]
        public double Lat { get; set; }

        [JsonProperty("lng")]
        public double Lng { get; set; }
    }

    public class EnrichmentPersonDataEmploymentType
    {
        [JsonProperty("domain")]
        public string Domain { get; set; }

        [JsonProperty("name")]
        public string Name { get; set; }

        [JsonProperty("title")]
        public string Title { get; set; }

        [JsonProperty("role")]
        public string Role { get; set; }

        [JsonProperty("subRole")]
        public string SubRole { get; set; }

        [JsonProperty("seniority")]
        public string Seniority { get; set; }
    }

    public class EnrichmentPersonDataFacebookType
    {
        [JsonProperty("handle")]
        public string Handle { get; set; }
    }

    public class EnrichmentPersonDataGithubType
    {
        [JsonProperty("handle")]
        public string Handle { get; set; }

        [JsonProperty("id")]
        public string Id { get; set; }

        [JsonProperty("avatar")]
        public string Avatar { get; set; }

        [JsonProperty("company")]
        public string Company { get; set; }

        [JsonProperty("blog")]
        public string Blog { get; set; }

        [JsonProperty("followers")]
        public string Followers { get; set; }

        [JsonProperty("following")]
        public string Following { get; set; }
    }

    public class EnrichmentPersonDataTwitterType
    {
        [JsonProperty("handle")]
        public string Handle { get; set; }

        [JsonProperty("id")]
        public string Id { get; set; }

        [JsonProperty("bio")]
        public string Bio { get; set; }

        [JsonProperty("followers")]
        public string Followers { get; set; }

        [JsonProperty("following")]
        public string Following { get; set; }

        [JsonProperty("statuses")]
        public string Statuses { get; set; }

        [JsonProperty("favorites")]
        public string Favorites { get; set; }

        [JsonProperty("location")]
        public string Location { get; set; }

        [JsonProperty("site")]
        public string Site { get; set; }

        [JsonProperty("avatar")]
        public string Avatar { get; set; }
    }

    public class EnrichmentPersonDataLinkedinType
    {
        [JsonProperty("handle")]
        public string Handle { get; set; }
    }

    public class EnrichmentPersonDataGravatarType
    {
        [JsonProperty("handle")]
        public string Handle { get; set; }

        [JsonProperty("urls")]
        public string[] Urls { get; set; }

        [JsonProperty("avatar")]
        public string Avatar { get; set; }

        [JsonProperty("avatars")]
        public string[] Avatars { get; set; }
    }

    public class PersonEnrichmentResponseMetaType
    {
        [JsonProperty("email")]
        public string Email { get; set; }
    }

    public class PersonEnrichmentResponseErrorsType
    {
        [JsonProperty("type")]
        public string Type { get; set; }

        [JsonProperty("message")]
        public string Message { get; set; }

        [JsonProperty("code")]
        public int Code { get; set; }
    }

    public class CompanyEnrichmentResponse
    {
        [JsonProperty("data")]
        public EnrichmentCompanyData Data { get; set; }

        [JsonProperty("meta")]
        public CompanyEnrichmentResponseMetaType Meta { get; set; }

        [JsonProperty("errors")]
        public CompanyEnrichmentResponseErrorsType Errors { get; set; }
    }

    public class EnrichmentCompanyData
    {
        [JsonProperty("name")]
        public string Name { get; set; }

        [JsonProperty("legalName")]
        public string LegalName { get; set; }

        [JsonProperty("domain")]
        public string Domain { get; set; }

        [JsonProperty("domainAliases")]
        public string[] DomainAliases { get; set; }

        [JsonProperty("site")]
        public EnrichmentCompanyDataSiteType Site { get; set; }

        [JsonProperty("category")]
        public EnrichmentCompanyDataCategoryType Category { get; set; }

        [JsonProperty("tags")]
        public string[] Tags { get; set; }

        [JsonProperty("description")]
        public string Description { get; set; }

        [JsonProperty("foundedYear")]
        public string FoundedYear { get; set; }

        [JsonProperty("location")]
        public string Location { get; set; }

        [JsonProperty("timeZone")]
        public string TimeZone { get; set; }

        [JsonProperty("utcOffset")]
        public int UtcOffset { get; set; }

        [JsonProperty("geo")]
        public EnrichmentCompanyDataGeoType Geo { get; set; }

        [JsonProperty("logo")]
        public string Logo { get; set; }

        [JsonProperty("facebook")]
        public EnrichmentCompanyDataFacebookType Facebook { get; set; }

        [JsonProperty("linkedin")]
        public EnrichmentCompanyDataLinkedinType Linkedin { get; set; }

        [JsonProperty("twitter")]
        public EnrichmentCompanyDataTwitterType Twitter { get; set; }

        [JsonProperty("whois")]
        public EnrichmentCompanyDataWhoisType Whois { get; set; }

        [JsonProperty("emailProvider")]
        public string EmailProvider { get; set; }

        [JsonProperty("type")]
        public string Type { get; set; }

        [JsonProperty("ticker")]
        public string Ticker { get; set; }

        [JsonProperty("identifiers")]
        public EnrichmentCompanyDataIdentifiersType Identifiers { get; set; }

        [JsonProperty("metrics")]
        public EnrichmentCompanyDataMetricsType Metrics { get; set; }

        [JsonProperty("indexedAt")]
        public string IndexedAt { get; set; }

        [JsonProperty("tech")]
        public string[] Tech { get; set; }

        [JsonProperty("techCategories")]
        public string[] TechCategories { get; set; }

        [JsonProperty("parent")]
        public EnrichmentCompanyDataParentType Parent { get; set; }

        [JsonProperty("ultimateParent")]
        public EnrichmentCompanyDataUltimateParentType UltimateParent { get; set; }
    }

    public class EnrichmentCompanyDataSiteType
    {
        [JsonProperty("phoneNumbers")]
        public string[] PhoneNumbers { get; set; }

        [JsonProperty("emailAddresses")]
        public string[] EmailAddresses { get; set; }
    }

    public class EnrichmentCompanyDataCategoryType
    {
        [JsonProperty("sector")]
        public string Sector { get; set; }

        [JsonProperty("industryGroup")]
        public string IndustryGroup { get; set; }

        [JsonProperty("industry")]
        public string Industry { get; set; }

        [JsonProperty("subIndustry")]
        public string SubIndustry { get; set; }

        [JsonProperty("sicCode")]
        public string SicCode { get; set; }

        [JsonProperty("sic4Codes")]
        public string[] Sic4Codes { get; set; }

        [JsonProperty("naicsCode")]
        public string NaicsCode { get; set; }

        [JsonProperty("naics6Codes")]
        public string[] Naics6Codes { get; set; }

        [JsonProperty("naics6Codes2022")]
        public string[] Naics6Codes2022 { get; set; }
    }

    public class EnrichmentCompanyDataGeoType
    {
        [JsonProperty("streetNumber")]
        public string StreetNumber { get; set; }

        [JsonProperty("streetName")]
        public string StreetName { get; set; }

        [JsonProperty("subPremise")]
        public string SubPremise { get; set; }

        [JsonProperty("streetAddress")]
        public string StreetAddress { get; set; }

        [JsonProperty("city")]
        public string City { get; set; }

        [JsonProperty("postalCode")]
        public string PostalCode { get; set; }

        [JsonProperty("state")]
        public string State { get; set; }

        [JsonProperty("stateCode")]
        public string StateCode { get; set; }

        [JsonProperty("country")]
        public string Country { get; set; }

        [JsonProperty("countryCode")]
        public string CountryCode { get; set; }

        [JsonProperty("lat")]
        public double Lat { get; set; }

        [JsonProperty("lng")]
        public double Lng { get; set; }
    }

    public class EnrichmentCompanyDataFacebookType
    {
        [JsonProperty("handle")]
        public string Handle { get; set; }

        [JsonProperty("likes")]
        public string Likes { get; set; }
    }

    public class EnrichmentCompanyDataLinkedinType
    {
        [JsonProperty("handle")]
        public string Handle { get; set; }
    }

    public class EnrichmentCompanyDataTwitterType
    {
        [JsonProperty("handle")]
        public string Handle { get; set; }

        [JsonProperty("id")]
        public string Id { get; set; }

        [JsonProperty("bio")]
        public string Bio { get; set; }

        [JsonProperty("followers")]
        public string Followers { get; set; }

        [JsonProperty("following")]
        public string Following { get; set; }

        [JsonProperty("location")]
        public string Location { get; set; }

        [JsonProperty("site")]
        public string Site { get; set; }

        [JsonProperty("avatar")]
        public string Avatar { get; set; }
    }

    public class EnrichmentCompanyDataWhoisType
    {
        [JsonProperty("registrar_name")]
        public string RegistrarName { get; set; }

        [JsonProperty("created_date")]
        public string CreatedDate { get; set; }

        [JsonProperty("referral_url")]
        public string ReferralUrl { get; set; }
    }

    public class EnrichmentCompanyDataIdentifiersType
    {
        [JsonProperty("usEIN")]
        public string UsEin { get; set; }
    }

    public class EnrichmentCompanyDataMetricsType
    {
        [JsonProperty("alexaUsRank")]
        public string AlexaUsRank { get; set; }

        [JsonProperty("alexaGlobalRank")]
        public string AlexaGlobalRank { get; set; }

        [JsonProperty("trafficRank")]
        public string TrafficRank { get; set; }

        [JsonProperty("employees")]
        public string Employees { get; set; }

        [JsonProperty("marketCap")]
        public string MarketCap { get; set; }

        [JsonProperty("raised")]
        public string Raised { get; set; }

        [JsonProperty("annualRevenue")]
        public string AnnualRevenue { get; set; }

        [JsonProperty("estimatedAnnualRevenue")]
        public string EstimatedAnnualRevenue { get; set; }

        [JsonProperty("fiscalYearEnd")]
        public string FiscalYearEnd { get; set; }
    }

    public class EnrichmentCompanyDataParentType
    {
        [JsonProperty("domain")]
        public string Domain { get; set; }
    }

    public class EnrichmentCompanyDataUltimateParentType
    {
        [JsonProperty("domain")]
        public string Domain { get; set; }
    }

    public class CompanyEnrichmentResponseMetaType
    {
        [JsonProperty("domain")]
        public string Domain { get; set; }
    }

    public class CompanyEnrichmentResponseErrorsType
    {
        [JsonProperty("type")]
        public string Type { get; set; }

        [JsonProperty("message")]
        public string Message { get; set; }

        [JsonProperty("code")]
        public int Code { get; set; }
    }

    public class CombinedEnrichmentResponse
    {
        [JsonProperty("data")]
        public CombinedEnrichmentResponseDataType Data { get; set; }

        [JsonProperty("meta")]
        public CombinedEnrichmentResponseMetaType Meta { get; set; }

        [JsonProperty("errors")]
        public CombinedEnrichmentResponseErrorsType Errors { get; set; }
    }

    public class CombinedEnrichmentResponseDataType
    {
        [JsonProperty("person")]
        public EnrichmentPersonData Person { get; set; }

        [JsonProperty("company")]
        public EnrichmentCompanyData Company { get; set; }
    }

    public class CombinedEnrichmentResponseMetaType
    {
        [JsonProperty("email")]
        public string Email { get; set; }
    }

    public class CombinedEnrichmentResponseErrorsType
    {
        [JsonProperty("type")]
        public string Type { get; set; }

        [JsonProperty("message")]
        public string Message { get; set; }

        [JsonProperty("code")]
        public int Code { get; set; }
    }

    public class PhoneFinder
    {
        [JsonProperty("email")]
        public string Email { get; set; }

        [JsonProperty("domain")]
        public string Domain { get; set; }

        [JsonProperty("linkedin")]
        public string Linkedin { get; set; }

        [JsonProperty("data")]
        public PhoneFinderDataType Data { get; set; }
    }

    public class PhoneFinderDataType
    {
        [JsonProperty("email")]
        public string Email { get; set; }

        [JsonProperty("domain")]
        public string Domain { get; set; }

        [JsonProperty("linkedin")]
        public string Linkedin { get; set; }

        [JsonProperty("valid")]
        public bool Valid { get; set; }

        [JsonProperty("local_format")]
        public string LocalFormat { get; set; }

        [JsonProperty("intl_format")]
        public string IntlFormat { get; set; }

        [JsonProperty("e164_format")]
        public string E164Format { get; set; }

        [JsonProperty("rfc3966_format")]
        public string Rfc3966Format { get; set; }

        [JsonProperty("country_code")]
        public string CountryCode { get; set; }

        [JsonProperty("line_type")]
        public string LineType { get; set; }

        [JsonProperty("carrier")]
        public string Carrier { get; set; }

        [JsonProperty("region")]
        public PhoneFinderDataTypeRegionType Region { get; set; }

        [JsonProperty("timezones")]
        public string[] Timezones { get; set; }
    }

    public class PhoneFinderDataTypeRegionType
    {
        [JsonProperty("name")]
        public string Name { get; set; }

        [JsonProperty("code")]
        public string Code { get; set; }
    }

    public class PhoneValidator
    {
        [JsonProperty("phone")]
        public string Phone { get; set; }

        [JsonProperty("data")]
        public PhoneValidatorDataType Data { get; set; }
    }

    public class PhoneValidatorDataType
    {
        [JsonProperty("email")]
        public string Email { get; set; }

        [JsonProperty("domain")]
        public string Domain { get; set; }

        [JsonProperty("linkedin")]
        public string Linkedin { get; set; }

        [JsonProperty("valid")]
        public bool Valid { get; set; }

        [JsonProperty("local_format")]
        public string LocalFormat { get; set; }

        [JsonProperty("intl_format")]
        public string IntlFormat { get; set; }

        [JsonProperty("e164_format")]
        public string E164Format { get; set; }

        [JsonProperty("rfc3966_format")]
        public string Rfc3966Format { get; set; }

        [JsonProperty("country_code")]
        public string CountryCode { get; set; }

        [JsonProperty("line_type")]
        public string LineType { get; set; }

        [JsonProperty("carrier")]
        public string Carrier { get; set; }

        [JsonProperty("region")]
        public PhoneValidatorDataTypeRegionType Region { get; set; }

        [JsonProperty("timezones")]
        public string[] Timezones { get; set; }
    }

    public class PhoneValidatorDataTypeRegionType
    {
        [JsonProperty("name")]
        public string Name { get; set; }

        [JsonProperty("code")]
        public string Code { get; set; }
    }

    public class RevealSearchResponse
    {
        [JsonProperty("success")]
        public bool Success { get; set; }

        [JsonProperty("data")]
        public RevealData Data { get; set; }

        [JsonProperty("meta")]
        public RevealMeta Meta { get; set; }
    }

    public class RevealData
    {
        [JsonProperty("companies")]
        public Company[] Companies { get; set; }
    }

    public class Company
    {
        [JsonProperty("name")]
        public string Name { get; set; }

        [JsonProperty("description")]
        public string Description { get; set; }

        [JsonProperty("country")]
        public string Country { get; set; }

        [JsonProperty("state")]
        public string State { get; set; }

        [JsonProperty("city")]
        public string City { get; set; }

        [JsonProperty("street_address")]
        public string StreetAddress { get; set; }

        [JsonProperty("postal_code")]
        public string PostalCode { get; set; }

        [JsonProperty("industry")]
        public string Industry { get; set; }

        [JsonProperty("company_size")]
        public string CompanySize { get; set; }

        [JsonProperty("type")]
        public string Type { get; set; }

        [JsonProperty("founded")]
        public string Founded { get; set; }

        [JsonProperty("website_url")]
        public string WebsiteUrl { get; set; }

        [JsonProperty("total_emails")]
        public int TotalEmails { get; set; }

        [JsonProperty("revenue")]
        public string Revenue { get; set; }

        [JsonProperty("phone_number")]
        public bool PhoneNumber { get; set; }

        [JsonProperty("linkedin_url")]
        public string LinkedinUrl { get; set; }

        [JsonProperty("facebook_url")]
        public string FacebookUrl { get; set; }

        [JsonProperty("twitter_url")]
        public string TwitterUrl { get; set; }

        [JsonProperty("total_similar")]
        public int TotalSimilar { get; set; }
    }

    public class RevealMeta
    {
        [JsonProperty("total")]
        public int Total { get; set; }

        [JsonProperty("page")]
        public int Page { get; set; }

        [JsonProperty("limit")]
        public int Limit { get; set; }

        [JsonProperty("pages")]
        public int Pages { get; set; }

        [JsonProperty("filters")]
        public RevealMetaFiltersType Filters { get; set; }
    }

    public class RevealMetaFiltersType
    {
        [JsonProperty("company")]
        public RevealMetaFiltersTypeCompanyType Company { get; set; }

        [JsonProperty("location_country")]
        public RevealMetaFiltersTypeLocationCountryType LocationCountry { get; set; }

        [JsonProperty("location_city")]
        public RevealMetaFiltersTypeLocationCityType LocationCity { get; set; }

        [JsonProperty("location_state")]
        public RevealMetaFiltersTypeLocationStateType LocationState { get; set; }

        [JsonProperty("industry")]
        public RevealMetaFiltersTypeIndustryType Industry { get; set; }

        [JsonProperty("size")]
        public RevealMetaFiltersTypeSizeType Size { get; set; }

        [JsonProperty("type")]
        public RevealMetaFiltersTypeTypeType Type { get; set; }

        [JsonProperty("keywords")]
        public RevealMetaFiltersTypeKeywordsType Keywords { get; set; }

        [JsonProperty("founded")]
        public RevealMetaFiltersTypeFoundedType Founded { get; set; }

        [JsonProperty("technologies")]
        public RevealMetaFiltersTypeTechnologiesType Technologies { get; set; }

        [JsonProperty("similar")]
        public RevealMetaFiltersTypeSimilarType Similar { get; set; }

        [JsonProperty("revenue")]
        public RevealMetaFiltersTypeRevenueType Revenue { get; set; }

        [JsonProperty("sic")]
        public RevealMetaFiltersTypeSicType Sic { get; set; }

        [JsonProperty("naics")]
        public RevealMetaFiltersTypeNaicsType Naics { get; set; }
    }

    public class RevealMetaFiltersTypeCompanyType
    {
        [JsonProperty("include")]
        public string[] Include { get; set; }

        [JsonProperty("exclude")]
        public string[] Exclude { get; set; }
    }

    public class RevealMetaFiltersTypeLocationCountryType
    {
        [JsonProperty("include")]
        public string[] Include { get; set; }

        [JsonProperty("exclude")]
        public string[] Exclude { get; set; }
    }

    public class RevealMetaFiltersTypeLocationCityType
    {
        [JsonProperty("include")]
        public string[] Include { get; set; }

        [JsonProperty("exclude")]
        public string[] Exclude { get; set; }
    }

    public class RevealMetaFiltersTypeLocationStateType
    {
        [JsonProperty("include")]
        public string[] Include { get; set; }

        [JsonProperty("exclude")]
        public string[] Exclude { get; set; }
    }

    public class RevealMetaFiltersTypeIndustryType
    {
        [JsonProperty("include")]
        public string[] Include { get; set; }

        [JsonProperty("exclude")]
        public string[] Exclude { get; set; }
    }

    public class RevealMetaFiltersTypeSizeType
    {
        [JsonProperty("include")]
        public string[] Include { get; set; }

        [JsonProperty("exclude")]
        public string[] Exclude { get; set; }
    }

    public class RevealMetaFiltersTypeTypeType
    {
        [JsonProperty("include")]
        public string[] Include { get; set; }

        [JsonProperty("exclude")]
        public string[] Exclude { get; set; }
    }

    public class RevealMetaFiltersTypeKeywordsType
    {
        [JsonProperty("include")]
        public string[] Include { get; set; }

        [JsonProperty("exclude")]
        public string[] Exclude { get; set; }
    }

    public class RevealMetaFiltersTypeFoundedType
    {
        [JsonProperty("include")]
        public string[] Include { get; set; }

        [JsonProperty("exclude")]
        public string[] Exclude { get; set; }
    }

    public class RevealMetaFiltersTypeTechnologiesType
    {
        [JsonProperty("include")]
        public string[] Include { get; set; }

        [JsonProperty("exclude")]
        public string[] Exclude { get; set; }
    }

    public class RevealMetaFiltersTypeSimilarType
    {
        [JsonProperty("include")]
        public string[] Include { get; set; }

        [JsonProperty("exclude")]
        public string[] Exclude { get; set; }
    }

    public class RevealMetaFiltersTypeRevenueType
    {
        [JsonProperty("include")]
        public string[] Include { get; set; }

        [JsonProperty("exclude")]
        public string[] Exclude { get; set; }
    }

    public class RevealMetaFiltersTypeSicType
    {
        [JsonProperty("include")]
        public string[] Include { get; set; }

        [JsonProperty("exclude")]
        public string[] Exclude { get; set; }
    }

    public class RevealMetaFiltersTypeNaicsType
    {
        [JsonProperty("include")]
        public string[] Include { get; set; }

        [JsonProperty("exclude")]
        public string[] Exclude { get; set; }
    }

    public class CompaniesSearchBodyInput
    {
        [JsonProperty("query")]
        public string Query { get; set; }

        [JsonProperty("filters")]
        public BodyInputFiltersType Filters { get; set; }

        [JsonProperty("page", DefaultValueHandling = DefaultValueHandling.Include)]
        public int? Page { get; set; } = 1;
    }

    public class BodyInputFiltersType
    {
        [JsonProperty("company")]
        public BodyInputFiltersTypeCompanyType Company { get; set; }

        [JsonProperty("location_country")]
        public BodyInputFiltersTypeLocationCountryType LocationCountry { get; set; }

        [JsonProperty("location_city")]
        public BodyInputFiltersTypeLocationCityType LocationCity { get; set; }

        [JsonProperty("location_state")]
        public BodyInputFiltersTypeLocationStateType LocationState { get; set; }

        [JsonProperty("industry")]
        public BodyInputFiltersTypeIndustryType Industry { get; set; }

        [JsonProperty("size")]
        public BodyInputFiltersTypeSizeType Size { get; set; }

        [JsonProperty("type")]
        public BodyInputFiltersTypeTypeType Type { get; set; }

        [JsonProperty("keywords")]
        public BodyInputFiltersTypeKeywordsType Keywords { get; set; }

        [JsonProperty("founded")]
        public BodyInputFiltersTypeFoundedType Founded { get; set; }

        [JsonProperty("technologies")]
        public BodyInputFiltersTypeTechnologiesType Technologies { get; set; }

        [JsonProperty("similar")]
        public BodyInputFiltersTypeSimilarType Similar { get; set; }

        [JsonProperty("revenue")]
        public BodyInputFiltersTypeRevenueType Revenue { get; set; }

        [JsonProperty("sic")]
        public BodyInputFiltersTypeSicType Sic { get; set; }

        [JsonProperty("naics")]
        public BodyInputFiltersTypeNaicsType Naics { get; set; }
    }

    public class BodyInputFiltersTypeCompanyType
    {
        [JsonProperty("include")]
        public string[] Include { get; set; }

        [JsonProperty("exclude")]
        public string[] Exclude { get; set; }
    }

    public class BodyInputFiltersTypeLocationCountryType
    {
        [JsonProperty("include")]
        public string[] Include { get; set; }

        [JsonProperty("exclude")]
        public string[] Exclude { get; set; }
    }

    public class BodyInputFiltersTypeLocationCityType
    {
        [JsonProperty("include")]
        public string[] Include { get; set; }

        [JsonProperty("exclude")]
        public string[] Exclude { get; set; }
    }

    public class BodyInputFiltersTypeLocationStateType
    {
        [JsonProperty("include")]
        public string[] Include { get; set; }

        [JsonProperty("exclude")]
        public string[] Exclude { get; set; }
    }

    public class BodyInputFiltersTypeIndustryType
    {
        [JsonProperty("include")]
        public string[] Include { get; set; }

        [JsonProperty("exclude")]
        public string[] Exclude { get; set; }
    }

    public class BodyInputFiltersTypeSizeType
    {
        [JsonProperty("include")]
        public string[] Include { get; set; }

        [JsonProperty("exclude")]
        public string[] Exclude { get; set; }
    }

    public class BodyInputFiltersTypeTypeType
    {
        [JsonProperty("include")]
        public string[] Include { get; set; }

        [JsonProperty("exclude")]
        public string[] Exclude { get; set; }
    }

    public class BodyInputFiltersTypeKeywordsType
    {
        [JsonProperty("include")]
        public string[] Include { get; set; }

        [JsonProperty("exclude")]
        public string[] Exclude { get; set; }
    }

    public class BodyInputFiltersTypeFoundedType
    {
        [JsonProperty("include")]
        public string[] Include { get; set; }

        [JsonProperty("exclude")]
        public string[] Exclude { get; set; }
    }

    public class BodyInputFiltersTypeTechnologiesType
    {
        [JsonProperty("include")]
        public string[] Include { get; set; }

        [JsonProperty("exclude")]
        public string[] Exclude { get; set; }
    }

    public class BodyInputFiltersTypeSimilarType
    {
        [JsonProperty("include")]
        public string[] Include { get; set; }

        [JsonProperty("exclude")]
        public string[] Exclude { get; set; }
    }

    public class BodyInputFiltersTypeRevenueType
    {
        [JsonProperty("include")]
        public string[] Include { get; set; }

        [JsonProperty("exclude")]
        public string[] Exclude { get; set; }
    }

    public class BodyInputFiltersTypeSicType
    {
        [JsonProperty("include")]
        public string[] Include { get; set; }

        [JsonProperty("exclude")]
        public string[] Exclude { get; set; }
    }

    public class BodyInputFiltersTypeNaicsType
    {
        [JsonProperty("include")]
        public string[] Include { get; set; }

        [JsonProperty("exclude")]
        public string[] Exclude { get; set; }
    }

    public class DomainSimilar
    {
        [JsonProperty("data")]
        public DomainSimilarDataTypeItem[] Data { get; set; }

        [JsonProperty("meta")]
        public DomainSimilarMetaType Meta { get; set; }
    }

    public class DomainSimilarDataTypeItem
    {
        [JsonProperty("website_url")]
        public string WebsiteUrl { get; set; }

        [JsonProperty("name")]
        public string Name { get; set; }

        [JsonProperty("industries")]
        public string Industries { get; set; }
    }

    public class DomainSimilarMetaType
    {
        [JsonProperty("total")]
        public int Total { get; set; }

        [JsonProperty("pageSize")]
        public int PageSize { get; set; }

        [JsonProperty("current")]
        public int Current { get; set; }

        [JsonProperty("total_pages")]
        public int TotalPages { get; set; }

        [JsonProperty("params")]
        public DomainSimilarMetaTypeParamsType Params { get; set; }
    }

    public class DomainSimilarMetaTypeParamsType
    {
        [JsonProperty("domain")]
        public string Domain { get; set; }

        [JsonProperty("company")]
        public string Company { get; set; }

        [JsonProperty("page")]
        public int Page { get; set; }

        [JsonProperty("limit")]
        public int Limit { get; set; }

        [JsonProperty("department")]
        public string Department { get; set; }

        [JsonProperty("country")]
        public string Country { get; set; }

        [JsonProperty("type")]
        public string Type { get; set; }

        [JsonProperty("live")]
        public bool Live { get; set; }

        [JsonProperty("enrich_mobile")]
        public bool EnrichMobile { get; set; }

        [JsonProperty("webhook_url")]
        public string WebhookUrl { get; set; }
    }

    public enum SimilarFinderLimitInput
    {
        _10 = 10,
        _20 = 20,
        _50 = 50,
        _100 = 100,
        _150 = 150,
        _200 = 200,
        _250 = 250
    }

    public class DomainTechnology
    {
        [JsonProperty("domain")]
        public string Domain { get; set; }

        [JsonProperty("data")]
        public DomainTechnologyDataTypeItem[] Data { get; set; }
    }

    public class DomainTechnologyDataTypeItem
    {
        [JsonProperty("slug")]
        public string Slug { get; set; }

        [JsonProperty("name")]
        public string Name { get; set; }

        [JsonProperty("icon")]
        public string Icon { get; set; }

        [JsonProperty("website")]
        public string Website { get; set; }

        [JsonProperty("description")]
        public string Description { get; set; }

        [JsonProperty("categories")]
        public DomainTechnologyDataTypeItemCategoriesTypeItem[] Categories { get; set; }
    }

    public class DomainTechnologyDataTypeItemCategoriesTypeItem
    {
        [JsonProperty("id")]
        public int Id { get; set; }

        [JsonProperty("slug")]
        public string Slug { get; set; }

        [JsonProperty("name")]
        public string Name { get; set; }
    }

    public class DomainSuggestionsResponse
    {
        [JsonProperty("data")]
        public DomainSuggestion[] Data { get; set; }

        [JsonProperty("meta")]
        public SuggestionsMeta Meta { get; set; }
    }

    public class DomainSuggestion
    {
        [JsonProperty("name")]
        public string Name { get; set; }

        [JsonProperty("domain")]
        public string Domain { get; set; }

        [JsonProperty("email_count")]
        public int EmailCount { get; set; }
    }

    public class SuggestionsMeta
    {
        [JsonProperty("query")]
        public string Query { get; set; }

        [JsonProperty("limit")]
        public int Limit { get; set; }
    }

    public class Location
    {
        [JsonProperty("data")]
        public LocationDataTypeItem[] Data { get; set; }
    }

    public class LocationDataTypeItem
    {
        [JsonProperty("name")]
        public string Name { get; set; }

        [JsonProperty("total")]
        public int Total { get; set; }
    }

    public class Usage
    {
        [JsonProperty("data")]
        public UsageDataTypeItem[] Data { get; set; }

        [JsonProperty("total")]
        public UsageTotalType Total { get; set; }
    }

    public class UsageDataTypeItem
    {
        [JsonProperty("id")]
        public int Id { get; set; }

        [JsonProperty("user_id")]
        public int UserId { get; set; }

        [JsonProperty("search")]
        public int Search { get; set; }

        [JsonProperty("verifier")]
        public int Verifier { get; set; }

        [JsonProperty("export")]
        public int Export { get; set; }

        [JsonProperty("sources")]
        public int Sources { get; set; }

        [JsonProperty("email_count")]
        public int EmailCount { get; set; }

        [JsonProperty("source_website")]
        public int SourceWebsite { get; set; }

        [JsonProperty("source_bulk")]
        public int SourceBulk { get; set; }

        [JsonProperty("source_extension")]
        public int SourceExtension { get; set; }

        [JsonProperty("source_api")]
        public int SourceApi { get; set; }

        [JsonProperty("source_sheets")]
        public int SourceSheets { get; set; }

        [JsonProperty("source_snowflake")]
        public int SourceSnowflake { get; set; }

        [JsonProperty("source_salesforce")]
        public int SourceSalesforce { get; set; }

        [JsonProperty("created_at")]
        public string CreatedAt { get; set; }
    }

    public class UsageTotalType
    {
        [JsonProperty("search")]
        public int Search { get; set; }

        [JsonProperty("verifier")]
        public int Verifier { get; set; }

        [JsonProperty("export")]
        public int Export { get; set; }

        [JsonProperty("sources")]
        public int Sources { get; set; }

        [JsonProperty("source_website")]
        public int SourceWebsite { get; set; }

        [JsonProperty("source_extension")]
        public int SourceExtension { get; set; }

        [JsonProperty("source_bulk")]
        public int SourceBulk { get; set; }

        [JsonProperty("source_api")]
        public int SourceApi { get; set; }

        [JsonProperty("source_sheets")]
        public int SourceSheets { get; set; }
    }

    [Newtonsoft.Json.JsonConverter(typeof(Newtonsoft.Json.Converters.StringEnumConverter))]
    public enum ScopeInput
    {
        [EnumMember(Value = "user")]
        User,
        [EnumMember(Value = "team")]
        Team,
        [EnumMember(Value = "member")]
        Member
    }

    public enum DurationInput
    {
        _2 = 2,
        _7 = 7,
        _30 = 30,
        _60 = 60,
        _90 = 90
    }

    public class GetLogsResponse
    {
        [JsonProperty("data")]
        public Log[] Data { get; set; }

        [JsonProperty("meta")]
        public GetLogsResponseMetaType Meta { get; set; }
    }

    public class Log
    {
        [JsonProperty("id")]
        public int Id { get; set; }

        [JsonProperty("user_id")]
        public int UserId { get; set; }

        [JsonProperty("uri")]
        public string Uri { get; set; }

        [JsonProperty("params")]
        public JToken Params { get; set; }

        [JsonProperty("type")]
        public string Type { get; set; }

        [JsonProperty("hash")]
        public string Hash { get; set; }

        [JsonProperty("cost")]
        public int Cost { get; set; }

        [JsonProperty("route_name")]
        public string RouteName { get; set; }

        [JsonProperty("source")]
        public string Source { get; set; }

        [JsonProperty("country")]
        public string Country { get; set; }

        [JsonProperty("user_agent")]
        public string UserAgent { get; set; }

        [JsonProperty("ip_address")]
        public string IpAddress { get; set; }

        [JsonProperty("http_method")]
        public string HttpMethod { get; set; }

        [JsonProperty("status_code")]
        public int StatusCode { get; set; }

        [JsonProperty("request_id")]
        public string RequestId { get; set; }

        [JsonProperty("endpoint")]
        public string Endpoint { get; set; }

        [JsonProperty("api_key_id")]
        public int ApiKeyId { get; set; }

        [JsonProperty("duration_ms")]
        public int DurationMs { get; set; }

        [JsonProperty("created_at")]
        public string CreatedAt { get; set; }
    }

    public class GetLogsResponseMetaType
    {
        [JsonProperty("total")]
        public int Total { get; set; }

        [JsonProperty("page")]
        public int Page { get; set; }

        [JsonProperty("limit")]
        public int Limit { get; set; }

        [JsonProperty("total_pages")]
        public int TotalPages { get; set; }
    }

    [Newtonsoft.Json.JsonConverter(typeof(Newtonsoft.Json.Converters.StringEnumConverter))]
    public enum DirectionInput
    {
        [EnumMember(Value = "desc")]
        Desc,
        [EnumMember(Value = "asc")]
        Asc
    }

    [Newtonsoft.Json.JsonConverter(typeof(Newtonsoft.Json.Converters.StringEnumConverter))]
    public enum CostInput
    {
        [EnumMember(Value = "all")]
        All,
        [EnumMember(Value = "paid")]
        Paid,
        [EnumMember(Value = "free")]
        Free
    }

    public class ListLeadsResponse
    {
        [JsonProperty("data")]
        public ListLeadsResponseDataType Data { get; set; }
    }

    public class ListLeadsResponseDataType
    {
        [JsonProperty("leads")]
        public Lead[] Leads { get; set; }

        [JsonProperty("meta")]
        public PaginationMeta Meta { get; set; }
    }

    public class Lead
    {
        [JsonProperty("id")]
        public int Id { get; set; }

        [JsonProperty("user_id")]
        public int UserId { get; set; }

        [JsonProperty("email")]
        public string Email { get; set; }

        [JsonProperty("list_id")]
        public int ListId { get; set; }

        [JsonProperty("first_name")]
        public string FirstName { get; set; }

        [JsonProperty("last_name")]
        public string LastName { get; set; }

        [JsonProperty("country")]
        public string Country { get; set; }

        [JsonProperty("website_url")]
        public string WebsiteUrl { get; set; }

        [JsonProperty("position")]
        public string Position { get; set; }

        [JsonProperty("twitter")]
        public string Twitter { get; set; }

        [JsonProperty("linkedin")]
        public string Linkedin { get; set; }

        [JsonProperty("phone_number")]
        public string PhoneNumber { get; set; }

        [JsonProperty("company")]
        public string Company { get; set; }

        [JsonProperty("notes")]
        public string Notes { get; set; }

        [JsonProperty("lead_source")]
        public string LeadSource { get; set; }

        [JsonProperty("score")]
        public int Score { get; set; }

        [JsonProperty("sync_status")]
        public string SyncStatus { get; set; }

        [JsonProperty("sync_airtable")]
        public bool SyncAirtable { get; set; }

        [JsonProperty("sync_hubspot")]
        public bool SyncHubspot { get; set; }

        [JsonProperty("sync_mailchimp")]
        public bool SyncMailchimp { get; set; }

        [JsonProperty("sync_pipedrive")]
        public bool SyncPipedrive { get; set; }

        [JsonProperty("created_at")]
        public string CreatedAt { get; set; }

        [JsonProperty("updated_at")]
        public string UpdatedAt { get; set; }

        [JsonProperty("leads_list")]
        public LeadLeadsListType LeadsList { get; set; }

        [JsonProperty("attributes")]
        public JToken Attributes { get; set; }
    }

    public class LeadLeadsListType
    {
        [JsonProperty("list_id")]
        public int ListId { get; set; }

        [JsonProperty("size")]
        public int Size { get; set; }

        [JsonProperty("name")]
        public string Name { get; set; }
    }

    public class PaginationMeta
    {
        [JsonProperty("total")]
        public int Total { get; set; }

        [JsonProperty("pageSize")]
        public int PageSize { get; set; }

        [JsonProperty("current")]
        public int Current { get; set; }

        [JsonProperty("total_pages")]
        public double TotalPages { get; set; }
    }

    [Newtonsoft.Json.JsonConverter(typeof(Newtonsoft.Json.Converters.StringEnumConverter))]
    public enum SortInput
    {
        [EnumMember(Value = "email")]
        Email,
        [EnumMember(Value = "first_name")]
        FirstName,
        [EnumMember(Value = "last_name")]
        LastName,
        [EnumMember(Value = "country")]
        Country,
        [EnumMember(Value = "website_url")]
        WebsiteUrl,
        [EnumMember(Value = "position")]
        Position,
        [EnumMember(Value = "twitter")]
        Twitter,
        [EnumMember(Value = "linkedin")]
        Linkedin,
        [EnumMember(Value = "phone_number")]
        PhoneNumber,
        [EnumMember(Value = "company")]
        Company,
        [EnumMember(Value = "notes")]
        Notes,
        [EnumMember(Value = "created_at")]
        CreatedAt
    }

    public class CreateLeadResponse
    {
        [JsonProperty("data")]
        public CreateLeadResponseDataType Data { get; set; }
    }

    public class CreateLeadResponseDataType
    {
        [JsonProperty("id")]
        public int Id { get; set; }
    }

    public class CreateLeadBodyInput
    {
        public CreateLeadBodyInput(string email, int listId)
        {
            this.Email = email;
            this.ListId = listId;
        }

        [JsonProperty("email", DefaultValueHandling = DefaultValueHandling.Include)]
        public string Email { get; set; }

        [JsonProperty("list_id", DefaultValueHandling = DefaultValueHandling.Include)]
        public int ListId { get; set; }

        [JsonProperty("first_name")]
        public string FirstName { get; set; }

        [JsonProperty("last_name")]
        public string LastName { get; set; }

        [JsonProperty("country")]
        public string Country { get; set; }

        [JsonProperty("website_url")]
        public string WebsiteUrl { get; set; }

        [JsonProperty("position")]
        public string Position { get; set; }

        [JsonProperty("twitter")]
        public string Twitter { get; set; }

        [JsonProperty("linkedin")]
        public string LinkedIn { get; set; }

        [JsonProperty("phone_number")]
        public string PhoneNumber { get; set; }

        [JsonProperty("company")]
        public string Company { get; set; }

        [JsonProperty("notes")]
        public string Notes { get; set; }

        [JsonProperty("score")]
        public int? Score { get; set; }

        [JsonProperty("lead_source")]
        public string LeadSource { get; set; }

        [JsonProperty("attributes")]
        public JToken Attributes { get; set; }
    }

    public class FlagListResponse
    {
        [JsonProperty("data")]
        public FlagItem[] Data { get; set; }

        [JsonProperty("meta")]
        public PaginationMeta Meta { get; set; }
    }

    public class FlagItem
    {
        [JsonProperty("id")]
        public int Id { get; set; }

        [JsonProperty("flag_type")]
        public string FlagType { get; set; }

        [JsonProperty("value")]
        public string Value { get; set; }

        [JsonProperty("reason")]
        public string Reason { get; set; }

        [JsonProperty("comment")]
        public string Comment { get; set; }

        [JsonProperty("status")]
        public string Status { get; set; }

        [JsonProperty("credits_refunded")]
        public int CreditsRefunded { get; set; }

        [JsonProperty("resolved_at")]
        public string ResolvedAt { get; set; }

        [JsonProperty("created_at")]
        public string CreatedAt { get; set; }
    }

    public class FlagResponse
    {
        [JsonProperty("data")]
        public FlagItem Data { get; set; }
    }

    public class CreateFlagBodyInput
    {
        public CreateFlagBodyInput(BodyInputFlagTypeType flagType, string value, BodyInputReasonType reason)
        {
            this.FlagType = flagType;
            this.Value = value;
            this.Reason = reason;
        }

        [JsonProperty("flag_type", DefaultValueHandling = DefaultValueHandling.Include)]
        public BodyInputFlagTypeType FlagType { get; set; }

        [JsonProperty("value", DefaultValueHandling = DefaultValueHandling.Include)]
        public string Value { get; set; }

        [JsonProperty("reason", DefaultValueHandling = DefaultValueHandling.Include)]
        public BodyInputReasonType Reason { get; set; }

        [JsonProperty("comment")]
        public string Comment { get; set; }
    }

    [Newtonsoft.Json.JsonConverter(typeof(Newtonsoft.Json.Converters.StringEnumConverter))]
    public enum BodyInputFlagTypeType
    {
        [EnumMember(Value = "email")]
        Email,
        [EnumMember(Value = "organization")]
        Organization,
        [EnumMember(Value = "phone")]
        Phone,
        [EnumMember(Value = "author_url")]
        AuthorUrl,
        [EnumMember(Value = "website")]
        Website
    }

    [Newtonsoft.Json.JsonConverter(typeof(Newtonsoft.Json.Converters.StringEnumConverter))]
    public enum BodyInputReasonType
    {
        [EnumMember(Value = "hard_bounce")]
        HardBounce,
        [EnumMember(Value = "invalid_email")]
        InvalidEmail,
        [EnumMember(Value = "wrong_person")]
        WrongPerson,
        [EnumMember(Value = "outdated")]
        Outdated,
        [EnumMember(Value = "wrong_company")]
        WrongCompany,
        [EnumMember(Value = "wrong_phone")]
        WrongPhone,
        [EnumMember(Value = "broken_url")]
        BrokenUrl,
        [EnumMember(Value = "other")]
        Other
    }
}

namespace Microsoft.Azure.Workflows.Sdk
{
    using Microsoft.Azure.Workflows.Sdk.Connectors.Tomba;

    public partial class WorkflowManagedActions
    {
        public TombaActions Tomba(string connectionId) => new TombaActions(connectionId);
    }

    public partial class WorkflowManagedTriggers
    {
        public TombaTriggers Tomba(string connectionId) => new TombaTriggers(connectionId);
    }
}