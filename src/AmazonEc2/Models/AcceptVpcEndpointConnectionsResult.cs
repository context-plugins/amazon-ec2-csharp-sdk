using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Extensions;
using AmazonEc2.Core.Models;

namespace AmazonEc2.Models;

public record AcceptVpcEndpointConnectionsResult
{
    /// <summary>
    /// Information about the interface endpoints that were not accepted, if applicable.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Unsuccessful")]
    public IReadOnlyList<UnsuccessfulItem>? Unsuccessful { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(AcceptVpcEndpointConnectionsResult? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Unsuccessful.ValueEquals(other.Unsuccessful)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Unsuccessful);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
