using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Enum;

namespace AmazonEc2.Models.Enums;

/// <summary>
/// The Regional Internet Registry. Possible values: ripe - RIPE NCC (Europe, the Middle East, and Central Asia). apnic - APNIC (Asia Pacific). arin - ARIN (North America). lacnic - LACNIC (Latin America and the Caribbean).
/// </summary>
[JsonConverter(typeof(StringEnumConverter<RirIpamInternetRegistryAssociation>))]
public sealed class RirIpamInternetRegistryAssociation : OpenStringEnum<RirIpamInternetRegistryAssociation>
{
    private RirIpamInternetRegistryAssociation(string value) : base(value)
    {
    }

    public static readonly RirIpamInternetRegistryAssociation Ripe = new("ripe");

    public static readonly RirIpamInternetRegistryAssociation Apnic = new("apnic");

    public static readonly RirIpamInternetRegistryAssociation Arin = new("arin");

    public static readonly RirIpamInternetRegistryAssociation Lacnic = new("lacnic");

    public static readonly RirIpamInternetRegistryAssociation Nicbr = new("nicbr");

    public TResult Match<TResult>(Func<TResult> onRipe,
        Func<TResult> onApnic,
        Func<TResult> onArin,
        Func<TResult> onLacnic,
        Func<TResult> onNicbr,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Ripe => onRipe(),
            _ when this == Apnic => onApnic(),
            _ when this == Arin => onArin(),
            _ when this == Lacnic => onLacnic(),
            _ when this == Nicbr => onNicbr(),
            _ => otherwise(Value)
        };

    public void Match(Action onRipe,
        Action onApnic,
        Action onArin,
        Action onLacnic,
        Action onNicbr,
        Action<string> otherwise)
    {
        if (this == Ripe) onRipe();
        else if (this == Apnic) onApnic();
        else if (this == Arin) onArin();
        else if (this == Lacnic) onLacnic();
        else if (this == Nicbr) onNicbr();
        else otherwise(Value);
    }
}
