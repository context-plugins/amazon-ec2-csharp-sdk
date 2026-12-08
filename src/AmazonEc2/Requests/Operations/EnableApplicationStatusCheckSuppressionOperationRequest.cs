using AmazonEc2.Models;

namespace AmazonEc2.Requests.Operations;

/// <summary>
/// The inputs of the EnableApplicationStatusCheckSuppression operation.
/// </summary>
public sealed record EnableApplicationStatusCheckSuppressionOperationRequest
{
    public required ActionEnableApplicationStatusCheckSuppressionRequest Body { get; init; }
}
