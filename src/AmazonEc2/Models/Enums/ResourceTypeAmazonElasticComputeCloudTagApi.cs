using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Enum;

namespace AmazonEc2.Models.Enums;

/// <summary>
/// The resource type.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ResourceTypeAmazonElasticComputeCloudTagApi>))]
public sealed class ResourceTypeAmazonElasticComputeCloudTagApi : OpenStringEnum<ResourceTypeAmazonElasticComputeCloudTagApi>
{
    private ResourceTypeAmazonElasticComputeCloudTagApi(string value) : base(value)
    {
    }

    public static readonly ResourceTypeAmazonElasticComputeCloudTagApi CapacityReservation = new(
        "capacity-reservation");

    public static readonly ResourceTypeAmazonElasticComputeCloudTagApi ClientVpnEndpoint = new("client-vpn-endpoint");

    public static readonly ResourceTypeAmazonElasticComputeCloudTagApi CustomerGateway = new("customer-gateway");

    public static readonly ResourceTypeAmazonElasticComputeCloudTagApi CarrierGateway = new("carrier-gateway");

    public static readonly ResourceTypeAmazonElasticComputeCloudTagApi CoipPool = new("coip-pool");

    public static readonly ResourceTypeAmazonElasticComputeCloudTagApi DeclarativePoliciesReport = new(
        "declarative-policies-report");

    public static readonly ResourceTypeAmazonElasticComputeCloudTagApi DedicatedHost = new("dedicated-host");

    public static readonly ResourceTypeAmazonElasticComputeCloudTagApi DhcpOptions = new("dhcp-options");

    public static readonly ResourceTypeAmazonElasticComputeCloudTagApi EgressOnlyInternetGateway = new(
        "egress-only-internet-gateway");

    public static readonly ResourceTypeAmazonElasticComputeCloudTagApi ElasticIp = new("elastic-ip");

    public static readonly ResourceTypeAmazonElasticComputeCloudTagApi ElasticGpu = new("elastic-gpu");

    public static readonly ResourceTypeAmazonElasticComputeCloudTagApi ExportImageTask = new("export-image-task");

    public static readonly ResourceTypeAmazonElasticComputeCloudTagApi ExportInstanceTask = new("export-instance-task");

    public static readonly ResourceTypeAmazonElasticComputeCloudTagApi Fleet = new("fleet");

    public static readonly ResourceTypeAmazonElasticComputeCloudTagApi FpgaImage = new("fpga-image");

    public static readonly ResourceTypeAmazonElasticComputeCloudTagApi HostReservation = new("host-reservation");

    public static readonly ResourceTypeAmazonElasticComputeCloudTagApi Image = new("image");

    public static readonly ResourceTypeAmazonElasticComputeCloudTagApi ImageUsageReport = new("image-usage-report");

    public static readonly ResourceTypeAmazonElasticComputeCloudTagApi ImportImageTask = new("import-image-task");

    public static readonly ResourceTypeAmazonElasticComputeCloudTagApi ImportSnapshotTask = new("import-snapshot-task");

    public static readonly ResourceTypeAmazonElasticComputeCloudTagApi Instance = new("instance");

    public static readonly ResourceTypeAmazonElasticComputeCloudTagApi InstanceEventWindow = new(
        "instance-event-window");

    public static readonly ResourceTypeAmazonElasticComputeCloudTagApi InternetGateway = new("internet-gateway");

    public static readonly ResourceTypeAmazonElasticComputeCloudTagApi Ipam = new("ipam");

    public static readonly ResourceTypeAmazonElasticComputeCloudTagApi IpamPool = new("ipam-pool");

    public static readonly ResourceTypeAmazonElasticComputeCloudTagApi IpamScope = new("ipam-scope");

    public static readonly ResourceTypeAmazonElasticComputeCloudTagApi Ipv4PoolEc2 = new("ipv4pool-ec2");

    public static readonly ResourceTypeAmazonElasticComputeCloudTagApi Ipv6PoolEc2 = new("ipv6pool-ec2");

    public static readonly ResourceTypeAmazonElasticComputeCloudTagApi KeyPair = new("key-pair");

    public static readonly ResourceTypeAmazonElasticComputeCloudTagApi LaunchTemplate = new("launch-template");

    public static readonly ResourceTypeAmazonElasticComputeCloudTagApi LocalGateway = new("local-gateway");

    public static readonly ResourceTypeAmazonElasticComputeCloudTagApi LocalGatewayRouteTable = new(
        "local-gateway-route-table");

    public static readonly ResourceTypeAmazonElasticComputeCloudTagApi LocalGatewayVirtualInterface = new(
        "local-gateway-virtual-interface");

    public static readonly ResourceTypeAmazonElasticComputeCloudTagApi LocalGatewayVirtualInterfaceGroup = new(
        "local-gateway-virtual-interface-group");

    public static readonly ResourceTypeAmazonElasticComputeCloudTagApi LocalGatewayRouteTableVpcAssociation = new(
        "local-gateway-route-table-vpc-association");

    public static readonly ResourceTypeAmazonElasticComputeCloudTagApi LocalGatewayRouteTableVirtualInterfaceGroupAssociation = new(
        "local-gateway-route-table-virtual-interface-group-association");

    public static readonly ResourceTypeAmazonElasticComputeCloudTagApi Natgateway = new("natgateway");

    public static readonly ResourceTypeAmazonElasticComputeCloudTagApi NetworkAcl = new("network-acl");

    public static readonly ResourceTypeAmazonElasticComputeCloudTagApi NetworkInterface = new("network-interface");

    public static readonly ResourceTypeAmazonElasticComputeCloudTagApi NetworkInsightsAnalysis = new(
        "network-insights-analysis");

    public static readonly ResourceTypeAmazonElasticComputeCloudTagApi NetworkInsightsPath = new(
        "network-insights-path");

    public static readonly ResourceTypeAmazonElasticComputeCloudTagApi NetworkInsightsAccessScope = new(
        "network-insights-access-scope");

    public static readonly ResourceTypeAmazonElasticComputeCloudTagApi NetworkInsightsAccessScopeAnalysis = new(
        "network-insights-access-scope-analysis");

    public static readonly ResourceTypeAmazonElasticComputeCloudTagApi OutpostLag = new("outpost-lag");

    public static readonly ResourceTypeAmazonElasticComputeCloudTagApi PlacementGroup = new("placement-group");

    public static readonly ResourceTypeAmazonElasticComputeCloudTagApi PrefixList = new("prefix-list");

    public static readonly ResourceTypeAmazonElasticComputeCloudTagApi ReplaceRootVolumeTask = new(
        "replace-root-volume-task");

    public static readonly ResourceTypeAmazonElasticComputeCloudTagApi ReservedInstances = new("reserved-instances");

    public static readonly ResourceTypeAmazonElasticComputeCloudTagApi RouteTable = new("route-table");

    public static readonly ResourceTypeAmazonElasticComputeCloudTagApi SecurityGroup = new("security-group");

    public static readonly ResourceTypeAmazonElasticComputeCloudTagApi SecurityGroupRule = new("security-group-rule");

    public static readonly ResourceTypeAmazonElasticComputeCloudTagApi ServiceLinkVirtualInterface = new(
        "service-link-virtual-interface");

    public static readonly ResourceTypeAmazonElasticComputeCloudTagApi Snapshot = new("snapshot");

    public static readonly ResourceTypeAmazonElasticComputeCloudTagApi SpotFleetRequest = new("spot-fleet-request");

    public static readonly ResourceTypeAmazonElasticComputeCloudTagApi SpotInstancesRequest = new(
        "spot-instances-request");

    public static readonly ResourceTypeAmazonElasticComputeCloudTagApi Subnet = new("subnet");

    public static readonly ResourceTypeAmazonElasticComputeCloudTagApi SubnetCidrReservation = new(
        "subnet-cidr-reservation");

    public static readonly ResourceTypeAmazonElasticComputeCloudTagApi TrafficMirrorFilter = new(
        "traffic-mirror-filter");

    public static readonly ResourceTypeAmazonElasticComputeCloudTagApi TrafficMirrorSession = new(
        "traffic-mirror-session");

    public static readonly ResourceTypeAmazonElasticComputeCloudTagApi TrafficMirrorTarget = new(
        "traffic-mirror-target");

    public static readonly ResourceTypeAmazonElasticComputeCloudTagApi TransitGateway = new("transit-gateway");

    public static readonly ResourceTypeAmazonElasticComputeCloudTagApi TransitGatewayAttachment = new(
        "transit-gateway-attachment");

    public static readonly ResourceTypeAmazonElasticComputeCloudTagApi TransitGatewayConnectPeer = new(
        "transit-gateway-connect-peer");

    public static readonly ResourceTypeAmazonElasticComputeCloudTagApi TransitGatewayMulticastDomain = new(
        "transit-gateway-multicast-domain");

    public static readonly ResourceTypeAmazonElasticComputeCloudTagApi TransitGatewayPolicyTable = new(
        "transit-gateway-policy-table");

    public static readonly ResourceTypeAmazonElasticComputeCloudTagApi TransitGatewayMeteringPolicy = new(
        "transit-gateway-metering-policy");

    public static readonly ResourceTypeAmazonElasticComputeCloudTagApi TransitGatewayRouteTable = new(
        "transit-gateway-route-table");

    public static readonly ResourceTypeAmazonElasticComputeCloudTagApi TransitGatewayRouteTableAnnouncement = new(
        "transit-gateway-route-table-announcement");

    public static readonly ResourceTypeAmazonElasticComputeCloudTagApi Volume = new("volume");

    public static readonly ResourceTypeAmazonElasticComputeCloudTagApi Vpc = new("vpc");

    public static readonly ResourceTypeAmazonElasticComputeCloudTagApi VpcEndpoint = new("vpc-endpoint");

    public static readonly ResourceTypeAmazonElasticComputeCloudTagApi VpcEndpointConnection = new(
        "vpc-endpoint-connection");

    public static readonly ResourceTypeAmazonElasticComputeCloudTagApi VpcEndpointService = new("vpc-endpoint-service");

    public static readonly ResourceTypeAmazonElasticComputeCloudTagApi VpcEndpointServicePermission = new(
        "vpc-endpoint-service-permission");

    public static readonly ResourceTypeAmazonElasticComputeCloudTagApi VpcPeeringConnection = new(
        "vpc-peering-connection");

    public static readonly ResourceTypeAmazonElasticComputeCloudTagApi VpnConnection = new("vpn-connection");

    public static readonly ResourceTypeAmazonElasticComputeCloudTagApi VpnGateway = new("vpn-gateway");

    public static readonly ResourceTypeAmazonElasticComputeCloudTagApi VpcFlowLog = new("vpc-flow-log");

    public static readonly ResourceTypeAmazonElasticComputeCloudTagApi CapacityReservationFleet = new(
        "capacity-reservation-fleet");

    public static readonly ResourceTypeAmazonElasticComputeCloudTagApi TrafficMirrorFilterRule = new(
        "traffic-mirror-filter-rule");

    public static readonly ResourceTypeAmazonElasticComputeCloudTagApi VpcEndpointConnectionDeviceType = new(
        "vpc-endpoint-connection-device-type");

    public static readonly ResourceTypeAmazonElasticComputeCloudTagApi VerifiedAccessInstance = new(
        "verified-access-instance");

    public static readonly ResourceTypeAmazonElasticComputeCloudTagApi VerifiedAccessGroup = new(
        "verified-access-group");

    public static readonly ResourceTypeAmazonElasticComputeCloudTagApi VerifiedAccessEndpoint = new(
        "verified-access-endpoint");

    public static readonly ResourceTypeAmazonElasticComputeCloudTagApi VerifiedAccessPolicy = new(
        "verified-access-policy");

    public static readonly ResourceTypeAmazonElasticComputeCloudTagApi VerifiedAccessTrustProvider = new(
        "verified-access-trust-provider");

    public static readonly ResourceTypeAmazonElasticComputeCloudTagApi VpnConnectionDeviceType = new(
        "vpn-connection-device-type");

    public static readonly ResourceTypeAmazonElasticComputeCloudTagApi VpcBlockPublicAccessExclusion = new(
        "vpc-block-public-access-exclusion");

    public static readonly ResourceTypeAmazonElasticComputeCloudTagApi VpcEncryptionControl = new(
        "vpc-encryption-control");

    public static readonly ResourceTypeAmazonElasticComputeCloudTagApi RouteServer = new("route-server");

    public static readonly ResourceTypeAmazonElasticComputeCloudTagApi RouteServerEndpoint = new(
        "route-server-endpoint");

    public static readonly ResourceTypeAmazonElasticComputeCloudTagApi RouteServerPeer = new("route-server-peer");

    public static readonly ResourceTypeAmazonElasticComputeCloudTagApi IpamResourceDiscovery = new(
        "ipam-resource-discovery");

    public static readonly ResourceTypeAmazonElasticComputeCloudTagApi IpamResourceDiscoveryAssociation = new(
        "ipam-resource-discovery-association");

    public static readonly ResourceTypeAmazonElasticComputeCloudTagApi InstanceConnectEndpoint = new(
        "instance-connect-endpoint");

    public static readonly ResourceTypeAmazonElasticComputeCloudTagApi VerifiedAccessEndpointTarget = new(
        "verified-access-endpoint-target");

    public static readonly ResourceTypeAmazonElasticComputeCloudTagApi IpamExternalResourceVerificationToken = new(
        "ipam-external-resource-verification-token");

    public static readonly ResourceTypeAmazonElasticComputeCloudTagApi CapacityBlock = new("capacity-block");

    public static readonly ResourceTypeAmazonElasticComputeCloudTagApi MacModificationTask = new(
        "mac-modification-task");

    public static readonly ResourceTypeAmazonElasticComputeCloudTagApi IpamPrefixListResolver = new(
        "ipam-prefix-list-resolver");

    public static readonly ResourceTypeAmazonElasticComputeCloudTagApi IpamPolicy = new("ipam-policy");

    public static readonly ResourceTypeAmazonElasticComputeCloudTagApi IpamPrefixListResolverTarget = new(
        "ipam-prefix-list-resolver-target");

    public static readonly ResourceTypeAmazonElasticComputeCloudTagApi IpamInternetRegistryAssociation = new(
        "ipam-internet-registry-association");

    public static readonly ResourceTypeAmazonElasticComputeCloudTagApi SecondaryInterface = new("secondary-interface");

    public static readonly ResourceTypeAmazonElasticComputeCloudTagApi SecondaryNetwork = new("secondary-network");

    public static readonly ResourceTypeAmazonElasticComputeCloudTagApi SecondarySubnet = new("secondary-subnet");

    public static readonly ResourceTypeAmazonElasticComputeCloudTagApi CapacityManagerDataExport = new(
        "capacity-manager-data-export");

    public static readonly ResourceTypeAmazonElasticComputeCloudTagApi VpnConcentrator = new("vpn-concentrator");

    public static readonly ResourceTypeAmazonElasticComputeCloudTagApi IpamPoolAllocation = new("ipam-pool-allocation");

    public static readonly ResourceTypeAmazonElasticComputeCloudTagApi CapacityReservationCancellationQuote = new(
        "capacity-reservation-cancellation-quote");

    public static readonly ResourceTypeAmazonElasticComputeCloudTagApi ApplicationStatusCheck = new(
        "application-status-check");

    public static readonly ResourceTypeAmazonElasticComputeCloudTagApi CapacityReservationModificationQuote = new(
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
