using AmazonEc2.Models;

namespace AmazonEc2.Requests.SecondarySubnetApi;

/// <summary>
/// The inputs of the DeleteSecondarySubnet operation.
/// </summary>
public sealed record DeleteSecondarySubnetOperationRequest
{
    public required ActionDeleteSecondarySubnetRequest Body { get; init; }
}
