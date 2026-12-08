using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Enum;

namespace AmazonEc2.Models.Enums;

/// <summary>
/// Returns block-new-sharing if the request succeeds; otherwise, it returns an error.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ImageBlockPublicAccessStateEnableImageBlockPublicAccessResult>))]
public sealed class ImageBlockPublicAccessStateEnableImageBlockPublicAccessResult : OpenStringEnum<ImageBlockPublicAccessStateEnableImageBlockPublicAccessResult>
{
    private ImageBlockPublicAccessStateEnableImageBlockPublicAccessResult(string value) : base(value)
    {
    }

    public static readonly ImageBlockPublicAccessStateEnableImageBlockPublicAccessResult BlockNewSharing = new(
        "block-new-sharing");

    public TResult Match<TResult>(Func<TResult> onBlockNewSharing, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == BlockNewSharing => onBlockNewSharing(),
            _ => otherwise(Value)
        };

    public void Match(Action onBlockNewSharing, Action<string> otherwise)
    {
        if (this == BlockNewSharing) onBlockNewSharing();
        else otherwise(Value);
    }
}
