using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Enum;

namespace AmazonEc2.Models.Enums;

/// <summary>
/// For Availability Zones, this parameter always has the value of opt-in-not-required. For Local Zones and Wavelength Zones, this parameter is the opt-in status. The possible values are opted-in and not-opted-in.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<OptInStatus>))]
public sealed class OptInStatus : OpenStringEnum<OptInStatus>
{
    private OptInStatus(string value) : base(value)
    {
    }

    public static readonly OptInStatus OptInNotRequired = new("opt-in-not-required");

    public static readonly OptInStatus OptedIn = new("opted-in");

    public static readonly OptInStatus NotOptedIn = new("not-opted-in");

    public TResult Match<TResult>(Func<TResult> onOptInNotRequired,
        Func<TResult> onOptedIn,
        Func<TResult> onNotOptedIn,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == OptInNotRequired => onOptInNotRequired(),
            _ when this == OptedIn => onOptedIn(),
            _ when this == NotOptedIn => onNotOptedIn(),
            _ => otherwise(Value)
        };

    public void Match(Action onOptInNotRequired, Action onOptedIn, Action onNotOptedIn, Action<string> otherwise)
    {
        if (this == OptInNotRequired) onOptInNotRequired();
        else if (this == OptedIn) onOptedIn();
        else if (this == NotOptedIn) onNotOptedIn();
        else otherwise(Value);
    }
}
