using System.Text.Json.Serialization;
using AmazonEc2.Core.Models;
using AmazonEc2.Models.Enums;

namespace AmazonEc2.Models;

public record MacSystemIntegrityProtectionConfiguration
{
    /// <summary>
    /// Indicates whether Apple Internal was enabled or disabled by the task.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AppleInternal")]
    public AppleInternal? AppleInternal { get; init; }

    /// <summary>
    /// Indicates whether Base System was enabled or disabled by the task.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("BaseSystem")]
    public BaseSystem? BaseSystem { get; init; }

    /// <summary>
    /// Indicates whether Debugging Restrictions was enabled or disabled by the task.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DebuggingRestrictions")]
    public DebuggingRestrictions? DebuggingRestrictions { get; init; }

    /// <summary>
    /// Indicates whether Dtrace Restrictions was enabled or disabled by the task.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DTraceRestrictions")]
    public DTraceRestrictions? DTraceRestrictions { get; init; }

    /// <summary>
    /// Indicates whether Filesystem Protections was enabled or disabled by the task.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FilesystemProtections")]
    public FilesystemProtections? FilesystemProtections { get; init; }

    /// <summary>
    /// Indicates whether Kext Signing was enabled or disabled by the task.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("KextSigning")]
    public KextSigning? KextSigning { get; init; }

    /// <summary>
    /// Indicates whether NVRAM Protections was enabled or disabled by the task.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("NvramProtections")]
    public NvramProtections? NvramProtections { get; init; }

    /// <summary>
    /// Indicates SIP was enabled or disabled by the task.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Status")]
    public StatusMacSystemIntegrityProtectionConfiguration? Status { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
