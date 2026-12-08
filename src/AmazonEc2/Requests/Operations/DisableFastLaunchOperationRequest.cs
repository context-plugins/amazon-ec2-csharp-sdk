using AmazonEc2.Models;

namespace AmazonEc2.Requests.Operations;

/// <summary>
/// The inputs of the DisableFastLaunch operation.
/// </summary>
public sealed record DisableFastLaunchOperationRequest
{
    public required ActionDisableFastLaunchRequest Body { get; init; }
}
