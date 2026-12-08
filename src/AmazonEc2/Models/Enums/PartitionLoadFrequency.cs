using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Enum;

namespace AmazonEc2.Models.Enums;

/// <summary>
/// The schedule for adding new partitions to the table.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<PartitionLoadFrequency>))]
public sealed class PartitionLoadFrequency : OpenStringEnum<PartitionLoadFrequency>
{
    private PartitionLoadFrequency(string value) : base(value)
    {
    }

    public static readonly PartitionLoadFrequency None = new("none");

    public static readonly PartitionLoadFrequency Daily = new("daily");

    public static readonly PartitionLoadFrequency Weekly = new("weekly");

    public static readonly PartitionLoadFrequency Monthly = new("monthly");

    public TResult Match<TResult>(Func<TResult> onNone,
        Func<TResult> onDaily,
        Func<TResult> onWeekly,
        Func<TResult> onMonthly,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == None => onNone(),
            _ when this == Daily => onDaily(),
            _ when this == Weekly => onWeekly(),
            _ when this == Monthly => onMonthly(),
            _ => otherwise(Value)
        };

    public void Match(Action onNone, Action onDaily, Action onWeekly, Action onMonthly, Action<string> otherwise)
    {
        if (this == None) onNone();
        else if (this == Daily) onDaily();
        else if (this == Weekly) onWeekly();
        else if (this == Monthly) onMonthly();
        else otherwise(Value);
    }
}
