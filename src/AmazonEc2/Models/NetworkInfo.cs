using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Extensions;
using AmazonEc2.Core.Models;
using AmazonEc2.Models.Enums;

namespace AmazonEc2.Models;

public record NetworkInfo
{
    /// <summary>
    /// The network performance.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("NetworkPerformance")]
    public string? NetworkPerformance { get; init; }

    /// <summary>
    /// The maximum number of network interfaces for the instance type.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("MaximumNetworkInterfaces")]
    public int? MaximumNetworkInterfaces { get; init; }

    /// <summary>
    /// The maximum number of physical network cards that can be allocated to the instance.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("MaximumNetworkCards")]
    public int? MaximumNetworkCards { get; init; }

    /// <summary>
    /// The index of the default network card, starting at 0.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DefaultNetworkCardIndex")]
    public int? DefaultNetworkCardIndex { get; init; }

    /// <summary>
    /// Describes the network cards for the instance type.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("NetworkCards")]
    public IReadOnlyList<NetworkCardInfo>? NetworkCards { get; init; }

    /// <summary>
    /// The maximum number of IPv4 addresses per network interface.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Ipv4AddressesPerInterface")]
    public int? Ipv4AddressesPerInterface { get; init; }

    /// <summary>
    /// The maximum number of IPv6 addresses per network interface.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Ipv6AddressesPerInterface")]
    public int? Ipv6AddressesPerInterface { get; init; }

    /// <summary>
    /// Indicates whether IPv6 is supported.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Ipv6Supported")]
    public bool? Ipv6Supported { get; init; }

    /// <summary>
    /// Indicates whether Elastic Network Adapter (ENA) is supported.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EnaSupport")]
    public EnaSupport? EnaSupport { get; init; }

    /// <summary>
    /// Indicates whether Elastic Fabric Adapter (EFA) is supported.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EfaSupported")]
    public bool? EfaSupported { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EfaInfo")]
    public EfaInfo? EfaInfo { get; init; }

    /// <summary>
    /// Indicates whether the instance type automatically encrypts in-transit traffic between instances.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EncryptionInTransitSupported")]
    public bool? EncryptionInTransitSupported { get; init; }

    /// <summary>
    /// Indicates whether the instance type supports ENA Express. ENA Express uses Amazon Web Services Scalable Reliable Datagram (SRD) technology to increase the maximum bandwidth used per stream and minimize tail latency of network traffic between EC2 instances.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EnaSrdSupported")]
    public bool? EnaSrdSupported { get; init; }

    /// <summary>
    /// A list of valid settings for configurable bandwidth weighting for the instance type, if supported.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("BandwidthWeightings")]
    public IReadOnlyList<BandwidthWeightingAmazonElasticComputeCloudOperationsApi>? BandwidthWeightings { get; init; }

    /// <summary>
    /// Indicates whether changing the number of ENA queues is supported.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FlexibleEnaQueuesSupport")]
    public FlexibleEnaQueuesSupport? FlexibleEnaQueuesSupport { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ConnectionTrackingConfiguration")]
    public DefaultConnectionTrackingConfiguration? ConnectionTrackingConfiguration { get; init; }

    /// <summary>
    /// Indicates whether secondary interface attachments from secondary network are supported.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SecondaryNetworkSupported")]
    public bool? SecondaryNetworkSupported { get; init; }

    /// <summary>
    /// The maximum number of secondary interfaces for the instance type.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("MaximumSecondaryNetworkInterfaces")]
    public int? MaximumSecondaryNetworkInterfaces { get; init; }

    /// <summary>
    /// The maximum number of IPv4 addresses per secondary interface.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Ipv4AddressesPerSecondaryInterface")]
    public int? Ipv4AddressesPerSecondaryInterface { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(NetworkInfo? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return NetworkPerformance.ValueEquals(other.NetworkPerformance)
            && MaximumNetworkInterfaces.ValueEquals(other.MaximumNetworkInterfaces)
            && MaximumNetworkCards.ValueEquals(other.MaximumNetworkCards)
            && DefaultNetworkCardIndex.ValueEquals(other.DefaultNetworkCardIndex)
            && NetworkCards.ValueEquals(other.NetworkCards)
            && Ipv4AddressesPerInterface.ValueEquals(other.Ipv4AddressesPerInterface)
            && Ipv6AddressesPerInterface.ValueEquals(other.Ipv6AddressesPerInterface)
            && Ipv6Supported.ValueEquals(other.Ipv6Supported)
            && EnaSupport.ValueEquals(other.EnaSupport)
            && EfaSupported.ValueEquals(other.EfaSupported)
            && EfaInfo.ValueEquals(other.EfaInfo)
            && EncryptionInTransitSupported.ValueEquals(other.EncryptionInTransitSupported)
            && EnaSrdSupported.ValueEquals(other.EnaSrdSupported)
            && BandwidthWeightings.ValueEquals(other.BandwidthWeightings)
            && FlexibleEnaQueuesSupport.ValueEquals(other.FlexibleEnaQueuesSupport)
            && ConnectionTrackingConfiguration.ValueEquals(other.ConnectionTrackingConfiguration)
            && SecondaryNetworkSupported.ValueEquals(other.SecondaryNetworkSupported)
            && MaximumSecondaryNetworkInterfaces.ValueEquals(other.MaximumSecondaryNetworkInterfaces)
            && Ipv4AddressesPerSecondaryInterface.ValueEquals(other.Ipv4AddressesPerSecondaryInterface)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(NetworkPerformance);
        hash.AddValue(MaximumNetworkInterfaces);
        hash.AddValue(MaximumNetworkCards);
        hash.AddValue(DefaultNetworkCardIndex);
        hash.AddValue(NetworkCards);
        hash.AddValue(Ipv4AddressesPerInterface);
        hash.AddValue(Ipv6AddressesPerInterface);
        hash.AddValue(Ipv6Supported);
        hash.AddValue(EnaSupport);
        hash.AddValue(EfaSupported);
        hash.AddValue(EfaInfo);
        hash.AddValue(EncryptionInTransitSupported);
        hash.AddValue(EnaSrdSupported);
        hash.AddValue(BandwidthWeightings);
        hash.AddValue(FlexibleEnaQueuesSupport);
        hash.AddValue(ConnectionTrackingConfiguration);
        hash.AddValue(SecondaryNetworkSupported);
        hash.AddValue(MaximumSecondaryNetworkInterfaces);
        hash.AddValue(Ipv4AddressesPerSecondaryInterface);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
