using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Enum;

namespace AmazonEc2.Models.Enums;

/// <summary>
/// The type of destination for the flow log data.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<LogDestinationTypeFlowLog>))]
public sealed class LogDestinationTypeFlowLog : OpenStringEnum<LogDestinationTypeFlowLog>
{
    private LogDestinationTypeFlowLog(string value) : base(value)
    {
    }

    public static readonly LogDestinationTypeFlowLog CloudWatchLogs = new("cloud-watch-logs");

    public static readonly LogDestinationTypeFlowLog S3 = new("s3");

    public static readonly LogDestinationTypeFlowLog KinesisDataFirehose = new("kinesis-data-firehose");

    public TResult Match<TResult>(Func<TResult> onCloudWatchLogs,
        Func<TResult> onS3,
        Func<TResult> onKinesisDataFirehose,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == CloudWatchLogs => onCloudWatchLogs(),
            _ when this == S3 => onS3(),
            _ when this == KinesisDataFirehose => onKinesisDataFirehose(),
            _ => otherwise(Value)
        };

    public void Match(Action onCloudWatchLogs, Action onS3, Action onKinesisDataFirehose, Action<string> otherwise)
    {
        if (this == CloudWatchLogs) onCloudWatchLogs();
        else if (this == S3) onS3();
        else if (this == KinesisDataFirehose) onKinesisDataFirehose();
        else otherwise(Value);
    }
}
