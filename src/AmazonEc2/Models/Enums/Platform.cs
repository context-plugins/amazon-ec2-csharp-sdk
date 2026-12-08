using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Enum;

namespace AmazonEc2.Models.Enums;

/// <summary>
/// This value is set to windows for Windows AMIs; otherwise, it is blank.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<Platform>))]
public sealed class Platform : OpenStringEnum<Platform>
{
    private Platform(string value) : base(value)
    {
    }

    public static readonly Platform Windows = new("Windows");

    public TResult Match<TResult>(Func<TResult> onWindows, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Windows => onWindows(),
            _ => otherwise(Value)
        };

    public void Match(Action onWindows, Action<string> otherwise)
    {
        if (this == Windows) onWindows();
        else otherwise(Value);
    }
}
