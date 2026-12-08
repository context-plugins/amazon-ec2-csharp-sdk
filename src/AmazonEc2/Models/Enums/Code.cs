using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Enum;

namespace AmazonEc2.Models.Enums;

/// <summary>
/// The status code.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<Code>))]
public sealed class Code : OpenStringEnum<Code>
{
    private Code(string value) : base(value)
    {
    }

    public static readonly Code Applying = new("applying");

    public static readonly Code Applied = new("applied");

    public TResult Match<TResult>(Func<TResult> onApplying, Func<TResult> onApplied, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Applying => onApplying(),
            _ when this == Applied => onApplied(),
            _ => otherwise(Value)
        };

    public void Match(Action onApplying, Action onApplied, Action<string> otherwise)
    {
        if (this == Applying) onApplying();
        else if (this == Applied) onApplied();
        else otherwise(Value);
    }
}
