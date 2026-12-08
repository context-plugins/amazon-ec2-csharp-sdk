using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Extensions;
using AmazonEc2.Core.Models;

namespace AmazonEc2.Models;

public record ActionModifyTransitGatewayVpcAttachmentRequest
{
    [JsonPropertyName("Action")]
    public string Action { get; } = "ModifyTransitGatewayVpcAttachment";

    [JsonPropertyName("Version")]
    public string Version { get; } = "2016-11-15";

    /// <summary>
    /// The ID of the attachment.
    /// </summary>
    [JsonPropertyName("TransitGatewayAttachmentId")]
    public required string TransitGatewayAttachmentId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The IDs of one or more subnets to add. You can specify at most one subnet per Availability Zone.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AddSubnetIds")]
    public IReadOnlyList<string>? AddSubnetIds { get; init; }

    /// <summary>
    /// The IDs of one or more subnets to remove.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RemoveSubnetIds")]
    public IReadOnlyList<string>? RemoveSubnetIds { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Options")]
    public ModifyTransitGatewayVpcAttachmentRequestOptions? Options { get; init; }

    /// <summary>
    /// Checks whether you have the required permissions for the action, without actually making the request, and provides an error response. If you have the required permissions, the error response is DryRunOperation. Otherwise, it is UnauthorizedOperation.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DryRun")]
    public bool? DryRun { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ActionModifyTransitGatewayVpcAttachmentRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Action.ValueEquals(other.Action)
            && Version.ValueEquals(other.Version)
            && TransitGatewayAttachmentId.ValueEquals(other.TransitGatewayAttachmentId)
            && AddSubnetIds.ValueEquals(other.AddSubnetIds)
            && RemoveSubnetIds.ValueEquals(other.RemoveSubnetIds)
            && Options.ValueEquals(other.Options)
            && DryRun.ValueEquals(other.DryRun)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Action);
        hash.AddValue(Version);
        hash.AddValue(TransitGatewayAttachmentId);
        hash.AddValue(AddSubnetIds);
        hash.AddValue(RemoveSubnetIds);
        hash.AddValue(Options);
        hash.AddValue(DryRun);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
