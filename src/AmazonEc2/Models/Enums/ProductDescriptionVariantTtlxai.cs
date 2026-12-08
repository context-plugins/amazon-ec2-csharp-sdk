using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Enum;

namespace AmazonEc2.Models.Enums;

/// <summary>
/// The Reserved Instance product platform description.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ProductDescriptionVariantTtlxai>))]
public sealed class ProductDescriptionVariantTtlxai : OpenStringEnum<ProductDescriptionVariantTtlxai>
{
    private ProductDescriptionVariantTtlxai(string value) : base(value)
    {
    }

    public static readonly ProductDescriptionVariantTtlxai LinuxUnix = new("Linux/UNIX");

    public static readonly ProductDescriptionVariantTtlxai LinuxUnixAmazonVpc = new("Linux/UNIX (Amazon VPC)");

    public static readonly ProductDescriptionVariantTtlxai Windows = new("Windows");

    public static readonly ProductDescriptionVariantTtlxai WindowsAmazonVpc = new("Windows (Amazon VPC)");

    public TResult Match<TResult>(Func<TResult> onLinuxUnix,
        Func<TResult> onLinuxUnixAmazonVpc,
        Func<TResult> onWindows,
        Func<TResult> onWindowsAmazonVpc,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == LinuxUnix => onLinuxUnix(),
            _ when this == LinuxUnixAmazonVpc => onLinuxUnixAmazonVpc(),
            _ when this == Windows => onWindows(),
            _ when this == WindowsAmazonVpc => onWindowsAmazonVpc(),
            _ => otherwise(Value)
        };

    public void Match(Action onLinuxUnix,
        Action onLinuxUnixAmazonVpc,
        Action onWindows,
        Action onWindowsAmazonVpc,
        Action<string> otherwise)
    {
        if (this == LinuxUnix) onLinuxUnix();
        else if (this == LinuxUnixAmazonVpc) onLinuxUnixAmazonVpc();
        else if (this == Windows) onWindows();
        else if (this == WindowsAmazonVpc) onWindowsAmazonVpc();
        else otherwise(Value);
    }
}
