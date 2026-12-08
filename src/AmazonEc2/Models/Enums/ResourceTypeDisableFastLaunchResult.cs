using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Enum;

namespace AmazonEc2.Models.Enums;

/// <summary>
/// The pre-provisioning resource type that must be cleaned after turning off Windows fast launch for the Windows AMI. Supported values include: snapshot.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ResourceTypeDisableFastLaunchResult>))]
public sealed class ResourceTypeDisableFastLaunchResult : OpenStringEnum<ResourceTypeDisableFastLaunchResult>
{
    private ResourceTypeDisableFastLaunchResult(string value) : base(value)
    {
    }

    public static readonly ResourceTypeDisableFastLaunchResult Snapshot = new("snapshot");

    public TResult Match<TResult>(Func<TResult> onSnapshot, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Snapshot => onSnapshot(),
            _ => otherwise(Value)
        };

    public void Match(Action onSnapshot, Action<string> otherwise)
    {
        if (this == Snapshot) onSnapshot();
        else otherwise(Value);
    }
}
