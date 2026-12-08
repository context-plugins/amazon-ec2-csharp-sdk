using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Enum;

namespace AmazonEc2.Models.Enums;

/// <summary>
/// The name of the option. For ec2:Instance: Specify state-name - The current state of the EC2 instance. For ec2:LaunchTemplate: Specify version-depth - The number of launch template versions to check, starting from the most recent version.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<OptionName>))]
public sealed class OptionName : OpenStringEnum<OptionName>
{
    private OptionName(string value) : base(value)
    {
    }

    public static readonly OptionName StateName = new("state-name");

    public static readonly OptionName VersionDepth = new("version-depth");

    public TResult Match<TResult>(Func<TResult> onStateName,
        Func<TResult> onVersionDepth,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == StateName => onStateName(),
            _ when this == VersionDepth => onVersionDepth(),
            _ => otherwise(Value)
        };

    public void Match(Action onStateName, Action onVersionDepth, Action<string> otherwise)
    {
        if (this == StateName) onStateName();
        else if (this == VersionDepth) onVersionDepth();
        else otherwise(Value);
    }
}
