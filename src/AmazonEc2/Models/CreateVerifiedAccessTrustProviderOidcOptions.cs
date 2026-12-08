using System.Text.Json.Serialization;
using AmazonEc2.Core.Models;

namespace AmazonEc2.Models;

public record CreateVerifiedAccessTrustProviderOidcOptions
{
    /// <summary>
    /// The OIDC issuer.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Issuer")]
    public string? Issuer { get; init; }

    /// <summary>
    /// The OIDC authorization endpoint.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AuthorizationEndpoint")]
    public string? AuthorizationEndpoint { get; init; }

    /// <summary>
    /// The OIDC token endpoint.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TokenEndpoint")]
    public string? TokenEndpoint { get; init; }

    /// <summary>
    /// The OIDC user info endpoint.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("UserInfoEndpoint")]
    public string? UserInfoEndpoint { get; init; }

    /// <summary>
    /// The client identifier.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ClientId")]
    public string? ClientId { get; init; }

    /// <summary>
    /// The client secret.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ClientSecret")]
    public string? ClientSecret { get; init; }

    /// <summary>
    /// OpenID Connect (OIDC) scopes are used by an application during authentication to authorize access to a user's details. Each scope returns a specific set of user attributes.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Scope")]
    public string? Scope { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
