using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Extensions;
using AmazonEc2.Core.Models;
using AmazonEc2.Models.Enums;

namespace AmazonEc2.Models;

public record IpamScope
{
    /// <summary>
    /// The Amazon Web Services account ID of the owner of the scope.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("OwnerId")]
    public string? OwnerId { get; init; }

    /// <summary>
    /// The ID of the scope.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("IpamScopeId")]
    public string? IpamScopeId { get; init; }

    /// <summary>
    /// The Amazon Resource Name (ARN) of the scope.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("IpamScopeArn")]
    public string? IpamScopeArn { get; init; }

    /// <summary>
    /// The ARN of the IPAM.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("IpamArn")]
    public string? IpamArn { get; init; }

    /// <summary>
    /// The Amazon Web Services Region of the IPAM scope.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("IpamRegion")]
    public string? IpamRegion { get; init; }

    /// <summary>
    /// The type of the scope.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("IpamScopeType")]
    public IpamScopeTypeAmazonElasticComputeCloudIpamScopeApi? IpamScopeType { get; init; }

    /// <summary>
    /// Defines if the scope is the default scope or not.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("IsDefault")]
    public bool? IsDefault { get; init; }

    /// <summary>
    /// The description of the scope.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Description")]
    public string? Description { get; init; }

    /// <summary>
    /// The number of pools in the scope.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PoolCount")]
    public int? PoolCount { get; init; }

    /// <summary>
    /// The state of the IPAM scope.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("State")]
    public StateAmazonElasticComputeCloudIpamScopeApi? State { get; init; }

    /// <summary>
    /// The key/value combination of a tag assigned to the resource. Use the tag key in the filter name and the tag value as the filter value. For example, to find all resources that have a tag with the key Owner and the value TeamA, specify tag:Owner for the filter name and TeamA for the filter value.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Tags")]
    public IReadOnlyList<Tag>? Tags { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ExternalAuthorityConfiguration")]
    public IpamScopeExternalAuthorityConfiguration? ExternalAuthorityConfiguration { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(IpamScope? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return OwnerId.ValueEquals(other.OwnerId)
            && IpamScopeId.ValueEquals(other.IpamScopeId)
            && IpamScopeArn.ValueEquals(other.IpamScopeArn)
            && IpamArn.ValueEquals(other.IpamArn)
            && IpamRegion.ValueEquals(other.IpamRegion)
            && IpamScopeType.ValueEquals(other.IpamScopeType)
            && IsDefault.ValueEquals(other.IsDefault)
            && Description.ValueEquals(other.Description)
            && PoolCount.ValueEquals(other.PoolCount)
            && State.ValueEquals(other.State)
            && Tags.ValueEquals(other.Tags)
            && ExternalAuthorityConfiguration.ValueEquals(other.ExternalAuthorityConfiguration)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(OwnerId);
        hash.AddValue(IpamScopeId);
        hash.AddValue(IpamScopeArn);
        hash.AddValue(IpamArn);
        hash.AddValue(IpamRegion);
        hash.AddValue(IpamScopeType);
        hash.AddValue(IsDefault);
        hash.AddValue(Description);
        hash.AddValue(PoolCount);
        hash.AddValue(State);
        hash.AddValue(Tags);
        hash.AddValue(ExternalAuthorityConfiguration);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
