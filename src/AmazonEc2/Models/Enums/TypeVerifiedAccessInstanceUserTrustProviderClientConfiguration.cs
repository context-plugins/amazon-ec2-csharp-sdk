using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Enum;

namespace AmazonEc2.Models.Enums;

/// <summary>
/// The trust provider type.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<TypeVerifiedAccessInstanceUserTrustProviderClientConfiguration>))]
public sealed class TypeVerifiedAccessInstanceUserTrustProviderClientConfiguration : OpenStringEnum<TypeVerifiedAccessInstanceUserTrustProviderClientConfiguration>
{
    private TypeVerifiedAccessInstanceUserTrustProviderClientConfiguration(string value) : base(value)
    {
    }

    public static readonly TypeVerifiedAccessInstanceUserTrustProviderClientConfiguration IamIdentityCenter = new(
        "iam-identity-center");

    public static readonly TypeVerifiedAccessInstanceUserTrustProviderClientConfiguration Oidc = new("oidc");

    public TResult Match<TResult>(Func<TResult> onIamIdentityCenter,
        Func<TResult> onOidc,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == IamIdentityCenter => onIamIdentityCenter(),
            _ when this == Oidc => onOidc(),
            _ => otherwise(Value)
        };

    public void Match(Action onIamIdentityCenter, Action onOidc, Action<string> otherwise)
    {
        if (this == IamIdentityCenter) onIamIdentityCenter();
        else if (this == Oidc) onOidc();
        else otherwise(Value);
    }
}
