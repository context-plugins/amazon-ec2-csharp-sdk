using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Enum;

namespace AmazonEc2.Models.Enums;

/// <summary>
/// Indicates whether to enable the instance for AMD SEV-SNP. AMD SEV-SNP is supported with M6a, R6a, and C6a instance types only. For more information, see AMD SEV-SNP.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<AmdSevSnpCpuOptionsRequest>))]
public sealed class AmdSevSnpCpuOptionsRequest : OpenStringEnum<AmdSevSnpCpuOptionsRequest>
{
    private AmdSevSnpCpuOptionsRequest(string value) : base(value)
    {
    }

    public static readonly AmdSevSnpCpuOptionsRequest Enabled = new("enabled");

    public static readonly AmdSevSnpCpuOptionsRequest Disabled = new("disabled");

    public TResult Match<TResult>(Func<TResult> onEnabled, Func<TResult> onDisabled, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Enabled => onEnabled(),
            _ when this == Disabled => onDisabled(),
            _ => otherwise(Value)
        };

    public void Match(Action onEnabled, Action onDisabled, Action<string> otherwise)
    {
        if (this == Enabled) onEnabled();
        else if (this == Disabled) onDisabled();
        else otherwise(Value);
    }
}
