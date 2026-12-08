using AmazonEc2.Models;

namespace AmazonEc2.Requests.Keypairs;

/// <summary>
/// The inputs of the CreateKeyPair operation.
/// </summary>
public sealed record CreateKeyPairOperationRequest
{
    public required ActionCreateKeyPairRequest Body { get; init; }
}
