using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Extensions;
using AmazonEc2.Core.Models;

namespace AmazonEc2.Models;

public record DeleteQueuedReservedInstancesResult
{
    /// <summary>
    /// Information about the queued purchases that were successfully deleted.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SuccessfulQueuedPurchaseDeletions")]
    public IReadOnlyList<SuccessfulQueuedPurchaseDeletion>? SuccessfulQueuedPurchaseDeletions { get; init; }

    /// <summary>
    /// Information about the queued purchases that could not be deleted.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FailedQueuedPurchaseDeletions")]
    public IReadOnlyList<FailedQueuedPurchaseDeletion>? FailedQueuedPurchaseDeletions { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(DeleteQueuedReservedInstancesResult? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return SuccessfulQueuedPurchaseDeletions.ValueEquals(other.SuccessfulQueuedPurchaseDeletions)
            && FailedQueuedPurchaseDeletions.ValueEquals(other.FailedQueuedPurchaseDeletions)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(SuccessfulQueuedPurchaseDeletions);
        hash.AddValue(FailedQueuedPurchaseDeletions);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
