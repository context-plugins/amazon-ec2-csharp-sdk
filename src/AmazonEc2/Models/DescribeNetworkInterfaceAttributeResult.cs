using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Extensions;
using AmazonEc2.Core.Models;

namespace AmazonEc2.Models;

public record DescribeNetworkInterfaceAttributeResult
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Attachment")]
    public NetworkInterfaceAttachment? Attachment { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Description")]
    public AttributeValue? Description { get; init; }

    /// <summary>
    /// The security groups associated with the network interface.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Groups")]
    public IReadOnlyList<GroupIdentifier>? Groups { get; init; }

    /// <summary>
    /// The ID of the network interface.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("NetworkInterfaceId")]
    public string? NetworkInterfaceId { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SourceDestCheck")]
    public AttributeBooleanValue? SourceDestCheck { get; init; }

    /// <summary>
    /// Indicates whether to assign a public IPv4 address to a network interface. This option can be enabled for any network interface but will only apply to the primary network interface (eth0).
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AssociatePublicIpAddress")]
    public bool? AssociatePublicIpAddress { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(DescribeNetworkInterfaceAttributeResult? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Attachment.ValueEquals(other.Attachment)
            && Description.ValueEquals(other.Description)
            && Groups.ValueEquals(other.Groups)
            && NetworkInterfaceId.ValueEquals(other.NetworkInterfaceId)
            && SourceDestCheck.ValueEquals(other.SourceDestCheck)
            && AssociatePublicIpAddress.ValueEquals(other.AssociatePublicIpAddress)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Attachment);
        hash.AddValue(Description);
        hash.AddValue(Groups);
        hash.AddValue(NetworkInterfaceId);
        hash.AddValue(SourceDestCheck);
        hash.AddValue(AssociatePublicIpAddress);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
