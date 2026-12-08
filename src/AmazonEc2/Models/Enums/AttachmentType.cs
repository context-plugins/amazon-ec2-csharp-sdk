using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Enum;

namespace AmazonEc2.Models.Enums;

/// <summary>
/// The type of attachment used to provide connectivity between the Amazon Web Services Verified Access endpoint and the application.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<AttachmentType>))]
public sealed class AttachmentType : OpenStringEnum<AttachmentType>
{
    private AttachmentType(string value) : base(value)
    {
    }

    public static readonly AttachmentType Vpc = new("vpc");

    public TResult Match<TResult>(Func<TResult> onVpc, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Vpc => onVpc(),
            _ => otherwise(Value)
        };

    public void Match(Action onVpc, Action<string> otherwise)
    {
        if (this == Vpc) onVpc();
        else otherwise(Value);
    }
}
