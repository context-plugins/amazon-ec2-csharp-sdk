using AmazonEc2.Models;

namespace AmazonEc2.Requests.Operations;

/// <summary>
/// The inputs of the DisableSerialConsoleAccess operation.
/// </summary>
public sealed record DisableSerialConsoleAccessOperationRequest
{
    public required ActionDisableSerialConsoleAccessRequest Body { get; init; }
}
