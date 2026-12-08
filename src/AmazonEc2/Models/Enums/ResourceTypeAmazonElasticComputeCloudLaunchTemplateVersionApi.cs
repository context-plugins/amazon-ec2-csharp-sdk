using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Enum;

namespace AmazonEc2.Models.Enums;

/// <summary>
/// The type of resource to tag. Valid Values lists all resource types for Amazon EC2 that can be tagged. When you create a launch template, you can specify tags for the following resource types only: instance | volume | network-interface | spot-instances-request. If the instance does not include the resource type that you specify, the instance launch fails. For example, not all instance types include a volume. To tag a resource after it has been created, see CreateTags.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ResourceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi>))]
public sealed class ResourceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi : OpenStringEnum<ResourceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi>
{
    private ResourceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi(string value) : base(value)
    {
    }

    public static readonly ResourceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi CapacityReservation = new(
        "capacity-reservation");

    public static readonly ResourceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi ClientVpnEndpoint = new(
        "client-vpn-endpoint");

    public static readonly ResourceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi CustomerGateway = new(
        "customer-gateway");

    public static readonly ResourceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi CarrierGateway = new(
        "carrier-gateway");

    public static readonly ResourceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi CoipPool = new("coip-pool");

    public static readonly ResourceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi DeclarativePoliciesReport = new(
        "declarative-policies-report");

    public static readonly ResourceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi DedicatedHost = new(
        "dedicated-host");

    public static readonly ResourceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi DhcpOptions = new(
        "dhcp-options");

    public static readonly ResourceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi EgressOnlyInternetGateway = new(
        "egress-only-internet-gateway");

    public static readonly ResourceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi ElasticIp = new("elastic-ip");

    public static readonly ResourceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi ElasticGpu = new(
        "elastic-gpu");

    public static readonly ResourceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi ExportImageTask = new(
        "export-image-task");

    public static readonly ResourceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi ExportInstanceTask = new(
        "export-instance-task");

    public static readonly ResourceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi Fleet = new("fleet");

    public static readonly ResourceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi FpgaImage = new("fpga-image");

    public static readonly ResourceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi HostReservation = new(
        "host-reservation");

    public static readonly ResourceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi Image = new("image");

    public static readonly ResourceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi ImageUsageReport = new(
        "image-usage-report");

    public static readonly ResourceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi ImportImageTask = new(
        "import-image-task");

    public static readonly ResourceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi ImportSnapshotTask = new(
        "import-snapshot-task");

    public static readonly ResourceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi Instance = new("instance");

    public static readonly ResourceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi InstanceEventWindow = new(
        "instance-event-window");

    public static readonly ResourceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi InternetGateway = new(
        "internet-gateway");

    public static readonly ResourceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi Ipam = new("ipam");

    public static readonly ResourceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi IpamPool = new("ipam-pool");

    public static readonly ResourceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi IpamScope = new("ipam-scope");

    public static readonly ResourceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi Ipv4PoolEc2 = new(
        "ipv4pool-ec2");

    public static readonly ResourceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi Ipv6PoolEc2 = new(
        "ipv6pool-ec2");

    public static readonly ResourceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi KeyPair = new("key-pair");

    public static readonly ResourceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi LaunchTemplate = new(
        "launch-template");

    public static readonly ResourceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi LocalGateway = new(
        "local-gateway");

    public static readonly ResourceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi LocalGatewayRouteTable = new(
        "local-gateway-route-table");

    public static readonly ResourceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi LocalGatewayVirtualInterface = new(
        "local-gateway-virtual-interface");

    public static readonly ResourceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi LocalGatewayVirtualInterfaceGroup = new(
        "local-gateway-virtual-interface-group");

    public static readonly ResourceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi LocalGatewayRouteTableVpcAssociation = new(
        "local-gateway-route-table-vpc-association");

    public static readonly ResourceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi LocalGatewayRouteTableVirtualInterfaceGroupAssociation = new(
        "local-gateway-route-table-virtual-interface-group-association");

    public static readonly ResourceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi Natgateway = new("natgateway");

    public static readonly ResourceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi NetworkAcl = new(
        "network-acl");

    public static readonly ResourceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi NetworkInterface = new(
        "network-interface");

    public static readonly ResourceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi NetworkInsightsAnalysis = new(
        "network-insights-analysis");

    public static readonly ResourceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi NetworkInsightsPath = new(
        "network-insights-path");

    public static readonly ResourceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi NetworkInsightsAccessScope = new(
        "network-insights-access-scope");

    public static readonly ResourceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi NetworkInsightsAccessScopeAnalysis = new(
        "network-insights-access-scope-analysis");

    public static readonly ResourceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi OutpostLag = new(
        "outpost-lag");

    public static readonly ResourceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi PlacementGroup = new(
        "placement-group");

    public static readonly ResourceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi PrefixList = new(
        "prefix-list");

    public static readonly ResourceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi ReplaceRootVolumeTask = new(
        "replace-root-volume-task");

    public static readonly ResourceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi ReservedInstances = new(
        "reserved-instances");

    public static readonly ResourceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi RouteTable = new(
        "route-table");

    public static readonly ResourceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi SecurityGroup = new(
        "security-group");

    public static readonly ResourceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi SecurityGroupRule = new(
        "security-group-rule");

    public static readonly ResourceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi ServiceLinkVirtualInterface = new(
        "service-link-virtual-interface");

    public static readonly ResourceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi Snapshot = new("snapshot");

    public static readonly ResourceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi SpotFleetRequest = new(
        "spot-fleet-request");

    public static readonly ResourceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi SpotInstancesRequest = new(
        "spot-instances-request");

    public static readonly ResourceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi Subnet = new("subnet");

    public static readonly ResourceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi SubnetCidrReservation = new(
        "subnet-cidr-reservation");

    public static readonly ResourceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi TrafficMirrorFilter = new(
        "traffic-mirror-filter");

    public static readonly ResourceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi TrafficMirrorSession = new(
        "traffic-mirror-session");

    public static readonly ResourceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi TrafficMirrorTarget = new(
        "traffic-mirror-target");

    public static readonly ResourceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi TransitGateway = new(
        "transit-gateway");

    public static readonly ResourceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi TransitGatewayAttachment = new(
        "transit-gateway-attachment");

    public static readonly ResourceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi TransitGatewayConnectPeer = new(
        "transit-gateway-connect-peer");

    public static readonly ResourceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi TransitGatewayMulticastDomain = new(
        "transit-gateway-multicast-domain");

    public static readonly ResourceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi TransitGatewayPolicyTable = new(
        "transit-gateway-policy-table");

    public static readonly ResourceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi TransitGatewayMeteringPolicy = new(
        "transit-gateway-metering-policy");

    public static readonly ResourceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi TransitGatewayRouteTable = new(
        "transit-gateway-route-table");

    public static readonly ResourceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi TransitGatewayRouteTableAnnouncement = new(
        "transit-gateway-route-table-announcement");

    public static readonly ResourceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi Volume = new("volume");

    public static readonly ResourceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi Vpc = new("vpc");

    public static readonly ResourceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi VpcEndpoint = new(
        "vpc-endpoint");

    public static readonly ResourceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi VpcEndpointConnection = new(
        "vpc-endpoint-connection");

    public static readonly ResourceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi VpcEndpointService = new(
        "vpc-endpoint-service");

    public static readonly ResourceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi VpcEndpointServicePermission = new(
        "vpc-endpoint-service-permission");

    public static readonly ResourceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi VpcPeeringConnection = new(
        "vpc-peering-connection");

    public static readonly ResourceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi VpnConnection = new(
        "vpn-connection");

    public static readonly ResourceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi VpnGateway = new(
        "vpn-gateway");

    public static readonly ResourceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi VpcFlowLog = new(
        "vpc-flow-log");

    public static readonly ResourceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi CapacityReservationFleet = new(
        "capacity-reservation-fleet");

    public static readonly ResourceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi TrafficMirrorFilterRule = new(
        "traffic-mirror-filter-rule");

    public static readonly ResourceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi VpcEndpointConnectionDeviceType = new(
        "vpc-endpoint-connection-device-type");

    public static readonly ResourceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi VerifiedAccessInstance = new(
        "verified-access-instance");

    public static readonly ResourceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi VerifiedAccessGroup = new(
        "verified-access-group");

    public static readonly ResourceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi VerifiedAccessEndpoint = new(
        "verified-access-endpoint");

    public static readonly ResourceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi VerifiedAccessPolicy = new(
        "verified-access-policy");

    public static readonly ResourceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi VerifiedAccessTrustProvider = new(
        "verified-access-trust-provider");

    public static readonly ResourceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi VpnConnectionDeviceType = new(
        "vpn-connection-device-type");

    public static readonly ResourceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi VpcBlockPublicAccessExclusion = new(
        "vpc-block-public-access-exclusion");

    public static readonly ResourceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi VpcEncryptionControl = new(
        "vpc-encryption-control");

    public static readonly ResourceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi RouteServer = new(
        "route-server");

    public static readonly ResourceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi RouteServerEndpoint = new(
        "route-server-endpoint");

    public static readonly ResourceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi RouteServerPeer = new(
        "route-server-peer");

    public static readonly ResourceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi IpamResourceDiscovery = new(
        "ipam-resource-discovery");

    public static readonly ResourceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi IpamResourceDiscoveryAssociation = new(
        "ipam-resource-discovery-association");

    public static readonly ResourceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi InstanceConnectEndpoint = new(
        "instance-connect-endpoint");

    public static readonly ResourceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi VerifiedAccessEndpointTarget = new(
        "verified-access-endpoint-target");

    public static readonly ResourceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi IpamExternalResourceVerificationToken = new(
        "ipam-external-resource-verification-token");

    public static readonly ResourceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi CapacityBlock = new(
        "capacity-block");

    public static readonly ResourceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi MacModificationTask = new(
        "mac-modification-task");

    public static readonly ResourceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi IpamPrefixListResolver = new(
        "ipam-prefix-list-resolver");

    public static readonly ResourceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi IpamPolicy = new(
        "ipam-policy");

    public static readonly ResourceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi IpamPrefixListResolverTarget = new(
        "ipam-prefix-list-resolver-target");

    public static readonly ResourceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi IpamInternetRegistryAssociation = new(
        "ipam-internet-registry-association");

    public static readonly ResourceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi SecondaryInterface = new(
        "secondary-interface");

    public static readonly ResourceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi SecondaryNetwork = new(
        "secondary-network");

    public static readonly ResourceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi SecondarySubnet = new(
        "secondary-subnet");

    public static readonly ResourceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi CapacityManagerDataExport = new(
        "capacity-manager-data-export");

    public static readonly ResourceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi VpnConcentrator = new(
        "vpn-concentrator");

    public static readonly ResourceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi IpamPoolAllocation = new(
        "ipam-pool-allocation");

    public static readonly ResourceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi CapacityReservationCancellationQuote = new(
        "capacity-reservation-cancellation-quote");

    public static readonly ResourceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi ApplicationStatusCheck = new(
        "application-status-check");

    public static readonly ResourceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi CapacityReservationModificationQuote = new(
        "capacity-reservation-modification-quote");

    public TResult Match<TResult>(Func<TResult> onCapacityReservation,
        Func<TResult> onClientVpnEndpoint,
        Func<TResult> onCustomerGateway,
        Func<TResult> onCarrierGateway,
        Func<TResult> onCoipPool,
        Func<TResult> onDeclarativePoliciesReport,
        Func<TResult> onDedicatedHost,
        Func<TResult> onDhcpOptions,
        Func<TResult> onEgressOnlyInternetGateway,
        Func<TResult> onElasticIp,
        Func<TResult> onElasticGpu,
        Func<TResult> onExportImageTask,
        Func<TResult> onExportInstanceTask,
        Func<TResult> onFleet,
        Func<TResult> onFpgaImage,
        Func<TResult> onHostReservation,
        Func<TResult> onImage,
        Func<TResult> onImageUsageReport,
        Func<TResult> onImportImageTask,
        Func<TResult> onImportSnapshotTask,
        Func<TResult> onInstance,
        Func<TResult> onInstanceEventWindow,
        Func<TResult> onInternetGateway,
        Func<TResult> onIpam,
        Func<TResult> onIpamPool,
        Func<TResult> onIpamScope,
        Func<TResult> onIpv4PoolEc2,
        Func<TResult> onIpv6PoolEc2,
        Func<TResult> onKeyPair,
        Func<TResult> onLaunchTemplate,
        Func<TResult> onLocalGateway,
        Func<TResult> onLocalGatewayRouteTable,
        Func<TResult> onLocalGatewayVirtualInterface,
        Func<TResult> onLocalGatewayVirtualInterfaceGroup,
        Func<TResult> onLocalGatewayRouteTableVpcAssociation,
        Func<TResult> onLocalGatewayRouteTableVirtualInterfaceGroupAssociation,
        Func<TResult> onNatgateway,
        Func<TResult> onNetworkAcl,
        Func<TResult> onNetworkInterface,
        Func<TResult> onNetworkInsightsAnalysis,
        Func<TResult> onNetworkInsightsPath,
        Func<TResult> onNetworkInsightsAccessScope,
        Func<TResult> onNetworkInsightsAccessScopeAnalysis,
        Func<TResult> onOutpostLag,
        Func<TResult> onPlacementGroup,
        Func<TResult> onPrefixList,
        Func<TResult> onReplaceRootVolumeTask,
        Func<TResult> onReservedInstances,
        Func<TResult> onRouteTable,
        Func<TResult> onSecurityGroup,
        Func<TResult> onSecurityGroupRule,
        Func<TResult> onServiceLinkVirtualInterface,
        Func<TResult> onSnapshot,
        Func<TResult> onSpotFleetRequest,
        Func<TResult> onSpotInstancesRequest,
        Func<TResult> onSubnet,
        Func<TResult> onSubnetCidrReservation,
        Func<TResult> onTrafficMirrorFilter,
        Func<TResult> onTrafficMirrorSession,
        Func<TResult> onTrafficMirrorTarget,
        Func<TResult> onTransitGateway,
        Func<TResult> onTransitGatewayAttachment,
        Func<TResult> onTransitGatewayConnectPeer,
        Func<TResult> onTransitGatewayMulticastDomain,
        Func<TResult> onTransitGatewayPolicyTable,
        Func<TResult> onTransitGatewayMeteringPolicy,
        Func<TResult> onTransitGatewayRouteTable,
        Func<TResult> onTransitGatewayRouteTableAnnouncement,
        Func<TResult> onVolume,
        Func<TResult> onVpc,
        Func<TResult> onVpcEndpoint,
        Func<TResult> onVpcEndpointConnection,
        Func<TResult> onVpcEndpointService,
        Func<TResult> onVpcEndpointServicePermission,
        Func<TResult> onVpcPeeringConnection,
        Func<TResult> onVpnConnection,
        Func<TResult> onVpnGateway,
        Func<TResult> onVpcFlowLog,
        Func<TResult> onCapacityReservationFleet,
        Func<TResult> onTrafficMirrorFilterRule,
        Func<TResult> onVpcEndpointConnectionDeviceType,
        Func<TResult> onVerifiedAccessInstance,
        Func<TResult> onVerifiedAccessGroup,
        Func<TResult> onVerifiedAccessEndpoint,
        Func<TResult> onVerifiedAccessPolicy,
        Func<TResult> onVerifiedAccessTrustProvider,
        Func<TResult> onVpnConnectionDeviceType,
        Func<TResult> onVpcBlockPublicAccessExclusion,
        Func<TResult> onVpcEncryptionControl,
        Func<TResult> onRouteServer,
        Func<TResult> onRouteServerEndpoint,
        Func<TResult> onRouteServerPeer,
        Func<TResult> onIpamResourceDiscovery,
        Func<TResult> onIpamResourceDiscoveryAssociation,
        Func<TResult> onInstanceConnectEndpoint,
        Func<TResult> onVerifiedAccessEndpointTarget,
        Func<TResult> onIpamExternalResourceVerificationToken,
        Func<TResult> onCapacityBlock,
        Func<TResult> onMacModificationTask,
        Func<TResult> onIpamPrefixListResolver,
        Func<TResult> onIpamPolicy,
        Func<TResult> onIpamPrefixListResolverTarget,
        Func<TResult> onIpamInternetRegistryAssociation,
        Func<TResult> onSecondaryInterface,
        Func<TResult> onSecondaryNetwork,
        Func<TResult> onSecondarySubnet,
        Func<TResult> onCapacityManagerDataExport,
        Func<TResult> onVpnConcentrator,
        Func<TResult> onIpamPoolAllocation,
        Func<TResult> onCapacityReservationCancellationQuote,
        Func<TResult> onApplicationStatusCheck,
        Func<TResult> onCapacityReservationModificationQuote,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == CapacityReservation => onCapacityReservation(),
            _ when this == ClientVpnEndpoint => onClientVpnEndpoint(),
            _ when this == CustomerGateway => onCustomerGateway(),
            _ when this == CarrierGateway => onCarrierGateway(),
            _ when this == CoipPool => onCoipPool(),
            _ when this == DeclarativePoliciesReport => onDeclarativePoliciesReport(),
            _ when this == DedicatedHost => onDedicatedHost(),
            _ when this == DhcpOptions => onDhcpOptions(),
            _ when this == EgressOnlyInternetGateway => onEgressOnlyInternetGateway(),
            _ when this == ElasticIp => onElasticIp(),
            _ when this == ElasticGpu => onElasticGpu(),
            _ when this == ExportImageTask => onExportImageTask(),
            _ when this == ExportInstanceTask => onExportInstanceTask(),
            _ when this == Fleet => onFleet(),
            _ when this == FpgaImage => onFpgaImage(),
            _ when this == HostReservation => onHostReservation(),
            _ when this == Image => onImage(),
            _ when this == ImageUsageReport => onImageUsageReport(),
            _ when this == ImportImageTask => onImportImageTask(),
            _ when this == ImportSnapshotTask => onImportSnapshotTask(),
            _ when this == Instance => onInstance(),
            _ when this == InstanceEventWindow => onInstanceEventWindow(),
            _ when this == InternetGateway => onInternetGateway(),
            _ when this == Ipam => onIpam(),
            _ when this == IpamPool => onIpamPool(),
            _ when this == IpamScope => onIpamScope(),
            _ when this == Ipv4PoolEc2 => onIpv4PoolEc2(),
            _ when this == Ipv6PoolEc2 => onIpv6PoolEc2(),
            _ when this == KeyPair => onKeyPair(),
            _ when this == LaunchTemplate => onLaunchTemplate(),
            _ when this == LocalGateway => onLocalGateway(),
            _ when this == LocalGatewayRouteTable => onLocalGatewayRouteTable(),
            _ when this == LocalGatewayVirtualInterface => onLocalGatewayVirtualInterface(),
            _ when this == LocalGatewayVirtualInterfaceGroup => onLocalGatewayVirtualInterfaceGroup(),
            _ when this == LocalGatewayRouteTableVpcAssociation => onLocalGatewayRouteTableVpcAssociation(),
            _ when this ==
                LocalGatewayRouteTableVirtualInterfaceGroupAssociation => onLocalGatewayRouteTableVirtualInterfaceGroupAssociation(),
            _ when this == Natgateway => onNatgateway(),
            _ when this == NetworkAcl => onNetworkAcl(),
            _ when this == NetworkInterface => onNetworkInterface(),
            _ when this == NetworkInsightsAnalysis => onNetworkInsightsAnalysis(),
            _ when this == NetworkInsightsPath => onNetworkInsightsPath(),
            _ when this == NetworkInsightsAccessScope => onNetworkInsightsAccessScope(),
            _ when this == NetworkInsightsAccessScopeAnalysis => onNetworkInsightsAccessScopeAnalysis(),
            _ when this == OutpostLag => onOutpostLag(),
            _ when this == PlacementGroup => onPlacementGroup(),
            _ when this == PrefixList => onPrefixList(),
            _ when this == ReplaceRootVolumeTask => onReplaceRootVolumeTask(),
            _ when this == ReservedInstances => onReservedInstances(),
            _ when this == RouteTable => onRouteTable(),
            _ when this == SecurityGroup => onSecurityGroup(),
            _ when this == SecurityGroupRule => onSecurityGroupRule(),
            _ when this == ServiceLinkVirtualInterface => onServiceLinkVirtualInterface(),
            _ when this == Snapshot => onSnapshot(),
            _ when this == SpotFleetRequest => onSpotFleetRequest(),
            _ when this == SpotInstancesRequest => onSpotInstancesRequest(),
            _ when this == Subnet => onSubnet(),
            _ when this == SubnetCidrReservation => onSubnetCidrReservation(),
            _ when this == TrafficMirrorFilter => onTrafficMirrorFilter(),
            _ when this == TrafficMirrorSession => onTrafficMirrorSession(),
            _ when this == TrafficMirrorTarget => onTrafficMirrorTarget(),
            _ when this == TransitGateway => onTransitGateway(),
            _ when this == TransitGatewayAttachment => onTransitGatewayAttachment(),
            _ when this == TransitGatewayConnectPeer => onTransitGatewayConnectPeer(),
            _ when this == TransitGatewayMulticastDomain => onTransitGatewayMulticastDomain(),
            _ when this == TransitGatewayPolicyTable => onTransitGatewayPolicyTable(),
            _ when this == TransitGatewayMeteringPolicy => onTransitGatewayMeteringPolicy(),
            _ when this == TransitGatewayRouteTable => onTransitGatewayRouteTable(),
            _ when this == TransitGatewayRouteTableAnnouncement => onTransitGatewayRouteTableAnnouncement(),
            _ when this == Volume => onVolume(),
            _ when this == Vpc => onVpc(),
            _ when this == VpcEndpoint => onVpcEndpoint(),
            _ when this == VpcEndpointConnection => onVpcEndpointConnection(),
            _ when this == VpcEndpointService => onVpcEndpointService(),
            _ when this == VpcEndpointServicePermission => onVpcEndpointServicePermission(),
            _ when this == VpcPeeringConnection => onVpcPeeringConnection(),
            _ when this == VpnConnection => onVpnConnection(),
            _ when this == VpnGateway => onVpnGateway(),
            _ when this == VpcFlowLog => onVpcFlowLog(),
            _ when this == CapacityReservationFleet => onCapacityReservationFleet(),
            _ when this == TrafficMirrorFilterRule => onTrafficMirrorFilterRule(),
            _ when this == VpcEndpointConnectionDeviceType => onVpcEndpointConnectionDeviceType(),
            _ when this == VerifiedAccessInstance => onVerifiedAccessInstance(),
            _ when this == VerifiedAccessGroup => onVerifiedAccessGroup(),
            _ when this == VerifiedAccessEndpoint => onVerifiedAccessEndpoint(),
            _ when this == VerifiedAccessPolicy => onVerifiedAccessPolicy(),
            _ when this == VerifiedAccessTrustProvider => onVerifiedAccessTrustProvider(),
            _ when this == VpnConnectionDeviceType => onVpnConnectionDeviceType(),
            _ when this == VpcBlockPublicAccessExclusion => onVpcBlockPublicAccessExclusion(),
            _ when this == VpcEncryptionControl => onVpcEncryptionControl(),
            _ when this == RouteServer => onRouteServer(),
            _ when this == RouteServerEndpoint => onRouteServerEndpoint(),
            _ when this == RouteServerPeer => onRouteServerPeer(),
            _ when this == IpamResourceDiscovery => onIpamResourceDiscovery(),
            _ when this == IpamResourceDiscoveryAssociation => onIpamResourceDiscoveryAssociation(),
            _ when this == InstanceConnectEndpoint => onInstanceConnectEndpoint(),
            _ when this == VerifiedAccessEndpointTarget => onVerifiedAccessEndpointTarget(),
            _ when this == IpamExternalResourceVerificationToken => onIpamExternalResourceVerificationToken(),
            _ when this == CapacityBlock => onCapacityBlock(),
            _ when this == MacModificationTask => onMacModificationTask(),
            _ when this == IpamPrefixListResolver => onIpamPrefixListResolver(),
            _ when this == IpamPolicy => onIpamPolicy(),
            _ when this == IpamPrefixListResolverTarget => onIpamPrefixListResolverTarget(),
            _ when this == IpamInternetRegistryAssociation => onIpamInternetRegistryAssociation(),
            _ when this == SecondaryInterface => onSecondaryInterface(),
            _ when this == SecondaryNetwork => onSecondaryNetwork(),
            _ when this == SecondarySubnet => onSecondarySubnet(),
            _ when this == CapacityManagerDataExport => onCapacityManagerDataExport(),
            _ when this == VpnConcentrator => onVpnConcentrator(),
            _ when this == IpamPoolAllocation => onIpamPoolAllocation(),
            _ when this == CapacityReservationCancellationQuote => onCapacityReservationCancellationQuote(),
            _ when this == ApplicationStatusCheck => onApplicationStatusCheck(),
            _ when this == CapacityReservationModificationQuote => onCapacityReservationModificationQuote(),
            _ => otherwise(Value)
        };

    public void Match(Action onCapacityReservation,
        Action onClientVpnEndpoint,
        Action onCustomerGateway,
        Action onCarrierGateway,
        Action onCoipPool,
        Action onDeclarativePoliciesReport,
        Action onDedicatedHost,
        Action onDhcpOptions,
        Action onEgressOnlyInternetGateway,
        Action onElasticIp,
        Action onElasticGpu,
        Action onExportImageTask,
        Action onExportInstanceTask,
        Action onFleet,
        Action onFpgaImage,
        Action onHostReservation,
        Action onImage,
        Action onImageUsageReport,
        Action onImportImageTask,
        Action onImportSnapshotTask,
        Action onInstance,
        Action onInstanceEventWindow,
        Action onInternetGateway,
        Action onIpam,
        Action onIpamPool,
        Action onIpamScope,
        Action onIpv4PoolEc2,
        Action onIpv6PoolEc2,
        Action onKeyPair,
        Action onLaunchTemplate,
        Action onLocalGateway,
        Action onLocalGatewayRouteTable,
        Action onLocalGatewayVirtualInterface,
        Action onLocalGatewayVirtualInterfaceGroup,
        Action onLocalGatewayRouteTableVpcAssociation,
        Action onLocalGatewayRouteTableVirtualInterfaceGroupAssociation,
        Action onNatgateway,
        Action onNetworkAcl,
        Action onNetworkInterface,
        Action onNetworkInsightsAnalysis,
        Action onNetworkInsightsPath,
        Action onNetworkInsightsAccessScope,
        Action onNetworkInsightsAccessScopeAnalysis,
        Action onOutpostLag,
        Action onPlacementGroup,
        Action onPrefixList,
        Action onReplaceRootVolumeTask,
        Action onReservedInstances,
        Action onRouteTable,
        Action onSecurityGroup,
        Action onSecurityGroupRule,
        Action onServiceLinkVirtualInterface,
        Action onSnapshot,
        Action onSpotFleetRequest,
        Action onSpotInstancesRequest,
        Action onSubnet,
        Action onSubnetCidrReservation,
        Action onTrafficMirrorFilter,
        Action onTrafficMirrorSession,
        Action onTrafficMirrorTarget,
        Action onTransitGateway,
        Action onTransitGatewayAttachment,
        Action onTransitGatewayConnectPeer,
        Action onTransitGatewayMulticastDomain,
        Action onTransitGatewayPolicyTable,
        Action onTransitGatewayMeteringPolicy,
        Action onTransitGatewayRouteTable,
        Action onTransitGatewayRouteTableAnnouncement,
        Action onVolume,
        Action onVpc,
        Action onVpcEndpoint,
        Action onVpcEndpointConnection,
        Action onVpcEndpointService,
        Action onVpcEndpointServicePermission,
        Action onVpcPeeringConnection,
        Action onVpnConnection,
        Action onVpnGateway,
        Action onVpcFlowLog,
        Action onCapacityReservationFleet,
        Action onTrafficMirrorFilterRule,
        Action onVpcEndpointConnectionDeviceType,
        Action onVerifiedAccessInstance,
        Action onVerifiedAccessGroup,
        Action onVerifiedAccessEndpoint,
        Action onVerifiedAccessPolicy,
        Action onVerifiedAccessTrustProvider,
        Action onVpnConnectionDeviceType,
        Action onVpcBlockPublicAccessExclusion,
        Action onVpcEncryptionControl,
        Action onRouteServer,
        Action onRouteServerEndpoint,
        Action onRouteServerPeer,
        Action onIpamResourceDiscovery,
        Action onIpamResourceDiscoveryAssociation,
        Action onInstanceConnectEndpoint,
        Action onVerifiedAccessEndpointTarget,
        Action onIpamExternalResourceVerificationToken,
        Action onCapacityBlock,
        Action onMacModificationTask,
        Action onIpamPrefixListResolver,
        Action onIpamPolicy,
        Action onIpamPrefixListResolverTarget,
        Action onIpamInternetRegistryAssociation,
        Action onSecondaryInterface,
        Action onSecondaryNetwork,
        Action onSecondarySubnet,
        Action onCapacityManagerDataExport,
        Action onVpnConcentrator,
        Action onIpamPoolAllocation,
        Action onCapacityReservationCancellationQuote,
        Action onApplicationStatusCheck,
        Action onCapacityReservationModificationQuote,
        Action<string> otherwise)
    {
        if (this == CapacityReservation) onCapacityReservation();
        else if (this == ClientVpnEndpoint) onClientVpnEndpoint();
        else if (this == CustomerGateway) onCustomerGateway();
        else if (this == CarrierGateway) onCarrierGateway();
        else if (this == CoipPool) onCoipPool();
        else if (this == DeclarativePoliciesReport) onDeclarativePoliciesReport();
        else if (this == DedicatedHost) onDedicatedHost();
        else if (this == DhcpOptions) onDhcpOptions();
        else if (this == EgressOnlyInternetGateway) onEgressOnlyInternetGateway();
        else if (this == ElasticIp) onElasticIp();
        else if (this == ElasticGpu) onElasticGpu();
        else if (this == ExportImageTask) onExportImageTask();
        else if (this == ExportInstanceTask) onExportInstanceTask();
        else if (this == Fleet) onFleet();
        else if (this == FpgaImage) onFpgaImage();
        else if (this == HostReservation) onHostReservation();
        else if (this == Image) onImage();
        else if (this == ImageUsageReport) onImageUsageReport();
        else if (this == ImportImageTask) onImportImageTask();
        else if (this == ImportSnapshotTask) onImportSnapshotTask();
        else if (this == Instance) onInstance();
        else if (this == InstanceEventWindow) onInstanceEventWindow();
        else if (this == InternetGateway) onInternetGateway();
        else if (this == Ipam) onIpam();
        else if (this == IpamPool) onIpamPool();
        else if (this == IpamScope) onIpamScope();
        else if (this == Ipv4PoolEc2) onIpv4PoolEc2();
        else if (this == Ipv6PoolEc2) onIpv6PoolEc2();
        else if (this == KeyPair) onKeyPair();
        else if (this == LaunchTemplate) onLaunchTemplate();
        else if (this == LocalGateway) onLocalGateway();
        else if (this == LocalGatewayRouteTable) onLocalGatewayRouteTable();
        else if (this == LocalGatewayVirtualInterface) onLocalGatewayVirtualInterface();
        else if (this == LocalGatewayVirtualInterfaceGroup) onLocalGatewayVirtualInterfaceGroup();
        else if (this == LocalGatewayRouteTableVpcAssociation) onLocalGatewayRouteTableVpcAssociation();
        else if (this ==
            LocalGatewayRouteTableVirtualInterfaceGroupAssociation) onLocalGatewayRouteTableVirtualInterfaceGroupAssociation();
        else if (this == Natgateway) onNatgateway();
        else if (this == NetworkAcl) onNetworkAcl();
        else if (this == NetworkInterface) onNetworkInterface();
        else if (this == NetworkInsightsAnalysis) onNetworkInsightsAnalysis();
        else if (this == NetworkInsightsPath) onNetworkInsightsPath();
        else if (this == NetworkInsightsAccessScope) onNetworkInsightsAccessScope();
        else if (this == NetworkInsightsAccessScopeAnalysis) onNetworkInsightsAccessScopeAnalysis();
        else if (this == OutpostLag) onOutpostLag();
        else if (this == PlacementGroup) onPlacementGroup();
        else if (this == PrefixList) onPrefixList();
        else if (this == ReplaceRootVolumeTask) onReplaceRootVolumeTask();
        else if (this == ReservedInstances) onReservedInstances();
        else if (this == RouteTable) onRouteTable();
        else if (this == SecurityGroup) onSecurityGroup();
        else if (this == SecurityGroupRule) onSecurityGroupRule();
        else if (this == ServiceLinkVirtualInterface) onServiceLinkVirtualInterface();
        else if (this == Snapshot) onSnapshot();
        else if (this == SpotFleetRequest) onSpotFleetRequest();
        else if (this == SpotInstancesRequest) onSpotInstancesRequest();
        else if (this == Subnet) onSubnet();
        else if (this == SubnetCidrReservation) onSubnetCidrReservation();
        else if (this == TrafficMirrorFilter) onTrafficMirrorFilter();
        else if (this == TrafficMirrorSession) onTrafficMirrorSession();
        else if (this == TrafficMirrorTarget) onTrafficMirrorTarget();
        else if (this == TransitGateway) onTransitGateway();
        else if (this == TransitGatewayAttachment) onTransitGatewayAttachment();
        else if (this == TransitGatewayConnectPeer) onTransitGatewayConnectPeer();
        else if (this == TransitGatewayMulticastDomain) onTransitGatewayMulticastDomain();
        else if (this == TransitGatewayPolicyTable) onTransitGatewayPolicyTable();
        else if (this == TransitGatewayMeteringPolicy) onTransitGatewayMeteringPolicy();
        else if (this == TransitGatewayRouteTable) onTransitGatewayRouteTable();
        else if (this == TransitGatewayRouteTableAnnouncement) onTransitGatewayRouteTableAnnouncement();
        else if (this == Volume) onVolume();
        else if (this == Vpc) onVpc();
        else if (this == VpcEndpoint) onVpcEndpoint();
        else if (this == VpcEndpointConnection) onVpcEndpointConnection();
        else if (this == VpcEndpointService) onVpcEndpointService();
        else if (this == VpcEndpointServicePermission) onVpcEndpointServicePermission();
        else if (this == VpcPeeringConnection) onVpcPeeringConnection();
        else if (this == VpnConnection) onVpnConnection();
        else if (this == VpnGateway) onVpnGateway();
        else if (this == VpcFlowLog) onVpcFlowLog();
        else if (this == CapacityReservationFleet) onCapacityReservationFleet();
        else if (this == TrafficMirrorFilterRule) onTrafficMirrorFilterRule();
        else if (this == VpcEndpointConnectionDeviceType) onVpcEndpointConnectionDeviceType();
        else if (this == VerifiedAccessInstance) onVerifiedAccessInstance();
        else if (this == VerifiedAccessGroup) onVerifiedAccessGroup();
        else if (this == VerifiedAccessEndpoint) onVerifiedAccessEndpoint();
        else if (this == VerifiedAccessPolicy) onVerifiedAccessPolicy();
        else if (this == VerifiedAccessTrustProvider) onVerifiedAccessTrustProvider();
        else if (this == VpnConnectionDeviceType) onVpnConnectionDeviceType();
        else if (this == VpcBlockPublicAccessExclusion) onVpcBlockPublicAccessExclusion();
        else if (this == VpcEncryptionControl) onVpcEncryptionControl();
        else if (this == RouteServer) onRouteServer();
        else if (this == RouteServerEndpoint) onRouteServerEndpoint();
        else if (this == RouteServerPeer) onRouteServerPeer();
        else if (this == IpamResourceDiscovery) onIpamResourceDiscovery();
        else if (this == IpamResourceDiscoveryAssociation) onIpamResourceDiscoveryAssociation();
        else if (this == InstanceConnectEndpoint) onInstanceConnectEndpoint();
        else if (this == VerifiedAccessEndpointTarget) onVerifiedAccessEndpointTarget();
        else if (this == IpamExternalResourceVerificationToken) onIpamExternalResourceVerificationToken();
        else if (this == CapacityBlock) onCapacityBlock();
        else if (this == MacModificationTask) onMacModificationTask();
        else if (this == IpamPrefixListResolver) onIpamPrefixListResolver();
        else if (this == IpamPolicy) onIpamPolicy();
        else if (this == IpamPrefixListResolverTarget) onIpamPrefixListResolverTarget();
        else if (this == IpamInternetRegistryAssociation) onIpamInternetRegistryAssociation();
        else if (this == SecondaryInterface) onSecondaryInterface();
        else if (this == SecondaryNetwork) onSecondaryNetwork();
        else if (this == SecondarySubnet) onSecondarySubnet();
        else if (this == CapacityManagerDataExport) onCapacityManagerDataExport();
        else if (this == VpnConcentrator) onVpnConcentrator();
        else if (this == IpamPoolAllocation) onIpamPoolAllocation();
        else if (this == CapacityReservationCancellationQuote) onCapacityReservationCancellationQuote();
        else if (this == ApplicationStatusCheck) onApplicationStatusCheck();
        else if (this == CapacityReservationModificationQuote) onCapacityReservationModificationQuote();
        else otherwise(Value);
    }
}
