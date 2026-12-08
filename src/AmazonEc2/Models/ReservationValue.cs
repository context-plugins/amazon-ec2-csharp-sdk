using System.Text.Json.Serialization;
using AmazonEc2.Core.Models;

namespace AmazonEc2.Models;

public record ReservationValue
{
    /// <summary>
    /// The hourly rate of the reservation.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("HourlyPrice")]
    public string? HourlyPrice { get; init; }

    /// <summary>
    /// The balance of the total value (the sum of remainingUpfrontValue + hourlyPrice * number of hours remaining).
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RemainingTotalValue")]
    public string? RemainingTotalValue { get; init; }

    /// <summary>
    /// The remaining upfront cost of the reservation.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RemainingUpfrontValue")]
    public string? RemainingUpfrontValue { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
