using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Enum;

namespace AmazonEc2.Models.Enums;

/// <summary>
/// The current state of the event window.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StateAmazonElasticComputeCloudInstanceEventWindowApi>))]
public sealed class StateAmazonElasticComputeCloudInstanceEventWindowApi : OpenStringEnum<StateAmazonElasticComputeCloudInstanceEventWindowApi>
{
    private StateAmazonElasticComputeCloudInstanceEventWindowApi(string value) : base(value)
    {
    }

    public static readonly StateAmazonElasticComputeCloudInstanceEventWindowApi Creating = new("creating");

    public static readonly StateAmazonElasticComputeCloudInstanceEventWindowApi Deleting = new("deleting");

    public static readonly StateAmazonElasticComputeCloudInstanceEventWindowApi Active = new("active");

    public static readonly StateAmazonElasticComputeCloudInstanceEventWindowApi Deleted = new("deleted");

    public TResult Match<TResult>(Func<TResult> onCreating,
        Func<TResult> onDeleting,
        Func<TResult> onActive,
        Func<TResult> onDeleted,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Creating => onCreating(),
            _ when this == Deleting => onDeleting(),
            _ when this == Active => onActive(),
            _ when this == Deleted => onDeleted(),
            _ => otherwise(Value)
        };

    public void Match(Action onCreating, Action onDeleting, Action onActive, Action onDeleted, Action<string> otherwise)
    {
        if (this == Creating) onCreating();
        else if (this == Deleting) onDeleting();
        else if (this == Active) onActive();
        else if (this == Deleted) onDeleted();
        else otherwise(Value);
    }
}
