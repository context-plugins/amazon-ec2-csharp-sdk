using System.Text.Json.Serialization;
using AmazonEc2.Core.Models;
using AmazonEc2.Models.Enums;

namespace AmazonEc2.Models;

public record PriceScheduleSpecification
{
    /// <summary>
    /// The number of months remaining in the reservation. For example, 2 is the second to the last month before the capacity reservation expires.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Term")]
    public int? Term { get; init; }

    /// <summary>
    /// The fixed price for the term.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Price")]
    public double? Price { get; init; }

    /// <summary>
    /// The currency for transacting the Reserved Instance resale. At this time, the only supported currency is USD.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CurrencyCode")]
    public CurrencyCodeAmazonElasticComputeCloudReservedInstancesListingApi? CurrencyCode { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
