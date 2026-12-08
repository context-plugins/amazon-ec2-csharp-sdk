using AmazonEc2.Models;

namespace AmazonEc2.Requests.VpnConcentratorApi;

/// <summary>
/// The inputs of the DeleteVpnConcentrator operation.
/// </summary>
public sealed record DeleteVpnConcentratorOperationRequest
{
    public required ActionDeleteVpnConcentratorRequest Body { get; init; }
}
