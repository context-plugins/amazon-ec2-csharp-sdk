using AmazonEc2.Models;

namespace AmazonEc2.Requests.Operations;

/// <summary>
/// The inputs of the ModifyPrivateDnsNameOptions operation.
/// </summary>
public sealed record ModifyPrivateDnsNameOptionsOperationRequest
{
    public required ActionModifyPrivateDnsNameOptionsRequest Body { get; init; }
}
