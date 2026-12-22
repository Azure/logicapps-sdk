//------------------------------------------------------------
// Copyright (c) Microsoft Corporation.  All rights reserved.
//------------------------------------------------------------

namespace Microsoft.Azure.Workflows.Sdk.Connectors.Qppngintegrationhub
{
    using System.Linq.Expressions;
    using Microsoft.Azure.Workflows.Sdk.Expressions;
    using System.Runtime.Serialization;
    using Newtonsoft.Json;
    using Newtonsoft.Json.Linq;

    public class QppngintegrationhubActions([ConnectionName] string connectionId)
    {
    }

    public class QppngintegrationhubTriggers([ConnectionName] string connectionId)
    {
    }
}

namespace Microsoft.Azure.Workflows.Sdk
{
    using Microsoft.Azure.Workflows.Sdk.Connectors.Qppngintegrationhub;

    public partial class WorkflowManagedActions
    {
        public QppngintegrationhubActions Qppngintegrationhub(string connectionId) => new QppngintegrationhubActions(connectionId);
    }

    public partial class WorkflowManagedTriggers
    {
        public QppngintegrationhubTriggers Qppngintegrationhub(string connectionId) => new QppngintegrationhubTriggers(connectionId);
    }
}