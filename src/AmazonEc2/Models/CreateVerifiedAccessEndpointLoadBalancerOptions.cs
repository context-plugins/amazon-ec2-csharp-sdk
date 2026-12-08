using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Extensions;
using AmazonEc2.Core.Models;
using AmazonEc2.Models.Enums;

namespace AmazonEc2.Models;

public record CreateVerifiedAccessEndpointLoadBalancerOptions
{
    /// <summary>
    /// The IP protocol.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Protocol")]
    public ProtocolVariantErathj? Protocol { get; init; }

    /// <summary>
    /// The IP port number.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Port")]
    public int? Port { get; init; }

    /// <summary>
    /// The ARN of the load balancer.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LoadBalancerArn")]
    public string? LoadBalancerArn { get; init; }

    /// <summary>
    /// The IDs of the subnets. You can specify only one subnet per Availability Zone.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SubnetIds")]
    public IReadOnlyList<string>? SubnetIds { get; init; }

    /// <summary>
    /// The port ranges.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PortRanges")]
    public IReadOnlyList<CreateVerifiedAccessEndpointPortRange>? PortRanges { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(CreateVerifiedAccessEndpointLoadBalancerOptions? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Protocol.ValueEquals(other.Protocol)
            && Port.ValueEquals(other.Port)
            && LoadBalancerArn.ValueEquals(other.LoadBalancerArn)
            && SubnetIds.ValueEquals(other.SubnetIds)
            && PortRanges.ValueEquals(other.PortRanges)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Protocol);
        hash.AddValue(Port);
        hash.AddValue(LoadBalancerArn);
        hash.AddValue(SubnetIds);
        hash.AddValue(PortRanges);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
