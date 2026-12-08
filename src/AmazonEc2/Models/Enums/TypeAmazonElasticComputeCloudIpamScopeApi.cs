using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Enum;

namespace AmazonEc2.Models.Enums;

/// <summary>
/// The type of external authority.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<TypeAmazonElasticComputeCloudIpamScopeApi>))]
public sealed class TypeAmazonElasticComputeCloudIpamScopeApi : OpenStringEnum<TypeAmazonElasticComputeCloudIpamScopeApi>
{
    private TypeAmazonElasticComputeCloudIpamScopeApi(string value) : base(value)
    {
    }

    public static readonly TypeAmazonElasticComputeCloudIpamScopeApi Infoblox = new("infoblox");

    public TResult Match<TResult>(Func<TResult> onInfoblox, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Infoblox => onInfoblox(),
            _ => otherwise(Value)
        };

    public void Match(Action onInfoblox, Action<string> otherwise)
    {
        if (this == Infoblox) onInfoblox();
        else otherwise(Value);
    }
}
