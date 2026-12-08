using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Enum;

namespace AmazonEc2.Models.Enums;

/// <summary>
/// Enables or disables access to an instance's tags from the instance metadata. For more information, see View tags for your EC2 instances using instance metadata in the Amazon EC2 User Guide.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<InstanceMetadataTagsNopreference>))]
public sealed class InstanceMetadataTagsNopreference : OpenStringEnum<InstanceMetadataTagsNopreference>
{
    private InstanceMetadataTagsNopreference(string value) : base(value)
    {
    }

    public static readonly InstanceMetadataTagsNopreference Disabled = new("disabled");

    public static readonly InstanceMetadataTagsNopreference Enabled = new("enabled");

    public static readonly InstanceMetadataTagsNopreference NoPreference = new("no-preference");

    public TResult Match<TResult>(Func<TResult> onDisabled,
        Func<TResult> onEnabled,
        Func<TResult> onNoPreference,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Disabled => onDisabled(),
            _ when this == Enabled => onEnabled(),
            _ when this == NoPreference => onNoPreference(),
            _ => otherwise(Value)
        };

    public void Match(Action onDisabled, Action onEnabled, Action onNoPreference, Action<string> otherwise)
    {
        if (this == Disabled) onDisabled();
        else if (this == Enabled) onEnabled();
        else if (this == NoPreference) onNoPreference();
        else otherwise(Value);
    }
}
