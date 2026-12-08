using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Extensions;
using AmazonEc2.Core.Models;

namespace AmazonEc2.Models;

public record ReservedInstancesModification
{
    /// <summary>
    /// A unique, case-sensitive key supplied by the client to ensure that the request is idempotent. For more information, see Ensuring Idempotency.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ClientToken")]
    public string? ClientToken { get; init; }

    /// <summary>
    /// The time when the modification request was created.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CreateDate")]
    public DateTimeOffset? CreateDate { get; init; }

    /// <summary>
    /// The time for the modification to become effective.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EffectiveDate")]
    public DateTimeOffset? EffectiveDate { get; init; }

    /// <summary>
    /// Contains target configurations along with their corresponding new Reserved Instance IDs.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ModificationResults")]
    public IReadOnlyList<ReservedInstancesModificationResult>? ModificationResults { get; init; }

    /// <summary>
    /// The IDs of one or more Reserved Instances.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ReservedInstancesIds")]
    public IReadOnlyList<ReservedInstancesId>? ReservedInstancesIds { get; init; }

    /// <summary>
    /// A unique ID for the Reserved Instance modification.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ReservedInstancesModificationId")]
    public string? ReservedInstancesModificationId { get; init; }

    /// <summary>
    /// The status of the Reserved Instances modification request.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Status")]
    public string? Status { get; init; }

    /// <summary>
    /// The reason for the status.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("StatusMessage")]
    public string? StatusMessage { get; init; }

    /// <summary>
    /// The time when the modification request was last updated.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("UpdateDate")]
    public DateTimeOffset? UpdateDate { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ReservedInstancesModification? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return ClientToken.ValueEquals(other.ClientToken)
            && CreateDate.ValueEquals(other.CreateDate)
            && EffectiveDate.ValueEquals(other.EffectiveDate)
            && ModificationResults.ValueEquals(other.ModificationResults)
            && ReservedInstancesIds.ValueEquals(other.ReservedInstancesIds)
            && ReservedInstancesModificationId.ValueEquals(other.ReservedInstancesModificationId)
            && Status.ValueEquals(other.Status)
            && StatusMessage.ValueEquals(other.StatusMessage)
            && UpdateDate.ValueEquals(other.UpdateDate)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(ClientToken);
        hash.AddValue(CreateDate);
        hash.AddValue(EffectiveDate);
        hash.AddValue(ModificationResults);
        hash.AddValue(ReservedInstancesIds);
        hash.AddValue(ReservedInstancesModificationId);
        hash.AddValue(Status);
        hash.AddValue(StatusMessage);
        hash.AddValue(UpdateDate);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
