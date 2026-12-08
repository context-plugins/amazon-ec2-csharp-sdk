using AmazonEc2.Models;

namespace AmazonEc2.Requests.Operations;

/// <summary>
/// The inputs of the EnableFastLaunch operation.
/// </summary>
public sealed record EnableFastLaunchOperationRequest
{
    public required ActionEnableFastLaunchRequest Body { get; init; }
}
