using AmazonEc2.Models;

namespace AmazonEc2.Requests.Operations;

/// <summary>
/// The inputs of the GetAwsNetworkPerformanceData operation.
/// </summary>
public sealed record GetAwsNetworkPerformanceDataOperationRequest
{
    public required ActionGetAwsNetworkPerformanceDataRequest Body { get; init; }
}
