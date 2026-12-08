using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Enum;

namespace AmazonEc2.Models.Enums;

/// <summary>
/// Indicates whether access to instance tags from the instance metadata is enabled or disabled. For more information, see View tags for your EC2 instances using instance metadata.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<InstanceMetadataTagsInstanceMetadataOptionsResponse>))]
public sealed class InstanceMetadataTagsInstanceMetadataOptionsResponse : OpenStringEnum<InstanceMetadataTagsInstanceMetadataOptionsResponse>
{
    private InstanceMetadataTagsInstanceMetadataOptionsResponse(string value) : base(value)
    {
    }

    public static readonly InstanceMetadataTagsInstanceMetadataOptionsResponse Disabled = new("disabled");

    public static readonly InstanceMetadataTagsInstanceMetadataOptionsResponse Enabled = new("enabled");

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
