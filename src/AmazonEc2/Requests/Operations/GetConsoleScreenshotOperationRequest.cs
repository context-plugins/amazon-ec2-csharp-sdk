using AmazonEc2.Models;

namespace AmazonEc2.Requests.Operations;

/// <summary>
/// The inputs of the GetConsoleScreenshot operation.
/// </summary>
public sealed record GetConsoleScreenshotOperationRequest
{
    public required ActionGetConsoleScreenshotRequest Body { get; init; }
}
