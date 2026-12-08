using AmazonEc2.Models;

namespace AmazonEc2.Requests.Operations;

/// <summary>
/// The inputs of the ModifyHosts operation.
/// </summary>
public sealed record ModifyHostsOperationRequest
{
    public required ActionModifyHostsRequest Body { get; init; }
}
