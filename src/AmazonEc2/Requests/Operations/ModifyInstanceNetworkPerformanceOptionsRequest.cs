using AmazonEc2.Models;

namespace AmazonEc2.Requests.Operations;

/// <summary>
/// The inputs of the ModifyInstanceNetworkPerformanceOptions operation.
/// </summary>
public sealed record ModifyInstanceNetworkPerformanceOptionsRequest
{
    public required ActionModifyInstanceNetworkPerformanceOptionsRequest Body { get; init; }
}
