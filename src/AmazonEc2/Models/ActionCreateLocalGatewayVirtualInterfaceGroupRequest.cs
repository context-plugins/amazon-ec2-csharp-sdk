using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Extensions;
using AmazonEc2.Core.Models;

namespace AmazonEc2.Models;

public record ActionCreateLocalGatewayVirtualInterfaceGroupRequest
{
    [JsonPropertyName("Action")]
    public string Action { get; } = "CreateLocalGatewayVirtualInterfaceGroup";

    [JsonPropertyName("Version")]
    public string Version { get; } = "2016-11-15";

    /// <summary>
    /// The ID of the local gateway.
    /// </summary>
    [JsonPropertyName("LocalGatewayId")]
    public required string LocalGatewayId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The Autonomous System Number(ASN) for the local Border Gateway Protocol (BGP).
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LocalBgpAsn")]
    public int? LocalBgpAsn { get; init; }

    /// <summary>
    /// The extended 32-bit ASN for the local BGP configuration.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LocalBgpAsnExtended")]
    public int? LocalBgpAsnExtended { get; init; }

    /// <summary>
    /// The tags to apply to the local gateway virtual interface group when the resource is being created.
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

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ActionCreateLocalGatewayVirtualInterfaceGroupRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Action.ValueEquals(other.Action)
            && Version.ValueEquals(other.Version)
            && LocalGatewayId.ValueEquals(other.LocalGatewayId)
            && LocalBgpAsn.ValueEquals(other.LocalBgpAsn)
            && LocalBgpAsnExtended.ValueEquals(other.LocalBgpAsnExtended)
            && TagSpecifications.ValueEquals(other.TagSpecifications)
            && DryRun.ValueEquals(other.DryRun)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Action);
        hash.AddValue(Version);
        hash.AddValue(LocalGatewayId);
        hash.AddValue(LocalBgpAsn);
        hash.AddValue(LocalBgpAsnExtended);
        hash.AddValue(TagSpecifications);
        hash.AddValue(DryRun);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
