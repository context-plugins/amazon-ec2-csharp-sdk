using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Models;

namespace AmazonEc2.Models;

public record IpamDiscoveredAccount
{
    /// <summary>
    /// The account ID.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AccountId")]
    public string? AccountId { get; init; }

    /// <summary>
    /// The Amazon Web Services Region that the account information is returned from. An account can be discovered in multiple regions and will have a separate discovered account for each Region.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DiscoveryRegion")]
    public string? DiscoveryRegion { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FailureReason")]
    public IpamDiscoveryFailureReason? FailureReason { get; init; }

    /// <summary>
    /// The last attempted resource discovery time.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LastAttemptedDiscoveryTime")]
    public DateTimeOffset? LastAttemptedDiscoveryTime { get; init; }

    /// <summary>
    /// The last successful resource discovery time.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LastSuccessfulDiscoveryTime")]
    public DateTimeOffset? LastSuccessfulDiscoveryTime { get; init; }

    /// <summary>
    /// The ID of an Organizational Unit in Amazon Web Services Organizations.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("OrganizationalUnitId")]
    public string? OrganizationalUnitId { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
