using AmazonEc2.Models;

namespace AmazonEc2.Requests.ApplicationStatusCheck;

/// <summary>
/// The inputs of the ModifyApplicationStatusCheck operation.
/// </summary>
public sealed record ModifyApplicationStatusCheckOperationRequest
{
    public required ActionModifyApplicationStatusCheckRequest Body { get; init; }
}
