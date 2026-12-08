using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Enum;

namespace AmazonEc2.Models.Enums;

/// <summary>
/// The type of operation to perform to the attribute.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<OperationTypeAmazonElasticComputeCloudSnapshotAttributeApi>))]
public sealed class OperationTypeAmazonElasticComputeCloudSnapshotAttributeApi : OpenStringEnum<OperationTypeAmazonElasticComputeCloudSnapshotAttributeApi>
{
    private OperationTypeAmazonElasticComputeCloudSnapshotAttributeApi(string value) : base(value)
    {
    }

    public static readonly OperationTypeAmazonElasticComputeCloudSnapshotAttributeApi Add = new("add");

    public static readonly OperationTypeAmazonElasticComputeCloudSnapshotAttributeApi Remove = new("remove");

    public TResult Match<TResult>(Func<TResult> onAdd, Func<TResult> onRemove, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Add => onAdd(),
            _ when this == Remove => onRemove(),
            _ => otherwise(Value)
        };

    public void Match(Action onAdd, Action onRemove, Action<string> otherwise)
    {
        if (this == Add) onAdd();
        else if (this == Remove) onRemove();
        else otherwise(Value);
    }
}
