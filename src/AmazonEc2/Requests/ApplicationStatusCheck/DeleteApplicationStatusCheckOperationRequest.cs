using AmazonEc2.Models;

namespace AmazonEc2.Requests.ApplicationStatusCheck;

/// <summary>
/// The inputs of the DeleteApplicationStatusCheck operation.
/// </summary>
public sealed record DeleteApplicationStatusCheckOperationRequest
{
    public required ActionDeleteApplicationStatusCheckRequest Body { get; init; }
}
