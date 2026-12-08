using System.Text.Json.Serialization;
using AmazonEc2.Core.Models;

namespace AmazonEc2.Models;

public record ModifyInstanceMetadataDefaultsResult
{
    /// <summary>
    /// If the request succeeds, the response returns true. If the request fails, no response is returned, and instead an error message is returned.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Return")]
    public bool? Return { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
