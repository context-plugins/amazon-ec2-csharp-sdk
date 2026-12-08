using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Enum;

namespace AmazonEc2.Models.Enums;

/// <summary>
/// The state of the Client VPN endpoint route.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<CodeAmazonElasticComputeCloudClientVpnRouteApi>))]
public sealed class CodeAmazonElasticComputeCloudClientVpnRouteApi : OpenStringEnum<CodeAmazonElasticComputeCloudClientVpnRouteApi>
{
    private CodeAmazonElasticComputeCloudClientVpnRouteApi(string value) : base(value)
    {
    }

    public static readonly CodeAmazonElasticComputeCloudClientVpnRouteApi Creating = new("creating");

    public static readonly CodeAmazonElasticComputeCloudClientVpnRouteApi Active = new("active");

    public static readonly CodeAmazonElasticComputeCloudClientVpnRouteApi Failed = new("failed");

    public static readonly CodeAmazonElasticComputeCloudClientVpnRouteApi Deleting = new("deleting");

    public TResult Match<TResult>(Func<TResult> onCreating,
        Func<TResult> onActive,
        Func<TResult> onFailed,
        Func<TResult> onDeleting,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Creating => onCreating(),
            _ when this == Active => onActive(),
            _ when this == Failed => onFailed(),
            _ when this == Deleting => onDeleting(),
            _ => otherwise(Value)
        };

    public void Match(Action onCreating, Action onActive, Action onFailed, Action onDeleting, Action<string> otherwise)
    {
        if (this == Creating) onCreating();
        else if (this == Active) onActive();
        else if (this == Failed) onFailed();
        else if (this == Deleting) onDeleting();
        else otherwise(Value);
    }
}
