using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Enum;

namespace AmazonEc2.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<InterfaceTypeAmazonElasticComputeCloudOperationsApi>))]
public sealed class InterfaceTypeAmazonElasticComputeCloudOperationsApi : OpenStringEnum<InterfaceTypeAmazonElasticComputeCloudOperationsApi>
{
    private InterfaceTypeAmazonElasticComputeCloudOperationsApi(string value) : base(value)
    {
    }

    public static readonly InterfaceTypeAmazonElasticComputeCloudOperationsApi Interface = new("interface");

    public static readonly InterfaceTypeAmazonElasticComputeCloudOperationsApi Efa = new("efa");

    public static readonly InterfaceTypeAmazonElasticComputeCloudOperationsApi EfaOnly = new("efa-only");

    public static readonly InterfaceTypeAmazonElasticComputeCloudOperationsApi Secondary = new("secondary");

    public TResult Match<TResult>(Func<TResult> onInterface,
        Func<TResult> onEfa,
        Func<TResult> onEfaOnly,
        Func<TResult> onSecondary,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Interface => onInterface(),
            _ when this == Efa => onEfa(),
            _ when this == EfaOnly => onEfaOnly(),
            _ when this == Secondary => onSecondary(),
            _ => otherwise(Value)
        };

    public void Match(Action onInterface, Action onEfa, Action onEfaOnly, Action onSecondary, Action<string> otherwise)
    {
        if (this == Interface) onInterface();
        else if (this == Efa) onEfa();
        else if (this == EfaOnly) onEfaOnly();
        else if (this == Secondary) onSecondary();
        else otherwise(Value);
    }
}
