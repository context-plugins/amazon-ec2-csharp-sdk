using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Enum;

namespace AmazonEc2.Models.Enums;

/// <summary>
/// The type of resource that was defined for pre-provisioning the AMI for Windows fast launch.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ResourceTypeEnableFastLaunchResult>))]
public sealed class ResourceTypeEnableFastLaunchResult : OpenStringEnum<ResourceTypeEnableFastLaunchResult>
{
    private ResourceTypeEnableFastLaunchResult(string value) : base(value)
    {
    }

    public static readonly ResourceTypeEnableFastLaunchResult Snapshot = new("snapshot");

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
