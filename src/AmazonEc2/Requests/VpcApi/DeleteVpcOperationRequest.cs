using AmazonEc2.Models;

namespace AmazonEc2.Requests.VpcApi;

/// <summary>
/// The inputs of the DeleteVpc operation.
/// </summary>
public sealed record DeleteVpcOperationRequest
{
    public required ActionDeleteVpcRequest Body { get; init; }
}
