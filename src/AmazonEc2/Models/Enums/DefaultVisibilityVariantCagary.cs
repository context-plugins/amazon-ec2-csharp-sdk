using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Enum;

namespace AmazonEc2.Models.Enums;

/// <summary>
/// The default visibility setting for managed resources. Valid values: hidden | visible.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<DefaultVisibilityVariantCagary>))]
public sealed class DefaultVisibilityVariantCagary : OpenStringEnum<DefaultVisibilityVariantCagary>
{
    private DefaultVisibilityVariantCagary(string value) : base(value)
    {
    }

    public static readonly DefaultVisibilityVariantCagary Hidden = new("hidden");

    public static readonly DefaultVisibilityVariantCagary Visible = new("visible");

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
