using AmazonEc2.Models;

namespace AmazonEc2.Requests.Operations;

/// <summary>
/// The inputs of the GetAssociatedEnclaveCertificateIamRoles operation.
/// </summary>
public sealed record GetAssociatedEnclaveCertificateIamRolesOperationRequest
{
    public required ActionGetAssociatedEnclaveCertificateIamRolesRequest Body { get; init; }
}
