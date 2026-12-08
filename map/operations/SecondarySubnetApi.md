<!-- Generated file — do not edit; regenerated with the SDK. -->

# SecondarySubnetApi — operations

Accessor: `client.SecondarySubnetApi` · Source: `src/AmazonEc2/Api/SecondarySubnetApi.cs` · 3 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateSecondarySubnet

- **Auth**: `options.Sigv4`
- **Signature**: `CreateSecondarySubnet(CreateSecondarySubnetOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `CreateSecondarySubnetOperationRequest` | `src/AmazonEc2/Requests/SecondarySubnetApi/CreateSecondarySubnetOperationRequest.cs` |
| `ActionCreateSecondarySubnetRequest` | `src/AmazonEc2/Models/ActionCreateSecondarySubnetRequest.cs` |

### DeleteSecondarySubnet

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteSecondarySubnet(DeleteSecondarySubnetOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `DeleteSecondarySubnetOperationRequest` | `src/AmazonEc2/Requests/SecondarySubnetApi/DeleteSecondarySubnetOperationRequest.cs` |
| `ActionDeleteSecondarySubnetRequest` | `src/AmazonEc2/Models/ActionDeleteSecondarySubnetRequest.cs` |

### DescribeSecondarySubnets

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeSecondarySubnets(DescribeSecondarySubnetsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `DescribeSecondarySubnetsOperationRequest` | `src/AmazonEc2/Requests/SecondarySubnetApi/DescribeSecondarySubnetsOperationRequest.cs` |
| `ActionDescribeSecondarySubnetsRequest` | `src/AmazonEc2/Models/ActionDescribeSecondarySubnetsRequest.cs` |

