<!-- Generated file — do not edit; regenerated with the SDK. -->

# DhcpOption — operations

Accessor: `client.DhcpOption` · Source: `src/AmazonEc2/Api/DhcpOption.cs` · 4 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### AssociateDhcpOptions

- **Auth**: `options.Sigv4`
- **Signature**: `AssociateDhcpOptions(AssociateDhcpOptionsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `AssociateDhcpOptionsOperationRequest` | `src/AmazonEc2/Requests/DhcpOption/AssociateDhcpOptionsOperationRequest.cs` |
| `ActionAssociateDhcpOptionsRequest` | `src/AmazonEc2/Models/ActionAssociateDhcpOptionsRequest.cs` |

### CreateDhcpOptions

- **Auth**: `options.Sigv4`
- **Signature**: `CreateDhcpOptions(CreateDhcpOptionsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `CreateDhcpOptionsOperationRequest` | `src/AmazonEc2/Requests/DhcpOption/CreateDhcpOptionsOperationRequest.cs` |
| `ActionCreateDhcpOptionsRequest` | `src/AmazonEc2/Models/ActionCreateDhcpOptionsRequest.cs` |

### DeleteDhcpOptions

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteDhcpOptions(DeleteDhcpOptionsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `DeleteDhcpOptionsOperationRequest` | `src/AmazonEc2/Requests/DhcpOption/DeleteDhcpOptionsOperationRequest.cs` |
| `ActionDeleteDhcpOptionsRequest` | `src/AmazonEc2/Models/ActionDeleteDhcpOptionsRequest.cs` |

### DescribeDhcpOptions

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeDhcpOptions(DescribeDhcpOptionsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `DescribeDhcpOptionsOperationRequest` | `src/AmazonEc2/Requests/DhcpOption/DescribeDhcpOptionsOperationRequest.cs` |
| `ActionDescribeDhcpOptionsRequest` | `src/AmazonEc2/Models/ActionDescribeDhcpOptionsRequest.cs` |

