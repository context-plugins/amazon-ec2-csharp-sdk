using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Enum;

namespace AmazonEc2.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<AttributeName>))]
public sealed class AttributeName : OpenStringEnum<AttributeName>
{
    private AttributeName(string value) : base(value)
    {
    }

    public static readonly AttributeName SupportedPlatforms = new("supported-platforms");

    public static readonly AttributeName DefaultVpc = new("default-vpc");

    public TResult Match<TResult>(Func<TResult> onSupportedPlatforms,
        Func<TResult> onDefaultVpc,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == SupportedPlatforms => onSupportedPlatforms(),
            _ when this == DefaultVpc => onDefaultVpc(),
            _ => otherwise(Value)
        };

    public void Match(Action onSupportedPlatforms, Action onDefaultVpc, Action<string> otherwise)
    {
        if (this == SupportedPlatforms) onSupportedPlatforms();
        else if (this == DefaultVpc) onDefaultVpc();
        else otherwise(Value);
    }
}
