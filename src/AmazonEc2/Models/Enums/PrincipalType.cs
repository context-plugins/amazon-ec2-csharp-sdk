using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Enum;

namespace AmazonEc2.Models.Enums;

/// <summary>
/// The type of principal.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<PrincipalType>))]
public sealed class PrincipalType : OpenStringEnum<PrincipalType>
{
    private PrincipalType(string value) : base(value)
    {
    }

    public static readonly PrincipalType All = new("All");

    public static readonly PrincipalType Service = new("Service");

    public static readonly PrincipalType OrganizationUnit = new("OrganizationUnit");

    public static readonly PrincipalType Account = new("Account");

    public static readonly PrincipalType User = new("User");

    public static readonly PrincipalType Role = new("Role");

    public TResult Match<TResult>(Func<TResult> onAll,
        Func<TResult> onService,
        Func<TResult> onOrganizationUnit,
        Func<TResult> onAccount,
        Func<TResult> onUser,
        Func<TResult> onRole,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == All => onAll(),
            _ when this == Service => onService(),
            _ when this == OrganizationUnit => onOrganizationUnit(),
            _ when this == Account => onAccount(),
            _ when this == User => onUser(),
            _ when this == Role => onRole(),
            _ => otherwise(Value)
        };

    public void Match(Action onAll,
        Action onService,
        Action onOrganizationUnit,
        Action onAccount,
        Action onUser,
        Action onRole,
        Action<string> otherwise)
    {
        if (this == All) onAll();
        else if (this == Service) onService();
        else if (this == OrganizationUnit) onOrganizationUnit();
        else if (this == Account) onAccount();
        else if (this == User) onUser();
        else if (this == Role) onRole();
        else otherwise(Value);
    }
}
