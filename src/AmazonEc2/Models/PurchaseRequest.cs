using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Models;

namespace AmazonEc2.Models;

public record PurchaseRequest
{
    /// <summary>
    /// The number of instances.
    /// </summary>
    [JsonPropertyName("InstanceCount")]
    public required int InstanceCount { get; init; }

    /// <summary>
    /// The purchase token.
    /// </summary>
    [JsonPropertyName("PurchaseToken")]
    public required string PurchaseToken
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
