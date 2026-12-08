using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Enum;

namespace AmazonEc2.Models.Enums;

/// <summary>
/// Indicates the tenancy of the Capacity Block extension offering. A Capacity Block can have one of the following tenancy settings: default - The Capacity Block is created on hardware that is shared with other Amazon Web Services accounts. dedicated - The Capacity Block is created on single-tenant hardware that is dedicated to a single Amazon Web Services account.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<TenancyAmazonElasticComputeCloudOperationsApi>))]
public sealed class TenancyAmazonElasticComputeCloudOperationsApi : OpenStringEnum<TenancyAmazonElasticComputeCloudOperationsApi>
{
    private TenancyAmazonElasticComputeCloudOperationsApi(string value) : base(value)
    {
    }

    public static readonly TenancyAmazonElasticComputeCloudOperationsApi Default = new("default");

    public static readonly TenancyAmazonElasticComputeCloudOperationsApi Dedicated = new("dedicated");

    public TResult Match<TResult>(Func<TResult> onDefault,
        Func<TResult> onDedicated,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Default => onDefault(),
            _ when this == Dedicated => onDedicated(),
            _ => otherwise(Value)
        };

    public void Match(Action onDefault, Action onDedicated, Action<string> otherwise)
    {
        if (this == Default) onDefault();
        else if (this == Dedicated) onDedicated();
        else otherwise(Value);
    }
}
