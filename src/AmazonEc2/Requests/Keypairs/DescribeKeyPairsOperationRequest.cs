using AmazonEc2.Models;

namespace AmazonEc2.Requests.Keypairs;

/// <summary>
/// The inputs of the DescribeKeyPairs operation.
/// </summary>
public sealed record DescribeKeyPairsOperationRequest
{
    public required ActionDescribeKeyPairsRequest Body { get; init; }
}
