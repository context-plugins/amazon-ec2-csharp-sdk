using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Enum;

namespace AmazonEc2.Models.Enums;

/// <summary>
/// The type of resource referencing the image.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ResourceTypeImageReference>))]
public sealed class ResourceTypeImageReference : OpenStringEnum<ResourceTypeImageReference>
{
    private ResourceTypeImageReference(string value) : base(value)
    {
    }

    public static readonly ResourceTypeImageReference Ec2Instance = new("ec2:Instance");

    public static readonly ResourceTypeImageReference Ec2LaunchTemplate = new("ec2:LaunchTemplate");

    public static readonly ResourceTypeImageReference SsmParameter = new("ssm:Parameter");

    public static readonly ResourceTypeImageReference ImagebuilderImageRecipe = new("imagebuilder:ImageRecipe");

    public static readonly ResourceTypeImageReference ImagebuilderContainerRecipe = new("imagebuilder:ContainerRecipe");

    public TResult Match<TResult>(Func<TResult> onEc2Instance,
        Func<TResult> onEc2LaunchTemplate,
        Func<TResult> onSsmParameter,
        Func<TResult> onImagebuilderImageRecipe,
        Func<TResult> onImagebuilderContainerRecipe,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Ec2Instance => onEc2Instance(),
            _ when this == Ec2LaunchTemplate => onEc2LaunchTemplate(),
            _ when this == SsmParameter => onSsmParameter(),
            _ when this == ImagebuilderImageRecipe => onImagebuilderImageRecipe(),
            _ when this == ImagebuilderContainerRecipe => onImagebuilderContainerRecipe(),
            _ => otherwise(Value)
        };

    public void Match(Action onEc2Instance,
        Action onEc2LaunchTemplate,
        Action onSsmParameter,
        Action onImagebuilderImageRecipe,
        Action onImagebuilderContainerRecipe,
        Action<string> otherwise)
    {
        if (this == Ec2Instance) onEc2Instance();
        else if (this == Ec2LaunchTemplate) onEc2LaunchTemplate();
        else if (this == SsmParameter) onSsmParameter();
        else if (this == ImagebuilderImageRecipe) onImagebuilderImageRecipe();
        else if (this == ImagebuilderContainerRecipe) onImagebuilderContainerRecipe();
        else otherwise(Value);
    }
}
