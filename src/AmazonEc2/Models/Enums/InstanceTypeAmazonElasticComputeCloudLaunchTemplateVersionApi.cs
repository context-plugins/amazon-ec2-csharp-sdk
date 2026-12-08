using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Enum;

namespace AmazonEc2.Models.Enums;

/// <summary>
/// The instance type. For more information, see Amazon EC2 instance types in the Amazon EC2 User Guide. If you specify InstanceType, you can't specify InstanceRequirements.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi>))]
public sealed class InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi : OpenStringEnum<InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi>
{
    private InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi(string value) : base(value)
    {
    }

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi A1Medium = new("a1.medium");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi A1Large = new("a1.large");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi A1Xlarge = new("a1.xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi A12Xlarge = new("a1.2xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi A14Xlarge = new("a1.4xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi A1Metal = new("a1.metal");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi C1Medium = new("c1.medium");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi C1Xlarge = new("c1.xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi C3Large = new("c3.large");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi C3Xlarge = new("c3.xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi C32Xlarge = new("c3.2xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi C34Xlarge = new("c3.4xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi C38Xlarge = new("c3.8xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi C4Large = new("c4.large");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi C4Xlarge = new("c4.xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi C42Xlarge = new("c4.2xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi C44Xlarge = new("c4.4xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi C48Xlarge = new("c4.8xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi C5Large = new("c5.large");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi C5Xlarge = new("c5.xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi C52Xlarge = new("c5.2xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi C54Xlarge = new("c5.4xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi C59Xlarge = new("c5.9xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi C512Xlarge = new(
        "c5.12xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi C518Xlarge = new(
        "c5.18xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi C524Xlarge = new(
        "c5.24xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi C5Metal = new("c5.metal");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi C5ALarge = new("c5a.large");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi C5AXlarge = new("c5a.xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi C5A2Xlarge = new(
        "c5a.2xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi C5A4Xlarge = new(
        "c5a.4xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi C5A8Xlarge = new(
        "c5a.8xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi C5A12Xlarge = new(
        "c5a.12xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi C5A16Xlarge = new(
        "c5a.16xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi C5A24Xlarge = new(
        "c5a.24xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi C5AdLarge = new("c5ad.large");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi C5AdXlarge = new(
        "c5ad.xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi C5Ad2Xlarge = new(
        "c5ad.2xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi C5Ad4Xlarge = new(
        "c5ad.4xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi C5Ad8Xlarge = new(
        "c5ad.8xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi C5Ad12Xlarge = new(
        "c5ad.12xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi C5Ad16Xlarge = new(
        "c5ad.16xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi C5Ad24Xlarge = new(
        "c5ad.24xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi C5DLarge = new("c5d.large");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi C5DXlarge = new("c5d.xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi C5D2Xlarge = new(
        "c5d.2xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi C5D4Xlarge = new(
        "c5d.4xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi C5D9Xlarge = new(
        "c5d.9xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi C5D12Xlarge = new(
        "c5d.12xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi C5D18Xlarge = new(
        "c5d.18xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi C5D24Xlarge = new(
        "c5d.24xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi C5DMetal = new("c5d.metal");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi C5NLarge = new("c5n.large");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi C5NXlarge = new("c5n.xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi C5N2Xlarge = new(
        "c5n.2xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi C5N4Xlarge = new(
        "c5n.4xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi C5N9Xlarge = new(
        "c5n.9xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi C5N18Xlarge = new(
        "c5n.18xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi C5NMetal = new("c5n.metal");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi C6GMedium = new("c6g.medium");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi C6GLarge = new("c6g.large");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi C6GXlarge = new("c6g.xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi C6G2Xlarge = new(
        "c6g.2xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi C6G4Xlarge = new(
        "c6g.4xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi C6G8Xlarge = new(
        "c6g.8xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi C6G12Xlarge = new(
        "c6g.12xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi C6G16Xlarge = new(
        "c6g.16xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi C6GMetal = new("c6g.metal");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi C6GdMedium = new(
        "c6gd.medium");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi C6GdLarge = new("c6gd.large");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi C6GdXlarge = new(
        "c6gd.xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi C6Gd2Xlarge = new(
        "c6gd.2xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi C6Gd4Xlarge = new(
        "c6gd.4xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi C6Gd8Xlarge = new(
        "c6gd.8xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi C6Gd12Xlarge = new(
        "c6gd.12xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi C6Gd16Xlarge = new(
        "c6gd.16xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi C6GdMetal = new("c6gd.metal");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi C6GnMedium = new(
        "c6gn.medium");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi C6GnLarge = new("c6gn.large");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi C6GnXlarge = new(
        "c6gn.xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi C6Gn2Xlarge = new(
        "c6gn.2xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi C6Gn4Xlarge = new(
        "c6gn.4xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi C6Gn8Xlarge = new(
        "c6gn.8xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi C6Gn12Xlarge = new(
        "c6gn.12xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi C6Gn16Xlarge = new(
        "c6gn.16xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi C6ILarge = new("c6i.large");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi C6IXlarge = new("c6i.xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi C6I2Xlarge = new(
        "c6i.2xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi C6I4Xlarge = new(
        "c6i.4xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi C6I8Xlarge = new(
        "c6i.8xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi C6I12Xlarge = new(
        "c6i.12xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi C6I16Xlarge = new(
        "c6i.16xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi C6I24Xlarge = new(
        "c6i.24xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi C6I32Xlarge = new(
        "c6i.32xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi C6IMetal = new("c6i.metal");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi Cc14Xlarge = new(
        "cc1.4xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi Cc28Xlarge = new(
        "cc2.8xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi Cg14Xlarge = new(
        "cg1.4xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi Cr18Xlarge = new(
        "cr1.8xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi D2Xlarge = new("d2.xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi D22Xlarge = new("d2.2xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi D24Xlarge = new("d2.4xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi D28Xlarge = new("d2.8xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi D3Xlarge = new("d3.xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi D32Xlarge = new("d3.2xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi D34Xlarge = new("d3.4xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi D38Xlarge = new("d3.8xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi D3EnXlarge = new(
        "d3en.xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi D3En2Xlarge = new(
        "d3en.2xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi D3En4Xlarge = new(
        "d3en.4xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi D3En6Xlarge = new(
        "d3en.6xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi D3En8Xlarge = new(
        "d3en.8xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi D3En12Xlarge = new(
        "d3en.12xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi Dl124Xlarge = new(
        "dl1.24xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi F12Xlarge = new("f1.2xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi F14Xlarge = new("f1.4xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi F116Xlarge = new(
        "f1.16xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi G22Xlarge = new("g2.2xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi G28Xlarge = new("g2.8xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi G34Xlarge = new("g3.4xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi G38Xlarge = new("g3.8xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi G316Xlarge = new(
        "g3.16xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi G3SXlarge = new("g3s.xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi G4AdXlarge = new(
        "g4ad.xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi G4Ad2Xlarge = new(
        "g4ad.2xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi G4Ad4Xlarge = new(
        "g4ad.4xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi G4Ad8Xlarge = new(
        "g4ad.8xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi G4Ad16Xlarge = new(
        "g4ad.16xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi G4DnXlarge = new(
        "g4dn.xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi G4Dn2Xlarge = new(
        "g4dn.2xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi G4Dn4Xlarge = new(
        "g4dn.4xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi G4Dn8Xlarge = new(
        "g4dn.8xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi G4Dn12Xlarge = new(
        "g4dn.12xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi G4Dn16Xlarge = new(
        "g4dn.16xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi G4DnMetal = new("g4dn.metal");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi G5Xlarge = new("g5.xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi G52Xlarge = new("g5.2xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi G54Xlarge = new("g5.4xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi G58Xlarge = new("g5.8xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi G512Xlarge = new(
        "g5.12xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi G516Xlarge = new(
        "g5.16xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi G524Xlarge = new(
        "g5.24xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi G548Xlarge = new(
        "g5.48xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi G5GXlarge = new("g5g.xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi G5G2Xlarge = new(
        "g5g.2xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi G5G4Xlarge = new(
        "g5g.4xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi G5G8Xlarge = new(
        "g5g.8xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi G5G16Xlarge = new(
        "g5g.16xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi G5GMetal = new("g5g.metal");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi Hi14Xlarge = new(
        "hi1.4xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi Hpc6A48Xlarge = new(
        "hpc6a.48xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi Hs18Xlarge = new(
        "hs1.8xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi H12Xlarge = new("h1.2xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi H14Xlarge = new("h1.4xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi H18Xlarge = new("h1.8xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi H116Xlarge = new(
        "h1.16xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi I2Xlarge = new("i2.xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi I22Xlarge = new("i2.2xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi I24Xlarge = new("i2.4xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi I28Xlarge = new("i2.8xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi I3Large = new("i3.large");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi I3Xlarge = new("i3.xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi I32Xlarge = new("i3.2xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi I34Xlarge = new("i3.4xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi I38Xlarge = new("i3.8xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi I316Xlarge = new(
        "i3.16xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi I3Metal = new("i3.metal");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi I3EnLarge = new("i3en.large");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi I3EnXlarge = new(
        "i3en.xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi I3En2Xlarge = new(
        "i3en.2xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi I3En3Xlarge = new(
        "i3en.3xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi I3En6Xlarge = new(
        "i3en.6xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi I3En12Xlarge = new(
        "i3en.12xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi I3En24Xlarge = new(
        "i3en.24xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi I3EnMetal = new("i3en.metal");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi Im4GnLarge = new(
        "im4gn.large");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi Im4GnXlarge = new(
        "im4gn.xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi Im4Gn2Xlarge = new(
        "im4gn.2xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi Im4Gn4Xlarge = new(
        "im4gn.4xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi Im4Gn8Xlarge = new(
        "im4gn.8xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi Im4Gn16Xlarge = new(
        "im4gn.16xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi Inf1Xlarge = new(
        "inf1.xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi Inf12Xlarge = new(
        "inf1.2xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi Inf16Xlarge = new(
        "inf1.6xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi Inf124Xlarge = new(
        "inf1.24xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi Is4GenMedium = new(
        "is4gen.medium");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi Is4GenLarge = new(
        "is4gen.large");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi Is4GenXlarge = new(
        "is4gen.xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi Is4Gen2Xlarge = new(
        "is4gen.2xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi Is4Gen4Xlarge = new(
        "is4gen.4xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi Is4Gen8Xlarge = new(
        "is4gen.8xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi M1Small = new("m1.small");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi M1Medium = new("m1.medium");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi M1Large = new("m1.large");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi M1Xlarge = new("m1.xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi M2Xlarge = new("m2.xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi M22Xlarge = new("m2.2xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi M24Xlarge = new("m2.4xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi M3Medium = new("m3.medium");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi M3Large = new("m3.large");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi M3Xlarge = new("m3.xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi M32Xlarge = new("m3.2xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi M4Large = new("m4.large");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi M4Xlarge = new("m4.xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi M42Xlarge = new("m4.2xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi M44Xlarge = new("m4.4xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi M410Xlarge = new(
        "m4.10xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi M416Xlarge = new(
        "m4.16xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi M5Large = new("m5.large");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi M5Xlarge = new("m5.xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi M52Xlarge = new("m5.2xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi M54Xlarge = new("m5.4xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi M58Xlarge = new("m5.8xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi M512Xlarge = new(
        "m5.12xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi M516Xlarge = new(
        "m5.16xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi M524Xlarge = new(
        "m5.24xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi M5Metal = new("m5.metal");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi M5ALarge = new("m5a.large");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi M5AXlarge = new("m5a.xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi M5A2Xlarge = new(
        "m5a.2xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi M5A4Xlarge = new(
        "m5a.4xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi M5A8Xlarge = new(
        "m5a.8xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi M5A12Xlarge = new(
        "m5a.12xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi M5A16Xlarge = new(
        "m5a.16xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi M5A24Xlarge = new(
        "m5a.24xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi M5AdLarge = new("m5ad.large");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi M5AdXlarge = new(
        "m5ad.xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi M5Ad2Xlarge = new(
        "m5ad.2xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi M5Ad4Xlarge = new(
        "m5ad.4xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi M5Ad8Xlarge = new(
        "m5ad.8xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi M5Ad12Xlarge = new(
        "m5ad.12xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi M5Ad16Xlarge = new(
        "m5ad.16xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi M5Ad24Xlarge = new(
        "m5ad.24xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi M5DLarge = new("m5d.large");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi M5DXlarge = new("m5d.xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi M5D2Xlarge = new(
        "m5d.2xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi M5D4Xlarge = new(
        "m5d.4xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi M5D8Xlarge = new(
        "m5d.8xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi M5D12Xlarge = new(
        "m5d.12xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi M5D16Xlarge = new(
        "m5d.16xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi M5D24Xlarge = new(
        "m5d.24xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi M5DMetal = new("m5d.metal");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi M5DnLarge = new("m5dn.large");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi M5DnXlarge = new(
        "m5dn.xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi M5Dn2Xlarge = new(
        "m5dn.2xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi M5Dn4Xlarge = new(
        "m5dn.4xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi M5Dn8Xlarge = new(
        "m5dn.8xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi M5Dn12Xlarge = new(
        "m5dn.12xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi M5Dn16Xlarge = new(
        "m5dn.16xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi M5Dn24Xlarge = new(
        "m5dn.24xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi M5DnMetal = new("m5dn.metal");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi M5NLarge = new("m5n.large");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi M5NXlarge = new("m5n.xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi M5N2Xlarge = new(
        "m5n.2xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi M5N4Xlarge = new(
        "m5n.4xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi M5N8Xlarge = new(
        "m5n.8xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi M5N12Xlarge = new(
        "m5n.12xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi M5N16Xlarge = new(
        "m5n.16xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi M5N24Xlarge = new(
        "m5n.24xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi M5NMetal = new("m5n.metal");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi M5ZnLarge = new("m5zn.large");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi M5ZnXlarge = new(
        "m5zn.xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi M5Zn2Xlarge = new(
        "m5zn.2xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi M5Zn3Xlarge = new(
        "m5zn.3xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi M5Zn6Xlarge = new(
        "m5zn.6xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi M5Zn12Xlarge = new(
        "m5zn.12xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi M5ZnMetal = new("m5zn.metal");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi M6ALarge = new("m6a.large");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi M6AXlarge = new("m6a.xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi M6A2Xlarge = new(
        "m6a.2xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi M6A4Xlarge = new(
        "m6a.4xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi M6A8Xlarge = new(
        "m6a.8xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi M6A12Xlarge = new(
        "m6a.12xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi M6A16Xlarge = new(
        "m6a.16xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi M6A24Xlarge = new(
        "m6a.24xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi M6A32Xlarge = new(
        "m6a.32xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi M6A48Xlarge = new(
        "m6a.48xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi M6GMetal = new("m6g.metal");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi M6GMedium = new("m6g.medium");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi M6GLarge = new("m6g.large");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi M6GXlarge = new("m6g.xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi M6G2Xlarge = new(
        "m6g.2xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi M6G4Xlarge = new(
        "m6g.4xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi M6G8Xlarge = new(
        "m6g.8xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi M6G12Xlarge = new(
        "m6g.12xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi M6G16Xlarge = new(
        "m6g.16xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi M6GdMetal = new("m6gd.metal");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi M6GdMedium = new(
        "m6gd.medium");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi M6GdLarge = new("m6gd.large");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi M6GdXlarge = new(
        "m6gd.xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi M6Gd2Xlarge = new(
        "m6gd.2xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi M6Gd4Xlarge = new(
        "m6gd.4xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi M6Gd8Xlarge = new(
        "m6gd.8xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi M6Gd12Xlarge = new(
        "m6gd.12xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi M6Gd16Xlarge = new(
        "m6gd.16xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi M6ILarge = new("m6i.large");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi M6IXlarge = new("m6i.xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi M6I2Xlarge = new(
        "m6i.2xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi M6I4Xlarge = new(
        "m6i.4xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi M6I8Xlarge = new(
        "m6i.8xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi M6I12Xlarge = new(
        "m6i.12xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi M6I16Xlarge = new(
        "m6i.16xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi M6I24Xlarge = new(
        "m6i.24xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi M6I32Xlarge = new(
        "m6i.32xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi M6IMetal = new("m6i.metal");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi Mac1Metal = new("mac1.metal");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi P2Xlarge = new("p2.xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi P28Xlarge = new("p2.8xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi P216Xlarge = new(
        "p2.16xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi P32Xlarge = new("p3.2xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi P38Xlarge = new("p3.8xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi P316Xlarge = new(
        "p3.16xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi P3Dn24Xlarge = new(
        "p3dn.24xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi P4D24Xlarge = new(
        "p4d.24xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi R3Large = new("r3.large");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi R3Xlarge = new("r3.xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi R32Xlarge = new("r3.2xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi R34Xlarge = new("r3.4xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi R38Xlarge = new("r3.8xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi R4Large = new("r4.large");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi R4Xlarge = new("r4.xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi R42Xlarge = new("r4.2xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi R44Xlarge = new("r4.4xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi R48Xlarge = new("r4.8xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi R416Xlarge = new(
        "r4.16xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi R5Large = new("r5.large");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi R5Xlarge = new("r5.xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi R52Xlarge = new("r5.2xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi R54Xlarge = new("r5.4xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi R58Xlarge = new("r5.8xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi R512Xlarge = new(
        "r5.12xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi R516Xlarge = new(
        "r5.16xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi R524Xlarge = new(
        "r5.24xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi R5Metal = new("r5.metal");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi R5ALarge = new("r5a.large");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi R5AXlarge = new("r5a.xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi R5A2Xlarge = new(
        "r5a.2xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi R5A4Xlarge = new(
        "r5a.4xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi R5A8Xlarge = new(
        "r5a.8xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi R5A12Xlarge = new(
        "r5a.12xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi R5A16Xlarge = new(
        "r5a.16xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi R5A24Xlarge = new(
        "r5a.24xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi R5AdLarge = new("r5ad.large");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi R5AdXlarge = new(
        "r5ad.xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi R5Ad2Xlarge = new(
        "r5ad.2xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi R5Ad4Xlarge = new(
        "r5ad.4xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi R5Ad8Xlarge = new(
        "r5ad.8xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi R5Ad12Xlarge = new(
        "r5ad.12xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi R5Ad16Xlarge = new(
        "r5ad.16xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi R5Ad24Xlarge = new(
        "r5ad.24xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi R5BLarge = new("r5b.large");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi R5BXlarge = new("r5b.xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi R5B2Xlarge = new(
        "r5b.2xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi R5B4Xlarge = new(
        "r5b.4xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi R5B8Xlarge = new(
        "r5b.8xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi R5B12Xlarge = new(
        "r5b.12xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi R5B16Xlarge = new(
        "r5b.16xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi R5B24Xlarge = new(
        "r5b.24xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi R5BMetal = new("r5b.metal");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi R5DLarge = new("r5d.large");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi R5DXlarge = new("r5d.xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi R5D2Xlarge = new(
        "r5d.2xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi R5D4Xlarge = new(
        "r5d.4xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi R5D8Xlarge = new(
        "r5d.8xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi R5D12Xlarge = new(
        "r5d.12xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi R5D16Xlarge = new(
        "r5d.16xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi R5D24Xlarge = new(
        "r5d.24xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi R5DMetal = new("r5d.metal");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi R5DnLarge = new("r5dn.large");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi R5DnXlarge = new(
        "r5dn.xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi R5Dn2Xlarge = new(
        "r5dn.2xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi R5Dn4Xlarge = new(
        "r5dn.4xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi R5Dn8Xlarge = new(
        "r5dn.8xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi R5Dn12Xlarge = new(
        "r5dn.12xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi R5Dn16Xlarge = new(
        "r5dn.16xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi R5Dn24Xlarge = new(
        "r5dn.24xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi R5DnMetal = new("r5dn.metal");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi R5NLarge = new("r5n.large");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi R5NXlarge = new("r5n.xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi R5N2Xlarge = new(
        "r5n.2xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi R5N4Xlarge = new(
        "r5n.4xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi R5N8Xlarge = new(
        "r5n.8xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi R5N12Xlarge = new(
        "r5n.12xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi R5N16Xlarge = new(
        "r5n.16xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi R5N24Xlarge = new(
        "r5n.24xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi R5NMetal = new("r5n.metal");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi R6GMedium = new("r6g.medium");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi R6GLarge = new("r6g.large");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi R6GXlarge = new("r6g.xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi R6G2Xlarge = new(
        "r6g.2xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi R6G4Xlarge = new(
        "r6g.4xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi R6G8Xlarge = new(
        "r6g.8xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi R6G12Xlarge = new(
        "r6g.12xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi R6G16Xlarge = new(
        "r6g.16xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi R6GMetal = new("r6g.metal");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi R6GdMedium = new(
        "r6gd.medium");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi R6GdLarge = new("r6gd.large");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi R6GdXlarge = new(
        "r6gd.xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi R6Gd2Xlarge = new(
        "r6gd.2xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi R6Gd4Xlarge = new(
        "r6gd.4xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi R6Gd8Xlarge = new(
        "r6gd.8xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi R6Gd12Xlarge = new(
        "r6gd.12xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi R6Gd16Xlarge = new(
        "r6gd.16xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi R6GdMetal = new("r6gd.metal");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi R6ILarge = new("r6i.large");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi R6IXlarge = new("r6i.xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi R6I2Xlarge = new(
        "r6i.2xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi R6I4Xlarge = new(
        "r6i.4xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi R6I8Xlarge = new(
        "r6i.8xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi R6I12Xlarge = new(
        "r6i.12xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi R6I16Xlarge = new(
        "r6i.16xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi R6I24Xlarge = new(
        "r6i.24xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi R6I32Xlarge = new(
        "r6i.32xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi R6IMetal = new("r6i.metal");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi T1Micro = new("t1.micro");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi T2Nano = new("t2.nano");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi T2Micro = new("t2.micro");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi T2Small = new("t2.small");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi T2Medium = new("t2.medium");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi T2Large = new("t2.large");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi T2Xlarge = new("t2.xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi T22Xlarge = new("t2.2xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi T3Nano = new("t3.nano");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi T3Micro = new("t3.micro");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi T3Small = new("t3.small");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi T3Medium = new("t3.medium");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi T3Large = new("t3.large");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi T3Xlarge = new("t3.xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi T32Xlarge = new("t3.2xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi T3ANano = new("t3a.nano");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi T3AMicro = new("t3a.micro");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi T3ASmall = new("t3a.small");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi T3AMedium = new("t3a.medium");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi T3ALarge = new("t3a.large");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi T3AXlarge = new("t3a.xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi T3A2Xlarge = new(
        "t3a.2xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi T4GNano = new("t4g.nano");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi T4GMicro = new("t4g.micro");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi T4GSmall = new("t4g.small");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi T4GMedium = new("t4g.medium");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi T4GLarge = new("t4g.large");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi T4GXlarge = new("t4g.xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi T4G2Xlarge = new(
        "t4g.2xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi U6Tb156Xlarge = new(
        "u-6tb1.56xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi U6Tb1112Xlarge = new(
        "u-6tb1.112xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi U9Tb1112Xlarge = new(
        "u-9tb1.112xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi U12Tb1112Xlarge = new(
        "u-12tb1.112xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi U6Tb1Metal = new(
        "u-6tb1.metal");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi U9Tb1Metal = new(
        "u-9tb1.metal");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi U12Tb1Metal = new(
        "u-12tb1.metal");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi U18Tb1Metal = new(
        "u-18tb1.metal");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi U24Tb1Metal = new(
        "u-24tb1.metal");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi Vt13Xlarge = new(
        "vt1.3xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi Vt16Xlarge = new(
        "vt1.6xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi Vt124Xlarge = new(
        "vt1.24xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi X116Xlarge = new(
        "x1.16xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi X132Xlarge = new(
        "x1.32xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi X1EXlarge = new("x1e.xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi X1E2Xlarge = new(
        "x1e.2xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi X1E4Xlarge = new(
        "x1e.4xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi X1E8Xlarge = new(
        "x1e.8xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi X1E16Xlarge = new(
        "x1e.16xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi X1E32Xlarge = new(
        "x1e.32xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi X2Iezn2Xlarge = new(
        "x2iezn.2xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi X2Iezn4Xlarge = new(
        "x2iezn.4xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi X2Iezn6Xlarge = new(
        "x2iezn.6xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi X2Iezn8Xlarge = new(
        "x2iezn.8xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi X2Iezn12Xlarge = new(
        "x2iezn.12xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi X2IeznMetal = new(
        "x2iezn.metal");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi X2GdMedium = new(
        "x2gd.medium");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi X2GdLarge = new("x2gd.large");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi X2GdXlarge = new(
        "x2gd.xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi X2Gd2Xlarge = new(
        "x2gd.2xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi X2Gd4Xlarge = new(
        "x2gd.4xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi X2Gd8Xlarge = new(
        "x2gd.8xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi X2Gd12Xlarge = new(
        "x2gd.12xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi X2Gd16Xlarge = new(
        "x2gd.16xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi X2GdMetal = new("x2gd.metal");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi Z1DLarge = new("z1d.large");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi Z1DXlarge = new("z1d.xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi Z1D2Xlarge = new(
        "z1d.2xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi Z1D3Xlarge = new(
        "z1d.3xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi Z1D6Xlarge = new(
        "z1d.6xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi Z1D12Xlarge = new(
        "z1d.12xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi Z1DMetal = new("z1d.metal");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi X2Idn16Xlarge = new(
        "x2idn.16xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi X2Idn24Xlarge = new(
        "x2idn.24xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi X2Idn32Xlarge = new(
        "x2idn.32xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi X2IednXlarge = new(
        "x2iedn.xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi X2Iedn2Xlarge = new(
        "x2iedn.2xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi X2Iedn4Xlarge = new(
        "x2iedn.4xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi X2Iedn8Xlarge = new(
        "x2iedn.8xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi X2Iedn16Xlarge = new(
        "x2iedn.16xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi X2Iedn24Xlarge = new(
        "x2iedn.24xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi X2Iedn32Xlarge = new(
        "x2iedn.32xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi C6ALarge = new("c6a.large");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi C6AXlarge = new("c6a.xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi C6A2Xlarge = new(
        "c6a.2xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi C6A4Xlarge = new(
        "c6a.4xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi C6A8Xlarge = new(
        "c6a.8xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi C6A12Xlarge = new(
        "c6a.12xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi C6A16Xlarge = new(
        "c6a.16xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi C6A24Xlarge = new(
        "c6a.24xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi C6A32Xlarge = new(
        "c6a.32xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi C6A48Xlarge = new(
        "c6a.48xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi C6AMetal = new("c6a.metal");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi M6AMetal = new("m6a.metal");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi I4ILarge = new("i4i.large");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi I4IXlarge = new("i4i.xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi I4I2Xlarge = new(
        "i4i.2xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi I4I4Xlarge = new(
        "i4i.4xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi I4I8Xlarge = new(
        "i4i.8xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi I4I16Xlarge = new(
        "i4i.16xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi I4I32Xlarge = new(
        "i4i.32xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi I4IMetal = new("i4i.metal");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi X2IdnMetal = new(
        "x2idn.metal");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi X2IednMetal = new(
        "x2iedn.metal");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi C7GMedium = new("c7g.medium");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi C7GLarge = new("c7g.large");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi C7GXlarge = new("c7g.xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi C7G2Xlarge = new(
        "c7g.2xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi C7G4Xlarge = new(
        "c7g.4xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi C7G8Xlarge = new(
        "c7g.8xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi C7G12Xlarge = new(
        "c7g.12xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi C7G16Xlarge = new(
        "c7g.16xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi Mac2Metal = new("mac2.metal");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi C6IdLarge = new("c6id.large");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi C6IdXlarge = new(
        "c6id.xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi C6Id2Xlarge = new(
        "c6id.2xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi C6Id4Xlarge = new(
        "c6id.4xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi C6Id8Xlarge = new(
        "c6id.8xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi C6Id12Xlarge = new(
        "c6id.12xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi C6Id16Xlarge = new(
        "c6id.16xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi C6Id24Xlarge = new(
        "c6id.24xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi C6Id32Xlarge = new(
        "c6id.32xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi C6IdMetal = new("c6id.metal");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi M6IdLarge = new("m6id.large");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi M6IdXlarge = new(
        "m6id.xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi M6Id2Xlarge = new(
        "m6id.2xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi M6Id4Xlarge = new(
        "m6id.4xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi M6Id8Xlarge = new(
        "m6id.8xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi M6Id12Xlarge = new(
        "m6id.12xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi M6Id16Xlarge = new(
        "m6id.16xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi M6Id24Xlarge = new(
        "m6id.24xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi M6Id32Xlarge = new(
        "m6id.32xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi M6IdMetal = new("m6id.metal");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi R6IdLarge = new("r6id.large");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi R6IdXlarge = new(
        "r6id.xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi R6Id2Xlarge = new(
        "r6id.2xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi R6Id4Xlarge = new(
        "r6id.4xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi R6Id8Xlarge = new(
        "r6id.8xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi R6Id12Xlarge = new(
        "r6id.12xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi R6Id16Xlarge = new(
        "r6id.16xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi R6Id24Xlarge = new(
        "r6id.24xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi R6Id32Xlarge = new(
        "r6id.32xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi R6IdMetal = new("r6id.metal");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi R6ALarge = new("r6a.large");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi R6AXlarge = new("r6a.xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi R6A2Xlarge = new(
        "r6a.2xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi R6A4Xlarge = new(
        "r6a.4xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi R6A8Xlarge = new(
        "r6a.8xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi R6A12Xlarge = new(
        "r6a.12xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi R6A16Xlarge = new(
        "r6a.16xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi R6A24Xlarge = new(
        "r6a.24xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi R6A32Xlarge = new(
        "r6a.32xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi R6A48Xlarge = new(
        "r6a.48xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi R6AMetal = new("r6a.metal");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi P4De24Xlarge = new(
        "p4de.24xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi U3Tb156Xlarge = new(
        "u-3tb1.56xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi U18Tb1112Xlarge = new(
        "u-18tb1.112xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi U24Tb1112Xlarge = new(
        "u-24tb1.112xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi Trn12Xlarge = new(
        "trn1.2xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi Trn132Xlarge = new(
        "trn1.32xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi Hpc6Id32Xlarge = new(
        "hpc6id.32xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi C6InLarge = new("c6in.large");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi C6InXlarge = new(
        "c6in.xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi C6In2Xlarge = new(
        "c6in.2xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi C6In4Xlarge = new(
        "c6in.4xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi C6In8Xlarge = new(
        "c6in.8xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi C6In12Xlarge = new(
        "c6in.12xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi C6In16Xlarge = new(
        "c6in.16xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi C6In24Xlarge = new(
        "c6in.24xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi C6In32Xlarge = new(
        "c6in.32xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi M6InLarge = new("m6in.large");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi M6InXlarge = new(
        "m6in.xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi M6In2Xlarge = new(
        "m6in.2xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi M6In4Xlarge = new(
        "m6in.4xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi M6In8Xlarge = new(
        "m6in.8xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi M6In12Xlarge = new(
        "m6in.12xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi M6In16Xlarge = new(
        "m6in.16xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi M6In24Xlarge = new(
        "m6in.24xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi M6In32Xlarge = new(
        "m6in.32xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi M6IdnLarge = new(
        "m6idn.large");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi M6IdnXlarge = new(
        "m6idn.xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi M6Idn2Xlarge = new(
        "m6idn.2xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi M6Idn4Xlarge = new(
        "m6idn.4xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi M6Idn8Xlarge = new(
        "m6idn.8xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi M6Idn12Xlarge = new(
        "m6idn.12xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi M6Idn16Xlarge = new(
        "m6idn.16xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi M6Idn24Xlarge = new(
        "m6idn.24xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi M6Idn32Xlarge = new(
        "m6idn.32xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi R6InLarge = new("r6in.large");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi R6InXlarge = new(
        "r6in.xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi R6In2Xlarge = new(
        "r6in.2xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi R6In4Xlarge = new(
        "r6in.4xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi R6In8Xlarge = new(
        "r6in.8xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi R6In12Xlarge = new(
        "r6in.12xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi R6In16Xlarge = new(
        "r6in.16xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi R6In24Xlarge = new(
        "r6in.24xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi R6In32Xlarge = new(
        "r6in.32xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi R6IdnLarge = new(
        "r6idn.large");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi R6IdnXlarge = new(
        "r6idn.xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi R6Idn2Xlarge = new(
        "r6idn.2xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi R6Idn4Xlarge = new(
        "r6idn.4xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi R6Idn8Xlarge = new(
        "r6idn.8xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi R6Idn12Xlarge = new(
        "r6idn.12xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi R6Idn16Xlarge = new(
        "r6idn.16xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi R6Idn24Xlarge = new(
        "r6idn.24xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi R6Idn32Xlarge = new(
        "r6idn.32xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi C7GMetal = new("c7g.metal");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi M7GMedium = new("m7g.medium");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi M7GLarge = new("m7g.large");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi M7GXlarge = new("m7g.xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi M7G2Xlarge = new(
        "m7g.2xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi M7G4Xlarge = new(
        "m7g.4xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi M7G8Xlarge = new(
        "m7g.8xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi M7G12Xlarge = new(
        "m7g.12xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi M7G16Xlarge = new(
        "m7g.16xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi M7GMetal = new("m7g.metal");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi R7GMedium = new("r7g.medium");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi R7GLarge = new("r7g.large");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi R7GXlarge = new("r7g.xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi R7G2Xlarge = new(
        "r7g.2xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi R7G4Xlarge = new(
        "r7g.4xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi R7G8Xlarge = new(
        "r7g.8xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi R7G12Xlarge = new(
        "r7g.12xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi R7G16Xlarge = new(
        "r7g.16xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi R7GMetal = new("r7g.metal");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi C6InMetal = new("c6in.metal");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi M6InMetal = new("m6in.metal");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi M6IdnMetal = new(
        "m6idn.metal");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi R6InMetal = new("r6in.metal");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi R6IdnMetal = new(
        "r6idn.metal");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi Inf2Xlarge = new(
        "inf2.xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi Inf28Xlarge = new(
        "inf2.8xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi Inf224Xlarge = new(
        "inf2.24xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi Inf248Xlarge = new(
        "inf2.48xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi Trn1N32Xlarge = new(
        "trn1n.32xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi I4GLarge = new("i4g.large");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi I4GXlarge = new("i4g.xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi I4G2Xlarge = new(
        "i4g.2xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi I4G4Xlarge = new(
        "i4g.4xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi I4G8Xlarge = new(
        "i4g.8xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi I4G16Xlarge = new(
        "i4g.16xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi Hpc7G4Xlarge = new(
        "hpc7g.4xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi Hpc7G8Xlarge = new(
        "hpc7g.8xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi Hpc7G16Xlarge = new(
        "hpc7g.16xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi C7GnMedium = new(
        "c7gn.medium");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi C7GnLarge = new("c7gn.large");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi C7GnXlarge = new(
        "c7gn.xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi C7Gn2Xlarge = new(
        "c7gn.2xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi C7Gn4Xlarge = new(
        "c7gn.4xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi C7Gn8Xlarge = new(
        "c7gn.8xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi C7Gn12Xlarge = new(
        "c7gn.12xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi C7Gn16Xlarge = new(
        "c7gn.16xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi P548Xlarge = new(
        "p5.48xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi M7ILarge = new("m7i.large");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi M7IXlarge = new("m7i.xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi M7I2Xlarge = new(
        "m7i.2xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi M7I4Xlarge = new(
        "m7i.4xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi M7I8Xlarge = new(
        "m7i.8xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi M7I12Xlarge = new(
        "m7i.12xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi M7I16Xlarge = new(
        "m7i.16xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi M7I24Xlarge = new(
        "m7i.24xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi M7I48Xlarge = new(
        "m7i.48xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi M7IFlexLarge = new(
        "m7i-flex.large");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi M7IFlexXlarge = new(
        "m7i-flex.xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi M7IFlex2Xlarge = new(
        "m7i-flex.2xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi M7IFlex4Xlarge = new(
        "m7i-flex.4xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi M7IFlex8Xlarge = new(
        "m7i-flex.8xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi M7AMedium = new("m7a.medium");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi M7ALarge = new("m7a.large");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi M7AXlarge = new("m7a.xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi M7A2Xlarge = new(
        "m7a.2xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi M7A4Xlarge = new(
        "m7a.4xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi M7A8Xlarge = new(
        "m7a.8xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi M7A12Xlarge = new(
        "m7a.12xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi M7A16Xlarge = new(
        "m7a.16xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi M7A24Xlarge = new(
        "m7a.24xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi M7A32Xlarge = new(
        "m7a.32xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi M7A48Xlarge = new(
        "m7a.48xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi M7AMetal48Xl = new(
        "m7a.metal-48xl");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi Hpc7A12Xlarge = new(
        "hpc7a.12xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi Hpc7A24Xlarge = new(
        "hpc7a.24xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi Hpc7A48Xlarge = new(
        "hpc7a.48xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi Hpc7A96Xlarge = new(
        "hpc7a.96xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi C7GdMedium = new(
        "c7gd.medium");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi C7GdLarge = new("c7gd.large");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi C7GdXlarge = new(
        "c7gd.xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi C7Gd2Xlarge = new(
        "c7gd.2xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi C7Gd4Xlarge = new(
        "c7gd.4xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi C7Gd8Xlarge = new(
        "c7gd.8xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi C7Gd12Xlarge = new(
        "c7gd.12xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi C7Gd16Xlarge = new(
        "c7gd.16xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi M7GdMedium = new(
        "m7gd.medium");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi M7GdLarge = new("m7gd.large");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi M7GdXlarge = new(
        "m7gd.xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi M7Gd2Xlarge = new(
        "m7gd.2xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi M7Gd4Xlarge = new(
        "m7gd.4xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi M7Gd8Xlarge = new(
        "m7gd.8xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi M7Gd12Xlarge = new(
        "m7gd.12xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi M7Gd16Xlarge = new(
        "m7gd.16xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi R7GdMedium = new(
        "r7gd.medium");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi R7GdLarge = new("r7gd.large");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi R7GdXlarge = new(
        "r7gd.xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi R7Gd2Xlarge = new(
        "r7gd.2xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi R7Gd4Xlarge = new(
        "r7gd.4xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi R7Gd8Xlarge = new(
        "r7gd.8xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi R7Gd12Xlarge = new(
        "r7gd.12xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi R7Gd16Xlarge = new(
        "r7gd.16xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi R7AMedium = new("r7a.medium");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi R7ALarge = new("r7a.large");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi R7AXlarge = new("r7a.xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi R7A2Xlarge = new(
        "r7a.2xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi R7A4Xlarge = new(
        "r7a.4xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi R7A8Xlarge = new(
        "r7a.8xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi R7A12Xlarge = new(
        "r7a.12xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi R7A16Xlarge = new(
        "r7a.16xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi R7A24Xlarge = new(
        "r7a.24xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi R7A32Xlarge = new(
        "r7a.32xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi R7A48Xlarge = new(
        "r7a.48xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi C7ILarge = new("c7i.large");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi C7IXlarge = new("c7i.xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi C7I2Xlarge = new(
        "c7i.2xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi C7I4Xlarge = new(
        "c7i.4xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi C7I8Xlarge = new(
        "c7i.8xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi C7I12Xlarge = new(
        "c7i.12xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi C7I16Xlarge = new(
        "c7i.16xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi C7I24Xlarge = new(
        "c7i.24xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi C7I48Xlarge = new(
        "c7i.48xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi Mac2M2ProMetal = new(
        "mac2-m2pro.metal");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi R7IzLarge = new("r7iz.large");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi R7IzXlarge = new(
        "r7iz.xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi R7Iz2Xlarge = new(
        "r7iz.2xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi R7Iz4Xlarge = new(
        "r7iz.4xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi R7Iz8Xlarge = new(
        "r7iz.8xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi R7Iz12Xlarge = new(
        "r7iz.12xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi R7Iz16Xlarge = new(
        "r7iz.16xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi R7Iz32Xlarge = new(
        "r7iz.32xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi C7AMedium = new("c7a.medium");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi C7ALarge = new("c7a.large");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi C7AXlarge = new("c7a.xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi C7A2Xlarge = new(
        "c7a.2xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi C7A4Xlarge = new(
        "c7a.4xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi C7A8Xlarge = new(
        "c7a.8xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi C7A12Xlarge = new(
        "c7a.12xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi C7A16Xlarge = new(
        "c7a.16xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi C7A24Xlarge = new(
        "c7a.24xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi C7A32Xlarge = new(
        "c7a.32xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi C7A48Xlarge = new(
        "c7a.48xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi C7AMetal48Xl = new(
        "c7a.metal-48xl");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi R7AMetal48Xl = new(
        "r7a.metal-48xl");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi R7ILarge = new("r7i.large");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi R7IXlarge = new("r7i.xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi R7I2Xlarge = new(
        "r7i.2xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi R7I4Xlarge = new(
        "r7i.4xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi R7I8Xlarge = new(
        "r7i.8xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi R7I12Xlarge = new(
        "r7i.12xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi R7I16Xlarge = new(
        "r7i.16xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi R7I24Xlarge = new(
        "r7i.24xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi R7I48Xlarge = new(
        "r7i.48xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi Dl2Q24Xlarge = new(
        "dl2q.24xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi Mac2M2Metal = new(
        "mac2-m2.metal");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi I4I12Xlarge = new(
        "i4i.12xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi I4I24Xlarge = new(
        "i4i.24xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi C7IMetal24Xl = new(
        "c7i.metal-24xl");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi C7IMetal48Xl = new(
        "c7i.metal-48xl");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi M7IMetal24Xl = new(
        "m7i.metal-24xl");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi M7IMetal48Xl = new(
        "m7i.metal-48xl");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi R7IMetal24Xl = new(
        "r7i.metal-24xl");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi R7IMetal48Xl = new(
        "r7i.metal-48xl");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi R7IzMetal16Xl = new(
        "r7iz.metal-16xl");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi R7IzMetal32Xl = new(
        "r7iz.metal-32xl");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi C7GdMetal = new("c7gd.metal");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi M7GdMetal = new("m7gd.metal");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi R7GdMetal = new("r7gd.metal");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi G6Xlarge = new("g6.xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi G62Xlarge = new("g6.2xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi G64Xlarge = new("g6.4xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi G68Xlarge = new("g6.8xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi G612Xlarge = new(
        "g6.12xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi G616Xlarge = new(
        "g6.16xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi G624Xlarge = new(
        "g6.24xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi G648Xlarge = new(
        "g6.48xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi Gr64Xlarge = new(
        "gr6.4xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi Gr68Xlarge = new(
        "gr6.8xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi C7IFlexLarge = new(
        "c7i-flex.large");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi C7IFlexXlarge = new(
        "c7i-flex.xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi C7IFlex2Xlarge = new(
        "c7i-flex.2xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi C7IFlex4Xlarge = new(
        "c7i-flex.4xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi C7IFlex8Xlarge = new(
        "c7i-flex.8xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi U7I12Tb224Xlarge = new(
        "u7i-12tb.224xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi U7In16Tb224Xlarge = new(
        "u7in-16tb.224xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi U7In24Tb224Xlarge = new(
        "u7in-24tb.224xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi U7In32Tb224Xlarge = new(
        "u7in-32tb.224xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi U7Ib12Tb224Xlarge = new(
        "u7ib-12tb.224xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi C7GnMetal = new("c7gn.metal");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi R8GMedium = new("r8g.medium");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi R8GLarge = new("r8g.large");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi R8GXlarge = new("r8g.xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi R8G2Xlarge = new(
        "r8g.2xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi R8G4Xlarge = new(
        "r8g.4xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi R8G8Xlarge = new(
        "r8g.8xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi R8G12Xlarge = new(
        "r8g.12xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi R8G16Xlarge = new(
        "r8g.16xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi R8G24Xlarge = new(
        "r8g.24xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi R8G48Xlarge = new(
        "r8g.48xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi R8GMetal24Xl = new(
        "r8g.metal-24xl");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi R8GMetal48Xl = new(
        "r8g.metal-48xl");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi Mac2M1UltraMetal = new(
        "mac2-m1ultra.metal");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi G6EXlarge = new("g6e.xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi G6E2Xlarge = new(
        "g6e.2xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi G6E4Xlarge = new(
        "g6e.4xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi G6E8Xlarge = new(
        "g6e.8xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi G6E12Xlarge = new(
        "g6e.12xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi G6E16Xlarge = new(
        "g6e.16xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi G6E24Xlarge = new(
        "g6e.24xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi G6E48Xlarge = new(
        "g6e.48xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi C8GMedium = new("c8g.medium");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi C8GLarge = new("c8g.large");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi C8GXlarge = new("c8g.xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi C8G2Xlarge = new(
        "c8g.2xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi C8G4Xlarge = new(
        "c8g.4xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi C8G8Xlarge = new(
        "c8g.8xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi C8G12Xlarge = new(
        "c8g.12xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi C8G16Xlarge = new(
        "c8g.16xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi C8G24Xlarge = new(
        "c8g.24xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi C8G48Xlarge = new(
        "c8g.48xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi C8GMetal24Xl = new(
        "c8g.metal-24xl");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi C8GMetal48Xl = new(
        "c8g.metal-48xl");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi M8GMedium = new("m8g.medium");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi M8GLarge = new("m8g.large");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi M8GXlarge = new("m8g.xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi M8G2Xlarge = new(
        "m8g.2xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi M8G4Xlarge = new(
        "m8g.4xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi M8G8Xlarge = new(
        "m8g.8xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi M8G12Xlarge = new(
        "m8g.12xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi M8G16Xlarge = new(
        "m8g.16xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi M8G24Xlarge = new(
        "m8g.24xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi M8G48Xlarge = new(
        "m8g.48xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi M8GMetal24Xl = new(
        "m8g.metal-24xl");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi M8GMetal48Xl = new(
        "m8g.metal-48xl");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi X8GMedium = new("x8g.medium");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi X8GLarge = new("x8g.large");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi X8GXlarge = new("x8g.xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi X8G2Xlarge = new(
        "x8g.2xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi X8G4Xlarge = new(
        "x8g.4xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi X8G8Xlarge = new(
        "x8g.8xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi X8G12Xlarge = new(
        "x8g.12xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi X8G16Xlarge = new(
        "x8g.16xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi X8G24Xlarge = new(
        "x8g.24xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi X8G48Xlarge = new(
        "x8g.48xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi X8GMetal24Xl = new(
        "x8g.metal-24xl");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi X8GMetal48Xl = new(
        "x8g.metal-48xl");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi I7IeLarge = new("i7ie.large");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi I7IeXlarge = new(
        "i7ie.xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi I7Ie2Xlarge = new(
        "i7ie.2xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi I7Ie3Xlarge = new(
        "i7ie.3xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi I7Ie6Xlarge = new(
        "i7ie.6xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi I7Ie12Xlarge = new(
        "i7ie.12xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi I7Ie18Xlarge = new(
        "i7ie.18xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi I7Ie24Xlarge = new(
        "i7ie.24xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi I7Ie48Xlarge = new(
        "i7ie.48xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi I8GLarge = new("i8g.large");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi I8GXlarge = new("i8g.xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi I8G2Xlarge = new(
        "i8g.2xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi I8G4Xlarge = new(
        "i8g.4xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi I8G8Xlarge = new(
        "i8g.8xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi I8G12Xlarge = new(
        "i8g.12xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi I8G16Xlarge = new(
        "i8g.16xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi I8G24Xlarge = new(
        "i8g.24xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi I8GMetal24Xl = new(
        "i8g.metal-24xl");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi U7I6Tb112Xlarge = new(
        "u7i-6tb.112xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi U7I8Tb112Xlarge = new(
        "u7i-8tb.112xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi U7Inh32Tb480Xlarge = new(
        "u7inh-32tb.480xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi P5E48Xlarge = new(
        "p5e.48xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi P5En48Xlarge = new(
        "p5en.48xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi F212Xlarge = new(
        "f2.12xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi F248Xlarge = new(
        "f2.48xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi Trn248Xlarge = new(
        "trn2.48xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi C7IFlex12Xlarge = new(
        "c7i-flex.12xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi C7IFlex16Xlarge = new(
        "c7i-flex.16xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi M7IFlex12Xlarge = new(
        "m7i-flex.12xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi M7IFlex16Xlarge = new(
        "m7i-flex.16xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi I7IeMetal24Xl = new(
        "i7ie.metal-24xl");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi I7IeMetal48Xl = new(
        "i7ie.metal-48xl");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi I8G48Xlarge = new(
        "i8g.48xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi C8GdMedium = new(
        "c8gd.medium");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi C8GdLarge = new("c8gd.large");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi C8GdXlarge = new(
        "c8gd.xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi C8Gd2Xlarge = new(
        "c8gd.2xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi C8Gd4Xlarge = new(
        "c8gd.4xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi C8Gd8Xlarge = new(
        "c8gd.8xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi C8Gd12Xlarge = new(
        "c8gd.12xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi C8Gd16Xlarge = new(
        "c8gd.16xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi C8Gd24Xlarge = new(
        "c8gd.24xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi C8Gd48Xlarge = new(
        "c8gd.48xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi C8GdMetal24Xl = new(
        "c8gd.metal-24xl");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi C8GdMetal48Xl = new(
        "c8gd.metal-48xl");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi I7ILarge = new("i7i.large");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi I7IXlarge = new("i7i.xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi I7I2Xlarge = new(
        "i7i.2xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi I7I4Xlarge = new(
        "i7i.4xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi I7I8Xlarge = new(
        "i7i.8xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi I7I12Xlarge = new(
        "i7i.12xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi I7I16Xlarge = new(
        "i7i.16xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi I7I24Xlarge = new(
        "i7i.24xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi I7I48Xlarge = new(
        "i7i.48xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi I7IMetal24Xl = new(
        "i7i.metal-24xl");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi I7IMetal48Xl = new(
        "i7i.metal-48xl");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi P6B20048Xlarge = new(
        "p6-b200.48xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi M8GdMedium = new(
        "m8gd.medium");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi M8GdLarge = new("m8gd.large");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi M8GdXlarge = new(
        "m8gd.xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi M8Gd2Xlarge = new(
        "m8gd.2xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi M8Gd4Xlarge = new(
        "m8gd.4xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi M8Gd8Xlarge = new(
        "m8gd.8xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi M8Gd12Xlarge = new(
        "m8gd.12xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi M8Gd16Xlarge = new(
        "m8gd.16xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi M8Gd24Xlarge = new(
        "m8gd.24xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi M8Gd48Xlarge = new(
        "m8gd.48xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi M8GdMetal24Xl = new(
        "m8gd.metal-24xl");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi M8GdMetal48Xl = new(
        "m8gd.metal-48xl");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi R8GdMedium = new(
        "r8gd.medium");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi R8GdLarge = new("r8gd.large");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi R8GdXlarge = new(
        "r8gd.xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi R8Gd2Xlarge = new(
        "r8gd.2xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi R8Gd4Xlarge = new(
        "r8gd.4xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi R8Gd8Xlarge = new(
        "r8gd.8xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi R8Gd12Xlarge = new(
        "r8gd.12xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi R8Gd16Xlarge = new(
        "r8gd.16xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi R8Gd24Xlarge = new(
        "r8gd.24xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi R8Gd48Xlarge = new(
        "r8gd.48xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi R8GdMetal24Xl = new(
        "r8gd.metal-24xl");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi R8GdMetal48Xl = new(
        "r8gd.metal-48xl");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi C8GnMedium = new(
        "c8gn.medium");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi C8GnLarge = new("c8gn.large");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi C8GnXlarge = new(
        "c8gn.xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi C8Gn2Xlarge = new(
        "c8gn.2xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi C8Gn4Xlarge = new(
        "c8gn.4xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi C8Gn8Xlarge = new(
        "c8gn.8xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi C8Gn12Xlarge = new(
        "c8gn.12xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi C8Gn16Xlarge = new(
        "c8gn.16xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi C8Gn24Xlarge = new(
        "c8gn.24xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi C8Gn48Xlarge = new(
        "c8gn.48xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi C8GnMetal24Xl = new(
        "c8gn.metal-24xl");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi C8GnMetal48Xl = new(
        "c8gn.metal-48xl");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi F26Xlarge = new("f2.6xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi P6EGb20036Xlarge = new(
        "p6e-gb200.36xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi G6FLarge = new("g6f.large");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi G6FXlarge = new("g6f.xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi G6F2Xlarge = new(
        "g6f.2xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi G6F4Xlarge = new(
        "g6f.4xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi Gr6F4Xlarge = new(
        "gr6f.4xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi P54Xlarge = new("p5.4xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi R8ILarge = new("r8i.large");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi R8IXlarge = new("r8i.xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi R8I2Xlarge = new(
        "r8i.2xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi R8I4Xlarge = new(
        "r8i.4xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi R8I8Xlarge = new(
        "r8i.8xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi R8I12Xlarge = new(
        "r8i.12xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi R8I16Xlarge = new(
        "r8i.16xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi R8I24Xlarge = new(
        "r8i.24xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi R8I32Xlarge = new(
        "r8i.32xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi R8I48Xlarge = new(
        "r8i.48xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi R8I96Xlarge = new(
        "r8i.96xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi R8IMetal48Xl = new(
        "r8i.metal-48xl");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi R8IMetal96Xl = new(
        "r8i.metal-96xl");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi R8IFlexLarge = new(
        "r8i-flex.large");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi R8IFlexXlarge = new(
        "r8i-flex.xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi R8IFlex2Xlarge = new(
        "r8i-flex.2xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi R8IFlex4Xlarge = new(
        "r8i-flex.4xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi R8IFlex8Xlarge = new(
        "r8i-flex.8xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi R8IFlex12Xlarge = new(
        "r8i-flex.12xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi R8IFlex16Xlarge = new(
        "r8i-flex.16xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi M8ILarge = new("m8i.large");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi M8IXlarge = new("m8i.xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi M8I2Xlarge = new(
        "m8i.2xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi M8I4Xlarge = new(
        "m8i.4xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi M8I8Xlarge = new(
        "m8i.8xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi M8I12Xlarge = new(
        "m8i.12xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi M8I16Xlarge = new(
        "m8i.16xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi M8I24Xlarge = new(
        "m8i.24xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi M8I32Xlarge = new(
        "m8i.32xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi M8I48Xlarge = new(
        "m8i.48xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi M8I96Xlarge = new(
        "m8i.96xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi M8IMetal48Xl = new(
        "m8i.metal-48xl");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi M8IMetal96Xl = new(
        "m8i.metal-96xl");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi M8IFlexLarge = new(
        "m8i-flex.large");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi M8IFlexXlarge = new(
        "m8i-flex.xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi M8IFlex2Xlarge = new(
        "m8i-flex.2xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi M8IFlex4Xlarge = new(
        "m8i-flex.4xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi M8IFlex8Xlarge = new(
        "m8i-flex.8xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi M8IFlex12Xlarge = new(
        "m8i-flex.12xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi M8IFlex16Xlarge = new(
        "m8i-flex.16xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi I8GeLarge = new("i8ge.large");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi I8GeXlarge = new(
        "i8ge.xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi I8Ge2Xlarge = new(
        "i8ge.2xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi I8Ge3Xlarge = new(
        "i8ge.3xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi I8Ge6Xlarge = new(
        "i8ge.6xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi I8Ge12Xlarge = new(
        "i8ge.12xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi I8Ge18Xlarge = new(
        "i8ge.18xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi I8Ge24Xlarge = new(
        "i8ge.24xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi I8Ge48Xlarge = new(
        "i8ge.48xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi I8GeMetal24Xl = new(
        "i8ge.metal-24xl");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi I8GeMetal48Xl = new(
        "i8ge.metal-48xl");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi MacM4Metal = new(
        "mac-m4.metal");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi MacM4ProMetal = new(
        "mac-m4pro.metal");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi R8GnMedium = new(
        "r8gn.medium");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi R8GnLarge = new("r8gn.large");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi R8GnXlarge = new(
        "r8gn.xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi R8Gn2Xlarge = new(
        "r8gn.2xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi R8Gn4Xlarge = new(
        "r8gn.4xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi R8Gn8Xlarge = new(
        "r8gn.8xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi R8Gn12Xlarge = new(
        "r8gn.12xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi R8Gn16Xlarge = new(
        "r8gn.16xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi R8Gn24Xlarge = new(
        "r8gn.24xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi R8Gn48Xlarge = new(
        "r8gn.48xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi R8GnMetal24Xl = new(
        "r8gn.metal-24xl");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi R8GnMetal48Xl = new(
        "r8gn.metal-48xl");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi C8ILarge = new("c8i.large");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi C8IXlarge = new("c8i.xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi C8I2Xlarge = new(
        "c8i.2xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi C8I4Xlarge = new(
        "c8i.4xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi C8I8Xlarge = new(
        "c8i.8xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi C8I12Xlarge = new(
        "c8i.12xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi C8I16Xlarge = new(
        "c8i.16xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi C8I24Xlarge = new(
        "c8i.24xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi C8I32Xlarge = new(
        "c8i.32xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi C8I48Xlarge = new(
        "c8i.48xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi C8I96Xlarge = new(
        "c8i.96xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi C8IMetal48Xl = new(
        "c8i.metal-48xl");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi C8IMetal96Xl = new(
        "c8i.metal-96xl");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi C8IFlexLarge = new(
        "c8i-flex.large");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi C8IFlexXlarge = new(
        "c8i-flex.xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi C8IFlex2Xlarge = new(
        "c8i-flex.2xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi C8IFlex4Xlarge = new(
        "c8i-flex.4xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi C8IFlex8Xlarge = new(
        "c8i-flex.8xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi C8IFlex12Xlarge = new(
        "c8i-flex.12xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi C8IFlex16Xlarge = new(
        "c8i-flex.16xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi R8GbMedium = new(
        "r8gb.medium");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi R8GbLarge = new("r8gb.large");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi R8GbXlarge = new(
        "r8gb.xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi R8Gb2Xlarge = new(
        "r8gb.2xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi R8Gb4Xlarge = new(
        "r8gb.4xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi R8Gb8Xlarge = new(
        "r8gb.8xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi R8Gb12Xlarge = new(
        "r8gb.12xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi R8Gb16Xlarge = new(
        "r8gb.16xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi R8Gb24Xlarge = new(
        "r8gb.24xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi R8GbMetal24Xl = new(
        "r8gb.metal-24xl");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi M8AMedium = new("m8a.medium");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi M8ALarge = new("m8a.large");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi M8AXlarge = new("m8a.xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi M8A2Xlarge = new(
        "m8a.2xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi M8A4Xlarge = new(
        "m8a.4xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi M8A8Xlarge = new(
        "m8a.8xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi M8A12Xlarge = new(
        "m8a.12xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi M8A16Xlarge = new(
        "m8a.16xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi M8A24Xlarge = new(
        "m8a.24xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi M8A48Xlarge = new(
        "m8a.48xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi M8AMetal24Xl = new(
        "m8a.metal-24xl");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi M8AMetal48Xl = new(
        "m8a.metal-48xl");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi Trn23Xlarge = new(
        "trn2.3xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi R8AMedium = new("r8a.medium");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi R8ALarge = new("r8a.large");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi R8AXlarge = new("r8a.xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi R8A2Xlarge = new(
        "r8a.2xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi R8A4Xlarge = new(
        "r8a.4xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi R8A8Xlarge = new(
        "r8a.8xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi R8A12Xlarge = new(
        "r8a.12xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi R8A16Xlarge = new(
        "r8a.16xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi R8A24Xlarge = new(
        "r8a.24xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi R8A48Xlarge = new(
        "r8a.48xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi R8AMetal24Xl = new(
        "r8a.metal-24xl");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi R8AMetal48Xl = new(
        "r8a.metal-48xl");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi P6B30048Xlarge = new(
        "p6-b300.48xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi C8AMedium = new("c8a.medium");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi C8ALarge = new("c8a.large");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi C8AXlarge = new("c8a.xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi C8A2Xlarge = new(
        "c8a.2xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi C8A4Xlarge = new(
        "c8a.4xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi C8A8Xlarge = new(
        "c8a.8xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi C8A12Xlarge = new(
        "c8a.12xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi C8A16Xlarge = new(
        "c8a.16xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi C8A24Xlarge = new(
        "c8a.24xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi C8A48Xlarge = new(
        "c8a.48xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi C8AMetal24Xl = new(
        "c8a.metal-24xl");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi C8AMetal48Xl = new(
        "c8a.metal-48xl");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi C8Gb12Xlarge = new(
        "c8gb.12xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi C8Gb16Xlarge = new(
        "c8gb.16xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi C8Gb24Xlarge = new(
        "c8gb.24xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi C8Gb2Xlarge = new(
        "c8gb.2xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi C8Gb4Xlarge = new(
        "c8gb.4xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi C8Gb8Xlarge = new(
        "c8gb.8xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi C8GbLarge = new("c8gb.large");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi C8GbMedium = new(
        "c8gb.medium");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi C8GbMetal24Xl = new(
        "c8gb.metal-24xl");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi C8GbXlarge = new(
        "c8gb.xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi C8Gb48Xlarge = new(
        "c8gb.48xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi C8GbMetal48Xl = new(
        "c8gb.metal-48xl");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi M8Gb12Xlarge = new(
        "m8gb.12xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi M8Gb16Xlarge = new(
        "m8gb.16xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi M8Gb24Xlarge = new(
        "m8gb.24xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi M8Gb2Xlarge = new(
        "m8gb.2xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi M8Gb4Xlarge = new(
        "m8gb.4xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi M8Gb8Xlarge = new(
        "m8gb.8xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi M8GbLarge = new("m8gb.large");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi M8GbMedium = new(
        "m8gb.medium");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi M8GbXlarge = new(
        "m8gb.xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi M8Gb48Xlarge = new(
        "m8gb.48xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi M8GbMetal24Xl = new(
        "m8gb.metal-24xl");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi M8GbMetal48Xl = new(
        "m8gb.metal-48xl");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi M8Gn12Xlarge = new(
        "m8gn.12xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi M8Gn16Xlarge = new(
        "m8gn.16xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi M8Gn24Xlarge = new(
        "m8gn.24xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi M8Gn2Xlarge = new(
        "m8gn.2xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi M8Gn48Xlarge = new(
        "m8gn.48xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi M8Gn4Xlarge = new(
        "m8gn.4xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi M8Gn8Xlarge = new(
        "m8gn.8xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi M8GnLarge = new("m8gn.large");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi M8GnMedium = new(
        "m8gn.medium");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi M8GnXlarge = new(
        "m8gn.xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi M8GnMetal24Xl = new(
        "m8gn.metal-24xl");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi M8GnMetal48Xl = new(
        "m8gn.metal-48xl");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi X8Aedz12Xlarge = new(
        "x8aedz.12xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi X8Aedz24Xlarge = new(
        "x8aedz.24xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi X8Aedz3Xlarge = new(
        "x8aedz.3xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi X8Aedz6Xlarge = new(
        "x8aedz.6xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi X8AedzLarge = new(
        "x8aedz.large");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi X8AedzMetal12Xl = new(
        "x8aedz.metal-12xl");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi X8AedzMetal24Xl = new(
        "x8aedz.metal-24xl");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi X8AedzXlarge = new(
        "x8aedz.xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi M8AznMedium = new(
        "m8azn.medium");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi M8AznLarge = new(
        "m8azn.large");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi M8AznXlarge = new(
        "m8azn.xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi M8Azn3Xlarge = new(
        "m8azn.3xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi M8Azn6Xlarge = new(
        "m8azn.6xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi M8Azn12Xlarge = new(
        "m8azn.12xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi M8Azn24Xlarge = new(
        "m8azn.24xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi M8AznMetal12Xl = new(
        "m8azn.metal-12xl");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi M8AznMetal24Xl = new(
        "m8azn.metal-24xl");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi X8ILarge = new("x8i.large");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi X8IXlarge = new("x8i.xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi X8I2Xlarge = new(
        "x8i.2xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi X8I4Xlarge = new(
        "x8i.4xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi X8I8Xlarge = new(
        "x8i.8xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi X8I12Xlarge = new(
        "x8i.12xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi X8I16Xlarge = new(
        "x8i.16xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi X8I24Xlarge = new(
        "x8i.24xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi X8I32Xlarge = new(
        "x8i.32xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi X8I48Xlarge = new(
        "x8i.48xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi X8I64Xlarge = new(
        "x8i.64xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi X8I96Xlarge = new(
        "x8i.96xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi X8IMetal48Xl = new(
        "x8i.metal-48xl");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi X8IMetal96Xl = new(
        "x8i.metal-96xl");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi MacM4MaxMetal = new(
        "mac-m4max.metal");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi G7E2Xlarge = new(
        "g7e.2xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi G7E4Xlarge = new(
        "g7e.4xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi G7E8Xlarge = new(
        "g7e.8xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi G7E12Xlarge = new(
        "g7e.12xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi G7E24Xlarge = new(
        "g7e.24xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi G7E48Xlarge = new(
        "g7e.48xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi R8IdLarge = new("r8id.large");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi R8IdXlarge = new(
        "r8id.xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi R8Id2Xlarge = new(
        "r8id.2xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi R8Id4Xlarge = new(
        "r8id.4xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi R8Id8Xlarge = new(
        "r8id.8xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi R8Id12Xlarge = new(
        "r8id.12xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi R8Id16Xlarge = new(
        "r8id.16xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi R8Id24Xlarge = new(
        "r8id.24xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi R8Id32Xlarge = new(
        "r8id.32xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi R8Id48Xlarge = new(
        "r8id.48xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi R8Id96Xlarge = new(
        "r8id.96xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi R8IdMetal48Xl = new(
        "r8id.metal-48xl");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi R8IdMetal96Xl = new(
        "r8id.metal-96xl");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi C8IdLarge = new("c8id.large");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi C8IdXlarge = new(
        "c8id.xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi C8Id2Xlarge = new(
        "c8id.2xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi C8Id4Xlarge = new(
        "c8id.4xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi C8Id8Xlarge = new(
        "c8id.8xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi C8Id12Xlarge = new(
        "c8id.12xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi C8Id16Xlarge = new(
        "c8id.16xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi C8Id24Xlarge = new(
        "c8id.24xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi C8Id32Xlarge = new(
        "c8id.32xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi C8Id48Xlarge = new(
        "c8id.48xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi C8Id96Xlarge = new(
        "c8id.96xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi C8IdMetal48Xl = new(
        "c8id.metal-48xl");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi C8IdMetal96Xl = new(
        "c8id.metal-96xl");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi M8IdLarge = new("m8id.large");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi M8IdXlarge = new(
        "m8id.xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi M8Id2Xlarge = new(
        "m8id.2xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi M8Id4Xlarge = new(
        "m8id.4xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi M8Id8Xlarge = new(
        "m8id.8xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi M8Id12Xlarge = new(
        "m8id.12xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi M8Id16Xlarge = new(
        "m8id.16xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi M8Id24Xlarge = new(
        "m8id.24xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi M8Id32Xlarge = new(
        "m8id.32xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi M8Id48Xlarge = new(
        "m8id.48xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi M8Id96Xlarge = new(
        "m8id.96xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi M8IdMetal48Xl = new(
        "m8id.metal-48xl");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi M8IdMetal96Xl = new(
        "m8id.metal-96xl");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi Hpc8A96Xlarge = new(
        "hpc8a.96xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi C8InLarge = new("c8in.large");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi C8InXlarge = new(
        "c8in.xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi C8In2Xlarge = new(
        "c8in.2xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi C8In4Xlarge = new(
        "c8in.4xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi C8In8Xlarge = new(
        "c8in.8xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi C8In12Xlarge = new(
        "c8in.12xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi C8In16Xlarge = new(
        "c8in.16xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi C8In24Xlarge = new(
        "c8in.24xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi C8In32Xlarge = new(
        "c8in.32xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi C8In48Xlarge = new(
        "c8in.48xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi C8In96Xlarge = new(
        "c8in.96xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi C8InMetal48Xl = new(
        "c8in.metal-48xl");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi C8InMetal96Xl = new(
        "c8in.metal-96xl");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi C8IbLarge = new("c8ib.large");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi C8IbXlarge = new(
        "c8ib.xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi C8Ib2Xlarge = new(
        "c8ib.2xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi C8Ib4Xlarge = new(
        "c8ib.4xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi C8Ib8Xlarge = new(
        "c8ib.8xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi C8Ib12Xlarge = new(
        "c8ib.12xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi C8Ib16Xlarge = new(
        "c8ib.16xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi C8Ib24Xlarge = new(
        "c8ib.24xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi C8Ib32Xlarge = new(
        "c8ib.32xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi C8Ib48Xlarge = new(
        "c8ib.48xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi C8Ib96Xlarge = new(
        "c8ib.96xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi C8IbMetal48Xl = new(
        "c8ib.metal-48xl");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi C8IbMetal96Xl = new(
        "c8ib.metal-96xl");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi R8InLarge = new("r8in.large");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi R8InXlarge = new(
        "r8in.xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi R8In2Xlarge = new(
        "r8in.2xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi R8In4Xlarge = new(
        "r8in.4xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi R8In8Xlarge = new(
        "r8in.8xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi R8In12Xlarge = new(
        "r8in.12xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi R8In16Xlarge = new(
        "r8in.16xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi R8In24Xlarge = new(
        "r8in.24xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi R8In32Xlarge = new(
        "r8in.32xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi R8In48Xlarge = new(
        "r8in.48xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi R8In96Xlarge = new(
        "r8in.96xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi R8IbLarge = new("r8ib.large");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi R8IbXlarge = new(
        "r8ib.xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi R8Ib2Xlarge = new(
        "r8ib.2xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi R8Ib4Xlarge = new(
        "r8ib.4xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi R8Ib8Xlarge = new(
        "r8ib.8xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi R8Ib12Xlarge = new(
        "r8ib.12xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi R8Ib16Xlarge = new(
        "r8ib.16xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi R8Ib24Xlarge = new(
        "r8ib.24xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi R8Ib32Xlarge = new(
        "r8ib.32xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi R8Ib48Xlarge = new(
        "r8ib.48xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi R8Ib96Xlarge = new(
        "r8ib.96xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi M8InLarge = new("m8in.large");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi M8InXlarge = new(
        "m8in.xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi M8In2Xlarge = new(
        "m8in.2xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi M8In4Xlarge = new(
        "m8in.4xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi M8In8Xlarge = new(
        "m8in.8xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi M8In12Xlarge = new(
        "m8in.12xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi M8In16Xlarge = new(
        "m8in.16xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi M8In24Xlarge = new(
        "m8in.24xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi M8In32Xlarge = new(
        "m8in.32xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi M8In48Xlarge = new(
        "m8in.48xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi M8In96Xlarge = new(
        "m8in.96xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi M8IbLarge = new("m8ib.large");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi M8IbXlarge = new(
        "m8ib.xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi M8Ib2Xlarge = new(
        "m8ib.2xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi M8Ib4Xlarge = new(
        "m8ib.4xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi M8Ib8Xlarge = new(
        "m8ib.8xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi M8Ib12Xlarge = new(
        "m8ib.12xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi M8Ib16Xlarge = new(
        "m8ib.16xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi M8Ib24Xlarge = new(
        "m8ib.24xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi M8Ib32Xlarge = new(
        "m8ib.32xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi M8Ib48Xlarge = new(
        "m8ib.48xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi M8Ib96Xlarge = new(
        "m8ib.96xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi M8IneLarge = new(
        "m8ine.large");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi M8IneXlarge = new(
        "m8ine.xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi M8Ine2Xlarge = new(
        "m8ine.2xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi M8Ine4Xlarge = new(
        "m8ine.4xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi M8Ine8Xlarge = new(
        "m8ine.8xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi M8Ine12Xlarge = new(
        "m8ine.12xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi C8IneLarge = new(
        "c8ine.large");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi C8IneXlarge = new(
        "c8ine.xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi C8Ine2Xlarge = new(
        "c8ine.2xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi C8Ine4Xlarge = new(
        "c8ine.4xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi C8Ine8Xlarge = new(
        "c8ine.8xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi C8Ine12Xlarge = new(
        "c8ine.12xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi M8IdnLarge = new(
        "m8idn.large");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi M8IdnXlarge = new(
        "m8idn.xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi M8Idn2Xlarge = new(
        "m8idn.2xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi M8Idn4Xlarge = new(
        "m8idn.4xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi M8Idn8Xlarge = new(
        "m8idn.8xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi M8Idn12Xlarge = new(
        "m8idn.12xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi M8Idn16Xlarge = new(
        "m8idn.16xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi M8Idn24Xlarge = new(
        "m8idn.24xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi M8Idn32Xlarge = new(
        "m8idn.32xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi M8Idn48Xlarge = new(
        "m8idn.48xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi M8Idn96Xlarge = new(
        "m8idn.96xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi R8IdnLarge = new(
        "r8idn.large");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi R8IdnXlarge = new(
        "r8idn.xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi R8Idn2Xlarge = new(
        "r8idn.2xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi R8Idn4Xlarge = new(
        "r8idn.4xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi R8Idn8Xlarge = new(
        "r8idn.8xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi R8Idn12Xlarge = new(
        "r8idn.12xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi R8Idn16Xlarge = new(
        "r8idn.16xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi R8Idn24Xlarge = new(
        "r8idn.24xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi R8Idn32Xlarge = new(
        "r8idn.32xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi R8Idn48Xlarge = new(
        "r8idn.48xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi R8Idn96Xlarge = new(
        "r8idn.96xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi M8IdbLarge = new(
        "m8idb.large");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi M8IdbXlarge = new(
        "m8idb.xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi M8Idb2Xlarge = new(
        "m8idb.2xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi M8Idb4Xlarge = new(
        "m8idb.4xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi M8Idb8Xlarge = new(
        "m8idb.8xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi M8Idb12Xlarge = new(
        "m8idb.12xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi M8Idb16Xlarge = new(
        "m8idb.16xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi M8Idb24Xlarge = new(
        "m8idb.24xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi M8Idb32Xlarge = new(
        "m8idb.32xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi M8Idb48Xlarge = new(
        "m8idb.48xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi M8Idb96Xlarge = new(
        "m8idb.96xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi R8IdbLarge = new(
        "r8idb.large");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi R8IdbXlarge = new(
        "r8idb.xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi R8Idb2Xlarge = new(
        "r8idb.2xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi R8Idb4Xlarge = new(
        "r8idb.4xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi R8Idb8Xlarge = new(
        "r8idb.8xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi R8Idb12Xlarge = new(
        "r8idb.12xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi R8Idb16Xlarge = new(
        "r8idb.16xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi R8Idb24Xlarge = new(
        "r8idb.24xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi R8Idb32Xlarge = new(
        "r8idb.32xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi R8Idb48Xlarge = new(
        "r8idb.48xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi R8Idb96Xlarge = new(
        "r8idb.96xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi MacM3UltraMetal = new(
        "mac-m3ultra.metal");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi M9GLarge = new("m9g.large");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi M9GXlarge = new("m9g.xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi M9G2Xlarge = new(
        "m9g.2xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi M9G4Xlarge = new(
        "m9g.4xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi M9G8Xlarge = new(
        "m9g.8xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi M9G12Xlarge = new(
        "m9g.12xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi M9G16Xlarge = new(
        "m9g.16xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi M9G24Xlarge = new(
        "m9g.24xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi M9G48Xlarge = new(
        "m9g.48xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi M9GMetal24Xl = new(
        "m9g.metal-24xl");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi M9GMetal48Xl = new(
        "m9g.metal-48xl");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi M9GdLarge = new("m9gd.large");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi M9GdXlarge = new(
        "m9gd.xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi M9Gd2Xlarge = new(
        "m9gd.2xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi M9Gd4Xlarge = new(
        "m9gd.4xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi M9Gd8Xlarge = new(
        "m9gd.8xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi M9Gd12Xlarge = new(
        "m9gd.12xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi M9Gd16Xlarge = new(
        "m9gd.16xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi M9Gd24Xlarge = new(
        "m9gd.24xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi M9Gd48Xlarge = new(
        "m9gd.48xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi M9GdMetal24Xl = new(
        "m9gd.metal-24xl");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi M9GdMetal48Xl = new(
        "m9gd.metal-48xl");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi R8InMetal48Xl = new(
        "r8in.metal-48xl");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi R8InMetal96Xl = new(
        "r8in.metal-96xl");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi R8IbMetal48Xl = new(
        "r8ib.metal-48xl");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi R8IbMetal96Xl = new(
        "r8ib.metal-96xl");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi R8IdnMetal48Xl = new(
        "r8idn.metal-48xl");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi R8IdnMetal96Xl = new(
        "r8idn.metal-96xl");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi R8IdbMetal48Xl = new(
        "r8idb.metal-48xl");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi R8IdbMetal96Xl = new(
        "r8idb.metal-96xl");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi M8InMetal48Xl = new(
        "m8in.metal-48xl");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi M8InMetal96Xl = new(
        "m8in.metal-96xl");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi M8IbMetal48Xl = new(
        "m8ib.metal-48xl");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi M8IbMetal96Xl = new(
        "m8ib.metal-96xl");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi M8IdnMetal48Xl = new(
        "m8idn.metal-48xl");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi M8IdnMetal96Xl = new(
        "m8idn.metal-96xl");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi M8IdbMetal48Xl = new(
        "m8idb.metal-48xl");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi M8IdbMetal96Xl = new(
        "m8idb.metal-96xl");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi G72Xlarge = new("g7.2xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi G74Xlarge = new("g7.4xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi G78Xlarge = new("g7.8xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi G712Xlarge = new(
        "g7.12xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi G724Xlarge = new(
        "g7.24xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi G748Xlarge = new(
        "g7.48xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi C9GMedium = new("c9g.medium");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi C9GLarge = new("c9g.large");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi C9GXlarge = new("c9g.xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi C9G2Xlarge = new(
        "c9g.2xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi C9G4Xlarge = new(
        "c9g.4xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi C9G8Xlarge = new(
        "c9g.8xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi C9G12Xlarge = new(
        "c9g.12xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi C9G16Xlarge = new(
        "c9g.16xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi C9G24Xlarge = new(
        "c9g.24xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi C9G48Xlarge = new(
        "c9g.48xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi C9GMetal48Xl = new(
        "c9g.metal-48xl");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi C9GdMedium = new(
        "c9gd.medium");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi C9GdLarge = new("c9gd.large");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi C9GdXlarge = new(
        "c9gd.xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi C9Gd2Xlarge = new(
        "c9gd.2xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi C9Gd4Xlarge = new(
        "c9gd.4xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi C9Gd8Xlarge = new(
        "c9gd.8xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi C9Gd12Xlarge = new(
        "c9gd.12xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi C9Gd16Xlarge = new(
        "c9gd.16xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi C9Gd24Xlarge = new(
        "c9gd.24xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi C9Gd48Xlarge = new(
        "c9gd.48xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi C9GdMetal48Xl = new(
        "c9gd.metal-48xl");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi R9GMedium = new("r9g.medium");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi R9GLarge = new("r9g.large");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi R9GXlarge = new("r9g.xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi R9G2Xlarge = new(
        "r9g.2xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi R9G4Xlarge = new(
        "r9g.4xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi R9G8Xlarge = new(
        "r9g.8xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi R9G12Xlarge = new(
        "r9g.12xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi R9G16Xlarge = new(
        "r9g.16xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi R9G24Xlarge = new(
        "r9g.24xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi R9G48Xlarge = new(
        "r9g.48xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi R9GMetal48Xl = new(
        "r9g.metal-48xl");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi R9GdMedium = new(
        "r9gd.medium");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi R9GdLarge = new("r9gd.large");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi R9GdXlarge = new(
        "r9gd.xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi R9Gd2Xlarge = new(
        "r9gd.2xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi R9Gd4Xlarge = new(
        "r9gd.4xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi R9Gd8Xlarge = new(
        "r9gd.8xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi R9Gd12Xlarge = new(
        "r9gd.12xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi R9Gd16Xlarge = new(
        "r9gd.16xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi R9Gd24Xlarge = new(
        "r9gd.24xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi R9Gd48Xlarge = new(
        "r9gd.48xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi R9GdMetal48Xl = new(
        "r9gd.metal-48xl");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi M9GMedium = new("m9g.medium");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi T8INano = new("t8i.nano");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi T8IMicro = new("t8i.micro");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi T8ISmall = new("t8i.small");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi T8IMedium = new("t8i.medium");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi I8GMetal48Xl = new(
        "i8g.metal-48xl");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi R8Gb48Xlarge = new(
        "r8gb.48xlarge");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi R8GbMetal48Xl = new(
        "r8gb.metal-48xl");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi M9GdMedium = new(
        "m9gd.medium");

    public static readonly InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi Trn2U48Xlarge = new(
        "trn2u.48xlarge");

    public TResult Match<TResult>(Func<TResult> onA1Medium,
        Func<TResult> onA1Large,
        Func<TResult> onA1Xlarge,
        Func<TResult> onA12Xlarge,
        Func<TResult> onA14Xlarge,
        Func<TResult> onA1Metal,
        Func<TResult> onC1Medium,
        Func<TResult> onC1Xlarge,
        Func<TResult> onC3Large,
        Func<TResult> onC3Xlarge,
        Func<TResult> onC32Xlarge,
        Func<TResult> onC34Xlarge,
        Func<TResult> onC38Xlarge,
        Func<TResult> onC4Large,
        Func<TResult> onC4Xlarge,
        Func<TResult> onC42Xlarge,
        Func<TResult> onC44Xlarge,
        Func<TResult> onC48Xlarge,
        Func<TResult> onC5Large,
        Func<TResult> onC5Xlarge,
        Func<TResult> onC52Xlarge,
        Func<TResult> onC54Xlarge,
        Func<TResult> onC59Xlarge,
        Func<TResult> onC512Xlarge,
        Func<TResult> onC518Xlarge,
        Func<TResult> onC524Xlarge,
        Func<TResult> onC5Metal,
        Func<TResult> onC5ALarge,
        Func<TResult> onC5AXlarge,
        Func<TResult> onC5A2Xlarge,
        Func<TResult> onC5A4Xlarge,
        Func<TResult> onC5A8Xlarge,
        Func<TResult> onC5A12Xlarge,
        Func<TResult> onC5A16Xlarge,
        Func<TResult> onC5A24Xlarge,
        Func<TResult> onC5AdLarge,
        Func<TResult> onC5AdXlarge,
        Func<TResult> onC5Ad2Xlarge,
        Func<TResult> onC5Ad4Xlarge,
        Func<TResult> onC5Ad8Xlarge,
        Func<TResult> onC5Ad12Xlarge,
        Func<TResult> onC5Ad16Xlarge,
        Func<TResult> onC5Ad24Xlarge,
        Func<TResult> onC5DLarge,
        Func<TResult> onC5DXlarge,
        Func<TResult> onC5D2Xlarge,
        Func<TResult> onC5D4Xlarge,
        Func<TResult> onC5D9Xlarge,
        Func<TResult> onC5D12Xlarge,
        Func<TResult> onC5D18Xlarge,
        Func<TResult> onC5D24Xlarge,
        Func<TResult> onC5DMetal,
        Func<TResult> onC5NLarge,
        Func<TResult> onC5NXlarge,
        Func<TResult> onC5N2Xlarge,
        Func<TResult> onC5N4Xlarge,
        Func<TResult> onC5N9Xlarge,
        Func<TResult> onC5N18Xlarge,
        Func<TResult> onC5NMetal,
        Func<TResult> onC6GMedium,
        Func<TResult> onC6GLarge,
        Func<TResult> onC6GXlarge,
        Func<TResult> onC6G2Xlarge,
        Func<TResult> onC6G4Xlarge,
        Func<TResult> onC6G8Xlarge,
        Func<TResult> onC6G12Xlarge,
        Func<TResult> onC6G16Xlarge,
        Func<TResult> onC6GMetal,
        Func<TResult> onC6GdMedium,
        Func<TResult> onC6GdLarge,
        Func<TResult> onC6GdXlarge,
        Func<TResult> onC6Gd2Xlarge,
        Func<TResult> onC6Gd4Xlarge,
        Func<TResult> onC6Gd8Xlarge,
        Func<TResult> onC6Gd12Xlarge,
        Func<TResult> onC6Gd16Xlarge,
        Func<TResult> onC6GdMetal,
        Func<TResult> onC6GnMedium,
        Func<TResult> onC6GnLarge,
        Func<TResult> onC6GnXlarge,
        Func<TResult> onC6Gn2Xlarge,
        Func<TResult> onC6Gn4Xlarge,
        Func<TResult> onC6Gn8Xlarge,
        Func<TResult> onC6Gn12Xlarge,
        Func<TResult> onC6Gn16Xlarge,
        Func<TResult> onC6ILarge,
        Func<TResult> onC6IXlarge,
        Func<TResult> onC6I2Xlarge,
        Func<TResult> onC6I4Xlarge,
        Func<TResult> onC6I8Xlarge,
        Func<TResult> onC6I12Xlarge,
        Func<TResult> onC6I16Xlarge,
        Func<TResult> onC6I24Xlarge,
        Func<TResult> onC6I32Xlarge,
        Func<TResult> onC6IMetal,
        Func<TResult> onCc14Xlarge,
        Func<TResult> onCc28Xlarge,
        Func<TResult> onCg14Xlarge,
        Func<TResult> onCr18Xlarge,
        Func<TResult> onD2Xlarge,
        Func<TResult> onD22Xlarge,
        Func<TResult> onD24Xlarge,
        Func<TResult> onD28Xlarge,
        Func<TResult> onD3Xlarge,
        Func<TResult> onD32Xlarge,
        Func<TResult> onD34Xlarge,
        Func<TResult> onD38Xlarge,
        Func<TResult> onD3EnXlarge,
        Func<TResult> onD3En2Xlarge,
        Func<TResult> onD3En4Xlarge,
        Func<TResult> onD3En6Xlarge,
        Func<TResult> onD3En8Xlarge,
        Func<TResult> onD3En12Xlarge,
        Func<TResult> onDl124Xlarge,
        Func<TResult> onF12Xlarge,
        Func<TResult> onF14Xlarge,
        Func<TResult> onF116Xlarge,
        Func<TResult> onG22Xlarge,
        Func<TResult> onG28Xlarge,
        Func<TResult> onG34Xlarge,
        Func<TResult> onG38Xlarge,
        Func<TResult> onG316Xlarge,
        Func<TResult> onG3SXlarge,
        Func<TResult> onG4AdXlarge,
        Func<TResult> onG4Ad2Xlarge,
        Func<TResult> onG4Ad4Xlarge,
        Func<TResult> onG4Ad8Xlarge,
        Func<TResult> onG4Ad16Xlarge,
        Func<TResult> onG4DnXlarge,
        Func<TResult> onG4Dn2Xlarge,
        Func<TResult> onG4Dn4Xlarge,
        Func<TResult> onG4Dn8Xlarge,
        Func<TResult> onG4Dn12Xlarge,
        Func<TResult> onG4Dn16Xlarge,
        Func<TResult> onG4DnMetal,
        Func<TResult> onG5Xlarge,
        Func<TResult> onG52Xlarge,
        Func<TResult> onG54Xlarge,
        Func<TResult> onG58Xlarge,
        Func<TResult> onG512Xlarge,
        Func<TResult> onG516Xlarge,
        Func<TResult> onG524Xlarge,
        Func<TResult> onG548Xlarge,
        Func<TResult> onG5GXlarge,
        Func<TResult> onG5G2Xlarge,
        Func<TResult> onG5G4Xlarge,
        Func<TResult> onG5G8Xlarge,
        Func<TResult> onG5G16Xlarge,
        Func<TResult> onG5GMetal,
        Func<TResult> onHi14Xlarge,
        Func<TResult> onHpc6A48Xlarge,
        Func<TResult> onHs18Xlarge,
        Func<TResult> onH12Xlarge,
        Func<TResult> onH14Xlarge,
        Func<TResult> onH18Xlarge,
        Func<TResult> onH116Xlarge,
        Func<TResult> onI2Xlarge,
        Func<TResult> onI22Xlarge,
        Func<TResult> onI24Xlarge,
        Func<TResult> onI28Xlarge,
        Func<TResult> onI3Large,
        Func<TResult> onI3Xlarge,
        Func<TResult> onI32Xlarge,
        Func<TResult> onI34Xlarge,
        Func<TResult> onI38Xlarge,
        Func<TResult> onI316Xlarge,
        Func<TResult> onI3Metal,
        Func<TResult> onI3EnLarge,
        Func<TResult> onI3EnXlarge,
        Func<TResult> onI3En2Xlarge,
        Func<TResult> onI3En3Xlarge,
        Func<TResult> onI3En6Xlarge,
        Func<TResult> onI3En12Xlarge,
        Func<TResult> onI3En24Xlarge,
        Func<TResult> onI3EnMetal,
        Func<TResult> onIm4GnLarge,
        Func<TResult> onIm4GnXlarge,
        Func<TResult> onIm4Gn2Xlarge,
        Func<TResult> onIm4Gn4Xlarge,
        Func<TResult> onIm4Gn8Xlarge,
        Func<TResult> onIm4Gn16Xlarge,
        Func<TResult> onInf1Xlarge,
        Func<TResult> onInf12Xlarge,
        Func<TResult> onInf16Xlarge,
        Func<TResult> onInf124Xlarge,
        Func<TResult> onIs4GenMedium,
        Func<TResult> onIs4GenLarge,
        Func<TResult> onIs4GenXlarge,
        Func<TResult> onIs4Gen2Xlarge,
        Func<TResult> onIs4Gen4Xlarge,
        Func<TResult> onIs4Gen8Xlarge,
        Func<TResult> onM1Small,
        Func<TResult> onM1Medium,
        Func<TResult> onM1Large,
        Func<TResult> onM1Xlarge,
        Func<TResult> onM2Xlarge,
        Func<TResult> onM22Xlarge,
        Func<TResult> onM24Xlarge,
        Func<TResult> onM3Medium,
        Func<TResult> onM3Large,
        Func<TResult> onM3Xlarge,
        Func<TResult> onM32Xlarge,
        Func<TResult> onM4Large,
        Func<TResult> onM4Xlarge,
        Func<TResult> onM42Xlarge,
        Func<TResult> onM44Xlarge,
        Func<TResult> onM410Xlarge,
        Func<TResult> onM416Xlarge,
        Func<TResult> onM5Large,
        Func<TResult> onM5Xlarge,
        Func<TResult> onM52Xlarge,
        Func<TResult> onM54Xlarge,
        Func<TResult> onM58Xlarge,
        Func<TResult> onM512Xlarge,
        Func<TResult> onM516Xlarge,
        Func<TResult> onM524Xlarge,
        Func<TResult> onM5Metal,
        Func<TResult> onM5ALarge,
        Func<TResult> onM5AXlarge,
        Func<TResult> onM5A2Xlarge,
        Func<TResult> onM5A4Xlarge,
        Func<TResult> onM5A8Xlarge,
        Func<TResult> onM5A12Xlarge,
        Func<TResult> onM5A16Xlarge,
        Func<TResult> onM5A24Xlarge,
        Func<TResult> onM5AdLarge,
        Func<TResult> onM5AdXlarge,
        Func<TResult> onM5Ad2Xlarge,
        Func<TResult> onM5Ad4Xlarge,
        Func<TResult> onM5Ad8Xlarge,
        Func<TResult> onM5Ad12Xlarge,
        Func<TResult> onM5Ad16Xlarge,
        Func<TResult> onM5Ad24Xlarge,
        Func<TResult> onM5DLarge,
        Func<TResult> onM5DXlarge,
        Func<TResult> onM5D2Xlarge,
        Func<TResult> onM5D4Xlarge,
        Func<TResult> onM5D8Xlarge,
        Func<TResult> onM5D12Xlarge,
        Func<TResult> onM5D16Xlarge,
        Func<TResult> onM5D24Xlarge,
        Func<TResult> onM5DMetal,
        Func<TResult> onM5DnLarge,
        Func<TResult> onM5DnXlarge,
        Func<TResult> onM5Dn2Xlarge,
        Func<TResult> onM5Dn4Xlarge,
        Func<TResult> onM5Dn8Xlarge,
        Func<TResult> onM5Dn12Xlarge,
        Func<TResult> onM5Dn16Xlarge,
        Func<TResult> onM5Dn24Xlarge,
        Func<TResult> onM5DnMetal,
        Func<TResult> onM5NLarge,
        Func<TResult> onM5NXlarge,
        Func<TResult> onM5N2Xlarge,
        Func<TResult> onM5N4Xlarge,
        Func<TResult> onM5N8Xlarge,
        Func<TResult> onM5N12Xlarge,
        Func<TResult> onM5N16Xlarge,
        Func<TResult> onM5N24Xlarge,
        Func<TResult> onM5NMetal,
        Func<TResult> onM5ZnLarge,
        Func<TResult> onM5ZnXlarge,
        Func<TResult> onM5Zn2Xlarge,
        Func<TResult> onM5Zn3Xlarge,
        Func<TResult> onM5Zn6Xlarge,
        Func<TResult> onM5Zn12Xlarge,
        Func<TResult> onM5ZnMetal,
        Func<TResult> onM6ALarge,
        Func<TResult> onM6AXlarge,
        Func<TResult> onM6A2Xlarge,
        Func<TResult> onM6A4Xlarge,
        Func<TResult> onM6A8Xlarge,
        Func<TResult> onM6A12Xlarge,
        Func<TResult> onM6A16Xlarge,
        Func<TResult> onM6A24Xlarge,
        Func<TResult> onM6A32Xlarge,
        Func<TResult> onM6A48Xlarge,
        Func<TResult> onM6GMetal,
        Func<TResult> onM6GMedium,
        Func<TResult> onM6GLarge,
        Func<TResult> onM6GXlarge,
        Func<TResult> onM6G2Xlarge,
        Func<TResult> onM6G4Xlarge,
        Func<TResult> onM6G8Xlarge,
        Func<TResult> onM6G12Xlarge,
        Func<TResult> onM6G16Xlarge,
        Func<TResult> onM6GdMetal,
        Func<TResult> onM6GdMedium,
        Func<TResult> onM6GdLarge,
        Func<TResult> onM6GdXlarge,
        Func<TResult> onM6Gd2Xlarge,
        Func<TResult> onM6Gd4Xlarge,
        Func<TResult> onM6Gd8Xlarge,
        Func<TResult> onM6Gd12Xlarge,
        Func<TResult> onM6Gd16Xlarge,
        Func<TResult> onM6ILarge,
        Func<TResult> onM6IXlarge,
        Func<TResult> onM6I2Xlarge,
        Func<TResult> onM6I4Xlarge,
        Func<TResult> onM6I8Xlarge,
        Func<TResult> onM6I12Xlarge,
        Func<TResult> onM6I16Xlarge,
        Func<TResult> onM6I24Xlarge,
        Func<TResult> onM6I32Xlarge,
        Func<TResult> onM6IMetal,
        Func<TResult> onMac1Metal,
        Func<TResult> onP2Xlarge,
        Func<TResult> onP28Xlarge,
        Func<TResult> onP216Xlarge,
        Func<TResult> onP32Xlarge,
        Func<TResult> onP38Xlarge,
        Func<TResult> onP316Xlarge,
        Func<TResult> onP3Dn24Xlarge,
        Func<TResult> onP4D24Xlarge,
        Func<TResult> onR3Large,
        Func<TResult> onR3Xlarge,
        Func<TResult> onR32Xlarge,
        Func<TResult> onR34Xlarge,
        Func<TResult> onR38Xlarge,
        Func<TResult> onR4Large,
        Func<TResult> onR4Xlarge,
        Func<TResult> onR42Xlarge,
        Func<TResult> onR44Xlarge,
        Func<TResult> onR48Xlarge,
        Func<TResult> onR416Xlarge,
        Func<TResult> onR5Large,
        Func<TResult> onR5Xlarge,
        Func<TResult> onR52Xlarge,
        Func<TResult> onR54Xlarge,
        Func<TResult> onR58Xlarge,
        Func<TResult> onR512Xlarge,
        Func<TResult> onR516Xlarge,
        Func<TResult> onR524Xlarge,
        Func<TResult> onR5Metal,
        Func<TResult> onR5ALarge,
        Func<TResult> onR5AXlarge,
        Func<TResult> onR5A2Xlarge,
        Func<TResult> onR5A4Xlarge,
        Func<TResult> onR5A8Xlarge,
        Func<TResult> onR5A12Xlarge,
        Func<TResult> onR5A16Xlarge,
        Func<TResult> onR5A24Xlarge,
        Func<TResult> onR5AdLarge,
        Func<TResult> onR5AdXlarge,
        Func<TResult> onR5Ad2Xlarge,
        Func<TResult> onR5Ad4Xlarge,
        Func<TResult> onR5Ad8Xlarge,
        Func<TResult> onR5Ad12Xlarge,
        Func<TResult> onR5Ad16Xlarge,
        Func<TResult> onR5Ad24Xlarge,
        Func<TResult> onR5BLarge,
        Func<TResult> onR5BXlarge,
        Func<TResult> onR5B2Xlarge,
        Func<TResult> onR5B4Xlarge,
        Func<TResult> onR5B8Xlarge,
        Func<TResult> onR5B12Xlarge,
        Func<TResult> onR5B16Xlarge,
        Func<TResult> onR5B24Xlarge,
        Func<TResult> onR5BMetal,
        Func<TResult> onR5DLarge,
        Func<TResult> onR5DXlarge,
        Func<TResult> onR5D2Xlarge,
        Func<TResult> onR5D4Xlarge,
        Func<TResult> onR5D8Xlarge,
        Func<TResult> onR5D12Xlarge,
        Func<TResult> onR5D16Xlarge,
        Func<TResult> onR5D24Xlarge,
        Func<TResult> onR5DMetal,
        Func<TResult> onR5DnLarge,
        Func<TResult> onR5DnXlarge,
        Func<TResult> onR5Dn2Xlarge,
        Func<TResult> onR5Dn4Xlarge,
        Func<TResult> onR5Dn8Xlarge,
        Func<TResult> onR5Dn12Xlarge,
        Func<TResult> onR5Dn16Xlarge,
        Func<TResult> onR5Dn24Xlarge,
        Func<TResult> onR5DnMetal,
        Func<TResult> onR5NLarge,
        Func<TResult> onR5NXlarge,
        Func<TResult> onR5N2Xlarge,
        Func<TResult> onR5N4Xlarge,
        Func<TResult> onR5N8Xlarge,
        Func<TResult> onR5N12Xlarge,
        Func<TResult> onR5N16Xlarge,
        Func<TResult> onR5N24Xlarge,
        Func<TResult> onR5NMetal,
        Func<TResult> onR6GMedium,
        Func<TResult> onR6GLarge,
        Func<TResult> onR6GXlarge,
        Func<TResult> onR6G2Xlarge,
        Func<TResult> onR6G4Xlarge,
        Func<TResult> onR6G8Xlarge,
        Func<TResult> onR6G12Xlarge,
        Func<TResult> onR6G16Xlarge,
        Func<TResult> onR6GMetal,
        Func<TResult> onR6GdMedium,
        Func<TResult> onR6GdLarge,
        Func<TResult> onR6GdXlarge,
        Func<TResult> onR6Gd2Xlarge,
        Func<TResult> onR6Gd4Xlarge,
        Func<TResult> onR6Gd8Xlarge,
        Func<TResult> onR6Gd12Xlarge,
        Func<TResult> onR6Gd16Xlarge,
        Func<TResult> onR6GdMetal,
        Func<TResult> onR6ILarge,
        Func<TResult> onR6IXlarge,
        Func<TResult> onR6I2Xlarge,
        Func<TResult> onR6I4Xlarge,
        Func<TResult> onR6I8Xlarge,
        Func<TResult> onR6I12Xlarge,
        Func<TResult> onR6I16Xlarge,
        Func<TResult> onR6I24Xlarge,
        Func<TResult> onR6I32Xlarge,
        Func<TResult> onR6IMetal,
        Func<TResult> onT1Micro,
        Func<TResult> onT2Nano,
        Func<TResult> onT2Micro,
        Func<TResult> onT2Small,
        Func<TResult> onT2Medium,
        Func<TResult> onT2Large,
        Func<TResult> onT2Xlarge,
        Func<TResult> onT22Xlarge,
        Func<TResult> onT3Nano,
        Func<TResult> onT3Micro,
        Func<TResult> onT3Small,
        Func<TResult> onT3Medium,
        Func<TResult> onT3Large,
        Func<TResult> onT3Xlarge,
        Func<TResult> onT32Xlarge,
        Func<TResult> onT3ANano,
        Func<TResult> onT3AMicro,
        Func<TResult> onT3ASmall,
        Func<TResult> onT3AMedium,
        Func<TResult> onT3ALarge,
        Func<TResult> onT3AXlarge,
        Func<TResult> onT3A2Xlarge,
        Func<TResult> onT4GNano,
        Func<TResult> onT4GMicro,
        Func<TResult> onT4GSmall,
        Func<TResult> onT4GMedium,
        Func<TResult> onT4GLarge,
        Func<TResult> onT4GXlarge,
        Func<TResult> onT4G2Xlarge,
        Func<TResult> onU6Tb156Xlarge,
        Func<TResult> onU6Tb1112Xlarge,
        Func<TResult> onU9Tb1112Xlarge,
        Func<TResult> onU12Tb1112Xlarge,
        Func<TResult> onU6Tb1Metal,
        Func<TResult> onU9Tb1Metal,
        Func<TResult> onU12Tb1Metal,
        Func<TResult> onU18Tb1Metal,
        Func<TResult> onU24Tb1Metal,
        Func<TResult> onVt13Xlarge,
        Func<TResult> onVt16Xlarge,
        Func<TResult> onVt124Xlarge,
        Func<TResult> onX116Xlarge,
        Func<TResult> onX132Xlarge,
        Func<TResult> onX1EXlarge,
        Func<TResult> onX1E2Xlarge,
        Func<TResult> onX1E4Xlarge,
        Func<TResult> onX1E8Xlarge,
        Func<TResult> onX1E16Xlarge,
        Func<TResult> onX1E32Xlarge,
        Func<TResult> onX2Iezn2Xlarge,
        Func<TResult> onX2Iezn4Xlarge,
        Func<TResult> onX2Iezn6Xlarge,
        Func<TResult> onX2Iezn8Xlarge,
        Func<TResult> onX2Iezn12Xlarge,
        Func<TResult> onX2IeznMetal,
        Func<TResult> onX2GdMedium,
        Func<TResult> onX2GdLarge,
        Func<TResult> onX2GdXlarge,
        Func<TResult> onX2Gd2Xlarge,
        Func<TResult> onX2Gd4Xlarge,
        Func<TResult> onX2Gd8Xlarge,
        Func<TResult> onX2Gd12Xlarge,
        Func<TResult> onX2Gd16Xlarge,
        Func<TResult> onX2GdMetal,
        Func<TResult> onZ1DLarge,
        Func<TResult> onZ1DXlarge,
        Func<TResult> onZ1D2Xlarge,
        Func<TResult> onZ1D3Xlarge,
        Func<TResult> onZ1D6Xlarge,
        Func<TResult> onZ1D12Xlarge,
        Func<TResult> onZ1DMetal,
        Func<TResult> onX2Idn16Xlarge,
        Func<TResult> onX2Idn24Xlarge,
        Func<TResult> onX2Idn32Xlarge,
        Func<TResult> onX2IednXlarge,
        Func<TResult> onX2Iedn2Xlarge,
        Func<TResult> onX2Iedn4Xlarge,
        Func<TResult> onX2Iedn8Xlarge,
        Func<TResult> onX2Iedn16Xlarge,
        Func<TResult> onX2Iedn24Xlarge,
        Func<TResult> onX2Iedn32Xlarge,
        Func<TResult> onC6ALarge,
        Func<TResult> onC6AXlarge,
        Func<TResult> onC6A2Xlarge,
        Func<TResult> onC6A4Xlarge,
        Func<TResult> onC6A8Xlarge,
        Func<TResult> onC6A12Xlarge,
        Func<TResult> onC6A16Xlarge,
        Func<TResult> onC6A24Xlarge,
        Func<TResult> onC6A32Xlarge,
        Func<TResult> onC6A48Xlarge,
        Func<TResult> onC6AMetal,
        Func<TResult> onM6AMetal,
        Func<TResult> onI4ILarge,
        Func<TResult> onI4IXlarge,
        Func<TResult> onI4I2Xlarge,
        Func<TResult> onI4I4Xlarge,
        Func<TResult> onI4I8Xlarge,
        Func<TResult> onI4I16Xlarge,
        Func<TResult> onI4I32Xlarge,
        Func<TResult> onI4IMetal,
        Func<TResult> onX2IdnMetal,
        Func<TResult> onX2IednMetal,
        Func<TResult> onC7GMedium,
        Func<TResult> onC7GLarge,
        Func<TResult> onC7GXlarge,
        Func<TResult> onC7G2Xlarge,
        Func<TResult> onC7G4Xlarge,
        Func<TResult> onC7G8Xlarge,
        Func<TResult> onC7G12Xlarge,
        Func<TResult> onC7G16Xlarge,
        Func<TResult> onMac2Metal,
        Func<TResult> onC6IdLarge,
        Func<TResult> onC6IdXlarge,
        Func<TResult> onC6Id2Xlarge,
        Func<TResult> onC6Id4Xlarge,
        Func<TResult> onC6Id8Xlarge,
        Func<TResult> onC6Id12Xlarge,
        Func<TResult> onC6Id16Xlarge,
        Func<TResult> onC6Id24Xlarge,
        Func<TResult> onC6Id32Xlarge,
        Func<TResult> onC6IdMetal,
        Func<TResult> onM6IdLarge,
        Func<TResult> onM6IdXlarge,
        Func<TResult> onM6Id2Xlarge,
        Func<TResult> onM6Id4Xlarge,
        Func<TResult> onM6Id8Xlarge,
        Func<TResult> onM6Id12Xlarge,
        Func<TResult> onM6Id16Xlarge,
        Func<TResult> onM6Id24Xlarge,
        Func<TResult> onM6Id32Xlarge,
        Func<TResult> onM6IdMetal,
        Func<TResult> onR6IdLarge,
        Func<TResult> onR6IdXlarge,
        Func<TResult> onR6Id2Xlarge,
        Func<TResult> onR6Id4Xlarge,
        Func<TResult> onR6Id8Xlarge,
        Func<TResult> onR6Id12Xlarge,
        Func<TResult> onR6Id16Xlarge,
        Func<TResult> onR6Id24Xlarge,
        Func<TResult> onR6Id32Xlarge,
        Func<TResult> onR6IdMetal,
        Func<TResult> onR6ALarge,
        Func<TResult> onR6AXlarge,
        Func<TResult> onR6A2Xlarge,
        Func<TResult> onR6A4Xlarge,
        Func<TResult> onR6A8Xlarge,
        Func<TResult> onR6A12Xlarge,
        Func<TResult> onR6A16Xlarge,
        Func<TResult> onR6A24Xlarge,
        Func<TResult> onR6A32Xlarge,
        Func<TResult> onR6A48Xlarge,
        Func<TResult> onR6AMetal,
        Func<TResult> onP4De24Xlarge,
        Func<TResult> onU3Tb156Xlarge,
        Func<TResult> onU18Tb1112Xlarge,
        Func<TResult> onU24Tb1112Xlarge,
        Func<TResult> onTrn12Xlarge,
        Func<TResult> onTrn132Xlarge,
        Func<TResult> onHpc6Id32Xlarge,
        Func<TResult> onC6InLarge,
        Func<TResult> onC6InXlarge,
        Func<TResult> onC6In2Xlarge,
        Func<TResult> onC6In4Xlarge,
        Func<TResult> onC6In8Xlarge,
        Func<TResult> onC6In12Xlarge,
        Func<TResult> onC6In16Xlarge,
        Func<TResult> onC6In24Xlarge,
        Func<TResult> onC6In32Xlarge,
        Func<TResult> onM6InLarge,
        Func<TResult> onM6InXlarge,
        Func<TResult> onM6In2Xlarge,
        Func<TResult> onM6In4Xlarge,
        Func<TResult> onM6In8Xlarge,
        Func<TResult> onM6In12Xlarge,
        Func<TResult> onM6In16Xlarge,
        Func<TResult> onM6In24Xlarge,
        Func<TResult> onM6In32Xlarge,
        Func<TResult> onM6IdnLarge,
        Func<TResult> onM6IdnXlarge,
        Func<TResult> onM6Idn2Xlarge,
        Func<TResult> onM6Idn4Xlarge,
        Func<TResult> onM6Idn8Xlarge,
        Func<TResult> onM6Idn12Xlarge,
        Func<TResult> onM6Idn16Xlarge,
        Func<TResult> onM6Idn24Xlarge,
        Func<TResult> onM6Idn32Xlarge,
        Func<TResult> onR6InLarge,
        Func<TResult> onR6InXlarge,
        Func<TResult> onR6In2Xlarge,
        Func<TResult> onR6In4Xlarge,
        Func<TResult> onR6In8Xlarge,
        Func<TResult> onR6In12Xlarge,
        Func<TResult> onR6In16Xlarge,
        Func<TResult> onR6In24Xlarge,
        Func<TResult> onR6In32Xlarge,
        Func<TResult> onR6IdnLarge,
        Func<TResult> onR6IdnXlarge,
        Func<TResult> onR6Idn2Xlarge,
        Func<TResult> onR6Idn4Xlarge,
        Func<TResult> onR6Idn8Xlarge,
        Func<TResult> onR6Idn12Xlarge,
        Func<TResult> onR6Idn16Xlarge,
        Func<TResult> onR6Idn24Xlarge,
        Func<TResult> onR6Idn32Xlarge,
        Func<TResult> onC7GMetal,
        Func<TResult> onM7GMedium,
        Func<TResult> onM7GLarge,
        Func<TResult> onM7GXlarge,
        Func<TResult> onM7G2Xlarge,
        Func<TResult> onM7G4Xlarge,
        Func<TResult> onM7G8Xlarge,
        Func<TResult> onM7G12Xlarge,
        Func<TResult> onM7G16Xlarge,
        Func<TResult> onM7GMetal,
        Func<TResult> onR7GMedium,
        Func<TResult> onR7GLarge,
        Func<TResult> onR7GXlarge,
        Func<TResult> onR7G2Xlarge,
        Func<TResult> onR7G4Xlarge,
        Func<TResult> onR7G8Xlarge,
        Func<TResult> onR7G12Xlarge,
        Func<TResult> onR7G16Xlarge,
        Func<TResult> onR7GMetal,
        Func<TResult> onC6InMetal,
        Func<TResult> onM6InMetal,
        Func<TResult> onM6IdnMetal,
        Func<TResult> onR6InMetal,
        Func<TResult> onR6IdnMetal,
        Func<TResult> onInf2Xlarge,
        Func<TResult> onInf28Xlarge,
        Func<TResult> onInf224Xlarge,
        Func<TResult> onInf248Xlarge,
        Func<TResult> onTrn1N32Xlarge,
        Func<TResult> onI4GLarge,
        Func<TResult> onI4GXlarge,
        Func<TResult> onI4G2Xlarge,
        Func<TResult> onI4G4Xlarge,
        Func<TResult> onI4G8Xlarge,
        Func<TResult> onI4G16Xlarge,
        Func<TResult> onHpc7G4Xlarge,
        Func<TResult> onHpc7G8Xlarge,
        Func<TResult> onHpc7G16Xlarge,
        Func<TResult> onC7GnMedium,
        Func<TResult> onC7GnLarge,
        Func<TResult> onC7GnXlarge,
        Func<TResult> onC7Gn2Xlarge,
        Func<TResult> onC7Gn4Xlarge,
        Func<TResult> onC7Gn8Xlarge,
        Func<TResult> onC7Gn12Xlarge,
        Func<TResult> onC7Gn16Xlarge,
        Func<TResult> onP548Xlarge,
        Func<TResult> onM7ILarge,
        Func<TResult> onM7IXlarge,
        Func<TResult> onM7I2Xlarge,
        Func<TResult> onM7I4Xlarge,
        Func<TResult> onM7I8Xlarge,
        Func<TResult> onM7I12Xlarge,
        Func<TResult> onM7I16Xlarge,
        Func<TResult> onM7I24Xlarge,
        Func<TResult> onM7I48Xlarge,
        Func<TResult> onM7IFlexLarge,
        Func<TResult> onM7IFlexXlarge,
        Func<TResult> onM7IFlex2Xlarge,
        Func<TResult> onM7IFlex4Xlarge,
        Func<TResult> onM7IFlex8Xlarge,
        Func<TResult> onM7AMedium,
        Func<TResult> onM7ALarge,
        Func<TResult> onM7AXlarge,
        Func<TResult> onM7A2Xlarge,
        Func<TResult> onM7A4Xlarge,
        Func<TResult> onM7A8Xlarge,
        Func<TResult> onM7A12Xlarge,
        Func<TResult> onM7A16Xlarge,
        Func<TResult> onM7A24Xlarge,
        Func<TResult> onM7A32Xlarge,
        Func<TResult> onM7A48Xlarge,
        Func<TResult> onM7AMetal48Xl,
        Func<TResult> onHpc7A12Xlarge,
        Func<TResult> onHpc7A24Xlarge,
        Func<TResult> onHpc7A48Xlarge,
        Func<TResult> onHpc7A96Xlarge,
        Func<TResult> onC7GdMedium,
        Func<TResult> onC7GdLarge,
        Func<TResult> onC7GdXlarge,
        Func<TResult> onC7Gd2Xlarge,
        Func<TResult> onC7Gd4Xlarge,
        Func<TResult> onC7Gd8Xlarge,
        Func<TResult> onC7Gd12Xlarge,
        Func<TResult> onC7Gd16Xlarge,
        Func<TResult> onM7GdMedium,
        Func<TResult> onM7GdLarge,
        Func<TResult> onM7GdXlarge,
        Func<TResult> onM7Gd2Xlarge,
        Func<TResult> onM7Gd4Xlarge,
        Func<TResult> onM7Gd8Xlarge,
        Func<TResult> onM7Gd12Xlarge,
        Func<TResult> onM7Gd16Xlarge,
        Func<TResult> onR7GdMedium,
        Func<TResult> onR7GdLarge,
        Func<TResult> onR7GdXlarge,
        Func<TResult> onR7Gd2Xlarge,
        Func<TResult> onR7Gd4Xlarge,
        Func<TResult> onR7Gd8Xlarge,
        Func<TResult> onR7Gd12Xlarge,
        Func<TResult> onR7Gd16Xlarge,
        Func<TResult> onR7AMedium,
        Func<TResult> onR7ALarge,
        Func<TResult> onR7AXlarge,
        Func<TResult> onR7A2Xlarge,
        Func<TResult> onR7A4Xlarge,
        Func<TResult> onR7A8Xlarge,
        Func<TResult> onR7A12Xlarge,
        Func<TResult> onR7A16Xlarge,
        Func<TResult> onR7A24Xlarge,
        Func<TResult> onR7A32Xlarge,
        Func<TResult> onR7A48Xlarge,
        Func<TResult> onC7ILarge,
        Func<TResult> onC7IXlarge,
        Func<TResult> onC7I2Xlarge,
        Func<TResult> onC7I4Xlarge,
        Func<TResult> onC7I8Xlarge,
        Func<TResult> onC7I12Xlarge,
        Func<TResult> onC7I16Xlarge,
        Func<TResult> onC7I24Xlarge,
        Func<TResult> onC7I48Xlarge,
        Func<TResult> onMac2M2ProMetal,
        Func<TResult> onR7IzLarge,
        Func<TResult> onR7IzXlarge,
        Func<TResult> onR7Iz2Xlarge,
        Func<TResult> onR7Iz4Xlarge,
        Func<TResult> onR7Iz8Xlarge,
        Func<TResult> onR7Iz12Xlarge,
        Func<TResult> onR7Iz16Xlarge,
        Func<TResult> onR7Iz32Xlarge,
        Func<TResult> onC7AMedium,
        Func<TResult> onC7ALarge,
        Func<TResult> onC7AXlarge,
        Func<TResult> onC7A2Xlarge,
        Func<TResult> onC7A4Xlarge,
        Func<TResult> onC7A8Xlarge,
        Func<TResult> onC7A12Xlarge,
        Func<TResult> onC7A16Xlarge,
        Func<TResult> onC7A24Xlarge,
        Func<TResult> onC7A32Xlarge,
        Func<TResult> onC7A48Xlarge,
        Func<TResult> onC7AMetal48Xl,
        Func<TResult> onR7AMetal48Xl,
        Func<TResult> onR7ILarge,
        Func<TResult> onR7IXlarge,
        Func<TResult> onR7I2Xlarge,
        Func<TResult> onR7I4Xlarge,
        Func<TResult> onR7I8Xlarge,
        Func<TResult> onR7I12Xlarge,
        Func<TResult> onR7I16Xlarge,
        Func<TResult> onR7I24Xlarge,
        Func<TResult> onR7I48Xlarge,
        Func<TResult> onDl2Q24Xlarge,
        Func<TResult> onMac2M2Metal,
        Func<TResult> onI4I12Xlarge,
        Func<TResult> onI4I24Xlarge,
        Func<TResult> onC7IMetal24Xl,
        Func<TResult> onC7IMetal48Xl,
        Func<TResult> onM7IMetal24Xl,
        Func<TResult> onM7IMetal48Xl,
        Func<TResult> onR7IMetal24Xl,
        Func<TResult> onR7IMetal48Xl,
        Func<TResult> onR7IzMetal16Xl,
        Func<TResult> onR7IzMetal32Xl,
        Func<TResult> onC7GdMetal,
        Func<TResult> onM7GdMetal,
        Func<TResult> onR7GdMetal,
        Func<TResult> onG6Xlarge,
        Func<TResult> onG62Xlarge,
        Func<TResult> onG64Xlarge,
        Func<TResult> onG68Xlarge,
        Func<TResult> onG612Xlarge,
        Func<TResult> onG616Xlarge,
        Func<TResult> onG624Xlarge,
        Func<TResult> onG648Xlarge,
        Func<TResult> onGr64Xlarge,
        Func<TResult> onGr68Xlarge,
        Func<TResult> onC7IFlexLarge,
        Func<TResult> onC7IFlexXlarge,
        Func<TResult> onC7IFlex2Xlarge,
        Func<TResult> onC7IFlex4Xlarge,
        Func<TResult> onC7IFlex8Xlarge,
        Func<TResult> onU7I12Tb224Xlarge,
        Func<TResult> onU7In16Tb224Xlarge,
        Func<TResult> onU7In24Tb224Xlarge,
        Func<TResult> onU7In32Tb224Xlarge,
        Func<TResult> onU7Ib12Tb224Xlarge,
        Func<TResult> onC7GnMetal,
        Func<TResult> onR8GMedium,
        Func<TResult> onR8GLarge,
        Func<TResult> onR8GXlarge,
        Func<TResult> onR8G2Xlarge,
        Func<TResult> onR8G4Xlarge,
        Func<TResult> onR8G8Xlarge,
        Func<TResult> onR8G12Xlarge,
        Func<TResult> onR8G16Xlarge,
        Func<TResult> onR8G24Xlarge,
        Func<TResult> onR8G48Xlarge,
        Func<TResult> onR8GMetal24Xl,
        Func<TResult> onR8GMetal48Xl,
        Func<TResult> onMac2M1UltraMetal,
        Func<TResult> onG6EXlarge,
        Func<TResult> onG6E2Xlarge,
        Func<TResult> onG6E4Xlarge,
        Func<TResult> onG6E8Xlarge,
        Func<TResult> onG6E12Xlarge,
        Func<TResult> onG6E16Xlarge,
        Func<TResult> onG6E24Xlarge,
        Func<TResult> onG6E48Xlarge,
        Func<TResult> onC8GMedium,
        Func<TResult> onC8GLarge,
        Func<TResult> onC8GXlarge,
        Func<TResult> onC8G2Xlarge,
        Func<TResult> onC8G4Xlarge,
        Func<TResult> onC8G8Xlarge,
        Func<TResult> onC8G12Xlarge,
        Func<TResult> onC8G16Xlarge,
        Func<TResult> onC8G24Xlarge,
        Func<TResult> onC8G48Xlarge,
        Func<TResult> onC8GMetal24Xl,
        Func<TResult> onC8GMetal48Xl,
        Func<TResult> onM8GMedium,
        Func<TResult> onM8GLarge,
        Func<TResult> onM8GXlarge,
        Func<TResult> onM8G2Xlarge,
        Func<TResult> onM8G4Xlarge,
        Func<TResult> onM8G8Xlarge,
        Func<TResult> onM8G12Xlarge,
        Func<TResult> onM8G16Xlarge,
        Func<TResult> onM8G24Xlarge,
        Func<TResult> onM8G48Xlarge,
        Func<TResult> onM8GMetal24Xl,
        Func<TResult> onM8GMetal48Xl,
        Func<TResult> onX8GMedium,
        Func<TResult> onX8GLarge,
        Func<TResult> onX8GXlarge,
        Func<TResult> onX8G2Xlarge,
        Func<TResult> onX8G4Xlarge,
        Func<TResult> onX8G8Xlarge,
        Func<TResult> onX8G12Xlarge,
        Func<TResult> onX8G16Xlarge,
        Func<TResult> onX8G24Xlarge,
        Func<TResult> onX8G48Xlarge,
        Func<TResult> onX8GMetal24Xl,
        Func<TResult> onX8GMetal48Xl,
        Func<TResult> onI7IeLarge,
        Func<TResult> onI7IeXlarge,
        Func<TResult> onI7Ie2Xlarge,
        Func<TResult> onI7Ie3Xlarge,
        Func<TResult> onI7Ie6Xlarge,
        Func<TResult> onI7Ie12Xlarge,
        Func<TResult> onI7Ie18Xlarge,
        Func<TResult> onI7Ie24Xlarge,
        Func<TResult> onI7Ie48Xlarge,
        Func<TResult> onI8GLarge,
        Func<TResult> onI8GXlarge,
        Func<TResult> onI8G2Xlarge,
        Func<TResult> onI8G4Xlarge,
        Func<TResult> onI8G8Xlarge,
        Func<TResult> onI8G12Xlarge,
        Func<TResult> onI8G16Xlarge,
        Func<TResult> onI8G24Xlarge,
        Func<TResult> onI8GMetal24Xl,
        Func<TResult> onU7I6Tb112Xlarge,
        Func<TResult> onU7I8Tb112Xlarge,
        Func<TResult> onU7Inh32Tb480Xlarge,
        Func<TResult> onP5E48Xlarge,
        Func<TResult> onP5En48Xlarge,
        Func<TResult> onF212Xlarge,
        Func<TResult> onF248Xlarge,
        Func<TResult> onTrn248Xlarge,
        Func<TResult> onC7IFlex12Xlarge,
        Func<TResult> onC7IFlex16Xlarge,
        Func<TResult> onM7IFlex12Xlarge,
        Func<TResult> onM7IFlex16Xlarge,
        Func<TResult> onI7IeMetal24Xl,
        Func<TResult> onI7IeMetal48Xl,
        Func<TResult> onI8G48Xlarge,
        Func<TResult> onC8GdMedium,
        Func<TResult> onC8GdLarge,
        Func<TResult> onC8GdXlarge,
        Func<TResult> onC8Gd2Xlarge,
        Func<TResult> onC8Gd4Xlarge,
        Func<TResult> onC8Gd8Xlarge,
        Func<TResult> onC8Gd12Xlarge,
        Func<TResult> onC8Gd16Xlarge,
        Func<TResult> onC8Gd24Xlarge,
        Func<TResult> onC8Gd48Xlarge,
        Func<TResult> onC8GdMetal24Xl,
        Func<TResult> onC8GdMetal48Xl,
        Func<TResult> onI7ILarge,
        Func<TResult> onI7IXlarge,
        Func<TResult> onI7I2Xlarge,
        Func<TResult> onI7I4Xlarge,
        Func<TResult> onI7I8Xlarge,
        Func<TResult> onI7I12Xlarge,
        Func<TResult> onI7I16Xlarge,
        Func<TResult> onI7I24Xlarge,
        Func<TResult> onI7I48Xlarge,
        Func<TResult> onI7IMetal24Xl,
        Func<TResult> onI7IMetal48Xl,
        Func<TResult> onP6B20048Xlarge,
        Func<TResult> onM8GdMedium,
        Func<TResult> onM8GdLarge,
        Func<TResult> onM8GdXlarge,
        Func<TResult> onM8Gd2Xlarge,
        Func<TResult> onM8Gd4Xlarge,
        Func<TResult> onM8Gd8Xlarge,
        Func<TResult> onM8Gd12Xlarge,
        Func<TResult> onM8Gd16Xlarge,
        Func<TResult> onM8Gd24Xlarge,
        Func<TResult> onM8Gd48Xlarge,
        Func<TResult> onM8GdMetal24Xl,
        Func<TResult> onM8GdMetal48Xl,
        Func<TResult> onR8GdMedium,
        Func<TResult> onR8GdLarge,
        Func<TResult> onR8GdXlarge,
        Func<TResult> onR8Gd2Xlarge,
        Func<TResult> onR8Gd4Xlarge,
        Func<TResult> onR8Gd8Xlarge,
        Func<TResult> onR8Gd12Xlarge,
        Func<TResult> onR8Gd16Xlarge,
        Func<TResult> onR8Gd24Xlarge,
        Func<TResult> onR8Gd48Xlarge,
        Func<TResult> onR8GdMetal24Xl,
        Func<TResult> onR8GdMetal48Xl,
        Func<TResult> onC8GnMedium,
        Func<TResult> onC8GnLarge,
        Func<TResult> onC8GnXlarge,
        Func<TResult> onC8Gn2Xlarge,
        Func<TResult> onC8Gn4Xlarge,
        Func<TResult> onC8Gn8Xlarge,
        Func<TResult> onC8Gn12Xlarge,
        Func<TResult> onC8Gn16Xlarge,
        Func<TResult> onC8Gn24Xlarge,
        Func<TResult> onC8Gn48Xlarge,
        Func<TResult> onC8GnMetal24Xl,
        Func<TResult> onC8GnMetal48Xl,
        Func<TResult> onF26Xlarge,
        Func<TResult> onP6EGb20036Xlarge,
        Func<TResult> onG6FLarge,
        Func<TResult> onG6FXlarge,
        Func<TResult> onG6F2Xlarge,
        Func<TResult> onG6F4Xlarge,
        Func<TResult> onGr6F4Xlarge,
        Func<TResult> onP54Xlarge,
        Func<TResult> onR8ILarge,
        Func<TResult> onR8IXlarge,
        Func<TResult> onR8I2Xlarge,
        Func<TResult> onR8I4Xlarge,
        Func<TResult> onR8I8Xlarge,
        Func<TResult> onR8I12Xlarge,
        Func<TResult> onR8I16Xlarge,
        Func<TResult> onR8I24Xlarge,
        Func<TResult> onR8I32Xlarge,
        Func<TResult> onR8I48Xlarge,
        Func<TResult> onR8I96Xlarge,
        Func<TResult> onR8IMetal48Xl,
        Func<TResult> onR8IMetal96Xl,
        Func<TResult> onR8IFlexLarge,
        Func<TResult> onR8IFlexXlarge,
        Func<TResult> onR8IFlex2Xlarge,
        Func<TResult> onR8IFlex4Xlarge,
        Func<TResult> onR8IFlex8Xlarge,
        Func<TResult> onR8IFlex12Xlarge,
        Func<TResult> onR8IFlex16Xlarge,
        Func<TResult> onM8ILarge,
        Func<TResult> onM8IXlarge,
        Func<TResult> onM8I2Xlarge,
        Func<TResult> onM8I4Xlarge,
        Func<TResult> onM8I8Xlarge,
        Func<TResult> onM8I12Xlarge,
        Func<TResult> onM8I16Xlarge,
        Func<TResult> onM8I24Xlarge,
        Func<TResult> onM8I32Xlarge,
        Func<TResult> onM8I48Xlarge,
        Func<TResult> onM8I96Xlarge,
        Func<TResult> onM8IMetal48Xl,
        Func<TResult> onM8IMetal96Xl,
        Func<TResult> onM8IFlexLarge,
        Func<TResult> onM8IFlexXlarge,
        Func<TResult> onM8IFlex2Xlarge,
        Func<TResult> onM8IFlex4Xlarge,
        Func<TResult> onM8IFlex8Xlarge,
        Func<TResult> onM8IFlex12Xlarge,
        Func<TResult> onM8IFlex16Xlarge,
        Func<TResult> onI8GeLarge,
        Func<TResult> onI8GeXlarge,
        Func<TResult> onI8Ge2Xlarge,
        Func<TResult> onI8Ge3Xlarge,
        Func<TResult> onI8Ge6Xlarge,
        Func<TResult> onI8Ge12Xlarge,
        Func<TResult> onI8Ge18Xlarge,
        Func<TResult> onI8Ge24Xlarge,
        Func<TResult> onI8Ge48Xlarge,
        Func<TResult> onI8GeMetal24Xl,
        Func<TResult> onI8GeMetal48Xl,
        Func<TResult> onMacM4Metal,
        Func<TResult> onMacM4ProMetal,
        Func<TResult> onR8GnMedium,
        Func<TResult> onR8GnLarge,
        Func<TResult> onR8GnXlarge,
        Func<TResult> onR8Gn2Xlarge,
        Func<TResult> onR8Gn4Xlarge,
        Func<TResult> onR8Gn8Xlarge,
        Func<TResult> onR8Gn12Xlarge,
        Func<TResult> onR8Gn16Xlarge,
        Func<TResult> onR8Gn24Xlarge,
        Func<TResult> onR8Gn48Xlarge,
        Func<TResult> onR8GnMetal24Xl,
        Func<TResult> onR8GnMetal48Xl,
        Func<TResult> onC8ILarge,
        Func<TResult> onC8IXlarge,
        Func<TResult> onC8I2Xlarge,
        Func<TResult> onC8I4Xlarge,
        Func<TResult> onC8I8Xlarge,
        Func<TResult> onC8I12Xlarge,
        Func<TResult> onC8I16Xlarge,
        Func<TResult> onC8I24Xlarge,
        Func<TResult> onC8I32Xlarge,
        Func<TResult> onC8I48Xlarge,
        Func<TResult> onC8I96Xlarge,
        Func<TResult> onC8IMetal48Xl,
        Func<TResult> onC8IMetal96Xl,
        Func<TResult> onC8IFlexLarge,
        Func<TResult> onC8IFlexXlarge,
        Func<TResult> onC8IFlex2Xlarge,
        Func<TResult> onC8IFlex4Xlarge,
        Func<TResult> onC8IFlex8Xlarge,
        Func<TResult> onC8IFlex12Xlarge,
        Func<TResult> onC8IFlex16Xlarge,
        Func<TResult> onR8GbMedium,
        Func<TResult> onR8GbLarge,
        Func<TResult> onR8GbXlarge,
        Func<TResult> onR8Gb2Xlarge,
        Func<TResult> onR8Gb4Xlarge,
        Func<TResult> onR8Gb8Xlarge,
        Func<TResult> onR8Gb12Xlarge,
        Func<TResult> onR8Gb16Xlarge,
        Func<TResult> onR8Gb24Xlarge,
        Func<TResult> onR8GbMetal24Xl,
        Func<TResult> onM8AMedium,
        Func<TResult> onM8ALarge,
        Func<TResult> onM8AXlarge,
        Func<TResult> onM8A2Xlarge,
        Func<TResult> onM8A4Xlarge,
        Func<TResult> onM8A8Xlarge,
        Func<TResult> onM8A12Xlarge,
        Func<TResult> onM8A16Xlarge,
        Func<TResult> onM8A24Xlarge,
        Func<TResult> onM8A48Xlarge,
        Func<TResult> onM8AMetal24Xl,
        Func<TResult> onM8AMetal48Xl,
        Func<TResult> onTrn23Xlarge,
        Func<TResult> onR8AMedium,
        Func<TResult> onR8ALarge,
        Func<TResult> onR8AXlarge,
        Func<TResult> onR8A2Xlarge,
        Func<TResult> onR8A4Xlarge,
        Func<TResult> onR8A8Xlarge,
        Func<TResult> onR8A12Xlarge,
        Func<TResult> onR8A16Xlarge,
        Func<TResult> onR8A24Xlarge,
        Func<TResult> onR8A48Xlarge,
        Func<TResult> onR8AMetal24Xl,
        Func<TResult> onR8AMetal48Xl,
        Func<TResult> onP6B30048Xlarge,
        Func<TResult> onC8AMedium,
        Func<TResult> onC8ALarge,
        Func<TResult> onC8AXlarge,
        Func<TResult> onC8A2Xlarge,
        Func<TResult> onC8A4Xlarge,
        Func<TResult> onC8A8Xlarge,
        Func<TResult> onC8A12Xlarge,
        Func<TResult> onC8A16Xlarge,
        Func<TResult> onC8A24Xlarge,
        Func<TResult> onC8A48Xlarge,
        Func<TResult> onC8AMetal24Xl,
        Func<TResult> onC8AMetal48Xl,
        Func<TResult> onC8Gb12Xlarge,
        Func<TResult> onC8Gb16Xlarge,
        Func<TResult> onC8Gb24Xlarge,
        Func<TResult> onC8Gb2Xlarge,
        Func<TResult> onC8Gb4Xlarge,
        Func<TResult> onC8Gb8Xlarge,
        Func<TResult> onC8GbLarge,
        Func<TResult> onC8GbMedium,
        Func<TResult> onC8GbMetal24Xl,
        Func<TResult> onC8GbXlarge,
        Func<TResult> onC8Gb48Xlarge,
        Func<TResult> onC8GbMetal48Xl,
        Func<TResult> onM8Gb12Xlarge,
        Func<TResult> onM8Gb16Xlarge,
        Func<TResult> onM8Gb24Xlarge,
        Func<TResult> onM8Gb2Xlarge,
        Func<TResult> onM8Gb4Xlarge,
        Func<TResult> onM8Gb8Xlarge,
        Func<TResult> onM8GbLarge,
        Func<TResult> onM8GbMedium,
        Func<TResult> onM8GbXlarge,
        Func<TResult> onM8Gb48Xlarge,
        Func<TResult> onM8GbMetal24Xl,
        Func<TResult> onM8GbMetal48Xl,
        Func<TResult> onM8Gn12Xlarge,
        Func<TResult> onM8Gn16Xlarge,
        Func<TResult> onM8Gn24Xlarge,
        Func<TResult> onM8Gn2Xlarge,
        Func<TResult> onM8Gn48Xlarge,
        Func<TResult> onM8Gn4Xlarge,
        Func<TResult> onM8Gn8Xlarge,
        Func<TResult> onM8GnLarge,
        Func<TResult> onM8GnMedium,
        Func<TResult> onM8GnXlarge,
        Func<TResult> onM8GnMetal24Xl,
        Func<TResult> onM8GnMetal48Xl,
        Func<TResult> onX8Aedz12Xlarge,
        Func<TResult> onX8Aedz24Xlarge,
        Func<TResult> onX8Aedz3Xlarge,
        Func<TResult> onX8Aedz6Xlarge,
        Func<TResult> onX8AedzLarge,
        Func<TResult> onX8AedzMetal12Xl,
        Func<TResult> onX8AedzMetal24Xl,
        Func<TResult> onX8AedzXlarge,
        Func<TResult> onM8AznMedium,
        Func<TResult> onM8AznLarge,
        Func<TResult> onM8AznXlarge,
        Func<TResult> onM8Azn3Xlarge,
        Func<TResult> onM8Azn6Xlarge,
        Func<TResult> onM8Azn12Xlarge,
        Func<TResult> onM8Azn24Xlarge,
        Func<TResult> onM8AznMetal12Xl,
        Func<TResult> onM8AznMetal24Xl,
        Func<TResult> onX8ILarge,
        Func<TResult> onX8IXlarge,
        Func<TResult> onX8I2Xlarge,
        Func<TResult> onX8I4Xlarge,
        Func<TResult> onX8I8Xlarge,
        Func<TResult> onX8I12Xlarge,
        Func<TResult> onX8I16Xlarge,
        Func<TResult> onX8I24Xlarge,
        Func<TResult> onX8I32Xlarge,
        Func<TResult> onX8I48Xlarge,
        Func<TResult> onX8I64Xlarge,
        Func<TResult> onX8I96Xlarge,
        Func<TResult> onX8IMetal48Xl,
        Func<TResult> onX8IMetal96Xl,
        Func<TResult> onMacM4MaxMetal,
        Func<TResult> onG7E2Xlarge,
        Func<TResult> onG7E4Xlarge,
        Func<TResult> onG7E8Xlarge,
        Func<TResult> onG7E12Xlarge,
        Func<TResult> onG7E24Xlarge,
        Func<TResult> onG7E48Xlarge,
        Func<TResult> onR8IdLarge,
        Func<TResult> onR8IdXlarge,
        Func<TResult> onR8Id2Xlarge,
        Func<TResult> onR8Id4Xlarge,
        Func<TResult> onR8Id8Xlarge,
        Func<TResult> onR8Id12Xlarge,
        Func<TResult> onR8Id16Xlarge,
        Func<TResult> onR8Id24Xlarge,
        Func<TResult> onR8Id32Xlarge,
        Func<TResult> onR8Id48Xlarge,
        Func<TResult> onR8Id96Xlarge,
        Func<TResult> onR8IdMetal48Xl,
        Func<TResult> onR8IdMetal96Xl,
        Func<TResult> onC8IdLarge,
        Func<TResult> onC8IdXlarge,
        Func<TResult> onC8Id2Xlarge,
        Func<TResult> onC8Id4Xlarge,
        Func<TResult> onC8Id8Xlarge,
        Func<TResult> onC8Id12Xlarge,
        Func<TResult> onC8Id16Xlarge,
        Func<TResult> onC8Id24Xlarge,
        Func<TResult> onC8Id32Xlarge,
        Func<TResult> onC8Id48Xlarge,
        Func<TResult> onC8Id96Xlarge,
        Func<TResult> onC8IdMetal48Xl,
        Func<TResult> onC8IdMetal96Xl,
        Func<TResult> onM8IdLarge,
        Func<TResult> onM8IdXlarge,
        Func<TResult> onM8Id2Xlarge,
        Func<TResult> onM8Id4Xlarge,
        Func<TResult> onM8Id8Xlarge,
        Func<TResult> onM8Id12Xlarge,
        Func<TResult> onM8Id16Xlarge,
        Func<TResult> onM8Id24Xlarge,
        Func<TResult> onM8Id32Xlarge,
        Func<TResult> onM8Id48Xlarge,
        Func<TResult> onM8Id96Xlarge,
        Func<TResult> onM8IdMetal48Xl,
        Func<TResult> onM8IdMetal96Xl,
        Func<TResult> onHpc8A96Xlarge,
        Func<TResult> onC8InLarge,
        Func<TResult> onC8InXlarge,
        Func<TResult> onC8In2Xlarge,
        Func<TResult> onC8In4Xlarge,
        Func<TResult> onC8In8Xlarge,
        Func<TResult> onC8In12Xlarge,
        Func<TResult> onC8In16Xlarge,
        Func<TResult> onC8In24Xlarge,
        Func<TResult> onC8In32Xlarge,
        Func<TResult> onC8In48Xlarge,
        Func<TResult> onC8In96Xlarge,
        Func<TResult> onC8InMetal48Xl,
        Func<TResult> onC8InMetal96Xl,
        Func<TResult> onC8IbLarge,
        Func<TResult> onC8IbXlarge,
        Func<TResult> onC8Ib2Xlarge,
        Func<TResult> onC8Ib4Xlarge,
        Func<TResult> onC8Ib8Xlarge,
        Func<TResult> onC8Ib12Xlarge,
        Func<TResult> onC8Ib16Xlarge,
        Func<TResult> onC8Ib24Xlarge,
        Func<TResult> onC8Ib32Xlarge,
        Func<TResult> onC8Ib48Xlarge,
        Func<TResult> onC8Ib96Xlarge,
        Func<TResult> onC8IbMetal48Xl,
        Func<TResult> onC8IbMetal96Xl,
        Func<TResult> onR8InLarge,
        Func<TResult> onR8InXlarge,
        Func<TResult> onR8In2Xlarge,
        Func<TResult> onR8In4Xlarge,
        Func<TResult> onR8In8Xlarge,
        Func<TResult> onR8In12Xlarge,
        Func<TResult> onR8In16Xlarge,
        Func<TResult> onR8In24Xlarge,
        Func<TResult> onR8In32Xlarge,
        Func<TResult> onR8In48Xlarge,
        Func<TResult> onR8In96Xlarge,
        Func<TResult> onR8IbLarge,
        Func<TResult> onR8IbXlarge,
        Func<TResult> onR8Ib2Xlarge,
        Func<TResult> onR8Ib4Xlarge,
        Func<TResult> onR8Ib8Xlarge,
        Func<TResult> onR8Ib12Xlarge,
        Func<TResult> onR8Ib16Xlarge,
        Func<TResult> onR8Ib24Xlarge,
        Func<TResult> onR8Ib32Xlarge,
        Func<TResult> onR8Ib48Xlarge,
        Func<TResult> onR8Ib96Xlarge,
        Func<TResult> onM8InLarge,
        Func<TResult> onM8InXlarge,
        Func<TResult> onM8In2Xlarge,
        Func<TResult> onM8In4Xlarge,
        Func<TResult> onM8In8Xlarge,
        Func<TResult> onM8In12Xlarge,
        Func<TResult> onM8In16Xlarge,
        Func<TResult> onM8In24Xlarge,
        Func<TResult> onM8In32Xlarge,
        Func<TResult> onM8In48Xlarge,
        Func<TResult> onM8In96Xlarge,
        Func<TResult> onM8IbLarge,
        Func<TResult> onM8IbXlarge,
        Func<TResult> onM8Ib2Xlarge,
        Func<TResult> onM8Ib4Xlarge,
        Func<TResult> onM8Ib8Xlarge,
        Func<TResult> onM8Ib12Xlarge,
        Func<TResult> onM8Ib16Xlarge,
        Func<TResult> onM8Ib24Xlarge,
        Func<TResult> onM8Ib32Xlarge,
        Func<TResult> onM8Ib48Xlarge,
        Func<TResult> onM8Ib96Xlarge,
        Func<TResult> onM8IneLarge,
        Func<TResult> onM8IneXlarge,
        Func<TResult> onM8Ine2Xlarge,
        Func<TResult> onM8Ine4Xlarge,
        Func<TResult> onM8Ine8Xlarge,
        Func<TResult> onM8Ine12Xlarge,
        Func<TResult> onC8IneLarge,
        Func<TResult> onC8IneXlarge,
        Func<TResult> onC8Ine2Xlarge,
        Func<TResult> onC8Ine4Xlarge,
        Func<TResult> onC8Ine8Xlarge,
        Func<TResult> onC8Ine12Xlarge,
        Func<TResult> onM8IdnLarge,
        Func<TResult> onM8IdnXlarge,
        Func<TResult> onM8Idn2Xlarge,
        Func<TResult> onM8Idn4Xlarge,
        Func<TResult> onM8Idn8Xlarge,
        Func<TResult> onM8Idn12Xlarge,
        Func<TResult> onM8Idn16Xlarge,
        Func<TResult> onM8Idn24Xlarge,
        Func<TResult> onM8Idn32Xlarge,
        Func<TResult> onM8Idn48Xlarge,
        Func<TResult> onM8Idn96Xlarge,
        Func<TResult> onR8IdnLarge,
        Func<TResult> onR8IdnXlarge,
        Func<TResult> onR8Idn2Xlarge,
        Func<TResult> onR8Idn4Xlarge,
        Func<TResult> onR8Idn8Xlarge,
        Func<TResult> onR8Idn12Xlarge,
        Func<TResult> onR8Idn16Xlarge,
        Func<TResult> onR8Idn24Xlarge,
        Func<TResult> onR8Idn32Xlarge,
        Func<TResult> onR8Idn48Xlarge,
        Func<TResult> onR8Idn96Xlarge,
        Func<TResult> onM8IdbLarge,
        Func<TResult> onM8IdbXlarge,
        Func<TResult> onM8Idb2Xlarge,
        Func<TResult> onM8Idb4Xlarge,
        Func<TResult> onM8Idb8Xlarge,
        Func<TResult> onM8Idb12Xlarge,
        Func<TResult> onM8Idb16Xlarge,
        Func<TResult> onM8Idb24Xlarge,
        Func<TResult> onM8Idb32Xlarge,
        Func<TResult> onM8Idb48Xlarge,
        Func<TResult> onM8Idb96Xlarge,
        Func<TResult> onR8IdbLarge,
        Func<TResult> onR8IdbXlarge,
        Func<TResult> onR8Idb2Xlarge,
        Func<TResult> onR8Idb4Xlarge,
        Func<TResult> onR8Idb8Xlarge,
        Func<TResult> onR8Idb12Xlarge,
        Func<TResult> onR8Idb16Xlarge,
        Func<TResult> onR8Idb24Xlarge,
        Func<TResult> onR8Idb32Xlarge,
        Func<TResult> onR8Idb48Xlarge,
        Func<TResult> onR8Idb96Xlarge,
        Func<TResult> onMacM3UltraMetal,
        Func<TResult> onM9GLarge,
        Func<TResult> onM9GXlarge,
        Func<TResult> onM9G2Xlarge,
        Func<TResult> onM9G4Xlarge,
        Func<TResult> onM9G8Xlarge,
        Func<TResult> onM9G12Xlarge,
        Func<TResult> onM9G16Xlarge,
        Func<TResult> onM9G24Xlarge,
        Func<TResult> onM9G48Xlarge,
        Func<TResult> onM9GMetal24Xl,
        Func<TResult> onM9GMetal48Xl,
        Func<TResult> onM9GdLarge,
        Func<TResult> onM9GdXlarge,
        Func<TResult> onM9Gd2Xlarge,
        Func<TResult> onM9Gd4Xlarge,
        Func<TResult> onM9Gd8Xlarge,
        Func<TResult> onM9Gd12Xlarge,
        Func<TResult> onM9Gd16Xlarge,
        Func<TResult> onM9Gd24Xlarge,
        Func<TResult> onM9Gd48Xlarge,
        Func<TResult> onM9GdMetal24Xl,
        Func<TResult> onM9GdMetal48Xl,
        Func<TResult> onR8InMetal48Xl,
        Func<TResult> onR8InMetal96Xl,
        Func<TResult> onR8IbMetal48Xl,
        Func<TResult> onR8IbMetal96Xl,
        Func<TResult> onR8IdnMetal48Xl,
        Func<TResult> onR8IdnMetal96Xl,
        Func<TResult> onR8IdbMetal48Xl,
        Func<TResult> onR8IdbMetal96Xl,
        Func<TResult> onM8InMetal48Xl,
        Func<TResult> onM8InMetal96Xl,
        Func<TResult> onM8IbMetal48Xl,
        Func<TResult> onM8IbMetal96Xl,
        Func<TResult> onM8IdnMetal48Xl,
        Func<TResult> onM8IdnMetal96Xl,
        Func<TResult> onM8IdbMetal48Xl,
        Func<TResult> onM8IdbMetal96Xl,
        Func<TResult> onG72Xlarge,
        Func<TResult> onG74Xlarge,
        Func<TResult> onG78Xlarge,
        Func<TResult> onG712Xlarge,
        Func<TResult> onG724Xlarge,
        Func<TResult> onG748Xlarge,
        Func<TResult> onC9GMedium,
        Func<TResult> onC9GLarge,
        Func<TResult> onC9GXlarge,
        Func<TResult> onC9G2Xlarge,
        Func<TResult> onC9G4Xlarge,
        Func<TResult> onC9G8Xlarge,
        Func<TResult> onC9G12Xlarge,
        Func<TResult> onC9G16Xlarge,
        Func<TResult> onC9G24Xlarge,
        Func<TResult> onC9G48Xlarge,
        Func<TResult> onC9GMetal48Xl,
        Func<TResult> onC9GdMedium,
        Func<TResult> onC9GdLarge,
        Func<TResult> onC9GdXlarge,
        Func<TResult> onC9Gd2Xlarge,
        Func<TResult> onC9Gd4Xlarge,
        Func<TResult> onC9Gd8Xlarge,
        Func<TResult> onC9Gd12Xlarge,
        Func<TResult> onC9Gd16Xlarge,
        Func<TResult> onC9Gd24Xlarge,
        Func<TResult> onC9Gd48Xlarge,
        Func<TResult> onC9GdMetal48Xl,
        Func<TResult> onR9GMedium,
        Func<TResult> onR9GLarge,
        Func<TResult> onR9GXlarge,
        Func<TResult> onR9G2Xlarge,
        Func<TResult> onR9G4Xlarge,
        Func<TResult> onR9G8Xlarge,
        Func<TResult> onR9G12Xlarge,
        Func<TResult> onR9G16Xlarge,
        Func<TResult> onR9G24Xlarge,
        Func<TResult> onR9G48Xlarge,
        Func<TResult> onR9GMetal48Xl,
        Func<TResult> onR9GdMedium,
        Func<TResult> onR9GdLarge,
        Func<TResult> onR9GdXlarge,
        Func<TResult> onR9Gd2Xlarge,
        Func<TResult> onR9Gd4Xlarge,
        Func<TResult> onR9Gd8Xlarge,
        Func<TResult> onR9Gd12Xlarge,
        Func<TResult> onR9Gd16Xlarge,
        Func<TResult> onR9Gd24Xlarge,
        Func<TResult> onR9Gd48Xlarge,
        Func<TResult> onR9GdMetal48Xl,
        Func<TResult> onM9GMedium,
        Func<TResult> onT8INano,
        Func<TResult> onT8IMicro,
        Func<TResult> onT8ISmall,
        Func<TResult> onT8IMedium,
        Func<TResult> onI8GMetal48Xl,
        Func<TResult> onR8Gb48Xlarge,
        Func<TResult> onR8GbMetal48Xl,
        Func<TResult> onM9GdMedium,
        Func<TResult> onTrn2U48Xlarge,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == A1Medium => onA1Medium(),
            _ when this == A1Large => onA1Large(),
            _ when this == A1Xlarge => onA1Xlarge(),
            _ when this == A12Xlarge => onA12Xlarge(),
            _ when this == A14Xlarge => onA14Xlarge(),
            _ when this == A1Metal => onA1Metal(),
            _ when this == C1Medium => onC1Medium(),
            _ when this == C1Xlarge => onC1Xlarge(),
            _ when this == C3Large => onC3Large(),
            _ when this == C3Xlarge => onC3Xlarge(),
            _ when this == C32Xlarge => onC32Xlarge(),
            _ when this == C34Xlarge => onC34Xlarge(),
            _ when this == C38Xlarge => onC38Xlarge(),
            _ when this == C4Large => onC4Large(),
            _ when this == C4Xlarge => onC4Xlarge(),
            _ when this == C42Xlarge => onC42Xlarge(),
            _ when this == C44Xlarge => onC44Xlarge(),
            _ when this == C48Xlarge => onC48Xlarge(),
            _ when this == C5Large => onC5Large(),
            _ when this == C5Xlarge => onC5Xlarge(),
            _ when this == C52Xlarge => onC52Xlarge(),
            _ when this == C54Xlarge => onC54Xlarge(),
            _ when this == C59Xlarge => onC59Xlarge(),
            _ when this == C512Xlarge => onC512Xlarge(),
            _ when this == C518Xlarge => onC518Xlarge(),
            _ when this == C524Xlarge => onC524Xlarge(),
            _ when this == C5Metal => onC5Metal(),
            _ when this == C5ALarge => onC5ALarge(),
            _ when this == C5AXlarge => onC5AXlarge(),
            _ when this == C5A2Xlarge => onC5A2Xlarge(),
            _ when this == C5A4Xlarge => onC5A4Xlarge(),
            _ when this == C5A8Xlarge => onC5A8Xlarge(),
            _ when this == C5A12Xlarge => onC5A12Xlarge(),
            _ when this == C5A16Xlarge => onC5A16Xlarge(),
            _ when this == C5A24Xlarge => onC5A24Xlarge(),
            _ when this == C5AdLarge => onC5AdLarge(),
            _ when this == C5AdXlarge => onC5AdXlarge(),
            _ when this == C5Ad2Xlarge => onC5Ad2Xlarge(),
            _ when this == C5Ad4Xlarge => onC5Ad4Xlarge(),
            _ when this == C5Ad8Xlarge => onC5Ad8Xlarge(),
            _ when this == C5Ad12Xlarge => onC5Ad12Xlarge(),
            _ when this == C5Ad16Xlarge => onC5Ad16Xlarge(),
            _ when this == C5Ad24Xlarge => onC5Ad24Xlarge(),
            _ when this == C5DLarge => onC5DLarge(),
            _ when this == C5DXlarge => onC5DXlarge(),
            _ when this == C5D2Xlarge => onC5D2Xlarge(),
            _ when this == C5D4Xlarge => onC5D4Xlarge(),
            _ when this == C5D9Xlarge => onC5D9Xlarge(),
            _ when this == C5D12Xlarge => onC5D12Xlarge(),
            _ when this == C5D18Xlarge => onC5D18Xlarge(),
            _ when this == C5D24Xlarge => onC5D24Xlarge(),
            _ when this == C5DMetal => onC5DMetal(),
            _ when this == C5NLarge => onC5NLarge(),
            _ when this == C5NXlarge => onC5NXlarge(),
            _ when this == C5N2Xlarge => onC5N2Xlarge(),
            _ when this == C5N4Xlarge => onC5N4Xlarge(),
            _ when this == C5N9Xlarge => onC5N9Xlarge(),
            _ when this == C5N18Xlarge => onC5N18Xlarge(),
            _ when this == C5NMetal => onC5NMetal(),
            _ when this == C6GMedium => onC6GMedium(),
            _ when this == C6GLarge => onC6GLarge(),
            _ when this == C6GXlarge => onC6GXlarge(),
            _ when this == C6G2Xlarge => onC6G2Xlarge(),
            _ when this == C6G4Xlarge => onC6G4Xlarge(),
            _ when this == C6G8Xlarge => onC6G8Xlarge(),
            _ when this == C6G12Xlarge => onC6G12Xlarge(),
            _ when this == C6G16Xlarge => onC6G16Xlarge(),
            _ when this == C6GMetal => onC6GMetal(),
            _ when this == C6GdMedium => onC6GdMedium(),
            _ when this == C6GdLarge => onC6GdLarge(),
            _ when this == C6GdXlarge => onC6GdXlarge(),
            _ when this == C6Gd2Xlarge => onC6Gd2Xlarge(),
            _ when this == C6Gd4Xlarge => onC6Gd4Xlarge(),
            _ when this == C6Gd8Xlarge => onC6Gd8Xlarge(),
            _ when this == C6Gd12Xlarge => onC6Gd12Xlarge(),
            _ when this == C6Gd16Xlarge => onC6Gd16Xlarge(),
            _ when this == C6GdMetal => onC6GdMetal(),
            _ when this == C6GnMedium => onC6GnMedium(),
            _ when this == C6GnLarge => onC6GnLarge(),
            _ when this == C6GnXlarge => onC6GnXlarge(),
            _ when this == C6Gn2Xlarge => onC6Gn2Xlarge(),
            _ when this == C6Gn4Xlarge => onC6Gn4Xlarge(),
            _ when this == C6Gn8Xlarge => onC6Gn8Xlarge(),
            _ when this == C6Gn12Xlarge => onC6Gn12Xlarge(),
            _ when this == C6Gn16Xlarge => onC6Gn16Xlarge(),
            _ when this == C6ILarge => onC6ILarge(),
            _ when this == C6IXlarge => onC6IXlarge(),
            _ when this == C6I2Xlarge => onC6I2Xlarge(),
            _ when this == C6I4Xlarge => onC6I4Xlarge(),
            _ when this == C6I8Xlarge => onC6I8Xlarge(),
            _ when this == C6I12Xlarge => onC6I12Xlarge(),
            _ when this == C6I16Xlarge => onC6I16Xlarge(),
            _ when this == C6I24Xlarge => onC6I24Xlarge(),
            _ when this == C6I32Xlarge => onC6I32Xlarge(),
            _ when this == C6IMetal => onC6IMetal(),
            _ when this == Cc14Xlarge => onCc14Xlarge(),
            _ when this == Cc28Xlarge => onCc28Xlarge(),
            _ when this == Cg14Xlarge => onCg14Xlarge(),
            _ when this == Cr18Xlarge => onCr18Xlarge(),
            _ when this == D2Xlarge => onD2Xlarge(),
            _ when this == D22Xlarge => onD22Xlarge(),
            _ when this == D24Xlarge => onD24Xlarge(),
            _ when this == D28Xlarge => onD28Xlarge(),
            _ when this == D3Xlarge => onD3Xlarge(),
            _ when this == D32Xlarge => onD32Xlarge(),
            _ when this == D34Xlarge => onD34Xlarge(),
            _ when this == D38Xlarge => onD38Xlarge(),
            _ when this == D3EnXlarge => onD3EnXlarge(),
            _ when this == D3En2Xlarge => onD3En2Xlarge(),
            _ when this == D3En4Xlarge => onD3En4Xlarge(),
            _ when this == D3En6Xlarge => onD3En6Xlarge(),
            _ when this == D3En8Xlarge => onD3En8Xlarge(),
            _ when this == D3En12Xlarge => onD3En12Xlarge(),
            _ when this == Dl124Xlarge => onDl124Xlarge(),
            _ when this == F12Xlarge => onF12Xlarge(),
            _ when this == F14Xlarge => onF14Xlarge(),
            _ when this == F116Xlarge => onF116Xlarge(),
            _ when this == G22Xlarge => onG22Xlarge(),
            _ when this == G28Xlarge => onG28Xlarge(),
            _ when this == G34Xlarge => onG34Xlarge(),
            _ when this == G38Xlarge => onG38Xlarge(),
            _ when this == G316Xlarge => onG316Xlarge(),
            _ when this == G3SXlarge => onG3SXlarge(),
            _ when this == G4AdXlarge => onG4AdXlarge(),
            _ when this == G4Ad2Xlarge => onG4Ad2Xlarge(),
            _ when this == G4Ad4Xlarge => onG4Ad4Xlarge(),
            _ when this == G4Ad8Xlarge => onG4Ad8Xlarge(),
            _ when this == G4Ad16Xlarge => onG4Ad16Xlarge(),
            _ when this == G4DnXlarge => onG4DnXlarge(),
            _ when this == G4Dn2Xlarge => onG4Dn2Xlarge(),
            _ when this == G4Dn4Xlarge => onG4Dn4Xlarge(),
            _ when this == G4Dn8Xlarge => onG4Dn8Xlarge(),
            _ when this == G4Dn12Xlarge => onG4Dn12Xlarge(),
            _ when this == G4Dn16Xlarge => onG4Dn16Xlarge(),
            _ when this == G4DnMetal => onG4DnMetal(),
            _ when this == G5Xlarge => onG5Xlarge(),
            _ when this == G52Xlarge => onG52Xlarge(),
            _ when this == G54Xlarge => onG54Xlarge(),
            _ when this == G58Xlarge => onG58Xlarge(),
            _ when this == G512Xlarge => onG512Xlarge(),
            _ when this == G516Xlarge => onG516Xlarge(),
            _ when this == G524Xlarge => onG524Xlarge(),
            _ when this == G548Xlarge => onG548Xlarge(),
            _ when this == G5GXlarge => onG5GXlarge(),
            _ when this == G5G2Xlarge => onG5G2Xlarge(),
            _ when this == G5G4Xlarge => onG5G4Xlarge(),
            _ when this == G5G8Xlarge => onG5G8Xlarge(),
            _ when this == G5G16Xlarge => onG5G16Xlarge(),
            _ when this == G5GMetal => onG5GMetal(),
            _ when this == Hi14Xlarge => onHi14Xlarge(),
            _ when this == Hpc6A48Xlarge => onHpc6A48Xlarge(),
            _ when this == Hs18Xlarge => onHs18Xlarge(),
            _ when this == H12Xlarge => onH12Xlarge(),
            _ when this == H14Xlarge => onH14Xlarge(),
            _ when this == H18Xlarge => onH18Xlarge(),
            _ when this == H116Xlarge => onH116Xlarge(),
            _ when this == I2Xlarge => onI2Xlarge(),
            _ when this == I22Xlarge => onI22Xlarge(),
            _ when this == I24Xlarge => onI24Xlarge(),
            _ when this == I28Xlarge => onI28Xlarge(),
            _ when this == I3Large => onI3Large(),
            _ when this == I3Xlarge => onI3Xlarge(),
            _ when this == I32Xlarge => onI32Xlarge(),
            _ when this == I34Xlarge => onI34Xlarge(),
            _ when this == I38Xlarge => onI38Xlarge(),
            _ when this == I316Xlarge => onI316Xlarge(),
            _ when this == I3Metal => onI3Metal(),
            _ when this == I3EnLarge => onI3EnLarge(),
            _ when this == I3EnXlarge => onI3EnXlarge(),
            _ when this == I3En2Xlarge => onI3En2Xlarge(),
            _ when this == I3En3Xlarge => onI3En3Xlarge(),
            _ when this == I3En6Xlarge => onI3En6Xlarge(),
            _ when this == I3En12Xlarge => onI3En12Xlarge(),
            _ when this == I3En24Xlarge => onI3En24Xlarge(),
            _ when this == I3EnMetal => onI3EnMetal(),
            _ when this == Im4GnLarge => onIm4GnLarge(),
            _ when this == Im4GnXlarge => onIm4GnXlarge(),
            _ when this == Im4Gn2Xlarge => onIm4Gn2Xlarge(),
            _ when this == Im4Gn4Xlarge => onIm4Gn4Xlarge(),
            _ when this == Im4Gn8Xlarge => onIm4Gn8Xlarge(),
            _ when this == Im4Gn16Xlarge => onIm4Gn16Xlarge(),
            _ when this == Inf1Xlarge => onInf1Xlarge(),
            _ when this == Inf12Xlarge => onInf12Xlarge(),
            _ when this == Inf16Xlarge => onInf16Xlarge(),
            _ when this == Inf124Xlarge => onInf124Xlarge(),
            _ when this == Is4GenMedium => onIs4GenMedium(),
            _ when this == Is4GenLarge => onIs4GenLarge(),
            _ when this == Is4GenXlarge => onIs4GenXlarge(),
            _ when this == Is4Gen2Xlarge => onIs4Gen2Xlarge(),
            _ when this == Is4Gen4Xlarge => onIs4Gen4Xlarge(),
            _ when this == Is4Gen8Xlarge => onIs4Gen8Xlarge(),
            _ when this == M1Small => onM1Small(),
            _ when this == M1Medium => onM1Medium(),
            _ when this == M1Large => onM1Large(),
            _ when this == M1Xlarge => onM1Xlarge(),
            _ when this == M2Xlarge => onM2Xlarge(),
            _ when this == M22Xlarge => onM22Xlarge(),
            _ when this == M24Xlarge => onM24Xlarge(),
            _ when this == M3Medium => onM3Medium(),
            _ when this == M3Large => onM3Large(),
            _ when this == M3Xlarge => onM3Xlarge(),
            _ when this == M32Xlarge => onM32Xlarge(),
            _ when this == M4Large => onM4Large(),
            _ when this == M4Xlarge => onM4Xlarge(),
            _ when this == M42Xlarge => onM42Xlarge(),
            _ when this == M44Xlarge => onM44Xlarge(),
            _ when this == M410Xlarge => onM410Xlarge(),
            _ when this == M416Xlarge => onM416Xlarge(),
            _ when this == M5Large => onM5Large(),
            _ when this == M5Xlarge => onM5Xlarge(),
            _ when this == M52Xlarge => onM52Xlarge(),
            _ when this == M54Xlarge => onM54Xlarge(),
            _ when this == M58Xlarge => onM58Xlarge(),
            _ when this == M512Xlarge => onM512Xlarge(),
            _ when this == M516Xlarge => onM516Xlarge(),
            _ when this == M524Xlarge => onM524Xlarge(),
            _ when this == M5Metal => onM5Metal(),
            _ when this == M5ALarge => onM5ALarge(),
            _ when this == M5AXlarge => onM5AXlarge(),
            _ when this == M5A2Xlarge => onM5A2Xlarge(),
            _ when this == M5A4Xlarge => onM5A4Xlarge(),
            _ when this == M5A8Xlarge => onM5A8Xlarge(),
            _ when this == M5A12Xlarge => onM5A12Xlarge(),
            _ when this == M5A16Xlarge => onM5A16Xlarge(),
            _ when this == M5A24Xlarge => onM5A24Xlarge(),
            _ when this == M5AdLarge => onM5AdLarge(),
            _ when this == M5AdXlarge => onM5AdXlarge(),
            _ when this == M5Ad2Xlarge => onM5Ad2Xlarge(),
            _ when this == M5Ad4Xlarge => onM5Ad4Xlarge(),
            _ when this == M5Ad8Xlarge => onM5Ad8Xlarge(),
            _ when this == M5Ad12Xlarge => onM5Ad12Xlarge(),
            _ when this == M5Ad16Xlarge => onM5Ad16Xlarge(),
            _ when this == M5Ad24Xlarge => onM5Ad24Xlarge(),
            _ when this == M5DLarge => onM5DLarge(),
            _ when this == M5DXlarge => onM5DXlarge(),
            _ when this == M5D2Xlarge => onM5D2Xlarge(),
            _ when this == M5D4Xlarge => onM5D4Xlarge(),
            _ when this == M5D8Xlarge => onM5D8Xlarge(),
            _ when this == M5D12Xlarge => onM5D12Xlarge(),
            _ when this == M5D16Xlarge => onM5D16Xlarge(),
            _ when this == M5D24Xlarge => onM5D24Xlarge(),
            _ when this == M5DMetal => onM5DMetal(),
            _ when this == M5DnLarge => onM5DnLarge(),
            _ when this == M5DnXlarge => onM5DnXlarge(),
            _ when this == M5Dn2Xlarge => onM5Dn2Xlarge(),
            _ when this == M5Dn4Xlarge => onM5Dn4Xlarge(),
            _ when this == M5Dn8Xlarge => onM5Dn8Xlarge(),
            _ when this == M5Dn12Xlarge => onM5Dn12Xlarge(),
            _ when this == M5Dn16Xlarge => onM5Dn16Xlarge(),
            _ when this == M5Dn24Xlarge => onM5Dn24Xlarge(),
            _ when this == M5DnMetal => onM5DnMetal(),
            _ when this == M5NLarge => onM5NLarge(),
            _ when this == M5NXlarge => onM5NXlarge(),
            _ when this == M5N2Xlarge => onM5N2Xlarge(),
            _ when this == M5N4Xlarge => onM5N4Xlarge(),
            _ when this == M5N8Xlarge => onM5N8Xlarge(),
            _ when this == M5N12Xlarge => onM5N12Xlarge(),
            _ when this == M5N16Xlarge => onM5N16Xlarge(),
            _ when this == M5N24Xlarge => onM5N24Xlarge(),
            _ when this == M5NMetal => onM5NMetal(),
            _ when this == M5ZnLarge => onM5ZnLarge(),
            _ when this == M5ZnXlarge => onM5ZnXlarge(),
            _ when this == M5Zn2Xlarge => onM5Zn2Xlarge(),
            _ when this == M5Zn3Xlarge => onM5Zn3Xlarge(),
            _ when this == M5Zn6Xlarge => onM5Zn6Xlarge(),
            _ when this == M5Zn12Xlarge => onM5Zn12Xlarge(),
            _ when this == M5ZnMetal => onM5ZnMetal(),
            _ when this == M6ALarge => onM6ALarge(),
            _ when this == M6AXlarge => onM6AXlarge(),
            _ when this == M6A2Xlarge => onM6A2Xlarge(),
            _ when this == M6A4Xlarge => onM6A4Xlarge(),
            _ when this == M6A8Xlarge => onM6A8Xlarge(),
            _ when this == M6A12Xlarge => onM6A12Xlarge(),
            _ when this == M6A16Xlarge => onM6A16Xlarge(),
            _ when this == M6A24Xlarge => onM6A24Xlarge(),
            _ when this == M6A32Xlarge => onM6A32Xlarge(),
            _ when this == M6A48Xlarge => onM6A48Xlarge(),
            _ when this == M6GMetal => onM6GMetal(),
            _ when this == M6GMedium => onM6GMedium(),
            _ when this == M6GLarge => onM6GLarge(),
            _ when this == M6GXlarge => onM6GXlarge(),
            _ when this == M6G2Xlarge => onM6G2Xlarge(),
            _ when this == M6G4Xlarge => onM6G4Xlarge(),
            _ when this == M6G8Xlarge => onM6G8Xlarge(),
            _ when this == M6G12Xlarge => onM6G12Xlarge(),
            _ when this == M6G16Xlarge => onM6G16Xlarge(),
            _ when this == M6GdMetal => onM6GdMetal(),
            _ when this == M6GdMedium => onM6GdMedium(),
            _ when this == M6GdLarge => onM6GdLarge(),
            _ when this == M6GdXlarge => onM6GdXlarge(),
            _ when this == M6Gd2Xlarge => onM6Gd2Xlarge(),
            _ when this == M6Gd4Xlarge => onM6Gd4Xlarge(),
            _ when this == M6Gd8Xlarge => onM6Gd8Xlarge(),
            _ when this == M6Gd12Xlarge => onM6Gd12Xlarge(),
            _ when this == M6Gd16Xlarge => onM6Gd16Xlarge(),
            _ when this == M6ILarge => onM6ILarge(),
            _ when this == M6IXlarge => onM6IXlarge(),
            _ when this == M6I2Xlarge => onM6I2Xlarge(),
            _ when this == M6I4Xlarge => onM6I4Xlarge(),
            _ when this == M6I8Xlarge => onM6I8Xlarge(),
            _ when this == M6I12Xlarge => onM6I12Xlarge(),
            _ when this == M6I16Xlarge => onM6I16Xlarge(),
            _ when this == M6I24Xlarge => onM6I24Xlarge(),
            _ when this == M6I32Xlarge => onM6I32Xlarge(),
            _ when this == M6IMetal => onM6IMetal(),
            _ when this == Mac1Metal => onMac1Metal(),
            _ when this == P2Xlarge => onP2Xlarge(),
            _ when this == P28Xlarge => onP28Xlarge(),
            _ when this == P216Xlarge => onP216Xlarge(),
            _ when this == P32Xlarge => onP32Xlarge(),
            _ when this == P38Xlarge => onP38Xlarge(),
            _ when this == P316Xlarge => onP316Xlarge(),
            _ when this == P3Dn24Xlarge => onP3Dn24Xlarge(),
            _ when this == P4D24Xlarge => onP4D24Xlarge(),
            _ when this == R3Large => onR3Large(),
            _ when this == R3Xlarge => onR3Xlarge(),
            _ when this == R32Xlarge => onR32Xlarge(),
            _ when this == R34Xlarge => onR34Xlarge(),
            _ when this == R38Xlarge => onR38Xlarge(),
            _ when this == R4Large => onR4Large(),
            _ when this == R4Xlarge => onR4Xlarge(),
            _ when this == R42Xlarge => onR42Xlarge(),
            _ when this == R44Xlarge => onR44Xlarge(),
            _ when this == R48Xlarge => onR48Xlarge(),
            _ when this == R416Xlarge => onR416Xlarge(),
            _ when this == R5Large => onR5Large(),
            _ when this == R5Xlarge => onR5Xlarge(),
            _ when this == R52Xlarge => onR52Xlarge(),
            _ when this == R54Xlarge => onR54Xlarge(),
            _ when this == R58Xlarge => onR58Xlarge(),
            _ when this == R512Xlarge => onR512Xlarge(),
            _ when this == R516Xlarge => onR516Xlarge(),
            _ when this == R524Xlarge => onR524Xlarge(),
            _ when this == R5Metal => onR5Metal(),
            _ when this == R5ALarge => onR5ALarge(),
            _ when this == R5AXlarge => onR5AXlarge(),
            _ when this == R5A2Xlarge => onR5A2Xlarge(),
            _ when this == R5A4Xlarge => onR5A4Xlarge(),
            _ when this == R5A8Xlarge => onR5A8Xlarge(),
            _ when this == R5A12Xlarge => onR5A12Xlarge(),
            _ when this == R5A16Xlarge => onR5A16Xlarge(),
            _ when this == R5A24Xlarge => onR5A24Xlarge(),
            _ when this == R5AdLarge => onR5AdLarge(),
            _ when this == R5AdXlarge => onR5AdXlarge(),
            _ when this == R5Ad2Xlarge => onR5Ad2Xlarge(),
            _ when this == R5Ad4Xlarge => onR5Ad4Xlarge(),
            _ when this == R5Ad8Xlarge => onR5Ad8Xlarge(),
            _ when this == R5Ad12Xlarge => onR5Ad12Xlarge(),
            _ when this == R5Ad16Xlarge => onR5Ad16Xlarge(),
            _ when this == R5Ad24Xlarge => onR5Ad24Xlarge(),
            _ when this == R5BLarge => onR5BLarge(),
            _ when this == R5BXlarge => onR5BXlarge(),
            _ when this == R5B2Xlarge => onR5B2Xlarge(),
            _ when this == R5B4Xlarge => onR5B4Xlarge(),
            _ when this == R5B8Xlarge => onR5B8Xlarge(),
            _ when this == R5B12Xlarge => onR5B12Xlarge(),
            _ when this == R5B16Xlarge => onR5B16Xlarge(),
            _ when this == R5B24Xlarge => onR5B24Xlarge(),
            _ when this == R5BMetal => onR5BMetal(),
            _ when this == R5DLarge => onR5DLarge(),
            _ when this == R5DXlarge => onR5DXlarge(),
            _ when this == R5D2Xlarge => onR5D2Xlarge(),
            _ when this == R5D4Xlarge => onR5D4Xlarge(),
            _ when this == R5D8Xlarge => onR5D8Xlarge(),
            _ when this == R5D12Xlarge => onR5D12Xlarge(),
            _ when this == R5D16Xlarge => onR5D16Xlarge(),
            _ when this == R5D24Xlarge => onR5D24Xlarge(),
            _ when this == R5DMetal => onR5DMetal(),
            _ when this == R5DnLarge => onR5DnLarge(),
            _ when this == R5DnXlarge => onR5DnXlarge(),
            _ when this == R5Dn2Xlarge => onR5Dn2Xlarge(),
            _ when this == R5Dn4Xlarge => onR5Dn4Xlarge(),
            _ when this == R5Dn8Xlarge => onR5Dn8Xlarge(),
            _ when this == R5Dn12Xlarge => onR5Dn12Xlarge(),
            _ when this == R5Dn16Xlarge => onR5Dn16Xlarge(),
            _ when this == R5Dn24Xlarge => onR5Dn24Xlarge(),
            _ when this == R5DnMetal => onR5DnMetal(),
            _ when this == R5NLarge => onR5NLarge(),
            _ when this == R5NXlarge => onR5NXlarge(),
            _ when this == R5N2Xlarge => onR5N2Xlarge(),
            _ when this == R5N4Xlarge => onR5N4Xlarge(),
            _ when this == R5N8Xlarge => onR5N8Xlarge(),
            _ when this == R5N12Xlarge => onR5N12Xlarge(),
            _ when this == R5N16Xlarge => onR5N16Xlarge(),
            _ when this == R5N24Xlarge => onR5N24Xlarge(),
            _ when this == R5NMetal => onR5NMetal(),
            _ when this == R6GMedium => onR6GMedium(),
            _ when this == R6GLarge => onR6GLarge(),
            _ when this == R6GXlarge => onR6GXlarge(),
            _ when this == R6G2Xlarge => onR6G2Xlarge(),
            _ when this == R6G4Xlarge => onR6G4Xlarge(),
            _ when this == R6G8Xlarge => onR6G8Xlarge(),
            _ when this == R6G12Xlarge => onR6G12Xlarge(),
            _ when this == R6G16Xlarge => onR6G16Xlarge(),
            _ when this == R6GMetal => onR6GMetal(),
            _ when this == R6GdMedium => onR6GdMedium(),
            _ when this == R6GdLarge => onR6GdLarge(),
            _ when this == R6GdXlarge => onR6GdXlarge(),
            _ when this == R6Gd2Xlarge => onR6Gd2Xlarge(),
            _ when this == R6Gd4Xlarge => onR6Gd4Xlarge(),
            _ when this == R6Gd8Xlarge => onR6Gd8Xlarge(),
            _ when this == R6Gd12Xlarge => onR6Gd12Xlarge(),
            _ when this == R6Gd16Xlarge => onR6Gd16Xlarge(),
            _ when this == R6GdMetal => onR6GdMetal(),
            _ when this == R6ILarge => onR6ILarge(),
            _ when this == R6IXlarge => onR6IXlarge(),
            _ when this == R6I2Xlarge => onR6I2Xlarge(),
            _ when this == R6I4Xlarge => onR6I4Xlarge(),
            _ when this == R6I8Xlarge => onR6I8Xlarge(),
            _ when this == R6I12Xlarge => onR6I12Xlarge(),
            _ when this == R6I16Xlarge => onR6I16Xlarge(),
            _ when this == R6I24Xlarge => onR6I24Xlarge(),
            _ when this == R6I32Xlarge => onR6I32Xlarge(),
            _ when this == R6IMetal => onR6IMetal(),
            _ when this == T1Micro => onT1Micro(),
            _ when this == T2Nano => onT2Nano(),
            _ when this == T2Micro => onT2Micro(),
            _ when this == T2Small => onT2Small(),
            _ when this == T2Medium => onT2Medium(),
            _ when this == T2Large => onT2Large(),
            _ when this == T2Xlarge => onT2Xlarge(),
            _ when this == T22Xlarge => onT22Xlarge(),
            _ when this == T3Nano => onT3Nano(),
            _ when this == T3Micro => onT3Micro(),
            _ when this == T3Small => onT3Small(),
            _ when this == T3Medium => onT3Medium(),
            _ when this == T3Large => onT3Large(),
            _ when this == T3Xlarge => onT3Xlarge(),
            _ when this == T32Xlarge => onT32Xlarge(),
            _ when this == T3ANano => onT3ANano(),
            _ when this == T3AMicro => onT3AMicro(),
            _ when this == T3ASmall => onT3ASmall(),
            _ when this == T3AMedium => onT3AMedium(),
            _ when this == T3ALarge => onT3ALarge(),
            _ when this == T3AXlarge => onT3AXlarge(),
            _ when this == T3A2Xlarge => onT3A2Xlarge(),
            _ when this == T4GNano => onT4GNano(),
            _ when this == T4GMicro => onT4GMicro(),
            _ when this == T4GSmall => onT4GSmall(),
            _ when this == T4GMedium => onT4GMedium(),
            _ when this == T4GLarge => onT4GLarge(),
            _ when this == T4GXlarge => onT4GXlarge(),
            _ when this == T4G2Xlarge => onT4G2Xlarge(),
            _ when this == U6Tb156Xlarge => onU6Tb156Xlarge(),
            _ when this == U6Tb1112Xlarge => onU6Tb1112Xlarge(),
            _ when this == U9Tb1112Xlarge => onU9Tb1112Xlarge(),
            _ when this == U12Tb1112Xlarge => onU12Tb1112Xlarge(),
            _ when this == U6Tb1Metal => onU6Tb1Metal(),
            _ when this == U9Tb1Metal => onU9Tb1Metal(),
            _ when this == U12Tb1Metal => onU12Tb1Metal(),
            _ when this == U18Tb1Metal => onU18Tb1Metal(),
            _ when this == U24Tb1Metal => onU24Tb1Metal(),
            _ when this == Vt13Xlarge => onVt13Xlarge(),
            _ when this == Vt16Xlarge => onVt16Xlarge(),
            _ when this == Vt124Xlarge => onVt124Xlarge(),
            _ when this == X116Xlarge => onX116Xlarge(),
            _ when this == X132Xlarge => onX132Xlarge(),
            _ when this == X1EXlarge => onX1EXlarge(),
            _ when this == X1E2Xlarge => onX1E2Xlarge(),
            _ when this == X1E4Xlarge => onX1E4Xlarge(),
            _ when this == X1E8Xlarge => onX1E8Xlarge(),
            _ when this == X1E16Xlarge => onX1E16Xlarge(),
            _ when this == X1E32Xlarge => onX1E32Xlarge(),
            _ when this == X2Iezn2Xlarge => onX2Iezn2Xlarge(),
            _ when this == X2Iezn4Xlarge => onX2Iezn4Xlarge(),
            _ when this == X2Iezn6Xlarge => onX2Iezn6Xlarge(),
            _ when this == X2Iezn8Xlarge => onX2Iezn8Xlarge(),
            _ when this == X2Iezn12Xlarge => onX2Iezn12Xlarge(),
            _ when this == X2IeznMetal => onX2IeznMetal(),
            _ when this == X2GdMedium => onX2GdMedium(),
            _ when this == X2GdLarge => onX2GdLarge(),
            _ when this == X2GdXlarge => onX2GdXlarge(),
            _ when this == X2Gd2Xlarge => onX2Gd2Xlarge(),
            _ when this == X2Gd4Xlarge => onX2Gd4Xlarge(),
            _ when this == X2Gd8Xlarge => onX2Gd8Xlarge(),
            _ when this == X2Gd12Xlarge => onX2Gd12Xlarge(),
            _ when this == X2Gd16Xlarge => onX2Gd16Xlarge(),
            _ when this == X2GdMetal => onX2GdMetal(),
            _ when this == Z1DLarge => onZ1DLarge(),
            _ when this == Z1DXlarge => onZ1DXlarge(),
            _ when this == Z1D2Xlarge => onZ1D2Xlarge(),
            _ when this == Z1D3Xlarge => onZ1D3Xlarge(),
            _ when this == Z1D6Xlarge => onZ1D6Xlarge(),
            _ when this == Z1D12Xlarge => onZ1D12Xlarge(),
            _ when this == Z1DMetal => onZ1DMetal(),
            _ when this == X2Idn16Xlarge => onX2Idn16Xlarge(),
            _ when this == X2Idn24Xlarge => onX2Idn24Xlarge(),
            _ when this == X2Idn32Xlarge => onX2Idn32Xlarge(),
            _ when this == X2IednXlarge => onX2IednXlarge(),
            _ when this == X2Iedn2Xlarge => onX2Iedn2Xlarge(),
            _ when this == X2Iedn4Xlarge => onX2Iedn4Xlarge(),
            _ when this == X2Iedn8Xlarge => onX2Iedn8Xlarge(),
            _ when this == X2Iedn16Xlarge => onX2Iedn16Xlarge(),
            _ when this == X2Iedn24Xlarge => onX2Iedn24Xlarge(),
            _ when this == X2Iedn32Xlarge => onX2Iedn32Xlarge(),
            _ when this == C6ALarge => onC6ALarge(),
            _ when this == C6AXlarge => onC6AXlarge(),
            _ when this == C6A2Xlarge => onC6A2Xlarge(),
            _ when this == C6A4Xlarge => onC6A4Xlarge(),
            _ when this == C6A8Xlarge => onC6A8Xlarge(),
            _ when this == C6A12Xlarge => onC6A12Xlarge(),
            _ when this == C6A16Xlarge => onC6A16Xlarge(),
            _ when this == C6A24Xlarge => onC6A24Xlarge(),
            _ when this == C6A32Xlarge => onC6A32Xlarge(),
            _ when this == C6A48Xlarge => onC6A48Xlarge(),
            _ when this == C6AMetal => onC6AMetal(),
            _ when this == M6AMetal => onM6AMetal(),
            _ when this == I4ILarge => onI4ILarge(),
            _ when this == I4IXlarge => onI4IXlarge(),
            _ when this == I4I2Xlarge => onI4I2Xlarge(),
            _ when this == I4I4Xlarge => onI4I4Xlarge(),
            _ when this == I4I8Xlarge => onI4I8Xlarge(),
            _ when this == I4I16Xlarge => onI4I16Xlarge(),
            _ when this == I4I32Xlarge => onI4I32Xlarge(),
            _ when this == I4IMetal => onI4IMetal(),
            _ when this == X2IdnMetal => onX2IdnMetal(),
            _ when this == X2IednMetal => onX2IednMetal(),
            _ when this == C7GMedium => onC7GMedium(),
            _ when this == C7GLarge => onC7GLarge(),
            _ when this == C7GXlarge => onC7GXlarge(),
            _ when this == C7G2Xlarge => onC7G2Xlarge(),
            _ when this == C7G4Xlarge => onC7G4Xlarge(),
            _ when this == C7G8Xlarge => onC7G8Xlarge(),
            _ when this == C7G12Xlarge => onC7G12Xlarge(),
            _ when this == C7G16Xlarge => onC7G16Xlarge(),
            _ when this == Mac2Metal => onMac2Metal(),
            _ when this == C6IdLarge => onC6IdLarge(),
            _ when this == C6IdXlarge => onC6IdXlarge(),
            _ when this == C6Id2Xlarge => onC6Id2Xlarge(),
            _ when this == C6Id4Xlarge => onC6Id4Xlarge(),
            _ when this == C6Id8Xlarge => onC6Id8Xlarge(),
            _ when this == C6Id12Xlarge => onC6Id12Xlarge(),
            _ when this == C6Id16Xlarge => onC6Id16Xlarge(),
            _ when this == C6Id24Xlarge => onC6Id24Xlarge(),
            _ when this == C6Id32Xlarge => onC6Id32Xlarge(),
            _ when this == C6IdMetal => onC6IdMetal(),
            _ when this == M6IdLarge => onM6IdLarge(),
            _ when this == M6IdXlarge => onM6IdXlarge(),
            _ when this == M6Id2Xlarge => onM6Id2Xlarge(),
            _ when this == M6Id4Xlarge => onM6Id4Xlarge(),
            _ when this == M6Id8Xlarge => onM6Id8Xlarge(),
            _ when this == M6Id12Xlarge => onM6Id12Xlarge(),
            _ when this == M6Id16Xlarge => onM6Id16Xlarge(),
            _ when this == M6Id24Xlarge => onM6Id24Xlarge(),
            _ when this == M6Id32Xlarge => onM6Id32Xlarge(),
            _ when this == M6IdMetal => onM6IdMetal(),
            _ when this == R6IdLarge => onR6IdLarge(),
            _ when this == R6IdXlarge => onR6IdXlarge(),
            _ when this == R6Id2Xlarge => onR6Id2Xlarge(),
            _ when this == R6Id4Xlarge => onR6Id4Xlarge(),
            _ when this == R6Id8Xlarge => onR6Id8Xlarge(),
            _ when this == R6Id12Xlarge => onR6Id12Xlarge(),
            _ when this == R6Id16Xlarge => onR6Id16Xlarge(),
            _ when this == R6Id24Xlarge => onR6Id24Xlarge(),
            _ when this == R6Id32Xlarge => onR6Id32Xlarge(),
            _ when this == R6IdMetal => onR6IdMetal(),
            _ when this == R6ALarge => onR6ALarge(),
            _ when this == R6AXlarge => onR6AXlarge(),
            _ when this == R6A2Xlarge => onR6A2Xlarge(),
            _ when this == R6A4Xlarge => onR6A4Xlarge(),
            _ when this == R6A8Xlarge => onR6A8Xlarge(),
            _ when this == R6A12Xlarge => onR6A12Xlarge(),
            _ when this == R6A16Xlarge => onR6A16Xlarge(),
            _ when this == R6A24Xlarge => onR6A24Xlarge(),
            _ when this == R6A32Xlarge => onR6A32Xlarge(),
            _ when this == R6A48Xlarge => onR6A48Xlarge(),
            _ when this == R6AMetal => onR6AMetal(),
            _ when this == P4De24Xlarge => onP4De24Xlarge(),
            _ when this == U3Tb156Xlarge => onU3Tb156Xlarge(),
            _ when this == U18Tb1112Xlarge => onU18Tb1112Xlarge(),
            _ when this == U24Tb1112Xlarge => onU24Tb1112Xlarge(),
            _ when this == Trn12Xlarge => onTrn12Xlarge(),
            _ when this == Trn132Xlarge => onTrn132Xlarge(),
            _ when this == Hpc6Id32Xlarge => onHpc6Id32Xlarge(),
            _ when this == C6InLarge => onC6InLarge(),
            _ when this == C6InXlarge => onC6InXlarge(),
            _ when this == C6In2Xlarge => onC6In2Xlarge(),
            _ when this == C6In4Xlarge => onC6In4Xlarge(),
            _ when this == C6In8Xlarge => onC6In8Xlarge(),
            _ when this == C6In12Xlarge => onC6In12Xlarge(),
            _ when this == C6In16Xlarge => onC6In16Xlarge(),
            _ when this == C6In24Xlarge => onC6In24Xlarge(),
            _ when this == C6In32Xlarge => onC6In32Xlarge(),
            _ when this == M6InLarge => onM6InLarge(),
            _ when this == M6InXlarge => onM6InXlarge(),
            _ when this == M6In2Xlarge => onM6In2Xlarge(),
            _ when this == M6In4Xlarge => onM6In4Xlarge(),
            _ when this == M6In8Xlarge => onM6In8Xlarge(),
            _ when this == M6In12Xlarge => onM6In12Xlarge(),
            _ when this == M6In16Xlarge => onM6In16Xlarge(),
            _ when this == M6In24Xlarge => onM6In24Xlarge(),
            _ when this == M6In32Xlarge => onM6In32Xlarge(),
            _ when this == M6IdnLarge => onM6IdnLarge(),
            _ when this == M6IdnXlarge => onM6IdnXlarge(),
            _ when this == M6Idn2Xlarge => onM6Idn2Xlarge(),
            _ when this == M6Idn4Xlarge => onM6Idn4Xlarge(),
            _ when this == M6Idn8Xlarge => onM6Idn8Xlarge(),
            _ when this == M6Idn12Xlarge => onM6Idn12Xlarge(),
            _ when this == M6Idn16Xlarge => onM6Idn16Xlarge(),
            _ when this == M6Idn24Xlarge => onM6Idn24Xlarge(),
            _ when this == M6Idn32Xlarge => onM6Idn32Xlarge(),
            _ when this == R6InLarge => onR6InLarge(),
            _ when this == R6InXlarge => onR6InXlarge(),
            _ when this == R6In2Xlarge => onR6In2Xlarge(),
            _ when this == R6In4Xlarge => onR6In4Xlarge(),
            _ when this == R6In8Xlarge => onR6In8Xlarge(),
            _ when this == R6In12Xlarge => onR6In12Xlarge(),
            _ when this == R6In16Xlarge => onR6In16Xlarge(),
            _ when this == R6In24Xlarge => onR6In24Xlarge(),
            _ when this == R6In32Xlarge => onR6In32Xlarge(),
            _ when this == R6IdnLarge => onR6IdnLarge(),
            _ when this == R6IdnXlarge => onR6IdnXlarge(),
            _ when this == R6Idn2Xlarge => onR6Idn2Xlarge(),
            _ when this == R6Idn4Xlarge => onR6Idn4Xlarge(),
            _ when this == R6Idn8Xlarge => onR6Idn8Xlarge(),
            _ when this == R6Idn12Xlarge => onR6Idn12Xlarge(),
            _ when this == R6Idn16Xlarge => onR6Idn16Xlarge(),
            _ when this == R6Idn24Xlarge => onR6Idn24Xlarge(),
            _ when this == R6Idn32Xlarge => onR6Idn32Xlarge(),
            _ when this == C7GMetal => onC7GMetal(),
            _ when this == M7GMedium => onM7GMedium(),
            _ when this == M7GLarge => onM7GLarge(),
            _ when this == M7GXlarge => onM7GXlarge(),
            _ when this == M7G2Xlarge => onM7G2Xlarge(),
            _ when this == M7G4Xlarge => onM7G4Xlarge(),
            _ when this == M7G8Xlarge => onM7G8Xlarge(),
            _ when this == M7G12Xlarge => onM7G12Xlarge(),
            _ when this == M7G16Xlarge => onM7G16Xlarge(),
            _ when this == M7GMetal => onM7GMetal(),
            _ when this == R7GMedium => onR7GMedium(),
            _ when this == R7GLarge => onR7GLarge(),
            _ when this == R7GXlarge => onR7GXlarge(),
            _ when this == R7G2Xlarge => onR7G2Xlarge(),
            _ when this == R7G4Xlarge => onR7G4Xlarge(),
            _ when this == R7G8Xlarge => onR7G8Xlarge(),
            _ when this == R7G12Xlarge => onR7G12Xlarge(),
            _ when this == R7G16Xlarge => onR7G16Xlarge(),
            _ when this == R7GMetal => onR7GMetal(),
            _ when this == C6InMetal => onC6InMetal(),
            _ when this == M6InMetal => onM6InMetal(),
            _ when this == M6IdnMetal => onM6IdnMetal(),
            _ when this == R6InMetal => onR6InMetal(),
            _ when this == R6IdnMetal => onR6IdnMetal(),
            _ when this == Inf2Xlarge => onInf2Xlarge(),
            _ when this == Inf28Xlarge => onInf28Xlarge(),
            _ when this == Inf224Xlarge => onInf224Xlarge(),
            _ when this == Inf248Xlarge => onInf248Xlarge(),
            _ when this == Trn1N32Xlarge => onTrn1N32Xlarge(),
            _ when this == I4GLarge => onI4GLarge(),
            _ when this == I4GXlarge => onI4GXlarge(),
            _ when this == I4G2Xlarge => onI4G2Xlarge(),
            _ when this == I4G4Xlarge => onI4G4Xlarge(),
            _ when this == I4G8Xlarge => onI4G8Xlarge(),
            _ when this == I4G16Xlarge => onI4G16Xlarge(),
            _ when this == Hpc7G4Xlarge => onHpc7G4Xlarge(),
            _ when this == Hpc7G8Xlarge => onHpc7G8Xlarge(),
            _ when this == Hpc7G16Xlarge => onHpc7G16Xlarge(),
            _ when this == C7GnMedium => onC7GnMedium(),
            _ when this == C7GnLarge => onC7GnLarge(),
            _ when this == C7GnXlarge => onC7GnXlarge(),
            _ when this == C7Gn2Xlarge => onC7Gn2Xlarge(),
            _ when this == C7Gn4Xlarge => onC7Gn4Xlarge(),
            _ when this == C7Gn8Xlarge => onC7Gn8Xlarge(),
            _ when this == C7Gn12Xlarge => onC7Gn12Xlarge(),
            _ when this == C7Gn16Xlarge => onC7Gn16Xlarge(),
            _ when this == P548Xlarge => onP548Xlarge(),
            _ when this == M7ILarge => onM7ILarge(),
            _ when this == M7IXlarge => onM7IXlarge(),
            _ when this == M7I2Xlarge => onM7I2Xlarge(),
            _ when this == M7I4Xlarge => onM7I4Xlarge(),
            _ when this == M7I8Xlarge => onM7I8Xlarge(),
            _ when this == M7I12Xlarge => onM7I12Xlarge(),
            _ when this == M7I16Xlarge => onM7I16Xlarge(),
            _ when this == M7I24Xlarge => onM7I24Xlarge(),
            _ when this == M7I48Xlarge => onM7I48Xlarge(),
            _ when this == M7IFlexLarge => onM7IFlexLarge(),
            _ when this == M7IFlexXlarge => onM7IFlexXlarge(),
            _ when this == M7IFlex2Xlarge => onM7IFlex2Xlarge(),
            _ when this == M7IFlex4Xlarge => onM7IFlex4Xlarge(),
            _ when this == M7IFlex8Xlarge => onM7IFlex8Xlarge(),
            _ when this == M7AMedium => onM7AMedium(),
            _ when this == M7ALarge => onM7ALarge(),
            _ when this == M7AXlarge => onM7AXlarge(),
            _ when this == M7A2Xlarge => onM7A2Xlarge(),
            _ when this == M7A4Xlarge => onM7A4Xlarge(),
            _ when this == M7A8Xlarge => onM7A8Xlarge(),
            _ when this == M7A12Xlarge => onM7A12Xlarge(),
            _ when this == M7A16Xlarge => onM7A16Xlarge(),
            _ when this == M7A24Xlarge => onM7A24Xlarge(),
            _ when this == M7A32Xlarge => onM7A32Xlarge(),
            _ when this == M7A48Xlarge => onM7A48Xlarge(),
            _ when this == M7AMetal48Xl => onM7AMetal48Xl(),
            _ when this == Hpc7A12Xlarge => onHpc7A12Xlarge(),
            _ when this == Hpc7A24Xlarge => onHpc7A24Xlarge(),
            _ when this == Hpc7A48Xlarge => onHpc7A48Xlarge(),
            _ when this == Hpc7A96Xlarge => onHpc7A96Xlarge(),
            _ when this == C7GdMedium => onC7GdMedium(),
            _ when this == C7GdLarge => onC7GdLarge(),
            _ when this == C7GdXlarge => onC7GdXlarge(),
            _ when this == C7Gd2Xlarge => onC7Gd2Xlarge(),
            _ when this == C7Gd4Xlarge => onC7Gd4Xlarge(),
            _ when this == C7Gd8Xlarge => onC7Gd8Xlarge(),
            _ when this == C7Gd12Xlarge => onC7Gd12Xlarge(),
            _ when this == C7Gd16Xlarge => onC7Gd16Xlarge(),
            _ when this == M7GdMedium => onM7GdMedium(),
            _ when this == M7GdLarge => onM7GdLarge(),
            _ when this == M7GdXlarge => onM7GdXlarge(),
            _ when this == M7Gd2Xlarge => onM7Gd2Xlarge(),
            _ when this == M7Gd4Xlarge => onM7Gd4Xlarge(),
            _ when this == M7Gd8Xlarge => onM7Gd8Xlarge(),
            _ when this == M7Gd12Xlarge => onM7Gd12Xlarge(),
            _ when this == M7Gd16Xlarge => onM7Gd16Xlarge(),
            _ when this == R7GdMedium => onR7GdMedium(),
            _ when this == R7GdLarge => onR7GdLarge(),
            _ when this == R7GdXlarge => onR7GdXlarge(),
            _ when this == R7Gd2Xlarge => onR7Gd2Xlarge(),
            _ when this == R7Gd4Xlarge => onR7Gd4Xlarge(),
            _ when this == R7Gd8Xlarge => onR7Gd8Xlarge(),
            _ when this == R7Gd12Xlarge => onR7Gd12Xlarge(),
            _ when this == R7Gd16Xlarge => onR7Gd16Xlarge(),
            _ when this == R7AMedium => onR7AMedium(),
            _ when this == R7ALarge => onR7ALarge(),
            _ when this == R7AXlarge => onR7AXlarge(),
            _ when this == R7A2Xlarge => onR7A2Xlarge(),
            _ when this == R7A4Xlarge => onR7A4Xlarge(),
            _ when this == R7A8Xlarge => onR7A8Xlarge(),
            _ when this == R7A12Xlarge => onR7A12Xlarge(),
            _ when this == R7A16Xlarge => onR7A16Xlarge(),
            _ when this == R7A24Xlarge => onR7A24Xlarge(),
            _ when this == R7A32Xlarge => onR7A32Xlarge(),
            _ when this == R7A48Xlarge => onR7A48Xlarge(),
            _ when this == C7ILarge => onC7ILarge(),
            _ when this == C7IXlarge => onC7IXlarge(),
            _ when this == C7I2Xlarge => onC7I2Xlarge(),
            _ when this == C7I4Xlarge => onC7I4Xlarge(),
            _ when this == C7I8Xlarge => onC7I8Xlarge(),
            _ when this == C7I12Xlarge => onC7I12Xlarge(),
            _ when this == C7I16Xlarge => onC7I16Xlarge(),
            _ when this == C7I24Xlarge => onC7I24Xlarge(),
            _ when this == C7I48Xlarge => onC7I48Xlarge(),
            _ when this == Mac2M2ProMetal => onMac2M2ProMetal(),
            _ when this == R7IzLarge => onR7IzLarge(),
            _ when this == R7IzXlarge => onR7IzXlarge(),
            _ when this == R7Iz2Xlarge => onR7Iz2Xlarge(),
            _ when this == R7Iz4Xlarge => onR7Iz4Xlarge(),
            _ when this == R7Iz8Xlarge => onR7Iz8Xlarge(),
            _ when this == R7Iz12Xlarge => onR7Iz12Xlarge(),
            _ when this == R7Iz16Xlarge => onR7Iz16Xlarge(),
            _ when this == R7Iz32Xlarge => onR7Iz32Xlarge(),
            _ when this == C7AMedium => onC7AMedium(),
            _ when this == C7ALarge => onC7ALarge(),
            _ when this == C7AXlarge => onC7AXlarge(),
            _ when this == C7A2Xlarge => onC7A2Xlarge(),
            _ when this == C7A4Xlarge => onC7A4Xlarge(),
            _ when this == C7A8Xlarge => onC7A8Xlarge(),
            _ when this == C7A12Xlarge => onC7A12Xlarge(),
            _ when this == C7A16Xlarge => onC7A16Xlarge(),
            _ when this == C7A24Xlarge => onC7A24Xlarge(),
            _ when this == C7A32Xlarge => onC7A32Xlarge(),
            _ when this == C7A48Xlarge => onC7A48Xlarge(),
            _ when this == C7AMetal48Xl => onC7AMetal48Xl(),
            _ when this == R7AMetal48Xl => onR7AMetal48Xl(),
            _ when this == R7ILarge => onR7ILarge(),
            _ when this == R7IXlarge => onR7IXlarge(),
            _ when this == R7I2Xlarge => onR7I2Xlarge(),
            _ when this == R7I4Xlarge => onR7I4Xlarge(),
            _ when this == R7I8Xlarge => onR7I8Xlarge(),
            _ when this == R7I12Xlarge => onR7I12Xlarge(),
            _ when this == R7I16Xlarge => onR7I16Xlarge(),
            _ when this == R7I24Xlarge => onR7I24Xlarge(),
            _ when this == R7I48Xlarge => onR7I48Xlarge(),
            _ when this == Dl2Q24Xlarge => onDl2Q24Xlarge(),
            _ when this == Mac2M2Metal => onMac2M2Metal(),
            _ when this == I4I12Xlarge => onI4I12Xlarge(),
            _ when this == I4I24Xlarge => onI4I24Xlarge(),
            _ when this == C7IMetal24Xl => onC7IMetal24Xl(),
            _ when this == C7IMetal48Xl => onC7IMetal48Xl(),
            _ when this == M7IMetal24Xl => onM7IMetal24Xl(),
            _ when this == M7IMetal48Xl => onM7IMetal48Xl(),
            _ when this == R7IMetal24Xl => onR7IMetal24Xl(),
            _ when this == R7IMetal48Xl => onR7IMetal48Xl(),
            _ when this == R7IzMetal16Xl => onR7IzMetal16Xl(),
            _ when this == R7IzMetal32Xl => onR7IzMetal32Xl(),
            _ when this == C7GdMetal => onC7GdMetal(),
            _ when this == M7GdMetal => onM7GdMetal(),
            _ when this == R7GdMetal => onR7GdMetal(),
            _ when this == G6Xlarge => onG6Xlarge(),
            _ when this == G62Xlarge => onG62Xlarge(),
            _ when this == G64Xlarge => onG64Xlarge(),
            _ when this == G68Xlarge => onG68Xlarge(),
            _ when this == G612Xlarge => onG612Xlarge(),
            _ when this == G616Xlarge => onG616Xlarge(),
            _ when this == G624Xlarge => onG624Xlarge(),
            _ when this == G648Xlarge => onG648Xlarge(),
            _ when this == Gr64Xlarge => onGr64Xlarge(),
            _ when this == Gr68Xlarge => onGr68Xlarge(),
            _ when this == C7IFlexLarge => onC7IFlexLarge(),
            _ when this == C7IFlexXlarge => onC7IFlexXlarge(),
            _ when this == C7IFlex2Xlarge => onC7IFlex2Xlarge(),
            _ when this == C7IFlex4Xlarge => onC7IFlex4Xlarge(),
            _ when this == C7IFlex8Xlarge => onC7IFlex8Xlarge(),
            _ when this == U7I12Tb224Xlarge => onU7I12Tb224Xlarge(),
            _ when this == U7In16Tb224Xlarge => onU7In16Tb224Xlarge(),
            _ when this == U7In24Tb224Xlarge => onU7In24Tb224Xlarge(),
            _ when this == U7In32Tb224Xlarge => onU7In32Tb224Xlarge(),
            _ when this == U7Ib12Tb224Xlarge => onU7Ib12Tb224Xlarge(),
            _ when this == C7GnMetal => onC7GnMetal(),
            _ when this == R8GMedium => onR8GMedium(),
            _ when this == R8GLarge => onR8GLarge(),
            _ when this == R8GXlarge => onR8GXlarge(),
            _ when this == R8G2Xlarge => onR8G2Xlarge(),
            _ when this == R8G4Xlarge => onR8G4Xlarge(),
            _ when this == R8G8Xlarge => onR8G8Xlarge(),
            _ when this == R8G12Xlarge => onR8G12Xlarge(),
            _ when this == R8G16Xlarge => onR8G16Xlarge(),
            _ when this == R8G24Xlarge => onR8G24Xlarge(),
            _ when this == R8G48Xlarge => onR8G48Xlarge(),
            _ when this == R8GMetal24Xl => onR8GMetal24Xl(),
            _ when this == R8GMetal48Xl => onR8GMetal48Xl(),
            _ when this == Mac2M1UltraMetal => onMac2M1UltraMetal(),
            _ when this == G6EXlarge => onG6EXlarge(),
            _ when this == G6E2Xlarge => onG6E2Xlarge(),
            _ when this == G6E4Xlarge => onG6E4Xlarge(),
            _ when this == G6E8Xlarge => onG6E8Xlarge(),
            _ when this == G6E12Xlarge => onG6E12Xlarge(),
            _ when this == G6E16Xlarge => onG6E16Xlarge(),
            _ when this == G6E24Xlarge => onG6E24Xlarge(),
            _ when this == G6E48Xlarge => onG6E48Xlarge(),
            _ when this == C8GMedium => onC8GMedium(),
            _ when this == C8GLarge => onC8GLarge(),
            _ when this == C8GXlarge => onC8GXlarge(),
            _ when this == C8G2Xlarge => onC8G2Xlarge(),
            _ when this == C8G4Xlarge => onC8G4Xlarge(),
            _ when this == C8G8Xlarge => onC8G8Xlarge(),
            _ when this == C8G12Xlarge => onC8G12Xlarge(),
            _ when this == C8G16Xlarge => onC8G16Xlarge(),
            _ when this == C8G24Xlarge => onC8G24Xlarge(),
            _ when this == C8G48Xlarge => onC8G48Xlarge(),
            _ when this == C8GMetal24Xl => onC8GMetal24Xl(),
            _ when this == C8GMetal48Xl => onC8GMetal48Xl(),
            _ when this == M8GMedium => onM8GMedium(),
            _ when this == M8GLarge => onM8GLarge(),
            _ when this == M8GXlarge => onM8GXlarge(),
            _ when this == M8G2Xlarge => onM8G2Xlarge(),
            _ when this == M8G4Xlarge => onM8G4Xlarge(),
            _ when this == M8G8Xlarge => onM8G8Xlarge(),
            _ when this == M8G12Xlarge => onM8G12Xlarge(),
            _ when this == M8G16Xlarge => onM8G16Xlarge(),
            _ when this == M8G24Xlarge => onM8G24Xlarge(),
            _ when this == M8G48Xlarge => onM8G48Xlarge(),
            _ when this == M8GMetal24Xl => onM8GMetal24Xl(),
            _ when this == M8GMetal48Xl => onM8GMetal48Xl(),
            _ when this == X8GMedium => onX8GMedium(),
            _ when this == X8GLarge => onX8GLarge(),
            _ when this == X8GXlarge => onX8GXlarge(),
            _ when this == X8G2Xlarge => onX8G2Xlarge(),
            _ when this == X8G4Xlarge => onX8G4Xlarge(),
            _ when this == X8G8Xlarge => onX8G8Xlarge(),
            _ when this == X8G12Xlarge => onX8G12Xlarge(),
            _ when this == X8G16Xlarge => onX8G16Xlarge(),
            _ when this == X8G24Xlarge => onX8G24Xlarge(),
            _ when this == X8G48Xlarge => onX8G48Xlarge(),
            _ when this == X8GMetal24Xl => onX8GMetal24Xl(),
            _ when this == X8GMetal48Xl => onX8GMetal48Xl(),
            _ when this == I7IeLarge => onI7IeLarge(),
            _ when this == I7IeXlarge => onI7IeXlarge(),
            _ when this == I7Ie2Xlarge => onI7Ie2Xlarge(),
            _ when this == I7Ie3Xlarge => onI7Ie3Xlarge(),
            _ when this == I7Ie6Xlarge => onI7Ie6Xlarge(),
            _ when this == I7Ie12Xlarge => onI7Ie12Xlarge(),
            _ when this == I7Ie18Xlarge => onI7Ie18Xlarge(),
            _ when this == I7Ie24Xlarge => onI7Ie24Xlarge(),
            _ when this == I7Ie48Xlarge => onI7Ie48Xlarge(),
            _ when this == I8GLarge => onI8GLarge(),
            _ when this == I8GXlarge => onI8GXlarge(),
            _ when this == I8G2Xlarge => onI8G2Xlarge(),
            _ when this == I8G4Xlarge => onI8G4Xlarge(),
            _ when this == I8G8Xlarge => onI8G8Xlarge(),
            _ when this == I8G12Xlarge => onI8G12Xlarge(),
            _ when this == I8G16Xlarge => onI8G16Xlarge(),
            _ when this == I8G24Xlarge => onI8G24Xlarge(),
            _ when this == I8GMetal24Xl => onI8GMetal24Xl(),
            _ when this == U7I6Tb112Xlarge => onU7I6Tb112Xlarge(),
            _ when this == U7I8Tb112Xlarge => onU7I8Tb112Xlarge(),
            _ when this == U7Inh32Tb480Xlarge => onU7Inh32Tb480Xlarge(),
            _ when this == P5E48Xlarge => onP5E48Xlarge(),
            _ when this == P5En48Xlarge => onP5En48Xlarge(),
            _ when this == F212Xlarge => onF212Xlarge(),
            _ when this == F248Xlarge => onF248Xlarge(),
            _ when this == Trn248Xlarge => onTrn248Xlarge(),
            _ when this == C7IFlex12Xlarge => onC7IFlex12Xlarge(),
            _ when this == C7IFlex16Xlarge => onC7IFlex16Xlarge(),
            _ when this == M7IFlex12Xlarge => onM7IFlex12Xlarge(),
            _ when this == M7IFlex16Xlarge => onM7IFlex16Xlarge(),
            _ when this == I7IeMetal24Xl => onI7IeMetal24Xl(),
            _ when this == I7IeMetal48Xl => onI7IeMetal48Xl(),
            _ when this == I8G48Xlarge => onI8G48Xlarge(),
            _ when this == C8GdMedium => onC8GdMedium(),
            _ when this == C8GdLarge => onC8GdLarge(),
            _ when this == C8GdXlarge => onC8GdXlarge(),
            _ when this == C8Gd2Xlarge => onC8Gd2Xlarge(),
            _ when this == C8Gd4Xlarge => onC8Gd4Xlarge(),
            _ when this == C8Gd8Xlarge => onC8Gd8Xlarge(),
            _ when this == C8Gd12Xlarge => onC8Gd12Xlarge(),
            _ when this == C8Gd16Xlarge => onC8Gd16Xlarge(),
            _ when this == C8Gd24Xlarge => onC8Gd24Xlarge(),
            _ when this == C8Gd48Xlarge => onC8Gd48Xlarge(),
            _ when this == C8GdMetal24Xl => onC8GdMetal24Xl(),
            _ when this == C8GdMetal48Xl => onC8GdMetal48Xl(),
            _ when this == I7ILarge => onI7ILarge(),
            _ when this == I7IXlarge => onI7IXlarge(),
            _ when this == I7I2Xlarge => onI7I2Xlarge(),
            _ when this == I7I4Xlarge => onI7I4Xlarge(),
            _ when this == I7I8Xlarge => onI7I8Xlarge(),
            _ when this == I7I12Xlarge => onI7I12Xlarge(),
            _ when this == I7I16Xlarge => onI7I16Xlarge(),
            _ when this == I7I24Xlarge => onI7I24Xlarge(),
            _ when this == I7I48Xlarge => onI7I48Xlarge(),
            _ when this == I7IMetal24Xl => onI7IMetal24Xl(),
            _ when this == I7IMetal48Xl => onI7IMetal48Xl(),
            _ when this == P6B20048Xlarge => onP6B20048Xlarge(),
            _ when this == M8GdMedium => onM8GdMedium(),
            _ when this == M8GdLarge => onM8GdLarge(),
            _ when this == M8GdXlarge => onM8GdXlarge(),
            _ when this == M8Gd2Xlarge => onM8Gd2Xlarge(),
            _ when this == M8Gd4Xlarge => onM8Gd4Xlarge(),
            _ when this == M8Gd8Xlarge => onM8Gd8Xlarge(),
            _ when this == M8Gd12Xlarge => onM8Gd12Xlarge(),
            _ when this == M8Gd16Xlarge => onM8Gd16Xlarge(),
            _ when this == M8Gd24Xlarge => onM8Gd24Xlarge(),
            _ when this == M8Gd48Xlarge => onM8Gd48Xlarge(),
            _ when this == M8GdMetal24Xl => onM8GdMetal24Xl(),
            _ when this == M8GdMetal48Xl => onM8GdMetal48Xl(),
            _ when this == R8GdMedium => onR8GdMedium(),
            _ when this == R8GdLarge => onR8GdLarge(),
            _ when this == R8GdXlarge => onR8GdXlarge(),
            _ when this == R8Gd2Xlarge => onR8Gd2Xlarge(),
            _ when this == R8Gd4Xlarge => onR8Gd4Xlarge(),
            _ when this == R8Gd8Xlarge => onR8Gd8Xlarge(),
            _ when this == R8Gd12Xlarge => onR8Gd12Xlarge(),
            _ when this == R8Gd16Xlarge => onR8Gd16Xlarge(),
            _ when this == R8Gd24Xlarge => onR8Gd24Xlarge(),
            _ when this == R8Gd48Xlarge => onR8Gd48Xlarge(),
            _ when this == R8GdMetal24Xl => onR8GdMetal24Xl(),
            _ when this == R8GdMetal48Xl => onR8GdMetal48Xl(),
            _ when this == C8GnMedium => onC8GnMedium(),
            _ when this == C8GnLarge => onC8GnLarge(),
            _ when this == C8GnXlarge => onC8GnXlarge(),
            _ when this == C8Gn2Xlarge => onC8Gn2Xlarge(),
            _ when this == C8Gn4Xlarge => onC8Gn4Xlarge(),
            _ when this == C8Gn8Xlarge => onC8Gn8Xlarge(),
            _ when this == C8Gn12Xlarge => onC8Gn12Xlarge(),
            _ when this == C8Gn16Xlarge => onC8Gn16Xlarge(),
            _ when this == C8Gn24Xlarge => onC8Gn24Xlarge(),
            _ when this == C8Gn48Xlarge => onC8Gn48Xlarge(),
            _ when this == C8GnMetal24Xl => onC8GnMetal24Xl(),
            _ when this == C8GnMetal48Xl => onC8GnMetal48Xl(),
            _ when this == F26Xlarge => onF26Xlarge(),
            _ when this == P6EGb20036Xlarge => onP6EGb20036Xlarge(),
            _ when this == G6FLarge => onG6FLarge(),
            _ when this == G6FXlarge => onG6FXlarge(),
            _ when this == G6F2Xlarge => onG6F2Xlarge(),
            _ when this == G6F4Xlarge => onG6F4Xlarge(),
            _ when this == Gr6F4Xlarge => onGr6F4Xlarge(),
            _ when this == P54Xlarge => onP54Xlarge(),
            _ when this == R8ILarge => onR8ILarge(),
            _ when this == R8IXlarge => onR8IXlarge(),
            _ when this == R8I2Xlarge => onR8I2Xlarge(),
            _ when this == R8I4Xlarge => onR8I4Xlarge(),
            _ when this == R8I8Xlarge => onR8I8Xlarge(),
            _ when this == R8I12Xlarge => onR8I12Xlarge(),
            _ when this == R8I16Xlarge => onR8I16Xlarge(),
            _ when this == R8I24Xlarge => onR8I24Xlarge(),
            _ when this == R8I32Xlarge => onR8I32Xlarge(),
            _ when this == R8I48Xlarge => onR8I48Xlarge(),
            _ when this == R8I96Xlarge => onR8I96Xlarge(),
            _ when this == R8IMetal48Xl => onR8IMetal48Xl(),
            _ when this == R8IMetal96Xl => onR8IMetal96Xl(),
            _ when this == R8IFlexLarge => onR8IFlexLarge(),
            _ when this == R8IFlexXlarge => onR8IFlexXlarge(),
            _ when this == R8IFlex2Xlarge => onR8IFlex2Xlarge(),
            _ when this == R8IFlex4Xlarge => onR8IFlex4Xlarge(),
            _ when this == R8IFlex8Xlarge => onR8IFlex8Xlarge(),
            _ when this == R8IFlex12Xlarge => onR8IFlex12Xlarge(),
            _ when this == R8IFlex16Xlarge => onR8IFlex16Xlarge(),
            _ when this == M8ILarge => onM8ILarge(),
            _ when this == M8IXlarge => onM8IXlarge(),
            _ when this == M8I2Xlarge => onM8I2Xlarge(),
            _ when this == M8I4Xlarge => onM8I4Xlarge(),
            _ when this == M8I8Xlarge => onM8I8Xlarge(),
            _ when this == M8I12Xlarge => onM8I12Xlarge(),
            _ when this == M8I16Xlarge => onM8I16Xlarge(),
            _ when this == M8I24Xlarge => onM8I24Xlarge(),
            _ when this == M8I32Xlarge => onM8I32Xlarge(),
            _ when this == M8I48Xlarge => onM8I48Xlarge(),
            _ when this == M8I96Xlarge => onM8I96Xlarge(),
            _ when this == M8IMetal48Xl => onM8IMetal48Xl(),
            _ when this == M8IMetal96Xl => onM8IMetal96Xl(),
            _ when this == M8IFlexLarge => onM8IFlexLarge(),
            _ when this == M8IFlexXlarge => onM8IFlexXlarge(),
            _ when this == M8IFlex2Xlarge => onM8IFlex2Xlarge(),
            _ when this == M8IFlex4Xlarge => onM8IFlex4Xlarge(),
            _ when this == M8IFlex8Xlarge => onM8IFlex8Xlarge(),
            _ when this == M8IFlex12Xlarge => onM8IFlex12Xlarge(),
            _ when this == M8IFlex16Xlarge => onM8IFlex16Xlarge(),
            _ when this == I8GeLarge => onI8GeLarge(),
            _ when this == I8GeXlarge => onI8GeXlarge(),
            _ when this == I8Ge2Xlarge => onI8Ge2Xlarge(),
            _ when this == I8Ge3Xlarge => onI8Ge3Xlarge(),
            _ when this == I8Ge6Xlarge => onI8Ge6Xlarge(),
            _ when this == I8Ge12Xlarge => onI8Ge12Xlarge(),
            _ when this == I8Ge18Xlarge => onI8Ge18Xlarge(),
            _ when this == I8Ge24Xlarge => onI8Ge24Xlarge(),
            _ when this == I8Ge48Xlarge => onI8Ge48Xlarge(),
            _ when this == I8GeMetal24Xl => onI8GeMetal24Xl(),
            _ when this == I8GeMetal48Xl => onI8GeMetal48Xl(),
            _ when this == MacM4Metal => onMacM4Metal(),
            _ when this == MacM4ProMetal => onMacM4ProMetal(),
            _ when this == R8GnMedium => onR8GnMedium(),
            _ when this == R8GnLarge => onR8GnLarge(),
            _ when this == R8GnXlarge => onR8GnXlarge(),
            _ when this == R8Gn2Xlarge => onR8Gn2Xlarge(),
            _ when this == R8Gn4Xlarge => onR8Gn4Xlarge(),
            _ when this == R8Gn8Xlarge => onR8Gn8Xlarge(),
            _ when this == R8Gn12Xlarge => onR8Gn12Xlarge(),
            _ when this == R8Gn16Xlarge => onR8Gn16Xlarge(),
            _ when this == R8Gn24Xlarge => onR8Gn24Xlarge(),
            _ when this == R8Gn48Xlarge => onR8Gn48Xlarge(),
            _ when this == R8GnMetal24Xl => onR8GnMetal24Xl(),
            _ when this == R8GnMetal48Xl => onR8GnMetal48Xl(),
            _ when this == C8ILarge => onC8ILarge(),
            _ when this == C8IXlarge => onC8IXlarge(),
            _ when this == C8I2Xlarge => onC8I2Xlarge(),
            _ when this == C8I4Xlarge => onC8I4Xlarge(),
            _ when this == C8I8Xlarge => onC8I8Xlarge(),
            _ when this == C8I12Xlarge => onC8I12Xlarge(),
            _ when this == C8I16Xlarge => onC8I16Xlarge(),
            _ when this == C8I24Xlarge => onC8I24Xlarge(),
            _ when this == C8I32Xlarge => onC8I32Xlarge(),
            _ when this == C8I48Xlarge => onC8I48Xlarge(),
            _ when this == C8I96Xlarge => onC8I96Xlarge(),
            _ when this == C8IMetal48Xl => onC8IMetal48Xl(),
            _ when this == C8IMetal96Xl => onC8IMetal96Xl(),
            _ when this == C8IFlexLarge => onC8IFlexLarge(),
            _ when this == C8IFlexXlarge => onC8IFlexXlarge(),
            _ when this == C8IFlex2Xlarge => onC8IFlex2Xlarge(),
            _ when this == C8IFlex4Xlarge => onC8IFlex4Xlarge(),
            _ when this == C8IFlex8Xlarge => onC8IFlex8Xlarge(),
            _ when this == C8IFlex12Xlarge => onC8IFlex12Xlarge(),
            _ when this == C8IFlex16Xlarge => onC8IFlex16Xlarge(),
            _ when this == R8GbMedium => onR8GbMedium(),
            _ when this == R8GbLarge => onR8GbLarge(),
            _ when this == R8GbXlarge => onR8GbXlarge(),
            _ when this == R8Gb2Xlarge => onR8Gb2Xlarge(),
            _ when this == R8Gb4Xlarge => onR8Gb4Xlarge(),
            _ when this == R8Gb8Xlarge => onR8Gb8Xlarge(),
            _ when this == R8Gb12Xlarge => onR8Gb12Xlarge(),
            _ when this == R8Gb16Xlarge => onR8Gb16Xlarge(),
            _ when this == R8Gb24Xlarge => onR8Gb24Xlarge(),
            _ when this == R8GbMetal24Xl => onR8GbMetal24Xl(),
            _ when this == M8AMedium => onM8AMedium(),
            _ when this == M8ALarge => onM8ALarge(),
            _ when this == M8AXlarge => onM8AXlarge(),
            _ when this == M8A2Xlarge => onM8A2Xlarge(),
            _ when this == M8A4Xlarge => onM8A4Xlarge(),
            _ when this == M8A8Xlarge => onM8A8Xlarge(),
            _ when this == M8A12Xlarge => onM8A12Xlarge(),
            _ when this == M8A16Xlarge => onM8A16Xlarge(),
            _ when this == M8A24Xlarge => onM8A24Xlarge(),
            _ when this == M8A48Xlarge => onM8A48Xlarge(),
            _ when this == M8AMetal24Xl => onM8AMetal24Xl(),
            _ when this == M8AMetal48Xl => onM8AMetal48Xl(),
            _ when this == Trn23Xlarge => onTrn23Xlarge(),
            _ when this == R8AMedium => onR8AMedium(),
            _ when this == R8ALarge => onR8ALarge(),
            _ when this == R8AXlarge => onR8AXlarge(),
            _ when this == R8A2Xlarge => onR8A2Xlarge(),
            _ when this == R8A4Xlarge => onR8A4Xlarge(),
            _ when this == R8A8Xlarge => onR8A8Xlarge(),
            _ when this == R8A12Xlarge => onR8A12Xlarge(),
            _ when this == R8A16Xlarge => onR8A16Xlarge(),
            _ when this == R8A24Xlarge => onR8A24Xlarge(),
            _ when this == R8A48Xlarge => onR8A48Xlarge(),
            _ when this == R8AMetal24Xl => onR8AMetal24Xl(),
            _ when this == R8AMetal48Xl => onR8AMetal48Xl(),
            _ when this == P6B30048Xlarge => onP6B30048Xlarge(),
            _ when this == C8AMedium => onC8AMedium(),
            _ when this == C8ALarge => onC8ALarge(),
            _ when this == C8AXlarge => onC8AXlarge(),
            _ when this == C8A2Xlarge => onC8A2Xlarge(),
            _ when this == C8A4Xlarge => onC8A4Xlarge(),
            _ when this == C8A8Xlarge => onC8A8Xlarge(),
            _ when this == C8A12Xlarge => onC8A12Xlarge(),
            _ when this == C8A16Xlarge => onC8A16Xlarge(),
            _ when this == C8A24Xlarge => onC8A24Xlarge(),
            _ when this == C8A48Xlarge => onC8A48Xlarge(),
            _ when this == C8AMetal24Xl => onC8AMetal24Xl(),
            _ when this == C8AMetal48Xl => onC8AMetal48Xl(),
            _ when this == C8Gb12Xlarge => onC8Gb12Xlarge(),
            _ when this == C8Gb16Xlarge => onC8Gb16Xlarge(),
            _ when this == C8Gb24Xlarge => onC8Gb24Xlarge(),
            _ when this == C8Gb2Xlarge => onC8Gb2Xlarge(),
            _ when this == C8Gb4Xlarge => onC8Gb4Xlarge(),
            _ when this == C8Gb8Xlarge => onC8Gb8Xlarge(),
            _ when this == C8GbLarge => onC8GbLarge(),
            _ when this == C8GbMedium => onC8GbMedium(),
            _ when this == C8GbMetal24Xl => onC8GbMetal24Xl(),
            _ when this == C8GbXlarge => onC8GbXlarge(),
            _ when this == C8Gb48Xlarge => onC8Gb48Xlarge(),
            _ when this == C8GbMetal48Xl => onC8GbMetal48Xl(),
            _ when this == M8Gb12Xlarge => onM8Gb12Xlarge(),
            _ when this == M8Gb16Xlarge => onM8Gb16Xlarge(),
            _ when this == M8Gb24Xlarge => onM8Gb24Xlarge(),
            _ when this == M8Gb2Xlarge => onM8Gb2Xlarge(),
            _ when this == M8Gb4Xlarge => onM8Gb4Xlarge(),
            _ when this == M8Gb8Xlarge => onM8Gb8Xlarge(),
            _ when this == M8GbLarge => onM8GbLarge(),
            _ when this == M8GbMedium => onM8GbMedium(),
            _ when this == M8GbXlarge => onM8GbXlarge(),
            _ when this == M8Gb48Xlarge => onM8Gb48Xlarge(),
            _ when this == M8GbMetal24Xl => onM8GbMetal24Xl(),
            _ when this == M8GbMetal48Xl => onM8GbMetal48Xl(),
            _ when this == M8Gn12Xlarge => onM8Gn12Xlarge(),
            _ when this == M8Gn16Xlarge => onM8Gn16Xlarge(),
            _ when this == M8Gn24Xlarge => onM8Gn24Xlarge(),
            _ when this == M8Gn2Xlarge => onM8Gn2Xlarge(),
            _ when this == M8Gn48Xlarge => onM8Gn48Xlarge(),
            _ when this == M8Gn4Xlarge => onM8Gn4Xlarge(),
            _ when this == M8Gn8Xlarge => onM8Gn8Xlarge(),
            _ when this == M8GnLarge => onM8GnLarge(),
            _ when this == M8GnMedium => onM8GnMedium(),
            _ when this == M8GnXlarge => onM8GnXlarge(),
            _ when this == M8GnMetal24Xl => onM8GnMetal24Xl(),
            _ when this == M8GnMetal48Xl => onM8GnMetal48Xl(),
            _ when this == X8Aedz12Xlarge => onX8Aedz12Xlarge(),
            _ when this == X8Aedz24Xlarge => onX8Aedz24Xlarge(),
            _ when this == X8Aedz3Xlarge => onX8Aedz3Xlarge(),
            _ when this == X8Aedz6Xlarge => onX8Aedz6Xlarge(),
            _ when this == X8AedzLarge => onX8AedzLarge(),
            _ when this == X8AedzMetal12Xl => onX8AedzMetal12Xl(),
            _ when this == X8AedzMetal24Xl => onX8AedzMetal24Xl(),
            _ when this == X8AedzXlarge => onX8AedzXlarge(),
            _ when this == M8AznMedium => onM8AznMedium(),
            _ when this == M8AznLarge => onM8AznLarge(),
            _ when this == M8AznXlarge => onM8AznXlarge(),
            _ when this == M8Azn3Xlarge => onM8Azn3Xlarge(),
            _ when this == M8Azn6Xlarge => onM8Azn6Xlarge(),
            _ when this == M8Azn12Xlarge => onM8Azn12Xlarge(),
            _ when this == M8Azn24Xlarge => onM8Azn24Xlarge(),
            _ when this == M8AznMetal12Xl => onM8AznMetal12Xl(),
            _ when this == M8AznMetal24Xl => onM8AznMetal24Xl(),
            _ when this == X8ILarge => onX8ILarge(),
            _ when this == X8IXlarge => onX8IXlarge(),
            _ when this == X8I2Xlarge => onX8I2Xlarge(),
            _ when this == X8I4Xlarge => onX8I4Xlarge(),
            _ when this == X8I8Xlarge => onX8I8Xlarge(),
            _ when this == X8I12Xlarge => onX8I12Xlarge(),
            _ when this == X8I16Xlarge => onX8I16Xlarge(),
            _ when this == X8I24Xlarge => onX8I24Xlarge(),
            _ when this == X8I32Xlarge => onX8I32Xlarge(),
            _ when this == X8I48Xlarge => onX8I48Xlarge(),
            _ when this == X8I64Xlarge => onX8I64Xlarge(),
            _ when this == X8I96Xlarge => onX8I96Xlarge(),
            _ when this == X8IMetal48Xl => onX8IMetal48Xl(),
            _ when this == X8IMetal96Xl => onX8IMetal96Xl(),
            _ when this == MacM4MaxMetal => onMacM4MaxMetal(),
            _ when this == G7E2Xlarge => onG7E2Xlarge(),
            _ when this == G7E4Xlarge => onG7E4Xlarge(),
            _ when this == G7E8Xlarge => onG7E8Xlarge(),
            _ when this == G7E12Xlarge => onG7E12Xlarge(),
            _ when this == G7E24Xlarge => onG7E24Xlarge(),
            _ when this == G7E48Xlarge => onG7E48Xlarge(),
            _ when this == R8IdLarge => onR8IdLarge(),
            _ when this == R8IdXlarge => onR8IdXlarge(),
            _ when this == R8Id2Xlarge => onR8Id2Xlarge(),
            _ when this == R8Id4Xlarge => onR8Id4Xlarge(),
            _ when this == R8Id8Xlarge => onR8Id8Xlarge(),
            _ when this == R8Id12Xlarge => onR8Id12Xlarge(),
            _ when this == R8Id16Xlarge => onR8Id16Xlarge(),
            _ when this == R8Id24Xlarge => onR8Id24Xlarge(),
            _ when this == R8Id32Xlarge => onR8Id32Xlarge(),
            _ when this == R8Id48Xlarge => onR8Id48Xlarge(),
            _ when this == R8Id96Xlarge => onR8Id96Xlarge(),
            _ when this == R8IdMetal48Xl => onR8IdMetal48Xl(),
            _ when this == R8IdMetal96Xl => onR8IdMetal96Xl(),
            _ when this == C8IdLarge => onC8IdLarge(),
            _ when this == C8IdXlarge => onC8IdXlarge(),
            _ when this == C8Id2Xlarge => onC8Id2Xlarge(),
            _ when this == C8Id4Xlarge => onC8Id4Xlarge(),
            _ when this == C8Id8Xlarge => onC8Id8Xlarge(),
            _ when this == C8Id12Xlarge => onC8Id12Xlarge(),
            _ when this == C8Id16Xlarge => onC8Id16Xlarge(),
            _ when this == C8Id24Xlarge => onC8Id24Xlarge(),
            _ when this == C8Id32Xlarge => onC8Id32Xlarge(),
            _ when this == C8Id48Xlarge => onC8Id48Xlarge(),
            _ when this == C8Id96Xlarge => onC8Id96Xlarge(),
            _ when this == C8IdMetal48Xl => onC8IdMetal48Xl(),
            _ when this == C8IdMetal96Xl => onC8IdMetal96Xl(),
            _ when this == M8IdLarge => onM8IdLarge(),
            _ when this == M8IdXlarge => onM8IdXlarge(),
            _ when this == M8Id2Xlarge => onM8Id2Xlarge(),
            _ when this == M8Id4Xlarge => onM8Id4Xlarge(),
            _ when this == M8Id8Xlarge => onM8Id8Xlarge(),
            _ when this == M8Id12Xlarge => onM8Id12Xlarge(),
            _ when this == M8Id16Xlarge => onM8Id16Xlarge(),
            _ when this == M8Id24Xlarge => onM8Id24Xlarge(),
            _ when this == M8Id32Xlarge => onM8Id32Xlarge(),
            _ when this == M8Id48Xlarge => onM8Id48Xlarge(),
            _ when this == M8Id96Xlarge => onM8Id96Xlarge(),
            _ when this == M8IdMetal48Xl => onM8IdMetal48Xl(),
            _ when this == M8IdMetal96Xl => onM8IdMetal96Xl(),
            _ when this == Hpc8A96Xlarge => onHpc8A96Xlarge(),
            _ when this == C8InLarge => onC8InLarge(),
            _ when this == C8InXlarge => onC8InXlarge(),
            _ when this == C8In2Xlarge => onC8In2Xlarge(),
            _ when this == C8In4Xlarge => onC8In4Xlarge(),
            _ when this == C8In8Xlarge => onC8In8Xlarge(),
            _ when this == C8In12Xlarge => onC8In12Xlarge(),
            _ when this == C8In16Xlarge => onC8In16Xlarge(),
            _ when this == C8In24Xlarge => onC8In24Xlarge(),
            _ when this == C8In32Xlarge => onC8In32Xlarge(),
            _ when this == C8In48Xlarge => onC8In48Xlarge(),
            _ when this == C8In96Xlarge => onC8In96Xlarge(),
            _ when this == C8InMetal48Xl => onC8InMetal48Xl(),
            _ when this == C8InMetal96Xl => onC8InMetal96Xl(),
            _ when this == C8IbLarge => onC8IbLarge(),
            _ when this == C8IbXlarge => onC8IbXlarge(),
            _ when this == C8Ib2Xlarge => onC8Ib2Xlarge(),
            _ when this == C8Ib4Xlarge => onC8Ib4Xlarge(),
            _ when this == C8Ib8Xlarge => onC8Ib8Xlarge(),
            _ when this == C8Ib12Xlarge => onC8Ib12Xlarge(),
            _ when this == C8Ib16Xlarge => onC8Ib16Xlarge(),
            _ when this == C8Ib24Xlarge => onC8Ib24Xlarge(),
            _ when this == C8Ib32Xlarge => onC8Ib32Xlarge(),
            _ when this == C8Ib48Xlarge => onC8Ib48Xlarge(),
            _ when this == C8Ib96Xlarge => onC8Ib96Xlarge(),
            _ when this == C8IbMetal48Xl => onC8IbMetal48Xl(),
            _ when this == C8IbMetal96Xl => onC8IbMetal96Xl(),
            _ when this == R8InLarge => onR8InLarge(),
            _ when this == R8InXlarge => onR8InXlarge(),
            _ when this == R8In2Xlarge => onR8In2Xlarge(),
            _ when this == R8In4Xlarge => onR8In4Xlarge(),
            _ when this == R8In8Xlarge => onR8In8Xlarge(),
            _ when this == R8In12Xlarge => onR8In12Xlarge(),
            _ when this == R8In16Xlarge => onR8In16Xlarge(),
            _ when this == R8In24Xlarge => onR8In24Xlarge(),
            _ when this == R8In32Xlarge => onR8In32Xlarge(),
            _ when this == R8In48Xlarge => onR8In48Xlarge(),
            _ when this == R8In96Xlarge => onR8In96Xlarge(),
            _ when this == R8IbLarge => onR8IbLarge(),
            _ when this == R8IbXlarge => onR8IbXlarge(),
            _ when this == R8Ib2Xlarge => onR8Ib2Xlarge(),
            _ when this == R8Ib4Xlarge => onR8Ib4Xlarge(),
            _ when this == R8Ib8Xlarge => onR8Ib8Xlarge(),
            _ when this == R8Ib12Xlarge => onR8Ib12Xlarge(),
            _ when this == R8Ib16Xlarge => onR8Ib16Xlarge(),
            _ when this == R8Ib24Xlarge => onR8Ib24Xlarge(),
            _ when this == R8Ib32Xlarge => onR8Ib32Xlarge(),
            _ when this == R8Ib48Xlarge => onR8Ib48Xlarge(),
            _ when this == R8Ib96Xlarge => onR8Ib96Xlarge(),
            _ when this == M8InLarge => onM8InLarge(),
            _ when this == M8InXlarge => onM8InXlarge(),
            _ when this == M8In2Xlarge => onM8In2Xlarge(),
            _ when this == M8In4Xlarge => onM8In4Xlarge(),
            _ when this == M8In8Xlarge => onM8In8Xlarge(),
            _ when this == M8In12Xlarge => onM8In12Xlarge(),
            _ when this == M8In16Xlarge => onM8In16Xlarge(),
            _ when this == M8In24Xlarge => onM8In24Xlarge(),
            _ when this == M8In32Xlarge => onM8In32Xlarge(),
            _ when this == M8In48Xlarge => onM8In48Xlarge(),
            _ when this == M8In96Xlarge => onM8In96Xlarge(),
            _ when this == M8IbLarge => onM8IbLarge(),
            _ when this == M8IbXlarge => onM8IbXlarge(),
            _ when this == M8Ib2Xlarge => onM8Ib2Xlarge(),
            _ when this == M8Ib4Xlarge => onM8Ib4Xlarge(),
            _ when this == M8Ib8Xlarge => onM8Ib8Xlarge(),
            _ when this == M8Ib12Xlarge => onM8Ib12Xlarge(),
            _ when this == M8Ib16Xlarge => onM8Ib16Xlarge(),
            _ when this == M8Ib24Xlarge => onM8Ib24Xlarge(),
            _ when this == M8Ib32Xlarge => onM8Ib32Xlarge(),
            _ when this == M8Ib48Xlarge => onM8Ib48Xlarge(),
            _ when this == M8Ib96Xlarge => onM8Ib96Xlarge(),
            _ when this == M8IneLarge => onM8IneLarge(),
            _ when this == M8IneXlarge => onM8IneXlarge(),
            _ when this == M8Ine2Xlarge => onM8Ine2Xlarge(),
            _ when this == M8Ine4Xlarge => onM8Ine4Xlarge(),
            _ when this == M8Ine8Xlarge => onM8Ine8Xlarge(),
            _ when this == M8Ine12Xlarge => onM8Ine12Xlarge(),
            _ when this == C8IneLarge => onC8IneLarge(),
            _ when this == C8IneXlarge => onC8IneXlarge(),
            _ when this == C8Ine2Xlarge => onC8Ine2Xlarge(),
            _ when this == C8Ine4Xlarge => onC8Ine4Xlarge(),
            _ when this == C8Ine8Xlarge => onC8Ine8Xlarge(),
            _ when this == C8Ine12Xlarge => onC8Ine12Xlarge(),
            _ when this == M8IdnLarge => onM8IdnLarge(),
            _ when this == M8IdnXlarge => onM8IdnXlarge(),
            _ when this == M8Idn2Xlarge => onM8Idn2Xlarge(),
            _ when this == M8Idn4Xlarge => onM8Idn4Xlarge(),
            _ when this == M8Idn8Xlarge => onM8Idn8Xlarge(),
            _ when this == M8Idn12Xlarge => onM8Idn12Xlarge(),
            _ when this == M8Idn16Xlarge => onM8Idn16Xlarge(),
            _ when this == M8Idn24Xlarge => onM8Idn24Xlarge(),
            _ when this == M8Idn32Xlarge => onM8Idn32Xlarge(),
            _ when this == M8Idn48Xlarge => onM8Idn48Xlarge(),
            _ when this == M8Idn96Xlarge => onM8Idn96Xlarge(),
            _ when this == R8IdnLarge => onR8IdnLarge(),
            _ when this == R8IdnXlarge => onR8IdnXlarge(),
            _ when this == R8Idn2Xlarge => onR8Idn2Xlarge(),
            _ when this == R8Idn4Xlarge => onR8Idn4Xlarge(),
            _ when this == R8Idn8Xlarge => onR8Idn8Xlarge(),
            _ when this == R8Idn12Xlarge => onR8Idn12Xlarge(),
            _ when this == R8Idn16Xlarge => onR8Idn16Xlarge(),
            _ when this == R8Idn24Xlarge => onR8Idn24Xlarge(),
            _ when this == R8Idn32Xlarge => onR8Idn32Xlarge(),
            _ when this == R8Idn48Xlarge => onR8Idn48Xlarge(),
            _ when this == R8Idn96Xlarge => onR8Idn96Xlarge(),
            _ when this == M8IdbLarge => onM8IdbLarge(),
            _ when this == M8IdbXlarge => onM8IdbXlarge(),
            _ when this == M8Idb2Xlarge => onM8Idb2Xlarge(),
            _ when this == M8Idb4Xlarge => onM8Idb4Xlarge(),
            _ when this == M8Idb8Xlarge => onM8Idb8Xlarge(),
            _ when this == M8Idb12Xlarge => onM8Idb12Xlarge(),
            _ when this == M8Idb16Xlarge => onM8Idb16Xlarge(),
            _ when this == M8Idb24Xlarge => onM8Idb24Xlarge(),
            _ when this == M8Idb32Xlarge => onM8Idb32Xlarge(),
            _ when this == M8Idb48Xlarge => onM8Idb48Xlarge(),
            _ when this == M8Idb96Xlarge => onM8Idb96Xlarge(),
            _ when this == R8IdbLarge => onR8IdbLarge(),
            _ when this == R8IdbXlarge => onR8IdbXlarge(),
            _ when this == R8Idb2Xlarge => onR8Idb2Xlarge(),
            _ when this == R8Idb4Xlarge => onR8Idb4Xlarge(),
            _ when this == R8Idb8Xlarge => onR8Idb8Xlarge(),
            _ when this == R8Idb12Xlarge => onR8Idb12Xlarge(),
            _ when this == R8Idb16Xlarge => onR8Idb16Xlarge(),
            _ when this == R8Idb24Xlarge => onR8Idb24Xlarge(),
            _ when this == R8Idb32Xlarge => onR8Idb32Xlarge(),
            _ when this == R8Idb48Xlarge => onR8Idb48Xlarge(),
            _ when this == R8Idb96Xlarge => onR8Idb96Xlarge(),
            _ when this == MacM3UltraMetal => onMacM3UltraMetal(),
            _ when this == M9GLarge => onM9GLarge(),
            _ when this == M9GXlarge => onM9GXlarge(),
            _ when this == M9G2Xlarge => onM9G2Xlarge(),
            _ when this == M9G4Xlarge => onM9G4Xlarge(),
            _ when this == M9G8Xlarge => onM9G8Xlarge(),
            _ when this == M9G12Xlarge => onM9G12Xlarge(),
            _ when this == M9G16Xlarge => onM9G16Xlarge(),
            _ when this == M9G24Xlarge => onM9G24Xlarge(),
            _ when this == M9G48Xlarge => onM9G48Xlarge(),
            _ when this == M9GMetal24Xl => onM9GMetal24Xl(),
            _ when this == M9GMetal48Xl => onM9GMetal48Xl(),
            _ when this == M9GdLarge => onM9GdLarge(),
            _ when this == M9GdXlarge => onM9GdXlarge(),
            _ when this == M9Gd2Xlarge => onM9Gd2Xlarge(),
            _ when this == M9Gd4Xlarge => onM9Gd4Xlarge(),
            _ when this == M9Gd8Xlarge => onM9Gd8Xlarge(),
            _ when this == M9Gd12Xlarge => onM9Gd12Xlarge(),
            _ when this == M9Gd16Xlarge => onM9Gd16Xlarge(),
            _ when this == M9Gd24Xlarge => onM9Gd24Xlarge(),
            _ when this == M9Gd48Xlarge => onM9Gd48Xlarge(),
            _ when this == M9GdMetal24Xl => onM9GdMetal24Xl(),
            _ when this == M9GdMetal48Xl => onM9GdMetal48Xl(),
            _ when this == R8InMetal48Xl => onR8InMetal48Xl(),
            _ when this == R8InMetal96Xl => onR8InMetal96Xl(),
            _ when this == R8IbMetal48Xl => onR8IbMetal48Xl(),
            _ when this == R8IbMetal96Xl => onR8IbMetal96Xl(),
            _ when this == R8IdnMetal48Xl => onR8IdnMetal48Xl(),
            _ when this == R8IdnMetal96Xl => onR8IdnMetal96Xl(),
            _ when this == R8IdbMetal48Xl => onR8IdbMetal48Xl(),
            _ when this == R8IdbMetal96Xl => onR8IdbMetal96Xl(),
            _ when this == M8InMetal48Xl => onM8InMetal48Xl(),
            _ when this == M8InMetal96Xl => onM8InMetal96Xl(),
            _ when this == M8IbMetal48Xl => onM8IbMetal48Xl(),
            _ when this == M8IbMetal96Xl => onM8IbMetal96Xl(),
            _ when this == M8IdnMetal48Xl => onM8IdnMetal48Xl(),
            _ when this == M8IdnMetal96Xl => onM8IdnMetal96Xl(),
            _ when this == M8IdbMetal48Xl => onM8IdbMetal48Xl(),
            _ when this == M8IdbMetal96Xl => onM8IdbMetal96Xl(),
            _ when this == G72Xlarge => onG72Xlarge(),
            _ when this == G74Xlarge => onG74Xlarge(),
            _ when this == G78Xlarge => onG78Xlarge(),
            _ when this == G712Xlarge => onG712Xlarge(),
            _ when this == G724Xlarge => onG724Xlarge(),
            _ when this == G748Xlarge => onG748Xlarge(),
            _ when this == C9GMedium => onC9GMedium(),
            _ when this == C9GLarge => onC9GLarge(),
            _ when this == C9GXlarge => onC9GXlarge(),
            _ when this == C9G2Xlarge => onC9G2Xlarge(),
            _ when this == C9G4Xlarge => onC9G4Xlarge(),
            _ when this == C9G8Xlarge => onC9G8Xlarge(),
            _ when this == C9G12Xlarge => onC9G12Xlarge(),
            _ when this == C9G16Xlarge => onC9G16Xlarge(),
            _ when this == C9G24Xlarge => onC9G24Xlarge(),
            _ when this == C9G48Xlarge => onC9G48Xlarge(),
            _ when this == C9GMetal48Xl => onC9GMetal48Xl(),
            _ when this == C9GdMedium => onC9GdMedium(),
            _ when this == C9GdLarge => onC9GdLarge(),
            _ when this == C9GdXlarge => onC9GdXlarge(),
            _ when this == C9Gd2Xlarge => onC9Gd2Xlarge(),
            _ when this == C9Gd4Xlarge => onC9Gd4Xlarge(),
            _ when this == C9Gd8Xlarge => onC9Gd8Xlarge(),
            _ when this == C9Gd12Xlarge => onC9Gd12Xlarge(),
            _ when this == C9Gd16Xlarge => onC9Gd16Xlarge(),
            _ when this == C9Gd24Xlarge => onC9Gd24Xlarge(),
            _ when this == C9Gd48Xlarge => onC9Gd48Xlarge(),
            _ when this == C9GdMetal48Xl => onC9GdMetal48Xl(),
            _ when this == R9GMedium => onR9GMedium(),
            _ when this == R9GLarge => onR9GLarge(),
            _ when this == R9GXlarge => onR9GXlarge(),
            _ when this == R9G2Xlarge => onR9G2Xlarge(),
            _ when this == R9G4Xlarge => onR9G4Xlarge(),
            _ when this == R9G8Xlarge => onR9G8Xlarge(),
            _ when this == R9G12Xlarge => onR9G12Xlarge(),
            _ when this == R9G16Xlarge => onR9G16Xlarge(),
            _ when this == R9G24Xlarge => onR9G24Xlarge(),
            _ when this == R9G48Xlarge => onR9G48Xlarge(),
            _ when this == R9GMetal48Xl => onR9GMetal48Xl(),
            _ when this == R9GdMedium => onR9GdMedium(),
            _ when this == R9GdLarge => onR9GdLarge(),
            _ when this == R9GdXlarge => onR9GdXlarge(),
            _ when this == R9Gd2Xlarge => onR9Gd2Xlarge(),
            _ when this == R9Gd4Xlarge => onR9Gd4Xlarge(),
            _ when this == R9Gd8Xlarge => onR9Gd8Xlarge(),
            _ when this == R9Gd12Xlarge => onR9Gd12Xlarge(),
            _ when this == R9Gd16Xlarge => onR9Gd16Xlarge(),
            _ when this == R9Gd24Xlarge => onR9Gd24Xlarge(),
            _ when this == R9Gd48Xlarge => onR9Gd48Xlarge(),
            _ when this == R9GdMetal48Xl => onR9GdMetal48Xl(),
            _ when this == M9GMedium => onM9GMedium(),
            _ when this == T8INano => onT8INano(),
            _ when this == T8IMicro => onT8IMicro(),
            _ when this == T8ISmall => onT8ISmall(),
            _ when this == T8IMedium => onT8IMedium(),
            _ when this == I8GMetal48Xl => onI8GMetal48Xl(),
            _ when this == R8Gb48Xlarge => onR8Gb48Xlarge(),
            _ when this == R8GbMetal48Xl => onR8GbMetal48Xl(),
            _ when this == M9GdMedium => onM9GdMedium(),
            _ when this == Trn2U48Xlarge => onTrn2U48Xlarge(),
            _ => otherwise(Value)
        };

    public void Match(Action onA1Medium,
        Action onA1Large,
        Action onA1Xlarge,
        Action onA12Xlarge,
        Action onA14Xlarge,
        Action onA1Metal,
        Action onC1Medium,
        Action onC1Xlarge,
        Action onC3Large,
        Action onC3Xlarge,
        Action onC32Xlarge,
        Action onC34Xlarge,
        Action onC38Xlarge,
        Action onC4Large,
        Action onC4Xlarge,
        Action onC42Xlarge,
        Action onC44Xlarge,
        Action onC48Xlarge,
        Action onC5Large,
        Action onC5Xlarge,
        Action onC52Xlarge,
        Action onC54Xlarge,
        Action onC59Xlarge,
        Action onC512Xlarge,
        Action onC518Xlarge,
        Action onC524Xlarge,
        Action onC5Metal,
        Action onC5ALarge,
        Action onC5AXlarge,
        Action onC5A2Xlarge,
        Action onC5A4Xlarge,
        Action onC5A8Xlarge,
        Action onC5A12Xlarge,
        Action onC5A16Xlarge,
        Action onC5A24Xlarge,
        Action onC5AdLarge,
        Action onC5AdXlarge,
        Action onC5Ad2Xlarge,
        Action onC5Ad4Xlarge,
        Action onC5Ad8Xlarge,
        Action onC5Ad12Xlarge,
        Action onC5Ad16Xlarge,
        Action onC5Ad24Xlarge,
        Action onC5DLarge,
        Action onC5DXlarge,
        Action onC5D2Xlarge,
        Action onC5D4Xlarge,
        Action onC5D9Xlarge,
        Action onC5D12Xlarge,
        Action onC5D18Xlarge,
        Action onC5D24Xlarge,
        Action onC5DMetal,
        Action onC5NLarge,
        Action onC5NXlarge,
        Action onC5N2Xlarge,
        Action onC5N4Xlarge,
        Action onC5N9Xlarge,
        Action onC5N18Xlarge,
        Action onC5NMetal,
        Action onC6GMedium,
        Action onC6GLarge,
        Action onC6GXlarge,
        Action onC6G2Xlarge,
        Action onC6G4Xlarge,
        Action onC6G8Xlarge,
        Action onC6G12Xlarge,
        Action onC6G16Xlarge,
        Action onC6GMetal,
        Action onC6GdMedium,
        Action onC6GdLarge,
        Action onC6GdXlarge,
        Action onC6Gd2Xlarge,
        Action onC6Gd4Xlarge,
        Action onC6Gd8Xlarge,
        Action onC6Gd12Xlarge,
        Action onC6Gd16Xlarge,
        Action onC6GdMetal,
        Action onC6GnMedium,
        Action onC6GnLarge,
        Action onC6GnXlarge,
        Action onC6Gn2Xlarge,
        Action onC6Gn4Xlarge,
        Action onC6Gn8Xlarge,
        Action onC6Gn12Xlarge,
        Action onC6Gn16Xlarge,
        Action onC6ILarge,
        Action onC6IXlarge,
        Action onC6I2Xlarge,
        Action onC6I4Xlarge,
        Action onC6I8Xlarge,
        Action onC6I12Xlarge,
        Action onC6I16Xlarge,
        Action onC6I24Xlarge,
        Action onC6I32Xlarge,
        Action onC6IMetal,
        Action onCc14Xlarge,
        Action onCc28Xlarge,
        Action onCg14Xlarge,
        Action onCr18Xlarge,
        Action onD2Xlarge,
        Action onD22Xlarge,
        Action onD24Xlarge,
        Action onD28Xlarge,
        Action onD3Xlarge,
        Action onD32Xlarge,
        Action onD34Xlarge,
        Action onD38Xlarge,
        Action onD3EnXlarge,
        Action onD3En2Xlarge,
        Action onD3En4Xlarge,
        Action onD3En6Xlarge,
        Action onD3En8Xlarge,
        Action onD3En12Xlarge,
        Action onDl124Xlarge,
        Action onF12Xlarge,
        Action onF14Xlarge,
        Action onF116Xlarge,
        Action onG22Xlarge,
        Action onG28Xlarge,
        Action onG34Xlarge,
        Action onG38Xlarge,
        Action onG316Xlarge,
        Action onG3SXlarge,
        Action onG4AdXlarge,
        Action onG4Ad2Xlarge,
        Action onG4Ad4Xlarge,
        Action onG4Ad8Xlarge,
        Action onG4Ad16Xlarge,
        Action onG4DnXlarge,
        Action onG4Dn2Xlarge,
        Action onG4Dn4Xlarge,
        Action onG4Dn8Xlarge,
        Action onG4Dn12Xlarge,
        Action onG4Dn16Xlarge,
        Action onG4DnMetal,
        Action onG5Xlarge,
        Action onG52Xlarge,
        Action onG54Xlarge,
        Action onG58Xlarge,
        Action onG512Xlarge,
        Action onG516Xlarge,
        Action onG524Xlarge,
        Action onG548Xlarge,
        Action onG5GXlarge,
        Action onG5G2Xlarge,
        Action onG5G4Xlarge,
        Action onG5G8Xlarge,
        Action onG5G16Xlarge,
        Action onG5GMetal,
        Action onHi14Xlarge,
        Action onHpc6A48Xlarge,
        Action onHs18Xlarge,
        Action onH12Xlarge,
        Action onH14Xlarge,
        Action onH18Xlarge,
        Action onH116Xlarge,
        Action onI2Xlarge,
        Action onI22Xlarge,
        Action onI24Xlarge,
        Action onI28Xlarge,
        Action onI3Large,
        Action onI3Xlarge,
        Action onI32Xlarge,
        Action onI34Xlarge,
        Action onI38Xlarge,
        Action onI316Xlarge,
        Action onI3Metal,
        Action onI3EnLarge,
        Action onI3EnXlarge,
        Action onI3En2Xlarge,
        Action onI3En3Xlarge,
        Action onI3En6Xlarge,
        Action onI3En12Xlarge,
        Action onI3En24Xlarge,
        Action onI3EnMetal,
        Action onIm4GnLarge,
        Action onIm4GnXlarge,
        Action onIm4Gn2Xlarge,
        Action onIm4Gn4Xlarge,
        Action onIm4Gn8Xlarge,
        Action onIm4Gn16Xlarge,
        Action onInf1Xlarge,
        Action onInf12Xlarge,
        Action onInf16Xlarge,
        Action onInf124Xlarge,
        Action onIs4GenMedium,
        Action onIs4GenLarge,
        Action onIs4GenXlarge,
        Action onIs4Gen2Xlarge,
        Action onIs4Gen4Xlarge,
        Action onIs4Gen8Xlarge,
        Action onM1Small,
        Action onM1Medium,
        Action onM1Large,
        Action onM1Xlarge,
        Action onM2Xlarge,
        Action onM22Xlarge,
        Action onM24Xlarge,
        Action onM3Medium,
        Action onM3Large,
        Action onM3Xlarge,
        Action onM32Xlarge,
        Action onM4Large,
        Action onM4Xlarge,
        Action onM42Xlarge,
        Action onM44Xlarge,
        Action onM410Xlarge,
        Action onM416Xlarge,
        Action onM5Large,
        Action onM5Xlarge,
        Action onM52Xlarge,
        Action onM54Xlarge,
        Action onM58Xlarge,
        Action onM512Xlarge,
        Action onM516Xlarge,
        Action onM524Xlarge,
        Action onM5Metal,
        Action onM5ALarge,
        Action onM5AXlarge,
        Action onM5A2Xlarge,
        Action onM5A4Xlarge,
        Action onM5A8Xlarge,
        Action onM5A12Xlarge,
        Action onM5A16Xlarge,
        Action onM5A24Xlarge,
        Action onM5AdLarge,
        Action onM5AdXlarge,
        Action onM5Ad2Xlarge,
        Action onM5Ad4Xlarge,
        Action onM5Ad8Xlarge,
        Action onM5Ad12Xlarge,
        Action onM5Ad16Xlarge,
        Action onM5Ad24Xlarge,
        Action onM5DLarge,
        Action onM5DXlarge,
        Action onM5D2Xlarge,
        Action onM5D4Xlarge,
        Action onM5D8Xlarge,
        Action onM5D12Xlarge,
        Action onM5D16Xlarge,
        Action onM5D24Xlarge,
        Action onM5DMetal,
        Action onM5DnLarge,
        Action onM5DnXlarge,
        Action onM5Dn2Xlarge,
        Action onM5Dn4Xlarge,
        Action onM5Dn8Xlarge,
        Action onM5Dn12Xlarge,
        Action onM5Dn16Xlarge,
        Action onM5Dn24Xlarge,
        Action onM5DnMetal,
        Action onM5NLarge,
        Action onM5NXlarge,
        Action onM5N2Xlarge,
        Action onM5N4Xlarge,
        Action onM5N8Xlarge,
        Action onM5N12Xlarge,
        Action onM5N16Xlarge,
        Action onM5N24Xlarge,
        Action onM5NMetal,
        Action onM5ZnLarge,
        Action onM5ZnXlarge,
        Action onM5Zn2Xlarge,
        Action onM5Zn3Xlarge,
        Action onM5Zn6Xlarge,
        Action onM5Zn12Xlarge,
        Action onM5ZnMetal,
        Action onM6ALarge,
        Action onM6AXlarge,
        Action onM6A2Xlarge,
        Action onM6A4Xlarge,
        Action onM6A8Xlarge,
        Action onM6A12Xlarge,
        Action onM6A16Xlarge,
        Action onM6A24Xlarge,
        Action onM6A32Xlarge,
        Action onM6A48Xlarge,
        Action onM6GMetal,
        Action onM6GMedium,
        Action onM6GLarge,
        Action onM6GXlarge,
        Action onM6G2Xlarge,
        Action onM6G4Xlarge,
        Action onM6G8Xlarge,
        Action onM6G12Xlarge,
        Action onM6G16Xlarge,
        Action onM6GdMetal,
        Action onM6GdMedium,
        Action onM6GdLarge,
        Action onM6GdXlarge,
        Action onM6Gd2Xlarge,
        Action onM6Gd4Xlarge,
        Action onM6Gd8Xlarge,
        Action onM6Gd12Xlarge,
        Action onM6Gd16Xlarge,
        Action onM6ILarge,
        Action onM6IXlarge,
        Action onM6I2Xlarge,
        Action onM6I4Xlarge,
        Action onM6I8Xlarge,
        Action onM6I12Xlarge,
        Action onM6I16Xlarge,
        Action onM6I24Xlarge,
        Action onM6I32Xlarge,
        Action onM6IMetal,
        Action onMac1Metal,
        Action onP2Xlarge,
        Action onP28Xlarge,
        Action onP216Xlarge,
        Action onP32Xlarge,
        Action onP38Xlarge,
        Action onP316Xlarge,
        Action onP3Dn24Xlarge,
        Action onP4D24Xlarge,
        Action onR3Large,
        Action onR3Xlarge,
        Action onR32Xlarge,
        Action onR34Xlarge,
        Action onR38Xlarge,
        Action onR4Large,
        Action onR4Xlarge,
        Action onR42Xlarge,
        Action onR44Xlarge,
        Action onR48Xlarge,
        Action onR416Xlarge,
        Action onR5Large,
        Action onR5Xlarge,
        Action onR52Xlarge,
        Action onR54Xlarge,
        Action onR58Xlarge,
        Action onR512Xlarge,
        Action onR516Xlarge,
        Action onR524Xlarge,
        Action onR5Metal,
        Action onR5ALarge,
        Action onR5AXlarge,
        Action onR5A2Xlarge,
        Action onR5A4Xlarge,
        Action onR5A8Xlarge,
        Action onR5A12Xlarge,
        Action onR5A16Xlarge,
        Action onR5A24Xlarge,
        Action onR5AdLarge,
        Action onR5AdXlarge,
        Action onR5Ad2Xlarge,
        Action onR5Ad4Xlarge,
        Action onR5Ad8Xlarge,
        Action onR5Ad12Xlarge,
        Action onR5Ad16Xlarge,
        Action onR5Ad24Xlarge,
        Action onR5BLarge,
        Action onR5BXlarge,
        Action onR5B2Xlarge,
        Action onR5B4Xlarge,
        Action onR5B8Xlarge,
        Action onR5B12Xlarge,
        Action onR5B16Xlarge,
        Action onR5B24Xlarge,
        Action onR5BMetal,
        Action onR5DLarge,
        Action onR5DXlarge,
        Action onR5D2Xlarge,
        Action onR5D4Xlarge,
        Action onR5D8Xlarge,
        Action onR5D12Xlarge,
        Action onR5D16Xlarge,
        Action onR5D24Xlarge,
        Action onR5DMetal,
        Action onR5DnLarge,
        Action onR5DnXlarge,
        Action onR5Dn2Xlarge,
        Action onR5Dn4Xlarge,
        Action onR5Dn8Xlarge,
        Action onR5Dn12Xlarge,
        Action onR5Dn16Xlarge,
        Action onR5Dn24Xlarge,
        Action onR5DnMetal,
        Action onR5NLarge,
        Action onR5NXlarge,
        Action onR5N2Xlarge,
        Action onR5N4Xlarge,
        Action onR5N8Xlarge,
        Action onR5N12Xlarge,
        Action onR5N16Xlarge,
        Action onR5N24Xlarge,
        Action onR5NMetal,
        Action onR6GMedium,
        Action onR6GLarge,
        Action onR6GXlarge,
        Action onR6G2Xlarge,
        Action onR6G4Xlarge,
        Action onR6G8Xlarge,
        Action onR6G12Xlarge,
        Action onR6G16Xlarge,
        Action onR6GMetal,
        Action onR6GdMedium,
        Action onR6GdLarge,
        Action onR6GdXlarge,
        Action onR6Gd2Xlarge,
        Action onR6Gd4Xlarge,
        Action onR6Gd8Xlarge,
        Action onR6Gd12Xlarge,
        Action onR6Gd16Xlarge,
        Action onR6GdMetal,
        Action onR6ILarge,
        Action onR6IXlarge,
        Action onR6I2Xlarge,
        Action onR6I4Xlarge,
        Action onR6I8Xlarge,
        Action onR6I12Xlarge,
        Action onR6I16Xlarge,
        Action onR6I24Xlarge,
        Action onR6I32Xlarge,
        Action onR6IMetal,
        Action onT1Micro,
        Action onT2Nano,
        Action onT2Micro,
        Action onT2Small,
        Action onT2Medium,
        Action onT2Large,
        Action onT2Xlarge,
        Action onT22Xlarge,
        Action onT3Nano,
        Action onT3Micro,
        Action onT3Small,
        Action onT3Medium,
        Action onT3Large,
        Action onT3Xlarge,
        Action onT32Xlarge,
        Action onT3ANano,
        Action onT3AMicro,
        Action onT3ASmall,
        Action onT3AMedium,
        Action onT3ALarge,
        Action onT3AXlarge,
        Action onT3A2Xlarge,
        Action onT4GNano,
        Action onT4GMicro,
        Action onT4GSmall,
        Action onT4GMedium,
        Action onT4GLarge,
        Action onT4GXlarge,
        Action onT4G2Xlarge,
        Action onU6Tb156Xlarge,
        Action onU6Tb1112Xlarge,
        Action onU9Tb1112Xlarge,
        Action onU12Tb1112Xlarge,
        Action onU6Tb1Metal,
        Action onU9Tb1Metal,
        Action onU12Tb1Metal,
        Action onU18Tb1Metal,
        Action onU24Tb1Metal,
        Action onVt13Xlarge,
        Action onVt16Xlarge,
        Action onVt124Xlarge,
        Action onX116Xlarge,
        Action onX132Xlarge,
        Action onX1EXlarge,
        Action onX1E2Xlarge,
        Action onX1E4Xlarge,
        Action onX1E8Xlarge,
        Action onX1E16Xlarge,
        Action onX1E32Xlarge,
        Action onX2Iezn2Xlarge,
        Action onX2Iezn4Xlarge,
        Action onX2Iezn6Xlarge,
        Action onX2Iezn8Xlarge,
        Action onX2Iezn12Xlarge,
        Action onX2IeznMetal,
        Action onX2GdMedium,
        Action onX2GdLarge,
        Action onX2GdXlarge,
        Action onX2Gd2Xlarge,
        Action onX2Gd4Xlarge,
        Action onX2Gd8Xlarge,
        Action onX2Gd12Xlarge,
        Action onX2Gd16Xlarge,
        Action onX2GdMetal,
        Action onZ1DLarge,
        Action onZ1DXlarge,
        Action onZ1D2Xlarge,
        Action onZ1D3Xlarge,
        Action onZ1D6Xlarge,
        Action onZ1D12Xlarge,
        Action onZ1DMetal,
        Action onX2Idn16Xlarge,
        Action onX2Idn24Xlarge,
        Action onX2Idn32Xlarge,
        Action onX2IednXlarge,
        Action onX2Iedn2Xlarge,
        Action onX2Iedn4Xlarge,
        Action onX2Iedn8Xlarge,
        Action onX2Iedn16Xlarge,
        Action onX2Iedn24Xlarge,
        Action onX2Iedn32Xlarge,
        Action onC6ALarge,
        Action onC6AXlarge,
        Action onC6A2Xlarge,
        Action onC6A4Xlarge,
        Action onC6A8Xlarge,
        Action onC6A12Xlarge,
        Action onC6A16Xlarge,
        Action onC6A24Xlarge,
        Action onC6A32Xlarge,
        Action onC6A48Xlarge,
        Action onC6AMetal,
        Action onM6AMetal,
        Action onI4ILarge,
        Action onI4IXlarge,
        Action onI4I2Xlarge,
        Action onI4I4Xlarge,
        Action onI4I8Xlarge,
        Action onI4I16Xlarge,
        Action onI4I32Xlarge,
        Action onI4IMetal,
        Action onX2IdnMetal,
        Action onX2IednMetal,
        Action onC7GMedium,
        Action onC7GLarge,
        Action onC7GXlarge,
        Action onC7G2Xlarge,
        Action onC7G4Xlarge,
        Action onC7G8Xlarge,
        Action onC7G12Xlarge,
        Action onC7G16Xlarge,
        Action onMac2Metal,
        Action onC6IdLarge,
        Action onC6IdXlarge,
        Action onC6Id2Xlarge,
        Action onC6Id4Xlarge,
        Action onC6Id8Xlarge,
        Action onC6Id12Xlarge,
        Action onC6Id16Xlarge,
        Action onC6Id24Xlarge,
        Action onC6Id32Xlarge,
        Action onC6IdMetal,
        Action onM6IdLarge,
        Action onM6IdXlarge,
        Action onM6Id2Xlarge,
        Action onM6Id4Xlarge,
        Action onM6Id8Xlarge,
        Action onM6Id12Xlarge,
        Action onM6Id16Xlarge,
        Action onM6Id24Xlarge,
        Action onM6Id32Xlarge,
        Action onM6IdMetal,
        Action onR6IdLarge,
        Action onR6IdXlarge,
        Action onR6Id2Xlarge,
        Action onR6Id4Xlarge,
        Action onR6Id8Xlarge,
        Action onR6Id12Xlarge,
        Action onR6Id16Xlarge,
        Action onR6Id24Xlarge,
        Action onR6Id32Xlarge,
        Action onR6IdMetal,
        Action onR6ALarge,
        Action onR6AXlarge,
        Action onR6A2Xlarge,
        Action onR6A4Xlarge,
        Action onR6A8Xlarge,
        Action onR6A12Xlarge,
        Action onR6A16Xlarge,
        Action onR6A24Xlarge,
        Action onR6A32Xlarge,
        Action onR6A48Xlarge,
        Action onR6AMetal,
        Action onP4De24Xlarge,
        Action onU3Tb156Xlarge,
        Action onU18Tb1112Xlarge,
        Action onU24Tb1112Xlarge,
        Action onTrn12Xlarge,
        Action onTrn132Xlarge,
        Action onHpc6Id32Xlarge,
        Action onC6InLarge,
        Action onC6InXlarge,
        Action onC6In2Xlarge,
        Action onC6In4Xlarge,
        Action onC6In8Xlarge,
        Action onC6In12Xlarge,
        Action onC6In16Xlarge,
        Action onC6In24Xlarge,
        Action onC6In32Xlarge,
        Action onM6InLarge,
        Action onM6InXlarge,
        Action onM6In2Xlarge,
        Action onM6In4Xlarge,
        Action onM6In8Xlarge,
        Action onM6In12Xlarge,
        Action onM6In16Xlarge,
        Action onM6In24Xlarge,
        Action onM6In32Xlarge,
        Action onM6IdnLarge,
        Action onM6IdnXlarge,
        Action onM6Idn2Xlarge,
        Action onM6Idn4Xlarge,
        Action onM6Idn8Xlarge,
        Action onM6Idn12Xlarge,
        Action onM6Idn16Xlarge,
        Action onM6Idn24Xlarge,
        Action onM6Idn32Xlarge,
        Action onR6InLarge,
        Action onR6InXlarge,
        Action onR6In2Xlarge,
        Action onR6In4Xlarge,
        Action onR6In8Xlarge,
        Action onR6In12Xlarge,
        Action onR6In16Xlarge,
        Action onR6In24Xlarge,
        Action onR6In32Xlarge,
        Action onR6IdnLarge,
        Action onR6IdnXlarge,
        Action onR6Idn2Xlarge,
        Action onR6Idn4Xlarge,
        Action onR6Idn8Xlarge,
        Action onR6Idn12Xlarge,
        Action onR6Idn16Xlarge,
        Action onR6Idn24Xlarge,
        Action onR6Idn32Xlarge,
        Action onC7GMetal,
        Action onM7GMedium,
        Action onM7GLarge,
        Action onM7GXlarge,
        Action onM7G2Xlarge,
        Action onM7G4Xlarge,
        Action onM7G8Xlarge,
        Action onM7G12Xlarge,
        Action onM7G16Xlarge,
        Action onM7GMetal,
        Action onR7GMedium,
        Action onR7GLarge,
        Action onR7GXlarge,
        Action onR7G2Xlarge,
        Action onR7G4Xlarge,
        Action onR7G8Xlarge,
        Action onR7G12Xlarge,
        Action onR7G16Xlarge,
        Action onR7GMetal,
        Action onC6InMetal,
        Action onM6InMetal,
        Action onM6IdnMetal,
        Action onR6InMetal,
        Action onR6IdnMetal,
        Action onInf2Xlarge,
        Action onInf28Xlarge,
        Action onInf224Xlarge,
        Action onInf248Xlarge,
        Action onTrn1N32Xlarge,
        Action onI4GLarge,
        Action onI4GXlarge,
        Action onI4G2Xlarge,
        Action onI4G4Xlarge,
        Action onI4G8Xlarge,
        Action onI4G16Xlarge,
        Action onHpc7G4Xlarge,
        Action onHpc7G8Xlarge,
        Action onHpc7G16Xlarge,
        Action onC7GnMedium,
        Action onC7GnLarge,
        Action onC7GnXlarge,
        Action onC7Gn2Xlarge,
        Action onC7Gn4Xlarge,
        Action onC7Gn8Xlarge,
        Action onC7Gn12Xlarge,
        Action onC7Gn16Xlarge,
        Action onP548Xlarge,
        Action onM7ILarge,
        Action onM7IXlarge,
        Action onM7I2Xlarge,
        Action onM7I4Xlarge,
        Action onM7I8Xlarge,
        Action onM7I12Xlarge,
        Action onM7I16Xlarge,
        Action onM7I24Xlarge,
        Action onM7I48Xlarge,
        Action onM7IFlexLarge,
        Action onM7IFlexXlarge,
        Action onM7IFlex2Xlarge,
        Action onM7IFlex4Xlarge,
        Action onM7IFlex8Xlarge,
        Action onM7AMedium,
        Action onM7ALarge,
        Action onM7AXlarge,
        Action onM7A2Xlarge,
        Action onM7A4Xlarge,
        Action onM7A8Xlarge,
        Action onM7A12Xlarge,
        Action onM7A16Xlarge,
        Action onM7A24Xlarge,
        Action onM7A32Xlarge,
        Action onM7A48Xlarge,
        Action onM7AMetal48Xl,
        Action onHpc7A12Xlarge,
        Action onHpc7A24Xlarge,
        Action onHpc7A48Xlarge,
        Action onHpc7A96Xlarge,
        Action onC7GdMedium,
        Action onC7GdLarge,
        Action onC7GdXlarge,
        Action onC7Gd2Xlarge,
        Action onC7Gd4Xlarge,
        Action onC7Gd8Xlarge,
        Action onC7Gd12Xlarge,
        Action onC7Gd16Xlarge,
        Action onM7GdMedium,
        Action onM7GdLarge,
        Action onM7GdXlarge,
        Action onM7Gd2Xlarge,
        Action onM7Gd4Xlarge,
        Action onM7Gd8Xlarge,
        Action onM7Gd12Xlarge,
        Action onM7Gd16Xlarge,
        Action onR7GdMedium,
        Action onR7GdLarge,
        Action onR7GdXlarge,
        Action onR7Gd2Xlarge,
        Action onR7Gd4Xlarge,
        Action onR7Gd8Xlarge,
        Action onR7Gd12Xlarge,
        Action onR7Gd16Xlarge,
        Action onR7AMedium,
        Action onR7ALarge,
        Action onR7AXlarge,
        Action onR7A2Xlarge,
        Action onR7A4Xlarge,
        Action onR7A8Xlarge,
        Action onR7A12Xlarge,
        Action onR7A16Xlarge,
        Action onR7A24Xlarge,
        Action onR7A32Xlarge,
        Action onR7A48Xlarge,
        Action onC7ILarge,
        Action onC7IXlarge,
        Action onC7I2Xlarge,
        Action onC7I4Xlarge,
        Action onC7I8Xlarge,
        Action onC7I12Xlarge,
        Action onC7I16Xlarge,
        Action onC7I24Xlarge,
        Action onC7I48Xlarge,
        Action onMac2M2ProMetal,
        Action onR7IzLarge,
        Action onR7IzXlarge,
        Action onR7Iz2Xlarge,
        Action onR7Iz4Xlarge,
        Action onR7Iz8Xlarge,
        Action onR7Iz12Xlarge,
        Action onR7Iz16Xlarge,
        Action onR7Iz32Xlarge,
        Action onC7AMedium,
        Action onC7ALarge,
        Action onC7AXlarge,
        Action onC7A2Xlarge,
        Action onC7A4Xlarge,
        Action onC7A8Xlarge,
        Action onC7A12Xlarge,
        Action onC7A16Xlarge,
        Action onC7A24Xlarge,
        Action onC7A32Xlarge,
        Action onC7A48Xlarge,
        Action onC7AMetal48Xl,
        Action onR7AMetal48Xl,
        Action onR7ILarge,
        Action onR7IXlarge,
        Action onR7I2Xlarge,
        Action onR7I4Xlarge,
        Action onR7I8Xlarge,
        Action onR7I12Xlarge,
        Action onR7I16Xlarge,
        Action onR7I24Xlarge,
        Action onR7I48Xlarge,
        Action onDl2Q24Xlarge,
        Action onMac2M2Metal,
        Action onI4I12Xlarge,
        Action onI4I24Xlarge,
        Action onC7IMetal24Xl,
        Action onC7IMetal48Xl,
        Action onM7IMetal24Xl,
        Action onM7IMetal48Xl,
        Action onR7IMetal24Xl,
        Action onR7IMetal48Xl,
        Action onR7IzMetal16Xl,
        Action onR7IzMetal32Xl,
        Action onC7GdMetal,
        Action onM7GdMetal,
        Action onR7GdMetal,
        Action onG6Xlarge,
        Action onG62Xlarge,
        Action onG64Xlarge,
        Action onG68Xlarge,
        Action onG612Xlarge,
        Action onG616Xlarge,
        Action onG624Xlarge,
        Action onG648Xlarge,
        Action onGr64Xlarge,
        Action onGr68Xlarge,
        Action onC7IFlexLarge,
        Action onC7IFlexXlarge,
        Action onC7IFlex2Xlarge,
        Action onC7IFlex4Xlarge,
        Action onC7IFlex8Xlarge,
        Action onU7I12Tb224Xlarge,
        Action onU7In16Tb224Xlarge,
        Action onU7In24Tb224Xlarge,
        Action onU7In32Tb224Xlarge,
        Action onU7Ib12Tb224Xlarge,
        Action onC7GnMetal,
        Action onR8GMedium,
        Action onR8GLarge,
        Action onR8GXlarge,
        Action onR8G2Xlarge,
        Action onR8G4Xlarge,
        Action onR8G8Xlarge,
        Action onR8G12Xlarge,
        Action onR8G16Xlarge,
        Action onR8G24Xlarge,
        Action onR8G48Xlarge,
        Action onR8GMetal24Xl,
        Action onR8GMetal48Xl,
        Action onMac2M1UltraMetal,
        Action onG6EXlarge,
        Action onG6E2Xlarge,
        Action onG6E4Xlarge,
        Action onG6E8Xlarge,
        Action onG6E12Xlarge,
        Action onG6E16Xlarge,
        Action onG6E24Xlarge,
        Action onG6E48Xlarge,
        Action onC8GMedium,
        Action onC8GLarge,
        Action onC8GXlarge,
        Action onC8G2Xlarge,
        Action onC8G4Xlarge,
        Action onC8G8Xlarge,
        Action onC8G12Xlarge,
        Action onC8G16Xlarge,
        Action onC8G24Xlarge,
        Action onC8G48Xlarge,
        Action onC8GMetal24Xl,
        Action onC8GMetal48Xl,
        Action onM8GMedium,
        Action onM8GLarge,
        Action onM8GXlarge,
        Action onM8G2Xlarge,
        Action onM8G4Xlarge,
        Action onM8G8Xlarge,
        Action onM8G12Xlarge,
        Action onM8G16Xlarge,
        Action onM8G24Xlarge,
        Action onM8G48Xlarge,
        Action onM8GMetal24Xl,
        Action onM8GMetal48Xl,
        Action onX8GMedium,
        Action onX8GLarge,
        Action onX8GXlarge,
        Action onX8G2Xlarge,
        Action onX8G4Xlarge,
        Action onX8G8Xlarge,
        Action onX8G12Xlarge,
        Action onX8G16Xlarge,
        Action onX8G24Xlarge,
        Action onX8G48Xlarge,
        Action onX8GMetal24Xl,
        Action onX8GMetal48Xl,
        Action onI7IeLarge,
        Action onI7IeXlarge,
        Action onI7Ie2Xlarge,
        Action onI7Ie3Xlarge,
        Action onI7Ie6Xlarge,
        Action onI7Ie12Xlarge,
        Action onI7Ie18Xlarge,
        Action onI7Ie24Xlarge,
        Action onI7Ie48Xlarge,
        Action onI8GLarge,
        Action onI8GXlarge,
        Action onI8G2Xlarge,
        Action onI8G4Xlarge,
        Action onI8G8Xlarge,
        Action onI8G12Xlarge,
        Action onI8G16Xlarge,
        Action onI8G24Xlarge,
        Action onI8GMetal24Xl,
        Action onU7I6Tb112Xlarge,
        Action onU7I8Tb112Xlarge,
        Action onU7Inh32Tb480Xlarge,
        Action onP5E48Xlarge,
        Action onP5En48Xlarge,
        Action onF212Xlarge,
        Action onF248Xlarge,
        Action onTrn248Xlarge,
        Action onC7IFlex12Xlarge,
        Action onC7IFlex16Xlarge,
        Action onM7IFlex12Xlarge,
        Action onM7IFlex16Xlarge,
        Action onI7IeMetal24Xl,
        Action onI7IeMetal48Xl,
        Action onI8G48Xlarge,
        Action onC8GdMedium,
        Action onC8GdLarge,
        Action onC8GdXlarge,
        Action onC8Gd2Xlarge,
        Action onC8Gd4Xlarge,
        Action onC8Gd8Xlarge,
        Action onC8Gd12Xlarge,
        Action onC8Gd16Xlarge,
        Action onC8Gd24Xlarge,
        Action onC8Gd48Xlarge,
        Action onC8GdMetal24Xl,
        Action onC8GdMetal48Xl,
        Action onI7ILarge,
        Action onI7IXlarge,
        Action onI7I2Xlarge,
        Action onI7I4Xlarge,
        Action onI7I8Xlarge,
        Action onI7I12Xlarge,
        Action onI7I16Xlarge,
        Action onI7I24Xlarge,
        Action onI7I48Xlarge,
        Action onI7IMetal24Xl,
        Action onI7IMetal48Xl,
        Action onP6B20048Xlarge,
        Action onM8GdMedium,
        Action onM8GdLarge,
        Action onM8GdXlarge,
        Action onM8Gd2Xlarge,
        Action onM8Gd4Xlarge,
        Action onM8Gd8Xlarge,
        Action onM8Gd12Xlarge,
        Action onM8Gd16Xlarge,
        Action onM8Gd24Xlarge,
        Action onM8Gd48Xlarge,
        Action onM8GdMetal24Xl,
        Action onM8GdMetal48Xl,
        Action onR8GdMedium,
        Action onR8GdLarge,
        Action onR8GdXlarge,
        Action onR8Gd2Xlarge,
        Action onR8Gd4Xlarge,
        Action onR8Gd8Xlarge,
        Action onR8Gd12Xlarge,
        Action onR8Gd16Xlarge,
        Action onR8Gd24Xlarge,
        Action onR8Gd48Xlarge,
        Action onR8GdMetal24Xl,
        Action onR8GdMetal48Xl,
        Action onC8GnMedium,
        Action onC8GnLarge,
        Action onC8GnXlarge,
        Action onC8Gn2Xlarge,
        Action onC8Gn4Xlarge,
        Action onC8Gn8Xlarge,
        Action onC8Gn12Xlarge,
        Action onC8Gn16Xlarge,
        Action onC8Gn24Xlarge,
        Action onC8Gn48Xlarge,
        Action onC8GnMetal24Xl,
        Action onC8GnMetal48Xl,
        Action onF26Xlarge,
        Action onP6EGb20036Xlarge,
        Action onG6FLarge,
        Action onG6FXlarge,
        Action onG6F2Xlarge,
        Action onG6F4Xlarge,
        Action onGr6F4Xlarge,
        Action onP54Xlarge,
        Action onR8ILarge,
        Action onR8IXlarge,
        Action onR8I2Xlarge,
        Action onR8I4Xlarge,
        Action onR8I8Xlarge,
        Action onR8I12Xlarge,
        Action onR8I16Xlarge,
        Action onR8I24Xlarge,
        Action onR8I32Xlarge,
        Action onR8I48Xlarge,
        Action onR8I96Xlarge,
        Action onR8IMetal48Xl,
        Action onR8IMetal96Xl,
        Action onR8IFlexLarge,
        Action onR8IFlexXlarge,
        Action onR8IFlex2Xlarge,
        Action onR8IFlex4Xlarge,
        Action onR8IFlex8Xlarge,
        Action onR8IFlex12Xlarge,
        Action onR8IFlex16Xlarge,
        Action onM8ILarge,
        Action onM8IXlarge,
        Action onM8I2Xlarge,
        Action onM8I4Xlarge,
        Action onM8I8Xlarge,
        Action onM8I12Xlarge,
        Action onM8I16Xlarge,
        Action onM8I24Xlarge,
        Action onM8I32Xlarge,
        Action onM8I48Xlarge,
        Action onM8I96Xlarge,
        Action onM8IMetal48Xl,
        Action onM8IMetal96Xl,
        Action onM8IFlexLarge,
        Action onM8IFlexXlarge,
        Action onM8IFlex2Xlarge,
        Action onM8IFlex4Xlarge,
        Action onM8IFlex8Xlarge,
        Action onM8IFlex12Xlarge,
        Action onM8IFlex16Xlarge,
        Action onI8GeLarge,
        Action onI8GeXlarge,
        Action onI8Ge2Xlarge,
        Action onI8Ge3Xlarge,
        Action onI8Ge6Xlarge,
        Action onI8Ge12Xlarge,
        Action onI8Ge18Xlarge,
        Action onI8Ge24Xlarge,
        Action onI8Ge48Xlarge,
        Action onI8GeMetal24Xl,
        Action onI8GeMetal48Xl,
        Action onMacM4Metal,
        Action onMacM4ProMetal,
        Action onR8GnMedium,
        Action onR8GnLarge,
        Action onR8GnXlarge,
        Action onR8Gn2Xlarge,
        Action onR8Gn4Xlarge,
        Action onR8Gn8Xlarge,
        Action onR8Gn12Xlarge,
        Action onR8Gn16Xlarge,
        Action onR8Gn24Xlarge,
        Action onR8Gn48Xlarge,
        Action onR8GnMetal24Xl,
        Action onR8GnMetal48Xl,
        Action onC8ILarge,
        Action onC8IXlarge,
        Action onC8I2Xlarge,
        Action onC8I4Xlarge,
        Action onC8I8Xlarge,
        Action onC8I12Xlarge,
        Action onC8I16Xlarge,
        Action onC8I24Xlarge,
        Action onC8I32Xlarge,
        Action onC8I48Xlarge,
        Action onC8I96Xlarge,
        Action onC8IMetal48Xl,
        Action onC8IMetal96Xl,
        Action onC8IFlexLarge,
        Action onC8IFlexXlarge,
        Action onC8IFlex2Xlarge,
        Action onC8IFlex4Xlarge,
        Action onC8IFlex8Xlarge,
        Action onC8IFlex12Xlarge,
        Action onC8IFlex16Xlarge,
        Action onR8GbMedium,
        Action onR8GbLarge,
        Action onR8GbXlarge,
        Action onR8Gb2Xlarge,
        Action onR8Gb4Xlarge,
        Action onR8Gb8Xlarge,
        Action onR8Gb12Xlarge,
        Action onR8Gb16Xlarge,
        Action onR8Gb24Xlarge,
        Action onR8GbMetal24Xl,
        Action onM8AMedium,
        Action onM8ALarge,
        Action onM8AXlarge,
        Action onM8A2Xlarge,
        Action onM8A4Xlarge,
        Action onM8A8Xlarge,
        Action onM8A12Xlarge,
        Action onM8A16Xlarge,
        Action onM8A24Xlarge,
        Action onM8A48Xlarge,
        Action onM8AMetal24Xl,
        Action onM8AMetal48Xl,
        Action onTrn23Xlarge,
        Action onR8AMedium,
        Action onR8ALarge,
        Action onR8AXlarge,
        Action onR8A2Xlarge,
        Action onR8A4Xlarge,
        Action onR8A8Xlarge,
        Action onR8A12Xlarge,
        Action onR8A16Xlarge,
        Action onR8A24Xlarge,
        Action onR8A48Xlarge,
        Action onR8AMetal24Xl,
        Action onR8AMetal48Xl,
        Action onP6B30048Xlarge,
        Action onC8AMedium,
        Action onC8ALarge,
        Action onC8AXlarge,
        Action onC8A2Xlarge,
        Action onC8A4Xlarge,
        Action onC8A8Xlarge,
        Action onC8A12Xlarge,
        Action onC8A16Xlarge,
        Action onC8A24Xlarge,
        Action onC8A48Xlarge,
        Action onC8AMetal24Xl,
        Action onC8AMetal48Xl,
        Action onC8Gb12Xlarge,
        Action onC8Gb16Xlarge,
        Action onC8Gb24Xlarge,
        Action onC8Gb2Xlarge,
        Action onC8Gb4Xlarge,
        Action onC8Gb8Xlarge,
        Action onC8GbLarge,
        Action onC8GbMedium,
        Action onC8GbMetal24Xl,
        Action onC8GbXlarge,
        Action onC8Gb48Xlarge,
        Action onC8GbMetal48Xl,
        Action onM8Gb12Xlarge,
        Action onM8Gb16Xlarge,
        Action onM8Gb24Xlarge,
        Action onM8Gb2Xlarge,
        Action onM8Gb4Xlarge,
        Action onM8Gb8Xlarge,
        Action onM8GbLarge,
        Action onM8GbMedium,
        Action onM8GbXlarge,
        Action onM8Gb48Xlarge,
        Action onM8GbMetal24Xl,
        Action onM8GbMetal48Xl,
        Action onM8Gn12Xlarge,
        Action onM8Gn16Xlarge,
        Action onM8Gn24Xlarge,
        Action onM8Gn2Xlarge,
        Action onM8Gn48Xlarge,
        Action onM8Gn4Xlarge,
        Action onM8Gn8Xlarge,
        Action onM8GnLarge,
        Action onM8GnMedium,
        Action onM8GnXlarge,
        Action onM8GnMetal24Xl,
        Action onM8GnMetal48Xl,
        Action onX8Aedz12Xlarge,
        Action onX8Aedz24Xlarge,
        Action onX8Aedz3Xlarge,
        Action onX8Aedz6Xlarge,
        Action onX8AedzLarge,
        Action onX8AedzMetal12Xl,
        Action onX8AedzMetal24Xl,
        Action onX8AedzXlarge,
        Action onM8AznMedium,
        Action onM8AznLarge,
        Action onM8AznXlarge,
        Action onM8Azn3Xlarge,
        Action onM8Azn6Xlarge,
        Action onM8Azn12Xlarge,
        Action onM8Azn24Xlarge,
        Action onM8AznMetal12Xl,
        Action onM8AznMetal24Xl,
        Action onX8ILarge,
        Action onX8IXlarge,
        Action onX8I2Xlarge,
        Action onX8I4Xlarge,
        Action onX8I8Xlarge,
        Action onX8I12Xlarge,
        Action onX8I16Xlarge,
        Action onX8I24Xlarge,
        Action onX8I32Xlarge,
        Action onX8I48Xlarge,
        Action onX8I64Xlarge,
        Action onX8I96Xlarge,
        Action onX8IMetal48Xl,
        Action onX8IMetal96Xl,
        Action onMacM4MaxMetal,
        Action onG7E2Xlarge,
        Action onG7E4Xlarge,
        Action onG7E8Xlarge,
        Action onG7E12Xlarge,
        Action onG7E24Xlarge,
        Action onG7E48Xlarge,
        Action onR8IdLarge,
        Action onR8IdXlarge,
        Action onR8Id2Xlarge,
        Action onR8Id4Xlarge,
        Action onR8Id8Xlarge,
        Action onR8Id12Xlarge,
        Action onR8Id16Xlarge,
        Action onR8Id24Xlarge,
        Action onR8Id32Xlarge,
        Action onR8Id48Xlarge,
        Action onR8Id96Xlarge,
        Action onR8IdMetal48Xl,
        Action onR8IdMetal96Xl,
        Action onC8IdLarge,
        Action onC8IdXlarge,
        Action onC8Id2Xlarge,
        Action onC8Id4Xlarge,
        Action onC8Id8Xlarge,
        Action onC8Id12Xlarge,
        Action onC8Id16Xlarge,
        Action onC8Id24Xlarge,
        Action onC8Id32Xlarge,
        Action onC8Id48Xlarge,
        Action onC8Id96Xlarge,
        Action onC8IdMetal48Xl,
        Action onC8IdMetal96Xl,
        Action onM8IdLarge,
        Action onM8IdXlarge,
        Action onM8Id2Xlarge,
        Action onM8Id4Xlarge,
        Action onM8Id8Xlarge,
        Action onM8Id12Xlarge,
        Action onM8Id16Xlarge,
        Action onM8Id24Xlarge,
        Action onM8Id32Xlarge,
        Action onM8Id48Xlarge,
        Action onM8Id96Xlarge,
        Action onM8IdMetal48Xl,
        Action onM8IdMetal96Xl,
        Action onHpc8A96Xlarge,
        Action onC8InLarge,
        Action onC8InXlarge,
        Action onC8In2Xlarge,
        Action onC8In4Xlarge,
        Action onC8In8Xlarge,
        Action onC8In12Xlarge,
        Action onC8In16Xlarge,
        Action onC8In24Xlarge,
        Action onC8In32Xlarge,
        Action onC8In48Xlarge,
        Action onC8In96Xlarge,
        Action onC8InMetal48Xl,
        Action onC8InMetal96Xl,
        Action onC8IbLarge,
        Action onC8IbXlarge,
        Action onC8Ib2Xlarge,
        Action onC8Ib4Xlarge,
        Action onC8Ib8Xlarge,
        Action onC8Ib12Xlarge,
        Action onC8Ib16Xlarge,
        Action onC8Ib24Xlarge,
        Action onC8Ib32Xlarge,
        Action onC8Ib48Xlarge,
        Action onC8Ib96Xlarge,
        Action onC8IbMetal48Xl,
        Action onC8IbMetal96Xl,
        Action onR8InLarge,
        Action onR8InXlarge,
        Action onR8In2Xlarge,
        Action onR8In4Xlarge,
        Action onR8In8Xlarge,
        Action onR8In12Xlarge,
        Action onR8In16Xlarge,
        Action onR8In24Xlarge,
        Action onR8In32Xlarge,
        Action onR8In48Xlarge,
        Action onR8In96Xlarge,
        Action onR8IbLarge,
        Action onR8IbXlarge,
        Action onR8Ib2Xlarge,
        Action onR8Ib4Xlarge,
        Action onR8Ib8Xlarge,
        Action onR8Ib12Xlarge,
        Action onR8Ib16Xlarge,
        Action onR8Ib24Xlarge,
        Action onR8Ib32Xlarge,
        Action onR8Ib48Xlarge,
        Action onR8Ib96Xlarge,
        Action onM8InLarge,
        Action onM8InXlarge,
        Action onM8In2Xlarge,
        Action onM8In4Xlarge,
        Action onM8In8Xlarge,
        Action onM8In12Xlarge,
        Action onM8In16Xlarge,
        Action onM8In24Xlarge,
        Action onM8In32Xlarge,
        Action onM8In48Xlarge,
        Action onM8In96Xlarge,
        Action onM8IbLarge,
        Action onM8IbXlarge,
        Action onM8Ib2Xlarge,
        Action onM8Ib4Xlarge,
        Action onM8Ib8Xlarge,
        Action onM8Ib12Xlarge,
        Action onM8Ib16Xlarge,
        Action onM8Ib24Xlarge,
        Action onM8Ib32Xlarge,
        Action onM8Ib48Xlarge,
        Action onM8Ib96Xlarge,
        Action onM8IneLarge,
        Action onM8IneXlarge,
        Action onM8Ine2Xlarge,
        Action onM8Ine4Xlarge,
        Action onM8Ine8Xlarge,
        Action onM8Ine12Xlarge,
        Action onC8IneLarge,
        Action onC8IneXlarge,
        Action onC8Ine2Xlarge,
        Action onC8Ine4Xlarge,
        Action onC8Ine8Xlarge,
        Action onC8Ine12Xlarge,
        Action onM8IdnLarge,
        Action onM8IdnXlarge,
        Action onM8Idn2Xlarge,
        Action onM8Idn4Xlarge,
        Action onM8Idn8Xlarge,
        Action onM8Idn12Xlarge,
        Action onM8Idn16Xlarge,
        Action onM8Idn24Xlarge,
        Action onM8Idn32Xlarge,
        Action onM8Idn48Xlarge,
        Action onM8Idn96Xlarge,
        Action onR8IdnLarge,
        Action onR8IdnXlarge,
        Action onR8Idn2Xlarge,
        Action onR8Idn4Xlarge,
        Action onR8Idn8Xlarge,
        Action onR8Idn12Xlarge,
        Action onR8Idn16Xlarge,
        Action onR8Idn24Xlarge,
        Action onR8Idn32Xlarge,
        Action onR8Idn48Xlarge,
        Action onR8Idn96Xlarge,
        Action onM8IdbLarge,
        Action onM8IdbXlarge,
        Action onM8Idb2Xlarge,
        Action onM8Idb4Xlarge,
        Action onM8Idb8Xlarge,
        Action onM8Idb12Xlarge,
        Action onM8Idb16Xlarge,
        Action onM8Idb24Xlarge,
        Action onM8Idb32Xlarge,
        Action onM8Idb48Xlarge,
        Action onM8Idb96Xlarge,
        Action onR8IdbLarge,
        Action onR8IdbXlarge,
        Action onR8Idb2Xlarge,
        Action onR8Idb4Xlarge,
        Action onR8Idb8Xlarge,
        Action onR8Idb12Xlarge,
        Action onR8Idb16Xlarge,
        Action onR8Idb24Xlarge,
        Action onR8Idb32Xlarge,
        Action onR8Idb48Xlarge,
        Action onR8Idb96Xlarge,
        Action onMacM3UltraMetal,
        Action onM9GLarge,
        Action onM9GXlarge,
        Action onM9G2Xlarge,
        Action onM9G4Xlarge,
        Action onM9G8Xlarge,
        Action onM9G12Xlarge,
        Action onM9G16Xlarge,
        Action onM9G24Xlarge,
        Action onM9G48Xlarge,
        Action onM9GMetal24Xl,
        Action onM9GMetal48Xl,
        Action onM9GdLarge,
        Action onM9GdXlarge,
        Action onM9Gd2Xlarge,
        Action onM9Gd4Xlarge,
        Action onM9Gd8Xlarge,
        Action onM9Gd12Xlarge,
        Action onM9Gd16Xlarge,
        Action onM9Gd24Xlarge,
        Action onM9Gd48Xlarge,
        Action onM9GdMetal24Xl,
        Action onM9GdMetal48Xl,
        Action onR8InMetal48Xl,
        Action onR8InMetal96Xl,
        Action onR8IbMetal48Xl,
        Action onR8IbMetal96Xl,
        Action onR8IdnMetal48Xl,
        Action onR8IdnMetal96Xl,
        Action onR8IdbMetal48Xl,
        Action onR8IdbMetal96Xl,
        Action onM8InMetal48Xl,
        Action onM8InMetal96Xl,
        Action onM8IbMetal48Xl,
        Action onM8IbMetal96Xl,
        Action onM8IdnMetal48Xl,
        Action onM8IdnMetal96Xl,
        Action onM8IdbMetal48Xl,
        Action onM8IdbMetal96Xl,
        Action onG72Xlarge,
        Action onG74Xlarge,
        Action onG78Xlarge,
        Action onG712Xlarge,
        Action onG724Xlarge,
        Action onG748Xlarge,
        Action onC9GMedium,
        Action onC9GLarge,
        Action onC9GXlarge,
        Action onC9G2Xlarge,
        Action onC9G4Xlarge,
        Action onC9G8Xlarge,
        Action onC9G12Xlarge,
        Action onC9G16Xlarge,
        Action onC9G24Xlarge,
        Action onC9G48Xlarge,
        Action onC9GMetal48Xl,
        Action onC9GdMedium,
        Action onC9GdLarge,
        Action onC9GdXlarge,
        Action onC9Gd2Xlarge,
        Action onC9Gd4Xlarge,
        Action onC9Gd8Xlarge,
        Action onC9Gd12Xlarge,
        Action onC9Gd16Xlarge,
        Action onC9Gd24Xlarge,
        Action onC9Gd48Xlarge,
        Action onC9GdMetal48Xl,
        Action onR9GMedium,
        Action onR9GLarge,
        Action onR9GXlarge,
        Action onR9G2Xlarge,
        Action onR9G4Xlarge,
        Action onR9G8Xlarge,
        Action onR9G12Xlarge,
        Action onR9G16Xlarge,
        Action onR9G24Xlarge,
        Action onR9G48Xlarge,
        Action onR9GMetal48Xl,
        Action onR9GdMedium,
        Action onR9GdLarge,
        Action onR9GdXlarge,
        Action onR9Gd2Xlarge,
        Action onR9Gd4Xlarge,
        Action onR9Gd8Xlarge,
        Action onR9Gd12Xlarge,
        Action onR9Gd16Xlarge,
        Action onR9Gd24Xlarge,
        Action onR9Gd48Xlarge,
        Action onR9GdMetal48Xl,
        Action onM9GMedium,
        Action onT8INano,
        Action onT8IMicro,
        Action onT8ISmall,
        Action onT8IMedium,
        Action onI8GMetal48Xl,
        Action onR8Gb48Xlarge,
        Action onR8GbMetal48Xl,
        Action onM9GdMedium,
        Action onTrn2U48Xlarge,
        Action<string> otherwise)
    {
        if (this == A1Medium) onA1Medium();
        else if (this == A1Large) onA1Large();
        else if (this == A1Xlarge) onA1Xlarge();
        else if (this == A12Xlarge) onA12Xlarge();
        else if (this == A14Xlarge) onA14Xlarge();
        else if (this == A1Metal) onA1Metal();
        else if (this == C1Medium) onC1Medium();
        else if (this == C1Xlarge) onC1Xlarge();
        else if (this == C3Large) onC3Large();
        else if (this == C3Xlarge) onC3Xlarge();
        else if (this == C32Xlarge) onC32Xlarge();
        else if (this == C34Xlarge) onC34Xlarge();
        else if (this == C38Xlarge) onC38Xlarge();
        else if (this == C4Large) onC4Large();
        else if (this == C4Xlarge) onC4Xlarge();
        else if (this == C42Xlarge) onC42Xlarge();
        else if (this == C44Xlarge) onC44Xlarge();
        else if (this == C48Xlarge) onC48Xlarge();
        else if (this == C5Large) onC5Large();
        else if (this == C5Xlarge) onC5Xlarge();
        else if (this == C52Xlarge) onC52Xlarge();
        else if (this == C54Xlarge) onC54Xlarge();
        else if (this == C59Xlarge) onC59Xlarge();
        else if (this == C512Xlarge) onC512Xlarge();
        else if (this == C518Xlarge) onC518Xlarge();
        else if (this == C524Xlarge) onC524Xlarge();
        else if (this == C5Metal) onC5Metal();
        else if (this == C5ALarge) onC5ALarge();
        else if (this == C5AXlarge) onC5AXlarge();
        else if (this == C5A2Xlarge) onC5A2Xlarge();
        else if (this == C5A4Xlarge) onC5A4Xlarge();
        else if (this == C5A8Xlarge) onC5A8Xlarge();
        else if (this == C5A12Xlarge) onC5A12Xlarge();
        else if (this == C5A16Xlarge) onC5A16Xlarge();
        else if (this == C5A24Xlarge) onC5A24Xlarge();
        else if (this == C5AdLarge) onC5AdLarge();
        else if (this == C5AdXlarge) onC5AdXlarge();
        else if (this == C5Ad2Xlarge) onC5Ad2Xlarge();
        else if (this == C5Ad4Xlarge) onC5Ad4Xlarge();
        else if (this == C5Ad8Xlarge) onC5Ad8Xlarge();
        else if (this == C5Ad12Xlarge) onC5Ad12Xlarge();
        else if (this == C5Ad16Xlarge) onC5Ad16Xlarge();
        else if (this == C5Ad24Xlarge) onC5Ad24Xlarge();
        else if (this == C5DLarge) onC5DLarge();
        else if (this == C5DXlarge) onC5DXlarge();
        else if (this == C5D2Xlarge) onC5D2Xlarge();
        else if (this == C5D4Xlarge) onC5D4Xlarge();
        else if (this == C5D9Xlarge) onC5D9Xlarge();
        else if (this == C5D12Xlarge) onC5D12Xlarge();
        else if (this == C5D18Xlarge) onC5D18Xlarge();
        else if (this == C5D24Xlarge) onC5D24Xlarge();
        else if (this == C5DMetal) onC5DMetal();
        else if (this == C5NLarge) onC5NLarge();
        else if (this == C5NXlarge) onC5NXlarge();
        else if (this == C5N2Xlarge) onC5N2Xlarge();
        else if (this == C5N4Xlarge) onC5N4Xlarge();
        else if (this == C5N9Xlarge) onC5N9Xlarge();
        else if (this == C5N18Xlarge) onC5N18Xlarge();
        else if (this == C5NMetal) onC5NMetal();
        else if (this == C6GMedium) onC6GMedium();
        else if (this == C6GLarge) onC6GLarge();
        else if (this == C6GXlarge) onC6GXlarge();
        else if (this == C6G2Xlarge) onC6G2Xlarge();
        else if (this == C6G4Xlarge) onC6G4Xlarge();
        else if (this == C6G8Xlarge) onC6G8Xlarge();
        else if (this == C6G12Xlarge) onC6G12Xlarge();
        else if (this == C6G16Xlarge) onC6G16Xlarge();
        else if (this == C6GMetal) onC6GMetal();
        else if (this == C6GdMedium) onC6GdMedium();
        else if (this == C6GdLarge) onC6GdLarge();
        else if (this == C6GdXlarge) onC6GdXlarge();
        else if (this == C6Gd2Xlarge) onC6Gd2Xlarge();
        else if (this == C6Gd4Xlarge) onC6Gd4Xlarge();
        else if (this == C6Gd8Xlarge) onC6Gd8Xlarge();
        else if (this == C6Gd12Xlarge) onC6Gd12Xlarge();
        else if (this == C6Gd16Xlarge) onC6Gd16Xlarge();
        else if (this == C6GdMetal) onC6GdMetal();
        else if (this == C6GnMedium) onC6GnMedium();
        else if (this == C6GnLarge) onC6GnLarge();
        else if (this == C6GnXlarge) onC6GnXlarge();
        else if (this == C6Gn2Xlarge) onC6Gn2Xlarge();
        else if (this == C6Gn4Xlarge) onC6Gn4Xlarge();
        else if (this == C6Gn8Xlarge) onC6Gn8Xlarge();
        else if (this == C6Gn12Xlarge) onC6Gn12Xlarge();
        else if (this == C6Gn16Xlarge) onC6Gn16Xlarge();
        else if (this == C6ILarge) onC6ILarge();
        else if (this == C6IXlarge) onC6IXlarge();
        else if (this == C6I2Xlarge) onC6I2Xlarge();
        else if (this == C6I4Xlarge) onC6I4Xlarge();
        else if (this == C6I8Xlarge) onC6I8Xlarge();
        else if (this == C6I12Xlarge) onC6I12Xlarge();
        else if (this == C6I16Xlarge) onC6I16Xlarge();
        else if (this == C6I24Xlarge) onC6I24Xlarge();
        else if (this == C6I32Xlarge) onC6I32Xlarge();
        else if (this == C6IMetal) onC6IMetal();
        else if (this == Cc14Xlarge) onCc14Xlarge();
        else if (this == Cc28Xlarge) onCc28Xlarge();
        else if (this == Cg14Xlarge) onCg14Xlarge();
        else if (this == Cr18Xlarge) onCr18Xlarge();
        else if (this == D2Xlarge) onD2Xlarge();
        else if (this == D22Xlarge) onD22Xlarge();
        else if (this == D24Xlarge) onD24Xlarge();
        else if (this == D28Xlarge) onD28Xlarge();
        else if (this == D3Xlarge) onD3Xlarge();
        else if (this == D32Xlarge) onD32Xlarge();
        else if (this == D34Xlarge) onD34Xlarge();
        else if (this == D38Xlarge) onD38Xlarge();
        else if (this == D3EnXlarge) onD3EnXlarge();
        else if (this == D3En2Xlarge) onD3En2Xlarge();
        else if (this == D3En4Xlarge) onD3En4Xlarge();
        else if (this == D3En6Xlarge) onD3En6Xlarge();
        else if (this == D3En8Xlarge) onD3En8Xlarge();
        else if (this == D3En12Xlarge) onD3En12Xlarge();
        else if (this == Dl124Xlarge) onDl124Xlarge();
        else if (this == F12Xlarge) onF12Xlarge();
        else if (this == F14Xlarge) onF14Xlarge();
        else if (this == F116Xlarge) onF116Xlarge();
        else if (this == G22Xlarge) onG22Xlarge();
        else if (this == G28Xlarge) onG28Xlarge();
        else if (this == G34Xlarge) onG34Xlarge();
        else if (this == G38Xlarge) onG38Xlarge();
        else if (this == G316Xlarge) onG316Xlarge();
        else if (this == G3SXlarge) onG3SXlarge();
        else if (this == G4AdXlarge) onG4AdXlarge();
        else if (this == G4Ad2Xlarge) onG4Ad2Xlarge();
        else if (this == G4Ad4Xlarge) onG4Ad4Xlarge();
        else if (this == G4Ad8Xlarge) onG4Ad8Xlarge();
        else if (this == G4Ad16Xlarge) onG4Ad16Xlarge();
        else if (this == G4DnXlarge) onG4DnXlarge();
        else if (this == G4Dn2Xlarge) onG4Dn2Xlarge();
        else if (this == G4Dn4Xlarge) onG4Dn4Xlarge();
        else if (this == G4Dn8Xlarge) onG4Dn8Xlarge();
        else if (this == G4Dn12Xlarge) onG4Dn12Xlarge();
        else if (this == G4Dn16Xlarge) onG4Dn16Xlarge();
        else if (this == G4DnMetal) onG4DnMetal();
        else if (this == G5Xlarge) onG5Xlarge();
        else if (this == G52Xlarge) onG52Xlarge();
        else if (this == G54Xlarge) onG54Xlarge();
        else if (this == G58Xlarge) onG58Xlarge();
        else if (this == G512Xlarge) onG512Xlarge();
        else if (this == G516Xlarge) onG516Xlarge();
        else if (this == G524Xlarge) onG524Xlarge();
        else if (this == G548Xlarge) onG548Xlarge();
        else if (this == G5GXlarge) onG5GXlarge();
        else if (this == G5G2Xlarge) onG5G2Xlarge();
        else if (this == G5G4Xlarge) onG5G4Xlarge();
        else if (this == G5G8Xlarge) onG5G8Xlarge();
        else if (this == G5G16Xlarge) onG5G16Xlarge();
        else if (this == G5GMetal) onG5GMetal();
        else if (this == Hi14Xlarge) onHi14Xlarge();
        else if (this == Hpc6A48Xlarge) onHpc6A48Xlarge();
        else if (this == Hs18Xlarge) onHs18Xlarge();
        else if (this == H12Xlarge) onH12Xlarge();
        else if (this == H14Xlarge) onH14Xlarge();
        else if (this == H18Xlarge) onH18Xlarge();
        else if (this == H116Xlarge) onH116Xlarge();
        else if (this == I2Xlarge) onI2Xlarge();
        else if (this == I22Xlarge) onI22Xlarge();
        else if (this == I24Xlarge) onI24Xlarge();
        else if (this == I28Xlarge) onI28Xlarge();
        else if (this == I3Large) onI3Large();
        else if (this == I3Xlarge) onI3Xlarge();
        else if (this == I32Xlarge) onI32Xlarge();
        else if (this == I34Xlarge) onI34Xlarge();
        else if (this == I38Xlarge) onI38Xlarge();
        else if (this == I316Xlarge) onI316Xlarge();
        else if (this == I3Metal) onI3Metal();
        else if (this == I3EnLarge) onI3EnLarge();
        else if (this == I3EnXlarge) onI3EnXlarge();
        else if (this == I3En2Xlarge) onI3En2Xlarge();
        else if (this == I3En3Xlarge) onI3En3Xlarge();
        else if (this == I3En6Xlarge) onI3En6Xlarge();
        else if (this == I3En12Xlarge) onI3En12Xlarge();
        else if (this == I3En24Xlarge) onI3En24Xlarge();
        else if (this == I3EnMetal) onI3EnMetal();
        else if (this == Im4GnLarge) onIm4GnLarge();
        else if (this == Im4GnXlarge) onIm4GnXlarge();
        else if (this == Im4Gn2Xlarge) onIm4Gn2Xlarge();
        else if (this == Im4Gn4Xlarge) onIm4Gn4Xlarge();
        else if (this == Im4Gn8Xlarge) onIm4Gn8Xlarge();
        else if (this == Im4Gn16Xlarge) onIm4Gn16Xlarge();
        else if (this == Inf1Xlarge) onInf1Xlarge();
        else if (this == Inf12Xlarge) onInf12Xlarge();
        else if (this == Inf16Xlarge) onInf16Xlarge();
        else if (this == Inf124Xlarge) onInf124Xlarge();
        else if (this == Is4GenMedium) onIs4GenMedium();
        else if (this == Is4GenLarge) onIs4GenLarge();
        else if (this == Is4GenXlarge) onIs4GenXlarge();
        else if (this == Is4Gen2Xlarge) onIs4Gen2Xlarge();
        else if (this == Is4Gen4Xlarge) onIs4Gen4Xlarge();
        else if (this == Is4Gen8Xlarge) onIs4Gen8Xlarge();
        else if (this == M1Small) onM1Small();
        else if (this == M1Medium) onM1Medium();
        else if (this == M1Large) onM1Large();
        else if (this == M1Xlarge) onM1Xlarge();
        else if (this == M2Xlarge) onM2Xlarge();
        else if (this == M22Xlarge) onM22Xlarge();
        else if (this == M24Xlarge) onM24Xlarge();
        else if (this == M3Medium) onM3Medium();
        else if (this == M3Large) onM3Large();
        else if (this == M3Xlarge) onM3Xlarge();
        else if (this == M32Xlarge) onM32Xlarge();
        else if (this == M4Large) onM4Large();
        else if (this == M4Xlarge) onM4Xlarge();
        else if (this == M42Xlarge) onM42Xlarge();
        else if (this == M44Xlarge) onM44Xlarge();
        else if (this == M410Xlarge) onM410Xlarge();
        else if (this == M416Xlarge) onM416Xlarge();
        else if (this == M5Large) onM5Large();
        else if (this == M5Xlarge) onM5Xlarge();
        else if (this == M52Xlarge) onM52Xlarge();
        else if (this == M54Xlarge) onM54Xlarge();
        else if (this == M58Xlarge) onM58Xlarge();
        else if (this == M512Xlarge) onM512Xlarge();
        else if (this == M516Xlarge) onM516Xlarge();
        else if (this == M524Xlarge) onM524Xlarge();
        else if (this == M5Metal) onM5Metal();
        else if (this == M5ALarge) onM5ALarge();
        else if (this == M5AXlarge) onM5AXlarge();
        else if (this == M5A2Xlarge) onM5A2Xlarge();
        else if (this == M5A4Xlarge) onM5A4Xlarge();
        else if (this == M5A8Xlarge) onM5A8Xlarge();
        else if (this == M5A12Xlarge) onM5A12Xlarge();
        else if (this == M5A16Xlarge) onM5A16Xlarge();
        else if (this == M5A24Xlarge) onM5A24Xlarge();
        else if (this == M5AdLarge) onM5AdLarge();
        else if (this == M5AdXlarge) onM5AdXlarge();
        else if (this == M5Ad2Xlarge) onM5Ad2Xlarge();
        else if (this == M5Ad4Xlarge) onM5Ad4Xlarge();
        else if (this == M5Ad8Xlarge) onM5Ad8Xlarge();
        else if (this == M5Ad12Xlarge) onM5Ad12Xlarge();
        else if (this == M5Ad16Xlarge) onM5Ad16Xlarge();
        else if (this == M5Ad24Xlarge) onM5Ad24Xlarge();
        else if (this == M5DLarge) onM5DLarge();
        else if (this == M5DXlarge) onM5DXlarge();
        else if (this == M5D2Xlarge) onM5D2Xlarge();
        else if (this == M5D4Xlarge) onM5D4Xlarge();
        else if (this == M5D8Xlarge) onM5D8Xlarge();
        else if (this == M5D12Xlarge) onM5D12Xlarge();
        else if (this == M5D16Xlarge) onM5D16Xlarge();
        else if (this == M5D24Xlarge) onM5D24Xlarge();
        else if (this == M5DMetal) onM5DMetal();
        else if (this == M5DnLarge) onM5DnLarge();
        else if (this == M5DnXlarge) onM5DnXlarge();
        else if (this == M5Dn2Xlarge) onM5Dn2Xlarge();
        else if (this == M5Dn4Xlarge) onM5Dn4Xlarge();
        else if (this == M5Dn8Xlarge) onM5Dn8Xlarge();
        else if (this == M5Dn12Xlarge) onM5Dn12Xlarge();
        else if (this == M5Dn16Xlarge) onM5Dn16Xlarge();
        else if (this == M5Dn24Xlarge) onM5Dn24Xlarge();
        else if (this == M5DnMetal) onM5DnMetal();
        else if (this == M5NLarge) onM5NLarge();
        else if (this == M5NXlarge) onM5NXlarge();
        else if (this == M5N2Xlarge) onM5N2Xlarge();
        else if (this == M5N4Xlarge) onM5N4Xlarge();
        else if (this == M5N8Xlarge) onM5N8Xlarge();
        else if (this == M5N12Xlarge) onM5N12Xlarge();
        else if (this == M5N16Xlarge) onM5N16Xlarge();
        else if (this == M5N24Xlarge) onM5N24Xlarge();
        else if (this == M5NMetal) onM5NMetal();
        else if (this == M5ZnLarge) onM5ZnLarge();
        else if (this == M5ZnXlarge) onM5ZnXlarge();
        else if (this == M5Zn2Xlarge) onM5Zn2Xlarge();
        else if (this == M5Zn3Xlarge) onM5Zn3Xlarge();
        else if (this == M5Zn6Xlarge) onM5Zn6Xlarge();
        else if (this == M5Zn12Xlarge) onM5Zn12Xlarge();
        else if (this == M5ZnMetal) onM5ZnMetal();
        else if (this == M6ALarge) onM6ALarge();
        else if (this == M6AXlarge) onM6AXlarge();
        else if (this == M6A2Xlarge) onM6A2Xlarge();
        else if (this == M6A4Xlarge) onM6A4Xlarge();
        else if (this == M6A8Xlarge) onM6A8Xlarge();
        else if (this == M6A12Xlarge) onM6A12Xlarge();
        else if (this == M6A16Xlarge) onM6A16Xlarge();
        else if (this == M6A24Xlarge) onM6A24Xlarge();
        else if (this == M6A32Xlarge) onM6A32Xlarge();
        else if (this == M6A48Xlarge) onM6A48Xlarge();
        else if (this == M6GMetal) onM6GMetal();
        else if (this == M6GMedium) onM6GMedium();
        else if (this == M6GLarge) onM6GLarge();
        else if (this == M6GXlarge) onM6GXlarge();
        else if (this == M6G2Xlarge) onM6G2Xlarge();
        else if (this == M6G4Xlarge) onM6G4Xlarge();
        else if (this == M6G8Xlarge) onM6G8Xlarge();
        else if (this == M6G12Xlarge) onM6G12Xlarge();
        else if (this == M6G16Xlarge) onM6G16Xlarge();
        else if (this == M6GdMetal) onM6GdMetal();
        else if (this == M6GdMedium) onM6GdMedium();
        else if (this == M6GdLarge) onM6GdLarge();
        else if (this == M6GdXlarge) onM6GdXlarge();
        else if (this == M6Gd2Xlarge) onM6Gd2Xlarge();
        else if (this == M6Gd4Xlarge) onM6Gd4Xlarge();
        else if (this == M6Gd8Xlarge) onM6Gd8Xlarge();
        else if (this == M6Gd12Xlarge) onM6Gd12Xlarge();
        else if (this == M6Gd16Xlarge) onM6Gd16Xlarge();
        else if (this == M6ILarge) onM6ILarge();
        else if (this == M6IXlarge) onM6IXlarge();
        else if (this == M6I2Xlarge) onM6I2Xlarge();
        else if (this == M6I4Xlarge) onM6I4Xlarge();
        else if (this == M6I8Xlarge) onM6I8Xlarge();
        else if (this == M6I12Xlarge) onM6I12Xlarge();
        else if (this == M6I16Xlarge) onM6I16Xlarge();
        else if (this == M6I24Xlarge) onM6I24Xlarge();
        else if (this == M6I32Xlarge) onM6I32Xlarge();
        else if (this == M6IMetal) onM6IMetal();
        else if (this == Mac1Metal) onMac1Metal();
        else if (this == P2Xlarge) onP2Xlarge();
        else if (this == P28Xlarge) onP28Xlarge();
        else if (this == P216Xlarge) onP216Xlarge();
        else if (this == P32Xlarge) onP32Xlarge();
        else if (this == P38Xlarge) onP38Xlarge();
        else if (this == P316Xlarge) onP316Xlarge();
        else if (this == P3Dn24Xlarge) onP3Dn24Xlarge();
        else if (this == P4D24Xlarge) onP4D24Xlarge();
        else if (this == R3Large) onR3Large();
        else if (this == R3Xlarge) onR3Xlarge();
        else if (this == R32Xlarge) onR32Xlarge();
        else if (this == R34Xlarge) onR34Xlarge();
        else if (this == R38Xlarge) onR38Xlarge();
        else if (this == R4Large) onR4Large();
        else if (this == R4Xlarge) onR4Xlarge();
        else if (this == R42Xlarge) onR42Xlarge();
        else if (this == R44Xlarge) onR44Xlarge();
        else if (this == R48Xlarge) onR48Xlarge();
        else if (this == R416Xlarge) onR416Xlarge();
        else if (this == R5Large) onR5Large();
        else if (this == R5Xlarge) onR5Xlarge();
        else if (this == R52Xlarge) onR52Xlarge();
        else if (this == R54Xlarge) onR54Xlarge();
        else if (this == R58Xlarge) onR58Xlarge();
        else if (this == R512Xlarge) onR512Xlarge();
        else if (this == R516Xlarge) onR516Xlarge();
        else if (this == R524Xlarge) onR524Xlarge();
        else if (this == R5Metal) onR5Metal();
        else if (this == R5ALarge) onR5ALarge();
        else if (this == R5AXlarge) onR5AXlarge();
        else if (this == R5A2Xlarge) onR5A2Xlarge();
        else if (this == R5A4Xlarge) onR5A4Xlarge();
        else if (this == R5A8Xlarge) onR5A8Xlarge();
        else if (this == R5A12Xlarge) onR5A12Xlarge();
        else if (this == R5A16Xlarge) onR5A16Xlarge();
        else if (this == R5A24Xlarge) onR5A24Xlarge();
        else if (this == R5AdLarge) onR5AdLarge();
        else if (this == R5AdXlarge) onR5AdXlarge();
        else if (this == R5Ad2Xlarge) onR5Ad2Xlarge();
        else if (this == R5Ad4Xlarge) onR5Ad4Xlarge();
        else if (this == R5Ad8Xlarge) onR5Ad8Xlarge();
        else if (this == R5Ad12Xlarge) onR5Ad12Xlarge();
        else if (this == R5Ad16Xlarge) onR5Ad16Xlarge();
        else if (this == R5Ad24Xlarge) onR5Ad24Xlarge();
        else if (this == R5BLarge) onR5BLarge();
        else if (this == R5BXlarge) onR5BXlarge();
        else if (this == R5B2Xlarge) onR5B2Xlarge();
        else if (this == R5B4Xlarge) onR5B4Xlarge();
        else if (this == R5B8Xlarge) onR5B8Xlarge();
        else if (this == R5B12Xlarge) onR5B12Xlarge();
        else if (this == R5B16Xlarge) onR5B16Xlarge();
        else if (this == R5B24Xlarge) onR5B24Xlarge();
        else if (this == R5BMetal) onR5BMetal();
        else if (this == R5DLarge) onR5DLarge();
        else if (this == R5DXlarge) onR5DXlarge();
        else if (this == R5D2Xlarge) onR5D2Xlarge();
        else if (this == R5D4Xlarge) onR5D4Xlarge();
        else if (this == R5D8Xlarge) onR5D8Xlarge();
        else if (this == R5D12Xlarge) onR5D12Xlarge();
        else if (this == R5D16Xlarge) onR5D16Xlarge();
        else if (this == R5D24Xlarge) onR5D24Xlarge();
        else if (this == R5DMetal) onR5DMetal();
        else if (this == R5DnLarge) onR5DnLarge();
        else if (this == R5DnXlarge) onR5DnXlarge();
        else if (this == R5Dn2Xlarge) onR5Dn2Xlarge();
        else if (this == R5Dn4Xlarge) onR5Dn4Xlarge();
        else if (this == R5Dn8Xlarge) onR5Dn8Xlarge();
        else if (this == R5Dn12Xlarge) onR5Dn12Xlarge();
        else if (this == R5Dn16Xlarge) onR5Dn16Xlarge();
        else if (this == R5Dn24Xlarge) onR5Dn24Xlarge();
        else if (this == R5DnMetal) onR5DnMetal();
        else if (this == R5NLarge) onR5NLarge();
        else if (this == R5NXlarge) onR5NXlarge();
        else if (this == R5N2Xlarge) onR5N2Xlarge();
        else if (this == R5N4Xlarge) onR5N4Xlarge();
        else if (this == R5N8Xlarge) onR5N8Xlarge();
        else if (this == R5N12Xlarge) onR5N12Xlarge();
        else if (this == R5N16Xlarge) onR5N16Xlarge();
        else if (this == R5N24Xlarge) onR5N24Xlarge();
        else if (this == R5NMetal) onR5NMetal();
        else if (this == R6GMedium) onR6GMedium();
        else if (this == R6GLarge) onR6GLarge();
        else if (this == R6GXlarge) onR6GXlarge();
        else if (this == R6G2Xlarge) onR6G2Xlarge();
        else if (this == R6G4Xlarge) onR6G4Xlarge();
        else if (this == R6G8Xlarge) onR6G8Xlarge();
        else if (this == R6G12Xlarge) onR6G12Xlarge();
        else if (this == R6G16Xlarge) onR6G16Xlarge();
        else if (this == R6GMetal) onR6GMetal();
        else if (this == R6GdMedium) onR6GdMedium();
        else if (this == R6GdLarge) onR6GdLarge();
        else if (this == R6GdXlarge) onR6GdXlarge();
        else if (this == R6Gd2Xlarge) onR6Gd2Xlarge();
        else if (this == R6Gd4Xlarge) onR6Gd4Xlarge();
        else if (this == R6Gd8Xlarge) onR6Gd8Xlarge();
        else if (this == R6Gd12Xlarge) onR6Gd12Xlarge();
        else if (this == R6Gd16Xlarge) onR6Gd16Xlarge();
        else if (this == R6GdMetal) onR6GdMetal();
        else if (this == R6ILarge) onR6ILarge();
        else if (this == R6IXlarge) onR6IXlarge();
        else if (this == R6I2Xlarge) onR6I2Xlarge();
        else if (this == R6I4Xlarge) onR6I4Xlarge();
        else if (this == R6I8Xlarge) onR6I8Xlarge();
        else if (this == R6I12Xlarge) onR6I12Xlarge();
        else if (this == R6I16Xlarge) onR6I16Xlarge();
        else if (this == R6I24Xlarge) onR6I24Xlarge();
        else if (this == R6I32Xlarge) onR6I32Xlarge();
        else if (this == R6IMetal) onR6IMetal();
        else if (this == T1Micro) onT1Micro();
        else if (this == T2Nano) onT2Nano();
        else if (this == T2Micro) onT2Micro();
        else if (this == T2Small) onT2Small();
        else if (this == T2Medium) onT2Medium();
        else if (this == T2Large) onT2Large();
        else if (this == T2Xlarge) onT2Xlarge();
        else if (this == T22Xlarge) onT22Xlarge();
        else if (this == T3Nano) onT3Nano();
        else if (this == T3Micro) onT3Micro();
        else if (this == T3Small) onT3Small();
        else if (this == T3Medium) onT3Medium();
        else if (this == T3Large) onT3Large();
        else if (this == T3Xlarge) onT3Xlarge();
        else if (this == T32Xlarge) onT32Xlarge();
        else if (this == T3ANano) onT3ANano();
        else if (this == T3AMicro) onT3AMicro();
        else if (this == T3ASmall) onT3ASmall();
        else if (this == T3AMedium) onT3AMedium();
        else if (this == T3ALarge) onT3ALarge();
        else if (this == T3AXlarge) onT3AXlarge();
        else if (this == T3A2Xlarge) onT3A2Xlarge();
        else if (this == T4GNano) onT4GNano();
        else if (this == T4GMicro) onT4GMicro();
        else if (this == T4GSmall) onT4GSmall();
        else if (this == T4GMedium) onT4GMedium();
        else if (this == T4GLarge) onT4GLarge();
        else if (this == T4GXlarge) onT4GXlarge();
        else if (this == T4G2Xlarge) onT4G2Xlarge();
        else if (this == U6Tb156Xlarge) onU6Tb156Xlarge();
        else if (this == U6Tb1112Xlarge) onU6Tb1112Xlarge();
        else if (this == U9Tb1112Xlarge) onU9Tb1112Xlarge();
        else if (this == U12Tb1112Xlarge) onU12Tb1112Xlarge();
        else if (this == U6Tb1Metal) onU6Tb1Metal();
        else if (this == U9Tb1Metal) onU9Tb1Metal();
        else if (this == U12Tb1Metal) onU12Tb1Metal();
        else if (this == U18Tb1Metal) onU18Tb1Metal();
        else if (this == U24Tb1Metal) onU24Tb1Metal();
        else if (this == Vt13Xlarge) onVt13Xlarge();
        else if (this == Vt16Xlarge) onVt16Xlarge();
        else if (this == Vt124Xlarge) onVt124Xlarge();
        else if (this == X116Xlarge) onX116Xlarge();
        else if (this == X132Xlarge) onX132Xlarge();
        else if (this == X1EXlarge) onX1EXlarge();
        else if (this == X1E2Xlarge) onX1E2Xlarge();
        else if (this == X1E4Xlarge) onX1E4Xlarge();
        else if (this == X1E8Xlarge) onX1E8Xlarge();
        else if (this == X1E16Xlarge) onX1E16Xlarge();
        else if (this == X1E32Xlarge) onX1E32Xlarge();
        else if (this == X2Iezn2Xlarge) onX2Iezn2Xlarge();
        else if (this == X2Iezn4Xlarge) onX2Iezn4Xlarge();
        else if (this == X2Iezn6Xlarge) onX2Iezn6Xlarge();
        else if (this == X2Iezn8Xlarge) onX2Iezn8Xlarge();
        else if (this == X2Iezn12Xlarge) onX2Iezn12Xlarge();
        else if (this == X2IeznMetal) onX2IeznMetal();
        else if (this == X2GdMedium) onX2GdMedium();
        else if (this == X2GdLarge) onX2GdLarge();
        else if (this == X2GdXlarge) onX2GdXlarge();
        else if (this == X2Gd2Xlarge) onX2Gd2Xlarge();
        else if (this == X2Gd4Xlarge) onX2Gd4Xlarge();
        else if (this == X2Gd8Xlarge) onX2Gd8Xlarge();
        else if (this == X2Gd12Xlarge) onX2Gd12Xlarge();
        else if (this == X2Gd16Xlarge) onX2Gd16Xlarge();
        else if (this == X2GdMetal) onX2GdMetal();
        else if (this == Z1DLarge) onZ1DLarge();
        else if (this == Z1DXlarge) onZ1DXlarge();
        else if (this == Z1D2Xlarge) onZ1D2Xlarge();
        else if (this == Z1D3Xlarge) onZ1D3Xlarge();
        else if (this == Z1D6Xlarge) onZ1D6Xlarge();
        else if (this == Z1D12Xlarge) onZ1D12Xlarge();
        else if (this == Z1DMetal) onZ1DMetal();
        else if (this == X2Idn16Xlarge) onX2Idn16Xlarge();
        else if (this == X2Idn24Xlarge) onX2Idn24Xlarge();
        else if (this == X2Idn32Xlarge) onX2Idn32Xlarge();
        else if (this == X2IednXlarge) onX2IednXlarge();
        else if (this == X2Iedn2Xlarge) onX2Iedn2Xlarge();
        else if (this == X2Iedn4Xlarge) onX2Iedn4Xlarge();
        else if (this == X2Iedn8Xlarge) onX2Iedn8Xlarge();
        else if (this == X2Iedn16Xlarge) onX2Iedn16Xlarge();
        else if (this == X2Iedn24Xlarge) onX2Iedn24Xlarge();
        else if (this == X2Iedn32Xlarge) onX2Iedn32Xlarge();
        else if (this == C6ALarge) onC6ALarge();
        else if (this == C6AXlarge) onC6AXlarge();
        else if (this == C6A2Xlarge) onC6A2Xlarge();
        else if (this == C6A4Xlarge) onC6A4Xlarge();
        else if (this == C6A8Xlarge) onC6A8Xlarge();
        else if (this == C6A12Xlarge) onC6A12Xlarge();
        else if (this == C6A16Xlarge) onC6A16Xlarge();
        else if (this == C6A24Xlarge) onC6A24Xlarge();
        else if (this == C6A32Xlarge) onC6A32Xlarge();
        else if (this == C6A48Xlarge) onC6A48Xlarge();
        else if (this == C6AMetal) onC6AMetal();
        else if (this == M6AMetal) onM6AMetal();
        else if (this == I4ILarge) onI4ILarge();
        else if (this == I4IXlarge) onI4IXlarge();
        else if (this == I4I2Xlarge) onI4I2Xlarge();
        else if (this == I4I4Xlarge) onI4I4Xlarge();
        else if (this == I4I8Xlarge) onI4I8Xlarge();
        else if (this == I4I16Xlarge) onI4I16Xlarge();
        else if (this == I4I32Xlarge) onI4I32Xlarge();
        else if (this == I4IMetal) onI4IMetal();
        else if (this == X2IdnMetal) onX2IdnMetal();
        else if (this == X2IednMetal) onX2IednMetal();
        else if (this == C7GMedium) onC7GMedium();
        else if (this == C7GLarge) onC7GLarge();
        else if (this == C7GXlarge) onC7GXlarge();
        else if (this == C7G2Xlarge) onC7G2Xlarge();
        else if (this == C7G4Xlarge) onC7G4Xlarge();
        else if (this == C7G8Xlarge) onC7G8Xlarge();
        else if (this == C7G12Xlarge) onC7G12Xlarge();
        else if (this == C7G16Xlarge) onC7G16Xlarge();
        else if (this == Mac2Metal) onMac2Metal();
        else if (this == C6IdLarge) onC6IdLarge();
        else if (this == C6IdXlarge) onC6IdXlarge();
        else if (this == C6Id2Xlarge) onC6Id2Xlarge();
        else if (this == C6Id4Xlarge) onC6Id4Xlarge();
        else if (this == C6Id8Xlarge) onC6Id8Xlarge();
        else if (this == C6Id12Xlarge) onC6Id12Xlarge();
        else if (this == C6Id16Xlarge) onC6Id16Xlarge();
        else if (this == C6Id24Xlarge) onC6Id24Xlarge();
        else if (this == C6Id32Xlarge) onC6Id32Xlarge();
        else if (this == C6IdMetal) onC6IdMetal();
        else if (this == M6IdLarge) onM6IdLarge();
        else if (this == M6IdXlarge) onM6IdXlarge();
        else if (this == M6Id2Xlarge) onM6Id2Xlarge();
        else if (this == M6Id4Xlarge) onM6Id4Xlarge();
        else if (this == M6Id8Xlarge) onM6Id8Xlarge();
        else if (this == M6Id12Xlarge) onM6Id12Xlarge();
        else if (this == M6Id16Xlarge) onM6Id16Xlarge();
        else if (this == M6Id24Xlarge) onM6Id24Xlarge();
        else if (this == M6Id32Xlarge) onM6Id32Xlarge();
        else if (this == M6IdMetal) onM6IdMetal();
        else if (this == R6IdLarge) onR6IdLarge();
        else if (this == R6IdXlarge) onR6IdXlarge();
        else if (this == R6Id2Xlarge) onR6Id2Xlarge();
        else if (this == R6Id4Xlarge) onR6Id4Xlarge();
        else if (this == R6Id8Xlarge) onR6Id8Xlarge();
        else if (this == R6Id12Xlarge) onR6Id12Xlarge();
        else if (this == R6Id16Xlarge) onR6Id16Xlarge();
        else if (this == R6Id24Xlarge) onR6Id24Xlarge();
        else if (this == R6Id32Xlarge) onR6Id32Xlarge();
        else if (this == R6IdMetal) onR6IdMetal();
        else if (this == R6ALarge) onR6ALarge();
        else if (this == R6AXlarge) onR6AXlarge();
        else if (this == R6A2Xlarge) onR6A2Xlarge();
        else if (this == R6A4Xlarge) onR6A4Xlarge();
        else if (this == R6A8Xlarge) onR6A8Xlarge();
        else if (this == R6A12Xlarge) onR6A12Xlarge();
        else if (this == R6A16Xlarge) onR6A16Xlarge();
        else if (this == R6A24Xlarge) onR6A24Xlarge();
        else if (this == R6A32Xlarge) onR6A32Xlarge();
        else if (this == R6A48Xlarge) onR6A48Xlarge();
        else if (this == R6AMetal) onR6AMetal();
        else if (this == P4De24Xlarge) onP4De24Xlarge();
        else if (this == U3Tb156Xlarge) onU3Tb156Xlarge();
        else if (this == U18Tb1112Xlarge) onU18Tb1112Xlarge();
        else if (this == U24Tb1112Xlarge) onU24Tb1112Xlarge();
        else if (this == Trn12Xlarge) onTrn12Xlarge();
        else if (this == Trn132Xlarge) onTrn132Xlarge();
        else if (this == Hpc6Id32Xlarge) onHpc6Id32Xlarge();
        else if (this == C6InLarge) onC6InLarge();
        else if (this == C6InXlarge) onC6InXlarge();
        else if (this == C6In2Xlarge) onC6In2Xlarge();
        else if (this == C6In4Xlarge) onC6In4Xlarge();
        else if (this == C6In8Xlarge) onC6In8Xlarge();
        else if (this == C6In12Xlarge) onC6In12Xlarge();
        else if (this == C6In16Xlarge) onC6In16Xlarge();
        else if (this == C6In24Xlarge) onC6In24Xlarge();
        else if (this == C6In32Xlarge) onC6In32Xlarge();
        else if (this == M6InLarge) onM6InLarge();
        else if (this == M6InXlarge) onM6InXlarge();
        else if (this == M6In2Xlarge) onM6In2Xlarge();
        else if (this == M6In4Xlarge) onM6In4Xlarge();
        else if (this == M6In8Xlarge) onM6In8Xlarge();
        else if (this == M6In12Xlarge) onM6In12Xlarge();
        else if (this == M6In16Xlarge) onM6In16Xlarge();
        else if (this == M6In24Xlarge) onM6In24Xlarge();
        else if (this == M6In32Xlarge) onM6In32Xlarge();
        else if (this == M6IdnLarge) onM6IdnLarge();
        else if (this == M6IdnXlarge) onM6IdnXlarge();
        else if (this == M6Idn2Xlarge) onM6Idn2Xlarge();
        else if (this == M6Idn4Xlarge) onM6Idn4Xlarge();
        else if (this == M6Idn8Xlarge) onM6Idn8Xlarge();
        else if (this == M6Idn12Xlarge) onM6Idn12Xlarge();
        else if (this == M6Idn16Xlarge) onM6Idn16Xlarge();
        else if (this == M6Idn24Xlarge) onM6Idn24Xlarge();
        else if (this == M6Idn32Xlarge) onM6Idn32Xlarge();
        else if (this == R6InLarge) onR6InLarge();
        else if (this == R6InXlarge) onR6InXlarge();
        else if (this == R6In2Xlarge) onR6In2Xlarge();
        else if (this == R6In4Xlarge) onR6In4Xlarge();
        else if (this == R6In8Xlarge) onR6In8Xlarge();
        else if (this == R6In12Xlarge) onR6In12Xlarge();
        else if (this == R6In16Xlarge) onR6In16Xlarge();
        else if (this == R6In24Xlarge) onR6In24Xlarge();
        else if (this == R6In32Xlarge) onR6In32Xlarge();
        else if (this == R6IdnLarge) onR6IdnLarge();
        else if (this == R6IdnXlarge) onR6IdnXlarge();
        else if (this == R6Idn2Xlarge) onR6Idn2Xlarge();
        else if (this == R6Idn4Xlarge) onR6Idn4Xlarge();
        else if (this == R6Idn8Xlarge) onR6Idn8Xlarge();
        else if (this == R6Idn12Xlarge) onR6Idn12Xlarge();
        else if (this == R6Idn16Xlarge) onR6Idn16Xlarge();
        else if (this == R6Idn24Xlarge) onR6Idn24Xlarge();
        else if (this == R6Idn32Xlarge) onR6Idn32Xlarge();
        else if (this == C7GMetal) onC7GMetal();
        else if (this == M7GMedium) onM7GMedium();
        else if (this == M7GLarge) onM7GLarge();
        else if (this == M7GXlarge) onM7GXlarge();
        else if (this == M7G2Xlarge) onM7G2Xlarge();
        else if (this == M7G4Xlarge) onM7G4Xlarge();
        else if (this == M7G8Xlarge) onM7G8Xlarge();
        else if (this == M7G12Xlarge) onM7G12Xlarge();
        else if (this == M7G16Xlarge) onM7G16Xlarge();
        else if (this == M7GMetal) onM7GMetal();
        else if (this == R7GMedium) onR7GMedium();
        else if (this == R7GLarge) onR7GLarge();
        else if (this == R7GXlarge) onR7GXlarge();
        else if (this == R7G2Xlarge) onR7G2Xlarge();
        else if (this == R7G4Xlarge) onR7G4Xlarge();
        else if (this == R7G8Xlarge) onR7G8Xlarge();
        else if (this == R7G12Xlarge) onR7G12Xlarge();
        else if (this == R7G16Xlarge) onR7G16Xlarge();
        else if (this == R7GMetal) onR7GMetal();
        else if (this == C6InMetal) onC6InMetal();
        else if (this == M6InMetal) onM6InMetal();
        else if (this == M6IdnMetal) onM6IdnMetal();
        else if (this == R6InMetal) onR6InMetal();
        else if (this == R6IdnMetal) onR6IdnMetal();
        else if (this == Inf2Xlarge) onInf2Xlarge();
        else if (this == Inf28Xlarge) onInf28Xlarge();
        else if (this == Inf224Xlarge) onInf224Xlarge();
        else if (this == Inf248Xlarge) onInf248Xlarge();
        else if (this == Trn1N32Xlarge) onTrn1N32Xlarge();
        else if (this == I4GLarge) onI4GLarge();
        else if (this == I4GXlarge) onI4GXlarge();
        else if (this == I4G2Xlarge) onI4G2Xlarge();
        else if (this == I4G4Xlarge) onI4G4Xlarge();
        else if (this == I4G8Xlarge) onI4G8Xlarge();
        else if (this == I4G16Xlarge) onI4G16Xlarge();
        else if (this == Hpc7G4Xlarge) onHpc7G4Xlarge();
        else if (this == Hpc7G8Xlarge) onHpc7G8Xlarge();
        else if (this == Hpc7G16Xlarge) onHpc7G16Xlarge();
        else if (this == C7GnMedium) onC7GnMedium();
        else if (this == C7GnLarge) onC7GnLarge();
        else if (this == C7GnXlarge) onC7GnXlarge();
        else if (this == C7Gn2Xlarge) onC7Gn2Xlarge();
        else if (this == C7Gn4Xlarge) onC7Gn4Xlarge();
        else if (this == C7Gn8Xlarge) onC7Gn8Xlarge();
        else if (this == C7Gn12Xlarge) onC7Gn12Xlarge();
        else if (this == C7Gn16Xlarge) onC7Gn16Xlarge();
        else if (this == P548Xlarge) onP548Xlarge();
        else if (this == M7ILarge) onM7ILarge();
        else if (this == M7IXlarge) onM7IXlarge();
        else if (this == M7I2Xlarge) onM7I2Xlarge();
        else if (this == M7I4Xlarge) onM7I4Xlarge();
        else if (this == M7I8Xlarge) onM7I8Xlarge();
        else if (this == M7I12Xlarge) onM7I12Xlarge();
        else if (this == M7I16Xlarge) onM7I16Xlarge();
        else if (this == M7I24Xlarge) onM7I24Xlarge();
        else if (this == M7I48Xlarge) onM7I48Xlarge();
        else if (this == M7IFlexLarge) onM7IFlexLarge();
        else if (this == M7IFlexXlarge) onM7IFlexXlarge();
        else if (this == M7IFlex2Xlarge) onM7IFlex2Xlarge();
        else if (this == M7IFlex4Xlarge) onM7IFlex4Xlarge();
        else if (this == M7IFlex8Xlarge) onM7IFlex8Xlarge();
        else if (this == M7AMedium) onM7AMedium();
        else if (this == M7ALarge) onM7ALarge();
        else if (this == M7AXlarge) onM7AXlarge();
        else if (this == M7A2Xlarge) onM7A2Xlarge();
        else if (this == M7A4Xlarge) onM7A4Xlarge();
        else if (this == M7A8Xlarge) onM7A8Xlarge();
        else if (this == M7A12Xlarge) onM7A12Xlarge();
        else if (this == M7A16Xlarge) onM7A16Xlarge();
        else if (this == M7A24Xlarge) onM7A24Xlarge();
        else if (this == M7A32Xlarge) onM7A32Xlarge();
        else if (this == M7A48Xlarge) onM7A48Xlarge();
        else if (this == M7AMetal48Xl) onM7AMetal48Xl();
        else if (this == Hpc7A12Xlarge) onHpc7A12Xlarge();
        else if (this == Hpc7A24Xlarge) onHpc7A24Xlarge();
        else if (this == Hpc7A48Xlarge) onHpc7A48Xlarge();
        else if (this == Hpc7A96Xlarge) onHpc7A96Xlarge();
        else if (this == C7GdMedium) onC7GdMedium();
        else if (this == C7GdLarge) onC7GdLarge();
        else if (this == C7GdXlarge) onC7GdXlarge();
        else if (this == C7Gd2Xlarge) onC7Gd2Xlarge();
        else if (this == C7Gd4Xlarge) onC7Gd4Xlarge();
        else if (this == C7Gd8Xlarge) onC7Gd8Xlarge();
        else if (this == C7Gd12Xlarge) onC7Gd12Xlarge();
        else if (this == C7Gd16Xlarge) onC7Gd16Xlarge();
        else if (this == M7GdMedium) onM7GdMedium();
        else if (this == M7GdLarge) onM7GdLarge();
        else if (this == M7GdXlarge) onM7GdXlarge();
        else if (this == M7Gd2Xlarge) onM7Gd2Xlarge();
        else if (this == M7Gd4Xlarge) onM7Gd4Xlarge();
        else if (this == M7Gd8Xlarge) onM7Gd8Xlarge();
        else if (this == M7Gd12Xlarge) onM7Gd12Xlarge();
        else if (this == M7Gd16Xlarge) onM7Gd16Xlarge();
        else if (this == R7GdMedium) onR7GdMedium();
        else if (this == R7GdLarge) onR7GdLarge();
        else if (this == R7GdXlarge) onR7GdXlarge();
        else if (this == R7Gd2Xlarge) onR7Gd2Xlarge();
        else if (this == R7Gd4Xlarge) onR7Gd4Xlarge();
        else if (this == R7Gd8Xlarge) onR7Gd8Xlarge();
        else if (this == R7Gd12Xlarge) onR7Gd12Xlarge();
        else if (this == R7Gd16Xlarge) onR7Gd16Xlarge();
        else if (this == R7AMedium) onR7AMedium();
        else if (this == R7ALarge) onR7ALarge();
        else if (this == R7AXlarge) onR7AXlarge();
        else if (this == R7A2Xlarge) onR7A2Xlarge();
        else if (this == R7A4Xlarge) onR7A4Xlarge();
        else if (this == R7A8Xlarge) onR7A8Xlarge();
        else if (this == R7A12Xlarge) onR7A12Xlarge();
        else if (this == R7A16Xlarge) onR7A16Xlarge();
        else if (this == R7A24Xlarge) onR7A24Xlarge();
        else if (this == R7A32Xlarge) onR7A32Xlarge();
        else if (this == R7A48Xlarge) onR7A48Xlarge();
        else if (this == C7ILarge) onC7ILarge();
        else if (this == C7IXlarge) onC7IXlarge();
        else if (this == C7I2Xlarge) onC7I2Xlarge();
        else if (this == C7I4Xlarge) onC7I4Xlarge();
        else if (this == C7I8Xlarge) onC7I8Xlarge();
        else if (this == C7I12Xlarge) onC7I12Xlarge();
        else if (this == C7I16Xlarge) onC7I16Xlarge();
        else if (this == C7I24Xlarge) onC7I24Xlarge();
        else if (this == C7I48Xlarge) onC7I48Xlarge();
        else if (this == Mac2M2ProMetal) onMac2M2ProMetal();
        else if (this == R7IzLarge) onR7IzLarge();
        else if (this == R7IzXlarge) onR7IzXlarge();
        else if (this == R7Iz2Xlarge) onR7Iz2Xlarge();
        else if (this == R7Iz4Xlarge) onR7Iz4Xlarge();
        else if (this == R7Iz8Xlarge) onR7Iz8Xlarge();
        else if (this == R7Iz12Xlarge) onR7Iz12Xlarge();
        else if (this == R7Iz16Xlarge) onR7Iz16Xlarge();
        else if (this == R7Iz32Xlarge) onR7Iz32Xlarge();
        else if (this == C7AMedium) onC7AMedium();
        else if (this == C7ALarge) onC7ALarge();
        else if (this == C7AXlarge) onC7AXlarge();
        else if (this == C7A2Xlarge) onC7A2Xlarge();
        else if (this == C7A4Xlarge) onC7A4Xlarge();
        else if (this == C7A8Xlarge) onC7A8Xlarge();
        else if (this == C7A12Xlarge) onC7A12Xlarge();
        else if (this == C7A16Xlarge) onC7A16Xlarge();
        else if (this == C7A24Xlarge) onC7A24Xlarge();
        else if (this == C7A32Xlarge) onC7A32Xlarge();
        else if (this == C7A48Xlarge) onC7A48Xlarge();
        else if (this == C7AMetal48Xl) onC7AMetal48Xl();
        else if (this == R7AMetal48Xl) onR7AMetal48Xl();
        else if (this == R7ILarge) onR7ILarge();
        else if (this == R7IXlarge) onR7IXlarge();
        else if (this == R7I2Xlarge) onR7I2Xlarge();
        else if (this == R7I4Xlarge) onR7I4Xlarge();
        else if (this == R7I8Xlarge) onR7I8Xlarge();
        else if (this == R7I12Xlarge) onR7I12Xlarge();
        else if (this == R7I16Xlarge) onR7I16Xlarge();
        else if (this == R7I24Xlarge) onR7I24Xlarge();
        else if (this == R7I48Xlarge) onR7I48Xlarge();
        else if (this == Dl2Q24Xlarge) onDl2Q24Xlarge();
        else if (this == Mac2M2Metal) onMac2M2Metal();
        else if (this == I4I12Xlarge) onI4I12Xlarge();
        else if (this == I4I24Xlarge) onI4I24Xlarge();
        else if (this == C7IMetal24Xl) onC7IMetal24Xl();
        else if (this == C7IMetal48Xl) onC7IMetal48Xl();
        else if (this == M7IMetal24Xl) onM7IMetal24Xl();
        else if (this == M7IMetal48Xl) onM7IMetal48Xl();
        else if (this == R7IMetal24Xl) onR7IMetal24Xl();
        else if (this == R7IMetal48Xl) onR7IMetal48Xl();
        else if (this == R7IzMetal16Xl) onR7IzMetal16Xl();
        else if (this == R7IzMetal32Xl) onR7IzMetal32Xl();
        else if (this == C7GdMetal) onC7GdMetal();
        else if (this == M7GdMetal) onM7GdMetal();
        else if (this == R7GdMetal) onR7GdMetal();
        else if (this == G6Xlarge) onG6Xlarge();
        else if (this == G62Xlarge) onG62Xlarge();
        else if (this == G64Xlarge) onG64Xlarge();
        else if (this == G68Xlarge) onG68Xlarge();
        else if (this == G612Xlarge) onG612Xlarge();
        else if (this == G616Xlarge) onG616Xlarge();
        else if (this == G624Xlarge) onG624Xlarge();
        else if (this == G648Xlarge) onG648Xlarge();
        else if (this == Gr64Xlarge) onGr64Xlarge();
        else if (this == Gr68Xlarge) onGr68Xlarge();
        else if (this == C7IFlexLarge) onC7IFlexLarge();
        else if (this == C7IFlexXlarge) onC7IFlexXlarge();
        else if (this == C7IFlex2Xlarge) onC7IFlex2Xlarge();
        else if (this == C7IFlex4Xlarge) onC7IFlex4Xlarge();
        else if (this == C7IFlex8Xlarge) onC7IFlex8Xlarge();
        else if (this == U7I12Tb224Xlarge) onU7I12Tb224Xlarge();
        else if (this == U7In16Tb224Xlarge) onU7In16Tb224Xlarge();
        else if (this == U7In24Tb224Xlarge) onU7In24Tb224Xlarge();
        else if (this == U7In32Tb224Xlarge) onU7In32Tb224Xlarge();
        else if (this == U7Ib12Tb224Xlarge) onU7Ib12Tb224Xlarge();
        else if (this == C7GnMetal) onC7GnMetal();
        else if (this == R8GMedium) onR8GMedium();
        else if (this == R8GLarge) onR8GLarge();
        else if (this == R8GXlarge) onR8GXlarge();
        else if (this == R8G2Xlarge) onR8G2Xlarge();
        else if (this == R8G4Xlarge) onR8G4Xlarge();
        else if (this == R8G8Xlarge) onR8G8Xlarge();
        else if (this == R8G12Xlarge) onR8G12Xlarge();
        else if (this == R8G16Xlarge) onR8G16Xlarge();
        else if (this == R8G24Xlarge) onR8G24Xlarge();
        else if (this == R8G48Xlarge) onR8G48Xlarge();
        else if (this == R8GMetal24Xl) onR8GMetal24Xl();
        else if (this == R8GMetal48Xl) onR8GMetal48Xl();
        else if (this == Mac2M1UltraMetal) onMac2M1UltraMetal();
        else if (this == G6EXlarge) onG6EXlarge();
        else if (this == G6E2Xlarge) onG6E2Xlarge();
        else if (this == G6E4Xlarge) onG6E4Xlarge();
        else if (this == G6E8Xlarge) onG6E8Xlarge();
        else if (this == G6E12Xlarge) onG6E12Xlarge();
        else if (this == G6E16Xlarge) onG6E16Xlarge();
        else if (this == G6E24Xlarge) onG6E24Xlarge();
        else if (this == G6E48Xlarge) onG6E48Xlarge();
        else if (this == C8GMedium) onC8GMedium();
        else if (this == C8GLarge) onC8GLarge();
        else if (this == C8GXlarge) onC8GXlarge();
        else if (this == C8G2Xlarge) onC8G2Xlarge();
        else if (this == C8G4Xlarge) onC8G4Xlarge();
        else if (this == C8G8Xlarge) onC8G8Xlarge();
        else if (this == C8G12Xlarge) onC8G12Xlarge();
        else if (this == C8G16Xlarge) onC8G16Xlarge();
        else if (this == C8G24Xlarge) onC8G24Xlarge();
        else if (this == C8G48Xlarge) onC8G48Xlarge();
        else if (this == C8GMetal24Xl) onC8GMetal24Xl();
        else if (this == C8GMetal48Xl) onC8GMetal48Xl();
        else if (this == M8GMedium) onM8GMedium();
        else if (this == M8GLarge) onM8GLarge();
        else if (this == M8GXlarge) onM8GXlarge();
        else if (this == M8G2Xlarge) onM8G2Xlarge();
        else if (this == M8G4Xlarge) onM8G4Xlarge();
        else if (this == M8G8Xlarge) onM8G8Xlarge();
        else if (this == M8G12Xlarge) onM8G12Xlarge();
        else if (this == M8G16Xlarge) onM8G16Xlarge();
        else if (this == M8G24Xlarge) onM8G24Xlarge();
        else if (this == M8G48Xlarge) onM8G48Xlarge();
        else if (this == M8GMetal24Xl) onM8GMetal24Xl();
        else if (this == M8GMetal48Xl) onM8GMetal48Xl();
        else if (this == X8GMedium) onX8GMedium();
        else if (this == X8GLarge) onX8GLarge();
        else if (this == X8GXlarge) onX8GXlarge();
        else if (this == X8G2Xlarge) onX8G2Xlarge();
        else if (this == X8G4Xlarge) onX8G4Xlarge();
        else if (this == X8G8Xlarge) onX8G8Xlarge();
        else if (this == X8G12Xlarge) onX8G12Xlarge();
        else if (this == X8G16Xlarge) onX8G16Xlarge();
        else if (this == X8G24Xlarge) onX8G24Xlarge();
        else if (this == X8G48Xlarge) onX8G48Xlarge();
        else if (this == X8GMetal24Xl) onX8GMetal24Xl();
        else if (this == X8GMetal48Xl) onX8GMetal48Xl();
        else if (this == I7IeLarge) onI7IeLarge();
        else if (this == I7IeXlarge) onI7IeXlarge();
        else if (this == I7Ie2Xlarge) onI7Ie2Xlarge();
        else if (this == I7Ie3Xlarge) onI7Ie3Xlarge();
        else if (this == I7Ie6Xlarge) onI7Ie6Xlarge();
        else if (this == I7Ie12Xlarge) onI7Ie12Xlarge();
        else if (this == I7Ie18Xlarge) onI7Ie18Xlarge();
        else if (this == I7Ie24Xlarge) onI7Ie24Xlarge();
        else if (this == I7Ie48Xlarge) onI7Ie48Xlarge();
        else if (this == I8GLarge) onI8GLarge();
        else if (this == I8GXlarge) onI8GXlarge();
        else if (this == I8G2Xlarge) onI8G2Xlarge();
        else if (this == I8G4Xlarge) onI8G4Xlarge();
        else if (this == I8G8Xlarge) onI8G8Xlarge();
        else if (this == I8G12Xlarge) onI8G12Xlarge();
        else if (this == I8G16Xlarge) onI8G16Xlarge();
        else if (this == I8G24Xlarge) onI8G24Xlarge();
        else if (this == I8GMetal24Xl) onI8GMetal24Xl();
        else if (this == U7I6Tb112Xlarge) onU7I6Tb112Xlarge();
        else if (this == U7I8Tb112Xlarge) onU7I8Tb112Xlarge();
        else if (this == U7Inh32Tb480Xlarge) onU7Inh32Tb480Xlarge();
        else if (this == P5E48Xlarge) onP5E48Xlarge();
        else if (this == P5En48Xlarge) onP5En48Xlarge();
        else if (this == F212Xlarge) onF212Xlarge();
        else if (this == F248Xlarge) onF248Xlarge();
        else if (this == Trn248Xlarge) onTrn248Xlarge();
        else if (this == C7IFlex12Xlarge) onC7IFlex12Xlarge();
        else if (this == C7IFlex16Xlarge) onC7IFlex16Xlarge();
        else if (this == M7IFlex12Xlarge) onM7IFlex12Xlarge();
        else if (this == M7IFlex16Xlarge) onM7IFlex16Xlarge();
        else if (this == I7IeMetal24Xl) onI7IeMetal24Xl();
        else if (this == I7IeMetal48Xl) onI7IeMetal48Xl();
        else if (this == I8G48Xlarge) onI8G48Xlarge();
        else if (this == C8GdMedium) onC8GdMedium();
        else if (this == C8GdLarge) onC8GdLarge();
        else if (this == C8GdXlarge) onC8GdXlarge();
        else if (this == C8Gd2Xlarge) onC8Gd2Xlarge();
        else if (this == C8Gd4Xlarge) onC8Gd4Xlarge();
        else if (this == C8Gd8Xlarge) onC8Gd8Xlarge();
        else if (this == C8Gd12Xlarge) onC8Gd12Xlarge();
        else if (this == C8Gd16Xlarge) onC8Gd16Xlarge();
        else if (this == C8Gd24Xlarge) onC8Gd24Xlarge();
        else if (this == C8Gd48Xlarge) onC8Gd48Xlarge();
        else if (this == C8GdMetal24Xl) onC8GdMetal24Xl();
        else if (this == C8GdMetal48Xl) onC8GdMetal48Xl();
        else if (this == I7ILarge) onI7ILarge();
        else if (this == I7IXlarge) onI7IXlarge();
        else if (this == I7I2Xlarge) onI7I2Xlarge();
        else if (this == I7I4Xlarge) onI7I4Xlarge();
        else if (this == I7I8Xlarge) onI7I8Xlarge();
        else if (this == I7I12Xlarge) onI7I12Xlarge();
        else if (this == I7I16Xlarge) onI7I16Xlarge();
        else if (this == I7I24Xlarge) onI7I24Xlarge();
        else if (this == I7I48Xlarge) onI7I48Xlarge();
        else if (this == I7IMetal24Xl) onI7IMetal24Xl();
        else if (this == I7IMetal48Xl) onI7IMetal48Xl();
        else if (this == P6B20048Xlarge) onP6B20048Xlarge();
        else if (this == M8GdMedium) onM8GdMedium();
        else if (this == M8GdLarge) onM8GdLarge();
        else if (this == M8GdXlarge) onM8GdXlarge();
        else if (this == M8Gd2Xlarge) onM8Gd2Xlarge();
        else if (this == M8Gd4Xlarge) onM8Gd4Xlarge();
        else if (this == M8Gd8Xlarge) onM8Gd8Xlarge();
        else if (this == M8Gd12Xlarge) onM8Gd12Xlarge();
        else if (this == M8Gd16Xlarge) onM8Gd16Xlarge();
        else if (this == M8Gd24Xlarge) onM8Gd24Xlarge();
        else if (this == M8Gd48Xlarge) onM8Gd48Xlarge();
        else if (this == M8GdMetal24Xl) onM8GdMetal24Xl();
        else if (this == M8GdMetal48Xl) onM8GdMetal48Xl();
        else if (this == R8GdMedium) onR8GdMedium();
        else if (this == R8GdLarge) onR8GdLarge();
        else if (this == R8GdXlarge) onR8GdXlarge();
        else if (this == R8Gd2Xlarge) onR8Gd2Xlarge();
        else if (this == R8Gd4Xlarge) onR8Gd4Xlarge();
        else if (this == R8Gd8Xlarge) onR8Gd8Xlarge();
        else if (this == R8Gd12Xlarge) onR8Gd12Xlarge();
        else if (this == R8Gd16Xlarge) onR8Gd16Xlarge();
        else if (this == R8Gd24Xlarge) onR8Gd24Xlarge();
        else if (this == R8Gd48Xlarge) onR8Gd48Xlarge();
        else if (this == R8GdMetal24Xl) onR8GdMetal24Xl();
        else if (this == R8GdMetal48Xl) onR8GdMetal48Xl();
        else if (this == C8GnMedium) onC8GnMedium();
        else if (this == C8GnLarge) onC8GnLarge();
        else if (this == C8GnXlarge) onC8GnXlarge();
        else if (this == C8Gn2Xlarge) onC8Gn2Xlarge();
        else if (this == C8Gn4Xlarge) onC8Gn4Xlarge();
        else if (this == C8Gn8Xlarge) onC8Gn8Xlarge();
        else if (this == C8Gn12Xlarge) onC8Gn12Xlarge();
        else if (this == C8Gn16Xlarge) onC8Gn16Xlarge();
        else if (this == C8Gn24Xlarge) onC8Gn24Xlarge();
        else if (this == C8Gn48Xlarge) onC8Gn48Xlarge();
        else if (this == C8GnMetal24Xl) onC8GnMetal24Xl();
        else if (this == C8GnMetal48Xl) onC8GnMetal48Xl();
        else if (this == F26Xlarge) onF26Xlarge();
        else if (this == P6EGb20036Xlarge) onP6EGb20036Xlarge();
        else if (this == G6FLarge) onG6FLarge();
        else if (this == G6FXlarge) onG6FXlarge();
        else if (this == G6F2Xlarge) onG6F2Xlarge();
        else if (this == G6F4Xlarge) onG6F4Xlarge();
        else if (this == Gr6F4Xlarge) onGr6F4Xlarge();
        else if (this == P54Xlarge) onP54Xlarge();
        else if (this == R8ILarge) onR8ILarge();
        else if (this == R8IXlarge) onR8IXlarge();
        else if (this == R8I2Xlarge) onR8I2Xlarge();
        else if (this == R8I4Xlarge) onR8I4Xlarge();
        else if (this == R8I8Xlarge) onR8I8Xlarge();
        else if (this == R8I12Xlarge) onR8I12Xlarge();
        else if (this == R8I16Xlarge) onR8I16Xlarge();
        else if (this == R8I24Xlarge) onR8I24Xlarge();
        else if (this == R8I32Xlarge) onR8I32Xlarge();
        else if (this == R8I48Xlarge) onR8I48Xlarge();
        else if (this == R8I96Xlarge) onR8I96Xlarge();
        else if (this == R8IMetal48Xl) onR8IMetal48Xl();
        else if (this == R8IMetal96Xl) onR8IMetal96Xl();
        else if (this == R8IFlexLarge) onR8IFlexLarge();
        else if (this == R8IFlexXlarge) onR8IFlexXlarge();
        else if (this == R8IFlex2Xlarge) onR8IFlex2Xlarge();
        else if (this == R8IFlex4Xlarge) onR8IFlex4Xlarge();
        else if (this == R8IFlex8Xlarge) onR8IFlex8Xlarge();
        else if (this == R8IFlex12Xlarge) onR8IFlex12Xlarge();
        else if (this == R8IFlex16Xlarge) onR8IFlex16Xlarge();
        else if (this == M8ILarge) onM8ILarge();
        else if (this == M8IXlarge) onM8IXlarge();
        else if (this == M8I2Xlarge) onM8I2Xlarge();
        else if (this == M8I4Xlarge) onM8I4Xlarge();
        else if (this == M8I8Xlarge) onM8I8Xlarge();
        else if (this == M8I12Xlarge) onM8I12Xlarge();
        else if (this == M8I16Xlarge) onM8I16Xlarge();
        else if (this == M8I24Xlarge) onM8I24Xlarge();
        else if (this == M8I32Xlarge) onM8I32Xlarge();
        else if (this == M8I48Xlarge) onM8I48Xlarge();
        else if (this == M8I96Xlarge) onM8I96Xlarge();
        else if (this == M8IMetal48Xl) onM8IMetal48Xl();
        else if (this == M8IMetal96Xl) onM8IMetal96Xl();
        else if (this == M8IFlexLarge) onM8IFlexLarge();
        else if (this == M8IFlexXlarge) onM8IFlexXlarge();
        else if (this == M8IFlex2Xlarge) onM8IFlex2Xlarge();
        else if (this == M8IFlex4Xlarge) onM8IFlex4Xlarge();
        else if (this == M8IFlex8Xlarge) onM8IFlex8Xlarge();
        else if (this == M8IFlex12Xlarge) onM8IFlex12Xlarge();
        else if (this == M8IFlex16Xlarge) onM8IFlex16Xlarge();
        else if (this == I8GeLarge) onI8GeLarge();
        else if (this == I8GeXlarge) onI8GeXlarge();
        else if (this == I8Ge2Xlarge) onI8Ge2Xlarge();
        else if (this == I8Ge3Xlarge) onI8Ge3Xlarge();
        else if (this == I8Ge6Xlarge) onI8Ge6Xlarge();
        else if (this == I8Ge12Xlarge) onI8Ge12Xlarge();
        else if (this == I8Ge18Xlarge) onI8Ge18Xlarge();
        else if (this == I8Ge24Xlarge) onI8Ge24Xlarge();
        else if (this == I8Ge48Xlarge) onI8Ge48Xlarge();
        else if (this == I8GeMetal24Xl) onI8GeMetal24Xl();
        else if (this == I8GeMetal48Xl) onI8GeMetal48Xl();
        else if (this == MacM4Metal) onMacM4Metal();
        else if (this == MacM4ProMetal) onMacM4ProMetal();
        else if (this == R8GnMedium) onR8GnMedium();
        else if (this == R8GnLarge) onR8GnLarge();
        else if (this == R8GnXlarge) onR8GnXlarge();
        else if (this == R8Gn2Xlarge) onR8Gn2Xlarge();
        else if (this == R8Gn4Xlarge) onR8Gn4Xlarge();
        else if (this == R8Gn8Xlarge) onR8Gn8Xlarge();
        else if (this == R8Gn12Xlarge) onR8Gn12Xlarge();
        else if (this == R8Gn16Xlarge) onR8Gn16Xlarge();
        else if (this == R8Gn24Xlarge) onR8Gn24Xlarge();
        else if (this == R8Gn48Xlarge) onR8Gn48Xlarge();
        else if (this == R8GnMetal24Xl) onR8GnMetal24Xl();
        else if (this == R8GnMetal48Xl) onR8GnMetal48Xl();
        else if (this == C8ILarge) onC8ILarge();
        else if (this == C8IXlarge) onC8IXlarge();
        else if (this == C8I2Xlarge) onC8I2Xlarge();
        else if (this == C8I4Xlarge) onC8I4Xlarge();
        else if (this == C8I8Xlarge) onC8I8Xlarge();
        else if (this == C8I12Xlarge) onC8I12Xlarge();
        else if (this == C8I16Xlarge) onC8I16Xlarge();
        else if (this == C8I24Xlarge) onC8I24Xlarge();
        else if (this == C8I32Xlarge) onC8I32Xlarge();
        else if (this == C8I48Xlarge) onC8I48Xlarge();
        else if (this == C8I96Xlarge) onC8I96Xlarge();
        else if (this == C8IMetal48Xl) onC8IMetal48Xl();
        else if (this == C8IMetal96Xl) onC8IMetal96Xl();
        else if (this == C8IFlexLarge) onC8IFlexLarge();
        else if (this == C8IFlexXlarge) onC8IFlexXlarge();
        else if (this == C8IFlex2Xlarge) onC8IFlex2Xlarge();
        else if (this == C8IFlex4Xlarge) onC8IFlex4Xlarge();
        else if (this == C8IFlex8Xlarge) onC8IFlex8Xlarge();
        else if (this == C8IFlex12Xlarge) onC8IFlex12Xlarge();
        else if (this == C8IFlex16Xlarge) onC8IFlex16Xlarge();
        else if (this == R8GbMedium) onR8GbMedium();
        else if (this == R8GbLarge) onR8GbLarge();
        else if (this == R8GbXlarge) onR8GbXlarge();
        else if (this == R8Gb2Xlarge) onR8Gb2Xlarge();
        else if (this == R8Gb4Xlarge) onR8Gb4Xlarge();
        else if (this == R8Gb8Xlarge) onR8Gb8Xlarge();
        else if (this == R8Gb12Xlarge) onR8Gb12Xlarge();
        else if (this == R8Gb16Xlarge) onR8Gb16Xlarge();
        else if (this == R8Gb24Xlarge) onR8Gb24Xlarge();
        else if (this == R8GbMetal24Xl) onR8GbMetal24Xl();
        else if (this == M8AMedium) onM8AMedium();
        else if (this == M8ALarge) onM8ALarge();
        else if (this == M8AXlarge) onM8AXlarge();
        else if (this == M8A2Xlarge) onM8A2Xlarge();
        else if (this == M8A4Xlarge) onM8A4Xlarge();
        else if (this == M8A8Xlarge) onM8A8Xlarge();
        else if (this == M8A12Xlarge) onM8A12Xlarge();
        else if (this == M8A16Xlarge) onM8A16Xlarge();
        else if (this == M8A24Xlarge) onM8A24Xlarge();
        else if (this == M8A48Xlarge) onM8A48Xlarge();
        else if (this == M8AMetal24Xl) onM8AMetal24Xl();
        else if (this == M8AMetal48Xl) onM8AMetal48Xl();
        else if (this == Trn23Xlarge) onTrn23Xlarge();
        else if (this == R8AMedium) onR8AMedium();
        else if (this == R8ALarge) onR8ALarge();
        else if (this == R8AXlarge) onR8AXlarge();
        else if (this == R8A2Xlarge) onR8A2Xlarge();
        else if (this == R8A4Xlarge) onR8A4Xlarge();
        else if (this == R8A8Xlarge) onR8A8Xlarge();
        else if (this == R8A12Xlarge) onR8A12Xlarge();
        else if (this == R8A16Xlarge) onR8A16Xlarge();
        else if (this == R8A24Xlarge) onR8A24Xlarge();
        else if (this == R8A48Xlarge) onR8A48Xlarge();
        else if (this == R8AMetal24Xl) onR8AMetal24Xl();
        else if (this == R8AMetal48Xl) onR8AMetal48Xl();
        else if (this == P6B30048Xlarge) onP6B30048Xlarge();
        else if (this == C8AMedium) onC8AMedium();
        else if (this == C8ALarge) onC8ALarge();
        else if (this == C8AXlarge) onC8AXlarge();
        else if (this == C8A2Xlarge) onC8A2Xlarge();
        else if (this == C8A4Xlarge) onC8A4Xlarge();
        else if (this == C8A8Xlarge) onC8A8Xlarge();
        else if (this == C8A12Xlarge) onC8A12Xlarge();
        else if (this == C8A16Xlarge) onC8A16Xlarge();
        else if (this == C8A24Xlarge) onC8A24Xlarge();
        else if (this == C8A48Xlarge) onC8A48Xlarge();
        else if (this == C8AMetal24Xl) onC8AMetal24Xl();
        else if (this == C8AMetal48Xl) onC8AMetal48Xl();
        else if (this == C8Gb12Xlarge) onC8Gb12Xlarge();
        else if (this == C8Gb16Xlarge) onC8Gb16Xlarge();
        else if (this == C8Gb24Xlarge) onC8Gb24Xlarge();
        else if (this == C8Gb2Xlarge) onC8Gb2Xlarge();
        else if (this == C8Gb4Xlarge) onC8Gb4Xlarge();
        else if (this == C8Gb8Xlarge) onC8Gb8Xlarge();
        else if (this == C8GbLarge) onC8GbLarge();
        else if (this == C8GbMedium) onC8GbMedium();
        else if (this == C8GbMetal24Xl) onC8GbMetal24Xl();
        else if (this == C8GbXlarge) onC8GbXlarge();
        else if (this == C8Gb48Xlarge) onC8Gb48Xlarge();
        else if (this == C8GbMetal48Xl) onC8GbMetal48Xl();
        else if (this == M8Gb12Xlarge) onM8Gb12Xlarge();
        else if (this == M8Gb16Xlarge) onM8Gb16Xlarge();
        else if (this == M8Gb24Xlarge) onM8Gb24Xlarge();
        else if (this == M8Gb2Xlarge) onM8Gb2Xlarge();
        else if (this == M8Gb4Xlarge) onM8Gb4Xlarge();
        else if (this == M8Gb8Xlarge) onM8Gb8Xlarge();
        else if (this == M8GbLarge) onM8GbLarge();
        else if (this == M8GbMedium) onM8GbMedium();
        else if (this == M8GbXlarge) onM8GbXlarge();
        else if (this == M8Gb48Xlarge) onM8Gb48Xlarge();
        else if (this == M8GbMetal24Xl) onM8GbMetal24Xl();
        else if (this == M8GbMetal48Xl) onM8GbMetal48Xl();
        else if (this == M8Gn12Xlarge) onM8Gn12Xlarge();
        else if (this == M8Gn16Xlarge) onM8Gn16Xlarge();
        else if (this == M8Gn24Xlarge) onM8Gn24Xlarge();
        else if (this == M8Gn2Xlarge) onM8Gn2Xlarge();
        else if (this == M8Gn48Xlarge) onM8Gn48Xlarge();
        else if (this == M8Gn4Xlarge) onM8Gn4Xlarge();
        else if (this == M8Gn8Xlarge) onM8Gn8Xlarge();
        else if (this == M8GnLarge) onM8GnLarge();
        else if (this == M8GnMedium) onM8GnMedium();
        else if (this == M8GnXlarge) onM8GnXlarge();
        else if (this == M8GnMetal24Xl) onM8GnMetal24Xl();
        else if (this == M8GnMetal48Xl) onM8GnMetal48Xl();
        else if (this == X8Aedz12Xlarge) onX8Aedz12Xlarge();
        else if (this == X8Aedz24Xlarge) onX8Aedz24Xlarge();
        else if (this == X8Aedz3Xlarge) onX8Aedz3Xlarge();
        else if (this == X8Aedz6Xlarge) onX8Aedz6Xlarge();
        else if (this == X8AedzLarge) onX8AedzLarge();
        else if (this == X8AedzMetal12Xl) onX8AedzMetal12Xl();
        else if (this == X8AedzMetal24Xl) onX8AedzMetal24Xl();
        else if (this == X8AedzXlarge) onX8AedzXlarge();
        else if (this == M8AznMedium) onM8AznMedium();
        else if (this == M8AznLarge) onM8AznLarge();
        else if (this == M8AznXlarge) onM8AznXlarge();
        else if (this == M8Azn3Xlarge) onM8Azn3Xlarge();
        else if (this == M8Azn6Xlarge) onM8Azn6Xlarge();
        else if (this == M8Azn12Xlarge) onM8Azn12Xlarge();
        else if (this == M8Azn24Xlarge) onM8Azn24Xlarge();
        else if (this == M8AznMetal12Xl) onM8AznMetal12Xl();
        else if (this == M8AznMetal24Xl) onM8AznMetal24Xl();
        else if (this == X8ILarge) onX8ILarge();
        else if (this == X8IXlarge) onX8IXlarge();
        else if (this == X8I2Xlarge) onX8I2Xlarge();
        else if (this == X8I4Xlarge) onX8I4Xlarge();
        else if (this == X8I8Xlarge) onX8I8Xlarge();
        else if (this == X8I12Xlarge) onX8I12Xlarge();
        else if (this == X8I16Xlarge) onX8I16Xlarge();
        else if (this == X8I24Xlarge) onX8I24Xlarge();
        else if (this == X8I32Xlarge) onX8I32Xlarge();
        else if (this == X8I48Xlarge) onX8I48Xlarge();
        else if (this == X8I64Xlarge) onX8I64Xlarge();
        else if (this == X8I96Xlarge) onX8I96Xlarge();
        else if (this == X8IMetal48Xl) onX8IMetal48Xl();
        else if (this == X8IMetal96Xl) onX8IMetal96Xl();
        else if (this == MacM4MaxMetal) onMacM4MaxMetal();
        else if (this == G7E2Xlarge) onG7E2Xlarge();
        else if (this == G7E4Xlarge) onG7E4Xlarge();
        else if (this == G7E8Xlarge) onG7E8Xlarge();
        else if (this == G7E12Xlarge) onG7E12Xlarge();
        else if (this == G7E24Xlarge) onG7E24Xlarge();
        else if (this == G7E48Xlarge) onG7E48Xlarge();
        else if (this == R8IdLarge) onR8IdLarge();
        else if (this == R8IdXlarge) onR8IdXlarge();
        else if (this == R8Id2Xlarge) onR8Id2Xlarge();
        else if (this == R8Id4Xlarge) onR8Id4Xlarge();
        else if (this == R8Id8Xlarge) onR8Id8Xlarge();
        else if (this == R8Id12Xlarge) onR8Id12Xlarge();
        else if (this == R8Id16Xlarge) onR8Id16Xlarge();
        else if (this == R8Id24Xlarge) onR8Id24Xlarge();
        else if (this == R8Id32Xlarge) onR8Id32Xlarge();
        else if (this == R8Id48Xlarge) onR8Id48Xlarge();
        else if (this == R8Id96Xlarge) onR8Id96Xlarge();
        else if (this == R8IdMetal48Xl) onR8IdMetal48Xl();
        else if (this == R8IdMetal96Xl) onR8IdMetal96Xl();
        else if (this == C8IdLarge) onC8IdLarge();
        else if (this == C8IdXlarge) onC8IdXlarge();
        else if (this == C8Id2Xlarge) onC8Id2Xlarge();
        else if (this == C8Id4Xlarge) onC8Id4Xlarge();
        else if (this == C8Id8Xlarge) onC8Id8Xlarge();
        else if (this == C8Id12Xlarge) onC8Id12Xlarge();
        else if (this == C8Id16Xlarge) onC8Id16Xlarge();
        else if (this == C8Id24Xlarge) onC8Id24Xlarge();
        else if (this == C8Id32Xlarge) onC8Id32Xlarge();
        else if (this == C8Id48Xlarge) onC8Id48Xlarge();
        else if (this == C8Id96Xlarge) onC8Id96Xlarge();
        else if (this == C8IdMetal48Xl) onC8IdMetal48Xl();
        else if (this == C8IdMetal96Xl) onC8IdMetal96Xl();
        else if (this == M8IdLarge) onM8IdLarge();
        else if (this == M8IdXlarge) onM8IdXlarge();
        else if (this == M8Id2Xlarge) onM8Id2Xlarge();
        else if (this == M8Id4Xlarge) onM8Id4Xlarge();
        else if (this == M8Id8Xlarge) onM8Id8Xlarge();
        else if (this == M8Id12Xlarge) onM8Id12Xlarge();
        else if (this == M8Id16Xlarge) onM8Id16Xlarge();
        else if (this == M8Id24Xlarge) onM8Id24Xlarge();
        else if (this == M8Id32Xlarge) onM8Id32Xlarge();
        else if (this == M8Id48Xlarge) onM8Id48Xlarge();
        else if (this == M8Id96Xlarge) onM8Id96Xlarge();
        else if (this == M8IdMetal48Xl) onM8IdMetal48Xl();
        else if (this == M8IdMetal96Xl) onM8IdMetal96Xl();
        else if (this == Hpc8A96Xlarge) onHpc8A96Xlarge();
        else if (this == C8InLarge) onC8InLarge();
        else if (this == C8InXlarge) onC8InXlarge();
        else if (this == C8In2Xlarge) onC8In2Xlarge();
        else if (this == C8In4Xlarge) onC8In4Xlarge();
        else if (this == C8In8Xlarge) onC8In8Xlarge();
        else if (this == C8In12Xlarge) onC8In12Xlarge();
        else if (this == C8In16Xlarge) onC8In16Xlarge();
        else if (this == C8In24Xlarge) onC8In24Xlarge();
        else if (this == C8In32Xlarge) onC8In32Xlarge();
        else if (this == C8In48Xlarge) onC8In48Xlarge();
        else if (this == C8In96Xlarge) onC8In96Xlarge();
        else if (this == C8InMetal48Xl) onC8InMetal48Xl();
        else if (this == C8InMetal96Xl) onC8InMetal96Xl();
        else if (this == C8IbLarge) onC8IbLarge();
        else if (this == C8IbXlarge) onC8IbXlarge();
        else if (this == C8Ib2Xlarge) onC8Ib2Xlarge();
        else if (this == C8Ib4Xlarge) onC8Ib4Xlarge();
        else if (this == C8Ib8Xlarge) onC8Ib8Xlarge();
        else if (this == C8Ib12Xlarge) onC8Ib12Xlarge();
        else if (this == C8Ib16Xlarge) onC8Ib16Xlarge();
        else if (this == C8Ib24Xlarge) onC8Ib24Xlarge();
        else if (this == C8Ib32Xlarge) onC8Ib32Xlarge();
        else if (this == C8Ib48Xlarge) onC8Ib48Xlarge();
        else if (this == C8Ib96Xlarge) onC8Ib96Xlarge();
        else if (this == C8IbMetal48Xl) onC8IbMetal48Xl();
        else if (this == C8IbMetal96Xl) onC8IbMetal96Xl();
        else if (this == R8InLarge) onR8InLarge();
        else if (this == R8InXlarge) onR8InXlarge();
        else if (this == R8In2Xlarge) onR8In2Xlarge();
        else if (this == R8In4Xlarge) onR8In4Xlarge();
        else if (this == R8In8Xlarge) onR8In8Xlarge();
        else if (this == R8In12Xlarge) onR8In12Xlarge();
        else if (this == R8In16Xlarge) onR8In16Xlarge();
        else if (this == R8In24Xlarge) onR8In24Xlarge();
        else if (this == R8In32Xlarge) onR8In32Xlarge();
        else if (this == R8In48Xlarge) onR8In48Xlarge();
        else if (this == R8In96Xlarge) onR8In96Xlarge();
        else if (this == R8IbLarge) onR8IbLarge();
        else if (this == R8IbXlarge) onR8IbXlarge();
        else if (this == R8Ib2Xlarge) onR8Ib2Xlarge();
        else if (this == R8Ib4Xlarge) onR8Ib4Xlarge();
        else if (this == R8Ib8Xlarge) onR8Ib8Xlarge();
        else if (this == R8Ib12Xlarge) onR8Ib12Xlarge();
        else if (this == R8Ib16Xlarge) onR8Ib16Xlarge();
        else if (this == R8Ib24Xlarge) onR8Ib24Xlarge();
        else if (this == R8Ib32Xlarge) onR8Ib32Xlarge();
        else if (this == R8Ib48Xlarge) onR8Ib48Xlarge();
        else if (this == R8Ib96Xlarge) onR8Ib96Xlarge();
        else if (this == M8InLarge) onM8InLarge();
        else if (this == M8InXlarge) onM8InXlarge();
        else if (this == M8In2Xlarge) onM8In2Xlarge();
        else if (this == M8In4Xlarge) onM8In4Xlarge();
        else if (this == M8In8Xlarge) onM8In8Xlarge();
        else if (this == M8In12Xlarge) onM8In12Xlarge();
        else if (this == M8In16Xlarge) onM8In16Xlarge();
        else if (this == M8In24Xlarge) onM8In24Xlarge();
        else if (this == M8In32Xlarge) onM8In32Xlarge();
        else if (this == M8In48Xlarge) onM8In48Xlarge();
        else if (this == M8In96Xlarge) onM8In96Xlarge();
        else if (this == M8IbLarge) onM8IbLarge();
        else if (this == M8IbXlarge) onM8IbXlarge();
        else if (this == M8Ib2Xlarge) onM8Ib2Xlarge();
        else if (this == M8Ib4Xlarge) onM8Ib4Xlarge();
        else if (this == M8Ib8Xlarge) onM8Ib8Xlarge();
        else if (this == M8Ib12Xlarge) onM8Ib12Xlarge();
        else if (this == M8Ib16Xlarge) onM8Ib16Xlarge();
        else if (this == M8Ib24Xlarge) onM8Ib24Xlarge();
        else if (this == M8Ib32Xlarge) onM8Ib32Xlarge();
        else if (this == M8Ib48Xlarge) onM8Ib48Xlarge();
        else if (this == M8Ib96Xlarge) onM8Ib96Xlarge();
        else if (this == M8IneLarge) onM8IneLarge();
        else if (this == M8IneXlarge) onM8IneXlarge();
        else if (this == M8Ine2Xlarge) onM8Ine2Xlarge();
        else if (this == M8Ine4Xlarge) onM8Ine4Xlarge();
        else if (this == M8Ine8Xlarge) onM8Ine8Xlarge();
        else if (this == M8Ine12Xlarge) onM8Ine12Xlarge();
        else if (this == C8IneLarge) onC8IneLarge();
        else if (this == C8IneXlarge) onC8IneXlarge();
        else if (this == C8Ine2Xlarge) onC8Ine2Xlarge();
        else if (this == C8Ine4Xlarge) onC8Ine4Xlarge();
        else if (this == C8Ine8Xlarge) onC8Ine8Xlarge();
        else if (this == C8Ine12Xlarge) onC8Ine12Xlarge();
        else if (this == M8IdnLarge) onM8IdnLarge();
        else if (this == M8IdnXlarge) onM8IdnXlarge();
        else if (this == M8Idn2Xlarge) onM8Idn2Xlarge();
        else if (this == M8Idn4Xlarge) onM8Idn4Xlarge();
        else if (this == M8Idn8Xlarge) onM8Idn8Xlarge();
        else if (this == M8Idn12Xlarge) onM8Idn12Xlarge();
        else if (this == M8Idn16Xlarge) onM8Idn16Xlarge();
        else if (this == M8Idn24Xlarge) onM8Idn24Xlarge();
        else if (this == M8Idn32Xlarge) onM8Idn32Xlarge();
        else if (this == M8Idn48Xlarge) onM8Idn48Xlarge();
        else if (this == M8Idn96Xlarge) onM8Idn96Xlarge();
        else if (this == R8IdnLarge) onR8IdnLarge();
        else if (this == R8IdnXlarge) onR8IdnXlarge();
        else if (this == R8Idn2Xlarge) onR8Idn2Xlarge();
        else if (this == R8Idn4Xlarge) onR8Idn4Xlarge();
        else if (this == R8Idn8Xlarge) onR8Idn8Xlarge();
        else if (this == R8Idn12Xlarge) onR8Idn12Xlarge();
        else if (this == R8Idn16Xlarge) onR8Idn16Xlarge();
        else if (this == R8Idn24Xlarge) onR8Idn24Xlarge();
        else if (this == R8Idn32Xlarge) onR8Idn32Xlarge();
        else if (this == R8Idn48Xlarge) onR8Idn48Xlarge();
        else if (this == R8Idn96Xlarge) onR8Idn96Xlarge();
        else if (this == M8IdbLarge) onM8IdbLarge();
        else if (this == M8IdbXlarge) onM8IdbXlarge();
        else if (this == M8Idb2Xlarge) onM8Idb2Xlarge();
        else if (this == M8Idb4Xlarge) onM8Idb4Xlarge();
        else if (this == M8Idb8Xlarge) onM8Idb8Xlarge();
        else if (this == M8Idb12Xlarge) onM8Idb12Xlarge();
        else if (this == M8Idb16Xlarge) onM8Idb16Xlarge();
        else if (this == M8Idb24Xlarge) onM8Idb24Xlarge();
        else if (this == M8Idb32Xlarge) onM8Idb32Xlarge();
        else if (this == M8Idb48Xlarge) onM8Idb48Xlarge();
        else if (this == M8Idb96Xlarge) onM8Idb96Xlarge();
        else if (this == R8IdbLarge) onR8IdbLarge();
        else if (this == R8IdbXlarge) onR8IdbXlarge();
        else if (this == R8Idb2Xlarge) onR8Idb2Xlarge();
        else if (this == R8Idb4Xlarge) onR8Idb4Xlarge();
        else if (this == R8Idb8Xlarge) onR8Idb8Xlarge();
        else if (this == R8Idb12Xlarge) onR8Idb12Xlarge();
        else if (this == R8Idb16Xlarge) onR8Idb16Xlarge();
        else if (this == R8Idb24Xlarge) onR8Idb24Xlarge();
        else if (this == R8Idb32Xlarge) onR8Idb32Xlarge();
        else if (this == R8Idb48Xlarge) onR8Idb48Xlarge();
        else if (this == R8Idb96Xlarge) onR8Idb96Xlarge();
        else if (this == MacM3UltraMetal) onMacM3UltraMetal();
        else if (this == M9GLarge) onM9GLarge();
        else if (this == M9GXlarge) onM9GXlarge();
        else if (this == M9G2Xlarge) onM9G2Xlarge();
        else if (this == M9G4Xlarge) onM9G4Xlarge();
        else if (this == M9G8Xlarge) onM9G8Xlarge();
        else if (this == M9G12Xlarge) onM9G12Xlarge();
        else if (this == M9G16Xlarge) onM9G16Xlarge();
        else if (this == M9G24Xlarge) onM9G24Xlarge();
        else if (this == M9G48Xlarge) onM9G48Xlarge();
        else if (this == M9GMetal24Xl) onM9GMetal24Xl();
        else if (this == M9GMetal48Xl) onM9GMetal48Xl();
        else if (this == M9GdLarge) onM9GdLarge();
        else if (this == M9GdXlarge) onM9GdXlarge();
        else if (this == M9Gd2Xlarge) onM9Gd2Xlarge();
        else if (this == M9Gd4Xlarge) onM9Gd4Xlarge();
        else if (this == M9Gd8Xlarge) onM9Gd8Xlarge();
        else if (this == M9Gd12Xlarge) onM9Gd12Xlarge();
        else if (this == M9Gd16Xlarge) onM9Gd16Xlarge();
        else if (this == M9Gd24Xlarge) onM9Gd24Xlarge();
        else if (this == M9Gd48Xlarge) onM9Gd48Xlarge();
        else if (this == M9GdMetal24Xl) onM9GdMetal24Xl();
        else if (this == M9GdMetal48Xl) onM9GdMetal48Xl();
        else if (this == R8InMetal48Xl) onR8InMetal48Xl();
        else if (this == R8InMetal96Xl) onR8InMetal96Xl();
        else if (this == R8IbMetal48Xl) onR8IbMetal48Xl();
        else if (this == R8IbMetal96Xl) onR8IbMetal96Xl();
        else if (this == R8IdnMetal48Xl) onR8IdnMetal48Xl();
        else if (this == R8IdnMetal96Xl) onR8IdnMetal96Xl();
        else if (this == R8IdbMetal48Xl) onR8IdbMetal48Xl();
        else if (this == R8IdbMetal96Xl) onR8IdbMetal96Xl();
        else if (this == M8InMetal48Xl) onM8InMetal48Xl();
        else if (this == M8InMetal96Xl) onM8InMetal96Xl();
        else if (this == M8IbMetal48Xl) onM8IbMetal48Xl();
        else if (this == M8IbMetal96Xl) onM8IbMetal96Xl();
        else if (this == M8IdnMetal48Xl) onM8IdnMetal48Xl();
        else if (this == M8IdnMetal96Xl) onM8IdnMetal96Xl();
        else if (this == M8IdbMetal48Xl) onM8IdbMetal48Xl();
        else if (this == M8IdbMetal96Xl) onM8IdbMetal96Xl();
        else if (this == G72Xlarge) onG72Xlarge();
        else if (this == G74Xlarge) onG74Xlarge();
        else if (this == G78Xlarge) onG78Xlarge();
        else if (this == G712Xlarge) onG712Xlarge();
        else if (this == G724Xlarge) onG724Xlarge();
        else if (this == G748Xlarge) onG748Xlarge();
        else if (this == C9GMedium) onC9GMedium();
        else if (this == C9GLarge) onC9GLarge();
        else if (this == C9GXlarge) onC9GXlarge();
        else if (this == C9G2Xlarge) onC9G2Xlarge();
        else if (this == C9G4Xlarge) onC9G4Xlarge();
        else if (this == C9G8Xlarge) onC9G8Xlarge();
        else if (this == C9G12Xlarge) onC9G12Xlarge();
        else if (this == C9G16Xlarge) onC9G16Xlarge();
        else if (this == C9G24Xlarge) onC9G24Xlarge();
        else if (this == C9G48Xlarge) onC9G48Xlarge();
        else if (this == C9GMetal48Xl) onC9GMetal48Xl();
        else if (this == C9GdMedium) onC9GdMedium();
        else if (this == C9GdLarge) onC9GdLarge();
        else if (this == C9GdXlarge) onC9GdXlarge();
        else if (this == C9Gd2Xlarge) onC9Gd2Xlarge();
        else if (this == C9Gd4Xlarge) onC9Gd4Xlarge();
        else if (this == C9Gd8Xlarge) onC9Gd8Xlarge();
        else if (this == C9Gd12Xlarge) onC9Gd12Xlarge();
        else if (this == C9Gd16Xlarge) onC9Gd16Xlarge();
        else if (this == C9Gd24Xlarge) onC9Gd24Xlarge();
        else if (this == C9Gd48Xlarge) onC9Gd48Xlarge();
        else if (this == C9GdMetal48Xl) onC9GdMetal48Xl();
        else if (this == R9GMedium) onR9GMedium();
        else if (this == R9GLarge) onR9GLarge();
        else if (this == R9GXlarge) onR9GXlarge();
        else if (this == R9G2Xlarge) onR9G2Xlarge();
        else if (this == R9G4Xlarge) onR9G4Xlarge();
        else if (this == R9G8Xlarge) onR9G8Xlarge();
        else if (this == R9G12Xlarge) onR9G12Xlarge();
        else if (this == R9G16Xlarge) onR9G16Xlarge();
        else if (this == R9G24Xlarge) onR9G24Xlarge();
        else if (this == R9G48Xlarge) onR9G48Xlarge();
        else if (this == R9GMetal48Xl) onR9GMetal48Xl();
        else if (this == R9GdMedium) onR9GdMedium();
        else if (this == R9GdLarge) onR9GdLarge();
        else if (this == R9GdXlarge) onR9GdXlarge();
        else if (this == R9Gd2Xlarge) onR9Gd2Xlarge();
        else if (this == R9Gd4Xlarge) onR9Gd4Xlarge();
        else if (this == R9Gd8Xlarge) onR9Gd8Xlarge();
        else if (this == R9Gd12Xlarge) onR9Gd12Xlarge();
        else if (this == R9Gd16Xlarge) onR9Gd16Xlarge();
        else if (this == R9Gd24Xlarge) onR9Gd24Xlarge();
        else if (this == R9Gd48Xlarge) onR9Gd48Xlarge();
        else if (this == R9GdMetal48Xl) onR9GdMetal48Xl();
        else if (this == M9GMedium) onM9GMedium();
        else if (this == T8INano) onT8INano();
        else if (this == T8IMicro) onT8IMicro();
        else if (this == T8ISmall) onT8ISmall();
        else if (this == T8IMedium) onT8IMedium();
        else if (this == I8GMetal48Xl) onI8GMetal48Xl();
        else if (this == R8Gb48Xlarge) onR8Gb48Xlarge();
        else if (this == R8GbMetal48Xl) onR8GbMetal48Xl();
        else if (this == M9GdMedium) onM9GdMedium();
        else if (this == Trn2U48Xlarge) onTrn2U48Xlarge();
        else otherwise(Value);
    }
}
