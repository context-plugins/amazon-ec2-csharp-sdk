using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Extensions;
using AmazonEc2.Core.Models;

namespace AmazonEc2.Models;

public record ClassicLoadBalancersConfig
{
    /// <summary>
    /// One or more Classic Load Balancers.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ClassicLoadBalancers")]
    public IReadOnlyList<ClassicLoadBalancer>? ClassicLoadBalancers { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ClassicLoadBalancersConfig? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return ClassicLoadBalancers.ValueEquals(other.ClassicLoadBalancers)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(ClassicLoadBalancers);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
