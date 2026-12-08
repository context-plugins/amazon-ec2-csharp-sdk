using AmazonEc2.Models;

namespace AmazonEc2.Requests.Operations;

/// <summary>
/// The inputs of the DescribeSecurityGroupReferences operation.
/// </summary>
public sealed record DescribeSecurityGroupReferencesOperationRequest
{
    public required ActionDescribeSecurityGroupReferencesRequest Body { get; init; }
}
