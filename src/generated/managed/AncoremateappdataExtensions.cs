//------------------------------------------------------------
// Copyright (c) Microsoft Corporation.  All rights reserved.
//------------------------------------------------------------

namespace Microsoft.Azure.Workflows.Sdk.Connectors.Ancoremateappdata
{
    using System.Linq.Expressions;
    using Microsoft.Azure.Workflows.Sdk.Expressions;
    using System.Runtime.Serialization;
    using Newtonsoft.Json;
    using Newtonsoft.Json.Linq;

    public class AncoremateappdataActions([ConnectionName] string connectionId)
    {
    }

    public class AncoremateappdataTriggers([ConnectionName] string connectionId)
    {
    }
}

namespace Microsoft.Azure.Workflows.Sdk
{
    using Microsoft.Azure.Workflows.Sdk.Connectors.Ancoremateappdata;

    public partial class WorkflowManagedActions
    {
        public AncoremateappdataActions Ancoremateappdata(string connectionId) => new AncoremateappdataActions(connectionId);
    }

    public partial class WorkflowManagedTriggers
    {
        public AncoremateappdataTriggers Ancoremateappdata(string connectionId) => new AncoremateappdataTriggers(connectionId);
    }
}