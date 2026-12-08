<!-- Generated file — do not edit; regenerated with the SDK. -->

# VpcEncryptionControlApi — operations

Accessor: `client.VpcEncryptionControlApi` · Source: `src/AmazonEc2/Api/VpcEncryptionControlApi.cs` · 4 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateVpcEncryptionControl

- **Auth**: `options.Sigv4`
- **Signature**: `CreateVpcEncryptionControl(CreateVpcEncryptionControlOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `CreateVpcEncryptionControlOperationRequest` | `src/AmazonEc2/Requests/VpcEncryptionControlApi/CreateVpcEncryptionControlOperationRequest.cs` |
| `ActionCreateVpcEncryptionControlRequest` | `src/AmazonEc2/Models/ActionCreateVpcEncryptionControlRequest.cs` |

### DeleteVpcEncryptionControl

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteVpcEncryptionControl(DeleteVpcEncryptionControlOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `DeleteVpcEncryptionControlOperationRequest` | `src/AmazonEc2/Requests/VpcEncryptionControlApi/DeleteVpcEncryptionControlOperationRequest.cs` |
| `ActionDeleteVpcEncryptionControlRequest` | `src/AmazonEc2/Models/ActionDeleteVpcEncryptionControlRequest.cs` |

### DescribeVpcEncryptionControls

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeVpcEncryptionControls(DescribeVpcEncryptionControlsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `DescribeVpcEncryptionControlsOperationRequest` | `src/AmazonEc2/Requests/VpcEncryptionControlApi/DescribeVpcEncryptionControlsOperationRequest.cs` |
| `ActionDescribeVpcEncryptionControlsRequest` | `src/AmazonEc2/Models/ActionDescribeVpcEncryptionControlsRequest.cs` |

### ModifyVpcEncryptionControl

- **Auth**: `options.Sigv4`
- **Signature**: `ModifyVpcEncryptionControl(ModifyVpcEncryptionControlOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `ModifyVpcEncryptionControlOperationRequest` | `src/AmazonEc2/Requests/VpcEncryptionControlApi/ModifyVpcEncryptionControlOperationRequest.cs` |
| `ActionModifyVpcEncryptionControlRequest` | `src/AmazonEc2/Models/ActionModifyVpcEncryptionControlRequest.cs` |

