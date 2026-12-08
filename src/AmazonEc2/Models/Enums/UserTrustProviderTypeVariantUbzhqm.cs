using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Enum;

namespace AmazonEc2.Models.Enums;

/// <summary>
/// The type of user-based trust provider. This parameter is required when the provider type is user.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<UserTrustProviderTypeVariantUbzhqm>))]
public sealed class UserTrustProviderTypeVariantUbzhqm : OpenStringEnum<UserTrustProviderTypeVariantUbzhqm>
{
    private UserTrustProviderTypeVariantUbzhqm(string value) : base(value)
    {
    }

    public static readonly UserTrustProviderTypeVariantUbzhqm IamIdentityCenter = new("iam-identity-center");

    public static readonly UserTrustProviderTypeVariantUbzhqm Oidc = new("oidc");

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
