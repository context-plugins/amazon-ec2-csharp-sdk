using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Enum;

namespace AmazonEc2.Models.Enums;

/// <summary>
/// The Amazon Web Services service associated with the IP address.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<Service>))]
public sealed class Service : OpenStringEnum<Service>
{
    private Service(string value) : base(value)
    {
    }

    public static readonly Service NatGateway = new("nat-gateway");

    public static readonly Service DatabaseMigrationService = new("database-migration-service");

    public static readonly Service Redshift = new("redshift");

    public static readonly Service ElasticContainerService = new("elastic-container-service");

    public static readonly Service RelationalDatabaseService = new("relational-database-service");

    public static readonly Service SiteToSiteVpn = new("site-to-site-vpn");

    public static readonly Service LoadBalancer = new("load-balancer");

    public static readonly Service GlobalAccelerator = new("global-accelerator");

    public static readonly Service Cloudfront = new("cloudfront");

    public static readonly Service Other = new("other");

    public TResult Match<TResult>(Func<TResult> onNatGateway,
        Func<TResult> onDatabaseMigrationService,
        Func<TResult> onRedshift,
        Func<TResult> onElasticContainerService,
        Func<TResult> onRelationalDatabaseService,
        Func<TResult> onSiteToSiteVpn,
        Func<TResult> onLoadBalancer,
        Func<TResult> onGlobalAccelerator,
        Func<TResult> onCloudfront,
        Func<TResult> onOther,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == NatGateway => onNatGateway(),
            _ when this == DatabaseMigrationService => onDatabaseMigrationService(),
            _ when this == Redshift => onRedshift(),
            _ when this == ElasticContainerService => onElasticContainerService(),
            _ when this == RelationalDatabaseService => onRelationalDatabaseService(),
            _ when this == SiteToSiteVpn => onSiteToSiteVpn(),
            _ when this == LoadBalancer => onLoadBalancer(),
            _ when this == GlobalAccelerator => onGlobalAccelerator(),
            _ when this == Cloudfront => onCloudfront(),
            _ when this == Other => onOther(),
            _ => otherwise(Value)
        };

    public void Match(Action onNatGateway,
        Action onDatabaseMigrationService,
        Action onRedshift,
        Action onElasticContainerService,
        Action onRelationalDatabaseService,
        Action onSiteToSiteVpn,
        Action onLoadBalancer,
        Action onGlobalAccelerator,
        Action onCloudfront,
        Action onOther,
        Action<string> otherwise)
    {
        if (this == NatGateway) onNatGateway();
        else if (this == DatabaseMigrationService) onDatabaseMigrationService();
        else if (this == Redshift) onRedshift();
        else if (this == ElasticContainerService) onElasticContainerService();
        else if (this == RelationalDatabaseService) onRelationalDatabaseService();
        else if (this == SiteToSiteVpn) onSiteToSiteVpn();
        else if (this == LoadBalancer) onLoadBalancer();
        else if (this == GlobalAccelerator) onGlobalAccelerator();
        else if (this == Cloudfront) onCloudfront();
        else if (this == Other) onOther();
        else otherwise(Value);
    }
}
