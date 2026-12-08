using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Enum;

namespace AmazonEc2.Models.Enums;

/// <summary>
/// The entity that manages the state of VPC BPA. Possible values include: account - The state is managed by the account. declarative-policy - The state is managed by a declarative policy and can't be modified by the account.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ManagedByVpcBlockPublicAccessOptions>))]
public sealed class ManagedByVpcBlockPublicAccessOptions : OpenStringEnum<ManagedByVpcBlockPublicAccessOptions>
{
    private ManagedByVpcBlockPublicAccessOptions(string value) : base(value)
    {
    }

    public static readonly ManagedByVpcBlockPublicAccessOptions Account = new("account");

    public static readonly ManagedByVpcBlockPublicAccessOptions DeclarativePolicy = new("declarative-policy");

    public TResult Match<TResult>(Func<TResult> onAccount,
        Func<TResult> onDeclarativePolicy,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Account => onAccount(),
            _ when this == DeclarativePolicy => onDeclarativePolicy(),
            _ => otherwise(Value)
        };

    public void Match(Action onAccount, Action onDeclarativePolicy, Action<string> otherwise)
    {
        if (this == Account) onAccount();
        else if (this == DeclarativePolicy) onDeclarativePolicy();
        else otherwise(Value);
    }
}
