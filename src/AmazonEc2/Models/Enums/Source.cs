using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Enum;

namespace AmazonEc2.Models.Enums;

/// <summary>
/// Indicates how the routes were provided.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<Source>))]
public sealed class Source : OpenStringEnum<Source>
{
    private Source(string value) : base(value)
    {
    }

    public static readonly Source Static = new("Static");

    public TResult Match<TResult>(Func<TResult> onStatic, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Static => onStatic(),
            _ => otherwise(Value)
        };

    public void Match(Action onStatic, Action<string> otherwise)
    {
        if (this == Static) onStatic();
        else otherwise(Value);
    }
}
