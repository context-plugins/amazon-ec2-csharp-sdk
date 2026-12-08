using System.Text.Json.Serialization;
using AmazonEc2.Core.Models;

namespace AmazonEc2.Models;

public record InstanceBlockDeviceMappingSpecification
{
    /// <summary>
    /// The device name. For available device names, see Device names for volumes.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DeviceName")]
    public string? DeviceName { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Ebs")]
    public EbsInstanceBlockDeviceSpecification? Ebs { get; init; }

    /// <summary>
    /// The virtual device name.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("VirtualName")]
    public string? VirtualName { get; init; }

    /// <summary>
    /// Suppresses the specified device included in the block device mapping.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("NoDevice")]
    public string? NoDevice { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
