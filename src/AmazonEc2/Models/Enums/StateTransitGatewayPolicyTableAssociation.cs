using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Enum;

namespace AmazonEc2.Models.Enums;

/// <summary>
/// The state of the transit gateway policy table association.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StateTransitGatewayPolicyTableAssociation>))]
public sealed class StateTransitGatewayPolicyTableAssociation : OpenStringEnum<StateTransitGatewayPolicyTableAssociation>
{
    private StateTransitGatewayPolicyTableAssociation(string value) : base(value)
    {
    }

    public static readonly StateTransitGatewayPolicyTableAssociation Associating = new("associating");

    public static readonly StateTransitGatewayPolicyTableAssociation Associated = new("associated");

    public static readonly StateTransitGatewayPolicyTableAssociation Disassociating = new("disassociating");

    public static readonly StateTransitGatewayPolicyTableAssociation Disassociated = new("disassociated");

    public TResult Match<TResult>(Func<TResult> onAssociating,
        Func<TResult> onAssociated,
        Func<TResult> onDisassociating,
        Func<TResult> onDisassociated,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Associating => onAssociating(),
            _ when this == Associated => onAssociated(),
            _ when this == Disassociating => onDisassociating(),
            _ when this == Disassociated => onDisassociated(),
            _ => otherwise(Value)
        };

    public void Match(Action onAssociating,
        Action onAssociated,
        Action onDisassociating,
        Action onDisassociated,
        Action<string> otherwise)
    {
        if (this == Associating) onAssociating();
        else if (this == Associated) onAssociated();
        else if (this == Disassociating) onDisassociating();
        else if (this == Disassociated) onDisassociated();
        else otherwise(Value);
    }
}
