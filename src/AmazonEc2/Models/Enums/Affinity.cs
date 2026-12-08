using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Enum;

namespace AmazonEc2.Models.Enums;

/// <summary>
/// The affinity setting for the instance. For more information, see Host affinity in the Amazon EC2 User Guide.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<Affinity>))]
public sealed class Affinity : OpenStringEnum<Affinity>
{
    private Affinity(string value) : base(value)
    {
    }

    public static readonly Affinity Default = new("default");

    public static readonly Affinity Host = new("host");

    public TResult Match<TResult>(Func<TResult> onDefault, Func<TResult> onHost, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Default => onDefault(),
            _ when this == Host => onHost(),
            _ => otherwise(Value)
        };

    public void Match(Action onDefault, Action onHost, Action<string> otherwise)
    {
        if (this == Default) onDefault();
        else if (this == Host) onHost();
        else otherwise(Value);
    }
}
