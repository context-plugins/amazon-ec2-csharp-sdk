using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Models;

namespace AmazonEc2.Models;

public record ScheduledInstanceAvailability
{
    /// <summary>
    /// The Availability Zone.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AvailabilityZone")]
    public string? AvailabilityZone { get; init; }

    /// <summary>
    /// The number of available instances.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AvailableInstanceCount")]
    public int? AvailableInstanceCount { get; init; }

    /// <summary>
    /// The time period for the first schedule to start.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FirstSlotStartTime")]
    public DateTimeOffset? FirstSlotStartTime { get; init; }

    /// <summary>
    /// The hourly price for a single instance.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("HourlyPrice")]
    public string? HourlyPrice { get; init; }

    /// <summary>
    /// The instance type. You can specify one of the C3, C4, M4, or R3 instance types.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("InstanceType")]
    public string? InstanceType { get; init; }

    /// <summary>
    /// The maximum term. The only possible value is 365 days.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("MaxTermDurationInDays")]
    public int? MaxTermDurationInDays { get; init; }

    /// <summary>
    /// The minimum term. The only possible value is 365 days.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("MinTermDurationInDays")]
    public int? MinTermDurationInDays { get; init; }

    /// <summary>
    /// The network platform.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("NetworkPlatform")]
    public string? NetworkPlatform { get; init; }

    /// <summary>
    /// The platform (Linux/UNIX or Windows).
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Platform")]
    public string? Platform { get; init; }

    /// <summary>
    /// The purchase token. This token expires in two hours.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PurchaseToken")]
    public string? PurchaseToken { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Recurrence")]
    public ScheduledInstanceRecurrence? Recurrence { get; init; }

    /// <summary>
    /// The number of hours in the schedule.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SlotDurationInHours")]
    public int? SlotDurationInHours { get; init; }

    /// <summary>
    /// The total number of hours for a single instance for the entire term.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TotalScheduledInstanceHours")]
    public int? TotalScheduledInstanceHours { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
