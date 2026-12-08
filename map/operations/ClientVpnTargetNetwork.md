<!-- Generated file — do not edit; regenerated with the SDK. -->

# ClientVpnTargetNetwork — operations

Accessor: `client.ClientVpnTargetNetwork` · Source: `src/AmazonEc2/Api/ClientVpnTargetNetwork.cs` · 3 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### AssociateClientVpnTargetNetwork

- **Auth**: `options.Sigv4`
- **Signature**: `AssociateClientVpnTargetNetwork(AssociateClientVpnTargetNetworkOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `AssociateClientVpnTargetNetworkOperationRequest` | `src/AmazonEc2/Requests/ClientVpnTargetNetwork/AssociateClientVpnTargetNetworkOperationRequest.cs` |
| `ActionAssociateClientVpnTargetNetworkRequest` | `src/AmazonEc2/Models/ActionAssociateClientVpnTargetNetworkRequest.cs` |

### DescribeClientVpnTargetNetworks

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeClientVpnTargetNetworks(DescribeClientVpnTargetNetworksOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `DescribeClientVpnTargetNetworksOperationRequest` | `src/AmazonEc2/Requests/ClientVpnTargetNetwork/DescribeClientVpnTargetNetworksOperationRequest.cs` |
| `ActionDescribeClientVpnTargetNetworksRequest` | `src/AmazonEc2/Models/ActionDescribeClientVpnTargetNetworksRequest.cs` |

### DisassociateClientVpnTargetNetwork

- **Auth**: `options.Sigv4`
- **Signature**: `DisassociateClientVpnTargetNetwork(DisassociateClientVpnTargetNetworkOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `DisassociateClientVpnTargetNetworkOperationRequest` | `src/AmazonEc2/Requests/ClientVpnTargetNetwork/DisassociateClientVpnTargetNetworkOperationRequest.cs` |
| `ActionDisassociateClientVpnTargetNetworkRequest` | `src/AmazonEc2/Models/ActionDisassociateClientVpnTargetNetworkRequest.cs` |

