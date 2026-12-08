using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Enum;

namespace AmazonEc2.Models.Enums;

/// <summary>
/// The resource type for the tag keys associated with the Flow Logs Amazon EC2 Tags feature fields in your custom log format.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ResourceTypeInstance>))]
public sealed class ResourceTypeInstance : OpenStringEnum<ResourceTypeInstance>
{
    private ResourceTypeInstance(string value) : base(value)
    {
    }

    public static readonly ResourceTypeInstance NetworkInterface = new("network-interface");

    public static readonly ResourceTypeInstance Instance = new("instance");

    public static readonly ResourceTypeInstance AutoScalingGroup = new("auto-scaling-group");

    public TResult Match<TResult>(Func<TResult> onNetworkInterface,
        Func<TResult> onInstance,
        Func<TResult> onAutoScalingGroup,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == NetworkInterface => onNetworkInterface(),
            _ when this == Instance => onInstance(),
            _ when this == AutoScalingGroup => onAutoScalingGroup(),
            _ => otherwise(Value)
        };

    public void Match(Action onNetworkInterface, Action onInstance, Action onAutoScalingGroup, Action<string> otherwise)
    {
        if (this == NetworkInterface) onNetworkInterface();
        else if (this == Instance) onInstance();
        else if (this == AutoScalingGroup) onAutoScalingGroup();
        else otherwise(Value);
    }
}
