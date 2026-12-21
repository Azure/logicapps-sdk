//------------------------------------------------------------
// Copyright (c) Microsoft Corporation.  All rights reserved.
//------------------------------------------------------------

namespace Microsoft.Azure.Workflows.Sdk.Connectors.Hansaticloadplanner
{
    using System.Linq.Expressions;
    using Microsoft.Azure.Workflows.Sdk.Expressions;
    using System.Runtime.Serialization;
    using Newtonsoft.Json;
    using Newtonsoft.Json.Linq;

    public class HansaticloadplannerActions([ConnectionName] string connectionId)
    {
        [ConnectorOperation(Type = ConnectorType.ApiManagement, ConnectorName = "hansaticloadplanner")]
        public IBodyWorkflowAction<StartPackResponse, ApiConnectionActionConfiguration> StartPack(Expression<Func<BodyInput>> body, Expression<Func<string>> idempotencyKey = null)
        {
            var __workflow_body = WorkflowExpression.Compile(body, nameof(body), required: true);
            var __workflow_idempotencyKey = WorkflowExpression.Compile(idempotencyKey, nameof(idempotencyKey), required: false);
            return new DeferredBodyAction<StartPackResponse, ApiConnectionActionConfiguration>(() =>
            {
                var apiCallPath = "/pack";
                var apiCallHttpMethod = "post";
                var callPayload = new ApiConnectionActionInput(apiCallPath, apiCallHttpMethod, connectionId);
                if (__workflow_idempotencyKey != null)
                    callPayload.Headers["Idempotency-Key"] = ExpressionConverter.Convert(__workflow_idempotencyKey);
                callPayload.Body = ExpressionConverter.ConvertO(__workflow_body);
                return new ApiConnectionAction<StartPackResponse>(callPayload);
            });
        }

        [ConnectorOperation(Type = ConnectorType.ApiManagement, ConnectorName = "hansaticloadplanner")]
        public IBodyWorkflowAction<GetJobResponse, ApiConnectionActionConfiguration> GetJob(Expression<Func<string>> id)
        {
            var __workflow_id = WorkflowExpression.Compile(id, nameof(id), required: true);
            return new DeferredBodyAction<GetJobResponse, ApiConnectionActionConfiguration>(() =>
            {
                var apiCallPath = ExpressionConverter.Convert(WorkflowExpression.GeneratedPath("/jobs/{0}", __workflow_id.WithUrlEncoding(1)));
                var apiCallHttpMethod = "get";
                var callPayload = new ApiConnectionActionInput(apiCallPath, apiCallHttpMethod, connectionId);
                return new ApiConnectionAction<GetJobResponse>(callPayload);
            });
        }

        [ConnectorOperation(Type = ConnectorType.ApiManagement, ConnectorName = "hansaticloadplanner")]
        public IBodyWorkflowAction<ListVehiclesResponse, ApiConnectionActionConfiguration> ListVehicles(Expression<Func<CategoryInput>> category = null)
        {
            var __workflow_category = WorkflowExpression.Compile(category, nameof(category), required: false);
            return new DeferredBodyAction<ListVehiclesResponse, ApiConnectionActionConfiguration>(() =>
            {
                var apiCallPath = "/vehicles";
                var apiCallHttpMethod = "get";
                var callPayload = new ApiConnectionActionInput(apiCallPath, apiCallHttpMethod, connectionId);
                if (__workflow_category != null)
                    callPayload.Queries["category"] = ExpressionConverter.Convert(__workflow_category);
                return new ApiConnectionAction<ListVehiclesResponse>(callPayload);
            });
        }
    }

    public class HansaticloadplannerTriggers([ConnectionName] string connectionId)
    {
    }

    public class StartPackResponse
    {
        [JsonProperty("job_id")]
        public string JobId { get; set; }

        [JsonProperty("status")]
        public string Status { get; set; }

        [JsonProperty("sandbox")]
        public bool TestMode { get; set; }

        [JsonProperty("status_url")]
        public string StatusLink { get; set; }
    }

    public class BodyInput
    {
        public BodyInput(BodyInputCargoLinesTypeItem[] cargoLines)
        {
            this.CargoLines = cargoLines;
        }

        [JsonProperty("vehicle", DefaultValueHandling = DefaultValueHandling.Include)]
        public string Vehicle { get; set; } = "CURTAINSIDER_136";

        [JsonProperty("items", DefaultValueHandling = DefaultValueHandling.Include)]
        public BodyInputCargoLinesTypeItem[] CargoLines { get; set; }

        [JsonProperty("sandbox", DefaultValueHandling = DefaultValueHandling.Include)]
        public bool? TestMode { get; set; } = true;

        [JsonProperty("objective", DefaultValueHandling = DefaultValueHandling.Include)]
        public BodyInputObjectiveType? Objective { get; set; } = global::Microsoft.Azure.Workflows.Sdk.Connectors.Hansaticloadplanner.BodyInputObjectiveType.Ldm;

        [JsonProperty("units", DefaultValueHandling = DefaultValueHandling.Include)]
        public BodyInputUnitsType? Units { get; set; } = global::Microsoft.Azure.Workflows.Sdk.Connectors.Hansaticloadplanner.BodyInputUnitsType.Metric;

        [JsonProperty("name")]
        public string PlanName { get; set; }

        [JsonProperty("ldm_limit_m")]
        public double? LoadingMeterLimit { get; set; }

        [JsonProperty("pallet_max_height_mm")]
        public double? PalletMaxHeight { get; set; }
    }

    public class BodyInputCargoLinesTypeItem
    {
        public BodyInputCargoLinesTypeItem(double length, double width, double height, double weight)
        {
            this.Length = length;
            this.Width = width;
            this.Height = height;
            this.Weight = weight;
        }

        [JsonProperty("name")]
        public string Name { get; set; }

        [JsonProperty("length", DefaultValueHandling = DefaultValueHandling.Include)]
        public double Length { get; set; }

        [JsonProperty("width", DefaultValueHandling = DefaultValueHandling.Include)]
        public double Width { get; set; }

        [JsonProperty("height", DefaultValueHandling = DefaultValueHandling.Include)]
        public double Height { get; set; }

        [JsonProperty("weight", DefaultValueHandling = DefaultValueHandling.Include)]
        public double Weight { get; set; }

        [JsonProperty("quantity", DefaultValueHandling = DefaultValueHandling.Include)]
        public int? Quantity { get; set; } = 1;

        [JsonProperty("stackable", DefaultValueHandling = DefaultValueHandling.Include)]
        public bool? Stackable { get; set; } = true;

        [JsonProperty("max_stack")]
        public double? MaxStackWeight { get; set; }

        [JsonProperty("fragile")]
        public bool? Fragile { get; set; }

        [JsonProperty("tiltable")]
        public bool? Tiltable { get; set; }

        [JsonProperty("destination_stop")]
        public int? DeliveryStop { get; set; }
    }

    [Newtonsoft.Json.JsonConverter(typeof(Newtonsoft.Json.Converters.StringEnumConverter))]
    public enum BodyInputObjectiveType
    {
        [EnumMember(Value = "ldm")]
        Ldm,
        [EnumMember(Value = "pallets")]
        Pallets
    }

    [Newtonsoft.Json.JsonConverter(typeof(Newtonsoft.Json.Converters.StringEnumConverter))]
    public enum BodyInputUnitsType
    {
        [EnumMember(Value = "metric")]
        Metric,
        [EnumMember(Value = "imperial")]
        Imperial
    }

    public class GetJobResponse
    {
        [JsonProperty("job_id")]
        public string JobId { get; set; }

        [JsonProperty("status")]
        public string Status { get; set; }

        [JsonProperty("sandbox")]
        public bool TestMode { get; set; }

        [JsonProperty("created_at")]
        public string CreatedAt { get; set; }

        [JsonProperty("finished_at")]
        public string FinishedAt { get; set; }

        [JsonProperty("result")]
        public GetJobResponseResultType Result { get; set; }

        [JsonProperty("error")]
        public GetJobResponseErrorType Error { get; set; }
    }

    public class GetJobResponseResultType
    {
        [JsonProperty("vehicle")]
        public string Vehicle { get; set; }

        [JsonProperty("units")]
        public string Units { get; set; }

        [JsonProperty("placed_count")]
        public int PiecesPlaced { get; set; }

        [JsonProperty("unplaced_count")]
        public int PiecesNotPlaced { get; set; }

        [JsonProperty("plan_url")]
        public string PlanLink { get; set; }

        [JsonProperty("metrics")]
        public GetJobResponseResultTypeMetricsType Metrics { get; set; }

        [JsonProperty("items")]
        public GetJobResponseResultTypePiecesTypeItem[] Pieces { get; set; }
    }

    public class GetJobResponseResultTypeMetricsType
    {
        [JsonProperty("ldm_m")]
        public double LoadingMeters { get; set; }

        [JsonProperty("linear_ft")]
        public double LinearFeet { get; set; }

        [JsonProperty("pallet_positions_eur")]
        public int EurPalletPositions { get; set; }

        [JsonProperty("total_weight_kg")]
        public double TotalWeightKg { get; set; }
    }

    public class GetJobResponseResultTypePiecesTypeItem
    {
        [JsonProperty("id")]
        public string PieceId { get; set; }

        [JsonProperty("name")]
        public string Name { get; set; }

        [JsonProperty("placed")]
        public bool Placed { get; set; }

        [JsonProperty("x")]
        public double PositionFromDoor { get; set; }

        [JsonProperty("y")]
        public double PositionFromLeftWall { get; set; }

        [JsonProperty("z")]
        public double HeightOffFloor { get; set; }

        [JsonProperty("rotation_deg")]
        public int Rotation { get; set; }

        [JsonProperty("tilt_deg")]
        public int Tilt { get; set; }

        [JsonProperty("length")]
        public double Length { get; set; }

        [JsonProperty("width")]
        public double Width { get; set; }

        [JsonProperty("height")]
        public double Height { get; set; }

        [JsonProperty("weight")]
        public double Weight { get; set; }
    }

    public class GetJobResponseErrorType
    {
        [JsonProperty("code")]
        public string ErrorCode { get; set; }

        [JsonProperty("message")]
        public string ErrorMessage { get; set; }
    }

    public class ListVehiclesResponse
    {
        [JsonProperty("vehicles")]
        public ListVehiclesResponseVehiclesTypeItem[] Vehicles { get; set; }
    }

    public class ListVehiclesResponseVehiclesTypeItem
    {
        [JsonProperty("code")]
        public string Code { get; set; }

        [JsonProperty("name")]
        public string Name { get; set; }

        [JsonProperty("category")]
        public string Category { get; set; }

        [JsonProperty("length_mm")]
        public int LengthMm { get; set; }

        [JsonProperty("width_mm")]
        public int WidthMm { get; set; }

        [JsonProperty("height_mm")]
        public int HeightMm { get; set; }

        [JsonProperty("max_payload_kg")]
        public int MaxPayloadKg { get; set; }
    }

    [Newtonsoft.Json.JsonConverter(typeof(Newtonsoft.Json.Converters.StringEnumConverter))]
    public enum CategoryInput
    {
        [EnumMember(Value = "truck")]
        Truck,
        [EnumMember(Value = "van")]
        Van,
        [EnumMember(Value = "container")]
        Container,
        [EnumMember(Value = "air_container")]
        AirContainer,
        [EnumMember(Value = "air_pallet")]
        AirPallet,
        [EnumMember(Value = "pallet")]
        Pallet
    }
}

namespace Microsoft.Azure.Workflows.Sdk
{
    using Microsoft.Azure.Workflows.Sdk.Connectors.Hansaticloadplanner;

    public partial class WorkflowManagedActions
    {
        public HansaticloadplannerActions Hansaticloadplanner(string connectionId) => new HansaticloadplannerActions(connectionId);
    }

    public partial class WorkflowManagedTriggers
    {
        public HansaticloadplannerTriggers Hansaticloadplanner(string connectionId) => new HansaticloadplannerTriggers(connectionId);
    }
}