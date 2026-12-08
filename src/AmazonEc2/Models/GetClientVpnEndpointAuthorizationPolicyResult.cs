using System.Text.Json.Serialization;
using AmazonEc2.Core.Models;
using AmazonEc2.Models.Enums;

namespace AmazonEc2.Models;

public record GetClientVpnEndpointAuthorizationPolicyResult
{
    /// <summary>
    /// The ID of the Client VPN endpoint.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ClientVpnEndpointId")]
    public string? ClientVpnEndpointId { get; init; }

    /// <summary>
    /// The authorization policy document, written in the Cedar policy language.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PolicyDocument")]
    public string? PolicyDocument { get; init; }

    /// <summary>
    /// A brief description of the authorization policy.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Description")]
    public string? Description { get; init; }

    /// <summary>
    /// Specifies whether the authorization policy is evaluated in shadow mode. Possible values include: enabled - The authorization policy is evaluated and the results are logged, but access is not enforced. disabled - The authorization policy is enforced.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ShadowMode")]
    public ShadowMode? ShadowMode { get; init; }

    /// <summary>
    /// The current state of the authorization policy.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Status")]
    public StatusAmazonElasticComputeCloudClientVpnEndpointAuthorizationPolicyApi? Status { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
