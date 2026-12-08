using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Extensions;
using AmazonEc2.Core.Models;
using AmazonEc2.Models.Enums;

namespace AmazonEc2.Models;

public record IpamInternetRegistryAssociation
{
    /// <summary>
    /// The ID of the Amazon Web Services account that owns the internet registry association.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("OwnerId")]
    public string? OwnerId { get; init; }

    /// <summary>
    /// The ID of the internet registry association.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("IpamInternetRegistryAssociationId")]
    public string? IpamInternetRegistryAssociationId { get; init; }

    /// <summary>
    /// The Amazon Resource Name (ARN) of the internet registry association.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("IpamInternetRegistryAssociationArn")]
    public string? IpamInternetRegistryAssociationArn { get; init; }

    /// <summary>
    /// The ID of the associated IPAM.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("IpamId")]
    public string? IpamId { get; init; }

    /// <summary>
    /// The Amazon Web Services Region of the IPAM.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("IpamRegion")]
    public string? IpamRegion { get; init; }

    /// <summary>
    /// The Regional Internet Registry. Possible values: ripe - RIPE NCC (Europe, the Middle East, and Central Asia). apnic - APNIC (Asia Pacific). arin - ARIN (North America). lacnic - LACNIC (Latin America and the Caribbean).
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Rir")]
    public RirIpamInternetRegistryAssociation? Rir { get; init; }

    /// <summary>
    /// The organization handle at the internet registry.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("OrganizationHandle")]
    public string? OrganizationHandle { get; init; }

    /// <summary>
    /// The description of the internet registry association.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Description")]
    public string? Description { get; init; }

    /// <summary>
    /// The state of the internet registry association. Valid values: pending-activation | pending-enable | create-in-progress | create-failed | enable-in-progress | enable-complete | enable-failed | delete-in-progress | delete-complete | delete-failed.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("State")]
    public StateAmazonElasticComputeCloudIpamInternetRegistryAssociationApi? State { get; init; }

    /// <summary>
    /// A message describing the current state of the internet registry association, including additional details such as the reason for a failure.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("StateMessage")]
    public string? StateMessage { get; init; }

    /// <summary>
    /// The XML content for the child request to be submitted to the internet registry to complete the BPKI setup.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ChildRequestXml")]
    public string? ChildRequestXml { get; init; }

    /// <summary>
    /// The tags assigned to the internet registry association.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Tags")]
    public IReadOnlyList<Tag>? Tags { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(IpamInternetRegistryAssociation? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return OwnerId.ValueEquals(other.OwnerId)
            && IpamInternetRegistryAssociationId.ValueEquals(other.IpamInternetRegistryAssociationId)
            && IpamInternetRegistryAssociationArn.ValueEquals(other.IpamInternetRegistryAssociationArn)
            && IpamId.ValueEquals(other.IpamId)
            && IpamRegion.ValueEquals(other.IpamRegion)
            && Rir.ValueEquals(other.Rir)
            && OrganizationHandle.ValueEquals(other.OrganizationHandle)
            && Description.ValueEquals(other.Description)
            && State.ValueEquals(other.State)
            && StateMessage.ValueEquals(other.StateMessage)
            && ChildRequestXml.ValueEquals(other.ChildRequestXml)
            && Tags.ValueEquals(other.Tags)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(OwnerId);
        hash.AddValue(IpamInternetRegistryAssociationId);
        hash.AddValue(IpamInternetRegistryAssociationArn);
        hash.AddValue(IpamId);
        hash.AddValue(IpamRegion);
        hash.AddValue(Rir);
        hash.AddValue(OrganizationHandle);
        hash.AddValue(Description);
        hash.AddValue(State);
        hash.AddValue(StateMessage);
        hash.AddValue(ChildRequestXml);
        hash.AddValue(Tags);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
