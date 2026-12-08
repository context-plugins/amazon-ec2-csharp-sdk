using System.Text.Json.Serialization;
using AmazonEc2.Core.Models;

namespace AmazonEc2.Models;

public record DefaultConnectionTrackingConfiguration
{
    /// <summary>
    /// Default timeout (in seconds) for idle TCP connections in an established state.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DefaultTcpEstablishedTimeout")]
    public int? DefaultTcpEstablishedTimeout { get; init; }

    /// <summary>
    /// Default timeout (in seconds) for idle UDP flows that have seen traffic only in a single direction or a single request-response transaction.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DefaultUdpTimeout")]
    public int? DefaultUdpTimeout { get; init; }

    /// <summary>
    /// Default timeout (in seconds) for idle UDP flows classified as streams which have seen more than one request-response transaction.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DefaultUdpStreamTimeout")]
    public int? DefaultUdpStreamTimeout { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
