using AmazonEc2.Models;

namespace AmazonEc2.Requests.ApplicationStatusCheck;

/// <summary>
/// The inputs of the DescribeApplicationStatusChecks operation.
/// </summary>
public sealed record DescribeApplicationStatusChecksOperationRequest
{
    public required ActionDescribeApplicationStatusChecksRequest Body { get; init; }
}
