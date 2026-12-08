using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Extensions;
using AmazonEc2.Core.Models;
using AmazonEc2.Models.Enums;

namespace AmazonEc2.Models;

public record NetworkCardInfo
{
    /// <summary>
    /// The index of the network card.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("NetworkCardIndex")]
    public int? NetworkCardIndex { get; init; }

    /// <summary>
    /// The network performance of the network card.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("NetworkPerformance")]
    public string? NetworkPerformance { get; init; }

    /// <summary>
    /// The maximum number of network interfaces for the network card.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("MaximumNetworkInterfaces")]
    public int? MaximumNetworkInterfaces { get; init; }

    /// <summary>
    /// The number of additional network interfaces that can be attached to an instance when using flexible Elastic Network Adapter (ENA) queues. This number is in addition to the base number specified by maximumNetworkInterfaces.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AdditionalFlexibleNetworkInterfaces")]
    public int? AdditionalFlexibleNetworkInterfaces { get; init; }

    /// <summary>
    /// The baseline network performance of the network card, in Gbps.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("BaselineBandwidthInGbps")]
    public double? BaselineBandwidthInGbps { get; init; }

    /// <summary>
    /// The peak (burst) network performance of the network card, in Gbps.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PeakBandwidthInGbps")]
    public double? PeakBandwidthInGbps { get; init; }

    /// <summary>
    /// The default number of the ENA queues for each interface.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DefaultEnaQueueCountPerInterface")]
    public int? DefaultEnaQueueCountPerInterface { get; init; }

    /// <summary>
    /// The maximum number of the ENA queues.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("MaximumEnaQueueCount")]
    public int? MaximumEnaQueueCount { get; init; }

    /// <summary>
    /// The maximum number of the ENA queues for each interface.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("MaximumEnaQueueCountPerInterface")]
    public int? MaximumEnaQueueCountPerInterface { get; init; }

    /// <summary>
    /// The supported interface types for the network card.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("InterfaceTypes")]
    public IReadOnlyList<InterfaceTypeAmazonElasticComputeCloudOperationsApi>? InterfaceTypes { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(NetworkCardInfo? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return NetworkCardIndex.ValueEquals(other.NetworkCardIndex)
            && NetworkPerformance.ValueEquals(other.NetworkPerformance)
            && MaximumNetworkInterfaces.ValueEquals(other.MaximumNetworkInterfaces)
            && AdditionalFlexibleNetworkInterfaces.ValueEquals(other.AdditionalFlexibleNetworkInterfaces)
            && BaselineBandwidthInGbps.ValueEquals(other.BaselineBandwidthInGbps)
            && PeakBandwidthInGbps.ValueEquals(other.PeakBandwidthInGbps)
            && DefaultEnaQueueCountPerInterface.ValueEquals(other.DefaultEnaQueueCountPerInterface)
            && MaximumEnaQueueCount.ValueEquals(other.MaximumEnaQueueCount)
            && MaximumEnaQueueCountPerInterface.ValueEquals(other.MaximumEnaQueueCountPerInterface)
            && InterfaceTypes.ValueEquals(other.InterfaceTypes)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(NetworkCardIndex);
        hash.AddValue(NetworkPerformance);
        hash.AddValue(MaximumNetworkInterfaces);
        hash.AddValue(AdditionalFlexibleNetworkInterfaces);
        hash.AddValue(BaselineBandwidthInGbps);
        hash.AddValue(PeakBandwidthInGbps);
        hash.AddValue(DefaultEnaQueueCountPerInterface);
        hash.AddValue(MaximumEnaQueueCount);
        hash.AddValue(MaximumEnaQueueCountPerInterface);
        hash.AddValue(InterfaceTypes);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
