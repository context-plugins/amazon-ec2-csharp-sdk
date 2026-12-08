using AmazonEc2.Models;

namespace AmazonEc2.Requests.SubnetApi;

/// <summary>
/// The inputs of the CreateSubnet operation.
/// </summary>
public sealed record CreateSubnetOperationRequest
{
    public required ActionCreateSubnetRequest Body { get; init; }
}
