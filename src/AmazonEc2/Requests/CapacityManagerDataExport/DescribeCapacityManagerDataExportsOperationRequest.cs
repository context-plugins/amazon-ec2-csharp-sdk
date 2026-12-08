using AmazonEc2.Models;

namespace AmazonEc2.Requests.CapacityManagerDataExport;

/// <summary>
/// The inputs of the DescribeCapacityManagerDataExports operation.
/// </summary>
public sealed record DescribeCapacityManagerDataExportsOperationRequest
{
    public required ActionDescribeCapacityManagerDataExportsRequest Body { get; init; }
}
