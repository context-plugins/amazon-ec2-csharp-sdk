using AmazonEc2.Models;

namespace AmazonEc2.Requests.EbsDefaultKmsKeyId;

/// <summary>
/// The inputs of the GetEbsDefaultKmsKeyId operation.
/// </summary>
public sealed record GetEbsDefaultKmsKeyIdOperationRequest
{
    public required ActionGetEbsDefaultKmsKeyIdRequest Body { get; init; }
}
