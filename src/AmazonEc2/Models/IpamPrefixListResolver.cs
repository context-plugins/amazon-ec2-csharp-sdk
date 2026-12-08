using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Extensions;
using AmazonEc2.Core.Models;
using AmazonEc2.Models.Enums;

namespace AmazonEc2.Models;

public record IpamPrefixListResolver
{
    /// <summary>
    /// The ID of the Amazon Web Services account that owns the IPAM prefix list resolver.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("OwnerId")]
    public string? OwnerId { get; init; }

    /// <summary>
    /// The ID of the IPAM prefix list resolver.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("IpamPrefixListResolverId")]
    public string? IpamPrefixListResolverId { get; init; }

    /// <summary>
    /// The Amazon Resource Name (ARN) of the IPAM prefix list resolver.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("IpamPrefixListResolverArn")]
    public string? IpamPrefixListResolverArn { get; init; }

    /// <summary>
    /// The Amazon Resource Name (ARN) of the IPAM associated with this resolver.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("IpamArn")]
    public string? IpamArn { get; init; }

    /// <summary>
    /// The Amazon Web Services Region where the associated IPAM is located.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("IpamRegion")]
    public string? IpamRegion { get; init; }

    /// <summary>
    /// The description of the IPAM prefix list resolver.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Description")]
    public string? Description { get; init; }

    /// <summary>
    /// The address family (IPv4 or IPv6) for the IPAM prefix list resolver.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AddressFamily")]
    public AddressFamilyIpamPrefixListResolver? AddressFamily { get; init; }

    /// <summary>
    /// The current state of the IPAM prefix list resolver. Valid values include create-in-progress, create-complete, create-failed, modify-in-progress, modify-complete, modify-failed, delete-in-progress, delete-complete, and delete-failed.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("State")]
    public StateAmazonElasticComputeCloudIpamPrefixListResolverApi? State { get; init; }

    /// <summary>
    /// The tags assigned to the IPAM prefix list resolver.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Tags")]
    public IReadOnlyList<Tag>? Tags { get; init; }

    /// <summary>
    /// The status for the last time a version was created. Each version is a snapshot of what CIDRs matched your rules at that moment in time. The version number increments every time the CIDR list changes due to infrastructure changes.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LastVersionCreationStatus")]
    public LastVersionCreationStatus? LastVersionCreationStatus { get; init; }

    /// <summary>
    /// The status message for the last time a version was created. Each version is a snapshot of what CIDRs matched your rules at that moment in time. The version number increments every time the CIDR list changes due to infrastructure changes.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LastVersionCreationStatusMessage")]
    public string? LastVersionCreationStatusMessage { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(IpamPrefixListResolver? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return OwnerId.ValueEquals(other.OwnerId)
            && IpamPrefixListResolverId.ValueEquals(other.IpamPrefixListResolverId)
            && IpamPrefixListResolverArn.ValueEquals(other.IpamPrefixListResolverArn)
            && IpamArn.ValueEquals(other.IpamArn)
            && IpamRegion.ValueEquals(other.IpamRegion)
            && Description.ValueEquals(other.Description)
            && AddressFamily.ValueEquals(other.AddressFamily)
            && State.ValueEquals(other.State)
            && Tags.ValueEquals(other.Tags)
            && LastVersionCreationStatus.ValueEquals(other.LastVersionCreationStatus)
            && LastVersionCreationStatusMessage.ValueEquals(other.LastVersionCreationStatusMessage)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(OwnerId);
        hash.AddValue(IpamPrefixListResolverId);
        hash.AddValue(IpamPrefixListResolverArn);
        hash.AddValue(IpamArn);
        hash.AddValue(IpamRegion);
        hash.AddValue(Description);
        hash.AddValue(AddressFamily);
        hash.AddValue(State);
        hash.AddValue(Tags);
        hash.AddValue(LastVersionCreationStatus);
        hash.AddValue(LastVersionCreationStatusMessage);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
