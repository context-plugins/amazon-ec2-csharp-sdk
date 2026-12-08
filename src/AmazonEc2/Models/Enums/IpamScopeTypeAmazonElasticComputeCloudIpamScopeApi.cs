using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Enum;

namespace AmazonEc2.Models.Enums;

/// <summary>
/// The type of the scope.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<IpamScopeTypeAmazonElasticComputeCloudIpamScopeApi>))]
public sealed class IpamScopeTypeAmazonElasticComputeCloudIpamScopeApi : OpenStringEnum<IpamScopeTypeAmazonElasticComputeCloudIpamScopeApi>
{
    private IpamScopeTypeAmazonElasticComputeCloudIpamScopeApi(string value) : base(value)
    {
    }

    public static readonly IpamScopeTypeAmazonElasticComputeCloudIpamScopeApi Public = new("public");

    public static readonly IpamScopeTypeAmazonElasticComputeCloudIpamScopeApi Private = new("private");

    public TResult Match<TResult>(Func<TResult> onPublic, Func<TResult> onPrivate, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Public => onPublic(),
            _ when this == Private => onPrivate(),
            _ => otherwise(Value)
        };

    public void Match(Action onPublic, Action onPrivate, Action<string> otherwise)
    {
        if (this == Public) onPublic();
        else if (this == Private) onPrivate();
        else otherwise(Value);
    }
}
