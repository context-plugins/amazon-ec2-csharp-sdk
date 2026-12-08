using System.Text.Json.Serialization;
using AmazonEc2.Core.Models;
using AmazonEc2.Models.Enums;

namespace AmazonEc2.Models;

public record EnableImageBlockPublicAccessResult
{
    /// <summary>
    /// Returns block-new-sharing if the request succeeds; otherwise, it returns an error.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ImageBlockPublicAccessState")]
    public ImageBlockPublicAccessStateEnableImageBlockPublicAccessResult? ImageBlockPublicAccessState { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
