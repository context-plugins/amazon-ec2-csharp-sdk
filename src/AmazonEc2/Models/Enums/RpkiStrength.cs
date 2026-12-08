using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Enum;

namespace AmazonEc2.Models.Enums;

/// <summary>
/// The RPKI enforcement strength for the route. Possible values: strict - Invalid routes are rejected. permissive - Invalid routes are accepted but flagged.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<RpkiStrength>))]
public sealed class RpkiStrength : OpenStringEnum<RpkiStrength>
{
    private RpkiStrength(string value) : base(value)
    {
    }

    public static readonly RpkiStrength Strict = new("strict");

    public static readonly RpkiStrength Permissive = new("permissive");

    public TResult Match<TResult>(Func<TResult> onStrict,
        Func<TResult> onPermissive,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Strict => onStrict(),
            _ when this == Permissive => onPermissive(),
            _ => otherwise(Value)
        };

    public void Match(Action onStrict, Action onPermissive, Action<string> otherwise)
    {
        if (this == Strict) onStrict();
        else if (this == Permissive) onPermissive();
        else otherwise(Value);
    }
}
