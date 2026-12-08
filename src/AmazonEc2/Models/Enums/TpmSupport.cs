using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Enum;

namespace AmazonEc2.Models.Enums;

/// <summary>
/// If the image is configured for NitroTPM support, the value is v2.0. For more information, see NitroTPM in the Amazon EC2 User Guide.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<TpmSupport>))]
public sealed class TpmSupport : OpenStringEnum<TpmSupport>
{
    private TpmSupport(string value) : base(value)
    {
    }

    public static readonly TpmSupport V20 = new("v2.0");

    public TResult Match<TResult>(Func<TResult> onV20, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == V20 => onV20(),
            _ => otherwise(Value)
        };

    public void Match(Action onV20, Action<string> otherwise)
    {
        if (this == V20) onV20();
        else otherwise(Value);
    }
}
