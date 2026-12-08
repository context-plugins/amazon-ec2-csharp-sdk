using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Enum;

namespace AmazonEc2.Models.Enums;

/// <summary>
/// The product description associated with the Spot Instance.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ProductDescriptionSpotInstanceRequest>))]
public sealed class ProductDescriptionSpotInstanceRequest : OpenStringEnum<ProductDescriptionSpotInstanceRequest>
{
    private ProductDescriptionSpotInstanceRequest(string value) : base(value)
    {
    }

    public static readonly ProductDescriptionSpotInstanceRequest LinuxUnix = new("Linux/UNIX");

    public static readonly ProductDescriptionSpotInstanceRequest LinuxUnixAmazonVpc = new("Linux/UNIX (Amazon VPC)");

    public static readonly ProductDescriptionSpotInstanceRequest Windows = new("Windows");

    public static readonly ProductDescriptionSpotInstanceRequest WindowsAmazonVpc = new("Windows (Amazon VPC)");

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
