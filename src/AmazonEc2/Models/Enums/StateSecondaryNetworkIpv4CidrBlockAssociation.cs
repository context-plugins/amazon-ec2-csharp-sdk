using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Enum;

namespace AmazonEc2.Models.Enums;

/// <summary>
/// The state of the CIDR block association.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StateSecondaryNetworkIpv4CidrBlockAssociation>))]
public sealed class StateSecondaryNetworkIpv4CidrBlockAssociation : OpenStringEnum<StateSecondaryNetworkIpv4CidrBlockAssociation>
{
    private StateSecondaryNetworkIpv4CidrBlockAssociation(string value) : base(value)
    {
    }

    public static readonly StateSecondaryNetworkIpv4CidrBlockAssociation Associating = new("associating");

    public static readonly StateSecondaryNetworkIpv4CidrBlockAssociation Associated = new("associated");

    public static readonly StateSecondaryNetworkIpv4CidrBlockAssociation AssociationFailed = new("association-failed");

    public static readonly StateSecondaryNetworkIpv4CidrBlockAssociation Disassociating = new("disassociating");

    public static readonly StateSecondaryNetworkIpv4CidrBlockAssociation Disassociated = new("disassociated");

    public static readonly StateSecondaryNetworkIpv4CidrBlockAssociation DisassociationFailed = new(
        "disassociation-failed");

    public TResult Match<TResult>(Func<TResult> onAssociating,
        Func<TResult> onAssociated,
        Func<TResult> onAssociationFailed,
        Func<TResult> onDisassociating,
        Func<TResult> onDisassociated,
        Func<TResult> onDisassociationFailed,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Associating => onAssociating(),
            _ when this == Associated => onAssociated(),
            _ when this == AssociationFailed => onAssociationFailed(),
            _ when this == Disassociating => onDisassociating(),
            _ when this == Disassociated => onDisassociated(),
            _ when this == DisassociationFailed => onDisassociationFailed(),
            _ => otherwise(Value)
        };

    public void Match(Action onAssociating,
        Action onAssociated,
        Action onAssociationFailed,
        Action onDisassociating,
        Action onDisassociated,
        Action onDisassociationFailed,
        Action<string> otherwise)
    {
        if (this == Associating) onAssociating();
        else if (this == Associated) onAssociated();
        else if (this == AssociationFailed) onAssociationFailed();
        else if (this == Disassociating) onDisassociating();
        else if (this == Disassociated) onDisassociated();
        else if (this == DisassociationFailed) onDisassociationFailed();
        else otherwise(Value);
    }
}
