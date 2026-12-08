using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Enum;

namespace AmazonEc2.Models.Enums;

/// <summary>
/// The behavior when a Spot Instance is interrupted. The default is terminate.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<InstanceInterruptionBehaviorAmazonElasticComputeCloudLaunchTemplateVersionApi>))]
public sealed class InstanceInterruptionBehaviorAmazonElasticComputeCloudLaunchTemplateVersionApi : OpenStringEnum<InstanceInterruptionBehaviorAmazonElasticComputeCloudLaunchTemplateVersionApi>
{
    private InstanceInterruptionBehaviorAmazonElasticComputeCloudLaunchTemplateVersionApi(string value) : base(value)
    {
    }

    public static readonly InstanceInterruptionBehaviorAmazonElasticComputeCloudLaunchTemplateVersionApi Hibernate = new(
        "hibernate");

    public static readonly InstanceInterruptionBehaviorAmazonElasticComputeCloudLaunchTemplateVersionApi Stop = new(
        "stop");

    public static readonly InstanceInterruptionBehaviorAmazonElasticComputeCloudLaunchTemplateVersionApi Terminate = new(
        "terminate");

    public TResult Match<TResult>(Func<TResult> onHibernate,
        Func<TResult> onStop,
        Func<TResult> onTerminate,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Hibernate => onHibernate(),
            _ when this == Stop => onStop(),
            _ when this == Terminate => onTerminate(),
            _ => otherwise(Value)
        };

    public void Match(Action onHibernate, Action onStop, Action onTerminate, Action<string> otherwise)
    {
        if (this == Hibernate) onHibernate();
        else if (this == Stop) onStop();
        else if (this == Terminate) onTerminate();
        else otherwise(Value);
    }
}
