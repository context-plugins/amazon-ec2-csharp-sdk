using System.Text.Json.Serialization;
using AmazonEc2.Core.Models;
using AmazonEc2.Models.Enums;

namespace AmazonEc2.Models;

public record MacSystemIntegrityProtectionConfigurationRequest
{
    /// <summary>
    /// Enables or disables Apple Internal.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AppleInternal")]
    public AppleInternalMacSystemIntegrityProtectionConfigurationRequest? AppleInternal { get; init; }

    /// <summary>
    /// Enables or disables Base System.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("BaseSystem")]
    public BaseSystemMacSystemIntegrityProtectionConfigurationRequest? BaseSystem { get; init; }

    /// <summary>
    /// Enables or disables Debugging Restrictions.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DebuggingRestrictions")]
    public DebuggingRestrictionsMacSystemIntegrityProtectionConfigurationRequest? DebuggingRestrictions { get; init; }

    /// <summary>
    /// Enables or disables Dtrace Restrictions.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DTraceRestrictions")]
    public DTraceRestrictionsMacSystemIntegrityProtectionConfigurationRequest? DTraceRestrictions { get; init; }

    /// <summary>
    /// Enables or disables Filesystem Protections.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FilesystemProtections")]
    public FilesystemProtectionsMacSystemIntegrityProtectionConfigurationRequest? FilesystemProtections { get; init; }

    /// <summary>
    /// Enables or disables Kext Signing.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("KextSigning")]
    public KextSigningMacSystemIntegrityProtectionConfigurationRequest? KextSigning { get; init; }

    /// <summary>
    /// Enables or disables Nvram Protections.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("NvramProtections")]
    public NvramProtectionsMacSystemIntegrityProtectionConfigurationRequest? NvramProtections { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
