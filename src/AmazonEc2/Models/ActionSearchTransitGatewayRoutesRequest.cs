using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Extensions;
using AmazonEc2.Core.Models;

namespace AmazonEc2.Models;

public record ActionSearchTransitGatewayRoutesRequest
{
    [JsonPropertyName("Action")]
    public string Action { get; } = "SearchTransitGatewayRoutes";

    [JsonPropertyName("Version")]
    public string Version { get; } = "2016-11-15";

    /// <summary>
    /// The ID of the transit gateway route table.
    /// </summary>
    [JsonPropertyName("TransitGatewayRouteTableId")]
    public required string TransitGatewayRouteTableId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// One or more filters. The possible values are: attachment.transit-gateway-attachment-id- The id of the transit gateway attachment. attachment.resource-id - The resource id of the transit gateway attachment. attachment.resource-type - The attachment resource type. Valid values are vpc | vpn | direct-connect-gateway | peering | connect. prefix-list-id - The ID of the prefix list. route-search.exact-match - The exact match of the specified filter. route-search.longest-prefix-match - The longest prefix that matches the route. route-search.subnet-of-match - The routes with a subnet that match the sp
    /// </summary>
    [JsonPropertyName("Filters")]
    public required IReadOnlyList<Filter> Filters
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The maximum number of routes to return. If a value is not provided, the default is 1000.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("MaxResults")]
    public int? MaxResults { get; init; }

    /// <summary>
    /// Checks whether you have the required permissions for the action, without actually making the request, and provides an error response. If you have the required permissions, the error response is DryRunOperation. Otherwise, it is UnauthorizedOperation.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DryRun")]
    public bool? DryRun { get; init; }

    /// <summary>
    /// The token for the next page of results.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("NextToken")]
    public string? NextToken { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ActionSearchTransitGatewayRoutesRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Action.ValueEquals(other.Action)
            && Version.ValueEquals(other.Version)
            && TransitGatewayRouteTableId.ValueEquals(other.TransitGatewayRouteTableId)
            && Filters.ValueEquals(other.Filters)
            && MaxResults.ValueEquals(other.MaxResults)
            && DryRun.ValueEquals(other.DryRun)
            && NextToken.ValueEquals(other.NextToken)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Action);
        hash.AddValue(Version);
        hash.AddValue(TransitGatewayRouteTableId);
        hash.AddValue(Filters);
        hash.AddValue(MaxResults);
        hash.AddValue(DryRun);
        hash.AddValue(NextToken);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
