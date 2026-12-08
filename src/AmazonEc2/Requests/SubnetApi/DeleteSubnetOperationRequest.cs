using AmazonEc2.Models;

namespace AmazonEc2.Requests.SubnetApi;

/// <summary>
/// The inputs of the DeleteSubnet operation.
/// </summary>
public sealed record DeleteSubnetOperationRequest
{
    public required ActionDeleteSubnetRequest Body { get; init; }
}
