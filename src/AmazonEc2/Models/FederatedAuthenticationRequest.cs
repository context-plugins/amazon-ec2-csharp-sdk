using System.Text.Json.Serialization;
using AmazonEc2.Core.Models;

namespace AmazonEc2.Models;

public record FederatedAuthenticationRequest
{
    /// <summary>
    /// The Amazon Resource Name (ARN) of the IAM SAML identity provider.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SAMLProviderArn")]
    public string? SamlProviderArn { get; init; }

    /// <summary>
    /// The Amazon Resource Name (ARN) of the IAM SAML identity provider for the self-service portal.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SelfServiceSAMLProviderArn")]
    public string? SelfServiceSamlProviderArn { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
