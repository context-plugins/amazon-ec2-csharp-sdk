using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Extensions;
using AmazonEc2.Core.Models;

namespace AmazonEc2.Models;

public record ActionProvisionByoipCidrRequest
{
    [JsonPropertyName("Action")]
    public string Action { get; } = "ProvisionByoipCidr";

    [JsonPropertyName("Version")]
    public string Version { get; } = "2016-11-15";

    /// <summary>
    /// The public IPv4 or IPv6 address range, in CIDR notation. The most specific IPv4 prefix that you can specify is /24. The most specific IPv6 address range that you can bring is /48 for CIDRs that are publicly advertisable and /56 for CIDRs that are not publicly advertisable. The address range cannot overlap with another address range that you've brought to this or another Region.
    /// </summary>
    [JsonPropertyName("Cidr")]
    public required string Cidr
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CidrAuthorizationContext")]
    public CidrAuthorizationContext? CidrAuthorizationContext { get; init; }

    /// <summary>
    /// (IPv6 only) Indicate whether the address range will be publicly advertised to the internet. Default: true
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PubliclyAdvertisable")]
    public bool? PubliclyAdvertisable { get; init; }

    /// <summary>
    /// A description for the address range and the address pool.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Description")]
    public string? Description { get; init; }

    /// <summary>
    /// Checks whether you have the required permissions for the action, without actually making the request, and provides an error response. If you have the required permissions, the error response is DryRunOperation. Otherwise, it is UnauthorizedOperation.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DryRun")]
    public bool? DryRun { get; init; }

    /// <summary>
    /// The tags to apply to the address pool.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PoolTagSpecifications")]
    public IReadOnlyList<TagSpecification>? PoolTagSpecifications { get; init; }

    /// <summary>
    /// Reserved.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("MultiRegion")]
    public bool? MultiRegion { get; init; }

    /// <summary>
    /// If you have Local Zones enabled, you can choose a network border group for Local Zones when you provision and advertise a BYOIPv4 CIDR. Choose the network border group carefully as the EIP and the Amazon Web Services resource it is associated with must reside in the same network border group. You can provision BYOIP address ranges to and advertise them in the following Local Zone network border groups: us-east-1-dfw-2 us-west-2-lax-1 us-west-2-phx-2 You cannot provision or advertise BYOIPv6 address ranges in Local Zones at this time.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("NetworkBorderGroup")]
    public string? NetworkBorderGroup { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ActionProvisionByoipCidrRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Action.ValueEquals(other.Action)
            && Version.ValueEquals(other.Version)
            && Cidr.ValueEquals(other.Cidr)
            && CidrAuthorizationContext.ValueEquals(other.CidrAuthorizationContext)
            && PubliclyAdvertisable.ValueEquals(other.PubliclyAdvertisable)
            && Description.ValueEquals(other.Description)
            && DryRun.ValueEquals(other.DryRun)
            && PoolTagSpecifications.ValueEquals(other.PoolTagSpecifications)
            && MultiRegion.ValueEquals(other.MultiRegion)
            && NetworkBorderGroup.ValueEquals(other.NetworkBorderGroup)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Action);
        hash.AddValue(Version);
        hash.AddValue(Cidr);
        hash.AddValue(CidrAuthorizationContext);
        hash.AddValue(PubliclyAdvertisable);
        hash.AddValue(Description);
        hash.AddValue(DryRun);
        hash.AddValue(PoolTagSpecifications);
        hash.AddValue(MultiRegion);
        hash.AddValue(NetworkBorderGroup);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
