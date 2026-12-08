using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Enum;

namespace AmazonEc2.Models.Enums;

/// <summary>
/// The state of the NAT gateway rule. The possible values are: pending - The transit gateway is applying a change to the rule. activated - The rule is in effect because NAT gateway support is enabled for the attachment. deactivated - The rule isn't in effect because NAT gateway support is disabled for the attachment.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StateTransitGatewayNatRule>))]
public sealed class StateTransitGatewayNatRule : OpenStringEnum<StateTransitGatewayNatRule>
{
    private StateTransitGatewayNatRule(string value) : base(value)
    {
    }

    public static readonly StateTransitGatewayNatRule Pending = new("pending");

    public static readonly StateTransitGatewayNatRule Activated = new("activated");

    public static readonly StateTransitGatewayNatRule Deactivated = new("deactivated");

    public static readonly StateTransitGatewayNatRule Deleting = new("deleting");

    public TResult Match<TResult>(Func<TResult> onPending,
        Func<TResult> onActivated,
        Func<TResult> onDeactivated,
        Func<TResult> onDeleting,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Pending => onPending(),
            _ when this == Activated => onActivated(),
            _ when this == Deactivated => onDeactivated(),
            _ when this == Deleting => onDeleting(),
            _ => otherwise(Value)
        };

    public void Match(Action onPending,
        Action onActivated,
        Action onDeactivated,
        Action onDeleting,
        Action<string> otherwise)
    {
        if (this == Pending) onPending();
        else if (this == Activated) onActivated();
        else if (this == Deactivated) onDeactivated();
        else if (this == Deleting) onDeleting();
        else otherwise(Value);
    }
}
