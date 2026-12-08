using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Extensions;
using AmazonEc2.Core.Models;

namespace AmazonEc2.Models;

public record ActionModifyTransitGatewayMeteringPolicyRequest
{
    [JsonPropertyName("Action")]
    public string Action { get; } = "ModifyTransitGatewayMeteringPolicy";

    [JsonPropertyName("Version")]
    public string Version { get; } = "2016-11-15";

    /// <summary>
    /// The ID of the transit gateway metering policy to modify.
    /// </summary>
    [JsonPropertyName("TransitGatewayMeteringPolicyId")]
    public required string TransitGatewayMeteringPolicyId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The IDs of middlebox attachments to add to the metering policy.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AddMiddleboxAttachmentIds")]
    public IReadOnlyList<string>? AddMiddleboxAttachmentIds { get; init; }

    /// <summary>
    /// The IDs of middlebox attachments to remove from the metering policy.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RemoveMiddleboxAttachmentIds")]
    public IReadOnlyList<string>? RemoveMiddleboxAttachmentIds { get; init; }

    /// <summary>
    /// Checks whether you have the required permissions for the action, without actually making the request, and provides an error response. If you have the required permissions, the error response is DryRunOperation. Otherwise, it is UnauthorizedOperation.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DryRun")]
    public bool? DryRun { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ActionModifyTransitGatewayMeteringPolicyRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Action.ValueEquals(other.Action)
            && Version.ValueEquals(other.Version)
            && TransitGatewayMeteringPolicyId.ValueEquals(other.TransitGatewayMeteringPolicyId)
            && AddMiddleboxAttachmentIds.ValueEquals(other.AddMiddleboxAttachmentIds)
            && RemoveMiddleboxAttachmentIds.ValueEquals(other.RemoveMiddleboxAttachmentIds)
            && DryRun.ValueEquals(other.DryRun)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Action);
        hash.AddValue(Version);
        hash.AddValue(TransitGatewayMeteringPolicyId);
        hash.AddValue(AddMiddleboxAttachmentIds);
        hash.AddValue(RemoveMiddleboxAttachmentIds);
        hash.AddValue(DryRun);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
