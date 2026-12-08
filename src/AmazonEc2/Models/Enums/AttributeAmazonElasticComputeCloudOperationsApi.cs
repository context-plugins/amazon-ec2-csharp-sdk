using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Enum;

namespace AmazonEc2.Models.Enums;

/// <summary>
/// The attribute of the IP address.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<AttributeAmazonElasticComputeCloudOperationsApi>))]
public sealed class AttributeAmazonElasticComputeCloudOperationsApi : OpenStringEnum<AttributeAmazonElasticComputeCloudOperationsApi>
{
    private AttributeAmazonElasticComputeCloudOperationsApi(string value) : base(value)
    {
    }

    public static readonly AttributeAmazonElasticComputeCloudOperationsApi DomainName = new("domain-name");

    public TResult Match<TResult>(Func<TResult> onDomainName, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == DomainName => onDomainName(),
            _ => otherwise(Value)
        };

    public void Match(Action onDomainName, Action<string> otherwise)
    {
        if (this == DomainName) onDomainName();
        else otherwise(Value);
    }
}
