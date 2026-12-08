using System.Text.Json.Serialization;
using AmazonEc2.Core.Models;

namespace AmazonEc2.Models;

public record CreateTransitGatewayConnectRequestOptions
{
    /// <summary>
    /// The tunnel protocol.
    /// </summary>
    [JsonPropertyName("Protocol")]
    public string Protocol { get; } = "gre";

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
