using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Models;

namespace AmazonEc2.Models;

public record ActionAuthorizeClientVpnIngressRequest
{
    [JsonPropertyName("Action")]
    public string Action { get; } = "AuthorizeClientVpnIngress";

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
    /// The IPv4 address range, in CIDR notation, of the network for which access is being authorized.
    /// </summary>
    [JsonPropertyName("TargetNetworkCidr")]
    public required string TargetNetworkCidr
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The ID of the group to grant access to, for example, the Active Directory group or identity provider (IdP) group. Required if AuthorizeAllGroups is false or not specified.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AccessGroupId")]
    public string? AccessGroupId { get; init; }

    /// <summary>
    /// Indicates whether to grant access to all clients. Specify true to grant all clients who successfully establish a VPN connection access to the network. Must be set to true if AccessGroupId is not specified.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AuthorizeAllGroups")]
    public bool? AuthorizeAllGroups { get; init; }

    /// <summary>
    /// A brief description of the authorization rule.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Description")]
    public string? Description { get; init; }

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
