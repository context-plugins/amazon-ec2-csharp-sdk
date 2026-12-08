using AmazonEc2.Models;

namespace AmazonEc2.Requests.AddressTransferApi;

/// <summary>
/// The inputs of the DescribeAddressTransfers operation.
/// </summary>
public sealed record DescribeAddressTransfersOperationRequest
{
    public required ActionDescribeAddressTransfersRequest Body { get; init; }
}
