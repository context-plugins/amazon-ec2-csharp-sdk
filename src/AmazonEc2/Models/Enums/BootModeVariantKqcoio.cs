using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Enum;

namespace AmazonEc2.Models.Enums;

/// <summary>
/// The boot mode of the virtual machine. The uefi-preferred boot mode isn't supported for importing images. For more information, see Boot modes in the VM Import/Export User Guide.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<BootModeVariantKqcoio>))]
public sealed class BootModeVariantKqcoio : OpenStringEnum<BootModeVariantKqcoio>
{
    private BootModeVariantKqcoio(string value) : base(value)
    {
    }

    public static readonly BootModeVariantKqcoio LegacyBios = new("legacy-bios");

    public static readonly BootModeVariantKqcoio Uefi = new("uefi");

    public static readonly BootModeVariantKqcoio UefiPreferred = new("uefi-preferred");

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
