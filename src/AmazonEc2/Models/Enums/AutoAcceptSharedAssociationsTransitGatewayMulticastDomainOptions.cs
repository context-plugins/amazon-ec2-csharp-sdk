using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Enum;

namespace AmazonEc2.Models.Enums;

/// <summary>
/// Indicates whether to automatically cross-account subnet associations that are associated with the transit gateway multicast domain.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<AutoAcceptSharedAssociationsTransitGatewayMulticastDomainOptions>))]
public sealed class AutoAcceptSharedAssociationsTransitGatewayMulticastDomainOptions : OpenStringEnum<AutoAcceptSharedAssociationsTransitGatewayMulticastDomainOptions>
{
    private AutoAcceptSharedAssociationsTransitGatewayMulticastDomainOptions(string value) : base(value)
    {
    }

    public static readonly AutoAcceptSharedAssociationsTransitGatewayMulticastDomainOptions Enable = new("enable");

    public static readonly AutoAcceptSharedAssociationsTransitGatewayMulticastDomainOptions Disable = new("disable");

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
