using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Enum;

namespace AmazonEc2.Models.Enums;

/// <summary>
/// The method used for volume initialization. Possible values include: default - Volume initialized using the default volume initialization rate or fast snapshot restore. provisioned-rate - Volume initialized using an Amazon EBS Provisioned Rate for Volume Initialization. volume-copy - Volume copy initialized at the rate for volume copies.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<InitializationType>))]
public sealed class InitializationType : OpenStringEnum<InitializationType>
{
    private InitializationType(string value) : base(value)
    {
    }

    public static readonly InitializationType Default = new("default");

    public static readonly InitializationType ProvisionedRate = new("provisioned-rate");

    public static readonly InitializationType VolumeCopy = new("volume-copy");

    public TResult Match<TResult>(Func<TResult> onDefault,
        Func<TResult> onProvisionedRate,
        Func<TResult> onVolumeCopy,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Default => onDefault(),
            _ when this == ProvisionedRate => onProvisionedRate(),
            _ when this == VolumeCopy => onVolumeCopy(),
            _ => otherwise(Value)
        };

    public void Match(Action onDefault, Action onProvisionedRate, Action onVolumeCopy, Action<string> otherwise)
    {
        if (this == Default) onDefault();
        else if (this == ProvisionedRate) onProvisionedRate();
        else if (this == VolumeCopy) onVolumeCopy();
        else otherwise(Value);
    }
}
