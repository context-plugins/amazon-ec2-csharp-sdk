using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Enum;

namespace AmazonEc2.Models.Enums;

/// <summary>
/// The current instance-level application status. This status is derived from application status checks with Aggregation set to included. Possible values: ok – All included checks passed. impaired – At least one included check failed. initializing – At least one included check is initializing, and no included check is impaired. insufficient-data – At least one included check has insufficient data, and no included check is impaired or initializing. not-applicable – No checks with Aggregation set to included apply to the instance. suppressed – Application status reporting is suppressed for the inst
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatusAmazonElasticComputeCloudOperationsApi>))]
public sealed class StatusAmazonElasticComputeCloudOperationsApi : OpenStringEnum<StatusAmazonElasticComputeCloudOperationsApi>
{
    private StatusAmazonElasticComputeCloudOperationsApi(string value) : base(value)
    {
    }

    public static readonly StatusAmazonElasticComputeCloudOperationsApi Ok = new("ok");

    public static readonly StatusAmazonElasticComputeCloudOperationsApi Impaired = new("impaired");

    public static readonly StatusAmazonElasticComputeCloudOperationsApi Initializing = new("initializing");

    public static readonly StatusAmazonElasticComputeCloudOperationsApi InsufficientData = new("insufficient-data");

    public static readonly StatusAmazonElasticComputeCloudOperationsApi NotApplicable = new("not-applicable");

    public static readonly StatusAmazonElasticComputeCloudOperationsApi Suppressed = new("suppressed");

    public TResult Match<TResult>(Func<TResult> onOk,
        Func<TResult> onImpaired,
        Func<TResult> onInitializing,
        Func<TResult> onInsufficientData,
        Func<TResult> onNotApplicable,
        Func<TResult> onSuppressed,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Ok => onOk(),
            _ when this == Impaired => onImpaired(),
            _ when this == Initializing => onInitializing(),
            _ when this == InsufficientData => onInsufficientData(),
            _ when this == NotApplicable => onNotApplicable(),
            _ when this == Suppressed => onSuppressed(),
            _ => otherwise(Value)
        };

    public void Match(Action onOk,
        Action onImpaired,
        Action onInitializing,
        Action onInsufficientData,
        Action onNotApplicable,
        Action onSuppressed,
        Action<string> otherwise)
    {
        if (this == Ok) onOk();
        else if (this == Impaired) onImpaired();
        else if (this == Initializing) onInitializing();
        else if (this == InsufficientData) onInsufficientData();
        else if (this == NotApplicable) onNotApplicable();
        else if (this == Suppressed) onSuppressed();
        else otherwise(Value);
    }
}
