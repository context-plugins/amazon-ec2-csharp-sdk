using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Models;
using AmazonEc2.Models.Enums;

namespace AmazonEc2.Models;

public record CancellationTerms
{
    /// <summary>
    /// The type of cancellation charge. Possible values include commitment-wind-down.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CancellationType")]
    public CancellationType? CancellationType { get; init; }

    /// <summary>
    /// The state that the Capacity Reservation will transition to after cancellation.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ReservationState")]
    public string? ReservationState { get; init; }

    /// <summary>
    /// The number of instances under commitment after cancellation.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CommittedInstanceCount")]
    public int? CommittedInstanceCount { get; init; }

    /// <summary>
    /// The number of hours for which cancellation charges will apply.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ChargeCommitmentDurationHours")]
    public int? ChargeCommitmentDurationHours { get; init; }

    /// <summary>
    /// The date and time at which cancellation charges will stop.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ChargeEndDate")]
    public DateTimeOffset? ChargeEndDate { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
