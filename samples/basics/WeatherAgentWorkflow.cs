// -----------------------------------------------------------
// Copyright (c) Microsoft Corporation.  All rights reserved.
// -----------------------------------------------------------

namespace Microsoft.Azure.Workflows.Sdk.Samples
{
    using Microsoft.Azure.Workflows.Sdk;
    using Microsoft.Azure.Workflows.Sdk.Connectors.Msnweather;
    using Microsoft.Azure.Workflows.Sdk.Connectors.Office365;

    public class WeatherAgentWorkflow : IWorkflowProvider
    {
        public FlowDefinition[] GetWorkflows()
        {
            var trigger = WorkflowTriggers.BuiltIn.CreateConversationalAgentTrigger();

            var agent = WorkflowActions.BuiltIn.Agent(
                agentModelType: AgentModelType.AzureOpenAI,
                deploymentId: "gpt-4.1",
                agentModelSettings: new AgentModelSettings
                {
                    AgentChatCompletionSettings = new AgentChatCompletionSettings { MaxTokens = 3000, Temperature = 0.7 },
                    DeploymentModelProperties = new AgentDeploymentModelProperties { Name = "gpt-4o", Format = "OpenAI", Version = "2024-11-20" }
                },
                connectionName: "agent",
                messages: new AgentPromptMessage[]
                {
                    new AgentPromptMessage
                    {
                        Role = MessageRole.System,
                        Content = () => "You are an agent to respond with the weather and send an email."
                    }
                }
            ).WithName("WeatherAgent");

            agent.AddTool(toolContext =>
                {
                    return WorkflowActions.Managed.Msnweather("msnweather").CurrentWeather(
                        location: () => toolContext.Parameters.Location,
                        units: () => UnitsInput.Imperial);
                },
                description: "This tool gets the weather",
                parameters: new WeatherParameters());

            agent.AddTool(toolContext =>
                {
                    return WorkflowActions.Managed.Office365("outlook").SendEmail(() =>
                        new SendEmailEmailMessageInput(
                            toolContext.Parameters.Recipient,
                            toolContext.Parameters.Subject,
                            toolContext.Parameters.Body));
                },
                description: "This tool will send an email",
                parameters: new EmailParameters());

            var workflow = trigger.Then(agent);

            return new[] { WorkflowFactory.CreateAgentWorkflow("WeatherAgentWorkflow", workflow) };
        }

        private class WeatherParameters
        {
            public string Location { get; set; }
        }

        private class EmailParameters
        {
            public string Recipient { get; set; }

            public string Subject { get; set; }

            public string Body { get; set; }
        }
    }
}
