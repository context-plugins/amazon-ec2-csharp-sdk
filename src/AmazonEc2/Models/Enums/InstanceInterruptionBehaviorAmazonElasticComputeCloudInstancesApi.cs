using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Enum;

namespace AmazonEc2.Models.Enums;

/// <summary>
/// The behavior when a Spot Instance is interrupted. If Configured (for HibernationOptions ) is set to true, the InstanceInterruptionBehavior parameter is automatically set to hibernate. If you set it to stop or terminate, you'll get an error. If Configured (for HibernationOptions ) is set to false or null, the InstanceInterruptionBehavior parameter is automatically set to terminate. You can also set it to stop or hibernate. For more information, see Interruption behavior in the Amazon EC2 User Guide.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<InstanceInterruptionBehaviorAmazonElasticComputeCloudInstancesApi>))]
public sealed class InstanceInterruptionBehaviorAmazonElasticComputeCloudInstancesApi : OpenStringEnum<InstanceInterruptionBehaviorAmazonElasticComputeCloudInstancesApi>
{
    private InstanceInterruptionBehaviorAmazonElasticComputeCloudInstancesApi(string value) : base(value)
    {
    }

    public static readonly InstanceInterruptionBehaviorAmazonElasticComputeCloudInstancesApi Hibernate = new(
        "hibernate");

    public static readonly InstanceInterruptionBehaviorAmazonElasticComputeCloudInstancesApi Stop = new("stop");

    public static readonly InstanceInterruptionBehaviorAmazonElasticComputeCloudInstancesApi Terminate = new(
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
