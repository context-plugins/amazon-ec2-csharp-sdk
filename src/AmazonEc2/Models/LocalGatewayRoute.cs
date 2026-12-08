using System.Text.Json.Serialization;
using AmazonEc2.Core.Models;
using AmazonEc2.Models.Enums;

namespace AmazonEc2.Models;

public record LocalGatewayRoute
{
    /// <summary>
    /// The CIDR block used for destination matches.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DestinationCidrBlock")]
    public string? DestinationCidrBlock { get; init; }

    /// <summary>
    /// The ID of the virtual interface group.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LocalGatewayVirtualInterfaceGroupId")]
    public string? LocalGatewayVirtualInterfaceGroupId { get; init; }

    /// <summary>
    /// The route type.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Type")]
    public TypeAmazonElasticComputeCloudLocalGatewayRouteApi? Type { get; init; }

    /// <summary>
    /// The state of the route.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("State")]
    public StateAmazonElasticComputeCloudLocalGatewayRouteApi? State { get; init; }

    /// <summary>
    /// The ID of the local gateway route table.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LocalGatewayRouteTableId")]
    public string? LocalGatewayRouteTableId { get; init; }

    /// <summary>
    /// The Amazon Resource Name (ARN) of the local gateway route table.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LocalGatewayRouteTableArn")]
    public string? LocalGatewayRouteTableArn { get; init; }

    /// <summary>
    /// The ID of the Amazon Web Services account that owns the local gateway route.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("OwnerId")]
    public string? OwnerId { get; init; }

    /// <summary>
    /// The ID of the subnet.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SubnetId")]
    public string? SubnetId { get; init; }

    /// <summary>
    /// The ID of the customer-owned address pool.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CoipPoolId")]
    public string? CoipPoolId { get; init; }

    /// <summary>
    /// The ID of the network interface.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("NetworkInterfaceId")]
    public string? NetworkInterfaceId { get; init; }

    /// <summary>
    /// The ID of the prefix list.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DestinationPrefixListId")]
    public string? DestinationPrefixListId { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
