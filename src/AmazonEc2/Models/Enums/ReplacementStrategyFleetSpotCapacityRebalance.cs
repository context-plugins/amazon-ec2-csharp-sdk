using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Enum;

namespace AmazonEc2.Models.Enums;

/// <summary>
/// The replacement strategy to use. Only available for fleets of type maintain. launch - EC2 Fleet launches a new replacement Spot Instance when a rebalance notification is emitted for an existing Spot Instance in the fleet. EC2 Fleet does not terminate the instances that receive a rebalance notification. You can terminate the old instances, or you can leave them running. You are charged for all instances while they are running. launch-before-terminate - EC2 Fleet launches a new replacement Spot Instance when a rebalance notification is emitted for an existing Spot Instance in the fleet, and then
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ReplacementStrategyFleetSpotCapacityRebalance>))]
public sealed class ReplacementStrategyFleetSpotCapacityRebalance : OpenStringEnum<ReplacementStrategyFleetSpotCapacityRebalance>
{
    private ReplacementStrategyFleetSpotCapacityRebalance(string value) : base(value)
    {
    }

    public static readonly ReplacementStrategyFleetSpotCapacityRebalance Launch = new("launch");

    public static readonly ReplacementStrategyFleetSpotCapacityRebalance LaunchBeforeTerminate = new(
        "launch-before-terminate");

    public TResult Match<TResult>(Func<TResult> onLaunch,
        Func<TResult> onLaunchBeforeTerminate,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Launch => onLaunch(),
            _ when this == LaunchBeforeTerminate => onLaunchBeforeTerminate(),
            _ => otherwise(Value)
        };

    public void Match(Action onLaunch, Action onLaunchBeforeTerminate, Action<string> otherwise)
    {
        if (this == Launch) onLaunch();
        else if (this == LaunchBeforeTerminate) onLaunchBeforeTerminate();
        else otherwise(Value);
    }
}
