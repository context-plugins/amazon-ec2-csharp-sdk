using System.Text.Json.Serialization;
using AmazonEc2.Core.Models;

namespace AmazonEc2.Models;

public record AnalysisLoadBalancerListener
{
    /// <summary>
    /// The port on which the load balancer is listening.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LoadBalancerPort")]
    public int? LoadBalancerPort { get; init; }

    /// <summary>
    /// [Classic Load Balancers] The back-end port for the listener.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("InstancePort")]
    public int? InstancePort { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
