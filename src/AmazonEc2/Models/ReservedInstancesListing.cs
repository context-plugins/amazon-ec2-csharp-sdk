using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Extensions;
using AmazonEc2.Core.Models;
using AmazonEc2.Models.Enums;

namespace AmazonEc2.Models;

public record ReservedInstancesListing
{
    /// <summary>
    /// A unique, case-sensitive key supplied by the client to ensure that the request is idempotent. For more information, see Ensuring Idempotency.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ClientToken")]
    public string? ClientToken { get; init; }

    /// <summary>
    /// The time the listing was created.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CreateDate")]
    public DateTimeOffset? CreateDate { get; init; }

    /// <summary>
    /// The number of instances in this state.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("InstanceCounts")]
    public IReadOnlyList<InstanceCount>? InstanceCounts { get; init; }

    /// <summary>
    /// The price of the Reserved Instance listing.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PriceSchedules")]
    public IReadOnlyList<PriceSchedule>? PriceSchedules { get; init; }

    /// <summary>
    /// The ID of the Reserved Instance.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ReservedInstancesId")]
    public string? ReservedInstancesId { get; init; }

    /// <summary>
    /// The ID of the Reserved Instance listing.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ReservedInstancesListingId")]
    public string? ReservedInstancesListingId { get; init; }

    /// <summary>
    /// The status of the Reserved Instance listing.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Status")]
    public StatusAmazonElasticComputeCloudReservedInstancesListingApi? Status { get; init; }

    /// <summary>
    /// The reason for the current status of the Reserved Instance listing. The response can be blank.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("StatusMessage")]
    public string? StatusMessage { get; init; }

    /// <summary>
    /// Any tags assigned to the resource.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Tags")]
    public IReadOnlyList<Tag>? Tags { get; init; }

    /// <summary>
    /// The last modified timestamp of the listing.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("UpdateDate")]
    public DateTimeOffset? UpdateDate { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ReservedInstancesListing? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return ClientToken.ValueEquals(other.ClientToken)
            && CreateDate.ValueEquals(other.CreateDate)
            && InstanceCounts.ValueEquals(other.InstanceCounts)
            && PriceSchedules.ValueEquals(other.PriceSchedules)
            && ReservedInstancesId.ValueEquals(other.ReservedInstancesId)
            && ReservedInstancesListingId.ValueEquals(other.ReservedInstancesListingId)
            && Status.ValueEquals(other.Status)
            && StatusMessage.ValueEquals(other.StatusMessage)
            && Tags.ValueEquals(other.Tags)
            && UpdateDate.ValueEquals(other.UpdateDate)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(ClientToken);
        hash.AddValue(CreateDate);
        hash.AddValue(InstanceCounts);
        hash.AddValue(PriceSchedules);
        hash.AddValue(ReservedInstancesId);
        hash.AddValue(ReservedInstancesListingId);
        hash.AddValue(Status);
        hash.AddValue(StatusMessage);
        hash.AddValue(Tags);
        hash.AddValue(UpdateDate);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
