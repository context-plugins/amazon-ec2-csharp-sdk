using AmazonEc2.Models;

namespace AmazonEc2.Requests.Operations;

/// <summary>
/// The inputs of the AllocateHosts operation.
/// </summary>
public sealed record AllocateHostsOperationRequest
{
    public required ActionAllocateHostsRequest Body { get; init; }
}
