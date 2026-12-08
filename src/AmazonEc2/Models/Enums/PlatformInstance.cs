using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Enum;

namespace AmazonEc2.Models.Enums;

/// <summary>
/// The platform. This value is windows for Windows instances; otherwise, it is empty.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<PlatformInstance>))]
public sealed class PlatformInstance : OpenStringEnum<PlatformInstance>
{
    private PlatformInstance(string value) : base(value)
    {
    }

    public static readonly PlatformInstance Windows = new("Windows");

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
