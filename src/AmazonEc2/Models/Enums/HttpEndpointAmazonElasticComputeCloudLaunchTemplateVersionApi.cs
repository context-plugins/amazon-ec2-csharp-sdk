using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Enum;

namespace AmazonEc2.Models.Enums;

/// <summary>
/// Enables or disables the HTTP metadata endpoint on your instances. If the parameter is not specified, the default state is enabled. If you specify a value of disabled, you will not be able to access your instance metadata.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<HttpEndpointAmazonElasticComputeCloudLaunchTemplateVersionApi>))]
public sealed class HttpEndpointAmazonElasticComputeCloudLaunchTemplateVersionApi : OpenStringEnum<HttpEndpointAmazonElasticComputeCloudLaunchTemplateVersionApi>
{
    private HttpEndpointAmazonElasticComputeCloudLaunchTemplateVersionApi(string value) : base(value)
    {
    }

    public static readonly HttpEndpointAmazonElasticComputeCloudLaunchTemplateVersionApi Disabled = new("disabled");

    public static readonly HttpEndpointAmazonElasticComputeCloudLaunchTemplateVersionApi Enabled = new("enabled");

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
