using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Models;
using AmazonEc2.Models.Enums;

namespace AmazonEc2.Models;

public record ActionModifyClientVpnEndpointAuthorizationPolicyRequest
{
    [JsonPropertyName("Action")]
    public string Action { get; } = "ModifyClientVpnEndpointAuthorizationPolicy";

    [JsonPropertyName("Version")]
    public string Version { get; } = "2016-11-15";

    /// <summary>
    /// The ID of the Client VPN endpoint.
    /// </summary>
    [JsonPropertyName("ClientVpnEndpointId")]
    public required string ClientVpnEndpointId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The authorization policy document, written in the Cedar policy language. This parameter is required when you create the authorization policy for a Client VPN endpoint that does not already have one.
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
    /// Specifies whether the authorization policy is evaluated in shadow mode. Possible values include: enabled - The authorization policy is evaluated and the results are logged, but access is not enforced. disabled - The authorization policy is enforced. The default value is disabled.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ShadowMode")]
    public ShadowModeVariantTsgfxx? ShadowMode { get; init; }

    /// <summary>
    /// Unique, case-sensitive identifier that you provide to ensure the idempotency of the request. For more information, see Ensuring idempotency.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ClientToken")]
    public string? ClientToken { get; init; }

    /// <summary>
    /// Checks whether you have the required permissions for the action, without actually making the request, and provides an error response. If you have the required permissions, the error response is DryRunOperation. Otherwise, it is UnauthorizedOperation.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DryRun")]
    public bool? DryRun { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
