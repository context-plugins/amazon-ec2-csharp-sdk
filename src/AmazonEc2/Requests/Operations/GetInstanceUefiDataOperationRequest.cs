using AmazonEc2.Models;

namespace AmazonEc2.Requests.Operations;

/// <summary>
/// The inputs of the GetInstanceUefiData operation.
/// </summary>
public sealed record GetInstanceUefiDataOperationRequest
{
    public required ActionGetInstanceUefiDataRequest Body { get; init; }
}
