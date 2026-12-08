using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Enum;

namespace AmazonEc2.Models.Enums;

/// <summary>
/// The encryption mode for the account-level VPC Encryption Control configuration.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ModeAmazonElasticComputeCloudOperationsApi>))]
public sealed class ModeAmazonElasticComputeCloudOperationsApi : OpenStringEnum<ModeAmazonElasticComputeCloudOperationsApi>
{
    private ModeAmazonElasticComputeCloudOperationsApi(string value) : base(value)
    {
    }

    public static readonly ModeAmazonElasticComputeCloudOperationsApi Unmanaged = new("unmanaged");

    public static readonly ModeAmazonElasticComputeCloudOperationsApi AttemptMonitor = new("attempt-monitor");

    public static readonly ModeAmazonElasticComputeCloudOperationsApi AttemptEnforce = new("attempt-enforce");

    public TResult Match<TResult>(Func<TResult> onUnmanaged,
        Func<TResult> onAttemptMonitor,
        Func<TResult> onAttemptEnforce,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Unmanaged => onUnmanaged(),
            _ when this == AttemptMonitor => onAttemptMonitor(),
            _ when this == AttemptEnforce => onAttemptEnforce(),
            _ => otherwise(Value)
        };

    public void Match(Action onUnmanaged, Action onAttemptMonitor, Action onAttemptEnforce, Action<string> otherwise)
    {
        if (this == Unmanaged) onUnmanaged();
        else if (this == AttemptMonitor) onAttemptMonitor();
        else if (this == AttemptEnforce) onAttemptEnforce();
        else otherwise(Value);
    }
}
