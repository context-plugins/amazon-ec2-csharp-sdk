using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Enum;

namespace AmazonEc2.Models.Enums;

/// <summary>
/// The boot mode of the AMI. A value of uefi-preferred indicates that the AMI supports both UEFI and Legacy BIOS. The operating system contained in the AMI must be configured to support the specified boot mode. For more information, see Instance launch behavior with Amazon EC2 boot modes in the Amazon EC2 User Guide.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<BootModeVariantEnkyxs>))]
public sealed class BootModeVariantEnkyxs : OpenStringEnum<BootModeVariantEnkyxs>
{
    private BootModeVariantEnkyxs(string value) : base(value)
    {
    }

    public static readonly BootModeVariantEnkyxs LegacyBios = new("legacy-bios");

    public static readonly BootModeVariantEnkyxs Uefi = new("uefi");

    public static readonly BootModeVariantEnkyxs UefiPreferred = new("uefi-preferred");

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
