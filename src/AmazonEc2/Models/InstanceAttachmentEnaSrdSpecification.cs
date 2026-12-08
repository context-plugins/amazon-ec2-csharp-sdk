using System.Text.Json.Serialization;
using AmazonEc2.Core.Models;

namespace AmazonEc2.Models;

public record InstanceAttachmentEnaSrdSpecification
{
    /// <summary>
    /// Indicates whether ENA Express is enabled for the network interface.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EnaSrdEnabled")]
    public bool? EnaSrdEnabled { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EnaSrdUdpSpecification")]
    public InstanceAttachmentEnaSrdUdpSpecification? EnaSrdUdpSpecification { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
