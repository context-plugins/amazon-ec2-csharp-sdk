using AmazonEc2.Models;

namespace AmazonEc2.Requests.EbsEncryption;

/// <summary>
/// The inputs of the DisableEbsEncryptionByDefault operation.
/// </summary>
public sealed record DisableEbsEncryptionByDefaultOperationRequest
{
    public required ActionDisableEbsEncryptionByDefaultRequest Body { get; init; }
}
