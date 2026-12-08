using AmazonEc2.Models;

namespace AmazonEc2.Requests.Operations;

/// <summary>
/// The inputs of the GetIpamAddressHistory operation.
/// </summary>
public sealed record GetIpamAddressHistoryOperationRequest
{
    public required ActionGetIpamAddressHistoryRequest Body { get; init; }
}
