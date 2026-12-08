<!-- Generated file — do not edit; regenerated with the SDK. -->

# IpamPolicyApi — operations

Accessor: `client.IpamPolicyApi` · Source: `src/AmazonEc2/Api/IpamPolicyApi.cs` · 5 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateIpamPolicy

- **Auth**: `options.Sigv4`
- **Signature**: `CreateIpamPolicy(CreateIpamPolicyOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `CreateIpamPolicyOperationRequest` | `src/AmazonEc2/Requests/IpamPolicyApi/CreateIpamPolicyOperationRequest.cs` |
| `ActionCreateIpamPolicyRequest` | `src/AmazonEc2/Models/ActionCreateIpamPolicyRequest.cs` |

### DeleteIpamPolicy

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteIpamPolicy(DeleteIpamPolicyOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `DeleteIpamPolicyOperationRequest` | `src/AmazonEc2/Requests/IpamPolicyApi/DeleteIpamPolicyOperationRequest.cs` |
| `ActionDeleteIpamPolicyRequest` | `src/AmazonEc2/Models/ActionDeleteIpamPolicyRequest.cs` |

### DescribeIpamPolicies

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeIpamPolicies(DescribeIpamPoliciesOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `DescribeIpamPoliciesOperationRequest` | `src/AmazonEc2/Requests/IpamPolicyApi/DescribeIpamPoliciesOperationRequest.cs` |
| `ActionDescribeIpamPoliciesRequest` | `src/AmazonEc2/Models/ActionDescribeIpamPoliciesRequest.cs` |

### DisableIpamPolicy

- **Auth**: `options.Sigv4`
- **Signature**: `DisableIpamPolicy(DisableIpamPolicyOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `DisableIpamPolicyOperationRequest` | `src/AmazonEc2/Requests/IpamPolicyApi/DisableIpamPolicyOperationRequest.cs` |
| `ActionDisableIpamPolicyRequest` | `src/AmazonEc2/Models/ActionDisableIpamPolicyRequest.cs` |

### EnableIpamPolicy

- **Auth**: `options.Sigv4`
- **Signature**: `EnableIpamPolicy(EnableIpamPolicyOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `EnableIpamPolicyOperationRequest` | `src/AmazonEc2/Requests/IpamPolicyApi/EnableIpamPolicyOperationRequest.cs` |
| `ActionEnableIpamPolicyRequest` | `src/AmazonEc2/Models/ActionEnableIpamPolicyRequest.cs` |

