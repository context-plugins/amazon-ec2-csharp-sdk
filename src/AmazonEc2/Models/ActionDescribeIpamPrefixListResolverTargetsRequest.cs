using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Extensions;
using AmazonEc2.Core.Models;

namespace AmazonEc2.Models;

public record ActionDescribeIpamPrefixListResolverTargetsRequest
{
    [JsonPropertyName("Action")]
    public string Action { get; } = "DescribeIpamPrefixListResolverTargets";

    [JsonPropertyName("Version")]
    public string Version { get; } = "2016-11-15";

    /// <summary>
    /// A check for whether you have the required permissions for the action without actually making the request and provides an error response. If you have the required permissions, the error response is DryRunOperation. Otherwise, it is UnauthorizedOperation.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DryRun")]
    public bool? DryRun { get; init; }

    /// <summary>
    /// One or more filters to limit the results.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Filters")]
    public IReadOnlyList<Filter>? Filters { get; init; }

    /// <summary>
    /// The maximum number of items to return for this request. To get the next page of items, make another request with the token returned in the output. For more information, see Pagination.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("MaxResults")]
    public int? MaxResults { get; init; }

    /// <summary>
    /// The token for the next page of results.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("NextToken")]
    public string? NextToken { get; init; }

    /// <summary>
    /// The IDs of the IPAM prefix list resolver Targets to describe. If not specified, all targets in your account are described.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("IpamPrefixListResolverTargetIds")]
    public IReadOnlyList<string>? IpamPrefixListResolverTargetIds { get; init; }

    /// <summary>
    /// The ID of the IPAM prefix list resolver to filter targets by. Only targets associated with this resolver will be returned.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("IpamPrefixListResolverId")]
    public string? IpamPrefixListResolverId { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ActionDescribeIpamPrefixListResolverTargetsRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Action.ValueEquals(other.Action)
            && Version.ValueEquals(other.Version)
            && DryRun.ValueEquals(other.DryRun)
            && Filters.ValueEquals(other.Filters)
            && MaxResults.ValueEquals(other.MaxResults)
            && NextToken.ValueEquals(other.NextToken)
            && IpamPrefixListResolverTargetIds.ValueEquals(other.IpamPrefixListResolverTargetIds)
            && IpamPrefixListResolverId.ValueEquals(other.IpamPrefixListResolverId)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Action);
        hash.AddValue(Version);
        hash.AddValue(DryRun);
        hash.AddValue(Filters);
        hash.AddValue(MaxResults);
        hash.AddValue(NextToken);
        hash.AddValue(IpamPrefixListResolverTargetIds);
        hash.AddValue(IpamPrefixListResolverId);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
