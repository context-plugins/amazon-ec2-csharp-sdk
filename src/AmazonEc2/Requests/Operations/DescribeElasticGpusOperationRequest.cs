using AmazonEc2.Models;

namespace AmazonEc2.Requests.Operations;

/// <summary>
/// The inputs of the DescribeElasticGpus operation.
/// </summary>
public sealed record DescribeElasticGpusOperationRequest
{
    public required ActionDescribeElasticGpusRequest Body { get; init; }
}
