using AmazonEc2.Models;

namespace AmazonEc2.Requests.InstanceEventWindowApi;

/// <summary>
/// The inputs of the AssociateInstanceEventWindow operation.
/// </summary>
public sealed record AssociateInstanceEventWindowOperationRequest
{
    public required ActionAssociateInstanceEventWindowRequest Body { get; init; }
}
