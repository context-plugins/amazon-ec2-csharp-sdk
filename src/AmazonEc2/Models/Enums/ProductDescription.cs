using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Enum;

namespace AmazonEc2.Models.Enums;

/// <summary>
/// The Reserved Instance product platform description. Instances that include (Amazon VPC) in the description are for use with Amazon VPC.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ProductDescription>))]
public sealed class ProductDescription : OpenStringEnum<ProductDescription>
{
    private ProductDescription(string value) : base(value)
    {
    }

    public static readonly ProductDescription LinuxUnix = new("Linux/UNIX");

    public static readonly ProductDescription LinuxUnixAmazonVpc = new("Linux/UNIX (Amazon VPC)");

    public static readonly ProductDescription Windows = new("Windows");

    public static readonly ProductDescription WindowsAmazonVpc = new("Windows (Amazon VPC)");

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
