using System.Threading;
using System.Threading.Tasks;
using AmazonEc2.Core.Models;

namespace AmazonEc2.Core.ErrorResponse;

internal interface IErrorResponse<TError>
{
    Task<TError> Map(ResponseContext context, CancellationToken cancellationToken);
}
