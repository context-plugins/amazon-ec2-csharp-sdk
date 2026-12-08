using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Extensions;
using AmazonEc2.Core.Models;

namespace AmazonEc2.Models;

public record ActionCreateTransitGatewayPeeringAttachmentRequest
{
    [JsonPropertyName("Action")]
    public string Action { get; } = "CreateTransitGatewayPeeringAttachment";

    [JsonPropertyName("Version")]
    public string Version { get; } = "2016-11-15";

    /// <summary>
    /// The ID of the transit gateway.
    /// </summary>
    [JsonPropertyName("TransitGatewayId")]
    public required string TransitGatewayId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The ID of the peer transit gateway with which to create the peering attachment.
    /// </summary>
    [JsonPropertyName("PeerTransitGatewayId")]
    public required string PeerTransitGatewayId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The ID of the Amazon Web Services account that owns the peer transit gateway.
    /// </summary>
    [JsonPropertyName("PeerAccountId")]
    public required string PeerAccountId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The Region where the peer transit gateway is located.
    /// </summary>
    [JsonPropertyName("PeerRegion")]
    public required string PeerRegion
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Options")]
    public CreateTransitGatewayPeeringAttachmentRequestOptions? Options { get; init; }

    /// <summary>
    /// The tags to apply to the transit gateway peering attachment.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TagSpecifications")]
    public IReadOnlyList<TagSpecification>? TagSpecifications { get; init; }

    /// <summary>
    /// Checks whether you have the required permissions for the action, without actually making the request, and provides an error response. If you have the required permissions, the error response is DryRunOperation. Otherwise, it is UnauthorizedOperation.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DryRun")]
    public bool? DryRun { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ActionCreateTransitGatewayPeeringAttachmentRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Action.ValueEquals(other.Action)
            && Version.ValueEquals(other.Version)
            && TransitGatewayId.ValueEquals(other.TransitGatewayId)
            && PeerTransitGatewayId.ValueEquals(other.PeerTransitGatewayId)
            && PeerAccountId.ValueEquals(other.PeerAccountId)
            && PeerRegion.ValueEquals(other.PeerRegion)
            && Options.ValueEquals(other.Options)
            && TagSpecifications.ValueEquals(other.TagSpecifications)
            && DryRun.ValueEquals(other.DryRun)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Action);
        hash.AddValue(Version);
        hash.AddValue(TransitGatewayId);
        hash.AddValue(PeerTransitGatewayId);
        hash.AddValue(PeerAccountId);
        hash.AddValue(PeerRegion);
        hash.AddValue(Options);
        hash.AddValue(TagSpecifications);
        hash.AddValue(DryRun);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
