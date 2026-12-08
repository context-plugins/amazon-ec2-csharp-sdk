using AmazonEc2.Models;

namespace AmazonEc2.Requests.SecondaryNetworkApi;

/// <summary>
/// The inputs of the DescribeSecondaryNetworks operation.
/// </summary>
public sealed record DescribeSecondaryNetworksOperationRequest
{
    public required ActionDescribeSecondaryNetworksRequest Body { get; init; }
}
