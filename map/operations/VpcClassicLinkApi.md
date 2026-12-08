<!-- Generated file — do not edit; regenerated with the SDK. -->

# VpcClassicLinkApi — operations

Accessor: `client.VpcClassicLinkApi` · Source: `src/AmazonEc2/Api/VpcClassicLinkApi.cs` · 3 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### DescribeVpcClassicLink

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeVpcClassicLink(DescribeVpcClassicLinkOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `DescribeVpcClassicLinkOperationRequest` | `src/AmazonEc2/Requests/VpcClassicLinkApi/DescribeVpcClassicLinkOperationRequest.cs` |
| `ActionDescribeVpcClassicLinkRequest` | `src/AmazonEc2/Models/ActionDescribeVpcClassicLinkRequest.cs` |

### DisableVpcClassicLink

- **Auth**: `options.Sigv4`
- **Signature**: `DisableVpcClassicLink(DisableVpcClassicLinkOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `DisableVpcClassicLinkOperationRequest` | `src/AmazonEc2/Requests/VpcClassicLinkApi/DisableVpcClassicLinkOperationRequest.cs` |
| `ActionDisableVpcClassicLinkRequest` | `src/AmazonEc2/Models/ActionDisableVpcClassicLinkRequest.cs` |

### EnableVpcClassicLink

- **Auth**: `options.Sigv4`
- **Signature**: `EnableVpcClassicLink(EnableVpcClassicLinkOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `EnableVpcClassicLinkOperationRequest` | `src/AmazonEc2/Requests/VpcClassicLinkApi/EnableVpcClassicLinkOperationRequest.cs` |
| `ActionEnableVpcClassicLinkRequest` | `src/AmazonEc2/Models/ActionEnableVpcClassicLinkRequest.cs` |

