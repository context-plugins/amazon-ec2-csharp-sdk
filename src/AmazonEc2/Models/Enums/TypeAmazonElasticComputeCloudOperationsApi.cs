using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Enum;

namespace AmazonEc2.Models.Enums;

/// <summary>
/// The type of disk.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<TypeAmazonElasticComputeCloudOperationsApi>))]
public sealed class TypeAmazonElasticComputeCloudOperationsApi : OpenStringEnum<TypeAmazonElasticComputeCloudOperationsApi>
{
    private TypeAmazonElasticComputeCloudOperationsApi(string value) : base(value)
    {
    }

    public static readonly TypeAmazonElasticComputeCloudOperationsApi Hdd = new("hdd");

    public static readonly TypeAmazonElasticComputeCloudOperationsApi Ssd = new("ssd");

    public TResult Match<TResult>(Func<TResult> onHdd, Func<TResult> onSsd, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Hdd => onHdd(),
            _ when this == Ssd => onSsd(),
            _ => otherwise(Value)
        };

    public void Match(Action onHdd, Action onSsd, Action<string> otherwise)
    {
        if (this == Hdd) onHdd();
        else if (this == Ssd) onSsd();
        else otherwise(Value);
    }
}
