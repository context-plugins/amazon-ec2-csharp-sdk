using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Extensions;
using AmazonEc2.Core.Models;
using AmazonEc2.Models.Enums;

namespace AmazonEc2.Models;

public record DataResponse
{
    /// <summary>
    /// The ID passed in the DataQuery.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Id")]
    public string? Id { get; init; }

    /// <summary>
    /// The Region or Availability Zone that's the source for the data query. For example, us-east-1.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Source")]
    public string? Source { get; init; }

    /// <summary>
    /// The Region or Availability Zone that's the destination for the data query. For example, eu-west-1.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Destination")]
    public string? Destination { get; init; }

    /// <summary>
    /// The metric used for the network performance request.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Metric")]
    public MetricAmazonElasticComputeCloudOperationsApi? Metric { get; init; }

    /// <summary>
    /// The statistic used for the network performance request.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Statistic")]
    public StatisticDataResponse? Statistic { get; init; }

    /// <summary>
    /// The period used for the network performance request.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Period")]
    public PeriodDataResponse? Period { get; init; }

    /// <summary>
    /// A list of MetricPoint objects.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("MetricPoints")]
    public IReadOnlyList<MetricPoint>? MetricPoints { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(DataResponse? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Id.ValueEquals(other.Id)
            && Source.ValueEquals(other.Source)
            && Destination.ValueEquals(other.Destination)
            && Metric.ValueEquals(other.Metric)
            && Statistic.ValueEquals(other.Statistic)
            && Period.ValueEquals(other.Period)
            && MetricPoints.ValueEquals(other.MetricPoints)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Id);
        hash.AddValue(Source);
        hash.AddValue(Destination);
        hash.AddValue(Metric);
        hash.AddValue(Statistic);
        hash.AddValue(Period);
        hash.AddValue(MetricPoints);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
