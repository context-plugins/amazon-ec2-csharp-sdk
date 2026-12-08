using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Enum;

namespace AmazonEc2.Models.Enums;

/// <summary>
/// Indicates whether the HTTP metadata endpoint on your instances is enabled or disabled. If the value is disabled, you cannot access your instance metadata.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<HttpEndpointAmazonElasticComputeCloudInstancesApi>))]
public sealed class HttpEndpointAmazonElasticComputeCloudInstancesApi : OpenStringEnum<HttpEndpointAmazonElasticComputeCloudInstancesApi>
{
    private HttpEndpointAmazonElasticComputeCloudInstancesApi(string value) : base(value)
    {
    }

    public static readonly HttpEndpointAmazonElasticComputeCloudInstancesApi Disabled = new("disabled");

    public static readonly HttpEndpointAmazonElasticComputeCloudInstancesApi Enabled = new("enabled");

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
