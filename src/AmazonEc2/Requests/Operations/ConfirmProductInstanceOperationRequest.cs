using AmazonEc2.Models;

namespace AmazonEc2.Requests.Operations;

/// <summary>
/// The inputs of the ConfirmProductInstance operation.
/// </summary>
public sealed record ConfirmProductInstanceOperationRequest
{
    public required ActionConfirmProductInstanceRequest Body { get; init; }
}
