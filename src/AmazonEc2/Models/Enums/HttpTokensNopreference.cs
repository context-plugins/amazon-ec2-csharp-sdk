using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Enum;

namespace AmazonEc2.Models.Enums;

/// <summary>
/// Indicates whether IMDSv2 is required. optional – IMDSv2 is optional, which means that you can use either IMDSv2 or IMDSv1. required – IMDSv2 is required, which means that IMDSv1 is disabled, and you must use IMDSv2.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<HttpTokensNopreference>))]
public sealed class HttpTokensNopreference : OpenStringEnum<HttpTokensNopreference>
{
    private HttpTokensNopreference(string value) : base(value)
    {
    }

    public static readonly HttpTokensNopreference Optional = new("optional");

    public static readonly HttpTokensNopreference Required = new("required");

    public static readonly HttpTokensNopreference NoPreference = new("no-preference");

    public TResult Match<TResult>(Func<TResult> onOptional,
        Func<TResult> onRequired,
        Func<TResult> onNoPreference,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Optional => onOptional(),
            _ when this == Required => onRequired(),
            _ when this == NoPreference => onNoPreference(),
            _ => otherwise(Value)
        };

    public void Match(Action onOptional, Action onRequired, Action onNoPreference, Action<string> otherwise)
    {
        if (this == Optional) onOptional();
        else if (this == Required) onRequired();
        else if (this == NoPreference) onNoPreference();
        else otherwise(Value);
    }
}
