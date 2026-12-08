using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Enum;

namespace AmazonEc2.Models.Enums;

/// <summary>
/// The type of client authentication to be used.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<TypeClientVpnAuthenticationRequest>))]
public sealed class TypeClientVpnAuthenticationRequest : OpenStringEnum<TypeClientVpnAuthenticationRequest>
{
    private TypeClientVpnAuthenticationRequest(string value) : base(value)
    {
    }

    public static readonly TypeClientVpnAuthenticationRequest CertificateAuthentication = new(
        "certificate-authentication");

    public static readonly TypeClientVpnAuthenticationRequest DirectoryServiceAuthentication = new(
        "directory-service-authentication");

    public static readonly TypeClientVpnAuthenticationRequest FederatedAuthentication = new("federated-authentication");

    public TResult Match<TResult>(Func<TResult> onCertificateAuthentication,
        Func<TResult> onDirectoryServiceAuthentication,
        Func<TResult> onFederatedAuthentication,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == CertificateAuthentication => onCertificateAuthentication(),
            _ when this == DirectoryServiceAuthentication => onDirectoryServiceAuthentication(),
            _ when this == FederatedAuthentication => onFederatedAuthentication(),
            _ => otherwise(Value)
        };

    public void Match(Action onCertificateAuthentication,
        Action onDirectoryServiceAuthentication,
        Action onFederatedAuthentication,
        Action<string> otherwise)
    {
        if (this == CertificateAuthentication) onCertificateAuthentication();
        else if (this == DirectoryServiceAuthentication) onDirectoryServiceAuthentication();
        else if (this == FederatedAuthentication) onFederatedAuthentication();
        else otherwise(Value);
    }
}
