using AmazonEc2.Models;

namespace AmazonEc2.Requests.VpnConcentratorApi;

/// <summary>
/// The inputs of the CreateVpnConcentrator operation.
/// </summary>
public sealed record CreateVpnConcentratorOperationRequest
{
    public required ActionCreateVpnConcentratorRequest Body { get; init; }
}
