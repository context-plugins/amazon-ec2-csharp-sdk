using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Extensions;
using AmazonEc2.Core.Models;

namespace AmazonEc2.Models;

public record ActionCreateLocalGatewayRouteTableVirtualInterfaceGroupAssociationRequest
{
    [JsonPropertyName("Action")]
    public string Action { get; } = "CreateLocalGatewayRouteTableVirtualInterfaceGroupAssociation";

    [JsonPropertyName("Version")]
    public string Version { get; } = "2016-11-15";

    /// <summary>
    /// The ID of the local gateway route table.
    /// </summary>
    [JsonPropertyName("LocalGatewayRouteTableId")]
    public required string LocalGatewayRouteTableId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The ID of the local gateway route table virtual interface group association.
    /// </summary>
    [JsonPropertyName("LocalGatewayVirtualInterfaceGroupId")]
    public required string LocalGatewayVirtualInterfaceGroupId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The tags assigned to the local gateway route table virtual interface group association.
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

    public virtual bool Equals(ActionCreateLocalGatewayRouteTableVirtualInterfaceGroupAssociationRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Action.ValueEquals(other.Action)
            && Version.ValueEquals(other.Version)
            && LocalGatewayRouteTableId.ValueEquals(other.LocalGatewayRouteTableId)
            && LocalGatewayVirtualInterfaceGroupId.ValueEquals(other.LocalGatewayVirtualInterfaceGroupId)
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
        hash.AddValue(LocalGatewayRouteTableId);
        hash.AddValue(LocalGatewayVirtualInterfaceGroupId);
        hash.AddValue(TagSpecifications);
        hash.AddValue(DryRun);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
