using AmazonEc2.Models;

namespace AmazonEc2.Requests.Keypairs;

/// <summary>
/// The inputs of the DeleteKeyPair operation.
/// </summary>
public sealed record DeleteKeyPairOperationRequest
{
    public required ActionDeleteKeyPairRequest Body { get; init; }
}
