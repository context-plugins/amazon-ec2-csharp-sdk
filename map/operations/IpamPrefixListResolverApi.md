<!-- Generated file — do not edit; regenerated with the SDK. -->

# IpamPrefixListResolverApi — operations

Accessor: `client.IpamPrefixListResolverApi` · Source: `src/AmazonEc2/Api/IpamPrefixListResolverApi.cs` · 4 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateIpamPrefixListResolver

- **Auth**: `options.Sigv4`
- **Signature**: `CreateIpamPrefixListResolver(CreateIpamPrefixListResolverOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `CreateIpamPrefixListResolverOperationRequest` | `src/AmazonEc2/Requests/IpamPrefixListResolverApi/CreateIpamPrefixListResolverOperationRequest.cs` |
| `ActionCreateIpamPrefixListResolverRequest` | `src/AmazonEc2/Models/ActionCreateIpamPrefixListResolverRequest.cs` |

### DeleteIpamPrefixListResolver

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteIpamPrefixListResolver(DeleteIpamPrefixListResolverOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `DeleteIpamPrefixListResolverOperationRequest` | `src/AmazonEc2/Requests/IpamPrefixListResolverApi/DeleteIpamPrefixListResolverOperationRequest.cs` |
| `ActionDeleteIpamPrefixListResolverRequest` | `src/AmazonEc2/Models/ActionDeleteIpamPrefixListResolverRequest.cs` |

### DescribeIpamPrefixListResolvers

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeIpamPrefixListResolvers(DescribeIpamPrefixListResolversOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `DescribeIpamPrefixListResolversOperationRequest` | `src/AmazonEc2/Requests/IpamPrefixListResolverApi/DescribeIpamPrefixListResolversOperationRequest.cs` |
| `ActionDescribeIpamPrefixListResolversRequest` | `src/AmazonEc2/Models/ActionDescribeIpamPrefixListResolversRequest.cs` |

### ModifyIpamPrefixListResolver

- **Auth**: `options.Sigv4`
- **Signature**: `ModifyIpamPrefixListResolver(ModifyIpamPrefixListResolverOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `ModifyIpamPrefixListResolverOperationRequest` | `src/AmazonEc2/Requests/IpamPrefixListResolverApi/ModifyIpamPrefixListResolverOperationRequest.cs` |
| `ActionModifyIpamPrefixListResolverRequest` | `src/AmazonEc2/Models/ActionModifyIpamPrefixListResolverRequest.cs` |

