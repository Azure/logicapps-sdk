//------------------------------------------------------------
// Copyright (c) Microsoft Corporation.  All rights reserved.
//------------------------------------------------------------

namespace Microsoft.Azure.Workflows.Sdk.Connectors.Ancoremateapps
{
    using System.Linq.Expressions;
    using Microsoft.Azure.Workflows.Sdk.Expressions;
    using System.Runtime.Serialization;
    using Newtonsoft.Json;
    using Newtonsoft.Json.Linq;

    public class AncoremateappsActions([ConnectionName] string connectionId)
    {
    }

    public class AncoremateappsTriggers([ConnectionName] string connectionId)
    {
    }
}

namespace Microsoft.Azure.Workflows.Sdk
{
    using Microsoft.Azure.Workflows.Sdk.Connectors.Ancoremateapps;

    public partial class WorkflowManagedActions
    {
        public AncoremateappsActions Ancoremateapps(string connectionId) => new AncoremateappsActions(connectionId);
    }

    public partial class WorkflowManagedTriggers
    {
        public AncoremateappsTriggers Ancoremateapps(string connectionId) => new AncoremateappsTriggers(connectionId);
    }
}