using AmazonEc2.Models;

namespace AmazonEc2.Requests.VpcApi;

/// <summary>
/// The inputs of the CreateVpc operation.
/// </summary>
public sealed record CreateVpcOperationRequest
{
    public required ActionCreateVpcRequest Body { get; init; }
}
