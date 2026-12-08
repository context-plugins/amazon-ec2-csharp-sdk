using AmazonEc2.Models;

namespace AmazonEc2.Requests.Operations;

/// <summary>
/// The inputs of the EnableSerialConsoleAccess operation.
/// </summary>
public sealed record EnableSerialConsoleAccessOperationRequest
{
    public required ActionEnableSerialConsoleAccessRequest Body { get; init; }
}
