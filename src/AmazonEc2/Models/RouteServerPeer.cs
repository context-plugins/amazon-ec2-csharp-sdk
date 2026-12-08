using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Extensions;
using AmazonEc2.Core.Models;
using AmazonEc2.Models.Enums;

namespace AmazonEc2.Models;

public record RouteServerPeer
{
    /// <summary>
    /// The unique identifier of the route server peer.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RouteServerPeerId")]
    public string? RouteServerPeerId { get; init; }

    /// <summary>
    /// The ID of the route server endpoint associated with this peer.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RouteServerEndpointId")]
    public string? RouteServerEndpointId { get; init; }

    /// <summary>
    /// The ID of the route server associated with this peer.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RouteServerId")]
    public string? RouteServerId { get; init; }

    /// <summary>
    /// The ID of the VPC containing the route server peer.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("VpcId")]
    public string? VpcId { get; init; }

    /// <summary>
    /// The ID of the subnet containing the route server peer.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SubnetId")]
    public string? SubnetId { get; init; }

    /// <summary>
    /// The current state of the route server peer.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("State")]
    public StateAmazonElasticComputeCloudRouteServerPeerApi? State { get; init; }

    /// <summary>
    /// The reason for any failure in peer creation or operation.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FailureReason")]
    public string? FailureReason { get; init; }

    /// <summary>
    /// The ID of the Elastic network interface for the route server endpoint.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EndpointEniId")]
    public string? EndpointEniId { get; init; }

    /// <summary>
    /// The IP address of the Elastic network interface for the route server endpoint.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EndpointEniAddress")]
    public string? EndpointEniAddress { get; init; }

    /// <summary>
    /// The IPv4 address of the peer device.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PeerAddress")]
    public string? PeerAddress { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("BgpOptions")]
    public RouteServerBgpOptions? BgpOptions { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("BgpStatus")]
    public RouteServerBgpStatus? BgpStatus { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("BfdStatus")]
    public RouteServerBfdStatus? BfdStatus { get; init; }

    /// <summary>
    /// Any tags assigned to the route server peer.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Tags")]
    public IReadOnlyList<Tag>? Tags { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(RouteServerPeer? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return RouteServerPeerId.ValueEquals(other.RouteServerPeerId)
            && RouteServerEndpointId.ValueEquals(other.RouteServerEndpointId)
            && RouteServerId.ValueEquals(other.RouteServerId)
            && VpcId.ValueEquals(other.VpcId)
            && SubnetId.ValueEquals(other.SubnetId)
            && State.ValueEquals(other.State)
            && FailureReason.ValueEquals(other.FailureReason)
            && EndpointEniId.ValueEquals(other.EndpointEniId)
            && EndpointEniAddress.ValueEquals(other.EndpointEniAddress)
            && PeerAddress.ValueEquals(other.PeerAddress)
            && BgpOptions.ValueEquals(other.BgpOptions)
            && BgpStatus.ValueEquals(other.BgpStatus)
            && BfdStatus.ValueEquals(other.BfdStatus)
            && Tags.ValueEquals(other.Tags)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(RouteServerPeerId);
        hash.AddValue(RouteServerEndpointId);
        hash.AddValue(RouteServerId);
        hash.AddValue(VpcId);
        hash.AddValue(SubnetId);
        hash.AddValue(State);
        hash.AddValue(FailureReason);
        hash.AddValue(EndpointEniId);
        hash.AddValue(EndpointEniAddress);
        hash.AddValue(PeerAddress);
        hash.AddValue(BgpOptions);
        hash.AddValue(BgpStatus);
        hash.AddValue(BfdStatus);
        hash.AddValue(Tags);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
