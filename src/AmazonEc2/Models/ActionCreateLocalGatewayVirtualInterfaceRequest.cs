using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Extensions;
using AmazonEc2.Core.Models;

namespace AmazonEc2.Models;

public record ActionCreateLocalGatewayVirtualInterfaceRequest
{
    [JsonPropertyName("Action")]
    public string Action { get; } = "CreateLocalGatewayVirtualInterface";

    [JsonPropertyName("Version")]
    public string Version { get; } = "2016-11-15";

    /// <summary>
    /// The ID of the local gateway virtual interface group.
    /// </summary>
    [JsonPropertyName("LocalGatewayVirtualInterfaceGroupId")]
    public required string LocalGatewayVirtualInterfaceGroupId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// References the Link Aggregation Group (LAG) that connects the Outpost to on-premises network devices.
    /// </summary>
    [JsonPropertyName("OutpostLagId")]
    public required string OutpostLagId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The virtual local area network (VLAN) used for the local gateway virtual interface.
    /// </summary>
    [JsonPropertyName("Vlan")]
    public required int Vlan { get; init; }

    /// <summary>
    /// The IP address assigned to the local gateway virtual interface on the Outpost side. Only IPv4 is supported.
    /// </summary>
    [JsonPropertyName("LocalAddress")]
    public required string LocalAddress
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The peer IP address for the local gateway virtual interface. Only IPv4 is supported.
    /// </summary>
    [JsonPropertyName("PeerAddress")]
    public required string PeerAddress
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The Autonomous System Number (ASN) of the Border Gateway Protocol (BGP) peer.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PeerBgpAsn")]
    public int? PeerBgpAsn { get; init; }

    /// <summary>
    /// The tags to apply to a resource when the local gateway virtual interface is being created.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TagSpecifications")]
    public IReadOnlyList<TagSpecification>? TagSpecifications { get; init; }

    /// <summary>
    /// Checks whether you have the required permissions for the action, without actually making the request, and provides an error response. If you have the required permissions, the error response is DryRunOperation. Otherwise, it is UnauthorizedOperation.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DryRun")]
    public bool? DryRun { get; init; }

    /// <summary>
    /// The extended 32-bit ASN of the BGP peer for use with larger ASN values.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PeerBgpAsnExtended")]
    public int? PeerBgpAsnExtended { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ActionCreateLocalGatewayVirtualInterfaceRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Action.ValueEquals(other.Action)
            && Version.ValueEquals(other.Version)
            && LocalGatewayVirtualInterfaceGroupId.ValueEquals(other.LocalGatewayVirtualInterfaceGroupId)
            && OutpostLagId.ValueEquals(other.OutpostLagId)
            && Vlan.ValueEquals(other.Vlan)
            && LocalAddress.ValueEquals(other.LocalAddress)
            && PeerAddress.ValueEquals(other.PeerAddress)
            && PeerBgpAsn.ValueEquals(other.PeerBgpAsn)
            && TagSpecifications.ValueEquals(other.TagSpecifications)
            && DryRun.ValueEquals(other.DryRun)
            && PeerBgpAsnExtended.ValueEquals(other.PeerBgpAsnExtended)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Action);
        hash.AddValue(Version);
        hash.AddValue(LocalGatewayVirtualInterfaceGroupId);
        hash.AddValue(OutpostLagId);
        hash.AddValue(Vlan);
        hash.AddValue(LocalAddress);
        hash.AddValue(PeerAddress);
        hash.AddValue(PeerBgpAsn);
        hash.AddValue(TagSpecifications);
        hash.AddValue(DryRun);
        hash.AddValue(PeerBgpAsnExtended);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
