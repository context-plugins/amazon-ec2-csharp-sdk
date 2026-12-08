using AmazonEc2.Models;

namespace AmazonEc2.Requests.Operations;

/// <summary>
/// The inputs of the TerminateInstances2 operation.
/// </summary>
public sealed record TerminateInstances2Request
{
    public required ActionTerminateInstancesRequest Body { get; init; }
}
