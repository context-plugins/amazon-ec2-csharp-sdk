<!-- Generated file — do not edit; regenerated with the SDK. -->

# InstanceAttributeApi — operations

Accessor: `client.InstanceAttributeApi` · Source: `src/AmazonEc2/Api/InstanceAttributeApi.cs` · 3 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### DescribeInstanceAttribute

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeInstanceAttribute(DescribeInstanceAttributeOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `DescribeInstanceAttributeOperationRequest` | `src/AmazonEc2/Requests/InstanceAttributeApi/DescribeInstanceAttributeOperationRequest.cs` |
| `ActionDescribeInstanceAttributeRequest` | `src/AmazonEc2/Models/ActionDescribeInstanceAttributeRequest.cs` |

### ModifyInstanceAttribute

- **Auth**: `options.Sigv4`
- **Signature**: `ModifyInstanceAttribute(ModifyInstanceAttributeOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `ModifyInstanceAttributeOperationRequest` | `src/AmazonEc2/Requests/InstanceAttributeApi/ModifyInstanceAttributeOperationRequest.cs` |
| `ActionModifyInstanceAttributeRequest` | `src/AmazonEc2/Models/ActionModifyInstanceAttributeRequest.cs` |

### ResetInstanceAttribute

- **Auth**: `options.Sigv4`
- **Signature**: `ResetInstanceAttribute(ResetInstanceAttributeOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `ResetInstanceAttributeOperationRequest` | `src/AmazonEc2/Requests/InstanceAttributeApi/ResetInstanceAttributeOperationRequest.cs` |
| `ActionResetInstanceAttributeRequest` | `src/AmazonEc2/Models/ActionResetInstanceAttributeRequest.cs` |

