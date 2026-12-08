using System.Text.Json.Serialization;
using AmazonEc2.Core.Models;
using AmazonEc2.Models.Enums;

namespace AmazonEc2.Models;

public record CreateTransitGatewayMulticastDomainRequestOptions
{
    /// <summary>
    /// Specify whether to enable Internet Group Management Protocol (IGMP) version 2 for the transit gateway multicast domain.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Igmpv2Support")]
    public Igmpv2Support? Igmpv2Support { get; init; }

    /// <summary>
    /// Specify whether to enable support for statically configuring multicast group sources for a domain.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("StaticSourcesSupport")]
    public StaticSourcesSupport? StaticSourcesSupport { get; init; }

    /// <summary>
    /// Indicates whether to automatically accept cross-account subnet associations that are associated with the transit gateway multicast domain.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AutoAcceptSharedAssociations")]
    public AutoAcceptSharedAssociations? AutoAcceptSharedAssociations { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
