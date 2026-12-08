using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Enum;

namespace AmazonEc2.Models.Enums;

/// <summary>
/// The license type for the SQL Server license. Valid values include: full - The SQL Server High Availability instance is using a full SQL Server license. waived - The SQL Server High Availability instance is waived from the SQL Server license.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<SqlServerLicenseUsage>))]
public sealed class SqlServerLicenseUsage : OpenStringEnum<SqlServerLicenseUsage>
{
    private SqlServerLicenseUsage(string value) : base(value)
    {
    }

    public static readonly SqlServerLicenseUsage Full = new("full");

    public static readonly SqlServerLicenseUsage Waived = new("waived");

    public TResult Match<TResult>(Func<TResult> onFull, Func<TResult> onWaived, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Full => onFull(),
            _ when this == Waived => onWaived(),
            _ => otherwise(Value)
        };

    public void Match(Action onFull, Action onWaived, Action<string> otherwise)
    {
        if (this == Full) onFull();
        else if (this == Waived) onWaived();
        else otherwise(Value);
    }
}
