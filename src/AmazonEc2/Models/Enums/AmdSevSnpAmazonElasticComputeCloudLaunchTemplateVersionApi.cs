using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Enum;

namespace AmazonEc2.Models.Enums;

/// <summary>
/// Indicates whether to enable the instance for AMD SEV-SNP. AMD SEV-SNP is supported with M6a, R6a, and C6a instance types only. For more information, see AMD SEV-SNP for Amazon EC2 instances.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<AmdSevSnpAmazonElasticComputeCloudLaunchTemplateVersionApi>))]
public sealed class AmdSevSnpAmazonElasticComputeCloudLaunchTemplateVersionApi : OpenStringEnum<AmdSevSnpAmazonElasticComputeCloudLaunchTemplateVersionApi>
{
    private AmdSevSnpAmazonElasticComputeCloudLaunchTemplateVersionApi(string value) : base(value)
    {
    }

    public static readonly AmdSevSnpAmazonElasticComputeCloudLaunchTemplateVersionApi Enabled = new("enabled");

    public static readonly AmdSevSnpAmazonElasticComputeCloudLaunchTemplateVersionApi Disabled = new("disabled");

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
