<!-- Generated file — do not edit; regenerated with the SDK. -->

# NetworkInterfaceAttribute — operations

Accessor: `client.NetworkInterfaceAttribute` · Source: `src/AmazonEc2/Api/NetworkInterfaceAttribute.cs` · 3 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### DescribeNetworkInterfaceAttribute

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeNetworkInterfaceAttribute(DescribeNetworkInterfaceAttributeOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `DescribeNetworkInterfaceAttributeOperationRequest` | `src/AmazonEc2/Requests/NetworkInterfaceAttribute/DescribeNetworkInterfaceAttributeOperationRequest.cs` |
| `ActionDescribeNetworkInterfaceAttributeRequest` | `src/AmazonEc2/Models/ActionDescribeNetworkInterfaceAttributeRequest.cs` |

### ModifyNetworkInterfaceAttribute

- **Auth**: `options.Sigv4`
- **Signature**: `ModifyNetworkInterfaceAttribute(ModifyNetworkInterfaceAttributeOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `ModifyNetworkInterfaceAttributeOperationRequest` | `src/AmazonEc2/Requests/NetworkInterfaceAttribute/ModifyNetworkInterfaceAttributeOperationRequest.cs` |
| `ActionModifyNetworkInterfaceAttributeRequest` | `src/AmazonEc2/Models/ActionModifyNetworkInterfaceAttributeRequest.cs` |

### ResetNetworkInterfaceAttribute

- **Auth**: `options.Sigv4`
- **Signature**: `ResetNetworkInterfaceAttribute(ResetNetworkInterfaceAttributeOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `ResetNetworkInterfaceAttributeOperationRequest` | `src/AmazonEc2/Requests/NetworkInterfaceAttribute/ResetNetworkInterfaceAttributeOperationRequest.cs` |
| `ActionResetNetworkInterfaceAttributeRequest` | `src/AmazonEc2/Models/ActionResetNetworkInterfaceAttributeRequest.cs` |

