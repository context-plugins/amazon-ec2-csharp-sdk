using AmazonEc2.Models;

namespace AmazonEc2.Requests.Operations;

/// <summary>
/// The inputs of the GetPasswordData operation.
/// </summary>
public sealed record GetPasswordDataOperationRequest
{
    public required ActionGetPasswordDataRequest Body { get; init; }
}
