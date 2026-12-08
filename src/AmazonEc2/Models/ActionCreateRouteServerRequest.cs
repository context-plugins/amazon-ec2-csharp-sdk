using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Extensions;
using AmazonEc2.Core.Models;
using AmazonEc2.Models.Enums;

namespace AmazonEc2.Models;

public record ActionCreateRouteServerRequest
{
    [JsonPropertyName("Action")]
    public string Action { get; } = "CreateRouteServer";

    [JsonPropertyName("Version")]
    public string Version { get; } = "2016-11-15";

    /// <summary>
    /// The private Autonomous System Number (ASN) for the Amazon side of the BGP session. Valid values are from 1 to 4294967295. We recommend using a private ASN in the 64512–65534 (16-bit ASN) or 4200000000–4294967294 (32-bit ASN) range.
    /// </summary>
    [JsonPropertyName("AmazonSideAsn")]
    public required int AmazonSideAsn { get; init; }

    /// <summary>
    /// Unique, case-sensitive identifier to ensure idempotency of the request.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ClientToken")]
    public string? ClientToken { get; init; }

    /// <summary>
    /// A check for whether you have the required permissions for the action without actually making the request and provides an error response. If you have the required permissions, the error response is DryRunOperation. Otherwise, it is UnauthorizedOperation.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DryRun")]
    public bool? DryRun { get; init; }

    /// <summary>
    /// Indicates whether routes should be persisted after all BGP sessions are terminated.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PersistRoutes")]
    public PersistRoutes? PersistRoutes { get; init; }

    /// <summary>
    /// The number of minutes a route server will wait after BGP is re-established to unpersist the routes in the FIB and RIB. Value must be in the range of 1-5. Required if PersistRoutes is enabled. If you set the duration to 1 minute, then when your network appliance re-establishes BGP with route server, it has 1 minute to relearn it's adjacent network and advertise those routes to route server before route server resumes normal functionality. In most cases, 1 minute is probably sufficient. If, however, you have concerns that your BGP network may not be capable of fully re-establishing and re-learni
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PersistRoutesDuration")]
    public int? PersistRoutesDuration { get; init; }

    /// <summary>
    /// Indicates whether SNS notifications should be enabled for route server events. Enabling SNS notifications persists BGP status changes to an SNS topic provisioned by Amazon Web Services.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SnsNotificationsEnabled")]
    public bool? SnsNotificationsEnabled { get; init; }

    /// <summary>
    /// The tags to apply to the route server during creation.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TagSpecifications")]
    public IReadOnlyList<TagSpecification>? TagSpecifications { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ActionCreateRouteServerRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Action.ValueEquals(other.Action)
            && Version.ValueEquals(other.Version)
            && AmazonSideAsn.ValueEquals(other.AmazonSideAsn)
            && ClientToken.ValueEquals(other.ClientToken)
            && DryRun.ValueEquals(other.DryRun)
            && PersistRoutes.ValueEquals(other.PersistRoutes)
            && PersistRoutesDuration.ValueEquals(other.PersistRoutesDuration)
            && SnsNotificationsEnabled.ValueEquals(other.SnsNotificationsEnabled)
            && TagSpecifications.ValueEquals(other.TagSpecifications)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Action);
        hash.AddValue(Version);
        hash.AddValue(AmazonSideAsn);
        hash.AddValue(ClientToken);
        hash.AddValue(DryRun);
        hash.AddValue(PersistRoutes);
        hash.AddValue(PersistRoutesDuration);
        hash.AddValue(SnsNotificationsEnabled);
        hash.AddValue(TagSpecifications);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
