using AmazonEc2.Models;

namespace AmazonEc2.Requests.Operations;

/// <summary>
/// The inputs of the DisableApplicationStatusCheckSuppression operation.
/// </summary>
public sealed record DisableApplicationStatusCheckSuppressionOperationRequest
{
    public required ActionDisableApplicationStatusCheckSuppressionRequest Body { get; init; }
}
