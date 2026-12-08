using AmazonEc2.Models;

namespace AmazonEc2.Requests.Operations;

/// <summary>
/// The inputs of the GetSerialConsoleAccessStatus operation.
/// </summary>
public sealed record GetSerialConsoleAccessStatusOperationRequest
{
    public required ActionGetSerialConsoleAccessStatusRequest Body { get; init; }
}
