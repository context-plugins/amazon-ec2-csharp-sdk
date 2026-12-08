using AmazonEc2.Models;

namespace AmazonEc2.Requests.Operations;

/// <summary>
/// The inputs of the ModifyInstanceEventStartTime operation.
/// </summary>
public sealed record ModifyInstanceEventStartTimeOperationRequest
{
    public required ActionModifyInstanceEventStartTimeRequest Body { get; init; }
}
