using AmazonEc2.Models;

namespace AmazonEc2.Requests.Operations;

/// <summary>
/// The inputs of the DescribeVerifiedAccessInstanceLoggingConfigurations operation.
/// </summary>
public sealed record DescribeVerifiedAccessInstanceLoggingConfigurationsOperationRequest
{
    public required ActionDescribeVerifiedAccessInstanceLoggingConfigurationsRequest Body { get; init; }
}
