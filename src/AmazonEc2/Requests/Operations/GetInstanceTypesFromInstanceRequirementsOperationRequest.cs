using AmazonEc2.Models;

namespace AmazonEc2.Requests.Operations;

/// <summary>
/// The inputs of the GetInstanceTypesFromInstanceRequirements operation.
/// </summary>
public sealed record GetInstanceTypesFromInstanceRequirementsOperationRequest
{
    public required ActionGetInstanceTypesFromInstanceRequirementsRequest Body { get; init; }
}
