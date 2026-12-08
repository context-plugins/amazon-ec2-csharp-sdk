using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Enum;

namespace AmazonEc2.Models.Enums;

/// <summary>
/// The boot mode of the virtual machine.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<BootModeAmazonElasticComputeCloudOperationsApi>))]
public sealed class BootModeAmazonElasticComputeCloudOperationsApi : OpenStringEnum<BootModeAmazonElasticComputeCloudOperationsApi>
{
    private BootModeAmazonElasticComputeCloudOperationsApi(string value) : base(value)
    {
    }

    public static readonly BootModeAmazonElasticComputeCloudOperationsApi LegacyBios = new("legacy-bios");

    public static readonly BootModeAmazonElasticComputeCloudOperationsApi Uefi = new("uefi");

    public static readonly BootModeAmazonElasticComputeCloudOperationsApi UefiPreferred = new("uefi-preferred");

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
