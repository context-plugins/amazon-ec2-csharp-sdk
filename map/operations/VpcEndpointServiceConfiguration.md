<!-- Generated file — do not edit; regenerated with the SDK. -->

# VpcEndpointServiceConfiguration — operations

Accessor: `client.VpcEndpointServiceConfiguration` · Source: `src/AmazonEc2/Api/VpcEndpointServiceConfiguration.cs` · 4 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateVpcEndpointServiceConfiguration

- **Auth**: `options.Sigv4`
- **Signature**: `CreateVpcEndpointServiceConfiguration(CreateVpcEndpointServiceConfigurationOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `CreateVpcEndpointServiceConfigurationOperationRequest` | `src/AmazonEc2/Requests/VpcEndpointServiceConfiguration/CreateVpcEndpointServiceConfigurationOperationRequest.cs` |
| `ActionCreateVpcEndpointServiceConfigurationRequest` | `src/AmazonEc2/Models/ActionCreateVpcEndpointServiceConfigurationRequest.cs` |

### DeleteVpcEndpointServiceConfigurations

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteVpcEndpointServiceConfigurations(DeleteVpcEndpointServiceConfigurationsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `DeleteVpcEndpointServiceConfigurationsOperationRequest` | `src/AmazonEc2/Requests/VpcEndpointServiceConfiguration/DeleteVpcEndpointServiceConfigurationsOperationRequest.cs` |
| `ActionDeleteVpcEndpointServiceConfigurationsRequest` | `src/AmazonEc2/Models/ActionDeleteVpcEndpointServiceConfigurationsRequest.cs` |

### DescribeVpcEndpointServiceConfigurations

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeVpcEndpointServiceConfigurations(DescribeVpcEndpointServiceConfigurationsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `DescribeVpcEndpointServiceConfigurationsOperationRequest` | `src/AmazonEc2/Requests/VpcEndpointServiceConfiguration/DescribeVpcEndpointServiceConfigurationsOperationRequest.cs` |
| `ActionDescribeVpcEndpointServiceConfigurationsRequest` | `src/AmazonEc2/Models/ActionDescribeVpcEndpointServiceConfigurationsRequest.cs` |

### ModifyVpcEndpointServiceConfiguration

- **Auth**: `options.Sigv4`
- **Signature**: `ModifyVpcEndpointServiceConfiguration(ModifyVpcEndpointServiceConfigurationOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `ModifyVpcEndpointServiceConfigurationOperationRequest` | `src/AmazonEc2/Requests/VpcEndpointServiceConfiguration/ModifyVpcEndpointServiceConfigurationOperationRequest.cs` |
| `ActionModifyVpcEndpointServiceConfigurationRequest` | `src/AmazonEc2/Models/ActionModifyVpcEndpointServiceConfigurationRequest.cs` |

