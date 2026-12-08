using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Enum;

namespace AmazonEc2.Models.Enums;

/// <summary>
/// The type of the device trust provider. Possible values include: crowdstrike - CrowdStrike device trust provider. jamf - Jamf device trust provider. jumpcloud - JumpCloud device trust provider.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<TrustProviderType>))]
public sealed class TrustProviderType : OpenStringEnum<TrustProviderType>
{
    private TrustProviderType(string value) : base(value)
    {
    }

    public static readonly TrustProviderType Crowdstrike = new("crowdstrike");

    public static readonly TrustProviderType Jamf = new("jamf");

    public static readonly TrustProviderType Jumpcloud = new("jumpcloud");

    public TResult Match<TResult>(Func<TResult> onCrowdstrike,
        Func<TResult> onJamf,
        Func<TResult> onJumpcloud,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Crowdstrike => onCrowdstrike(),
            _ when this == Jamf => onJamf(),
            _ when this == Jumpcloud => onJumpcloud(),
            _ => otherwise(Value)
        };

    public void Match(Action onCrowdstrike, Action onJamf, Action onJumpcloud, Action<string> otherwise)
    {
        if (this == Crowdstrike) onCrowdstrike();
        else if (this == Jamf) onJamf();
        else if (this == Jumpcloud) onJumpcloud();
        else otherwise(Value);
    }
}
