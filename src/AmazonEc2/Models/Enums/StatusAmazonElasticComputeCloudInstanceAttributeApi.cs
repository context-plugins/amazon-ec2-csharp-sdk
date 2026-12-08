using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Enum;

namespace AmazonEc2.Models.Enums;

/// <summary>
/// The attachment state.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatusAmazonElasticComputeCloudInstanceAttributeApi>))]
public sealed class StatusAmazonElasticComputeCloudInstanceAttributeApi : OpenStringEnum<StatusAmazonElasticComputeCloudInstanceAttributeApi>
{
    private StatusAmazonElasticComputeCloudInstanceAttributeApi(string value) : base(value)
    {
    }

    public static readonly StatusAmazonElasticComputeCloudInstanceAttributeApi Attaching = new("attaching");

    public static readonly StatusAmazonElasticComputeCloudInstanceAttributeApi Attached = new("attached");

    public static readonly StatusAmazonElasticComputeCloudInstanceAttributeApi Detaching = new("detaching");

    public static readonly StatusAmazonElasticComputeCloudInstanceAttributeApi Detached = new("detached");

    public TResult Match<TResult>(Func<TResult> onAttaching,
        Func<TResult> onAttached,
        Func<TResult> onDetaching,
        Func<TResult> onDetached,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Attaching => onAttaching(),
            _ when this == Attached => onAttached(),
            _ when this == Detaching => onDetaching(),
            _ when this == Detached => onDetached(),
            _ => otherwise(Value)
        };

    public void Match(Action onAttaching,
        Action onAttached,
        Action onDetaching,
        Action onDetached,
        Action<string> otherwise)
    {
        if (this == Attaching) onAttaching();
        else if (this == Attached) onAttached();
        else if (this == Detaching) onDetaching();
        else if (this == Detached) onDetached();
        else otherwise(Value);
    }
}
