using System.Text.Json.Serialization;
using AmazonEc2.Core.Models;
using AmazonEc2.Models.Enums;

namespace AmazonEc2.Models;

public record VerifiedAccessInstanceUserTrustProviderClientConfiguration
{
    /// <summary>
    /// The trust provider type.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Type")]
    public TypeVerifiedAccessInstanceUserTrustProviderClientConfiguration? Type { get; init; }

    /// <summary>
    /// The set of user claims to be requested from the IdP.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Scopes")]
    public string? Scopes { get; init; }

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
    /// The public signing key endpoint.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PublicSigningKeyEndpoint")]
    public string? PublicSigningKeyEndpoint { get; init; }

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
    /// Indicates whether Proof of Key Code Exchange (PKCE) is enabled.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PkceEnabled")]
    public bool? PkceEnabled { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
