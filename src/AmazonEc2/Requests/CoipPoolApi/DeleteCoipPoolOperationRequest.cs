using AmazonEc2.Models;

namespace AmazonEc2.Requests.CoipPoolApi;

/// <summary>
/// The inputs of the DeleteCoipPool operation.
/// </summary>
public sealed record DeleteCoipPoolOperationRequest
{
    public required ActionDeleteCoipPoolRequest Body { get; init; }
}
