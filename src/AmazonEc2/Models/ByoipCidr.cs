using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Extensions;
using AmazonEc2.Core.Models;
using AmazonEc2.Models.Enums;

namespace AmazonEc2.Models;

public record ByoipCidr
{
    /// <summary>
    /// The address range, in CIDR notation.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Cidr")]
    public string? Cidr { get; init; }

    /// <summary>
    /// The description of the address range.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Description")]
    public string? Description { get; init; }

    /// <summary>
    /// The BYOIP CIDR associations with ASNs.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AsnAssociations")]
    public IReadOnlyList<AsnAssociationAmazonElasticComputeCloudOperationsApi>? AsnAssociations { get; init; }

    /// <summary>
    /// Upon success, contains the ID of the address pool. Otherwise, contains an error message.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("StatusMessage")]
    public string? StatusMessage { get; init; }

    /// <summary>
    /// The state of the address range. advertised: The address range is being advertised to the internet by Amazon Web Services. deprovisioned: The address range is deprovisioned. failed-deprovision: The request to deprovision the address range was unsuccessful. Ensure that all EIPs from the range have been deallocated and try again. failed-provision: The request to provision the address range was unsuccessful. pending-deprovision: You’ve submitted a request to deprovision an address range and it's pending. pending-provision: You’ve submitted a request to provision an address range and it's pending.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("State")]
    public StateByoipCidr? State { get; init; }

    /// <summary>
    /// If you have Local Zones enabled, you can choose a network border group for Local Zones when you provision and advertise a BYOIPv4 CIDR. Choose the network border group carefully as the EIP and the Amazon Web Services resource it is associated with must reside in the same network border group. You can provision BYOIP address ranges to and advertise them in the following Local Zone network border groups: us-east-1-dfw-2 us-west-2-lax-1 us-west-2-phx-2 You cannot provision or advertise BYOIPv6 address ranges in Local Zones at this time.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("NetworkBorderGroup")]
    public string? NetworkBorderGroup { get; init; }

    /// <summary>
    /// Specifies the advertisement method for the BYOIP CIDR. Valid values are: unicast: IP is advertised from a single location (regional services like EC2) anycast: IP is advertised from multiple global locations simultaneously (global services like CloudFront) For more information, see Bring your own IP to CloudFront using IPAM in the Amazon VPC IPAM User Guide.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AdvertisementType")]
    public string? AdvertisementType { get; init; }

    /// <summary>
    /// The ID of the address pool associated with the CIDR.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PoolId")]
    public string? PoolId { get; init; }

    /// <summary>
    /// The ID of the IPAM pool associated with the CIDR.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("IpamPoolId")]
    public string? IpamPoolId { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ByoipCidr? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Cidr.ValueEquals(other.Cidr)
            && Description.ValueEquals(other.Description)
            && AsnAssociations.ValueEquals(other.AsnAssociations)
            && StatusMessage.ValueEquals(other.StatusMessage)
            && State.ValueEquals(other.State)
            && NetworkBorderGroup.ValueEquals(other.NetworkBorderGroup)
            && AdvertisementType.ValueEquals(other.AdvertisementType)
            && PoolId.ValueEquals(other.PoolId)
            && IpamPoolId.ValueEquals(other.IpamPoolId)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Cidr);
        hash.AddValue(Description);
        hash.AddValue(AsnAssociations);
        hash.AddValue(StatusMessage);
        hash.AddValue(State);
        hash.AddValue(NetworkBorderGroup);
        hash.AddValue(AdvertisementType);
        hash.AddValue(PoolId);
        hash.AddValue(IpamPoolId);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
