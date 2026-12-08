using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Enum;

namespace AmazonEc2.Models.Enums;

/// <summary>
/// The resource type that Amazon EC2 uses for pre-provisioning the Windows AMI. Supported values include: snapshot.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ResourceTypeDescribeFastLaunchImagesSuccessItem>))]
public sealed class ResourceTypeDescribeFastLaunchImagesSuccessItem : OpenStringEnum<ResourceTypeDescribeFastLaunchImagesSuccessItem>
{
    private ResourceTypeDescribeFastLaunchImagesSuccessItem(string value) : base(value)
    {
    }

    public static readonly ResourceTypeDescribeFastLaunchImagesSuccessItem Snapshot = new("snapshot");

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
