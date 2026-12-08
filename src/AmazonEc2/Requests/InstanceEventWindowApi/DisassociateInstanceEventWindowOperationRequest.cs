using AmazonEc2.Models;

namespace AmazonEc2.Requests.InstanceEventWindowApi;

/// <summary>
/// The inputs of the DisassociateInstanceEventWindow operation.
/// </summary>
public sealed record DisassociateInstanceEventWindowOperationRequest
{
    public required ActionDisassociateInstanceEventWindowRequest Body { get; init; }
}
