using AmazonEc2.Models;

namespace AmazonEc2.Requests.CoipPoolApi;

/// <summary>
/// The inputs of the CreateCoipPool operation.
/// </summary>
public sealed record CreateCoipPoolOperationRequest
{
    public required ActionCreateCoipPoolRequest Body { get; init; }
}
