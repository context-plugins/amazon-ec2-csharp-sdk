using AmazonEc2.Models;

namespace AmazonEc2.Requests.Operations;

/// <summary>
/// The inputs of the GetCoipPoolUsage operation.
/// </summary>
public sealed record GetCoipPoolUsageOperationRequest
{
    public required ActionGetCoipPoolUsageRequest Body { get; init; }
}
