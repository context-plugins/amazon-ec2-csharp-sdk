using AmazonEc2.Models;

namespace AmazonEc2.Requests.Operations;

/// <summary>
/// The inputs of the AllocateAddress2 operation.
/// </summary>
public sealed record AllocateAddress2Request
{
    public required ActionAllocateAddressRequest Body { get; init; }
}
