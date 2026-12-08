using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Extensions;
using AmazonEc2.Core.Models;

namespace AmazonEc2.Models;

public record GetCoipPoolUsageResult
{
    /// <summary>
    /// The ID of the customer-owned address pool.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CoipPoolId")]
    public string? CoipPoolId { get; init; }

    /// <summary>
    /// Information about the address usage.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CoipAddressUsages")]
    public IReadOnlyList<CoipAddressUsage>? CoipAddressUsages { get; init; }

    /// <summary>
    /// The ID of the local gateway route table.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LocalGatewayRouteTableId")]
    public string? LocalGatewayRouteTableId { get; init; }

    /// <summary>
    /// The token to use to retrieve the next page of results. This value is null when there are no more results to return.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("NextToken")]
    public string? NextToken { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(GetCoipPoolUsageResult? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return CoipPoolId.ValueEquals(other.CoipPoolId)
            && CoipAddressUsages.ValueEquals(other.CoipAddressUsages)
            && LocalGatewayRouteTableId.ValueEquals(other.LocalGatewayRouteTableId)
            && NextToken.ValueEquals(other.NextToken)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(CoipPoolId);
        hash.AddValue(CoipAddressUsages);
        hash.AddValue(LocalGatewayRouteTableId);
        hash.AddValue(NextToken);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
