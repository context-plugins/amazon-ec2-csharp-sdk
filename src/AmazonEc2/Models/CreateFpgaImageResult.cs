using System.Text.Json.Serialization;
using AmazonEc2.Core.Models;

namespace AmazonEc2.Models;

public record CreateFpgaImageResult
{
    /// <summary>
    /// The FPGA image identifier (AFI ID).
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FpgaImageId")]
    public string? FpgaImageId { get; init; }

    /// <summary>
    /// The global FPGA image identifier (AGFI ID).
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FpgaImageGlobalId")]
    public string? FpgaImageGlobalId { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
