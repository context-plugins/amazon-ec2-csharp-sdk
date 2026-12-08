using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Enum;

namespace AmazonEc2.Models.Enums;

/// <summary>
/// The operation to perform when evaluating this condition.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<Operation>))]
public sealed class Operation : OpenStringEnum<Operation>
{
    private Operation(string value) : base(value)
    {
    }

    public static readonly Operation EqualsMember = new("equals");

    public static readonly Operation NotEquals = new("not-equals");

    public static readonly Operation SubnetOf = new("subnet-of");

    public TResult Match<TResult>(Func<TResult> onEqualsMember,
        Func<TResult> onNotEquals,
        Func<TResult> onSubnetOf,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == EqualsMember => onEqualsMember(),
            _ when this == NotEquals => onNotEquals(),
            _ when this == SubnetOf => onSubnetOf(),
            _ => otherwise(Value)
        };

    public void Match(Action onEqualsMember, Action onNotEquals, Action onSubnetOf, Action<string> otherwise)
    {
        if (this == EqualsMember) onEqualsMember();
        else if (this == NotEquals) onNotEquals();
        else if (this == SubnetOf) onSubnetOf();
        else otherwise(Value);
    }
}
