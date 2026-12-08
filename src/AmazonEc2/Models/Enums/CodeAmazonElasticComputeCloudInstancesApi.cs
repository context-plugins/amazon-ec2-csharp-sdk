using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Enum;

namespace AmazonEc2.Models.Enums;

/// <summary>
/// The event code.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<CodeAmazonElasticComputeCloudInstancesApi>))]
public sealed class CodeAmazonElasticComputeCloudInstancesApi : OpenStringEnum<CodeAmazonElasticComputeCloudInstancesApi>
{
    private CodeAmazonElasticComputeCloudInstancesApi(string value) : base(value)
    {
    }

    public static readonly CodeAmazonElasticComputeCloudInstancesApi InstanceReboot = new("instance-reboot");

    public static readonly CodeAmazonElasticComputeCloudInstancesApi SystemReboot = new("system-reboot");

    public static readonly CodeAmazonElasticComputeCloudInstancesApi SystemMaintenance = new("system-maintenance");

    public static readonly CodeAmazonElasticComputeCloudInstancesApi InstanceRetirement = new("instance-retirement");

    public static readonly CodeAmazonElasticComputeCloudInstancesApi InstanceStop = new("instance-stop");

    public TResult Match<TResult>(Func<TResult> onInstanceReboot,
        Func<TResult> onSystemReboot,
        Func<TResult> onSystemMaintenance,
        Func<TResult> onInstanceRetirement,
        Func<TResult> onInstanceStop,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == InstanceReboot => onInstanceReboot(),
            _ when this == SystemReboot => onSystemReboot(),
            _ when this == SystemMaintenance => onSystemMaintenance(),
            _ when this == InstanceRetirement => onInstanceRetirement(),
            _ when this == InstanceStop => onInstanceStop(),
            _ => otherwise(Value)
        };

    public void Match(Action onInstanceReboot,
        Action onSystemReboot,
        Action onSystemMaintenance,
        Action onInstanceRetirement,
        Action onInstanceStop,
        Action<string> otherwise)
    {
        if (this == InstanceReboot) onInstanceReboot();
        else if (this == SystemReboot) onSystemReboot();
        else if (this == SystemMaintenance) onSystemMaintenance();
        else if (this == InstanceRetirement) onInstanceRetirement();
        else if (this == InstanceStop) onInstanceStop();
        else otherwise(Value);
    }
}
