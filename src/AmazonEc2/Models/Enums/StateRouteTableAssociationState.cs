using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Enum;

namespace AmazonEc2.Models.Enums;

/// <summary>
/// The state of the association.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StateRouteTableAssociationState>))]
public sealed class StateRouteTableAssociationState : OpenStringEnum<StateRouteTableAssociationState>
{
    private StateRouteTableAssociationState(string value) : base(value)
    {
    }

    public static readonly StateRouteTableAssociationState Associating = new("associating");

    public static readonly StateRouteTableAssociationState Associated = new("associated");

    public static readonly StateRouteTableAssociationState Disassociating = new("disassociating");

    public static readonly StateRouteTableAssociationState Disassociated = new("disassociated");

    public static readonly StateRouteTableAssociationState Failed = new("failed");

    public TResult Match<TResult>(Func<TResult> onAssociating,
        Func<TResult> onAssociated,
        Func<TResult> onDisassociating,
        Func<TResult> onDisassociated,
        Func<TResult> onFailed,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Associating => onAssociating(),
            _ when this == Associated => onAssociated(),
            _ when this == Disassociating => onDisassociating(),
            _ when this == Disassociated => onDisassociated(),
            _ when this == Failed => onFailed(),
            _ => otherwise(Value)
        };

    public void Match(Action onAssociating,
        Action onAssociated,
        Action onDisassociating,
        Action onDisassociated,
        Action onFailed,
        Action<string> otherwise)
    {
        if (this == Associating) onAssociating();
        else if (this == Associated) onAssociated();
        else if (this == Disassociating) onDisassociating();
        else if (this == Disassociated) onDisassociated();
        else if (this == Failed) onFailed();
        else otherwise(Value);
    }
}
