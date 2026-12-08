using System.Text.Json.Serialization;
using AmazonEc2.Core.Models;
using AmazonEc2.Models.Enums;

namespace AmazonEc2.Models;

public record ActiveVpnTunnelStatus
{
    /// <summary>
    /// The encryption algorithm negotiated in Phase 1 IKE negotiations.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Phase1EncryptionAlgorithm")]
    public string? Phase1EncryptionAlgorithm { get; init; }

    /// <summary>
    /// The encryption algorithm negotiated in Phase 2 IKE negotiations.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Phase2EncryptionAlgorithm")]
    public string? Phase2EncryptionAlgorithm { get; init; }

    /// <summary>
    /// The integrity algorithm negotiated in Phase 1 IKE negotiations.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Phase1IntegrityAlgorithm")]
    public string? Phase1IntegrityAlgorithm { get; init; }

    /// <summary>
    /// The integrity algorithm negotiated in Phase 2 IKE negotiations.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Phase2IntegrityAlgorithm")]
    public string? Phase2IntegrityAlgorithm { get; init; }

    /// <summary>
    /// The Diffie-Hellman group number being used in Phase 1 IKE negotiations.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Phase1DHGroup")]
    public int? Phase1DhGroup { get; init; }

    /// <summary>
    /// The Diffie-Hellman group number being used in Phase 2 IKE negotiations.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Phase2DHGroup")]
    public int? Phase2DhGroup { get; init; }

    /// <summary>
    /// The version of the Internet Key Exchange (IKE) protocol being used.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("IkeVersion")]
    public string? IkeVersion { get; init; }

    /// <summary>
    /// The current provisioning status of the VPN tunnel.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ProvisioningStatus")]
    public ProvisioningStatus? ProvisioningStatus { get; init; }

    /// <summary>
    /// The reason for the current provisioning status.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ProvisioningStatusReason")]
    public string? ProvisioningStatusReason { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
