using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Enum;

namespace AmazonEc2.Models.Enums;

/// <summary>
/// The discovery failure code. assume-role-failure - IPAM could not assume the Amazon Web Services IAM service-linked role. This could be because of any of the following: SLR has not been created yet and IPAM is still creating it. You have opted-out of the IPAM home Region. Account you are using as your IPAM account has been suspended. throttling-failure - IPAM account is already using the allotted transactions per second and IPAM is receiving a throttling error when assuming the Amazon Web Services IAM SLR. unauthorized-failure - Amazon Web Services account making the request is not authorized.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<CodeIpamDiscoveryFailureReason>))]
public sealed class CodeIpamDiscoveryFailureReason : OpenStringEnum<CodeIpamDiscoveryFailureReason>
{
    private CodeIpamDiscoveryFailureReason(string value) : base(value)
    {
    }

    public static readonly CodeIpamDiscoveryFailureReason AssumeRoleFailure = new("assume-role-failure");

    public static readonly CodeIpamDiscoveryFailureReason ThrottlingFailure = new("throttling-failure");

    public static readonly CodeIpamDiscoveryFailureReason UnauthorizedFailure = new("unauthorized-failure");

    public TResult Match<TResult>(Func<TResult> onAssumeRoleFailure,
        Func<TResult> onThrottlingFailure,
        Func<TResult> onUnauthorizedFailure,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == AssumeRoleFailure => onAssumeRoleFailure(),
            _ when this == ThrottlingFailure => onThrottlingFailure(),
            _ when this == UnauthorizedFailure => onUnauthorizedFailure(),
            _ => otherwise(Value)
        };

    public void Match(Action onAssumeRoleFailure,
        Action onThrottlingFailure,
        Action onUnauthorizedFailure,
        Action<string> otherwise)
    {
        if (this == AssumeRoleFailure) onAssumeRoleFailure();
        else if (this == ThrottlingFailure) onThrottlingFailure();
        else if (this == UnauthorizedFailure) onUnauthorizedFailure();
        else otherwise(Value);
    }
}
