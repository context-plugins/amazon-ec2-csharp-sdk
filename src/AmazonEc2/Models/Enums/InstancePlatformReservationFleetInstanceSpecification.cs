using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Enum;

namespace AmazonEc2.Models.Enums;

/// <summary>
/// The type of operating system for which the Capacity Reservation Fleet reserves capacity.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<InstancePlatformReservationFleetInstanceSpecification>))]
public sealed class InstancePlatformReservationFleetInstanceSpecification : OpenStringEnum<InstancePlatformReservationFleetInstanceSpecification>
{
    private InstancePlatformReservationFleetInstanceSpecification(string value) : base(value)
    {
    }

    public static readonly InstancePlatformReservationFleetInstanceSpecification LinuxUnix = new("Linux/UNIX");

    public static readonly InstancePlatformReservationFleetInstanceSpecification RedHatEnterpriseLinux = new(
        "Red Hat Enterprise Linux");

    public static readonly InstancePlatformReservationFleetInstanceSpecification SuseLinux = new("SUSE Linux");

    public static readonly InstancePlatformReservationFleetInstanceSpecification Windows = new("Windows");

    public static readonly InstancePlatformReservationFleetInstanceSpecification WindowsWithSqlServer = new(
        "Windows with SQL Server");

    public static readonly InstancePlatformReservationFleetInstanceSpecification WindowsWithSqlServerEnterprise = new(
        "Windows with SQL Server Enterprise");

    public static readonly InstancePlatformReservationFleetInstanceSpecification WindowsWithSqlServerStandard = new(
        "Windows with SQL Server Standard");

    public static readonly InstancePlatformReservationFleetInstanceSpecification WindowsWithSqlServerWeb = new(
        "Windows with SQL Server Web");

    public static readonly InstancePlatformReservationFleetInstanceSpecification LinuxWithSqlServerStandard = new(
        "Linux with SQL Server Standard");

    public static readonly InstancePlatformReservationFleetInstanceSpecification LinuxWithSqlServerWeb = new(
        "Linux with SQL Server Web");

    public static readonly InstancePlatformReservationFleetInstanceSpecification LinuxWithSqlServerEnterprise = new(
        "Linux with SQL Server Enterprise");

    public static readonly InstancePlatformReservationFleetInstanceSpecification RhelWithSqlServerStandard = new(
        "RHEL with SQL Server Standard");

    public static readonly InstancePlatformReservationFleetInstanceSpecification RhelWithSqlServerEnterprise = new(
        "RHEL with SQL Server Enterprise");

    public static readonly InstancePlatformReservationFleetInstanceSpecification RhelWithSqlServerWeb = new(
        "RHEL with SQL Server Web");

    public static readonly InstancePlatformReservationFleetInstanceSpecification RhelWithHa = new("RHEL with HA");

    public static readonly InstancePlatformReservationFleetInstanceSpecification RhelWithHaAndSqlServerStandard = new(
        "RHEL with HA and SQL Server Standard");

    public static readonly InstancePlatformReservationFleetInstanceSpecification RhelWithHaAndSqlServerEnterprise = new(
        "RHEL with HA and SQL Server Enterprise");

    public static readonly InstancePlatformReservationFleetInstanceSpecification UbuntuPro = new("Ubuntu Pro");

    public TResult Match<TResult>(Func<TResult> onLinuxUnix,
        Func<TResult> onRedHatEnterpriseLinux,
        Func<TResult> onSuseLinux,
        Func<TResult> onWindows,
        Func<TResult> onWindowsWithSqlServer,
        Func<TResult> onWindowsWithSqlServerEnterprise,
        Func<TResult> onWindowsWithSqlServerStandard,
        Func<TResult> onWindowsWithSqlServerWeb,
        Func<TResult> onLinuxWithSqlServerStandard,
        Func<TResult> onLinuxWithSqlServerWeb,
        Func<TResult> onLinuxWithSqlServerEnterprise,
        Func<TResult> onRhelWithSqlServerStandard,
        Func<TResult> onRhelWithSqlServerEnterprise,
        Func<TResult> onRhelWithSqlServerWeb,
        Func<TResult> onRhelWithHa,
        Func<TResult> onRhelWithHaAndSqlServerStandard,
        Func<TResult> onRhelWithHaAndSqlServerEnterprise,
        Func<TResult> onUbuntuPro,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == LinuxUnix => onLinuxUnix(),
            _ when this == RedHatEnterpriseLinux => onRedHatEnterpriseLinux(),
            _ when this == SuseLinux => onSuseLinux(),
            _ when this == Windows => onWindows(),
            _ when this == WindowsWithSqlServer => onWindowsWithSqlServer(),
            _ when this == WindowsWithSqlServerEnterprise => onWindowsWithSqlServerEnterprise(),
            _ when this == WindowsWithSqlServerStandard => onWindowsWithSqlServerStandard(),
            _ when this == WindowsWithSqlServerWeb => onWindowsWithSqlServerWeb(),
            _ when this == LinuxWithSqlServerStandard => onLinuxWithSqlServerStandard(),
            _ when this == LinuxWithSqlServerWeb => onLinuxWithSqlServerWeb(),
            _ when this == LinuxWithSqlServerEnterprise => onLinuxWithSqlServerEnterprise(),
            _ when this == RhelWithSqlServerStandard => onRhelWithSqlServerStandard(),
            _ when this == RhelWithSqlServerEnterprise => onRhelWithSqlServerEnterprise(),
            _ when this == RhelWithSqlServerWeb => onRhelWithSqlServerWeb(),
            _ when this == RhelWithHa => onRhelWithHa(),
            _ when this == RhelWithHaAndSqlServerStandard => onRhelWithHaAndSqlServerStandard(),
            _ when this == RhelWithHaAndSqlServerEnterprise => onRhelWithHaAndSqlServerEnterprise(),
            _ when this == UbuntuPro => onUbuntuPro(),
            _ => otherwise(Value)
        };

    public void Match(Action onLinuxUnix,
        Action onRedHatEnterpriseLinux,
        Action onSuseLinux,
        Action onWindows,
        Action onWindowsWithSqlServer,
        Action onWindowsWithSqlServerEnterprise,
        Action onWindowsWithSqlServerStandard,
        Action onWindowsWithSqlServerWeb,
        Action onLinuxWithSqlServerStandard,
        Action onLinuxWithSqlServerWeb,
        Action onLinuxWithSqlServerEnterprise,
        Action onRhelWithSqlServerStandard,
        Action onRhelWithSqlServerEnterprise,
        Action onRhelWithSqlServerWeb,
        Action onRhelWithHa,
        Action onRhelWithHaAndSqlServerStandard,
        Action onRhelWithHaAndSqlServerEnterprise,
        Action onUbuntuPro,
        Action<string> otherwise)
    {
        if (this == LinuxUnix) onLinuxUnix();
        else if (this == RedHatEnterpriseLinux) onRedHatEnterpriseLinux();
        else if (this == SuseLinux) onSuseLinux();
        else if (this == Windows) onWindows();
        else if (this == WindowsWithSqlServer) onWindowsWithSqlServer();
        else if (this == WindowsWithSqlServerEnterprise) onWindowsWithSqlServerEnterprise();
        else if (this == WindowsWithSqlServerStandard) onWindowsWithSqlServerStandard();
        else if (this == WindowsWithSqlServerWeb) onWindowsWithSqlServerWeb();
        else if (this == LinuxWithSqlServerStandard) onLinuxWithSqlServerStandard();
        else if (this == LinuxWithSqlServerWeb) onLinuxWithSqlServerWeb();
        else if (this == LinuxWithSqlServerEnterprise) onLinuxWithSqlServerEnterprise();
        else if (this == RhelWithSqlServerStandard) onRhelWithSqlServerStandard();
        else if (this == RhelWithSqlServerEnterprise) onRhelWithSqlServerEnterprise();
        else if (this == RhelWithSqlServerWeb) onRhelWithSqlServerWeb();
        else if (this == RhelWithHa) onRhelWithHa();
        else if (this == RhelWithHaAndSqlServerStandard) onRhelWithHaAndSqlServerStandard();
        else if (this == RhelWithHaAndSqlServerEnterprise) onRhelWithHaAndSqlServerEnterprise();
        else if (this == UbuntuPro) onUbuntuPro();
        else otherwise(Value);
    }
}
