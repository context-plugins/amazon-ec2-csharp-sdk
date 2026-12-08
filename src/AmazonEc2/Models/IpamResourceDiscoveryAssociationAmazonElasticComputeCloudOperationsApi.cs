using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Extensions;
using AmazonEc2.Core.Models;
using AmazonEc2.Models.Enums;

namespace AmazonEc2.Models;

public record IpamResourceDiscoveryAssociationAmazonElasticComputeCloudOperationsApi
{
    /// <summary>
    /// The Amazon Web Services account ID of the resource discovery owner.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("OwnerId")]
    public string? OwnerId { get; init; }

    /// <summary>
    /// The resource discovery association ID.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("IpamResourceDiscoveryAssociationId")]
    public string? IpamResourceDiscoveryAssociationId { get; init; }

    /// <summary>
    /// The resource discovery association Amazon Resource Name (ARN).
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("IpamResourceDiscoveryAssociationArn")]
    public string? IpamResourceDiscoveryAssociationArn { get; init; }

    /// <summary>
    /// The resource discovery ID.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("IpamResourceDiscoveryId")]
    public string? IpamResourceDiscoveryId { get; init; }

    /// <summary>
    /// The IPAM ID.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("IpamId")]
    public string? IpamId { get; init; }

    /// <summary>
    /// The IPAM ARN.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("IpamArn")]
    public string? IpamArn { get; init; }

    /// <summary>
    /// The IPAM home Region.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("IpamRegion")]
    public string? IpamRegion { get; init; }

    /// <summary>
    /// Defines if the resource discovery is the default. When you create an IPAM, a default resource discovery is created for your IPAM and it's associated with your IPAM.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("IsDefault")]
    public bool? IsDefault { get; init; }

    /// <summary>
    /// The resource discovery status. active - Connection or permissions required to read the results of the resource discovery are intact. not-found - Connection or permissions required to read the results of the resource discovery are broken. This may happen if the owner of the resource discovery stopped sharing it or deleted the resource discovery. Verify the resource discovery still exists and the Amazon Web Services RAM resource share is still intact.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ResourceDiscoveryStatus")]
    public ResourceDiscoveryStatus? ResourceDiscoveryStatus { get; init; }

    /// <summary>
    /// The lifecycle state of the association when you associate or disassociate a resource discovery. associate-in-progress - Resource discovery is being associated. associate-complete - Resource discovery association is complete. associate-failed - Resource discovery association has failed. disassociate-in-progress - Resource discovery is being disassociated. disassociate-complete - Resource discovery disassociation is complete. disassociate-failed - Resource discovery disassociation has failed. isolate-in-progress - Amazon Web Services account that created the resource discovery association has be
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("State")]
    public StateIpamResourceDiscoveryAssociation? State { get; init; }

    /// <summary>
    /// A tag is a label that you assign to an Amazon Web Services resource. Each tag consists of a key and an optional value. You can use tags to search and filter your resources or track your Amazon Web Services costs.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Tags")]
    public IReadOnlyList<Tag>? Tags { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(IpamResourceDiscoveryAssociationAmazonElasticComputeCloudOperationsApi? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return OwnerId.ValueEquals(other.OwnerId)
            && IpamResourceDiscoveryAssociationId.ValueEquals(other.IpamResourceDiscoveryAssociationId)
            && IpamResourceDiscoveryAssociationArn.ValueEquals(other.IpamResourceDiscoveryAssociationArn)
            && IpamResourceDiscoveryId.ValueEquals(other.IpamResourceDiscoveryId)
            && IpamId.ValueEquals(other.IpamId)
            && IpamArn.ValueEquals(other.IpamArn)
            && IpamRegion.ValueEquals(other.IpamRegion)
            && IsDefault.ValueEquals(other.IsDefault)
            && ResourceDiscoveryStatus.ValueEquals(other.ResourceDiscoveryStatus)
            && State.ValueEquals(other.State)
            && Tags.ValueEquals(other.Tags)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(OwnerId);
        hash.AddValue(IpamResourceDiscoveryAssociationId);
        hash.AddValue(IpamResourceDiscoveryAssociationArn);
        hash.AddValue(IpamResourceDiscoveryId);
        hash.AddValue(IpamId);
        hash.AddValue(IpamArn);
        hash.AddValue(IpamRegion);
        hash.AddValue(IsDefault);
        hash.AddValue(ResourceDiscoveryStatus);
        hash.AddValue(State);
        hash.AddValue(Tags);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
