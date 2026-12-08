using AmazonEc2.Models;

namespace AmazonEc2.Requests.InstanceEventWindowApi;

/// <summary>
/// The inputs of the ModifyInstanceEventWindow operation.
/// </summary>
public sealed record ModifyInstanceEventWindowOperationRequest
{
    public required ActionModifyInstanceEventWindowRequest Body { get; init; }
}
