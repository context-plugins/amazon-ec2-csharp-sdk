using AmazonEc2.Models;

namespace AmazonEc2.Requests.Operations;

/// <summary>
/// The inputs of the ModifyIdFormat operation.
/// </summary>
public sealed record ModifyIdFormatOperationRequest
{
    public required ActionModifyIdFormatRequest Body { get; init; }
}
