using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Enum;

namespace AmazonEc2.Models.Enums;

/// <summary>
/// The current state of the gateway association.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<GatewayAssociationState>))]
public sealed class GatewayAssociationState : OpenStringEnum<GatewayAssociationState>
{
    private GatewayAssociationState(string value) : base(value)
    {
    }

    public static readonly GatewayAssociationState Associated = new("associated");

    public static readonly GatewayAssociationState NotAssociated = new("not-associated");

    public static readonly GatewayAssociationState Associating = new("associating");

    public static readonly GatewayAssociationState Disassociating = new("disassociating");

    public TResult Match<TResult>(Func<TResult> onAssociated,
        Func<TResult> onNotAssociated,
        Func<TResult> onAssociating,
        Func<TResult> onDisassociating,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Associated => onAssociated(),
            _ when this == NotAssociated => onNotAssociated(),
            _ when this == Associating => onAssociating(),
            _ when this == Disassociating => onDisassociating(),
            _ => otherwise(Value)
        };

    public void Match(Action onAssociated,
        Action onNotAssociated,
        Action onAssociating,
        Action onDisassociating,
        Action<string> otherwise)
    {
        if (this == Associated) onAssociated();
        else if (this == NotAssociated) onNotAssociated();
        else if (this == Associating) onAssociating();
        else if (this == Disassociating) onDisassociating();
        else otherwise(Value);
    }
}
