using AmazonEc2.Models;

namespace AmazonEc2.Requests.Operations;

/// <summary>
/// The inputs of the CreateCoipCidr operation.
/// </summary>
public sealed record CreateCoipCidrOperationRequest
{
    public required ActionCreateCoipCidrRequest Body { get; init; }
}
