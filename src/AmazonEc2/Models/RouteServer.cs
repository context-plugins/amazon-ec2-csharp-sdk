using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Extensions;
using AmazonEc2.Core.Models;
using AmazonEc2.Models.Enums;

namespace AmazonEc2.Models;

public record RouteServer
{
    /// <summary>
    /// The unique identifier of the route server.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RouteServerId")]
    public string? RouteServerId { get; init; }

    /// <summary>
    /// The Border Gateway Protocol (BGP) Autonomous System Number (ASN) for the appliance. Valid values are from 1 to 4294967295. We recommend using a private ASN in the 64512–65534 (16-bit ASN) or 4200000000–4294967294 (32-bit ASN) range.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AmazonSideAsn")]
    public int? AmazonSideAsn { get; init; }

    /// <summary>
    /// The current state of the route server.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("State")]
    public StateRouteServer? State { get; init; }

    /// <summary>
    /// Any tags assigned to the route server.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Tags")]
    public IReadOnlyList<Tag>? Tags { get; init; }

    /// <summary>
    /// The current state of route persistence for the route server.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PersistRoutesState")]
    public PersistRoutesState? PersistRoutesState { get; init; }

    /// <summary>
    /// The number of minutes a route server will wait after BGP is re-established to unpersist the routes in the FIB and RIB. Value must be in the range of 1-5. The default value is 1. Only valid if persistRoutesState is 'enabled'. If you set the duration to 1 minute, then when your network appliance re-establishes BGP with route server, it has 1 minute to relearn it's adjacent network and advertise those routes to route server before route server resumes normal functionality. In most cases, 1 minute is probably sufficient. If, however, you have concerns that your BGP network may not be capable of fu
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PersistRoutesDuration")]
    public int? PersistRoutesDuration { get; init; }

    /// <summary>
    /// Indicates whether SNS notifications are enabled for the route server. Enabling SNS notifications persists BGP status changes to an SNS topic provisioned by Amazon Web Services.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SnsNotificationsEnabled")]
    public bool? SnsNotificationsEnabled { get; init; }

    /// <summary>
    /// The ARN of the SNS topic where notifications are published.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SnsTopicArn")]
    public string? SnsTopicArn { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(RouteServer? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return RouteServerId.ValueEquals(other.RouteServerId)
            && AmazonSideAsn.ValueEquals(other.AmazonSideAsn)
            && State.ValueEquals(other.State)
            && Tags.ValueEquals(other.Tags)
            && PersistRoutesState.ValueEquals(other.PersistRoutesState)
            && PersistRoutesDuration.ValueEquals(other.PersistRoutesDuration)
            && SnsNotificationsEnabled.ValueEquals(other.SnsNotificationsEnabled)
            && SnsTopicArn.ValueEquals(other.SnsTopicArn)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(RouteServerId);
        hash.AddValue(AmazonSideAsn);
        hash.AddValue(State);
        hash.AddValue(Tags);
        hash.AddValue(PersistRoutesState);
        hash.AddValue(PersistRoutesDuration);
        hash.AddValue(SnsNotificationsEnabled);
        hash.AddValue(SnsTopicArn);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
