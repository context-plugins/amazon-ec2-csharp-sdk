using AmazonEc2.Models;

namespace AmazonEc2.Requests.InstanceEventWindowApi;

/// <summary>
/// The inputs of the CreateInstanceEventWindow operation.
/// </summary>
public sealed record CreateInstanceEventWindowOperationRequest
{
    public required ActionCreateInstanceEventWindowRequest Body { get; init; }
}
