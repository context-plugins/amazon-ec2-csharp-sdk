using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Enum;

namespace AmazonEc2.Models.Enums;

/// <summary>
/// The operation type. This parameter can be used only when the Attribute parameter is launchPermission.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<OperationTypeAmazonElasticComputeCloudImageAttributeApi>))]
public sealed class OperationTypeAmazonElasticComputeCloudImageAttributeApi : OpenStringEnum<OperationTypeAmazonElasticComputeCloudImageAttributeApi>
{
    private OperationTypeAmazonElasticComputeCloudImageAttributeApi(string value) : base(value)
    {
    }

    public static readonly OperationTypeAmazonElasticComputeCloudImageAttributeApi Add = new("add");

    public static readonly OperationTypeAmazonElasticComputeCloudImageAttributeApi Remove = new("remove");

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
