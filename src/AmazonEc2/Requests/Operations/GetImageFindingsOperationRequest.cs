using AmazonEc2.Models;

namespace AmazonEc2.Requests.Operations;

/// <summary>
/// The inputs of the GetImageFindings operation.
/// </summary>
public sealed record GetImageFindingsOperationRequest
{
    public required ActionGetImageFindingsRequest Body { get; init; }
}
