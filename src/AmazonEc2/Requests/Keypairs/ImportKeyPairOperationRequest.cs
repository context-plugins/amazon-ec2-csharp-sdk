using AmazonEc2.Models;

namespace AmazonEc2.Requests.Keypairs;

/// <summary>
/// The inputs of the ImportKeyPair operation.
/// </summary>
public sealed record ImportKeyPairOperationRequest
{
    public required ActionImportKeyPairRequest Body { get; init; }
}
