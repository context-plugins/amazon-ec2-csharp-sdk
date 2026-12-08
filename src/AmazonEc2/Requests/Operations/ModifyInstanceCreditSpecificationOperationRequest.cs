using AmazonEc2.Models;

namespace AmazonEc2.Requests.Operations;

/// <summary>
/// The inputs of the ModifyInstanceCreditSpecification operation.
/// </summary>
public sealed record ModifyInstanceCreditSpecificationOperationRequest
{
    public required ActionModifyInstanceCreditSpecificationRequest Body { get; init; }
}
