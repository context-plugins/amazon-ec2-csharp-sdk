<!-- Generated file — do not edit; regenerated with the SDK. -->

# VpcBlockPublicAccessExclusionApi — operations

Accessor: `client.VpcBlockPublicAccessExclusionApi` · Source: `src/AmazonEc2/Api/VpcBlockPublicAccessExclusionApi.cs` · 4 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateVpcBlockPublicAccessExclusion

- **Auth**: `options.Sigv4`
- **Signature**: `CreateVpcBlockPublicAccessExclusion(CreateVpcBlockPublicAccessExclusionOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `CreateVpcBlockPublicAccessExclusionOperationRequest` | `src/AmazonEc2/Requests/VpcBlockPublicAccessExclusionApi/CreateVpcBlockPublicAccessExclusionOperationRequest.cs` |
| `ActionCreateVpcBlockPublicAccessExclusionRequest` | `src/AmazonEc2/Models/ActionCreateVpcBlockPublicAccessExclusionRequest.cs` |

### DeleteVpcBlockPublicAccessExclusion

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteVpcBlockPublicAccessExclusion(DeleteVpcBlockPublicAccessExclusionOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `DeleteVpcBlockPublicAccessExclusionOperationRequest` | `src/AmazonEc2/Requests/VpcBlockPublicAccessExclusionApi/DeleteVpcBlockPublicAccessExclusionOperationRequest.cs` |
| `ActionDeleteVpcBlockPublicAccessExclusionRequest` | `src/AmazonEc2/Models/ActionDeleteVpcBlockPublicAccessExclusionRequest.cs` |

### DescribeVpcBlockPublicAccessExclusions

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeVpcBlockPublicAccessExclusions(DescribeVpcBlockPublicAccessExclusionsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `DescribeVpcBlockPublicAccessExclusionsOperationRequest` | `src/AmazonEc2/Requests/VpcBlockPublicAccessExclusionApi/DescribeVpcBlockPublicAccessExclusionsOperationRequest.cs` |
| `ActionDescribeVpcBlockPublicAccessExclusionsRequest` | `src/AmazonEc2/Models/ActionDescribeVpcBlockPublicAccessExclusionsRequest.cs` |

### ModifyVpcBlockPublicAccessExclusion

- **Auth**: `options.Sigv4`
- **Signature**: `ModifyVpcBlockPublicAccessExclusion(ModifyVpcBlockPublicAccessExclusionOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `ModifyVpcBlockPublicAccessExclusionOperationRequest` | `src/AmazonEc2/Requests/VpcBlockPublicAccessExclusionApi/ModifyVpcBlockPublicAccessExclusionOperationRequest.cs` |
| `ActionModifyVpcBlockPublicAccessExclusionRequest` | `src/AmazonEc2/Models/ActionModifyVpcBlockPublicAccessExclusionRequest.cs` |

