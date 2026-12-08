<!-- Generated file — do not edit; regenerated with the SDK. -->

# SecondaryNetworkApi — operations

Accessor: `client.SecondaryNetworkApi` · Source: `src/AmazonEc2/Api/SecondaryNetworkApi.cs` · 3 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateSecondaryNetwork

- **Auth**: `options.Sigv4`
- **Signature**: `CreateSecondaryNetwork(CreateSecondaryNetworkOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `CreateSecondaryNetworkOperationRequest` | `src/AmazonEc2/Requests/SecondaryNetworkApi/CreateSecondaryNetworkOperationRequest.cs` |
| `ActionCreateSecondaryNetworkRequest` | `src/AmazonEc2/Models/ActionCreateSecondaryNetworkRequest.cs` |

### DeleteSecondaryNetwork

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteSecondaryNetwork(DeleteSecondaryNetworkOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `DeleteSecondaryNetworkOperationRequest` | `src/AmazonEc2/Requests/SecondaryNetworkApi/DeleteSecondaryNetworkOperationRequest.cs` |
| `ActionDeleteSecondaryNetworkRequest` | `src/AmazonEc2/Models/ActionDeleteSecondaryNetworkRequest.cs` |

### DescribeSecondaryNetworks

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeSecondaryNetworks(DescribeSecondaryNetworksOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `DescribeSecondaryNetworksOperationRequest` | `src/AmazonEc2/Requests/SecondaryNetworkApi/DescribeSecondaryNetworksOperationRequest.cs` |
| `ActionDescribeSecondaryNetworksRequest` | `src/AmazonEc2/Models/ActionDescribeSecondaryNetworksRequest.cs` |

