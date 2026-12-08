using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Extensions;
using AmazonEc2.Core.Models;
using AmazonEc2.Models.Enums;

namespace AmazonEc2.Models;

public record IpamRoutingPolicyRegistration
{
    /// <summary>
    /// The IP address prefix in CIDR notation authorized by the ROA.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Cidr")]
    public string? Cidr { get; init; }

    /// <summary>
    /// The Autonomous System Numbers (ASNs) authorized to originate the prefix.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Asns")]
    public IReadOnlyList<string>? Asns { get; init; }

    /// <summary>
    /// Specifies whether to permit more specific route announcements than the CIDR prefix. When enabled, ASNs can announce sub-prefixes of the authorized CIDR up to the specified maximum length. Default: false.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PermitMoreSpecificAnnouncements")]
    public bool? PermitMoreSpecificAnnouncements { get; init; }

    /// <summary>
    /// The maximum prefix length that the ASNs are authorized to announce.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("MaxLength")]
    public int? MaxLength { get; init; }

    /// <summary>
    /// The description of the routing policy registration.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Description")]
    public string? Description { get; init; }

    /// <summary>
    /// The ID of the most recent delta that modified this registration.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LatestDeltaId")]
    public string? LatestDeltaId { get; init; }

    /// <summary>
    /// The state of the routing policy registration. Valid values: pending-activate | activate-failed | create-in-progress | create-complete | update-in-progress | update-complete | delete-in-progress | delete-complete.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("State")]
    public StateIpamRoutingPolicyRegistration? State { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(IpamRoutingPolicyRegistration? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Cidr.ValueEquals(other.Cidr)
            && Asns.ValueEquals(other.Asns)
            && PermitMoreSpecificAnnouncements.ValueEquals(other.PermitMoreSpecificAnnouncements)
            && MaxLength.ValueEquals(other.MaxLength)
            && Description.ValueEquals(other.Description)
            && LatestDeltaId.ValueEquals(other.LatestDeltaId)
            && State.ValueEquals(other.State)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Cidr);
        hash.AddValue(Asns);
        hash.AddValue(PermitMoreSpecificAnnouncements);
        hash.AddValue(MaxLength);
        hash.AddValue(Description);
        hash.AddValue(LatestDeltaId);
        hash.AddValue(State);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
