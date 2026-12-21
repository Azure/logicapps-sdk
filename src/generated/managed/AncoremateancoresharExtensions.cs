//------------------------------------------------------------
// Copyright (c) Microsoft Corporation.  All rights reserved.
//------------------------------------------------------------

namespace Microsoft.Azure.Workflows.Sdk.Connectors.Ancoremateancoreshar
{
    using System.Linq.Expressions;
    using Microsoft.Azure.Workflows.Sdk.Expressions;
    using System.Runtime.Serialization;
    using Newtonsoft.Json;
    using Newtonsoft.Json.Linq;

    public class AncoremateancoresharActions([ConnectionName] string connectionId)
    {
    }

    public class AncoremateancoresharTriggers([ConnectionName] string connectionId)
    {
    }
}

namespace Microsoft.Azure.Workflows.Sdk
{
    using Microsoft.Azure.Workflows.Sdk.Connectors.Ancoremateancoreshar;

    public partial class WorkflowManagedActions
    {
        public AncoremateancoresharActions Ancoremateancoreshar(string connectionId) => new AncoremateancoresharActions(connectionId);
    }

    public partial class WorkflowManagedTriggers
    {
        public AncoremateancoresharTriggers Ancoremateancoreshar(string connectionId) => new AncoremateancoresharTriggers(connectionId);
    }
}