<!-- Generated file — do not edit; regenerated with the SDK. -->

# IpamExternalResourceVerificationTokenApi — operations

Accessor: `client.IpamExternalResourceVerificationTokenApi` · Source: `src/AmazonEc2/Api/IpamExternalResourceVerificationTokenApi.cs` · 3 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateIpamExternalResourceVerificationToken

- **Auth**: `options.Sigv4`
- **Signature**: `CreateIpamExternalResourceVerificationToken(CreateIpamExternalResourceVerificationTokenOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `CreateIpamExternalResourceVerificationTokenOperationRequest` | `src/AmazonEc2/Requests/IpamExternalResourceVerificationTokenApi/CreateIpamExternalResourceVerificationTokenOperationRequest.cs` |
| `ActionCreateIpamExternalResourceVerificationTokenRequest` | `src/AmazonEc2/Models/ActionCreateIpamExternalResourceVerificationTokenRequest.cs` |

### DeleteIpamExternalResourceVerificationToken

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteIpamExternalResourceVerificationToken(DeleteIpamExternalResourceVerificationTokenOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `DeleteIpamExternalResourceVerificationTokenOperationRequest` | `src/AmazonEc2/Requests/IpamExternalResourceVerificationTokenApi/DeleteIpamExternalResourceVerificationTokenOperationRequest.cs` |
| `ActionDeleteIpamExternalResourceVerificationTokenRequest` | `src/AmazonEc2/Models/ActionDeleteIpamExternalResourceVerificationTokenRequest.cs` |

### DescribeIpamExternalResourceVerificationTokens

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeIpamExternalResourceVerificationTokens(DescribeIpamExternalResourceVerificationTokensOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `DescribeIpamExternalResourceVerificationTokensOperationRequest` | `src/AmazonEc2/Requests/IpamExternalResourceVerificationTokenApi/DescribeIpamExternalResourceVerificationTokensOperationRequest.cs` |
| `ActionDescribeIpamExternalResourceVerificationTokensRequest` | `src/AmazonEc2/Models/ActionDescribeIpamExternalResourceVerificationTokensRequest.cs` |

