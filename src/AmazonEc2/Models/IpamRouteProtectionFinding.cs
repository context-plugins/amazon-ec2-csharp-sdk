using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Extensions;
using AmazonEc2.Core.Models;
using AmazonEc2.Models.Enums;

namespace AmazonEc2.Models;

public record IpamRouteProtectionFinding
{
    /// <summary>
    /// The ID of the resource owner.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ResourceOwnerId")]
    public string? ResourceOwnerId { get; init; }

    /// <summary>
    /// The Amazon Web Services Region of the resource.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ResourceRegion")]
    public string? ResourceRegion { get; init; }

    /// <summary>
    /// The ID of the IPAM pool associated with the finding.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("IpamPoolId")]
    public string? IpamPoolId { get; init; }

    /// <summary>
    /// The IP address prefix in CIDR notation.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Cidr")]
    public string? Cidr { get; init; }

    /// <summary>
    /// The state of the BYOIP CIDR. Possible values: advertised - The CIDR is being advertised. deprovisioned - The CIDR has been deprovisioned. failed-deprovision - Deprovisioning failed. failed-provision - Provisioning failed. pending-deprovision - Deprovisioning is in progress. pending-provision - Provisioning is in progress. provisioned - The CIDR is provisioned. provisioned-not-publicly-advertisable - The CIDR is provisioned but not publicly advertisable.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("State")]
    public StateAdvertised? State { get; init; }

    /// <summary>
    /// The advertisement type. Possible values: regional - The IP address is advertised from a single location (regional services such as Amazon EC2). global - The IP address is advertised from multiple global locations simultaneously (global services such as Amazon CloudFront).
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AdvertisementType")]
    public AdvertisementTypeIpamRouteProtectionFinding? AdvertisementType { get; init; }

    /// <summary>
    /// The network border group.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("NetworkBorderGroup")]
    public string? NetworkBorderGroup { get; init; }

    /// <summary>
    /// The ID of the BYOIP pool.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PoolId")]
    public string? PoolId { get; init; }

    /// <summary>
    /// The Autonomous System Number (ASN) that originates the route.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Asn")]
    public string? Asn { get; init; }

    /// <summary>
    /// The RPKI validation status of the route. Possible values: valid - The route has a matching ROA that covers the prefix and origin ASN. invalid - The route has a ROA for the prefix, but the origin ASN or prefix length does not match. unknown - No ROA exists for the prefix, so RPKI validation cannot be performed.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RpkiStatus")]
    public RpkiStatus? RpkiStatus { get; init; }

    /// <summary>
    /// The RPKI enforcement strength for the route. Possible values: strict - Invalid routes are rejected. permissive - Invalid routes are accepted but flagged.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RpkiStrength")]
    public RpkiStrength? RpkiStrength { get; init; }

    /// <summary>
    /// The Route Origin Authorizations (ROAs) that cover the prefix.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Roas")]
    public IReadOnlyList<IpamRouteOriginAuthorization>? Roas { get; init; }

    /// <summary>
    /// The overlapping routes detected for this prefix.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RouteOverlaps")]
    public IReadOnlyList<IpamRouteOverlap>? RouteOverlaps { get; init; }

    /// <summary>
    /// The time when the route was last sampled.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SampleTime")]
    public DateTimeOffset? SampleTime { get; init; }

    /// <summary>
    /// The time when the ROA data was last sampled.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RoaSampleTime")]
    public DateTimeOffset? RoaSampleTime { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(IpamRouteProtectionFinding? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return ResourceOwnerId.ValueEquals(other.ResourceOwnerId)
            && ResourceRegion.ValueEquals(other.ResourceRegion)
            && IpamPoolId.ValueEquals(other.IpamPoolId)
            && Cidr.ValueEquals(other.Cidr)
            && State.ValueEquals(other.State)
            && AdvertisementType.ValueEquals(other.AdvertisementType)
            && NetworkBorderGroup.ValueEquals(other.NetworkBorderGroup)
            && PoolId.ValueEquals(other.PoolId)
            && Asn.ValueEquals(other.Asn)
            && RpkiStatus.ValueEquals(other.RpkiStatus)
            && RpkiStrength.ValueEquals(other.RpkiStrength)
            && Roas.ValueEquals(other.Roas)
            && RouteOverlaps.ValueEquals(other.RouteOverlaps)
            && SampleTime.ValueEquals(other.SampleTime)
            && RoaSampleTime.ValueEquals(other.RoaSampleTime)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(ResourceOwnerId);
        hash.AddValue(ResourceRegion);
        hash.AddValue(IpamPoolId);
        hash.AddValue(Cidr);
        hash.AddValue(State);
        hash.AddValue(AdvertisementType);
        hash.AddValue(NetworkBorderGroup);
        hash.AddValue(PoolId);
        hash.AddValue(Asn);
        hash.AddValue(RpkiStatus);
        hash.AddValue(RpkiStrength);
        hash.AddValue(Roas);
        hash.AddValue(RouteOverlaps);
        hash.AddValue(SampleTime);
        hash.AddValue(RoaSampleTime);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
