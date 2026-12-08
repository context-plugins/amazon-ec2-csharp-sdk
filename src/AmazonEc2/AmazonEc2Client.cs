using System.Net.Http;
using AmazonEc2.Api;
using AmazonEc2.Core;
using AmazonEc2.Core.Configuration;
using AmazonEc2.Core.Logging;
using AmazonEc2.Core.Models;

namespace AmazonEc2;

/// <summary>
/// Generated from AWS's published Smithy model for Amazon Elastic Compute Cloud. 4 operation(s).
/// </summary>
public sealed class AmazonEc2Client
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    public AmazonEc2Client(HttpClient httpClient, AmazonEc2ClientOptions options)
    {
        _server = new Server(options.Environment, options.Server);
        var queryParameterFactory = new QueryParameterFactory([]);
        var templateParamsFactory = new TemplateParamsFactory([]);
        var urlFactory = new UriFactory(queryParameterFactory, templateParamsFactory);
        var headersFactory = new HeadersFactory([
            new HeaderParam("User-Agent", "AmazonEc2Client/2016-11-15 CSharp"),
            new HeaderParam("X-APIMatic-Lang", "CSharp"),
            new HeaderParam("X-APIMatic-Package-Version", "2016-11-15"),
            new HeaderParam("X-APIMatic-Gen-Version", "4.0.0"),
            new HeaderParam("X-APIMatic-OS", RuntimeEnvironment.Os),
            new HeaderParam("X-APIMatic-Runtime", RuntimeEnvironment.Runtime),
        ]);
        var retryPolicy = new RetryPolicy(options.Retry, options.TimeProvider);
        var sendTimeout = SendTimeout.Create(options.Timeout, options.TimeProvider);
        var httpLogger = new HttpLogger(
            options.Logging.WithEnvironmentDefaults("AMAZON_EC2_LOG"),
            "AmazonEc2Client",
            options.TimeProvider);
        var responseContexts = new ResponseContextFactory(options.TimeProvider, options.StreamReadTimeout);
        _rawClient =
            new RawClient(
                httpClient,
                urlFactory,
                headersFactory,
                retryPolicy,
                sendTimeout,
                httpLogger,
                options.Hooks,
                responseContexts);
        _auth = new AuthSchemes(options);
    }

    public AddressTransferApi AddressTransferApi => field ??= new AddressTransferApi(_rawClient, _server, _auth);

    public AllowedImagesSetting AllowedImagesSetting => field ??= new AllowedImagesSetting(_rawClient, _server, _auth);

    public Amis Amis => field ??= new Amis(_rawClient, _server, _auth);

    public ApplicationStatusCheck ApplicationStatusCheck =>
        field ??= new ApplicationStatusCheck(_rawClient, _server, _auth);

    public AwsNetworkPerformanceMetricSubscription AwsNetworkPerformanceMetricSubscription =>
        field ??= new AwsNetworkPerformanceMetricSubscription(_rawClient, _server, _auth);

    public CapacityManagerDataExport CapacityManagerDataExport =>
        field ??= new CapacityManagerDataExport(_rawClient, _server, _auth);

    public CapacityReservationApi CapacityReservationApi =>
        field ??= new CapacityReservationApi(_rawClient, _server, _auth);

    public CapacityReservationFleetApi CapacityReservationFleetApi =>
        field ??= new CapacityReservationFleetApi(_rawClient, _server, _auth);

    public CarrierGatewayApi CarrierGatewayApi => field ??= new CarrierGatewayApi(_rawClient, _server, _auth);

    public ClientVpnEndpointApi ClientVpnEndpointApi => field ??= new ClientVpnEndpointApi(_rawClient, _server, _auth);

    public ClientVpnEndpointAuthorizationPolicy ClientVpnEndpointAuthorizationPolicy =>
        field ??= new ClientVpnEndpointAuthorizationPolicy(_rawClient, _server, _auth);

    public ClientVpnRouteApi ClientVpnRouteApi => field ??= new ClientVpnRouteApi(_rawClient, _server, _auth);

    public ClientVpnTargetNetwork ClientVpnTargetNetwork =>
        field ??= new ClientVpnTargetNetwork(_rawClient, _server, _auth);

    public CoipPoolApi CoipPoolApi => field ??= new CoipPoolApi(_rawClient, _server, _auth);

    public CustomerGatewayApi CustomerGatewayApi => field ??= new CustomerGatewayApi(_rawClient, _server, _auth);

    public DeclarativePoliciesReportApi DeclarativePoliciesReportApi =>
        field ??= new DeclarativePoliciesReportApi(_rawClient, _server, _auth);

    public DhcpOption DhcpOption => field ??= new DhcpOption(_rawClient, _server, _auth);

    public EbsDefaultKmsKeyId EbsDefaultKmsKeyId => field ??= new EbsDefaultKmsKeyId(_rawClient, _server, _auth);

    public EbsEncryption EbsEncryption => field ??= new EbsEncryption(_rawClient, _server, _auth);

    public EgressOnlyInternetGatewayApi EgressOnlyInternetGatewayApi =>
        field ??= new EgressOnlyInternetGatewayApi(_rawClient, _server, _auth);

    public ElasticIps ElasticIps => field ??= new ElasticIps(_rawClient, _server, _auth);

    public FastSnapshotRestore FastSnapshotRestore => field ??= new FastSnapshotRestore(_rawClient, _server, _auth);

    public Fleet Fleet => field ??= new Fleet(_rawClient, _server, _auth);

    public FlowLogApi FlowLogApi => field ??= new FlowLogApi(_rawClient, _server, _auth);

    public FpgaImageApi FpgaImageApi => field ??= new FpgaImageApi(_rawClient, _server, _auth);

    public FpgaImageAttributeApi FpgaImageAttributeApi =>
        field ??= new FpgaImageAttributeApi(_rawClient, _server, _auth);

    public ImageApi ImageApi => field ??= new ImageApi(_rawClient, _server, _auth);

    public ImageAttributeApi ImageAttributeApi => field ??= new ImageAttributeApi(_rawClient, _server, _auth);

    public ImageUsageReportApi ImageUsageReportApi => field ??= new ImageUsageReportApi(_rawClient, _server, _auth);

    public InstanceAttributeApi InstanceAttributeApi => field ??= new InstanceAttributeApi(_rawClient, _server, _auth);

    public InstanceConnectEndpoint InstanceConnectEndpoint =>
        field ??= new InstanceConnectEndpoint(_rawClient, _server, _auth);

    public InstanceEventNotificationAttribute InstanceEventNotificationAttribute =>
        field ??= new InstanceEventNotificationAttribute(_rawClient, _server, _auth);

    public InstanceEventWindowApi InstanceEventWindowApi =>
        field ??= new InstanceEventWindowApi(_rawClient, _server, _auth);

    public Instances Instances => field ??= new Instances(_rawClient, _server, _auth);

    public InternetGatewayApi InternetGatewayApi => field ??= new InternetGatewayApi(_rawClient, _server, _auth);

    public IpamApi IpamApi => field ??= new IpamApi(_rawClient, _server, _auth);

    public IpamByoasn IpamByoasn => field ??= new IpamByoasn(_rawClient, _server, _auth);

    public IpamExternalResourceVerificationTokenApi IpamExternalResourceVerificationTokenApi =>
        field ??= new IpamExternalResourceVerificationTokenApi(_rawClient, _server, _auth);

    public IpamInternetRegistryAssociationApi IpamInternetRegistryAssociationApi =>
        field ??= new IpamInternetRegistryAssociationApi(_rawClient, _server, _auth);

    public IpamPolicyApi IpamPolicyApi => field ??= new IpamPolicyApi(_rawClient, _server, _auth);

    public IpamPoolApi IpamPoolApi => field ??= new IpamPoolApi(_rawClient, _server, _auth);

    public IpamPoolAllocationApi IpamPoolAllocationApi =>
        field ??= new IpamPoolAllocationApi(_rawClient, _server, _auth);

    public IpamPrefixListResolverApi IpamPrefixListResolverApi =>
        field ??= new IpamPrefixListResolverApi(_rawClient, _server, _auth);

    public IpamPrefixListResolverTargetApi IpamPrefixListResolverTargetApi =>
        field ??= new IpamPrefixListResolverTargetApi(_rawClient, _server, _auth);

    public IpamResourceDiscoveryApi IpamResourceDiscoveryApi =>
        field ??= new IpamResourceDiscoveryApi(_rawClient, _server, _auth);

    public IpamRoutingPolicyRegistrationApi IpamRoutingPolicyRegistrationApi =>
        field ??= new IpamRoutingPolicyRegistrationApi(_rawClient, _server, _auth);

    public IpamScopeApi IpamScopeApi => field ??= new IpamScopeApi(_rawClient, _server, _auth);

    public Keypairs Keypairs => field ??= new Keypairs(_rawClient, _server, _auth);

    public LaunchTemplateVersionApi LaunchTemplateVersionApi =>
        field ??= new LaunchTemplateVersionApi(_rawClient, _server, _auth);

    public LaunchTemplates LaunchTemplates => field ??= new LaunchTemplates(_rawClient, _server, _auth);

    public LocalGatewayRouteApi LocalGatewayRouteApi => field ??= new LocalGatewayRouteApi(_rawClient, _server, _auth);

    public LocalGatewayRouteTableApi LocalGatewayRouteTableApi =>
        field ??= new LocalGatewayRouteTableApi(_rawClient, _server, _auth);

    public LocalGatewayRouteTableVirtualInterfaceGroupAssociationApi LocalGatewayRouteTableVirtualInterfaceGroupAssociationApi =>
        field ??= new LocalGatewayRouteTableVirtualInterfaceGroupAssociationApi(_rawClient, _server, _auth);

    public LocalGatewayRouteTableVpcAssociationApi LocalGatewayRouteTableVpcAssociationApi =>
        field ??= new LocalGatewayRouteTableVpcAssociationApi(_rawClient, _server, _auth);

    public LocalGatewayVirtualInterfaceApi LocalGatewayVirtualInterfaceApi =>
        field ??= new LocalGatewayVirtualInterfaceApi(_rawClient, _server, _auth);

    public LocalGatewayVirtualInterfaceGroupApi LocalGatewayVirtualInterfaceGroupApi =>
        field ??= new LocalGatewayVirtualInterfaceGroupApi(_rawClient, _server, _auth);

    public ManagedPrefixListApi ManagedPrefixListApi => field ??= new ManagedPrefixListApi(_rawClient, _server, _auth);

    public NatGatewayApi NatGatewayApi => field ??= new NatGatewayApi(_rawClient, _server, _auth);

    public NetworkAclApi NetworkAclApi => field ??= new NetworkAclApi(_rawClient, _server, _auth);

    public NetworkInsightsAccessScopeApi NetworkInsightsAccessScopeApi =>
        field ??= new NetworkInsightsAccessScopeApi(_rawClient, _server, _auth);

    public NetworkInsightsPathApi NetworkInsightsPathApi =>
        field ??= new NetworkInsightsPathApi(_rawClient, _server, _auth);

    public NetworkInterfaceApi NetworkInterfaceApi => field ??= new NetworkInterfaceApi(_rawClient, _server, _auth);

    public NetworkInterfaceAttribute NetworkInterfaceAttribute =>
        field ??= new NetworkInterfaceAttribute(_rawClient, _server, _auth);

    public NetworkInterfacePermissionApi NetworkInterfacePermissionApi =>
        field ??= new NetworkInterfacePermissionApi(_rawClient, _server, _auth);

    public Operations Operations => field ??= new Operations(_rawClient, _server, _auth);

    public PlacementGroupApi PlacementGroupApi => field ??= new PlacementGroupApi(_rawClient, _server, _auth);

    public PublicIpv4PoolApi PublicIpv4PoolApi => field ??= new PublicIpv4PoolApi(_rawClient, _server, _auth);

    public Regions Regions => field ??= new Regions(_rawClient, _server, _auth);

    public ReservedInstancesListingApi ReservedInstancesListingApi =>
        field ??= new ReservedInstancesListingApi(_rawClient, _server, _auth);

    public RouteServerApi RouteServerApi => field ??= new RouteServerApi(_rawClient, _server, _auth);

    public RouteServerEndpointApi RouteServerEndpointApi =>
        field ??= new RouteServerEndpointApi(_rawClient, _server, _auth);

    public RouteServerPeerApi RouteServerPeerApi => field ??= new RouteServerPeerApi(_rawClient, _server, _auth);

    public RouteServerPropagationApi RouteServerPropagationApi =>
        field ??= new RouteServerPropagationApi(_rawClient, _server, _auth);

    public RouteTableApi RouteTableApi => field ??= new RouteTableApi(_rawClient, _server, _auth);

    public SecondaryNetworkApi SecondaryNetworkApi => field ??= new SecondaryNetworkApi(_rawClient, _server, _auth);

    public SecondarySubnetApi SecondarySubnetApi => field ??= new SecondarySubnetApi(_rawClient, _server, _auth);

    public SecurityGroups SecurityGroups => field ??= new SecurityGroups(_rawClient, _server, _auth);

    public SnapshotApi SnapshotApi => field ??= new SnapshotApi(_rawClient, _server, _auth);

    public SnapshotAttribute SnapshotAttribute => field ??= new SnapshotAttribute(_rawClient, _server, _auth);

    public SpotDatafeedSubscriptionApi SpotDatafeedSubscriptionApi =>
        field ??= new SpotDatafeedSubscriptionApi(_rawClient, _server, _auth);

    public SpotFleetRequest SpotFleetRequest => field ??= new SpotFleetRequest(_rawClient, _server, _auth);

    public SpotInstances SpotInstances => field ??= new SpotInstances(_rawClient, _server, _auth);

    public SubnetApi SubnetApi => field ??= new SubnetApi(_rawClient, _server, _auth);

    public SubnetCidrReservationApi SubnetCidrReservationApi =>
        field ??= new SubnetCidrReservationApi(_rawClient, _server, _auth);

    public TagApi TagApi => field ??= new TagApi(_rawClient, _server, _auth);

    public TrafficMirrorFilterApi TrafficMirrorFilterApi =>
        field ??= new TrafficMirrorFilterApi(_rawClient, _server, _auth);

    public TrafficMirrorFilterRuleApi TrafficMirrorFilterRuleApi =>
        field ??= new TrafficMirrorFilterRuleApi(_rawClient, _server, _auth);

    public TrafficMirrorSessionApi TrafficMirrorSessionApi =>
        field ??= new TrafficMirrorSessionApi(_rawClient, _server, _auth);

    public TrafficMirrorTargetApi TrafficMirrorTargetApi =>
        field ??= new TrafficMirrorTargetApi(_rawClient, _server, _auth);

    public TransitGatewayApi TransitGatewayApi => field ??= new TransitGatewayApi(_rawClient, _server, _auth);

    public TransitGatewayClientVpnAttachmentApi TransitGatewayClientVpnAttachmentApi =>
        field ??= new TransitGatewayClientVpnAttachmentApi(_rawClient, _server, _auth);

    public TransitGatewayConnectApi TransitGatewayConnectApi =>
        field ??= new TransitGatewayConnectApi(_rawClient, _server, _auth);

    public TransitGatewayConnectPeerApi TransitGatewayConnectPeerApi =>
        field ??= new TransitGatewayConnectPeerApi(_rawClient, _server, _auth);

    public TransitGatewayMeteringPolicyApi TransitGatewayMeteringPolicyApi =>
        field ??= new TransitGatewayMeteringPolicyApi(_rawClient, _server, _auth);

    public TransitGatewayMeteringPolicyEntryApi TransitGatewayMeteringPolicyEntryApi =>
        field ??= new TransitGatewayMeteringPolicyEntryApi(_rawClient, _server, _auth);

    public TransitGatewayMulticastDomainApi TransitGatewayMulticastDomainApi =>
        field ??= new TransitGatewayMulticastDomainApi(_rawClient, _server, _auth);

    public TransitGatewayMulticastDomainAssociationApi TransitGatewayMulticastDomainAssociationApi =>
        field ??= new TransitGatewayMulticastDomainAssociationApi(_rawClient, _server, _auth);

    public TransitGatewayPeeringAttachmentApi TransitGatewayPeeringAttachmentApi =>
        field ??= new TransitGatewayPeeringAttachmentApi(_rawClient, _server, _auth);

    public TransitGatewayPolicyTableApi TransitGatewayPolicyTableApi =>
        field ??= new TransitGatewayPolicyTableApi(_rawClient, _server, _auth);

    public TransitGatewayPolicyTableEntryApi TransitGatewayPolicyTableEntryApi =>
        field ??= new TransitGatewayPolicyTableEntryApi(_rawClient, _server, _auth);

    public TransitGatewayPrefixListReferenceApi TransitGatewayPrefixListReferenceApi =>
        field ??= new TransitGatewayPrefixListReferenceApi(_rawClient, _server, _auth);

    public TransitGatewayRouteApi TransitGatewayRouteApi =>
        field ??= new TransitGatewayRouteApi(_rawClient, _server, _auth);

    public TransitGatewayRouteTableApi TransitGatewayRouteTableApi =>
        field ??= new TransitGatewayRouteTableApi(_rawClient, _server, _auth);

    public TransitGatewayRouteTableAnnouncementApi TransitGatewayRouteTableAnnouncementApi =>
        field ??= new TransitGatewayRouteTableAnnouncementApi(_rawClient, _server, _auth);

    public TransitGatewayRouteTablePropagationApi TransitGatewayRouteTablePropagationApi =>
        field ??= new TransitGatewayRouteTablePropagationApi(_rawClient, _server, _auth);

    public TransitGatewayVpcAttachmentApi TransitGatewayVpcAttachmentApi =>
        field ??= new TransitGatewayVpcAttachmentApi(_rawClient, _server, _auth);

    public VerifiedAccessEndpointApi VerifiedAccessEndpointApi =>
        field ??= new VerifiedAccessEndpointApi(_rawClient, _server, _auth);

    public VerifiedAccessGroupApi VerifiedAccessGroupApi =>
        field ??= new VerifiedAccessGroupApi(_rawClient, _server, _auth);

    public VerifiedAccessInstanceApi VerifiedAccessInstanceApi =>
        field ??= new VerifiedAccessInstanceApi(_rawClient, _server, _auth);

    public VerifiedAccessTrustProviderApi VerifiedAccessTrustProviderApi =>
        field ??= new VerifiedAccessTrustProviderApi(_rawClient, _server, _auth);

    public VolumeApi VolumeApi => field ??= new VolumeApi(_rawClient, _server, _auth);

    public VpcApi VpcApi => field ??= new VpcApi(_rawClient, _server, _auth);

    public VpcBlockPublicAccessExclusionApi VpcBlockPublicAccessExclusionApi =>
        field ??= new VpcBlockPublicAccessExclusionApi(_rawClient, _server, _auth);

    public VpcClassicLinkApi VpcClassicLinkApi => field ??= new VpcClassicLinkApi(_rawClient, _server, _auth);

    public VpcClassicLinkDnsSupport VpcClassicLinkDnsSupport =>
        field ??= new VpcClassicLinkDnsSupport(_rawClient, _server, _auth);

    public VpcEncryptionControlApi VpcEncryptionControlApi =>
        field ??= new VpcEncryptionControlApi(_rawClient, _server, _auth);

    public VpcEndpointApi VpcEndpointApi => field ??= new VpcEndpointApi(_rawClient, _server, _auth);

    public VpcEndpointConnectionApi VpcEndpointConnectionApi =>
        field ??= new VpcEndpointConnectionApi(_rawClient, _server, _auth);

    public VpcEndpointConnectionNotification VpcEndpointConnectionNotification =>
        field ??= new VpcEndpointConnectionNotification(_rawClient, _server, _auth);

    public VpcEndpointServiceConfiguration VpcEndpointServiceConfiguration =>
        field ??= new VpcEndpointServiceConfiguration(_rawClient, _server, _auth);

    public VpcPeeringConnectionApi VpcPeeringConnectionApi =>
        field ??= new VpcPeeringConnectionApi(_rawClient, _server, _auth);

    public VpnConcentratorApi VpnConcentratorApi => field ??= new VpnConcentratorApi(_rawClient, _server, _auth);

    public VpnConnectionApi VpnConnectionApi => field ??= new VpnConnectionApi(_rawClient, _server, _auth);

    public VpnGatewayApi VpnGatewayApi => field ??= new VpnGatewayApi(_rawClient, _server, _auth);
}
