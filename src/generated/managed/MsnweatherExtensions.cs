//------------------------------------------------------------
// Copyright (c) Microsoft Corporation.  All rights reserved.
//------------------------------------------------------------

namespace Microsoft.Azure.Workflows.Sdk.Connectors.Msnweather
{
    using System.Linq.Expressions;
    using Microsoft.Azure.Workflows.Sdk.Expressions;
    using System.Runtime.Serialization;
    using Newtonsoft.Json;
    using Newtonsoft.Json.Linq;

    public class MsnweatherActions([ConnectionName] string connectionId)
    {
        [ConnectorOperation(Type = ConnectorType.ApiManagement, ConnectorName = "msnweather")]
        public IBodyWorkflowAction<CurrentWeather, ApiConnectionActionConfiguration> CurrentWeather(Expression<Func<string>> location, Expression<Func<UnitsInput>> units)
        {
            var __workflow_location = WorkflowExpression.Compile(location, nameof(location), required: true);
            var __workflow_units = WorkflowExpression.Compile(units, nameof(units), required: true);
            return new DeferredBodyAction<CurrentWeather, ApiConnectionActionConfiguration>(() =>
            {
                var apiCallPath = ExpressionConverter.Convert(WorkflowExpression.GeneratedPath("/current/{0}", __workflow_location.WithUrlEncoding(1)));
                var apiCallHttpMethod = "get";
                var callPayload = new ApiConnectionActionInput(apiCallPath, apiCallHttpMethod, connectionId);
                callPayload.Queries["units"] = ExpressionConverter.Convert(__workflow_units);
                return new ApiConnectionAction<CurrentWeather>(callPayload);
            });
        }

        [ConnectorOperation(Type = ConnectorType.ApiManagement, ConnectorName = "msnweather")]
        public IBodyWorkflowAction<WeatherForecast, ApiConnectionActionConfiguration> TodaysForecast(Expression<Func<string>> location, Expression<Func<UnitsInput>> units)
        {
            var __workflow_location = WorkflowExpression.Compile(location, nameof(location), required: true);
            var __workflow_units = WorkflowExpression.Compile(units, nameof(units), required: true);
            return new DeferredBodyAction<WeatherForecast, ApiConnectionActionConfiguration>(() =>
            {
                var apiCallPath = ExpressionConverter.Convert(WorkflowExpression.GeneratedPath("/forecast/today/{0}", __workflow_location.WithUrlEncoding(1)));
                var apiCallHttpMethod = "get";
                var callPayload = new ApiConnectionActionInput(apiCallPath, apiCallHttpMethod, connectionId);
                callPayload.Queries["units"] = ExpressionConverter.Convert(__workflow_units);
                return new ApiConnectionAction<WeatherForecast>(callPayload);
            });
        }

        [ConnectorOperation(Type = ConnectorType.ApiManagement, ConnectorName = "msnweather")]
        public IBodyWorkflowAction<WeatherForecast, ApiConnectionActionConfiguration> TomorrowsForecast(Expression<Func<string>> location, Expression<Func<UnitsInput>> units)
        {
            var __workflow_location = WorkflowExpression.Compile(location, nameof(location), required: true);
            var __workflow_units = WorkflowExpression.Compile(units, nameof(units), required: true);
            return new DeferredBodyAction<WeatherForecast, ApiConnectionActionConfiguration>(() =>
            {
                var apiCallPath = ExpressionConverter.Convert(WorkflowExpression.GeneratedPath("/forecast/tomorrow/{0}", __workflow_location.WithUrlEncoding(1)));
                var apiCallHttpMethod = "get";
                var callPayload = new ApiConnectionActionInput(apiCallPath, apiCallHttpMethod, connectionId);
                callPayload.Queries["units"] = ExpressionConverter.Convert(__workflow_units);
                return new ApiConnectionAction<WeatherForecast>(callPayload);
            });
        }
    }

    public class MsnweatherTriggers([ConnectionName] string connectionId)
    {
        [ConnectorOperation(Type = ConnectorType.ApiManagement, ConnectorName = "msnweather")]
        public IBodyWorkflowTrigger<CurrentWeather, ApiConnectionPollingTriggerConfiguration> OnCurrentWeatherChange(Expression<Func<string>> location, Expression<Func<MeasureInput>> measure, Expression<Func<WhenInput>> when, Expression<Func<double>> target, Expression<Func<string>> units)
        {
            var __workflow_location = WorkflowExpression.Compile(location, nameof(location), required: true);
            var __workflow_measure = WorkflowExpression.Compile(measure, nameof(measure), required: true);
            var __workflow_when = WorkflowExpression.Compile(when, nameof(when), required: true);
            var __workflow_target = WorkflowExpression.Compile(target, nameof(target), required: true);
            var __workflow_units = WorkflowExpression.Compile(units, nameof(units), required: true);
            return new DeferredBodyTrigger<CurrentWeather, ApiConnectionPollingTriggerConfiguration>(() =>
            {
                var apiCallPath = ExpressionConverter.Convert(WorkflowExpression.GeneratedPath("/trigger/current/weather/{0}", __workflow_location.WithUrlEncoding(1)));
                var apiCallHttpMethod = "get";
                var callPayload = new ApiConnectionActionInput(apiCallPath, apiCallHttpMethod, connectionId);
                callPayload.Queries["Measure"] = ExpressionConverter.Convert(__workflow_measure);
                callPayload.Queries["When"] = ExpressionConverter.Convert(__workflow_when);
                callPayload.Queries["Target"] = ExpressionConverter.Convert(__workflow_target);
                callPayload.Queries["units"] = ExpressionConverter.Convert(__workflow_units);
                return new ApiConnectionPollingTrigger<CurrentWeather>(callPayload);
            });
        }

        [ConnectorOperation(Type = ConnectorType.ApiManagement, ConnectorName = "msnweather")]
        public IBodyWorkflowTrigger<CurrentWeather, ApiConnectionPollingTriggerConfiguration> OnCurrentConditionsChange(Expression<Func<string>> location, Expression<Func<UnitsInput>> units)
        {
            var __workflow_location = WorkflowExpression.Compile(location, nameof(location), required: true);
            var __workflow_units = WorkflowExpression.Compile(units, nameof(units), required: true);
            return new DeferredBodyTrigger<CurrentWeather, ApiConnectionPollingTriggerConfiguration>(() =>
            {
                var apiCallPath = ExpressionConverter.Convert(WorkflowExpression.GeneratedPath("/trigger/current/conditions/{0}", __workflow_location.WithUrlEncoding(1)));
                var apiCallHttpMethod = "get";
                var callPayload = new ApiConnectionActionInput(apiCallPath, apiCallHttpMethod, connectionId);
                callPayload.Queries["units"] = ExpressionConverter.Convert(__workflow_units);
                return new ApiConnectionPollingTrigger<CurrentWeather>(callPayload);
            });
        }
    }

    public class CurrentWeather
    {
        [JsonProperty("responses")]
        public CurrentWeatherResponsesType Responses { get; set; }

        [JsonProperty("units")]
        public CurrentWeatherUnitsType Units { get; set; }
    }

    public class CurrentWeatherResponsesType
    {
        [JsonProperty("weather")]
        public CurrentWeatherResponsesTypeWeatherType Weather { get; set; }

        [JsonProperty("source")]
        public CurrentWeatherResponsesTypeSourceType Source { get; set; }
    }

    public class CurrentWeatherResponsesTypeWeatherType
    {
        [JsonProperty("current")]
        public CurrentWeatherResponsesTypeWeatherTypeCurrentType Current { get; set; }
    }

    public class CurrentWeatherResponsesTypeWeatherTypeCurrentType
    {
        [JsonProperty("baro")]
        public double Pressure { get; set; }

        [JsonProperty("cap")]
        public string Conditions { get; set; }

        [JsonProperty("dewPt")]
        public double Dewpoint { get; set; }

        [JsonProperty("feels")]
        public double ApparentTemperature { get; set; }

        [JsonProperty("rh")]
        public double Humidity { get; set; }

        [JsonProperty("wx")]
        public string MetarWeatherConditions { get; set; }

        [JsonProperty("sky")]
        public string MetarSkyConditions { get; set; }

        [JsonProperty("temp")]
        public double Temperature { get; set; }

        [JsonProperty("uv")]
        public double UVIndex { get; set; }

        [JsonProperty("uvDesc")]
        public string UVIndexDescription { get; set; }

        [JsonProperty("vis")]
        public double VisibilityDistance { get; set; }

        [JsonProperty("windDir")]
        public int WindDirection { get; set; }

        [JsonProperty("windSpd")]
        public double WindSpeed { get; set; }

        [JsonProperty("windGust")]
        public double WindGustSpeed { get; set; }

        [JsonProperty("created")]
        public string LastUpdated { get; set; }
    }

    public class CurrentWeatherResponsesTypeSourceType
    {
        [JsonProperty("coordinates")]
        public CurrentWeatherResponsesTypeSourceTypeCoordinatesType Coordinates { get; set; }

        [JsonProperty("location")]
        public string Location { get; set; }
    }

    public class CurrentWeatherResponsesTypeSourceTypeCoordinatesType
    {
        [JsonProperty("lat")]
        public double Latitude { get; set; }

        [JsonProperty("lon")]
        public double Longitude { get; set; }
    }

    public class CurrentWeatherUnitsType
    {
        [JsonProperty("system")]
        public string UnitSystem { get; set; }

        [JsonProperty("pressure")]
        public string PressureUnits { get; set; }

        [JsonProperty("temperature")]
        public string TemperatureUnits { get; set; }

        [JsonProperty("speed")]
        public string SpeedUnits { get; set; }

        [JsonProperty("distance")]
        public string DistanceUnits { get; set; }
    }

    [Newtonsoft.Json.JsonConverter(typeof(Newtonsoft.Json.Converters.StringEnumConverter))]
    public enum UnitsInput
    {
        [EnumMember(Value = "I")]
        Imperial,
        [EnumMember(Value = "C")]
        Metric
    }

    public class WeatherForecast
    {
        [JsonProperty("responses")]
        public WeatherForecastResponsesType Responses { get; set; }

        [JsonProperty("units")]
        public WeatherForecastUnitsType Units { get; set; }
    }

    public class WeatherForecastResponsesType
    {
        [JsonProperty("daily")]
        public WeatherForecastResponsesTypeDailyType Daily { get; set; }

        [JsonProperty("almanac")]
        public WeatherForecastResponsesTypeAlmanacType Almanac { get; set; }

        [JsonProperty("source")]
        public WeatherForecastResponsesTypeSourceType Source { get; set; }
    }

    public class WeatherForecastResponsesTypeDailyType
    {
        [JsonProperty("day")]
        public WeatherForecastResponsesTypeDailyTypeDayType Day { get; set; }

        [JsonProperty("night")]
        public WeatherForecastResponsesTypeDailyTypeNightType Night { get; set; }

        [JsonProperty("pvdrCap")]
        public string Conditions { get; set; }

        [JsonProperty("valid")]
        public string Date { get; set; }

        [JsonProperty("precip")]
        public double RainChance { get; set; }

        [JsonProperty("windMax")]
        public double MaxWindSpeed { get; set; }

        [JsonProperty("windMaxDir")]
        public int MaxWindDirection { get; set; }

        [JsonProperty("rhHi")]
        public double HumidityHigh { get; set; }

        [JsonProperty("rhLo")]
        public double HumidityLow { get; set; }

        [JsonProperty("tempHi")]
        public double TemperatureHigh { get; set; }

        [JsonProperty("tempLo")]
        public double TemperatureLow { get; set; }

        [JsonProperty("uv")]
        public double UVIndex { get; set; }

        [JsonProperty("uvDesc")]
        public string UVIndexDescription { get; set; }

        [JsonProperty("created")]
        public string ForecastDate { get; set; }
    }

    public class WeatherForecastResponsesTypeDailyTypeDayType
    {
        [JsonProperty("cap")]
        public string Conditions { get; set; }

        [JsonProperty("precip")]
        public double RainChance { get; set; }

        [JsonProperty("wx")]
        public string MetarWeatherConditions { get; set; }

        [JsonProperty("sky")]
        public string MetarSkyConditions { get; set; }

        [JsonProperty("windDir")]
        public int WindDirection { get; set; }

        [JsonProperty("windSpd")]
        public double WindSpeed { get; set; }

        [JsonProperty("summary")]
        public string Summary { get; set; }
    }

    public class WeatherForecastResponsesTypeDailyTypeNightType
    {
        [JsonProperty("cap")]
        public string Conditions { get; set; }

        [JsonProperty("precip")]
        public double RainChance { get; set; }

        [JsonProperty("wx")]
        public string MetarWeatherConditions { get; set; }

        [JsonProperty("sky")]
        public string MetarSkyConditions { get; set; }

        [JsonProperty("windDir")]
        public int WindDirection { get; set; }

        [JsonProperty("windSpd")]
        public double WindSpeed { get; set; }

        [JsonProperty("summary")]
        public string Summary { get; set; }
    }

    public class WeatherForecastResponsesTypeAlmanacType
    {
        [JsonProperty("sunrise")]
        public string SunriseTime { get; set; }

        [JsonProperty("sunset")]
        public string SunsetTime { get; set; }

        [JsonProperty("moonrise")]
        public string MoonriseTime { get; set; }

        [JsonProperty("moonset")]
        public string MoonsetTime { get; set; }

        [JsonProperty("moonPhase")]
        public string MoonPhase { get; set; }

        [JsonProperty("moonPhaseCode")]
        public string MoonPhaseCode { get; set; }
    }

    public class WeatherForecastResponsesTypeSourceType
    {
        [JsonProperty("coordinates")]
        public WeatherForecastResponsesTypeSourceTypeCoordinatesType Coordinates { get; set; }

        [JsonProperty("location")]
        public string Location { get; set; }
    }

    public class WeatherForecastResponsesTypeSourceTypeCoordinatesType
    {
        [JsonProperty("lat")]
        public double Latitude { get; set; }

        [JsonProperty("lon")]
        public double Longitude { get; set; }
    }

    public class WeatherForecastUnitsType
    {
        [JsonProperty("system")]
        public string UnitSystem { get; set; }

        [JsonProperty("pressure")]
        public string PressureUnits { get; set; }

        [JsonProperty("temperature")]
        public string TemperatureUnits { get; set; }

        [JsonProperty("speed")]
        public string SpeedUnits { get; set; }

        [JsonProperty("distance")]
        public string DistanceUnits { get; set; }
    }

    [Newtonsoft.Json.JsonConverter(typeof(Newtonsoft.Json.Converters.StringEnumConverter))]
    public enum MeasureInput
    {
        Temperature,
        [EnumMember(Value = "UV Index")]
        UVIndex,
        Humidity,
        [EnumMember(Value = "Wind Speed")]
        WindSpeed
    }

    [Newtonsoft.Json.JsonConverter(typeof(Newtonsoft.Json.Converters.StringEnumConverter))]
    public enum WhenInput
    {
        [EnumMember(Value = "Is equal to")]
        IsEqualTo,
        [EnumMember(Value = "Goes over")]
        GoesOver,
        [EnumMember(Value = "Goes below")]
        GoesBelow
    }
}

namespace Microsoft.Azure.Workflows.Sdk
{
    using Microsoft.Azure.Workflows.Sdk.Connectors.Msnweather;

    public partial class WorkflowManagedActions
    {
        public MsnweatherActions Msnweather(string connectionId) => new MsnweatherActions(connectionId);
    }

    public partial class WorkflowManagedTriggers
    {
        public MsnweatherTriggers Msnweather(string connectionId) => new MsnweatherTriggers(connectionId);
    }
}