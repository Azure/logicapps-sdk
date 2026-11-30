//------------------------------------------------------------
// Copyright (c) Microsoft Corporation.  All rights reserved.
//------------------------------------------------------------

namespace Microsoft.Azure.Workflows.Sdk
{
    using Newtonsoft.Json;

    /// <summary>
    /// The serialized workflow agent prompt message.
    /// </summary>
    public sealed class AgentPromptMessageDefinition
    {
        /// <summary>
        /// Gets or sets the message role.
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        public MessageRole Role { get; set; }

        /// <summary>
        /// Gets or sets the literal or expression-valued message content.
        /// </summary>
        [JsonProperty(Required = Required.Default)]
        public string Content { get; set; }
    }
}
