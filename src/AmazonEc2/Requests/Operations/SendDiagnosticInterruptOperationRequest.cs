using AmazonEc2.Models;

namespace AmazonEc2.Requests.Operations;

/// <summary>
/// The inputs of the SendDiagnosticInterrupt operation.
/// </summary>
public sealed record SendDiagnosticInterruptOperationRequest
{
    public required ActionSendDiagnosticInterruptRequest Body { get; init; }
}
