using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Extensions;
using AmazonEc2.Core.Models;
using AmazonEc2.Models.Enums;

namespace AmazonEc2.Models;

public record NatGateway
{
    /// <summary>
    /// The date and time the NAT gateway was created.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CreateTime")]
    public DateTimeOffset? CreateTime { get; init; }

    /// <summary>
    /// The date and time the NAT gateway was deleted, if applicable.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DeleteTime")]
    public DateTimeOffset? DeleteTime { get; init; }

    /// <summary>
    /// If the NAT gateway could not be created, specifies the error code for the failure. (InsufficientFreeAddressesInSubnet | Gateway.NotAttached | InvalidAllocationID.NotFound | Resource.AlreadyAssociated | InternalError | InvalidSubnetID.NotFound)
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FailureCode")]
    public string? FailureCode { get; init; }

    /// <summary>
    /// If the NAT gateway could not be created, specifies the error message for the failure, that corresponds to the error code. For InsufficientFreeAddressesInSubnet: "Subnet has insufficient free addresses to create this NAT gateway" For Gateway.NotAttached: "Network vpc-xxxxxxxx has no Internet gateway attached" For InvalidAllocationID.NotFound: "Elastic IP address eipalloc-xxxxxxxx could not be associated with this NAT gateway" For Resource.AlreadyAssociated: "Elastic IP address eipalloc-xxxxxxxx is already associated" For InternalError: "Network interface eni-xxxxxxxx, created and used internall
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FailureMessage")]
    public string? FailureMessage { get; init; }

    /// <summary>
    /// Information about the IP addresses and network interface associated with the NAT gateway.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("NatGatewayAddresses")]
    public IReadOnlyList<NatGatewayAddress>? NatGatewayAddresses { get; init; }

    /// <summary>
    /// The ID of the NAT gateway.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("NatGatewayId")]
    public string? NatGatewayId { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ProvisionedBandwidth")]
    public ProvisionedBandwidth? ProvisionedBandwidth { get; init; }

    /// <summary>
    /// The state of the NAT gateway. pending: The NAT gateway is being created and is not ready to process traffic. failed: The NAT gateway could not be created. Check the failureCode and failureMessage fields for the reason. available: The NAT gateway is able to process traffic. This status remains until you delete the NAT gateway, and does not indicate the health of the NAT gateway. deleting: The NAT gateway is in the process of being terminated and may still be processing traffic. deleted: The NAT gateway has been terminated and is no longer processing traffic.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("State")]
    public StateAmazonElasticComputeCloudNatGatewayApi? State { get; init; }

    /// <summary>
    /// The ID of the subnet in which the NAT gateway is located.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SubnetId")]
    public string? SubnetId { get; init; }

    /// <summary>
    /// The ID of the VPC in which the NAT gateway is located.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("VpcId")]
    public string? VpcId { get; init; }

    /// <summary>
    /// The tags for the NAT gateway.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Tags")]
    public IReadOnlyList<Tag>? Tags { get; init; }

    /// <summary>
    /// Indicates whether the NAT gateway supports public or private connectivity.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ConnectivityType")]
    public ConnectivityTypeNatGateway? ConnectivityType { get; init; }

    /// <summary>
    /// Indicates whether this is a zonal (single-AZ) or regional (multi-AZ) NAT gateway. A zonal NAT gateway is a NAT Gateway that provides redundancy and scalability within a single availability zone. A regional NAT gateway is a single NAT Gateway that works across multiple availability zones (AZs) in your VPC, providing redundancy, scalability and availability across all the AZs in a Region. For more information, see Regional NAT gateways for automatic multi-AZ expansion in the Amazon VPC User Guide.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AvailabilityMode")]
    public AvailabilityModeNatGateway? AvailabilityMode { get; init; }

    /// <summary>
    /// For regional NAT gateways only: Indicates whether Amazon Web Services automatically allocates additional Elastic IP addresses (EIPs) in an AZ when the NAT gateway needs more ports due to increased concurrent connections to a single destination from that AZ. For more information, see Regional NAT gateways for automatic multi-AZ expansion in the Amazon VPC User Guide.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AutoScalingIps")]
    public AutoScalingIps? AutoScalingIps { get; init; }

    /// <summary>
    /// For regional NAT gateways only: Indicates whether Amazon Web Services automatically manages AZ coverage. When enabled, the NAT gateway associates EIPs in all AZs where your VPC has subnets to handle outbound NAT traffic, expands to new AZs when you create subnets there, and retracts from AZs where you've removed all subnets. When disabled, you must manually manage which AZs the NAT gateway supports and their corresponding EIPs. A regional NAT gateway is a single NAT Gateway that works across multiple availability zones (AZs) in your VPC, providing redundancy, scalability and availability acros
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AutoProvisionZones")]
    public AutoProvisionZones? AutoProvisionZones { get; init; }

    /// <summary>
    /// The proxy appliances attached to the NAT Gateway for filtering and inspecting traffic to prevent data exfiltration.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AttachedAppliances")]
    public IReadOnlyList<NatGatewayAttachedAppliance>? AttachedAppliances { get; init; }

    /// <summary>
    /// For regional NAT gateways only, this is the ID of the NAT gateway.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RouteTableId")]
    public string? RouteTableId { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(NatGateway? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return CreateTime.ValueEquals(other.CreateTime)
            && DeleteTime.ValueEquals(other.DeleteTime)
            && FailureCode.ValueEquals(other.FailureCode)
            && FailureMessage.ValueEquals(other.FailureMessage)
            && NatGatewayAddresses.ValueEquals(other.NatGatewayAddresses)
            && NatGatewayId.ValueEquals(other.NatGatewayId)
            && ProvisionedBandwidth.ValueEquals(other.ProvisionedBandwidth)
            && State.ValueEquals(other.State)
            && SubnetId.ValueEquals(other.SubnetId)
            && VpcId.ValueEquals(other.VpcId)
            && Tags.ValueEquals(other.Tags)
            && ConnectivityType.ValueEquals(other.ConnectivityType)
            && AvailabilityMode.ValueEquals(other.AvailabilityMode)
            && AutoScalingIps.ValueEquals(other.AutoScalingIps)
            && AutoProvisionZones.ValueEquals(other.AutoProvisionZones)
            && AttachedAppliances.ValueEquals(other.AttachedAppliances)
            && RouteTableId.ValueEquals(other.RouteTableId)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(CreateTime);
        hash.AddValue(DeleteTime);
        hash.AddValue(FailureCode);
        hash.AddValue(FailureMessage);
        hash.AddValue(NatGatewayAddresses);
        hash.AddValue(NatGatewayId);
        hash.AddValue(ProvisionedBandwidth);
        hash.AddValue(State);
        hash.AddValue(SubnetId);
        hash.AddValue(VpcId);
        hash.AddValue(Tags);
        hash.AddValue(ConnectivityType);
        hash.AddValue(AvailabilityMode);
        hash.AddValue(AutoScalingIps);
        hash.AddValue(AutoProvisionZones);
        hash.AddValue(AttachedAppliances);
        hash.AddValue(RouteTableId);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
