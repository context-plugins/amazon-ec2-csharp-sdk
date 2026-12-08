using AmazonEc2.Models;

namespace AmazonEc2.Requests.AddressTransferApi;

/// <summary>
/// The inputs of the DisableAddressTransfer operation.
/// </summary>
public sealed record DisableAddressTransferOperationRequest
{
    public required ActionDisableAddressTransferRequest Body { get; init; }
}
