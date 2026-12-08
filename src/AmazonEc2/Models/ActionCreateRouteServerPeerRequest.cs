using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Extensions;
using AmazonEc2.Core.Models;

namespace AmazonEc2.Models;

public record ActionCreateRouteServerPeerRequest
{
    [JsonPropertyName("Action")]
    public string Action { get; } = "CreateRouteServerPeer";

    [JsonPropertyName("Version")]
    public string Version { get; } = "2016-11-15";

    /// <summary>
    /// The ID of the route server endpoint for which to create a peer.
    /// </summary>
    [JsonPropertyName("RouteServerEndpointId")]
    public required string RouteServerEndpointId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The IPv4 address of the peer device.
    /// </summary>
    [JsonPropertyName("PeerAddress")]
    public required string PeerAddress
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("BgpOptions")]
    public required RouteServerBgpOptionsRequest BgpOptions
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// A check for whether you have the required permissions for the action without actually making the request and provides an error response. If you have the required permissions, the error response is DryRunOperation. Otherwise, it is UnauthorizedOperation.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DryRun")]
    public bool? DryRun { get; init; }

    /// <summary>
    /// The tags to apply to the route server peer during creation.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TagSpecifications")]
    public IReadOnlyList<TagSpecification>? TagSpecifications { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ActionCreateRouteServerPeerRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Action.ValueEquals(other.Action)
            && Version.ValueEquals(other.Version)
            && RouteServerEndpointId.ValueEquals(other.RouteServerEndpointId)
            && PeerAddress.ValueEquals(other.PeerAddress)
            && BgpOptions.ValueEquals(other.BgpOptions)
            && DryRun.ValueEquals(other.DryRun)
            && TagSpecifications.ValueEquals(other.TagSpecifications)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Action);
        hash.AddValue(Version);
        hash.AddValue(RouteServerEndpointId);
        hash.AddValue(PeerAddress);
        hash.AddValue(BgpOptions);
        hash.AddValue(DryRun);
        hash.AddValue(TagSpecifications);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
