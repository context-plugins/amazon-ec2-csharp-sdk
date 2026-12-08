using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Enum;

namespace AmazonEc2.Models.Enums;

/// <summary>
/// Returns unblocked if the request succeeds; otherwise, it returns an error.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ImageBlockPublicAccessState>))]
public sealed class ImageBlockPublicAccessState : OpenStringEnum<ImageBlockPublicAccessState>
{
    private ImageBlockPublicAccessState(string value) : base(value)
    {
    }

    public static readonly ImageBlockPublicAccessState Unblocked = new("unblocked");

    public TResult Match<TResult>(Func<TResult> onUnblocked, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Unblocked => onUnblocked(),
            _ => otherwise(Value)
        };

    public void Match(Action onUnblocked, Action<string> otherwise)
    {
        if (this == Unblocked) onUnblocked();
        else otherwise(Value);
    }
}
