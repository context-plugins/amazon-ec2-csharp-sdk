using System.Text.Json.Serialization;
using AmazonEc2.Core.Models;
using AmazonEc2.Models.Enums;

namespace AmazonEc2.Models;

public record ClientVpnTrustProviderRequest
{
    /// <summary>
    /// The type of the device trust provider. Possible values include: crowdstrike - CrowdStrike device trust provider. jamf - Jamf device trust provider. jumpcloud - JumpCloud device trust provider.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TrustProviderType")]
    public TrustProviderType? TrustProviderType { get; init; }

    /// <summary>
    /// The tenant ID associated with your device trust provider account.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TenantId")]
    public string? TenantId { get; init; }

    /// <summary>
    /// The URL of the public signing key that is used to verify the identity token issued by the device trust provider.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PublicSigningKeyUrl")]
    public string? PublicSigningKeyUrl { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
