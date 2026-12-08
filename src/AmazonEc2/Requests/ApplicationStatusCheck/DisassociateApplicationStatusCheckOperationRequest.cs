using AmazonEc2.Models;

namespace AmazonEc2.Requests.ApplicationStatusCheck;

/// <summary>
/// The inputs of the DisassociateApplicationStatusCheck operation.
/// </summary>
public sealed record DisassociateApplicationStatusCheckOperationRequest
{
    public required ActionDisassociateApplicationStatusCheckRequest Body { get; init; }
}
