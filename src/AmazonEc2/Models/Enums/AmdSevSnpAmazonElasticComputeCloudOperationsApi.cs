using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Enum;

namespace AmazonEc2.Models.Enums;

/// <summary>
/// Specifies whether AMD Secure Encrypted Virtualization-Secure Nested Paging (AMD SEV-SNP) is enabled or disabled for the Dedicated Host. If you don't specify a value, AMD SEV-SNP is disabled.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<AmdSevSnpAmazonElasticComputeCloudOperationsApi>))]
public sealed class AmdSevSnpAmazonElasticComputeCloudOperationsApi : OpenStringEnum<AmdSevSnpAmazonElasticComputeCloudOperationsApi>
{
    private AmdSevSnpAmazonElasticComputeCloudOperationsApi(string value) : base(value)
    {
    }

    public static readonly AmdSevSnpAmazonElasticComputeCloudOperationsApi Enabled = new("enabled");

    public static readonly AmdSevSnpAmazonElasticComputeCloudOperationsApi Disabled = new("disabled");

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
