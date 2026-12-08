using AmazonEc2.Models;

namespace AmazonEc2.Requests.InstanceEventWindowApi;

/// <summary>
/// The inputs of the DeleteInstanceEventWindow operation.
/// </summary>
public sealed record DeleteInstanceEventWindowOperationRequest
{
    public required ActionDeleteInstanceEventWindowRequest Body { get; init; }
}
