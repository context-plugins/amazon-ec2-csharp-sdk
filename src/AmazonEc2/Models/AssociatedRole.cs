using System.Text.Json.Serialization;
using AmazonEc2.Core.Models;

namespace AmazonEc2.Models;

public record AssociatedRole
{
    /// <summary>
    /// The ARN of the associated IAM role.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AssociatedRoleArn")]
    public string? AssociatedRoleArn { get; init; }

    /// <summary>
    /// The name of the Amazon S3 bucket in which the Amazon S3 object is stored.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CertificateS3BucketName")]
    public string? CertificateS3BucketName { get; init; }

    /// <summary>
    /// The key of the Amazon S3 object where the certificate, certificate chain, and encrypted private key bundle are stored. The object key is formatted as follows: role_arn/certificate_arn.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CertificateS3ObjectKey")]
    public string? CertificateS3ObjectKey { get; init; }

    /// <summary>
    /// The ID of the KMS key used to encrypt the private key.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EncryptionKmsKeyId")]
    public string? EncryptionKmsKeyId { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
