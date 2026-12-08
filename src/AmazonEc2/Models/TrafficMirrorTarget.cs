using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Extensions;
using AmazonEc2.Core.Models;
using AmazonEc2.Models.Enums;

namespace AmazonEc2.Models;

public record TrafficMirrorTarget
{
    /// <summary>
    /// The ID of the Traffic Mirror target.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TrafficMirrorTargetId")]
    public string? TrafficMirrorTargetId { get; init; }

    /// <summary>
    /// The network interface ID that is attached to the target.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("NetworkInterfaceId")]
    public string? NetworkInterfaceId { get; init; }

    /// <summary>
    /// The Amazon Resource Name (ARN) of the Network Load Balancer.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("NetworkLoadBalancerArn")]
    public string? NetworkLoadBalancerArn { get; init; }

    /// <summary>
    /// The type of Traffic Mirror target.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Type")]
    public TypeAmazonElasticComputeCloudTrafficMirrorTargetApi? Type { get; init; }

    /// <summary>
    /// Information about the Traffic Mirror target.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Description")]
    public string? Description { get; init; }

    /// <summary>
    /// The ID of the account that owns the Traffic Mirror target.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("OwnerId")]
    public string? OwnerId { get; init; }

    /// <summary>
    /// The tags assigned to the Traffic Mirror target.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Tags")]
    public IReadOnlyList<Tag>? Tags { get; init; }

    /// <summary>
    /// The ID of the Gateway Load Balancer endpoint.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("GatewayLoadBalancerEndpointId")]
    public string? GatewayLoadBalancerEndpointId { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(TrafficMirrorTarget? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return TrafficMirrorTargetId.ValueEquals(other.TrafficMirrorTargetId)
            && NetworkInterfaceId.ValueEquals(other.NetworkInterfaceId)
            && NetworkLoadBalancerArn.ValueEquals(other.NetworkLoadBalancerArn)
            && Type.ValueEquals(other.Type)
            && Description.ValueEquals(other.Description)
            && OwnerId.ValueEquals(other.OwnerId)
            && Tags.ValueEquals(other.Tags)
            && GatewayLoadBalancerEndpointId.ValueEquals(other.GatewayLoadBalancerEndpointId)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(TrafficMirrorTargetId);
        hash.AddValue(NetworkInterfaceId);
        hash.AddValue(NetworkLoadBalancerArn);
        hash.AddValue(Type);
        hash.AddValue(Description);
        hash.AddValue(OwnerId);
        hash.AddValue(Tags);
        hash.AddValue(GatewayLoadBalancerEndpointId);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
