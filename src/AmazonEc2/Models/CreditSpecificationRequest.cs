using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Models;

namespace AmazonEc2.Models;

public record CreditSpecificationRequest
{
    /// <summary>
    /// The credit option for CPU usage of a T instance. Valid values: standard | unlimited
    /// </summary>
    [JsonPropertyName("CpuCredits")]
    public required string CpuCredits
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
