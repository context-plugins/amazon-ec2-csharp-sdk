using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Enum;

namespace AmazonEc2.Models.Enums;

/// <summary>
/// Set to enabled to allow access to instance tags from the instance metadata. Set to disabled to turn off access to instance tags from the instance metadata. For more information, see View tags for your EC2 instances using instance metadata. Default: disabled
/// </summary>
[JsonConverter(typeof(StringEnumConverter<InstanceMetadataTagsLaunchTemplateInstanceMetadataOptions>))]
public sealed class InstanceMetadataTagsLaunchTemplateInstanceMetadataOptions : OpenStringEnum<InstanceMetadataTagsLaunchTemplateInstanceMetadataOptions>
{
    private InstanceMetadataTagsLaunchTemplateInstanceMetadataOptions(string value) : base(value)
    {
    }

    public static readonly InstanceMetadataTagsLaunchTemplateInstanceMetadataOptions Disabled = new("disabled");

    public static readonly InstanceMetadataTagsLaunchTemplateInstanceMetadataOptions Enabled = new("enabled");

    public TResult Match<TResult>(Func<TResult> onDisabled, Func<TResult> onEnabled, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Disabled => onDisabled(),
            _ when this == Enabled => onEnabled(),
            _ => otherwise(Value)
        };

    public void Match(Action onDisabled, Action onEnabled, Action<string> otherwise)
    {
        if (this == Disabled) onDisabled();
        else if (this == Enabled) onEnabled();
        else otherwise(Value);
    }
}
