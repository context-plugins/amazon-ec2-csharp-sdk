using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Enum;

namespace AmazonEc2.Models.Enums;

/// <summary>
/// The type of destination for the flow log data. Default: cloud-watch-logs
/// </summary>
[JsonConverter(typeof(StringEnumConverter<LogDestinationType>))]
public sealed class LogDestinationType : OpenStringEnum<LogDestinationType>
{
    private LogDestinationType(string value) : base(value)
    {
    }

    public static readonly LogDestinationType CloudWatchLogs = new("cloud-watch-logs");

    public static readonly LogDestinationType S3 = new("s3");

    public static readonly LogDestinationType KinesisDataFirehose = new("kinesis-data-firehose");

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
