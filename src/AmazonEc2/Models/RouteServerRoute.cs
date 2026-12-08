using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Extensions;
using AmazonEc2.Core.Models;
using AmazonEc2.Models.Enums;

namespace AmazonEc2.Models;

public record RouteServerRoute
{
    /// <summary>
    /// The ID of the route server endpoint that received this route.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RouteServerEndpointId")]
    public string? RouteServerEndpointId { get; init; }

    /// <summary>
    /// The ID of the route server peer that advertised this route.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RouteServerPeerId")]
    public string? RouteServerPeerId { get; init; }

    /// <summary>
    /// Details about the installation status of this route in route tables.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RouteInstallationDetails")]
    public IReadOnlyList<RouteServerRouteInstallationDetail>? RouteInstallationDetails { get; init; }

    /// <summary>
    /// The current status of the route in the routing database. Values are in-rib or in-fib depending on if the routes are in the RIB or the FIB database. The Routing Information Base (RIB) serves as a database that stores all the routing information and network topology data collected by a router or routing system, such as routes learned from BGP peers. The RIB is constantly updated as new routing information is received or existing routes change. This ensures that the route server always has the most current view of the network topology and can make optimal routing decisions. The Forwarding Informa
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RouteStatus")]
    public RouteStatus? RouteStatus { get; init; }

    /// <summary>
    /// The destination CIDR block of the route.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Prefix")]
    public string? Prefix { get; init; }

    /// <summary>
    /// The AS path attributes of the BGP route.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AsPaths")]
    public IReadOnlyList<string>? AsPaths { get; init; }

    /// <summary>
    /// The Multi-Exit Discriminator (MED) value of the BGP route.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Med")]
    public int? Med { get; init; }

    /// <summary>
    /// The IP address for the next hop.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("NextHopIp")]
    public string? NextHopIp { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(RouteServerRoute? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return RouteServerEndpointId.ValueEquals(other.RouteServerEndpointId)
            && RouteServerPeerId.ValueEquals(other.RouteServerPeerId)
            && RouteInstallationDetails.ValueEquals(other.RouteInstallationDetails)
            && RouteStatus.ValueEquals(other.RouteStatus)
            && Prefix.ValueEquals(other.Prefix)
            && AsPaths.ValueEquals(other.AsPaths)
            && Med.ValueEquals(other.Med)
            && NextHopIp.ValueEquals(other.NextHopIp)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(RouteServerEndpointId);
        hash.AddValue(RouteServerPeerId);
        hash.AddValue(RouteInstallationDetails);
        hash.AddValue(RouteStatus);
        hash.AddValue(Prefix);
        hash.AddValue(AsPaths);
        hash.AddValue(Med);
        hash.AddValue(NextHopIp);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
