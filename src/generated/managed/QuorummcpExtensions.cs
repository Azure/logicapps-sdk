//------------------------------------------------------------
// Copyright (c) Microsoft Corporation.  All rights reserved.
//------------------------------------------------------------

namespace Microsoft.Azure.Workflows.Sdk.Connectors.Quorummcp
{
    using System.Linq.Expressions;
    using Microsoft.Azure.Workflows.Sdk.Expressions;
    using System.Runtime.Serialization;
    using Newtonsoft.Json;
    using Newtonsoft.Json.Linq;

    public class QuorummcpActions([ConnectionName] string connectionId)
    {
    }

    public class QuorummcpTriggers([ConnectionName] string connectionId)
    {
    }
}

namespace Microsoft.Azure.Workflows.Sdk
{
    using Microsoft.Azure.Workflows.Sdk.Connectors.Quorummcp;

    public partial class WorkflowManagedActions
    {
        public QuorummcpActions Quorummcp(string connectionId) => new QuorummcpActions(connectionId);
    }

    public partial class WorkflowManagedTriggers
    {
        public QuorummcpTriggers Quorummcp(string connectionId) => new QuorummcpTriggers(connectionId);
    }
}