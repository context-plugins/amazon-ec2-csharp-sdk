using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Enum;

namespace AmazonEc2.Models.Enums;

/// <summary>
/// The group to be added or removed. The possible value is all.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<GroupAmazonElasticComputeCloudSnapshotAttributeApi>))]
public sealed class GroupAmazonElasticComputeCloudSnapshotAttributeApi : OpenStringEnum<GroupAmazonElasticComputeCloudSnapshotAttributeApi>
{
    private GroupAmazonElasticComputeCloudSnapshotAttributeApi(string value) : base(value)
    {
    }

    public static readonly GroupAmazonElasticComputeCloudSnapshotAttributeApi All = new("all");

    public TResult Match<TResult>(Func<TResult> onAll, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == All => onAll(),
            _ => otherwise(Value)
        };

    public void Match(Action onAll, Action<string> otherwise)
    {
        if (this == All) onAll();
        else otherwise(Value);
    }
}
