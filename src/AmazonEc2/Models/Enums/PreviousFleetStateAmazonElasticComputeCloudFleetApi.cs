using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Enum;

namespace AmazonEc2.Models.Enums;

/// <summary>
/// The previous state of the EC2 Fleet.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<PreviousFleetStateAmazonElasticComputeCloudFleetApi>))]
public sealed class PreviousFleetStateAmazonElasticComputeCloudFleetApi : OpenStringEnum<PreviousFleetStateAmazonElasticComputeCloudFleetApi>
{
    private PreviousFleetStateAmazonElasticComputeCloudFleetApi(string value) : base(value)
    {
    }

    public static readonly PreviousFleetStateAmazonElasticComputeCloudFleetApi Submitted = new("submitted");

    public static readonly PreviousFleetStateAmazonElasticComputeCloudFleetApi Active = new("active");

    public static readonly PreviousFleetStateAmazonElasticComputeCloudFleetApi Deleted = new("deleted");

    public static readonly PreviousFleetStateAmazonElasticComputeCloudFleetApi Failed = new("failed");

    public static readonly PreviousFleetStateAmazonElasticComputeCloudFleetApi DeletedRunning = new("deleted_running");

    public static readonly PreviousFleetStateAmazonElasticComputeCloudFleetApi DeletedTerminating = new(
        "deleted_terminating");

    public static readonly PreviousFleetStateAmazonElasticComputeCloudFleetApi Modifying = new("modifying");

    public TResult Match<TResult>(Func<TResult> onSubmitted,
        Func<TResult> onActive,
        Func<TResult> onDeleted,
        Func<TResult> onFailed,
        Func<TResult> onDeletedRunning,
        Func<TResult> onDeletedTerminating,
        Func<TResult> onModifying,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Submitted => onSubmitted(),
            _ when this == Active => onActive(),
            _ when this == Deleted => onDeleted(),
            _ when this == Failed => onFailed(),
            _ when this == DeletedRunning => onDeletedRunning(),
            _ when this == DeletedTerminating => onDeletedTerminating(),
            _ when this == Modifying => onModifying(),
            _ => otherwise(Value)
        };

    public void Match(Action onSubmitted,
        Action onActive,
        Action onDeleted,
        Action onFailed,
        Action onDeletedRunning,
        Action onDeletedTerminating,
        Action onModifying,
        Action<string> otherwise)
    {
        if (this == Submitted) onSubmitted();
        else if (this == Active) onActive();
        else if (this == Deleted) onDeleted();
        else if (this == Failed) onFailed();
        else if (this == DeletedRunning) onDeletedRunning();
        else if (this == DeletedTerminating) onDeletedTerminating();
        else if (this == Modifying) onModifying();
        else otherwise(Value);
    }
}
