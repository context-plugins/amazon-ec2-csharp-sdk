<!-- Generated file — do not edit; regenerated with the SDK. -->

# VpnConcentratorApi — operations

Accessor: `client.VpnConcentratorApi` · Source: `src/AmazonEc2/Api/VpnConcentratorApi.cs` · 3 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateVpnConcentrator

- **Auth**: `options.Sigv4`
- **Signature**: `CreateVpnConcentrator(CreateVpnConcentratorOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `CreateVpnConcentratorOperationRequest` | `src/AmazonEc2/Requests/VpnConcentratorApi/CreateVpnConcentratorOperationRequest.cs` |
| `ActionCreateVpnConcentratorRequest` | `src/AmazonEc2/Models/ActionCreateVpnConcentratorRequest.cs` |

### DeleteVpnConcentrator

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteVpnConcentrator(DeleteVpnConcentratorOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `DeleteVpnConcentratorOperationRequest` | `src/AmazonEc2/Requests/VpnConcentratorApi/DeleteVpnConcentratorOperationRequest.cs` |
| `ActionDeleteVpnConcentratorRequest` | `src/AmazonEc2/Models/ActionDeleteVpnConcentratorRequest.cs` |

### DescribeVpnConcentrators

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeVpnConcentrators(DescribeVpnConcentratorsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `DescribeVpnConcentratorsOperationRequest` | `src/AmazonEc2/Requests/VpnConcentratorApi/DescribeVpnConcentratorsOperationRequest.cs` |
| `ActionDescribeVpnConcentratorsRequest` | `src/AmazonEc2/Models/ActionDescribeVpnConcentratorsRequest.cs` |

