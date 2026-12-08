using System.Net.Http;

namespace AmazonEc2.Core.Request;

internal interface IRequest
{
    HttpContent? Get();

    bool CanRetry { get; }
}
