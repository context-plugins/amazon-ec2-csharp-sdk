using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Enum;

namespace AmazonEc2.Models.Enums;

/// <summary>
/// The default visibility setting for managed resources. A value of hidden indicates that managed resources are not included in Describe operation responses by default. A value of visible indicates that managed resources are included by default.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<DefaultVisibility>))]
public sealed class DefaultVisibility : OpenStringEnum<DefaultVisibility>
{
    private DefaultVisibility(string value) : base(value)
    {
    }

    public static readonly DefaultVisibility Hidden = new("hidden");

    public static readonly DefaultVisibility Visible = new("visible");

    public TResult Match<TResult>(Func<TResult> onHidden, Func<TResult> onVisible, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Hidden => onHidden(),
            _ when this == Visible => onVisible(),
            _ => otherwise(Value)
        };

    public void Match(Action onHidden, Action onVisible, Action<string> otherwise)
    {
        if (this == Hidden) onHidden();
        else if (this == Visible) onVisible();
        else otherwise(Value);
    }
}
