using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Enum;

namespace AmazonEc2.Models.Enums;

/// <summary>
/// Indicates whether the IMDS endpoint for an instance is enabled or disabled. When disabled, the instance metadata can't be accessed.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<HttpEndpointAmazonElasticComputeCloudOperationsApi>))]
public sealed class HttpEndpointAmazonElasticComputeCloudOperationsApi : OpenStringEnum<HttpEndpointAmazonElasticComputeCloudOperationsApi>
{
    private HttpEndpointAmazonElasticComputeCloudOperationsApi(string value) : base(value)
    {
    }

    public static readonly HttpEndpointAmazonElasticComputeCloudOperationsApi Disabled = new("disabled");

    public static readonly HttpEndpointAmazonElasticComputeCloudOperationsApi Enabled = new("enabled");

    public TResult Match<TResult>(Func<TResult> onDisabled, Func<TResult> onEnabled, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Disabled => onDisabled(),
            _ when this == Enabled => onEnabled(),
            _ => otherwise(Value)
        };

    public void Match(Action onDisabled, Action onEnabled, Action<string> otherwise)
    {
        if (this == Disabled) onDisabled();
        else if (this == Enabled) onEnabled();
        else otherwise(Value);
    }
}
