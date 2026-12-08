using System.Text.Json.Serialization;
using AmazonEc2.Core.Models;
using AmazonEc2.Models.Enums;

namespace AmazonEc2.Models;

public record TransitGatewayMulticastDomainOptions
{
    /// <summary>
    /// Indicates whether Internet Group Management Protocol (IGMP) version 2 is turned on for the transit gateway multicast domain.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Igmpv2Support")]
    public Igmpv2SupportTransitGatewayMulticastDomainOptions? Igmpv2Support { get; init; }

    /// <summary>
    /// Indicates whether support for statically configuring transit gateway multicast group sources is turned on.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("StaticSourcesSupport")]
    public StaticSourcesSupportTransitGatewayMulticastDomainOptions? StaticSourcesSupport { get; init; }

    /// <summary>
    /// Indicates whether to automatically cross-account subnet associations that are associated with the transit gateway multicast domain.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AutoAcceptSharedAssociations")]
    public AutoAcceptSharedAssociationsTransitGatewayMulticastDomainOptions? AutoAcceptSharedAssociations { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
