using AmazonEc2.Models;

namespace AmazonEc2.Requests.Operations;

/// <summary>
/// The inputs of the GetConsoleOutput operation.
/// </summary>
public sealed record GetConsoleOutputOperationRequest
{
    public required ActionGetConsoleOutputRequest Body { get; init; }
}
