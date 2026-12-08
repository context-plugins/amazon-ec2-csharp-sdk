using AmazonEc2.Models;

namespace AmazonEc2.Requests.SpotInstances;

/// <summary>
/// The inputs of the RequestSpotInstances2 operation.
/// </summary>
public sealed record RequestSpotInstances2Request
{
    public required ActionRequestSpotInstancesRequestAmazonElasticComputeCloudSpotInstancesApi Body { get; init; }
}
