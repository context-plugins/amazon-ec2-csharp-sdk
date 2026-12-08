using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Enum;

namespace AmazonEc2.Models.Enums;

/// <summary>
/// The boot mode that was specified by the AMI. If the value is uefi-preferred, the AMI supports both UEFI and Legacy BIOS. The currentInstanceBootMode parameter is the boot mode that is used to boot the instance at launch or start. The operating system contained in the AMI must be configured to support the specified boot mode. For more information, see Boot modes in the Amazon EC2 User Guide.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<BootModeAmazonElasticComputeCloudInstancesApi>))]
public sealed class BootModeAmazonElasticComputeCloudInstancesApi : OpenStringEnum<BootModeAmazonElasticComputeCloudInstancesApi>
{
    private BootModeAmazonElasticComputeCloudInstancesApi(string value) : base(value)
    {
    }

    public static readonly BootModeAmazonElasticComputeCloudInstancesApi LegacyBios = new("legacy-bios");

    public static readonly BootModeAmazonElasticComputeCloudInstancesApi Uefi = new("uefi");

    public static readonly BootModeAmazonElasticComputeCloudInstancesApi UefiPreferred = new("uefi-preferred");

    public TResult Match<TResult>(Func<TResult> onLegacyBios,
        Func<TResult> onUefi,
        Func<TResult> onUefiPreferred,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == LegacyBios => onLegacyBios(),
            _ when this == Uefi => onUefi(),
            _ when this == UefiPreferred => onUefiPreferred(),
            _ => otherwise(Value)
        };

    public void Match(Action onLegacyBios, Action onUefi, Action onUefiPreferred, Action<string> otherwise)
    {
        if (this == LegacyBios) onLegacyBios();
        else if (this == Uefi) onUefi();
        else if (this == UefiPreferred) onUefiPreferred();
        else otherwise(Value);
    }
}
