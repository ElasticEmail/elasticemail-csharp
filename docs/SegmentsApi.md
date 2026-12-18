# ElasticEmail.Api.SegmentsApi

All URIs are relative to *https://api.elasticemail.com/v5*

| Method | HTTP request | Description |
|--------|--------------|-------------|
| [**SegmentsBySegmentnameDelete**](SegmentsApi.md#segmentsbysegmentnamedelete) | **DELETE** /segments/{segmentName} | Delete Segment |
| [**SegmentsBySegmentnameGet**](SegmentsApi.md#segmentsbysegmentnameget) | **GET** /segments/{segmentName} | Get Segment |
| [**SegmentsBySegmentnamePatch**](SegmentsApi.md#segmentsbysegmentnamepatch) | **PATCH** /segments/{segmentName} | Update Segment |
| [**SegmentsGet**](SegmentsApi.md#segmentsget) | **GET** /segments | List Segments |
| [**SegmentsPost**](SegmentsApi.md#segmentspost) | **POST** /segments | Add Segment |

<a id="segmentsbysegmentnamedelete"></a>
# **SegmentsBySegmentnameDelete**
> Api5Envelope SegmentsBySegmentnameDelete (string segmentName, string xElasticEmailImpersonateAs = null)

Delete Segment

Permanently deletes a segment. Its contacts are not changed. The built-in segment 'All Contacts' cannot be deleted. Required Access Level: ModifyContacts

### Example
```csharp
using System.Collections.Generic;
using System.Diagnostics;
using ElasticEmail.Api;
using ElasticEmail.Client;
using ElasticEmail.Model;

namespace Example
{
    public class SegmentsBySegmentnameDeleteExample
    {
        public static void Main()
        {
            Configuration config = new Configuration();
            config.BasePath = "https://api.elasticemail.com/v5";
            // Configure API key authorization: apikey
            config.AddApiKey("X-Auth-Token", "YOUR_API_KEY");
            // Uncomment below to setup prefix (e.g. Bearer) for API key, if needed
            // config.AddApiKeyPrefix("X-Auth-Token", "Bearer");

            var apiInstance = new SegmentsApi(config);
            var segmentName = "segmentName_example";  // string | Exact segment name.
            var xElasticEmailImpersonateAs = "xElasticEmailImpersonateAs_example";  // string | Email of a sub-account of the API key's account. The call then acts on that sub-account, as if made with its own key: for example, an email is sent from the sub-account. Leave it out to act on the key's own account. (optional) 

            try
            {
                // Delete Segment
                Api5Envelope result = apiInstance.SegmentsBySegmentnameDelete(segmentName, xElasticEmailImpersonateAs);
                Debug.WriteLine(result);
            }
            catch (ApiException  e)
            {
                Debug.Print("Exception when calling SegmentsApi.SegmentsBySegmentnameDelete: " + e.Message);
                Debug.Print("Status Code: " + e.ErrorCode);
                Debug.Print(e.StackTrace);
            }
        }
    }
}
```

#### Using the SegmentsBySegmentnameDeleteWithHttpInfo variant
This returns an ApiResponse object which contains the response data, status code and headers.

```csharp
try
{
    // Delete Segment
    ApiResponse<Api5Envelope> response = apiInstance.SegmentsBySegmentnameDeleteWithHttpInfo(segmentName, xElasticEmailImpersonateAs);
    Debug.Write("Status Code: " + response.StatusCode);
    Debug.Write("Response Headers: " + response.Headers);
    Debug.Write("Response Body: " + response.Data);
}
catch (ApiException e)
{
    Debug.Print("Exception when calling SegmentsApi.SegmentsBySegmentnameDeleteWithHttpInfo: " + e.Message);
    Debug.Print("Status Code: " + e.ErrorCode);
    Debug.Print(e.StackTrace);
}
```

### Parameters

| Name | Type | Description | Notes |
|------|------|-------------|-------|
| **segmentName** | **string** | Exact segment name. |  |
| **xElasticEmailImpersonateAs** | **string** | Email of a sub-account of the API key&#39;s account. The call then acts on that sub-account, as if made with its own key: for example, an email is sent from the sub-account. Leave it out to act on the key&#39;s own account. | [optional]  |

### Return type

[**Api5Envelope**](Api5Envelope.md)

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

<a id="segmentsbysegmentnameget"></a>
# **SegmentsBySegmentnameGet**
> SegmentDetailsApi5Envelope SegmentsBySegmentnameGet (string segmentName, string xElasticEmailImpersonateAs = null)

Get Segment

Returns one segment. The name 'All Contacts' returns the built-in segment of every contact, which every account has. An account without marketing features has no other segments. Required Access Level: ViewContacts

### Example
```csharp
using System.Collections.Generic;
using System.Diagnostics;
using ElasticEmail.Api;
using ElasticEmail.Client;
using ElasticEmail.Model;

namespace Example
{
    public class SegmentsBySegmentnameGetExample
    {
        public static void Main()
        {
            Configuration config = new Configuration();
            config.BasePath = "https://api.elasticemail.com/v5";
            // Configure API key authorization: apikey
            config.AddApiKey("X-Auth-Token", "YOUR_API_KEY");
            // Uncomment below to setup prefix (e.g. Bearer) for API key, if needed
            // config.AddApiKeyPrefix("X-Auth-Token", "Bearer");

            var apiInstance = new SegmentsApi(config);
            var segmentName = "segmentName_example";  // string | Exact segment name.
            var xElasticEmailImpersonateAs = "xElasticEmailImpersonateAs_example";  // string | Email of a sub-account of the API key's account. The call then acts on that sub-account, as if made with its own key: for example, an email is sent from the sub-account. Leave it out to act on the key's own account. (optional) 

            try
            {
                // Get Segment
                SegmentDetailsApi5Envelope result = apiInstance.SegmentsBySegmentnameGet(segmentName, xElasticEmailImpersonateAs);
                Debug.WriteLine(result);
            }
            catch (ApiException  e)
            {
                Debug.Print("Exception when calling SegmentsApi.SegmentsBySegmentnameGet: " + e.Message);
                Debug.Print("Status Code: " + e.ErrorCode);
                Debug.Print(e.StackTrace);
            }
        }
    }
}
```

#### Using the SegmentsBySegmentnameGetWithHttpInfo variant
This returns an ApiResponse object which contains the response data, status code and headers.

```csharp
try
{
    // Get Segment
    ApiResponse<SegmentDetailsApi5Envelope> response = apiInstance.SegmentsBySegmentnameGetWithHttpInfo(segmentName, xElasticEmailImpersonateAs);
    Debug.Write("Status Code: " + response.StatusCode);
    Debug.Write("Response Headers: " + response.Headers);
    Debug.Write("Response Body: " + response.Data);
}
catch (ApiException e)
{
    Debug.Print("Exception when calling SegmentsApi.SegmentsBySegmentnameGetWithHttpInfo: " + e.Message);
    Debug.Print("Status Code: " + e.ErrorCode);
    Debug.Print(e.StackTrace);
}
```

### Parameters

| Name | Type | Description | Notes |
|------|------|-------------|-------|
| **segmentName** | **string** | Exact segment name. |  |
| **xElasticEmailImpersonateAs** | **string** | Email of a sub-account of the API key&#39;s account. The call then acts on that sub-account, as if made with its own key: for example, an email is sent from the sub-account. Leave it out to act on the key&#39;s own account. | [optional]  |

### Return type

[**SegmentDetailsApi5Envelope**](SegmentDetailsApi5Envelope.md)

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

<a id="segmentsbysegmentnamepatch"></a>
# **SegmentsBySegmentnamePatch**
> SegmentDetailsApi5Envelope SegmentsBySegmentnamePatch (string segmentName, SegmentChanges segmentChanges, string xElasticEmailImpersonateAs = null)

Update Segment

Renames a segment or changes its rule. Only the fields in the body change: a field left out, or sent as null, keeps its current value. A new rule needs at least one complete condition, as when the segment is created. Campaigns that use the segment follow a rename. The built-in segment 'All Contacts' cannot be changed. Required Access Level: ModifyContacts

### Example
```csharp
using System.Collections.Generic;
using System.Diagnostics;
using ElasticEmail.Api;
using ElasticEmail.Client;
using ElasticEmail.Model;

namespace Example
{
    public class SegmentsBySegmentnamePatchExample
    {
        public static void Main()
        {
            Configuration config = new Configuration();
            config.BasePath = "https://api.elasticemail.com/v5";
            // Configure API key authorization: apikey
            config.AddApiKey("X-Auth-Token", "YOUR_API_KEY");
            // Uncomment below to setup prefix (e.g. Bearer) for API key, if needed
            // config.AddApiKeyPrefix("X-Auth-Token", "Bearer");

            var apiInstance = new SegmentsApi(config);
            var segmentName = "segmentName_example";  // string | Exact current segment name.
            var segmentChanges = new SegmentChanges(); // SegmentChanges | Values to change.
            var xElasticEmailImpersonateAs = "xElasticEmailImpersonateAs_example";  // string | Email of a sub-account of the API key's account. The call then acts on that sub-account, as if made with its own key: for example, an email is sent from the sub-account. Leave it out to act on the key's own account. (optional) 

            try
            {
                // Update Segment
                SegmentDetailsApi5Envelope result = apiInstance.SegmentsBySegmentnamePatch(segmentName, segmentChanges, xElasticEmailImpersonateAs);
                Debug.WriteLine(result);
            }
            catch (ApiException  e)
            {
                Debug.Print("Exception when calling SegmentsApi.SegmentsBySegmentnamePatch: " + e.Message);
                Debug.Print("Status Code: " + e.ErrorCode);
                Debug.Print(e.StackTrace);
            }
        }
    }
}
```

#### Using the SegmentsBySegmentnamePatchWithHttpInfo variant
This returns an ApiResponse object which contains the response data, status code and headers.

```csharp
try
{
    // Update Segment
    ApiResponse<SegmentDetailsApi5Envelope> response = apiInstance.SegmentsBySegmentnamePatchWithHttpInfo(segmentName, segmentChanges, xElasticEmailImpersonateAs);
    Debug.Write("Status Code: " + response.StatusCode);
    Debug.Write("Response Headers: " + response.Headers);
    Debug.Write("Response Body: " + response.Data);
}
catch (ApiException e)
{
    Debug.Print("Exception when calling SegmentsApi.SegmentsBySegmentnamePatchWithHttpInfo: " + e.Message);
    Debug.Print("Status Code: " + e.ErrorCode);
    Debug.Print(e.StackTrace);
}
```

### Parameters

| Name | Type | Description | Notes |
|------|------|-------------|-------|
| **segmentName** | **string** | Exact current segment name. |  |
| **segmentChanges** | [**SegmentChanges**](SegmentChanges.md) | Values to change. |  |
| **xElasticEmailImpersonateAs** | **string** | Email of a sub-account of the API key&#39;s account. The call then acts on that sub-account, as if made with its own key: for example, an email is sent from the sub-account. Leave it out to act on the key&#39;s own account. | [optional]  |

### Return type

[**SegmentDetailsApi5Envelope**](SegmentDetailsApi5Envelope.md)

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

<a id="segmentsget"></a>
# **SegmentsGet**
> SegmentDetailsListApi5Envelope SegmentsGet (int? limit = null, int? offset = null, string xElasticEmailImpersonateAs = null)

List Segments

Returns the account's segments, oldest first. The built-in segment 'All Contacts' is not listed; read it by name. An account without marketing features has no segments. Required Access Level: ViewContacts

### Example
```csharp
using System.Collections.Generic;
using System.Diagnostics;
using ElasticEmail.Api;
using ElasticEmail.Client;
using ElasticEmail.Model;

namespace Example
{
    public class SegmentsGetExample
    {
        public static void Main()
        {
            Configuration config = new Configuration();
            config.BasePath = "https://api.elasticemail.com/v5";
            // Configure API key authorization: apikey
            config.AddApiKey("X-Auth-Token", "YOUR_API_KEY");
            // Uncomment below to setup prefix (e.g. Bearer) for API key, if needed
            // config.AddApiKeyPrefix("X-Auth-Token", "Bearer");

            var apiInstance = new SegmentsApi(config);
            var limit = 50;  // int? | How many segments to return. (optional)  (default to 50)
            var offset = 0;  // int? | How many segments to skip. (optional)  (default to 0)
            var xElasticEmailImpersonateAs = "xElasticEmailImpersonateAs_example";  // string | Email of a sub-account of the API key's account. The call then acts on that sub-account, as if made with its own key: for example, an email is sent from the sub-account. Leave it out to act on the key's own account. (optional) 

            try
            {
                // List Segments
                SegmentDetailsListApi5Envelope result = apiInstance.SegmentsGet(limit, offset, xElasticEmailImpersonateAs);
                Debug.WriteLine(result);
            }
            catch (ApiException  e)
            {
                Debug.Print("Exception when calling SegmentsApi.SegmentsGet: " + e.Message);
                Debug.Print("Status Code: " + e.ErrorCode);
                Debug.Print(e.StackTrace);
            }
        }
    }
}
```

#### Using the SegmentsGetWithHttpInfo variant
This returns an ApiResponse object which contains the response data, status code and headers.

```csharp
try
{
    // List Segments
    ApiResponse<SegmentDetailsListApi5Envelope> response = apiInstance.SegmentsGetWithHttpInfo(limit, offset, xElasticEmailImpersonateAs);
    Debug.Write("Status Code: " + response.StatusCode);
    Debug.Write("Response Headers: " + response.Headers);
    Debug.Write("Response Body: " + response.Data);
}
catch (ApiException e)
{
    Debug.Print("Exception when calling SegmentsApi.SegmentsGetWithHttpInfo: " + e.Message);
    Debug.Print("Status Code: " + e.ErrorCode);
    Debug.Print(e.StackTrace);
}
```

### Parameters

| Name | Type | Description | Notes |
|------|------|-------------|-------|
| **limit** | **int?** | How many segments to return. | [optional] [default to 50] |
| **offset** | **int?** | How many segments to skip. | [optional] [default to 0] |
| **xElasticEmailImpersonateAs** | **string** | Email of a sub-account of the API key&#39;s account. The call then acts on that sub-account, as if made with its own key: for example, an email is sent from the sub-account. Leave it out to act on the key&#39;s own account. | [optional]  |

### Return type

[**SegmentDetailsListApi5Envelope**](SegmentDetailsListApi5Envelope.md)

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

<a id="segmentspost"></a>
# **SegmentsPost**
> SegmentDetailsApi5Envelope SegmentsPost (SegmentToAdd segmentToAdd, string xElasticEmailImpersonateAs = null)

Add Segment

Creates a segment from a rule with at least one complete condition. A rule with none, such as All, would select every contact and is refused: campaigns reach every contact through the built-in segment 'All Contacts'. Required Access Level: ModifyContacts

### Example
```csharp
using System.Collections.Generic;
using System.Diagnostics;
using ElasticEmail.Api;
using ElasticEmail.Client;
using ElasticEmail.Model;

namespace Example
{
    public class SegmentsPostExample
    {
        public static void Main()
        {
            Configuration config = new Configuration();
            config.BasePath = "https://api.elasticemail.com/v5";
            // Configure API key authorization: apikey
            config.AddApiKey("X-Auth-Token", "YOUR_API_KEY");
            // Uncomment below to setup prefix (e.g. Bearer) for API key, if needed
            // config.AddApiKeyPrefix("X-Auth-Token", "Bearer");

            var apiInstance = new SegmentsApi(config);
            var segmentToAdd = new SegmentToAdd(); // SegmentToAdd | The segment to create.
            var xElasticEmailImpersonateAs = "xElasticEmailImpersonateAs_example";  // string | Email of a sub-account of the API key's account. The call then acts on that sub-account, as if made with its own key: for example, an email is sent from the sub-account. Leave it out to act on the key's own account. (optional) 

            try
            {
                // Add Segment
                SegmentDetailsApi5Envelope result = apiInstance.SegmentsPost(segmentToAdd, xElasticEmailImpersonateAs);
                Debug.WriteLine(result);
            }
            catch (ApiException  e)
            {
                Debug.Print("Exception when calling SegmentsApi.SegmentsPost: " + e.Message);
                Debug.Print("Status Code: " + e.ErrorCode);
                Debug.Print(e.StackTrace);
            }
        }
    }
}
```

#### Using the SegmentsPostWithHttpInfo variant
This returns an ApiResponse object which contains the response data, status code and headers.

```csharp
try
{
    // Add Segment
    ApiResponse<SegmentDetailsApi5Envelope> response = apiInstance.SegmentsPostWithHttpInfo(segmentToAdd, xElasticEmailImpersonateAs);
    Debug.Write("Status Code: " + response.StatusCode);
    Debug.Write("Response Headers: " + response.Headers);
    Debug.Write("Response Body: " + response.Data);
}
catch (ApiException e)
{
    Debug.Print("Exception when calling SegmentsApi.SegmentsPostWithHttpInfo: " + e.Message);
    Debug.Print("Status Code: " + e.ErrorCode);
    Debug.Print(e.StackTrace);
}
```

### Parameters

| Name | Type | Description | Notes |
|------|------|-------------|-------|
| **segmentToAdd** | [**SegmentToAdd**](SegmentToAdd.md) | The segment to create. |  |
| **xElasticEmailImpersonateAs** | **string** | Email of a sub-account of the API key&#39;s account. The call then acts on that sub-account, as if made with its own key: for example, an email is sent from the sub-account. Leave it out to act on the key&#39;s own account. | [optional]  |

### Return type

[**SegmentDetailsApi5Envelope**](SegmentDetailsApi5Envelope.md)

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

