using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Extensions;
using AmazonEc2.Core.Models;
using AmazonEc2.Models.Enums;

namespace AmazonEc2.Models;

public record SecondaryInterface
{
    /// <summary>
    /// The Availability Zone of the secondary interface.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AvailabilityZone")]
    public string? AvailabilityZone { get; init; }

    /// <summary>
    /// The ID of the Availability Zone of the secondary interface.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AvailabilityZoneId")]
    public string? AvailabilityZoneId { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Attachment")]
    public SecondaryInterfaceAttachment? Attachment { get; init; }

    /// <summary>
    /// The MAC address of the secondary interface.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("MacAddress")]
    public string? MacAddress { get; init; }

    /// <summary>
    /// The ID of the Amazon Web Services account that owns the secondary interface.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("OwnerId")]
    public string? OwnerId { get; init; }

    /// <summary>
    /// The private IPv4 addresses associated with the secondary interface.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PrivateIpv4Addresses")]
    public IReadOnlyList<SecondaryInterfaceIpv4Address>? PrivateIpv4Addresses { get; init; }

    /// <summary>
    /// The ID of the secondary interface.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SecondaryInterfaceId")]
    public string? SecondaryInterfaceId { get; init; }

    /// <summary>
    /// The Amazon Resource Name (ARN) of the secondary interface.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SecondaryInterfaceArn")]
    public string? SecondaryInterfaceArn { get; init; }

    /// <summary>
    /// The type of secondary interface.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SecondaryInterfaceType")]
    public SecondaryInterfaceType? SecondaryInterfaceType { get; init; }

    /// <summary>
    /// The ID of the secondary subnet.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SecondarySubnetId")]
    public string? SecondarySubnetId { get; init; }

    /// <summary>
    /// The ID of the secondary network.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SecondaryNetworkId")]
    public string? SecondaryNetworkId { get; init; }

    /// <summary>
    /// The type of the secondary network.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SecondaryNetworkType")]
    public SecondaryNetworkType? SecondaryNetworkType { get; init; }

    /// <summary>
    /// Indicates whether source/destination checking is enabled.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SourceDestCheck")]
    public bool? SourceDestCheck { get; init; }

    /// <summary>
    /// The status of the secondary interface.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Status")]
    public StatusSecondaryInterface? Status { get; init; }

    /// <summary>
    /// The tags assigned to the secondary interface.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Tags")]
    public IReadOnlyList<Tag>? Tags { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(SecondaryInterface? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return AvailabilityZone.ValueEquals(other.AvailabilityZone)
            && AvailabilityZoneId.ValueEquals(other.AvailabilityZoneId)
            && Attachment.ValueEquals(other.Attachment)
            && MacAddress.ValueEquals(other.MacAddress)
            && OwnerId.ValueEquals(other.OwnerId)
            && PrivateIpv4Addresses.ValueEquals(other.PrivateIpv4Addresses)
            && SecondaryInterfaceId.ValueEquals(other.SecondaryInterfaceId)
            && SecondaryInterfaceArn.ValueEquals(other.SecondaryInterfaceArn)
            && SecondaryInterfaceType.ValueEquals(other.SecondaryInterfaceType)
            && SecondarySubnetId.ValueEquals(other.SecondarySubnetId)
            && SecondaryNetworkId.ValueEquals(other.SecondaryNetworkId)
            && SecondaryNetworkType.ValueEquals(other.SecondaryNetworkType)
            && SourceDestCheck.ValueEquals(other.SourceDestCheck)
            && Status.ValueEquals(other.Status)
            && Tags.ValueEquals(other.Tags)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(AvailabilityZone);
        hash.AddValue(AvailabilityZoneId);
        hash.AddValue(Attachment);
        hash.AddValue(MacAddress);
        hash.AddValue(OwnerId);
        hash.AddValue(PrivateIpv4Addresses);
        hash.AddValue(SecondaryInterfaceId);
        hash.AddValue(SecondaryInterfaceArn);
        hash.AddValue(SecondaryInterfaceType);
        hash.AddValue(SecondarySubnetId);
        hash.AddValue(SecondaryNetworkId);
        hash.AddValue(SecondaryNetworkType);
        hash.AddValue(SourceDestCheck);
        hash.AddValue(Status);
        hash.AddValue(Tags);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
