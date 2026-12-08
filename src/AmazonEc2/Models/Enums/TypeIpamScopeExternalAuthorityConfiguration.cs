using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Enum;

namespace AmazonEc2.Models.Enums;

/// <summary>
/// The type of external authority managing this scope. Currently supports Infoblox for integration with Infoblox Universal DDI.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<TypeIpamScopeExternalAuthorityConfiguration>))]
public sealed class TypeIpamScopeExternalAuthorityConfiguration : OpenStringEnum<TypeIpamScopeExternalAuthorityConfiguration>
{
    private TypeIpamScopeExternalAuthorityConfiguration(string value) : base(value)
    {
    }

    public static readonly TypeIpamScopeExternalAuthorityConfiguration Infoblox = new("infoblox");

    public TResult Match<TResult>(Func<TResult> onInfoblox, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Infoblox => onInfoblox(),
            _ => otherwise(Value)
        };

    public void Match(Action onInfoblox, Action<string> otherwise)
    {
        if (this == Infoblox) onInfoblox();
        else otherwise(Value);
    }
}
