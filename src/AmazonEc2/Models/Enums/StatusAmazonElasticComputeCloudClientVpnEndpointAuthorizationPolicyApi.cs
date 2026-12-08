using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Enum;

namespace AmazonEc2.Models.Enums;

/// <summary>
/// The current state of the authorization policy.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatusAmazonElasticComputeCloudClientVpnEndpointAuthorizationPolicyApi>))]
public sealed class StatusAmazonElasticComputeCloudClientVpnEndpointAuthorizationPolicyApi : OpenStringEnum<StatusAmazonElasticComputeCloudClientVpnEndpointAuthorizationPolicyApi>
{
    private StatusAmazonElasticComputeCloudClientVpnEndpointAuthorizationPolicyApi(string value) : base(value)
    {
    }

    public static readonly StatusAmazonElasticComputeCloudClientVpnEndpointAuthorizationPolicyApi Creating = new(
        "creating");

    public static readonly StatusAmazonElasticComputeCloudClientVpnEndpointAuthorizationPolicyApi Updating = new(
        "updating");

    public static readonly StatusAmazonElasticComputeCloudClientVpnEndpointAuthorizationPolicyApi Active = new(
        "active");

    public static readonly StatusAmazonElasticComputeCloudClientVpnEndpointAuthorizationPolicyApi Failed = new(
        "failed");

    public static readonly StatusAmazonElasticComputeCloudClientVpnEndpointAuthorizationPolicyApi Deleting = new(
        "deleting");

    public TResult Match<TResult>(Func<TResult> onCreating,
        Func<TResult> onUpdating,
        Func<TResult> onActive,
        Func<TResult> onFailed,
        Func<TResult> onDeleting,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Creating => onCreating(),
            _ when this == Updating => onUpdating(),
            _ when this == Active => onActive(),
            _ when this == Failed => onFailed(),
            _ when this == Deleting => onDeleting(),
            _ => otherwise(Value)
        };

    public void Match(Action onCreating,
        Action onUpdating,
        Action onActive,
        Action onFailed,
        Action onDeleting,
        Action<string> otherwise)
    {
        if (this == Creating) onCreating();
        else if (this == Updating) onUpdating();
        else if (this == Active) onActive();
        else if (this == Failed) onFailed();
        else if (this == Deleting) onDeleting();
        else otherwise(Value);
    }
}
