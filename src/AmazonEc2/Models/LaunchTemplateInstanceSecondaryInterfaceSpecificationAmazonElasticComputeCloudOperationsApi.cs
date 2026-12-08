using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Extensions;
using AmazonEc2.Core.Models;
using AmazonEc2.Models.Enums;

namespace AmazonEc2.Models;

public record LaunchTemplateInstanceSecondaryInterfaceSpecificationAmazonElasticComputeCloudOperationsApi
{
    /// <summary>
    /// Indicates whether the secondary interface is deleted when the instance is terminated. The only supported value for this field is true.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DeleteOnTermination")]
    public bool? DeleteOnTermination { get; init; }

    /// <summary>
    /// The device index for the secondary interface attachment.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DeviceIndex")]
    public int? DeviceIndex { get; init; }

    /// <summary>
    /// The private IPv4 addresses to assign to the secondary interface. If you specify privateIpAddresses you cannot specify privateIpAddressCount
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PrivateIpAddresses")]
    public IReadOnlyList<SecondaryInterfacePrivateIpAddressSpecification>? PrivateIpAddresses { get; init; }

    /// <summary>
    /// The number of private IPv4 addresses to assign to the secondary interface. If you specify privateIpAddressCount you cannot specify privateIpAddresses
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PrivateIpAddressCount")]
    public int? PrivateIpAddressCount { get; init; }

    /// <summary>
    /// The ID of the secondary subnet.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SecondarySubnetId")]
    public string? SecondarySubnetId { get; init; }

    /// <summary>
    /// The type of secondary interface.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("InterfaceType")]
    public InterfaceTypeLaunchTemplateInstanceSecondaryInterfaceSpecification? InterfaceType { get; init; }

    /// <summary>
    /// The index of the network card.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("NetworkCardIndex")]
    public int? NetworkCardIndex { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(LaunchTemplateInstanceSecondaryInterfaceSpecificationAmazonElasticComputeCloudOperationsApi? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return DeleteOnTermination.ValueEquals(other.DeleteOnTermination)
            && DeviceIndex.ValueEquals(other.DeviceIndex)
            && PrivateIpAddresses.ValueEquals(other.PrivateIpAddresses)
            && PrivateIpAddressCount.ValueEquals(other.PrivateIpAddressCount)
            && SecondarySubnetId.ValueEquals(other.SecondarySubnetId)
            && InterfaceType.ValueEquals(other.InterfaceType)
            && NetworkCardIndex.ValueEquals(other.NetworkCardIndex)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(DeleteOnTermination);
        hash.AddValue(DeviceIndex);
        hash.AddValue(PrivateIpAddresses);
        hash.AddValue(PrivateIpAddressCount);
        hash.AddValue(SecondarySubnetId);
        hash.AddValue(InterfaceType);
        hash.AddValue(NetworkCardIndex);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
