using System.Text.Json.Serialization;
using AmazonEc2.Core.Models;

namespace AmazonEc2.Models;

public record CreateVerifiedAccessNativeApplicationOidcOptions
{
    /// <summary>
    /// The public signing key endpoint.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PublicSigningKeyEndpoint")]
    public string? PublicSigningKeyEndpoint { get; init; }

    /// <summary>
    /// The OIDC issuer identifier of the IdP.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Issuer")]
    public string? Issuer { get; init; }

    /// <summary>
    /// The authorization endpoint of the IdP.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AuthorizationEndpoint")]
    public string? AuthorizationEndpoint { get; init; }

    /// <summary>
    /// The token endpoint of the IdP.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TokenEndpoint")]
    public string? TokenEndpoint { get; init; }

    /// <summary>
    /// The user info endpoint of the IdP.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("UserInfoEndpoint")]
    public string? UserInfoEndpoint { get; init; }

    /// <summary>
    /// The OAuth 2.0 client identifier.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ClientId")]
    public string? ClientId { get; init; }

    /// <summary>
    /// The OAuth 2.0 client secret.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ClientSecret")]
    public string? ClientSecret { get; init; }

    /// <summary>
    /// The set of user claims to be requested from the IdP.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Scope")]
    public string? Scope { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
