//------------------------------------------------------------
// Copyright (c) Microsoft Corporation.  All rights reserved.
//------------------------------------------------------------

namespace Microsoft.Azure.Workflows.Sdk
{
    using System;
    using System.Linq.Expressions;

    /// <summary>
    /// The workflow agent prompt message.
    /// </summary>
    public class AgentPromptMessage
    {
        /// <summary>
        /// Gets or sets the message role name.
        /// </summary>
        public MessageRole Role { get; set; }

        /// <summary>
        /// Gets or sets an expression for the message content.
        /// </summary>
        public Expression<Func<string>> Content { get; set; }
    }
}
