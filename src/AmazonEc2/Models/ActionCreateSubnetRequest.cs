using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Extensions;
using AmazonEc2.Core.Models;

namespace AmazonEc2.Models;

public record ActionCreateSubnetRequest
{
    [JsonPropertyName("Action")]
    public string Action { get; } = "CreateSubnet";

    [JsonPropertyName("Version")]
    public string Version { get; } = "2016-11-15";

    /// <summary>
    /// The tags to assign to the subnet.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TagSpecifications")]
    public IReadOnlyList<TagSpecification>? TagSpecifications { get; init; }

    /// <summary>
    /// The Availability Zone or Local Zone for the subnet. Default: Amazon Web Services selects one for you. If you create more than one subnet in your VPC, we do not necessarily select a different zone for each subnet. To create a subnet in a Local Zone, set this value to the Local Zone ID, for example us-west-2-lax-1a. For information about the Regions that support Local Zones, see Available Local Zones. To create a subnet in an Outpost, set this value to the Availability Zone for the Outpost and specify the Outpost ARN.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AvailabilityZone")]
    public string? AvailabilityZone { get; init; }

    /// <summary>
    /// The AZ ID or the Local Zone ID of the subnet.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AvailabilityZoneId")]
    public string? AvailabilityZoneId { get; init; }

    /// <summary>
    /// The IPv4 network range for the subnet, in CIDR notation. For example, 10.0.0.0/24. We modify the specified CIDR block to its canonical form; for example, if you specify 100.68.0.18/18, we modify it to 100.68.0.0/18. This parameter is not supported for an IPv6 only subnet.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CidrBlock")]
    public string? CidrBlock { get; init; }

    /// <summary>
    /// The IPv6 network range for the subnet, in CIDR notation. This parameter is required for an IPv6 only subnet.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Ipv6CidrBlock")]
    public string? Ipv6CidrBlock { get; init; }

    /// <summary>
    /// The Amazon Resource Name (ARN) of the Outpost. If you specify an Outpost ARN, you must also specify the Availability Zone of the Outpost subnet.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("OutpostArn")]
    public string? OutpostArn { get; init; }

    /// <summary>
    /// The ID of the VPC.
    /// </summary>
    [JsonPropertyName("VpcId")]
    public required string VpcId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Indicates whether to create an IPv6 only subnet.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Ipv6Native")]
    public bool? Ipv6Native { get; init; }

    /// <summary>
    /// An IPv4 IPAM pool ID for the subnet.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Ipv4IpamPoolId")]
    public string? Ipv4IpamPoolId { get; init; }

    /// <summary>
    /// An IPv4 netmask length for the subnet.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Ipv4NetmaskLength")]
    public int? Ipv4NetmaskLength { get; init; }

    /// <summary>
    /// An IPv6 IPAM pool ID for the subnet.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Ipv6IpamPoolId")]
    public string? Ipv6IpamPoolId { get; init; }

    /// <summary>
    /// An IPv6 netmask length for the subnet.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Ipv6NetmaskLength")]
    public int? Ipv6NetmaskLength { get; init; }

    /// <summary>
    /// Checks whether you have the required permissions for the action, without actually making the request, and provides an error response. If you have the required permissions, the error response is DryRunOperation. Otherwise, it is UnauthorizedOperation.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DryRun")]
    public bool? DryRun { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ActionCreateSubnetRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Action.ValueEquals(other.Action)
            && Version.ValueEquals(other.Version)
            && TagSpecifications.ValueEquals(other.TagSpecifications)
            && AvailabilityZone.ValueEquals(other.AvailabilityZone)
            && AvailabilityZoneId.ValueEquals(other.AvailabilityZoneId)
            && CidrBlock.ValueEquals(other.CidrBlock)
            && Ipv6CidrBlock.ValueEquals(other.Ipv6CidrBlock)
            && OutpostArn.ValueEquals(other.OutpostArn)
            && VpcId.ValueEquals(other.VpcId)
            && Ipv6Native.ValueEquals(other.Ipv6Native)
            && Ipv4IpamPoolId.ValueEquals(other.Ipv4IpamPoolId)
            && Ipv4NetmaskLength.ValueEquals(other.Ipv4NetmaskLength)
            && Ipv6IpamPoolId.ValueEquals(other.Ipv6IpamPoolId)
            && Ipv6NetmaskLength.ValueEquals(other.Ipv6NetmaskLength)
            && DryRun.ValueEquals(other.DryRun)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Action);
        hash.AddValue(Version);
        hash.AddValue(TagSpecifications);
        hash.AddValue(AvailabilityZone);
        hash.AddValue(AvailabilityZoneId);
        hash.AddValue(CidrBlock);
        hash.AddValue(Ipv6CidrBlock);
        hash.AddValue(OutpostArn);
        hash.AddValue(VpcId);
        hash.AddValue(Ipv6Native);
        hash.AddValue(Ipv4IpamPoolId);
        hash.AddValue(Ipv4NetmaskLength);
        hash.AddValue(Ipv6IpamPoolId);
        hash.AddValue(Ipv6NetmaskLength);
        hash.AddValue(DryRun);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
