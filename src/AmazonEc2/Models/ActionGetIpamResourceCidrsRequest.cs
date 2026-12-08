using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Extensions;
using AmazonEc2.Core.Models;
using AmazonEc2.Models.Enums;

namespace AmazonEc2.Models;

public record ActionGetIpamResourceCidrsRequest
{
    [JsonPropertyName("Action")]
    public string Action { get; } = "GetIpamResourceCidrs";

    [JsonPropertyName("Version")]
    public string Version { get; } = "2016-11-15";

    /// <summary>
    /// A check for whether you have the required permissions for the action without actually making the request and provides an error response. If you have the required permissions, the error response is DryRunOperation. Otherwise, it is UnauthorizedOperation.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DryRun")]
    public bool? DryRun { get; init; }

    /// <summary>
    /// One or more filters for the request. For more information about filtering, see Filtering CLI output.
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
    /// The ID of the scope that the resource is in.
    /// </summary>
    [JsonPropertyName("IpamScopeId")]
    public required string IpamScopeId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The ID of the IPAM pool that the resource is in.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("IpamPoolId")]
    public string? IpamPoolId { get; init; }

    /// <summary>
    /// The ID of the resource.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ResourceId")]
    public string? ResourceId { get; init; }

    /// <summary>
    /// The resource type.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ResourceType")]
    public ResourceTypeEip? ResourceType { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ResourceTag")]
    public RequestIpamResourceTag? ResourceTag { get; init; }

    /// <summary>
    /// The ID of the Amazon Web Services account that owns the resource.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ResourceOwner")]
    public string? ResourceOwner { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ActionGetIpamResourceCidrsRequest? other)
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
            && IpamScopeId.ValueEquals(other.IpamScopeId)
            && IpamPoolId.ValueEquals(other.IpamPoolId)
            && ResourceId.ValueEquals(other.ResourceId)
            && ResourceType.ValueEquals(other.ResourceType)
            && ResourceTag.ValueEquals(other.ResourceTag)
            && ResourceOwner.ValueEquals(other.ResourceOwner)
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
        hash.AddValue(IpamScopeId);
        hash.AddValue(IpamPoolId);
        hash.AddValue(ResourceId);
        hash.AddValue(ResourceType);
        hash.AddValue(ResourceTag);
        hash.AddValue(ResourceOwner);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
