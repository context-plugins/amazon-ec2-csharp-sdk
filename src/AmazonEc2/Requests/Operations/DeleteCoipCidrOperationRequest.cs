using AmazonEc2.Models;

namespace AmazonEc2.Requests.Operations;

/// <summary>
/// The inputs of the DeleteCoipCidr operation.
/// </summary>
public sealed record DeleteCoipCidrOperationRequest
{
    public required ActionDeleteCoipCidrRequest Body { get; init; }
}
