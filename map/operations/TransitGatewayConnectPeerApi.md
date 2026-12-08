<!-- Generated file — do not edit; regenerated with the SDK. -->

# TransitGatewayConnectPeerApi — operations

Accessor: `client.TransitGatewayConnectPeerApi` · Source: `src/AmazonEc2/Api/TransitGatewayConnectPeerApi.cs` · 3 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateTransitGatewayConnectPeer

- **Auth**: `options.Sigv4`
- **Signature**: `CreateTransitGatewayConnectPeer(CreateTransitGatewayConnectPeerOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `CreateTransitGatewayConnectPeerOperationRequest` | `src/AmazonEc2/Requests/TransitGatewayConnectPeerApi/CreateTransitGatewayConnectPeerOperationRequest.cs` |
| `ActionCreateTransitGatewayConnectPeerRequest` | `src/AmazonEc2/Models/ActionCreateTransitGatewayConnectPeerRequest.cs` |

### DeleteTransitGatewayConnectPeer

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteTransitGatewayConnectPeer(DeleteTransitGatewayConnectPeerOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `DeleteTransitGatewayConnectPeerOperationRequest` | `src/AmazonEc2/Requests/TransitGatewayConnectPeerApi/DeleteTransitGatewayConnectPeerOperationRequest.cs` |
| `ActionDeleteTransitGatewayConnectPeerRequest` | `src/AmazonEc2/Models/ActionDeleteTransitGatewayConnectPeerRequest.cs` |

### DescribeTransitGatewayConnectPeers

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeTransitGatewayConnectPeers(DescribeTransitGatewayConnectPeersOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `DescribeTransitGatewayConnectPeersOperationRequest` | `src/AmazonEc2/Requests/TransitGatewayConnectPeerApi/DescribeTransitGatewayConnectPeersOperationRequest.cs` |
| `ActionDescribeTransitGatewayConnectPeersRequest` | `src/AmazonEc2/Models/ActionDescribeTransitGatewayConnectPeersRequest.cs` |

