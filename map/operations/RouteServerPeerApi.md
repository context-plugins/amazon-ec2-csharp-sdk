<!-- Generated file — do not edit; regenerated with the SDK. -->

# RouteServerPeerApi — operations

Accessor: `client.RouteServerPeerApi` · Source: `src/AmazonEc2/Api/RouteServerPeerApi.cs` · 3 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateRouteServerPeer

- **Auth**: `options.Sigv4`
- **Signature**: `CreateRouteServerPeer(CreateRouteServerPeerOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `CreateRouteServerPeerOperationRequest` | `src/AmazonEc2/Requests/RouteServerPeerApi/CreateRouteServerPeerOperationRequest.cs` |
| `ActionCreateRouteServerPeerRequest` | `src/AmazonEc2/Models/ActionCreateRouteServerPeerRequest.cs` |

### DeleteRouteServerPeer

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteRouteServerPeer(DeleteRouteServerPeerOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `DeleteRouteServerPeerOperationRequest` | `src/AmazonEc2/Requests/RouteServerPeerApi/DeleteRouteServerPeerOperationRequest.cs` |
| `ActionDeleteRouteServerPeerRequest` | `src/AmazonEc2/Models/ActionDeleteRouteServerPeerRequest.cs` |

### DescribeRouteServerPeers

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeRouteServerPeers(DescribeRouteServerPeersOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `DescribeRouteServerPeersOperationRequest` | `src/AmazonEc2/Requests/RouteServerPeerApi/DescribeRouteServerPeersOperationRequest.cs` |
| `ActionDescribeRouteServerPeersRequest` | `src/AmazonEc2/Models/ActionDescribeRouteServerPeersRequest.cs` |

