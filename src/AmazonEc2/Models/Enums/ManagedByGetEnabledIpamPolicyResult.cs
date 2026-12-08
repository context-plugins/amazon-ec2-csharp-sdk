using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Enum;

namespace AmazonEc2.Models.Enums;

/// <summary>
/// The entity that manages the IPAM policy.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ManagedByGetEnabledIpamPolicyResult>))]
public sealed class ManagedByGetEnabledIpamPolicyResult : OpenStringEnum<ManagedByGetEnabledIpamPolicyResult>
{
    private ManagedByGetEnabledIpamPolicyResult(string value) : base(value)
    {
    }

    public static readonly ManagedByGetEnabledIpamPolicyResult Account = new("account");

    public static readonly ManagedByGetEnabledIpamPolicyResult DelegatedAdministratorForIpam = new(
        "delegated-administrator-for-ipam");

    public TResult Match<TResult>(Func<TResult> onAccount,
        Func<TResult> onDelegatedAdministratorForIpam,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Account => onAccount(),
            _ when this == DelegatedAdministratorForIpam => onDelegatedAdministratorForIpam(),
            _ => otherwise(Value)
        };

    public void Match(Action onAccount, Action onDelegatedAdministratorForIpam, Action<string> otherwise)
    {
        if (this == Account) onAccount();
        else if (this == DelegatedAdministratorForIpam) onDelegatedAdministratorForIpam();
        else otherwise(Value);
    }
}
