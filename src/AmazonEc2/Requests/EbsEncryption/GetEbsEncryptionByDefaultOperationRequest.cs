using AmazonEc2.Models;

namespace AmazonEc2.Requests.EbsEncryption;

/// <summary>
/// The inputs of the GetEbsEncryptionByDefault operation.
/// </summary>
public sealed record GetEbsEncryptionByDefaultOperationRequest
{
    public required ActionGetEbsEncryptionByDefaultRequest Body { get; init; }
}
