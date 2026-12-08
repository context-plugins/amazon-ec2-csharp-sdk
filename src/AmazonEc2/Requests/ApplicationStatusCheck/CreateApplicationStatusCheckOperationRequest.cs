using AmazonEc2.Models;

namespace AmazonEc2.Requests.ApplicationStatusCheck;

/// <summary>
/// The inputs of the CreateApplicationStatusCheck operation.
/// </summary>
public sealed record CreateApplicationStatusCheckOperationRequest
{
    public required ActionCreateApplicationStatusCheckRequest Body { get; init; }
}
