using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Extensions;
using AmazonEc2.Core.Models;
using AmazonEc2.Models.Enums;

namespace AmazonEc2.Models;

public record ConversionTaskAmazonElasticComputeCloudOperationsApi
{
    /// <summary>
    /// The ID of the conversion task.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ConversionTaskId")]
    public string? ConversionTaskId { get; init; }

    /// <summary>
    /// The time when the task expires. If the upload isn't complete before the expiration time, we automatically cancel the task.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ExpirationTime")]
    public string? ExpirationTime { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ImportInstance")]
    public ImportInstanceTaskDetails? ImportInstance { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ImportVolume")]
    public ImportVolumeTaskDetails? ImportVolume { get; init; }

    /// <summary>
    /// The state of the conversion task.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("State")]
    public StateConversionTask? State { get; init; }

    /// <summary>
    /// The status message related to the conversion task.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("StatusMessage")]
    public string? StatusMessage { get; init; }

    /// <summary>
    /// Any tags assigned to the task.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Tags")]
    public IReadOnlyList<Tag>? Tags { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ConversionTaskAmazonElasticComputeCloudOperationsApi? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return ConversionTaskId.ValueEquals(other.ConversionTaskId)
            && ExpirationTime.ValueEquals(other.ExpirationTime)
            && ImportInstance.ValueEquals(other.ImportInstance)
            && ImportVolume.ValueEquals(other.ImportVolume)
            && State.ValueEquals(other.State)
            && StatusMessage.ValueEquals(other.StatusMessage)
            && Tags.ValueEquals(other.Tags)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(ConversionTaskId);
        hash.AddValue(ExpirationTime);
        hash.AddValue(ImportInstance);
        hash.AddValue(ImportVolume);
        hash.AddValue(State);
        hash.AddValue(StatusMessage);
        hash.AddValue(Tags);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
