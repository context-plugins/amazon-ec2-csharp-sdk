using System.Text.Json.Serialization;
using AmazonEc2.Core.Models;

namespace AmazonEc2.Models;

public record ModifyVerifiedAccessTrustProviderDeviceOptions
{
    /// <summary>
    /// The URL Amazon Web Services Verified Access will use to verify the authenticity of the device tokens.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PublicSigningKeyUrl")]
    public string? PublicSigningKeyUrl { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
