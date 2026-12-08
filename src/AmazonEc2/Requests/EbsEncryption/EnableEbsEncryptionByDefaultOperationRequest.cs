using AmazonEc2.Models;

namespace AmazonEc2.Requests.EbsEncryption;

/// <summary>
/// The inputs of the EnableEbsEncryptionByDefault operation.
/// </summary>
public sealed record EnableEbsEncryptionByDefaultOperationRequest
{
    public required ActionEnableEbsEncryptionByDefaultRequest Body { get; init; }
}
