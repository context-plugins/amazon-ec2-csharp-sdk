using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Enum;

namespace AmazonEc2.Models.Enums;

/// <summary>
/// Enable or disable automatic acceptance of attachment requests.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<AutoAcceptSharedAttachmentsModifyTransitGatewayOptions>))]
public sealed class AutoAcceptSharedAttachmentsModifyTransitGatewayOptions : OpenStringEnum<AutoAcceptSharedAttachmentsModifyTransitGatewayOptions>
{
    private AutoAcceptSharedAttachmentsModifyTransitGatewayOptions(string value) : base(value)
    {
    }

    public static readonly AutoAcceptSharedAttachmentsModifyTransitGatewayOptions Enable = new("enable");

    public static readonly AutoAcceptSharedAttachmentsModifyTransitGatewayOptions Disable = new("disable");

    public TResult Match<TResult>(Func<TResult> onEnable, Func<TResult> onDisable, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Enable => onEnable(),
            _ when this == Disable => onDisable(),
            _ => otherwise(Value)
        };

    public void Match(Action onEnable, Action onDisable, Action<string> otherwise)
    {
        if (this == Enable) onEnable();
        else if (this == Disable) onDisable();
        else otherwise(Value);
    }
}
