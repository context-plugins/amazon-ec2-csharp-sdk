using System.Text.Json.Serialization;
using AmazonEc2.Core.Models;

namespace AmazonEc2.Models;

public record CreateCapacityManagerDataExportResult
{
    /// <summary>
    /// The unique identifier for the created data export configuration. Use this ID to reference the export in other API calls.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CapacityManagerDataExportId")]
    public string? CapacityManagerDataExportId { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
