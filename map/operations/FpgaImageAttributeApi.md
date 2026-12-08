<!-- Generated file — do not edit; regenerated with the SDK. -->

# FpgaImageAttributeApi — operations

Accessor: `client.FpgaImageAttributeApi` · Source: `src/AmazonEc2/Api/FpgaImageAttributeApi.cs` · 3 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### DescribeFpgaImageAttribute

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeFpgaImageAttribute(DescribeFpgaImageAttributeOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `DescribeFpgaImageAttributeOperationRequest` | `src/AmazonEc2/Requests/FpgaImageAttributeApi/DescribeFpgaImageAttributeOperationRequest.cs` |
| `ActionDescribeFpgaImageAttributeRequest` | `src/AmazonEc2/Models/ActionDescribeFpgaImageAttributeRequest.cs` |

### ModifyFpgaImageAttribute

- **Auth**: `options.Sigv4`
- **Signature**: `ModifyFpgaImageAttribute(ModifyFpgaImageAttributeOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `ModifyFpgaImageAttributeOperationRequest` | `src/AmazonEc2/Requests/FpgaImageAttributeApi/ModifyFpgaImageAttributeOperationRequest.cs` |
| `ActionModifyFpgaImageAttributeRequest` | `src/AmazonEc2/Models/ActionModifyFpgaImageAttributeRequest.cs` |

### ResetFpgaImageAttribute

- **Auth**: `options.Sigv4`
- **Signature**: `ResetFpgaImageAttribute(ResetFpgaImageAttributeOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `ResetFpgaImageAttributeOperationRequest` | `src/AmazonEc2/Requests/FpgaImageAttributeApi/ResetFpgaImageAttributeOperationRequest.cs` |
| `ActionResetFpgaImageAttributeRequest` | `src/AmazonEc2/Models/ActionResetFpgaImageAttributeRequest.cs` |

