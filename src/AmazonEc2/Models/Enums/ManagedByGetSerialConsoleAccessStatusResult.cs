using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Enum;

namespace AmazonEc2.Models.Enums;

/// <summary>
/// The entity that manages access to the serial console. Possible values include: account - Access is managed by the account. declarative-policy - Access is managed by a declarative policy and can't be modified by the account.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ManagedByGetSerialConsoleAccessStatusResult>))]
public sealed class ManagedByGetSerialConsoleAccessStatusResult : OpenStringEnum<ManagedByGetSerialConsoleAccessStatusResult>
{
    private ManagedByGetSerialConsoleAccessStatusResult(string value) : base(value)
    {
    }

    public static readonly ManagedByGetSerialConsoleAccessStatusResult Account = new("account");

    public static readonly ManagedByGetSerialConsoleAccessStatusResult DeclarativePolicy = new("declarative-policy");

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
