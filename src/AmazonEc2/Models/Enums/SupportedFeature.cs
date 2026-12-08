using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Enum;

namespace AmazonEc2.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<SupportedFeature>))]
public sealed class SupportedFeature : OpenStringEnum<SupportedFeature>
{
    private SupportedFeature(string value) : base(value)
    {
    }

    public static readonly SupportedFeature AmdSevSnp = new("amd-sev-snp");

    public static readonly SupportedFeature NestedVirtualization = new("nested-virtualization");

    public TResult Match<TResult>(Func<TResult> onAmdSevSnp,
        Func<TResult> onNestedVirtualization,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == AmdSevSnp => onAmdSevSnp(),
            _ when this == NestedVirtualization => onNestedVirtualization(),
            _ => otherwise(Value)
        };

    public void Match(Action onAmdSevSnp, Action onNestedVirtualization, Action<string> otherwise)
    {
        if (this == AmdSevSnp) onAmdSevSnp();
        else if (this == NestedVirtualization) onNestedVirtualization();
        else otherwise(Value);
    }
}
