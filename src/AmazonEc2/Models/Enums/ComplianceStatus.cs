using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Enum;

namespace AmazonEc2.Models.Enums;

/// <summary>
/// The compliance status of the IPAM resource. For more information on compliance statuses, see Monitor CIDR usage by resource in the Amazon VPC IPAM User Guide.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ComplianceStatus>))]
public sealed class ComplianceStatus : OpenStringEnum<ComplianceStatus>
{
    private ComplianceStatus(string value) : base(value)
    {
    }

    public static readonly ComplianceStatus Compliant = new("compliant");

    public static readonly ComplianceStatus Noncompliant = new("noncompliant");

    public static readonly ComplianceStatus Unmanaged = new("unmanaged");

    public static readonly ComplianceStatus Ignored = new("ignored");

    public TResult Match<TResult>(Func<TResult> onCompliant,
        Func<TResult> onNoncompliant,
        Func<TResult> onUnmanaged,
        Func<TResult> onIgnored,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Compliant => onCompliant(),
            _ when this == Noncompliant => onNoncompliant(),
            _ when this == Unmanaged => onUnmanaged(),
            _ when this == Ignored => onIgnored(),
            _ => otherwise(Value)
        };

    public void Match(Action onCompliant,
        Action onNoncompliant,
        Action onUnmanaged,
        Action onIgnored,
        Action<string> otherwise)
    {
        if (this == Compliant) onCompliant();
        else if (this == Noncompliant) onNoncompliant();
        else if (this == Unmanaged) onUnmanaged();
        else if (this == Ignored) onIgnored();
        else otherwise(Value);
    }
}
