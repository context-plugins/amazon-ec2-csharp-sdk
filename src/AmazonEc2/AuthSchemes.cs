using AmazonEc2.Core;
using AmazonEc2.Core.Authentication;
using AmazonEc2.Core.Authentication.ApiKey;

namespace AmazonEc2;

internal sealed class AuthSchemes
{
    public IAuthScheme Sigv4 { get; }

    public AuthSchemes(AmazonEc2ClientOptions options)
    {
        Sigv4 =
            ApiKeyHeaderScheme.Create(
                "Sigv4",
                "Authorization",
                options.Sigv4Provider,
                options.Sigv4 ?? EnvironmentVariables.Get("AMAZON_EC2_SIGV4"));
    }
}
