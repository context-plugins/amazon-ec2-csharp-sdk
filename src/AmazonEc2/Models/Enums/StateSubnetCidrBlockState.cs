using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Enum;

namespace AmazonEc2.Models.Enums;

/// <summary>
/// The state of a CIDR block.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StateSubnetCidrBlockState>))]
public sealed class StateSubnetCidrBlockState : OpenStringEnum<StateSubnetCidrBlockState>
{
    private StateSubnetCidrBlockState(string value) : base(value)
    {
    }

    public static readonly StateSubnetCidrBlockState Associating = new("associating");

    public static readonly StateSubnetCidrBlockState Associated = new("associated");

    public static readonly StateSubnetCidrBlockState Disassociating = new("disassociating");

    public static readonly StateSubnetCidrBlockState Disassociated = new("disassociated");

    public static readonly StateSubnetCidrBlockState Failing = new("failing");

    public static readonly StateSubnetCidrBlockState Failed = new("failed");

    public TResult Match<TResult>(Func<TResult> onAssociating,
        Func<TResult> onAssociated,
        Func<TResult> onDisassociating,
        Func<TResult> onDisassociated,
        Func<TResult> onFailing,
        Func<TResult> onFailed,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Associating => onAssociating(),
            _ when this == Associated => onAssociated(),
            _ when this == Disassociating => onDisassociating(),
            _ when this == Disassociated => onDisassociated(),
            _ when this == Failing => onFailing(),
            _ when this == Failed => onFailed(),
            _ => otherwise(Value)
        };

    public void Match(Action onAssociating,
        Action onAssociated,
        Action onDisassociating,
        Action onDisassociated,
        Action onFailing,
        Action onFailed,
        Action<string> otherwise)
    {
        if (this == Associating) onAssociating();
        else if (this == Associated) onAssociated();
        else if (this == Disassociating) onDisassociating();
        else if (this == Disassociated) onDisassociated();
        else if (this == Failing) onFailing();
        else if (this == Failed) onFailed();
        else otherwise(Value);
    }
}
