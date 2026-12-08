using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Enum;

namespace AmazonEc2.Models.Enums;

/// <summary>
/// The error code.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<CodeAmazonElasticComputeCloudLaunchTemplateVersionApi>))]
public sealed class CodeAmazonElasticComputeCloudLaunchTemplateVersionApi : OpenStringEnum<CodeAmazonElasticComputeCloudLaunchTemplateVersionApi>
{
    private CodeAmazonElasticComputeCloudLaunchTemplateVersionApi(string value) : base(value)
    {
    }

    public static readonly CodeAmazonElasticComputeCloudLaunchTemplateVersionApi LaunchTemplateIdDoesNotExist = new(
        "launchTemplateIdDoesNotExist");

    public static readonly CodeAmazonElasticComputeCloudLaunchTemplateVersionApi LaunchTemplateIdMalformed = new(
        "launchTemplateIdMalformed");

    public static readonly CodeAmazonElasticComputeCloudLaunchTemplateVersionApi LaunchTemplateNameDoesNotExist = new(
        "launchTemplateNameDoesNotExist");

    public static readonly CodeAmazonElasticComputeCloudLaunchTemplateVersionApi LaunchTemplateNameMalformed = new(
        "launchTemplateNameMalformed");

    public static readonly CodeAmazonElasticComputeCloudLaunchTemplateVersionApi LaunchTemplateVersionDoesNotExist = new(
        "launchTemplateVersionDoesNotExist");

    public static readonly CodeAmazonElasticComputeCloudLaunchTemplateVersionApi UnexpectedError = new(
        "unexpectedError");

    public TResult Match<TResult>(Func<TResult> onLaunchTemplateIdDoesNotExist,
        Func<TResult> onLaunchTemplateIdMalformed,
        Func<TResult> onLaunchTemplateNameDoesNotExist,
        Func<TResult> onLaunchTemplateNameMalformed,
        Func<TResult> onLaunchTemplateVersionDoesNotExist,
        Func<TResult> onUnexpectedError,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == LaunchTemplateIdDoesNotExist => onLaunchTemplateIdDoesNotExist(),
            _ when this == LaunchTemplateIdMalformed => onLaunchTemplateIdMalformed(),
            _ when this == LaunchTemplateNameDoesNotExist => onLaunchTemplateNameDoesNotExist(),
            _ when this == LaunchTemplateNameMalformed => onLaunchTemplateNameMalformed(),
            _ when this == LaunchTemplateVersionDoesNotExist => onLaunchTemplateVersionDoesNotExist(),
            _ when this == UnexpectedError => onUnexpectedError(),
            _ => otherwise(Value)
        };

    public void Match(Action onLaunchTemplateIdDoesNotExist,
        Action onLaunchTemplateIdMalformed,
        Action onLaunchTemplateNameDoesNotExist,
        Action onLaunchTemplateNameMalformed,
        Action onLaunchTemplateVersionDoesNotExist,
        Action onUnexpectedError,
        Action<string> otherwise)
    {
        if (this == LaunchTemplateIdDoesNotExist) onLaunchTemplateIdDoesNotExist();
        else if (this == LaunchTemplateIdMalformed) onLaunchTemplateIdMalformed();
        else if (this == LaunchTemplateNameDoesNotExist) onLaunchTemplateNameDoesNotExist();
        else if (this == LaunchTemplateNameMalformed) onLaunchTemplateNameMalformed();
        else if (this == LaunchTemplateVersionDoesNotExist) onLaunchTemplateVersionDoesNotExist();
        else if (this == UnexpectedError) onUnexpectedError();
        else otherwise(Value);
    }
}
