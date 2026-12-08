using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Enum;

namespace AmazonEc2.Models.Enums;

/// <summary>
/// The architecture of the AMI. Default: For Amazon EBS-backed AMIs, i386. For instance store-backed AMIs, the architecture specified in the manifest file.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ArchitectureVariantDryvnq>))]
public sealed class ArchitectureVariantDryvnq : OpenStringEnum<ArchitectureVariantDryvnq>
{
    private ArchitectureVariantDryvnq(string value) : base(value)
    {
    }

    public static readonly ArchitectureVariantDryvnq I386 = new("i386");

    public static readonly ArchitectureVariantDryvnq X8664 = new("x86_64");

    public static readonly ArchitectureVariantDryvnq Arm64 = new("arm64");

    public static readonly ArchitectureVariantDryvnq X8664Mac = new("x86_64_mac");

    public static readonly ArchitectureVariantDryvnq Arm64Mac = new("arm64_mac");

    public TResult Match<TResult>(Func<TResult> onI386,
        Func<TResult> onX8664,
        Func<TResult> onArm64,
        Func<TResult> onX8664Mac,
        Func<TResult> onArm64Mac,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == I386 => onI386(),
            _ when this == X8664 => onX8664(),
            _ when this == Arm64 => onArm64(),
            _ when this == X8664Mac => onX8664Mac(),
            _ when this == Arm64Mac => onArm64Mac(),
            _ => otherwise(Value)
        };

    public void Match(Action onI386,
        Action onX8664,
        Action onArm64,
        Action onX8664Mac,
        Action onArm64Mac,
        Action<string> otherwise)
    {
        if (this == I386) onI386();
        else if (this == X8664) onX8664();
        else if (this == Arm64) onArm64();
        else if (this == X8664Mac) onX8664Mac();
        else if (this == Arm64Mac) onArm64Mac();
        else otherwise(Value);
    }
}
