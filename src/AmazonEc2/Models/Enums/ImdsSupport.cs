using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Enum;

namespace AmazonEc2.Models.Enums;

/// <summary>
/// If v2.0, it indicates that IMDSv2 is specified in the AMI. Instances launched from this AMI will have HttpTokens automatically set to required so that, by default, the instance requires that IMDSv2 is used when requesting instance metadata. In addition, HttpPutResponseHopLimit is set to 2. For more information, see Configure the AMI in the Amazon EC2 User Guide.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ImdsSupport>))]
public sealed class ImdsSupport : OpenStringEnum<ImdsSupport>
{
    private ImdsSupport(string value) : base(value)
    {
    }

    public static readonly ImdsSupport V20 = new("v2.0");

    public TResult Match<TResult>(Func<TResult> onV20, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == V20 => onV20(),
            _ => otherwise(Value)
        };

    public void Match(Action onV20, Action<string> otherwise)
    {
        if (this == V20) onV20();
        else otherwise(Value);
    }
}
