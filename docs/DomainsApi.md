# ElasticEmail.Api.DomainsApi

All URIs are relative to *https://api.elasticemail.com/v5*

| Method | HTTP request | Description |
|--------|--------------|-------------|
| [**DomainsByDomainDelete**](DomainsApi.md#domainsbydomaindelete) | **DELETE** /domains/{domain} | Delete Domain |
| [**DomainsByDomainDkimPost**](DomainsApi.md#domainsbydomaindkimpost) | **POST** /domains/{domain}/dkim | Generate DKIM Keys |
| [**DomainsByDomainGet**](DomainsApi.md#domainsbydomainget) | **GET** /domains/{domain} | Load Domain |
| [**DomainsByDomainPut**](DomainsApi.md#domainsbydomainput) | **PUT** /domains/{domain} | Update Domain |
| [**DomainsByDomainRestrictedGet**](DomainsApi.md#domainsbydomainrestrictedget) | **GET** /domains/{domain}/restricted | Check Domain Restriction |
| [**DomainsByDomainVerificationPut**](DomainsApi.md#domainsbydomainverificationput) | **PUT** /domains/{domain}/verification | Verify Domain |
| [**DomainsByEmailDefaultPatch**](DomainsApi.md#domainsbyemaildefaultpatch) | **PATCH** /domains/{email}/default | Set Default Sender |
| [**DomainsGet**](DomainsApi.md#domainsget) | **GET** /domains | List Domains |
| [**DomainsPost**](DomainsApi.md#domainspost) | **POST** /domains | Add Domain |

<a id="domainsbydomaindelete"></a>
# **DomainsByDomainDelete**
> DomainDetailsApi5Envelope DomainsByDomainDelete (string domain, string xElasticEmailImpersonateAs = null)

Delete Domain

Removes the domain from the account, along with any tracking certificate it holds. Required Access Level: ModifySettings

### Example
```csharp
using System.Collections.Generic;
using System.Diagnostics;
using ElasticEmail.Api;
using ElasticEmail.Client;
using ElasticEmail.Model;

namespace Example
{
    public class DomainsByDomainDeleteExample
    {
        public static void Main()
        {
            Configuration config = new Configuration();
            config.BasePath = "https://api.elasticemail.com/v5";
            // Configure API key authorization: apikey
            config.AddApiKey("X-Auth-Token", "YOUR_API_KEY");
            // Uncomment below to setup prefix (e.g. Bearer) for API key, if needed
            // config.AddApiKeyPrefix("X-Auth-Token", "Bearer");

            var apiInstance = new DomainsApi(config);
            var domain = "domain_example";  // string | Domain name, e.g. example.com
            var xElasticEmailImpersonateAs = "xElasticEmailImpersonateAs_example";  // string | Email of a sub-account of the API key's account. The call then acts on that sub-account, as if made with its own key: for example, an email is sent from the sub-account. Leave it out to act on the key's own account. (optional) 

            try
            {
                // Delete Domain
                DomainDetailsApi5Envelope result = apiInstance.DomainsByDomainDelete(domain, xElasticEmailImpersonateAs);
                Debug.WriteLine(result);
            }
            catch (ApiException  e)
            {
                Debug.Print("Exception when calling DomainsApi.DomainsByDomainDelete: " + e.Message);
                Debug.Print("Status Code: " + e.ErrorCode);
                Debug.Print(e.StackTrace);
            }
        }
    }
}
```

#### Using the DomainsByDomainDeleteWithHttpInfo variant
This returns an ApiResponse object which contains the response data, status code and headers.

```csharp
try
{
    // Delete Domain
    ApiResponse<DomainDetailsApi5Envelope> response = apiInstance.DomainsByDomainDeleteWithHttpInfo(domain, xElasticEmailImpersonateAs);
    Debug.Write("Status Code: " + response.StatusCode);
    Debug.Write("Response Headers: " + response.Headers);
    Debug.Write("Response Body: " + response.Data);
}
catch (ApiException e)
{
    Debug.Print("Exception when calling DomainsApi.DomainsByDomainDeleteWithHttpInfo: " + e.Message);
    Debug.Print("Status Code: " + e.ErrorCode);
    Debug.Print(e.StackTrace);
}
```

### Parameters

| Name | Type | Description | Notes |
|------|------|-------------|-------|
| **domain** | **string** | Domain name, e.g. example.com |  |
| **xElasticEmailImpersonateAs** | **string** | Email of a sub-account of the API key&#39;s account. The call then acts on that sub-account, as if made with its own key: for example, an email is sent from the sub-account. Leave it out to act on the key&#39;s own account. | [optional]  |

### Return type

[**DomainDetailsApi5Envelope**](DomainDetailsApi5Envelope.md)

### Authorization

[apikey](../README.md#apikey)

### HTTP request headers

 - **Content-Type**: Not defined
 - **Accept**: application/json, application/problem+json


### HTTP response details
| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **200** | OK |  -  |
| **0** | The call could not be completed. See &#x60;code&#x60; for the reason and &#x60;type&#x60; for its documentation. |  -  |

[[Back to top]](#) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to Model list]](../README.md#documentation-for-models) [[Back to README]](../README.md)

<a id="domainsbydomaindkimpost"></a>
# **DomainsByDomainDkimPost**
> DomainDkimRecordApi5Envelope DomainsByDomainDkimPost (string domain, string selector = null, string xElasticEmailImpersonateAs = null)

Generate DKIM Keys

Generates a DKIM key pair for the domain and returns the record to publish. A domain added without one needs this before it can be DKIM signed. Required Access Level: ModifySettings

### Example
```csharp
using System.Collections.Generic;
using System.Diagnostics;
using ElasticEmail.Api;
using ElasticEmail.Client;
using ElasticEmail.Model;

namespace Example
{
    public class DomainsByDomainDkimPostExample
    {
        public static void Main()
        {
            Configuration config = new Configuration();
            config.BasePath = "https://api.elasticemail.com/v5";
            // Configure API key authorization: apikey
            config.AddApiKey("X-Auth-Token", "YOUR_API_KEY");
            // Uncomment below to setup prefix (e.g. Bearer) for API key, if needed
            // config.AddApiKeyPrefix("X-Auth-Token", "Bearer");

            var apiInstance = new DomainsApi(config);
            var domain = "domain_example";  // string | Domain name, e.g. example.com
            var selector = "\"api\"";  // string | DKIM selector the record is published under. Defaults to \"api\". (optional)  (default to "api")
            var xElasticEmailImpersonateAs = "xElasticEmailImpersonateAs_example";  // string | Email of a sub-account of the API key's account. The call then acts on that sub-account, as if made with its own key: for example, an email is sent from the sub-account. Leave it out to act on the key's own account. (optional) 

            try
            {
                // Generate DKIM Keys
                DomainDkimRecordApi5Envelope result = apiInstance.DomainsByDomainDkimPost(domain, selector, xElasticEmailImpersonateAs);
                Debug.WriteLine(result);
            }
            catch (ApiException  e)
            {
                Debug.Print("Exception when calling DomainsApi.DomainsByDomainDkimPost: " + e.Message);
                Debug.Print("Status Code: " + e.ErrorCode);
                Debug.Print(e.StackTrace);
            }
        }
    }
}
```

#### Using the DomainsByDomainDkimPostWithHttpInfo variant
This returns an ApiResponse object which contains the response data, status code and headers.

```csharp
try
{
    // Generate DKIM Keys
    ApiResponse<DomainDkimRecordApi5Envelope> response = apiInstance.DomainsByDomainDkimPostWithHttpInfo(domain, selector, xElasticEmailImpersonateAs);
    Debug.Write("Status Code: " + response.StatusCode);
    Debug.Write("Response Headers: " + response.Headers);
    Debug.Write("Response Body: " + response.Data);
}
catch (ApiException e)
{
    Debug.Print("Exception when calling DomainsApi.DomainsByDomainDkimPostWithHttpInfo: " + e.Message);
    Debug.Print("Status Code: " + e.ErrorCode);
    Debug.Print(e.StackTrace);
}
```

### Parameters

| Name | Type | Description | Notes |
|------|------|-------------|-------|
| **domain** | **string** | Domain name, e.g. example.com |  |
| **selector** | **string** | DKIM selector the record is published under. Defaults to \&quot;api\&quot;. | [optional] [default to &quot;api&quot;] |
| **xElasticEmailImpersonateAs** | **string** | Email of a sub-account of the API key&#39;s account. The call then acts on that sub-account, as if made with its own key: for example, an email is sent from the sub-account. Leave it out to act on the key&#39;s own account. | [optional]  |

### Return type

[**DomainDkimRecordApi5Envelope**](DomainDkimRecordApi5Envelope.md)

### Authorization

[apikey](../README.md#apikey)

### HTTP request headers

 - **Content-Type**: Not defined
 - **Accept**: application/json, application/problem+json


### HTTP response details
| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **201** | Created |  * Location -  <br>  |
| **0** | The call could not be completed. See &#x60;code&#x60; for the reason and &#x60;type&#x60; for its documentation. |  -  |

[[Back to top]](#) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to Model list]](../README.md#documentation-for-models) [[Back to README]](../README.md)

<a id="domainsbydomainget"></a>
# **DomainsByDomainGet**
> DomainDetailsApi5Envelope DomainsByDomainGet (string domain, string xElasticEmailImpersonateAs = null)

Load Domain

Returns a domain configured for the account, including which DNS records still need fixing. Required Access Level: ViewSettings

### Example
```csharp
using System.Collections.Generic;
using System.Diagnostics;
using ElasticEmail.Api;
using ElasticEmail.Client;
using ElasticEmail.Model;

namespace Example
{
    public class DomainsByDomainGetExample
    {
        public static void Main()
        {
            Configuration config = new Configuration();
            config.BasePath = "https://api.elasticemail.com/v5";
            // Configure API key authorization: apikey
            config.AddApiKey("X-Auth-Token", "YOUR_API_KEY");
            // Uncomment below to setup prefix (e.g. Bearer) for API key, if needed
            // config.AddApiKeyPrefix("X-Auth-Token", "Bearer");

            var apiInstance = new DomainsApi(config);
            var domain = "domain_example";  // string | Domain name, e.g. example.com
            var xElasticEmailImpersonateAs = "xElasticEmailImpersonateAs_example";  // string | Email of a sub-account of the API key's account. The call then acts on that sub-account, as if made with its own key: for example, an email is sent from the sub-account. Leave it out to act on the key's own account. (optional) 

            try
            {
                // Load Domain
                DomainDetailsApi5Envelope result = apiInstance.DomainsByDomainGet(domain, xElasticEmailImpersonateAs);
                Debug.WriteLine(result);
            }
            catch (ApiException  e)
            {
                Debug.Print("Exception when calling DomainsApi.DomainsByDomainGet: " + e.Message);
                Debug.Print("Status Code: " + e.ErrorCode);
                Debug.Print(e.StackTrace);
            }
        }
    }
}
```

#### Using the DomainsByDomainGetWithHttpInfo variant
This returns an ApiResponse object which contains the response data, status code and headers.

```csharp
try
{
    // Load Domain
    ApiResponse<DomainDetailsApi5Envelope> response = apiInstance.DomainsByDomainGetWithHttpInfo(domain, xElasticEmailImpersonateAs);
    Debug.Write("Status Code: " + response.StatusCode);
    Debug.Write("Response Headers: " + response.Headers);
    Debug.Write("Response Body: " + response.Data);
}
catch (ApiException e)
{
    Debug.Print("Exception when calling DomainsApi.DomainsByDomainGetWithHttpInfo: " + e.Message);
    Debug.Print("Status Code: " + e.ErrorCode);
    Debug.Print(e.StackTrace);
}
```

### Parameters

| Name | Type | Description | Notes |
|------|------|-------------|-------|
| **domain** | **string** | Domain name, e.g. example.com |  |
| **xElasticEmailImpersonateAs** | **string** | Email of a sub-account of the API key&#39;s account. The call then acts on that sub-account, as if made with its own key: for example, an email is sent from the sub-account. Leave it out to act on the key&#39;s own account. | [optional]  |

### Return type

[**DomainDetailsApi5Envelope**](DomainDetailsApi5Envelope.md)

### Authorization

[apikey](../README.md#apikey)

### HTTP request headers

 - **Content-Type**: Not defined
 - **Accept**: application/json, application/problem+json


### HTTP response details
| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **200** | OK |  -  |
| **0** | The call could not be completed. See &#x60;code&#x60; for the reason and &#x60;type&#x60; for its documentation. |  -  |

[[Back to top]](#) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to Model list]](../README.md#documentation-for-models) [[Back to README]](../README.md)

<a id="domainsbydomainput"></a>
# **DomainsByDomainPut**
> DomainDetailsApi5Envelope DomainsByDomainPut (string domain, DomainToUpdate domainToUpdate, string xElasticEmailImpersonateAs = null)

Update Domain

Updates the domain's bounce handling and tracking certificate. Required Access Level: ModifySettings

### Example
```csharp
using System.Collections.Generic;
using System.Diagnostics;
using ElasticEmail.Api;
using ElasticEmail.Client;
using ElasticEmail.Model;

namespace Example
{
    public class DomainsByDomainPutExample
    {
        public static void Main()
        {
            Configuration config = new Configuration();
            config.BasePath = "https://api.elasticemail.com/v5";
            // Configure API key authorization: apikey
            config.AddApiKey("X-Auth-Token", "YOUR_API_KEY");
            // Uncomment below to setup prefix (e.g. Bearer) for API key, if needed
            // config.AddApiKeyPrefix("X-Auth-Token", "Bearer");

            var apiInstance = new DomainsApi(config);
            var domain = "domain_example";  // string | Domain name, e.g. example.com
            var domainToUpdate = new DomainToUpdate(); // DomainToUpdate | Values to apply
            var xElasticEmailImpersonateAs = "xElasticEmailImpersonateAs_example";  // string | Email of a sub-account of the API key's account. The call then acts on that sub-account, as if made with its own key: for example, an email is sent from the sub-account. Leave it out to act on the key's own account. (optional) 

            try
            {
                // Update Domain
                DomainDetailsApi5Envelope result = apiInstance.DomainsByDomainPut(domain, domainToUpdate, xElasticEmailImpersonateAs);
                Debug.WriteLine(result);
            }
            catch (ApiException  e)
            {
                Debug.Print("Exception when calling DomainsApi.DomainsByDomainPut: " + e.Message);
                Debug.Print("Status Code: " + e.ErrorCode);
                Debug.Print(e.StackTrace);
            }
        }
    }
}
```

#### Using the DomainsByDomainPutWithHttpInfo variant
This returns an ApiResponse object which contains the response data, status code and headers.

```csharp
try
{
    // Update Domain
    ApiResponse<DomainDetailsApi5Envelope> response = apiInstance.DomainsByDomainPutWithHttpInfo(domain, domainToUpdate, xElasticEmailImpersonateAs);
    Debug.Write("Status Code: " + response.StatusCode);
    Debug.Write("Response Headers: " + response.Headers);
    Debug.Write("Response Body: " + response.Data);
}
catch (ApiException e)
{
    Debug.Print("Exception when calling DomainsApi.DomainsByDomainPutWithHttpInfo: " + e.Message);
    Debug.Print("Status Code: " + e.ErrorCode);
    Debug.Print(e.StackTrace);
}
```

### Parameters

| Name | Type | Description | Notes |
|------|------|-------------|-------|
| **domain** | **string** | Domain name, e.g. example.com |  |
| **domainToUpdate** | [**DomainToUpdate**](DomainToUpdate.md) | Values to apply |  |
| **xElasticEmailImpersonateAs** | **string** | Email of a sub-account of the API key&#39;s account. The call then acts on that sub-account, as if made with its own key: for example, an email is sent from the sub-account. Leave it out to act on the key&#39;s own account. | [optional]  |

### Return type

[**DomainDetailsApi5Envelope**](DomainDetailsApi5Envelope.md)

### Authorization

[apikey](../README.md#apikey)

### HTTP request headers

 - **Content-Type**: application/json
 - **Accept**: application/json, application/problem+json


### HTTP response details
| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **200** | OK |  -  |
| **0** | The call could not be completed. See &#x60;code&#x60; for the reason and &#x60;type&#x60; for its documentation. |  -  |

[[Back to top]](#) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to Model list]](../README.md#documentation-for-models) [[Back to README]](../README.md)

<a id="domainsbydomainrestrictedget"></a>
# **DomainsByDomainRestrictedGet**
> DomainRestrictionApi5Envelope DomainsByDomainRestrictedGet (string domain, string xElasticEmailImpersonateAs = null)

Check Domain Restriction

Says whether a domain may be used as a sending domain at all, before trying to add it. Free providers such as gmail.com are restricted. Required Access Level: ViewSettings

### Example
```csharp
using System.Collections.Generic;
using System.Diagnostics;
using ElasticEmail.Api;
using ElasticEmail.Client;
using ElasticEmail.Model;

namespace Example
{
    public class DomainsByDomainRestrictedGetExample
    {
        public static void Main()
        {
            Configuration config = new Configuration();
            config.BasePath = "https://api.elasticemail.com/v5";
            // Configure API key authorization: apikey
            config.AddApiKey("X-Auth-Token", "YOUR_API_KEY");
            // Uncomment below to setup prefix (e.g. Bearer) for API key, if needed
            // config.AddApiKeyPrefix("X-Auth-Token", "Bearer");

            var apiInstance = new DomainsApi(config);
            var domain = "domain_example";  // string | Domain name, e.g. example.com
            var xElasticEmailImpersonateAs = "xElasticEmailImpersonateAs_example";  // string | Email of a sub-account of the API key's account. The call then acts on that sub-account, as if made with its own key: for example, an email is sent from the sub-account. Leave it out to act on the key's own account. (optional) 

            try
            {
                // Check Domain Restriction
                DomainRestrictionApi5Envelope result = apiInstance.DomainsByDomainRestrictedGet(domain, xElasticEmailImpersonateAs);
                Debug.WriteLine(result);
            }
            catch (ApiException  e)
            {
                Debug.Print("Exception when calling DomainsApi.DomainsByDomainRestrictedGet: " + e.Message);
                Debug.Print("Status Code: " + e.ErrorCode);
                Debug.Print(e.StackTrace);
            }
        }
    }
}
```

#### Using the DomainsByDomainRestrictedGetWithHttpInfo variant
This returns an ApiResponse object which contains the response data, status code and headers.

```csharp
try
{
    // Check Domain Restriction
    ApiResponse<DomainRestrictionApi5Envelope> response = apiInstance.DomainsByDomainRestrictedGetWithHttpInfo(domain, xElasticEmailImpersonateAs);
    Debug.Write("Status Code: " + response.StatusCode);
    Debug.Write("Response Headers: " + response.Headers);
    Debug.Write("Response Body: " + response.Data);
}
catch (ApiException e)
{
    Debug.Print("Exception when calling DomainsApi.DomainsByDomainRestrictedGetWithHttpInfo: " + e.Message);
    Debug.Print("Status Code: " + e.ErrorCode);
    Debug.Print(e.StackTrace);
}
```

### Parameters

| Name | Type | Description | Notes |
|------|------|-------------|-------|
| **domain** | **string** | Domain name, e.g. example.com |  |
| **xElasticEmailImpersonateAs** | **string** | Email of a sub-account of the API key&#39;s account. The call then acts on that sub-account, as if made with its own key: for example, an email is sent from the sub-account. Leave it out to act on the key&#39;s own account. | [optional]  |

### Return type

[**DomainRestrictionApi5Envelope**](DomainRestrictionApi5Envelope.md)

### Authorization

[apikey](../README.md#apikey)

### HTTP request headers

 - **Content-Type**: Not defined
 - **Accept**: application/json, application/problem+json


### HTTP response details
| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **200** | OK |  -  |
| **0** | The call could not be completed. See &#x60;code&#x60; for the reason and &#x60;type&#x60; for its documentation. |  -  |

[[Back to top]](#) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to Model list]](../README.md#documentation-for-models) [[Back to README]](../README.md)

<a id="domainsbydomainverificationput"></a>
# **DomainsByDomainVerificationPut**
> DomainDetailsApi5Envelope DomainsByDomainVerificationPut (string domain, DomainTrackingType? trackingType = null, string xElasticEmailImpersonateAs = null)

Verify Domain

Re-checks the domain's DNS records and returns what is still missing. Call it after publishing the records; verification is not automatic. Required Access Level: ModifySettings

### Example
```csharp
using System.Collections.Generic;
using System.Diagnostics;
using ElasticEmail.Api;
using ElasticEmail.Client;
using ElasticEmail.Model;

namespace Example
{
    public class DomainsByDomainVerificationPutExample
    {
        public static void Main()
        {
            Configuration config = new Configuration();
            config.BasePath = "https://api.elasticemail.com/v5";
            // Configure API key authorization: apikey
            config.AddApiKey("X-Auth-Token", "YOUR_API_KEY");
            // Uncomment below to setup prefix (e.g. Bearer) for API key, if needed
            // config.AddApiKeyPrefix("X-Auth-Token", "Bearer");

            var apiInstance = new DomainsApi(config);
            var domain = "domain_example";  // string | Domain name, e.g. example.com
            var trackingType = (DomainTrackingType) "None";  // DomainTrackingType? | Tracking set-up to verify against (optional) 
            var xElasticEmailImpersonateAs = "xElasticEmailImpersonateAs_example";  // string | Email of a sub-account of the API key's account. The call then acts on that sub-account, as if made with its own key: for example, an email is sent from the sub-account. Leave it out to act on the key's own account. (optional) 

            try
            {
                // Verify Domain
                DomainDetailsApi5Envelope result = apiInstance.DomainsByDomainVerificationPut(domain, trackingType, xElasticEmailImpersonateAs);
                Debug.WriteLine(result);
            }
            catch (ApiException  e)
            {
                Debug.Print("Exception when calling DomainsApi.DomainsByDomainVerificationPut: " + e.Message);
                Debug.Print("Status Code: " + e.ErrorCode);
                Debug.Print(e.StackTrace);
            }
        }
    }
}
```

#### Using the DomainsByDomainVerificationPutWithHttpInfo variant
This returns an ApiResponse object which contains the response data, status code and headers.

```csharp
try
{
    // Verify Domain
    ApiResponse<DomainDetailsApi5Envelope> response = apiInstance.DomainsByDomainVerificationPutWithHttpInfo(domain, trackingType, xElasticEmailImpersonateAs);
    Debug.Write("Status Code: " + response.StatusCode);
    Debug.Write("Response Headers: " + response.Headers);
    Debug.Write("Response Body: " + response.Data);
}
catch (ApiException e)
{
    Debug.Print("Exception when calling DomainsApi.DomainsByDomainVerificationPutWithHttpInfo: " + e.Message);
    Debug.Print("Status Code: " + e.ErrorCode);
    Debug.Print(e.StackTrace);
}
```

### Parameters

| Name | Type | Description | Notes |
|------|------|-------------|-------|
| **domain** | **string** | Domain name, e.g. example.com |  |
| **trackingType** | **DomainTrackingType?** | Tracking set-up to verify against | [optional]  |
| **xElasticEmailImpersonateAs** | **string** | Email of a sub-account of the API key&#39;s account. The call then acts on that sub-account, as if made with its own key: for example, an email is sent from the sub-account. Leave it out to act on the key&#39;s own account. | [optional]  |

### Return type

[**DomainDetailsApi5Envelope**](DomainDetailsApi5Envelope.md)

### Authorization

[apikey](../README.md#apikey)

### HTTP request headers

 - **Content-Type**: Not defined
 - **Accept**: application/json, application/problem+json


### HTTP response details
| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **200** | OK |  -  |
| **0** | The call could not be completed. See &#x60;code&#x60; for the reason and &#x60;type&#x60; for its documentation. |  -  |

[[Back to top]](#) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to Model list]](../README.md#documentation-for-models) [[Back to README]](../README.md)

<a id="domainsbyemaildefaultpatch"></a>
# **DomainsByEmailDefaultPatch**
> DomainDetailsApi5Envelope DomainsByEmailDefaultPatch (string email, string xElasticEmailImpersonateAs = null)

Set Default Sender

Makes this address the account's default sender. Its domain must already be verified on the account. Required Access Level: ModifySettings

### Example
```csharp
using System.Collections.Generic;
using System.Diagnostics;
using ElasticEmail.Api;
using ElasticEmail.Client;
using ElasticEmail.Model;

namespace Example
{
    public class DomainsByEmailDefaultPatchExample
    {
        public static void Main()
        {
            Configuration config = new Configuration();
            config.BasePath = "https://api.elasticemail.com/v5";
            // Configure API key authorization: apikey
            config.AddApiKey("X-Auth-Token", "YOUR_API_KEY");
            // Uncomment below to setup prefix (e.g. Bearer) for API key, if needed
            // config.AddApiKeyPrefix("X-Auth-Token", "Bearer");

            var apiInstance = new DomainsApi(config);
            var email = "email_example";  // string | Address to send from by default, e.g. mail@example.com
            var xElasticEmailImpersonateAs = "xElasticEmailImpersonateAs_example";  // string | Email of a sub-account of the API key's account. The call then acts on that sub-account, as if made with its own key: for example, an email is sent from the sub-account. Leave it out to act on the key's own account. (optional) 

            try
            {
                // Set Default Sender
                DomainDetailsApi5Envelope result = apiInstance.DomainsByEmailDefaultPatch(email, xElasticEmailImpersonateAs);
                Debug.WriteLine(result);
            }
            catch (ApiException  e)
            {
                Debug.Print("Exception when calling DomainsApi.DomainsByEmailDefaultPatch: " + e.Message);
                Debug.Print("Status Code: " + e.ErrorCode);
                Debug.Print(e.StackTrace);
            }
        }
    }
}
```

#### Using the DomainsByEmailDefaultPatchWithHttpInfo variant
This returns an ApiResponse object which contains the response data, status code and headers.

```csharp
try
{
    // Set Default Sender
    ApiResponse<DomainDetailsApi5Envelope> response = apiInstance.DomainsByEmailDefaultPatchWithHttpInfo(email, xElasticEmailImpersonateAs);
    Debug.Write("Status Code: " + response.StatusCode);
    Debug.Write("Response Headers: " + response.Headers);
    Debug.Write("Response Body: " + response.Data);
}
catch (ApiException e)
{
    Debug.Print("Exception when calling DomainsApi.DomainsByEmailDefaultPatchWithHttpInfo: " + e.Message);
    Debug.Print("Status Code: " + e.ErrorCode);
    Debug.Print(e.StackTrace);
}
```

### Parameters

| Name | Type | Description | Notes |
|------|------|-------------|-------|
| **email** | **string** | Address to send from by default, e.g. mail@example.com |  |
| **xElasticEmailImpersonateAs** | **string** | Email of a sub-account of the API key&#39;s account. The call then acts on that sub-account, as if made with its own key: for example, an email is sent from the sub-account. Leave it out to act on the key&#39;s own account. | [optional]  |

### Return type

[**DomainDetailsApi5Envelope**](DomainDetailsApi5Envelope.md)

### Authorization

[apikey](../README.md#apikey)

### HTTP request headers

 - **Content-Type**: Not defined
 - **Accept**: application/json, application/problem+json


### HTTP response details
| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **200** | OK |  -  |
| **0** | The call could not be completed. See &#x60;code&#x60; for the reason and &#x60;type&#x60; for its documentation. |  -  |

[[Back to top]](#) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to Model list]](../README.md#documentation-for-models) [[Back to README]](../README.md)

<a id="domainsget"></a>
# **DomainsGet**
> DomainDetailsListApi5Envelope DomainsGet (int? limit = null, int? offset = null, string xElasticEmailImpersonateAs = null)

List Domains

Returns every domain configured for the account, each with the state of its DNS records. Required Access Level: ViewSettings

### Example
```csharp
using System.Collections.Generic;
using System.Diagnostics;
using ElasticEmail.Api;
using ElasticEmail.Client;
using ElasticEmail.Model;

namespace Example
{
    public class DomainsGetExample
    {
        public static void Main()
        {
            Configuration config = new Configuration();
            config.BasePath = "https://api.elasticemail.com/v5";
            // Configure API key authorization: apikey
            config.AddApiKey("X-Auth-Token", "YOUR_API_KEY");
            // Uncomment below to setup prefix (e.g. Bearer) for API key, if needed
            // config.AddApiKeyPrefix("X-Auth-Token", "Bearer");

            var apiInstance = new DomainsApi(config);
            var limit = 50;  // int? | How many domains to return. (optional)  (default to 50)
            var offset = 0;  // int? | How many domains to skip. (optional)  (default to 0)
            var xElasticEmailImpersonateAs = "xElasticEmailImpersonateAs_example";  // string | Email of a sub-account of the API key's account. The call then acts on that sub-account, as if made with its own key: for example, an email is sent from the sub-account. Leave it out to act on the key's own account. (optional) 

            try
            {
                // List Domains
                DomainDetailsListApi5Envelope result = apiInstance.DomainsGet(limit, offset, xElasticEmailImpersonateAs);
                Debug.WriteLine(result);
            }
            catch (ApiException  e)
            {
                Debug.Print("Exception when calling DomainsApi.DomainsGet: " + e.Message);
                Debug.Print("Status Code: " + e.ErrorCode);
                Debug.Print(e.StackTrace);
            }
        }
    }
}
```

#### Using the DomainsGetWithHttpInfo variant
This returns an ApiResponse object which contains the response data, status code and headers.

```csharp
try
{
    // List Domains
    ApiResponse<DomainDetailsListApi5Envelope> response = apiInstance.DomainsGetWithHttpInfo(limit, offset, xElasticEmailImpersonateAs);
    Debug.Write("Status Code: " + response.StatusCode);
    Debug.Write("Response Headers: " + response.Headers);
    Debug.Write("Response Body: " + response.Data);
}
catch (ApiException e)
{
    Debug.Print("Exception when calling DomainsApi.DomainsGetWithHttpInfo: " + e.Message);
    Debug.Print("Status Code: " + e.ErrorCode);
    Debug.Print(e.StackTrace);
}
```

### Parameters

| Name | Type | Description | Notes |
|------|------|-------------|-------|
| **limit** | **int?** | How many domains to return. | [optional] [default to 50] |
| **offset** | **int?** | How many domains to skip. | [optional] [default to 0] |
| **xElasticEmailImpersonateAs** | **string** | Email of a sub-account of the API key&#39;s account. The call then acts on that sub-account, as if made with its own key: for example, an email is sent from the sub-account. Leave it out to act on the key&#39;s own account. | [optional]  |

### Return type

[**DomainDetailsListApi5Envelope**](DomainDetailsListApi5Envelope.md)

### Authorization

[apikey](../README.md#apikey)

### HTTP request headers

 - **Content-Type**: Not defined
 - **Accept**: application/json, application/problem+json


### HTTP response details
| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **200** | OK |  -  |
| **0** | The call could not be completed. See &#x60;code&#x60; for the reason and &#x60;type&#x60; for its documentation. |  -  |

[[Back to top]](#) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to Model list]](../README.md#documentation-for-models) [[Back to README]](../README.md)

<a id="domainspost"></a>
# **DomainsPost**
> DomainDetailsApi5Envelope DomainsPost (DomainToAdd domainToAdd, string xElasticEmailImpersonateAs = null)

Add Domain

Adds a sending domain to the account. The domain cannot send until its DNS records are published and verified, which the response's blockers and next steps describe. Required Access Level: ModifySettings

### Example
```csharp
using System.Collections.Generic;
using System.Diagnostics;
using ElasticEmail.Api;
using ElasticEmail.Client;
using ElasticEmail.Model;

namespace Example
{
    public class DomainsPostExample
    {
        public static void Main()
        {
            Configuration config = new Configuration();
            config.BasePath = "https://api.elasticemail.com/v5";
            // Configure API key authorization: apikey
            config.AddApiKey("X-Auth-Token", "YOUR_API_KEY");
            // Uncomment below to setup prefix (e.g. Bearer) for API key, if needed
            // config.AddApiKeyPrefix("X-Auth-Token", "Bearer");

            var apiInstance = new DomainsApi(config);
            var domainToAdd = new DomainToAdd(); // DomainToAdd | Domain to add
            var xElasticEmailImpersonateAs = "xElasticEmailImpersonateAs_example";  // string | Email of a sub-account of the API key's account. The call then acts on that sub-account, as if made with its own key: for example, an email is sent from the sub-account. Leave it out to act on the key's own account. (optional) 

            try
            {
                // Add Domain
                DomainDetailsApi5Envelope result = apiInstance.DomainsPost(domainToAdd, xElasticEmailImpersonateAs);
                Debug.WriteLine(result);
            }
            catch (ApiException  e)
            {
                Debug.Print("Exception when calling DomainsApi.DomainsPost: " + e.Message);
                Debug.Print("Status Code: " + e.ErrorCode);
                Debug.Print(e.StackTrace);
            }
        }
    }
}
```

#### Using the DomainsPostWithHttpInfo variant
This returns an ApiResponse object which contains the response data, status code and headers.

```csharp
try
{
    // Add Domain
    ApiResponse<DomainDetailsApi5Envelope> response = apiInstance.DomainsPostWithHttpInfo(domainToAdd, xElasticEmailImpersonateAs);
    Debug.Write("Status Code: " + response.StatusCode);
    Debug.Write("Response Headers: " + response.Headers);
    Debug.Write("Response Body: " + response.Data);
}
catch (ApiException e)
{
    Debug.Print("Exception when calling DomainsApi.DomainsPostWithHttpInfo: " + e.Message);
    Debug.Print("Status Code: " + e.ErrorCode);
    Debug.Print(e.StackTrace);
}
```

### Parameters

| Name | Type | Description | Notes |
|------|------|-------------|-------|
| **domainToAdd** | [**DomainToAdd**](DomainToAdd.md) | Domain to add |  |
| **xElasticEmailImpersonateAs** | **string** | Email of a sub-account of the API key&#39;s account. The call then acts on that sub-account, as if made with its own key: for example, an email is sent from the sub-account. Leave it out to act on the key&#39;s own account. | [optional]  |

### Return type

[**DomainDetailsApi5Envelope**](DomainDetailsApi5Envelope.md)

### Authorization

[apikey](../README.md#apikey)

### HTTP request headers

 - **Content-Type**: application/json
 - **Accept**: application/json, application/problem+json


### HTTP response details
| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **201** | Created |  * Location -  <br>  |
| **0** | The call could not be completed. See &#x60;code&#x60; for the reason and &#x60;type&#x60; for its documentation. |  -  |

[[Back to top]](#) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to Model list]](../README.md#documentation-for-models) [[Back to README]](../README.md)

