using AmazonEc2.Models;

namespace AmazonEc2.Requests.InstanceEventWindowApi;

/// <summary>
/// The inputs of the DescribeInstanceEventWindows operation.
/// </summary>
public sealed record DescribeInstanceEventWindowsOperationRequest
{
    public required ActionDescribeInstanceEventWindowsRequest Body { get; init; }
}
