using AmazonEc2.Models;

namespace AmazonEc2.Requests.ApplicationStatusCheck;

/// <summary>
/// The inputs of the AssociateApplicationStatusCheck operation.
/// </summary>
public sealed record AssociateApplicationStatusCheckOperationRequest
{
    public required ActionAssociateApplicationStatusCheckRequest Body { get; init; }
}
