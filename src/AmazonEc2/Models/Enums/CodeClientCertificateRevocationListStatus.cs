using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Enum;

namespace AmazonEc2.Models.Enums;

/// <summary>
/// The state of the client certificate revocation list.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<CodeClientCertificateRevocationListStatus>))]
public sealed class CodeClientCertificateRevocationListStatus : OpenStringEnum<CodeClientCertificateRevocationListStatus>
{
    private CodeClientCertificateRevocationListStatus(string value) : base(value)
    {
    }

    public static readonly CodeClientCertificateRevocationListStatus Pending = new("pending");

    public static readonly CodeClientCertificateRevocationListStatus Active = new("active");

    public TResult Match<TResult>(Func<TResult> onPending, Func<TResult> onActive, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Pending => onPending(),
            _ when this == Active => onActive(),
            _ => otherwise(Value)
        };

    public void Match(Action onPending, Action onActive, Action<string> otherwise)
    {
        if (this == Pending) onPending();
        else if (this == Active) onActive();
        else otherwise(Value);
    }
}
