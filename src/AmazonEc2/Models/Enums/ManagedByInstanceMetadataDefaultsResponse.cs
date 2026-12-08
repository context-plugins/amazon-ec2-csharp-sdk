using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Enum;

namespace AmazonEc2.Models.Enums;

/// <summary>
/// The entity that manages the IMDS default settings. Possible values include: account - The IMDS default settings are managed by the account. declarative-policy - The IMDS default settings are managed by a declarative policy and can't be modified by the account.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ManagedByInstanceMetadataDefaultsResponse>))]
public sealed class ManagedByInstanceMetadataDefaultsResponse : OpenStringEnum<ManagedByInstanceMetadataDefaultsResponse>
{
    private ManagedByInstanceMetadataDefaultsResponse(string value) : base(value)
    {
    }

    public static readonly ManagedByInstanceMetadataDefaultsResponse Account = new("account");

    public static readonly ManagedByInstanceMetadataDefaultsResponse DeclarativePolicy = new("declarative-policy");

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
