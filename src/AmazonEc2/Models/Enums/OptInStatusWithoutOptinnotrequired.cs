using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Enum;

namespace AmazonEc2.Models.Enums;

/// <summary>
/// Indicates whether to opt in to the zone group. The only valid value is opted-in. You must contact Amazon Web Services Support to opt out of a Local Zone or Wavelength Zone group.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<OptInStatusWithoutOptinnotrequired>))]
public sealed class OptInStatusWithoutOptinnotrequired : OpenStringEnum<OptInStatusWithoutOptinnotrequired>
{
    private OptInStatusWithoutOptinnotrequired(string value) : base(value)
    {
    }

    public static readonly OptInStatusWithoutOptinnotrequired OptedIn = new("opted-in");

    public static readonly OptInStatusWithoutOptinnotrequired NotOptedIn = new("not-opted-in");

    public TResult Match<TResult>(Func<TResult> onOptedIn,
        Func<TResult> onNotOptedIn,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == OptedIn => onOptedIn(),
            _ when this == NotOptedIn => onNotOptedIn(),
            _ => otherwise(Value)
        };

    public void Match(Action onOptedIn, Action onNotOptedIn, Action<string> otherwise)
    {
        if (this == OptedIn) onOptedIn();
        else if (this == NotOptedIn) onNotOptedIn();
        else otherwise(Value);
    }
}
