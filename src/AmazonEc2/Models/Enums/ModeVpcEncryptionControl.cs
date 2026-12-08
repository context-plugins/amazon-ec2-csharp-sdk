using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Enum;

namespace AmazonEc2.Models.Enums;

/// <summary>
/// The encryption mode for the VPC Encryption Control configuration.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ModeVpcEncryptionControl>))]
public sealed class ModeVpcEncryptionControl : OpenStringEnum<ModeVpcEncryptionControl>
{
    private ModeVpcEncryptionControl(string value) : base(value)
    {
    }

    public static readonly ModeVpcEncryptionControl Monitor = new("monitor");

    public static readonly ModeVpcEncryptionControl Enforce = new("enforce");

    public TResult Match<TResult>(Func<TResult> onMonitor, Func<TResult> onEnforce, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Monitor => onMonitor(),
            _ when this == Enforce => onEnforce(),
            _ => otherwise(Value)
        };

    public void Match(Action onMonitor, Action onEnforce, Action<string> otherwise)
    {
        if (this == Monitor) onMonitor();
        else if (this == Enforce) onEnforce();
        else otherwise(Value);
    }
}
