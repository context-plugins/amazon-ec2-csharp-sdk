using AmazonEc2.Models;

namespace AmazonEc2.Requests.Operations;

/// <summary>
/// The inputs of the DescribeMacHosts operation.
/// </summary>
public sealed record DescribeMacHostsOperationRequest
{
    public required ActionDescribeMacHostsRequest Body { get; init; }
}
