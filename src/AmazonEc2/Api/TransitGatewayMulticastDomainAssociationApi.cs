using System;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using AmazonEc2.Core;
using AmazonEc2.Core.ErrorResponse;
using AmazonEc2.Core.Exceptions;
using AmazonEc2.Core.Models;
using AmazonEc2.Core.Request;
using AmazonEc2.Core.Response;
using AmazonEc2.Requests.TransitGatewayMulticastDomainAssociationApi;

namespace AmazonEc2.Api;

public sealed class TransitGatewayMulticastDomainAssociationApi
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal TransitGatewayMulticastDomainAssociationApi(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Accept Transit Gateway Multicast Domain Associations
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="RawError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Accepts a request to associate subnets with a transit gateway multicast domain.
    /// </remarks>
    public Task AcceptTransitGatewayMulticastDomainAssociations(AcceptTransitGatewayMulticastDomainAssociationsOperationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/?Action=AcceptTransitGatewayMulticastDomainAssociations"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            FormUrlEncodedRequest.Create(new Param("body", request.Body)),
            VoidResponse.Instance,
            RawErrorResponse.Instance,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Transit Gateway Multicast Domain Associations
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="RawError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Gets information about the associations for the transit gateway multicast domain.
    /// </remarks>
    public Task GetTransitGatewayMulticastDomainAssociations(GetTransitGatewayMulticastDomainAssociationsOperationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/?Action=GetTransitGatewayMulticastDomainAssociations"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            FormUrlEncodedRequest.Create(new Param("body", request.Body)),
            VoidResponse.Instance,
            RawErrorResponse.Instance,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Reject Transit Gateway Multicast Domain Associations
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="RawError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Rejects a request to associate cross-account subnets with a transit gateway multicast domain.
    /// </remarks>
    public Task RejectTransitGatewayMulticastDomainAssociations(RejectTransitGatewayMulticastDomainAssociationsOperationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/?Action=RejectTransitGatewayMulticastDomainAssociations"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            FormUrlEncodedRequest.Create(new Param("body", request.Body)),
            VoidResponse.Instance,
            RawErrorResponse.Instance,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);
}
