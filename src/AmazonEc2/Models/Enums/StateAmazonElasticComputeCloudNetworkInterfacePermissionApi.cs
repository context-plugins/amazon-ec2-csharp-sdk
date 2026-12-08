using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Enum;

namespace AmazonEc2.Models.Enums;

/// <summary>
/// The state of the permission.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StateAmazonElasticComputeCloudNetworkInterfacePermissionApi>))]
public sealed class StateAmazonElasticComputeCloudNetworkInterfacePermissionApi : OpenStringEnum<StateAmazonElasticComputeCloudNetworkInterfacePermissionApi>
{
    private StateAmazonElasticComputeCloudNetworkInterfacePermissionApi(string value) : base(value)
    {
    }

    public static readonly StateAmazonElasticComputeCloudNetworkInterfacePermissionApi Pending = new("pending");

    public static readonly StateAmazonElasticComputeCloudNetworkInterfacePermissionApi Granted = new("granted");

    public static readonly StateAmazonElasticComputeCloudNetworkInterfacePermissionApi Revoking = new("revoking");

    public static readonly StateAmazonElasticComputeCloudNetworkInterfacePermissionApi Revoked = new("revoked");

    public TResult Match<TResult>(Func<TResult> onPending,
        Func<TResult> onGranted,
        Func<TResult> onRevoking,
        Func<TResult> onRevoked,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Pending => onPending(),
            _ when this == Granted => onGranted(),
            _ when this == Revoking => onRevoking(),
            _ when this == Revoked => onRevoked(),
            _ => otherwise(Value)
        };

    public void Match(Action onPending, Action onGranted, Action onRevoking, Action onRevoked, Action<string> otherwise)
    {
        if (this == Pending) onPending();
        else if (this == Granted) onGranted();
        else if (this == Revoking) onRevoking();
        else if (this == Revoked) onRevoked();
        else otherwise(Value);
    }
}
