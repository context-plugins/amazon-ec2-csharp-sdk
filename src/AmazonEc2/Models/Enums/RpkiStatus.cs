using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Enum;

namespace AmazonEc2.Models.Enums;

/// <summary>
/// The RPKI validation status of the route. Possible values: valid - The route has a matching ROA that covers the prefix and origin ASN. invalid - The route has a ROA for the prefix, but the origin ASN or prefix length does not match. unknown - No ROA exists for the prefix, so RPKI validation cannot be performed.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<RpkiStatus>))]
public sealed class RpkiStatus : OpenStringEnum<RpkiStatus>
{
    private RpkiStatus(string value) : base(value)
    {
    }

    public static readonly RpkiStatus Valid = new("valid");

    public static readonly RpkiStatus Invalid = new("invalid");

    public static readonly RpkiStatus Unknown = new("unknown");

    public TResult Match<TResult>(Func<TResult> onValid,
        Func<TResult> onInvalid,
        Func<TResult> onUnknown,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Valid => onValid(),
            _ when this == Invalid => onInvalid(),
            _ when this == Unknown => onUnknown(),
            _ => otherwise(Value)
        };

    public void Match(Action onValid, Action onInvalid, Action onUnknown, Action<string> otherwise)
    {
        if (this == Valid) onValid();
        else if (this == Invalid) onInvalid();
        else if (this == Unknown) onUnknown();
        else otherwise(Value);
    }
}
