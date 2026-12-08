using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Enum;

namespace AmazonEc2.Models.Enums;

/// <summary>
/// The volume type. This parameter can be one of the following values: General Purpose SSD: gp2 | gp3 Provisioned IOPS SSD: io1 | io2 Throughput Optimized HDD: st1 Cold HDD: sc1 Magnetic: standard Throughput Optimized HDD (st1) and Cold HDD (sc1) volumes can't be used as boot volumes. For more information, see Amazon EBS volume types in the Amazon EBS User Guide. Default: gp2
/// </summary>
[JsonConverter(typeof(StringEnumConverter<VolumeTypeAmazonElasticComputeCloudVolumeApi>))]
public sealed class VolumeTypeAmazonElasticComputeCloudVolumeApi : OpenStringEnum<VolumeTypeAmazonElasticComputeCloudVolumeApi>
{
    private VolumeTypeAmazonElasticComputeCloudVolumeApi(string value) : base(value)
    {
    }

    public static readonly VolumeTypeAmazonElasticComputeCloudVolumeApi Standard = new("standard");

    public static readonly VolumeTypeAmazonElasticComputeCloudVolumeApi Io1 = new("io1");

    public static readonly VolumeTypeAmazonElasticComputeCloudVolumeApi Io2 = new("io2");

    public static readonly VolumeTypeAmazonElasticComputeCloudVolumeApi Gp2 = new("gp2");

    public static readonly VolumeTypeAmazonElasticComputeCloudVolumeApi Sc1 = new("sc1");

    public static readonly VolumeTypeAmazonElasticComputeCloudVolumeApi St1 = new("st1");

    public static readonly VolumeTypeAmazonElasticComputeCloudVolumeApi Gp3 = new("gp3");

    public TResult Match<TResult>(Func<TResult> onStandard,
        Func<TResult> onIo1,
        Func<TResult> onIo2,
        Func<TResult> onGp2,
        Func<TResult> onSc1,
        Func<TResult> onSt1,
        Func<TResult> onGp3,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Standard => onStandard(),
            _ when this == Io1 => onIo1(),
            _ when this == Io2 => onIo2(),
            _ when this == Gp2 => onGp2(),
            _ when this == Sc1 => onSc1(),
            _ when this == St1 => onSt1(),
            _ when this == Gp3 => onGp3(),
            _ => otherwise(Value)
        };

    public void Match(Action onStandard,
        Action onIo1,
        Action onIo2,
        Action onGp2,
        Action onSc1,
        Action onSt1,
        Action onGp3,
        Action<string> otherwise)
    {
        if (this == Standard) onStandard();
        else if (this == Io1) onIo1();
        else if (this == Io2) onIo2();
        else if (this == Gp2) onGp2();
        else if (this == Sc1) onSc1();
        else if (this == St1) onSt1();
        else if (this == Gp3) onGp3();
        else otherwise(Value);
    }
}
