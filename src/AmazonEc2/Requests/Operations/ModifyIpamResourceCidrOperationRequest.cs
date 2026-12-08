using AmazonEc2.Models;

namespace AmazonEc2.Requests.Operations;

/// <summary>
/// The inputs of the ModifyIpamResourceCidr operation.
/// </summary>
public sealed record ModifyIpamResourceCidrOperationRequest
{
    public required ActionModifyIpamResourceCidrRequest Body { get; init; }
}
