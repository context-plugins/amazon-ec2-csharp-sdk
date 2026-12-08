using AmazonEc2.Models;

namespace AmazonEc2.Requests.Operations;

/// <summary>
/// The inputs of the GetDefaultCreditSpecification operation.
/// </summary>
public sealed record GetDefaultCreditSpecificationOperationRequest
{
    public required ActionGetDefaultCreditSpecificationRequest Body { get; init; }
}
