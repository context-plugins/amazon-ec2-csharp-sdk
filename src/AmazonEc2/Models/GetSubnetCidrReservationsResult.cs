using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Extensions;
using AmazonEc2.Core.Models;

namespace AmazonEc2.Models;

public record GetSubnetCidrReservationsResult
{
    /// <summary>
    /// Information about the IPv4 subnet CIDR reservations.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SubnetIpv4CidrReservations")]
    public IReadOnlyList<SubnetCidrReservation>? SubnetIpv4CidrReservations { get; init; }

    /// <summary>
    /// Information about the IPv6 subnet CIDR reservations.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SubnetIpv6CidrReservations")]
    public IReadOnlyList<SubnetCidrReservation>? SubnetIpv6CidrReservations { get; init; }

    /// <summary>
    /// The token to use to retrieve the next page of results. This value is null when there are no more results to return.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("NextToken")]
    public string? NextToken { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(GetSubnetCidrReservationsResult? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return SubnetIpv4CidrReservations.ValueEquals(other.SubnetIpv4CidrReservations)
            && SubnetIpv6CidrReservations.ValueEquals(other.SubnetIpv6CidrReservations)
            && NextToken.ValueEquals(other.NextToken)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(SubnetIpv4CidrReservations);
        hash.AddValue(SubnetIpv6CidrReservations);
        hash.AddValue(NextToken);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
