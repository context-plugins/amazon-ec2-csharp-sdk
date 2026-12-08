using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Enum;

namespace AmazonEc2.Models.Enums;

/// <summary>
/// The exclusion configuration for internet gateway resource.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<InternetGatewayAmazonElasticComputeCloudOperationsApi>))]
public sealed class InternetGatewayAmazonElasticComputeCloudOperationsApi : OpenStringEnum<InternetGatewayAmazonElasticComputeCloudOperationsApi>
{
    private InternetGatewayAmazonElasticComputeCloudOperationsApi(string value) : base(value)
    {
    }

    public static readonly InternetGatewayAmazonElasticComputeCloudOperationsApi Enabling = new("enabling");

    public static readonly InternetGatewayAmazonElasticComputeCloudOperationsApi Enabled = new("enabled");

    public static readonly InternetGatewayAmazonElasticComputeCloudOperationsApi Disabling = new("disabling");

    public static readonly InternetGatewayAmazonElasticComputeCloudOperationsApi Disabled = new("disabled");

    public TResult Match<TResult>(Func<TResult> onEnabling,
        Func<TResult> onEnabled,
        Func<TResult> onDisabling,
        Func<TResult> onDisabled,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Enabling => onEnabling(),
            _ when this == Enabled => onEnabled(),
            _ when this == Disabling => onDisabling(),
            _ when this == Disabled => onDisabled(),
            _ => otherwise(Value)
        };

    public void Match(Action onEnabling,
        Action onEnabled,
        Action onDisabling,
        Action onDisabled,
        Action<string> otherwise)
    {
        if (this == Enabling) onEnabling();
        else if (this == Enabled) onEnabled();
        else if (this == Disabling) onDisabling();
        else if (this == Disabled) onDisabled();
        else otherwise(Value);
    }
}
