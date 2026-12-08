using AmazonEc2.Models;

namespace AmazonEc2.Requests.IpamApi;

/// <summary>
/// The inputs of the ModifyIpam operation.
/// </summary>
public sealed record ModifyIpamOperationRequest
{
    public required ActionModifyIpamRequest Body { get; init; }
}
