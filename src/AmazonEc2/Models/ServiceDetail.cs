using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Extensions;
using AmazonEc2.Core.Models;
using AmazonEc2.Models.Enums;

namespace AmazonEc2.Models;

public record ServiceDetail
{
    /// <summary>
    /// The name of the service.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ServiceName")]
    public string? ServiceName { get; init; }

    /// <summary>
    /// The ID of the endpoint service.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ServiceId")]
    public string? ServiceId { get; init; }

    /// <summary>
    /// The type of service.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ServiceType")]
    public IReadOnlyList<ServiceTypeDetail>? ServiceType { get; init; }

    /// <summary>
    /// The Region where the service is hosted.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ServiceRegion")]
    public string? ServiceRegion { get; init; }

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
    /// The Amazon Web Services account ID of the service owner.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Owner")]
    public string? Owner { get; init; }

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

    /// <summary>
    /// The private DNS names assigned to the VPC endpoint service.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PrivateDnsNames")]
    public IReadOnlyList<PrivateDnsDetails>? PrivateDnsNames { get; init; }

    /// <summary>
    /// Indicates whether the service supports endpoint policies.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("VpcEndpointPolicySupported")]
    public bool? VpcEndpointPolicySupported { get; init; }

    /// <summary>
    /// Indicates whether VPC endpoint connection requests to the service must be accepted by the service owner.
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
    /// The verification state of the VPC endpoint service. Consumers of the endpoint service cannot use the private name when the state is not verified.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PrivateDnsNameVerificationState")]
    public PrivateDnsNameVerificationState? PrivateDnsNameVerificationState { get; init; }

    /// <summary>
    /// The supported IP address types.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SupportedIpAddressTypes")]
    public IReadOnlyList<SupportedIpAddressType>? SupportedIpAddressTypes { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ServiceDetail? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return ServiceName.ValueEquals(other.ServiceName)
            && ServiceId.ValueEquals(other.ServiceId)
            && ServiceType.ValueEquals(other.ServiceType)
            && ServiceRegion.ValueEquals(other.ServiceRegion)
            && AvailabilityZoneIds.ValueEquals(other.AvailabilityZoneIds)
            && AvailabilityZones.ValueEquals(other.AvailabilityZones)
            && Owner.ValueEquals(other.Owner)
            && BaseEndpointDnsNames.ValueEquals(other.BaseEndpointDnsNames)
            && PrivateDnsName.ValueEquals(other.PrivateDnsName)
            && PrivateDnsNames.ValueEquals(other.PrivateDnsNames)
            && VpcEndpointPolicySupported.ValueEquals(other.VpcEndpointPolicySupported)
            && AcceptanceRequired.ValueEquals(other.AcceptanceRequired)
            && ManagesVpcEndpoints.ValueEquals(other.ManagesVpcEndpoints)
            && PayerResponsibility.ValueEquals(other.PayerResponsibility)
            && Tags.ValueEquals(other.Tags)
            && PrivateDnsNameVerificationState.ValueEquals(other.PrivateDnsNameVerificationState)
            && SupportedIpAddressTypes.ValueEquals(other.SupportedIpAddressTypes)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(ServiceName);
        hash.AddValue(ServiceId);
        hash.AddValue(ServiceType);
        hash.AddValue(ServiceRegion);
        hash.AddValue(AvailabilityZoneIds);
        hash.AddValue(AvailabilityZones);
        hash.AddValue(Owner);
        hash.AddValue(BaseEndpointDnsNames);
        hash.AddValue(PrivateDnsName);
        hash.AddValue(PrivateDnsNames);
        hash.AddValue(VpcEndpointPolicySupported);
        hash.AddValue(AcceptanceRequired);
        hash.AddValue(ManagesVpcEndpoints);
        hash.AddValue(PayerResponsibility);
        hash.AddValue(Tags);
        hash.AddValue(PrivateDnsNameVerificationState);
        hash.AddValue(SupportedIpAddressTypes);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
