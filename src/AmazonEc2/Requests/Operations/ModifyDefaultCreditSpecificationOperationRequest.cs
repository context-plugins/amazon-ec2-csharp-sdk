using AmazonEc2.Models;

namespace AmazonEc2.Requests.Operations;

/// <summary>
/// The inputs of the ModifyDefaultCreditSpecification operation.
/// </summary>
public sealed record ModifyDefaultCreditSpecificationOperationRequest
{
    public required ActionModifyDefaultCreditSpecificationRequest Body { get; init; }
}
