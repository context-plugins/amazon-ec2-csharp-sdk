using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Extensions;
using AmazonEc2.Core.Models;
using AmazonEc2.Models.Enums;

namespace AmazonEc2.Models;

public record InstanceSecondaryInterface
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Attachment")]
    public InstanceSecondaryInterfaceAttachment? Attachment { get; init; }

    /// <summary>
    /// The MAC address of the secondary interface.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("MacAddress")]
    public string? MacAddress { get; init; }

    /// <summary>
    /// The ID of the secondary interface.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SecondaryInterfaceId")]
    public string? SecondaryInterfaceId { get; init; }

    /// <summary>
    /// The Amazon Web Services account ID of the owner of the secondary interface.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("OwnerId")]
    public string? OwnerId { get; init; }

    /// <summary>
    /// The private IPv4 addresses associated with the secondary interface.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PrivateIpAddresses")]
    public IReadOnlyList<InstanceSecondaryInterfacePrivateIpAddress>? PrivateIpAddresses { get; init; }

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
    public StatusInstanceSecondaryInterface? Status { get; init; }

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
    /// The type of secondary interface.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("InterfaceType")]
    public InterfaceType? InterfaceType { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(InstanceSecondaryInterface? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Attachment.ValueEquals(other.Attachment)
            && MacAddress.ValueEquals(other.MacAddress)
            && SecondaryInterfaceId.ValueEquals(other.SecondaryInterfaceId)
            && OwnerId.ValueEquals(other.OwnerId)
            && PrivateIpAddresses.ValueEquals(other.PrivateIpAddresses)
            && SourceDestCheck.ValueEquals(other.SourceDestCheck)
            && Status.ValueEquals(other.Status)
            && SecondarySubnetId.ValueEquals(other.SecondarySubnetId)
            && SecondaryNetworkId.ValueEquals(other.SecondaryNetworkId)
            && InterfaceType.ValueEquals(other.InterfaceType)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Attachment);
        hash.AddValue(MacAddress);
        hash.AddValue(SecondaryInterfaceId);
        hash.AddValue(OwnerId);
        hash.AddValue(PrivateIpAddresses);
        hash.AddValue(SourceDestCheck);
        hash.AddValue(Status);
        hash.AddValue(SecondarySubnetId);
        hash.AddValue(SecondaryNetworkId);
        hash.AddValue(InterfaceType);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
