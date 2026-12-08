using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Enum;

namespace AmazonEc2.Models.Enums;

/// <summary>
/// The type of device-based trust provider. This parameter is required when the provider type is device.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<DeviceTrustProviderTypeVariantQbnwoa>))]
public sealed class DeviceTrustProviderTypeVariantQbnwoa : OpenStringEnum<DeviceTrustProviderTypeVariantQbnwoa>
{
    private DeviceTrustProviderTypeVariantQbnwoa(string value) : base(value)
    {
    }

    public static readonly DeviceTrustProviderTypeVariantQbnwoa Jamf = new("jamf");

    public static readonly DeviceTrustProviderTypeVariantQbnwoa Crowdstrike = new("crowdstrike");

    public static readonly DeviceTrustProviderTypeVariantQbnwoa Jumpcloud = new("jumpcloud");

    public TResult Match<TResult>(Func<TResult> onJamf,
        Func<TResult> onCrowdstrike,
        Func<TResult> onJumpcloud,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Jamf => onJamf(),
            _ when this == Crowdstrike => onCrowdstrike(),
            _ when this == Jumpcloud => onJumpcloud(),
            _ => otherwise(Value)
        };

    public void Match(Action onJamf, Action onCrowdstrike, Action onJumpcloud, Action<string> otherwise)
    {
        if (this == Jamf) onJamf();
        else if (this == Crowdstrike) onCrowdstrike();
        else if (this == Jumpcloud) onJumpcloud();
        else otherwise(Value);
    }
}
