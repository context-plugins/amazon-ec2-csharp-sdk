using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Enum;

namespace AmazonEc2.Models.Enums;

/// <summary>
/// The entity that manages the account-level VPC Encryption Control configuration.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ManagedByAmazonElasticComputeCloudOperationsApi>))]
public sealed class ManagedByAmazonElasticComputeCloudOperationsApi : OpenStringEnum<ManagedByAmazonElasticComputeCloudOperationsApi>
{
    private ManagedByAmazonElasticComputeCloudOperationsApi(string value) : base(value)
    {
    }

    public static readonly ManagedByAmazonElasticComputeCloudOperationsApi Account = new("account");

    public static readonly ManagedByAmazonElasticComputeCloudOperationsApi DeclarativePolicy = new(
        "declarative-policy");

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
