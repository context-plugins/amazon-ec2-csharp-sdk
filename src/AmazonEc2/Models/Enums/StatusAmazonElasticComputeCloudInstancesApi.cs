using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Enum;

namespace AmazonEc2.Models.Enums;

/// <summary>
/// The current status.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatusAmazonElasticComputeCloudInstancesApi>))]
public sealed class StatusAmazonElasticComputeCloudInstancesApi : OpenStringEnum<StatusAmazonElasticComputeCloudInstancesApi>
{
    private StatusAmazonElasticComputeCloudInstancesApi(string value) : base(value)
    {
    }

    public static readonly StatusAmazonElasticComputeCloudInstancesApi Ok = new("ok");

    public static readonly StatusAmazonElasticComputeCloudInstancesApi Impaired = new("impaired");

    public static readonly StatusAmazonElasticComputeCloudInstancesApi InsufficientData = new("insufficient-data");

    public static readonly StatusAmazonElasticComputeCloudInstancesApi NotApplicable = new("not-applicable");

    public static readonly StatusAmazonElasticComputeCloudInstancesApi Initializing = new("initializing");

    public TResult Match<TResult>(Func<TResult> onOk,
        Func<TResult> onImpaired,
        Func<TResult> onInsufficientData,
        Func<TResult> onNotApplicable,
        Func<TResult> onInitializing,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Ok => onOk(),
            _ when this == Impaired => onImpaired(),
            _ when this == InsufficientData => onInsufficientData(),
            _ when this == NotApplicable => onNotApplicable(),
            _ when this == Initializing => onInitializing(),
            _ => otherwise(Value)
        };

    public void Match(Action onOk,
        Action onImpaired,
        Action onInsufficientData,
        Action onNotApplicable,
        Action onInitializing,
        Action<string> otherwise)
    {
        if (this == Ok) onOk();
        else if (this == Impaired) onImpaired();
        else if (this == InsufficientData) onInsufficientData();
        else if (this == NotApplicable) onNotApplicable();
        else if (this == Initializing) onInitializing();
        else otherwise(Value);
    }
}
