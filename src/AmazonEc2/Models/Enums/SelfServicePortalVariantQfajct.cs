using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Enum;

namespace AmazonEc2.Models.Enums;

/// <summary>
/// Specify whether to enable the self-service portal for the Client VPN endpoint.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<SelfServicePortalVariantQfajct>))]
public sealed class SelfServicePortalVariantQfajct : OpenStringEnum<SelfServicePortalVariantQfajct>
{
    private SelfServicePortalVariantQfajct(string value) : base(value)
    {
    }

    public static readonly SelfServicePortalVariantQfajct Enabled = new("enabled");

    public static readonly SelfServicePortalVariantQfajct Disabled = new("disabled");

    public TResult Match<TResult>(Func<TResult> onEnabled, Func<TResult> onDisabled, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Enabled => onEnabled(),
            _ when this == Disabled => onDisabled(),
            _ => otherwise(Value)
        };

    public void Match(Action onEnabled, Action onDisabled, Action<string> otherwise)
    {
        if (this == Enabled) onEnabled();
        else if (this == Disabled) onDisabled();
        else otherwise(Value);
    }
}
