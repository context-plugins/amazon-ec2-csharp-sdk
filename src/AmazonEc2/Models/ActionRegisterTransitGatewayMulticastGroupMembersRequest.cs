using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Extensions;
using AmazonEc2.Core.Models;

namespace AmazonEc2.Models;

public record ActionRegisterTransitGatewayMulticastGroupMembersRequest
{
    [JsonPropertyName("Action")]
    public string Action { get; } = "RegisterTransitGatewayMulticastGroupMembers";

    [JsonPropertyName("Version")]
    public string Version { get; } = "2016-11-15";

    /// <summary>
    /// The ID of the transit gateway multicast domain.
    /// </summary>
    [JsonPropertyName("TransitGatewayMulticastDomainId")]
    public required string TransitGatewayMulticastDomainId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The IP address assigned to the transit gateway multicast group.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("GroupIpAddress")]
    public string? GroupIpAddress { get; init; }

    /// <summary>
    /// The group members' network interface IDs to register with the transit gateway multicast group.
    /// </summary>
    [JsonPropertyName("NetworkInterfaceIds")]
    public required IReadOnlyList<string> NetworkInterfaceIds
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Checks whether you have the required permissions for the action, without actually making the request, and provides an error response. If you have the required permissions, the error response is DryRunOperation. Otherwise, it is UnauthorizedOperation.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DryRun")]
    public bool? DryRun { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ActionRegisterTransitGatewayMulticastGroupMembersRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Action.ValueEquals(other.Action)
            && Version.ValueEquals(other.Version)
            && TransitGatewayMulticastDomainId.ValueEquals(other.TransitGatewayMulticastDomainId)
            && GroupIpAddress.ValueEquals(other.GroupIpAddress)
            && NetworkInterfaceIds.ValueEquals(other.NetworkInterfaceIds)
            && DryRun.ValueEquals(other.DryRun)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Action);
        hash.AddValue(Version);
        hash.AddValue(TransitGatewayMulticastDomainId);
        hash.AddValue(GroupIpAddress);
        hash.AddValue(NetworkInterfaceIds);
        hash.AddValue(DryRun);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
