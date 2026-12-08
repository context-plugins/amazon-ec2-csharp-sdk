using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Extensions;
using AmazonEc2.Core.Models;
using AmazonEc2.Models.Enums;

namespace AmazonEc2.Models;

public record ServiceConfiguration
{
    /// <summary>
    /// The type of service.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ServiceType")]
    public IReadOnlyList<ServiceTypeDetail>? ServiceType { get; init; }

    /// <summary>
    /// The ID of the service.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ServiceId")]
    public string? ServiceId { get; init; }

    /// <summary>
    /// The name of the service.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ServiceName")]
    public string? ServiceName { get; init; }

    /// <summary>
    /// The service state.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ServiceState")]
    public ServiceState? ServiceState { get; init; }

    /// <summary>
    /// The IDs of the Availability Zones in which the service is available. Either AvailabilityZone or AvailabilityZoneId can be specified, but not both
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AvailabilityZoneIds")]
    public IReadOnlyList<string>? AvailabilityZoneIds { get; init; }

    /// <summary>
    /// The Availability Zones in which the service is available. Either AvailabilityZone or AvailabilityZoneId can be specified, but not both
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AvailabilityZones")]
    public IReadOnlyList<string>? AvailabilityZones { get; init; }

    /// <summary>
    /// Indicates whether requests from other Amazon Web Services accounts to create an endpoint to the service must first be accepted.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AcceptanceRequired")]
    public bool? AcceptanceRequired { get; init; }

    /// <summary>
    /// Indicates whether the service manages its VPC endpoints. Management of the service VPC endpoints using the VPC endpoint API is restricted.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ManagesVpcEndpoints")]
    public bool? ManagesVpcEndpoints { get; init; }

    /// <summary>
    /// The Amazon Resource Names (ARNs) of the Network Load Balancers for the service.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("NetworkLoadBalancerArns")]
    public IReadOnlyList<string>? NetworkLoadBalancerArns { get; init; }

    /// <summary>
    /// The Amazon Resource Names (ARNs) of the Gateway Load Balancers for the service.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("GatewayLoadBalancerArns")]
    public IReadOnlyList<string>? GatewayLoadBalancerArns { get; init; }

    /// <summary>
    /// The supported IP address types.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SupportedIpAddressTypes")]
    public IReadOnlyList<SupportedIpAddressType>? SupportedIpAddressTypes { get; init; }

    /// <summary>
    /// The DNS names for the service.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("BaseEndpointDnsNames")]
    public IReadOnlyList<string>? BaseEndpointDnsNames { get; init; }

    /// <summary>
    /// The private DNS name for the service.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PrivateDnsName")]
    public string? PrivateDnsName { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PrivateDnsNameConfiguration")]
    public PrivateDnsNameConfiguration? PrivateDnsNameConfiguration { get; init; }

    /// <summary>
    /// The payer responsibility.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PayerResponsibility")]
    public PayerResponsibility? PayerResponsibility { get; init; }

    /// <summary>
    /// The tags assigned to the service.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Tags")]
    public IReadOnlyList<Tag>? Tags { get; init; }

    /// <summary>
    /// The supported Regions.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SupportedRegions")]
    public IReadOnlyList<SupportedRegionDetail>? SupportedRegions { get; init; }

    /// <summary>
    /// Indicates whether consumers can access the service from a Region other than the Region where the service is hosted.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RemoteAccessEnabled")]
    public bool? RemoteAccessEnabled { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ServiceConfiguration? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return ServiceType.ValueEquals(other.ServiceType)
            && ServiceId.ValueEquals(other.ServiceId)
            && ServiceName.ValueEquals(other.ServiceName)
            && ServiceState.ValueEquals(other.ServiceState)
            && AvailabilityZoneIds.ValueEquals(other.AvailabilityZoneIds)
            && AvailabilityZones.ValueEquals(other.AvailabilityZones)
            && AcceptanceRequired.ValueEquals(other.AcceptanceRequired)
            && ManagesVpcEndpoints.ValueEquals(other.ManagesVpcEndpoints)
            && NetworkLoadBalancerArns.ValueEquals(other.NetworkLoadBalancerArns)
            && GatewayLoadBalancerArns.ValueEquals(other.GatewayLoadBalancerArns)
            && SupportedIpAddressTypes.ValueEquals(other.SupportedIpAddressTypes)
            && BaseEndpointDnsNames.ValueEquals(other.BaseEndpointDnsNames)
            && PrivateDnsName.ValueEquals(other.PrivateDnsName)
            && PrivateDnsNameConfiguration.ValueEquals(other.PrivateDnsNameConfiguration)
            && PayerResponsibility.ValueEquals(other.PayerResponsibility)
            && Tags.ValueEquals(other.Tags)
            && SupportedRegions.ValueEquals(other.SupportedRegions)
            && RemoteAccessEnabled.ValueEquals(other.RemoteAccessEnabled)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(ServiceType);
        hash.AddValue(ServiceId);
        hash.AddValue(ServiceName);
        hash.AddValue(ServiceState);
        hash.AddValue(AvailabilityZoneIds);
        hash.AddValue(AvailabilityZones);
        hash.AddValue(AcceptanceRequired);
        hash.AddValue(ManagesVpcEndpoints);
        hash.AddValue(NetworkLoadBalancerArns);
        hash.AddValue(GatewayLoadBalancerArns);
        hash.AddValue(SupportedIpAddressTypes);
        hash.AddValue(BaseEndpointDnsNames);
        hash.AddValue(PrivateDnsName);
        hash.AddValue(PrivateDnsNameConfiguration);
        hash.AddValue(PayerResponsibility);
        hash.AddValue(Tags);
        hash.AddValue(SupportedRegions);
        hash.AddValue(RemoteAccessEnabled);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
