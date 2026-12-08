using System.Text.Json.Serialization;
using AmazonEc2.Core.Models;

namespace AmazonEc2.Models;

public record CloudWatchLogOptionsSpecification
{
    /// <summary>
    /// Enable or disable VPN tunnel logging feature. Default value is False. Valid values: True | False
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LogEnabled")]
    public bool? LogEnabled { get; init; }

    /// <summary>
    /// The Amazon Resource Name (ARN) of the CloudWatch log group to send logs to.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LogGroupArn")]
    public string? LogGroupArn { get; init; }

    /// <summary>
    /// Set log format. Default format is json. Valid values: json | text
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LogOutputFormat")]
    public string? LogOutputFormat { get; init; }

    /// <summary>
    /// Specifies whether to enable BGP logging for the VPN connection. Default value is False. Valid values: True | False
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("BgpLogEnabled")]
    public bool? BgpLogEnabled { get; init; }

    /// <summary>
    /// The Amazon Resource Name (ARN) of the CloudWatch log group where BGP logs will be sent.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("BgpLogGroupArn")]
    public string? BgpLogGroupArn { get; init; }

    /// <summary>
    /// The desired output format for BGP logs to be sent to CloudWatch. Default format is json. Valid values: json | text
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("BgpLogOutputFormat")]
    public string? BgpLogOutputFormat { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
