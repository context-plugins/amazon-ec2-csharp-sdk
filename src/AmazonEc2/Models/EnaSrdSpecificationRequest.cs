using System.Text.Json.Serialization;
using AmazonEc2.Core.Models;

namespace AmazonEc2.Models;

public record EnaSrdSpecificationRequest
{
    /// <summary>
    /// Specifies whether ENA Express is enabled for the network interface when you launch an instance.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EnaSrdEnabled")]
    public bool? EnaSrdEnabled { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EnaSrdUdpSpecification")]
    public EnaSrdUdpSpecificationRequest? EnaSrdUdpSpecification { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
