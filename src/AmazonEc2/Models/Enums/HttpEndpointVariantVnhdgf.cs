using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Enum;

namespace AmazonEc2.Models.Enums;

/// <summary>
/// Enables or disables the HTTP metadata endpoint on your instances. If this parameter is not specified, the existing state is maintained. If you specify a value of disabled, you cannot access your instance metadata.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<HttpEndpointVariantVnhdgf>))]
public sealed class HttpEndpointVariantVnhdgf : OpenStringEnum<HttpEndpointVariantVnhdgf>
{
    private HttpEndpointVariantVnhdgf(string value) : base(value)
    {
    }

    public static readonly HttpEndpointVariantVnhdgf Disabled = new("disabled");

    public static readonly HttpEndpointVariantVnhdgf Enabled = new("enabled");

    public TResult Match<TResult>(Func<TResult> onDisabled, Func<TResult> onEnabled, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Disabled => onDisabled(),
            _ when this == Enabled => onEnabled(),
            _ => otherwise(Value)
        };

    public void Match(Action onDisabled, Action onEnabled, Action<string> otherwise)
    {
        if (this == Disabled) onDisabled();
        else if (this == Enabled) onEnabled();
        else otherwise(Value);
    }
}
