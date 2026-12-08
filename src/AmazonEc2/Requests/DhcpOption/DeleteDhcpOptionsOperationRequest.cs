using AmazonEc2.Models;

namespace AmazonEc2.Requests.DhcpOption;

/// <summary>
/// The inputs of the DeleteDhcpOptions operation.
/// </summary>
public sealed record DeleteDhcpOptionsOperationRequest
{
    public required ActionDeleteDhcpOptionsRequest Body { get; init; }
}
