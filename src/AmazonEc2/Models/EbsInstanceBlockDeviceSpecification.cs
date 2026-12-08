using System.Text.Json.Serialization;
using AmazonEc2.Core.Models;

namespace AmazonEc2.Models;

public record EbsInstanceBlockDeviceSpecification
{
    /// <summary>
    /// The ID of the EBS volume.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("VolumeId")]
    public string? VolumeId { get; init; }

    /// <summary>
    /// Indicates whether the volume is deleted on instance termination.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DeleteOnTermination")]
    public bool? DeleteOnTermination { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
