using AmazonEc2.Models;

namespace AmazonEc2.Requests.Operations;

/// <summary>
/// The inputs of the CancelConversionTask operation.
/// </summary>
public sealed record CancelConversionTaskRequest
{
    public required ActionCancelConversionTaskRequest Body { get; init; }
}
