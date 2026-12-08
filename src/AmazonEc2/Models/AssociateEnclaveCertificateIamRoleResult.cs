using System.Text.Json.Serialization;
using AmazonEc2.Core.Models;

namespace AmazonEc2.Models;

public record AssociateEnclaveCertificateIamRoleResult
{
    /// <summary>
    /// The name of the Amazon S3 bucket to which the certificate was uploaded.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CertificateS3BucketName")]
    public string? CertificateS3BucketName { get; init; }

    /// <summary>
    /// The Amazon S3 object key where the certificate, certificate chain, and encrypted private key bundle are stored. The object key is formatted as follows: role_arn/certificate_arn.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CertificateS3ObjectKey")]
    public string? CertificateS3ObjectKey { get; init; }

    /// <summary>
    /// The ID of the KMS key used to encrypt the private key of the certificate.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EncryptionKmsKeyId")]
    public string? EncryptionKmsKeyId { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
