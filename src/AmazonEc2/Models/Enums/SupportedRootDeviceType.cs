using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Enum;

namespace AmazonEc2.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<SupportedRootDeviceType>))]
public sealed class SupportedRootDeviceType : OpenStringEnum<SupportedRootDeviceType>
{
    private SupportedRootDeviceType(string value) : base(value)
    {
    }

    public static readonly SupportedRootDeviceType Ebs = new("ebs");

    public static readonly SupportedRootDeviceType InstanceStore = new("instance-store");

    public TResult Match<TResult>(Func<TResult> onEbs,
        Func<TResult> onInstanceStore,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Ebs => onEbs(),
            _ when this == InstanceStore => onInstanceStore(),
            _ => otherwise(Value)
        };

    public void Match(Action onEbs, Action onInstanceStore, Action<string> otherwise)
    {
        if (this == Ebs) onEbs();
        else if (this == InstanceStore) onInstanceStore();
        else otherwise(Value);
    }
}
