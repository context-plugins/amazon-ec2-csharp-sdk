using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Enum;

namespace AmazonEc2.Models.Enums;

/// <summary>
/// The type of user-based trust provider.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<UserTrustProviderType>))]
public sealed class UserTrustProviderType : OpenStringEnum<UserTrustProviderType>
{
    private UserTrustProviderType(string value) : base(value)
    {
    }

    public static readonly UserTrustProviderType IamIdentityCenter = new("iam-identity-center");

    public static readonly UserTrustProviderType Oidc = new("oidc");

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
