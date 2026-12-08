using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Enum;

namespace AmazonEc2.Models.Enums;

/// <summary>
/// The status code of the Verified Access endpoint.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<CodeAmazonElasticComputeCloudVerifiedAccessEndpointApi>))]
public sealed class CodeAmazonElasticComputeCloudVerifiedAccessEndpointApi : OpenStringEnum<CodeAmazonElasticComputeCloudVerifiedAccessEndpointApi>
{
    private CodeAmazonElasticComputeCloudVerifiedAccessEndpointApi(string value) : base(value)
    {
    }

    public static readonly CodeAmazonElasticComputeCloudVerifiedAccessEndpointApi Pending = new("pending");

    public static readonly CodeAmazonElasticComputeCloudVerifiedAccessEndpointApi Active = new("active");

    public static readonly CodeAmazonElasticComputeCloudVerifiedAccessEndpointApi Updating = new("updating");

    public static readonly CodeAmazonElasticComputeCloudVerifiedAccessEndpointApi Deleting = new("deleting");

    public static readonly CodeAmazonElasticComputeCloudVerifiedAccessEndpointApi Deleted = new("deleted");

    public TResult Match<TResult>(Func<TResult> onPending,
        Func<TResult> onActive,
        Func<TResult> onUpdating,
        Func<TResult> onDeleting,
        Func<TResult> onDeleted,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Pending => onPending(),
            _ when this == Active => onActive(),
            _ when this == Updating => onUpdating(),
            _ when this == Deleting => onDeleting(),
            _ when this == Deleted => onDeleted(),
            _ => otherwise(Value)
        };

    public void Match(Action onPending,
        Action onActive,
        Action onUpdating,
        Action onDeleting,
        Action onDeleted,
        Action<string> otherwise)
    {
        if (this == Pending) onPending();
        else if (this == Active) onActive();
        else if (this == Updating) onUpdating();
        else if (this == Deleting) onDeleting();
        else if (this == Deleted) onDeleted();
        else otherwise(Value);
    }
}
