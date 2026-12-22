//------------------------------------------------------------
// Copyright (c) Microsoft Corporation.  All rights reserved.
//------------------------------------------------------------

namespace Microsoft.Azure.Workflows.Sdk.Connectors.Htmlcsstoimage
{
    using System.Linq.Expressions;
    using Microsoft.Azure.Workflows.Sdk.Expressions;
    using System.Runtime.Serialization;
    using Newtonsoft.Json;
    using Newtonsoft.Json.Linq;

    public class HtmlcsstoimageActions([ConnectionName] string connectionId)
    {
    }

    public class HtmlcsstoimageTriggers([ConnectionName] string connectionId)
    {
    }
}

namespace Microsoft.Azure.Workflows.Sdk
{
    using Microsoft.Azure.Workflows.Sdk.Connectors.Htmlcsstoimage;

    public partial class WorkflowManagedActions
    {
        public HtmlcsstoimageActions Htmlcsstoimage(string connectionId) => new HtmlcsstoimageActions(connectionId);
    }

    public partial class WorkflowManagedTriggers
    {
        public HtmlcsstoimageTriggers Htmlcsstoimage(string connectionId) => new HtmlcsstoimageTriggers(connectionId);
    }
}