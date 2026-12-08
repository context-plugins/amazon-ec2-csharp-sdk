using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Enum;

namespace AmazonEc2.Models.Enums;

/// <summary>
/// The current state of the association.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StateRouteServerAssociation>))]
public sealed class StateRouteServerAssociation : OpenStringEnum<StateRouteServerAssociation>
{
    private StateRouteServerAssociation(string value) : base(value)
    {
    }

    public static readonly StateRouteServerAssociation Associating = new("associating");

    public static readonly StateRouteServerAssociation Associated = new("associated");

    public static readonly StateRouteServerAssociation Disassociating = new("disassociating");

    public TResult Match<TResult>(Func<TResult> onAssociating,
        Func<TResult> onAssociated,
        Func<TResult> onDisassociating,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Associating => onAssociating(),
            _ when this == Associated => onAssociated(),
            _ when this == Disassociating => onDisassociating(),
            _ => otherwise(Value)
        };

    public void Match(Action onAssociating, Action onAssociated, Action onDisassociating, Action<string> otherwise)
    {
        if (this == Associating) onAssociating();
        else if (this == Associated) onAssociated();
        else if (this == Disassociating) onDisassociating();
        else otherwise(Value);
    }
}
