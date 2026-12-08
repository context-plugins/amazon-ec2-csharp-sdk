using AmazonEc2.Models;

namespace AmazonEc2.Requests.ElasticIps;

/// <summary>
/// The inputs of the AllocateAddress operation.
/// </summary>
public sealed record AllocateAddressOperationRequest
{
    public required ActionAllocateAddressRequest Body { get; init; }
}
