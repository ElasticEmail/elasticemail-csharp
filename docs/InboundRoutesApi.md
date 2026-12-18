# ElasticEmail.Api.InboundRoutesApi

All URIs are relative to *https://api.elasticemail.com/v5*

| Method | HTTP request | Description |
|--------|--------------|-------------|
| [**InboundroutesByRouteidDelete**](InboundRoutesApi.md#inboundroutesbyrouteiddelete) | **DELETE** /inbound-routes/{routeId} | Delete Inbound Route |
| [**InboundroutesByRouteidGet**](InboundRoutesApi.md#inboundroutesbyrouteidget) | **GET** /inbound-routes/{routeId} | Load Inbound Route |
| [**InboundroutesByRouteidPatch**](InboundRoutesApi.md#inboundroutesbyrouteidpatch) | **PATCH** /inbound-routes/{routeId} | Update Inbound Route |
| [**InboundroutesGet**](InboundRoutesApi.md#inboundroutesget) | **GET** /inbound-routes | List Inbound Routes |
| [**InboundroutesOrderPut**](InboundRoutesApi.md#inboundroutesorderput) | **PUT** /inbound-routes/order | Change Inbound Route Order |
| [**InboundroutesPost**](InboundRoutesApi.md#inboundroutespost) | **POST** /inbound-routes | Add Inbound Route |

<a id="inboundroutesbyrouteiddelete"></a>
# **InboundroutesByRouteidDelete**
> Api5Envelope InboundroutesByRouteidDelete (string routeId, string xElasticEmailImpersonateAs = null)

Delete Inbound Route

Deletes an inbound route. When it was the last EmailAddress route for its domain, Elastic Email stops receiving that domain's mail for the account; the domain's MX record is not changed. Required Access Level: ModifySettings

### Example
```csharp
using System.Collections.Generic;
using System.Diagnostics;
using ElasticEmail.Api;
using ElasticEmail.Client;
using ElasticEmail.Model;

namespace Example
{
    public class InboundroutesByRouteidDeleteExample
    {
        public static void Main()
        {
            Configuration config = new Configuration();
            config.BasePath = "https://api.elasticemail.com/v5";
            // Configure API key authorization: apikey
            config.AddApiKey("X-Auth-Token", "YOUR_API_KEY");
            // Uncomment below to setup prefix (e.g. Bearer) for API key, if needed
            // config.AddApiKeyPrefix("X-Auth-Token", "Bearer");

            var apiInstance = new InboundRoutesApi(config);
            var routeId = "routeId_example";  // string | Identifier of the route (a UUID), as returned when it was added.
            var xElasticEmailImpersonateAs = "xElasticEmailImpersonateAs_example";  // string | Email of a sub-account of the API key's account. The call then acts on that sub-account, as if made with its own key: for example, an email is sent from the sub-account. Leave it out to act on the key's own account. (optional) 

            try
            {
                // Delete Inbound Route
                Api5Envelope result = apiInstance.InboundroutesByRouteidDelete(routeId, xElasticEmailImpersonateAs);
                Debug.WriteLine(result);
            }
            catch (ApiException  e)
            {
                Debug.Print("Exception when calling InboundRoutesApi.InboundroutesByRouteidDelete: " + e.Message);
                Debug.Print("Status Code: " + e.ErrorCode);
                Debug.Print(e.StackTrace);
            }
        }
    }
}
```

#### Using the InboundroutesByRouteidDeleteWithHttpInfo variant
This returns an ApiResponse object which contains the response data, status code and headers.

```csharp
try
{
    // Delete Inbound Route
    ApiResponse<Api5Envelope> response = apiInstance.InboundroutesByRouteidDeleteWithHttpInfo(routeId, xElasticEmailImpersonateAs);
    Debug.Write("Status Code: " + response.StatusCode);
    Debug.Write("Response Headers: " + response.Headers);
    Debug.Write("Response Body: " + response.Data);
}
catch (ApiException e)
{
    Debug.Print("Exception when calling InboundRoutesApi.InboundroutesByRouteidDeleteWithHttpInfo: " + e.Message);
    Debug.Print("Status Code: " + e.ErrorCode);
    Debug.Print(e.StackTrace);
}
```

### Parameters

| Name | Type | Description | Notes |
|------|------|-------------|-------|
| **routeId** | **string** | Identifier of the route (a UUID), as returned when it was added. |  |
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

<a id="inboundroutesbyrouteidget"></a>
# **InboundroutesByRouteidGet**
> InboundRouteDetailsApi5Envelope InboundroutesByRouteidGet (string routeId, string xElasticEmailImpersonateAs = null)

Load Inbound Route

Returns an inbound route, and whether anything stops it from receiving mail: its domain's MX record not leading to Elastic Email, no domain receiving mail for a subject route, or an earlier Stop route matching everything it does. The MX record is looked up on every call, so load the route again to see whether a published record took effect. Required Access Level: ViewSettings

### Example
```csharp
using System.Collections.Generic;
using System.Diagnostics;
using ElasticEmail.Api;
using ElasticEmail.Client;
using ElasticEmail.Model;

namespace Example
{
    public class InboundroutesByRouteidGetExample
    {
        public static void Main()
        {
            Configuration config = new Configuration();
            config.BasePath = "https://api.elasticemail.com/v5";
            // Configure API key authorization: apikey
            config.AddApiKey("X-Auth-Token", "YOUR_API_KEY");
            // Uncomment below to setup prefix (e.g. Bearer) for API key, if needed
            // config.AddApiKeyPrefix("X-Auth-Token", "Bearer");

            var apiInstance = new InboundRoutesApi(config);
            var routeId = "routeId_example";  // string | Identifier of the route (a UUID), as returned when it was added.
            var xElasticEmailImpersonateAs = "xElasticEmailImpersonateAs_example";  // string | Email of a sub-account of the API key's account. The call then acts on that sub-account, as if made with its own key: for example, an email is sent from the sub-account. Leave it out to act on the key's own account. (optional) 

            try
            {
                // Load Inbound Route
                InboundRouteDetailsApi5Envelope result = apiInstance.InboundroutesByRouteidGet(routeId, xElasticEmailImpersonateAs);
                Debug.WriteLine(result);
            }
            catch (ApiException  e)
            {
                Debug.Print("Exception when calling InboundRoutesApi.InboundroutesByRouteidGet: " + e.Message);
                Debug.Print("Status Code: " + e.ErrorCode);
                Debug.Print(e.StackTrace);
            }
        }
    }
}
```

#### Using the InboundroutesByRouteidGetWithHttpInfo variant
This returns an ApiResponse object which contains the response data, status code and headers.

```csharp
try
{
    // Load Inbound Route
    ApiResponse<InboundRouteDetailsApi5Envelope> response = apiInstance.InboundroutesByRouteidGetWithHttpInfo(routeId, xElasticEmailImpersonateAs);
    Debug.Write("Status Code: " + response.StatusCode);
    Debug.Write("Response Headers: " + response.Headers);
    Debug.Write("Response Body: " + response.Data);
}
catch (ApiException e)
{
    Debug.Print("Exception when calling InboundRoutesApi.InboundroutesByRouteidGetWithHttpInfo: " + e.Message);
    Debug.Print("Status Code: " + e.ErrorCode);
    Debug.Print(e.StackTrace);
}
```

### Parameters

| Name | Type | Description | Notes |
|------|------|-------------|-------|
| **routeId** | **string** | Identifier of the route (a UUID), as returned when it was added. |  |
| **xElasticEmailImpersonateAs** | **string** | Email of a sub-account of the API key&#39;s account. The call then acts on that sub-account, as if made with its own key: for example, an email is sent from the sub-account. Leave it out to act on the key&#39;s own account. | [optional]  |

### Return type

[**InboundRouteDetailsApi5Envelope**](InboundRouteDetailsApi5Envelope.md)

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

<a id="inboundroutesbyrouteidpatch"></a>
# **InboundroutesByRouteidPatch**
> InboundRouteDetailsApi5Envelope InboundroutesByRouteidPatch (string routeId, InboundRouteChanges inboundRouteChanges, string xElasticEmailImpersonateAs = null)

Update Inbound Route

Changes an inbound route. Only the fields in the body change: a field left out, or sent as null, keeps its current value. The changed route is then checked as a whole, as when it is added, so changing the filter type may need a new filter, and changing the action to ForwardToEmail a new destination. Its position does not change; use Change Inbound Route Order for that. Required Access Level: ModifySettings

### Example
```csharp
using System.Collections.Generic;
using System.Diagnostics;
using ElasticEmail.Api;
using ElasticEmail.Client;
using ElasticEmail.Model;

namespace Example
{
    public class InboundroutesByRouteidPatchExample
    {
        public static void Main()
        {
            Configuration config = new Configuration();
            config.BasePath = "https://api.elasticemail.com/v5";
            // Configure API key authorization: apikey
            config.AddApiKey("X-Auth-Token", "YOUR_API_KEY");
            // Uncomment below to setup prefix (e.g. Bearer) for API key, if needed
            // config.AddApiKeyPrefix("X-Auth-Token", "Bearer");

            var apiInstance = new InboundRoutesApi(config);
            var routeId = "routeId_example";  // string | Identifier of the route (a UUID), as returned when it was added.
            var inboundRouteChanges = new InboundRouteChanges(); // InboundRouteChanges | Values to change
            var xElasticEmailImpersonateAs = "xElasticEmailImpersonateAs_example";  // string | Email of a sub-account of the API key's account. The call then acts on that sub-account, as if made with its own key: for example, an email is sent from the sub-account. Leave it out to act on the key's own account. (optional) 

            try
            {
                // Update Inbound Route
                InboundRouteDetailsApi5Envelope result = apiInstance.InboundroutesByRouteidPatch(routeId, inboundRouteChanges, xElasticEmailImpersonateAs);
                Debug.WriteLine(result);
            }
            catch (ApiException  e)
            {
                Debug.Print("Exception when calling InboundRoutesApi.InboundroutesByRouteidPatch: " + e.Message);
                Debug.Print("Status Code: " + e.ErrorCode);
                Debug.Print(e.StackTrace);
            }
        }
    }
}
```

#### Using the InboundroutesByRouteidPatchWithHttpInfo variant
This returns an ApiResponse object which contains the response data, status code and headers.

```csharp
try
{
    // Update Inbound Route
    ApiResponse<InboundRouteDetailsApi5Envelope> response = apiInstance.InboundroutesByRouteidPatchWithHttpInfo(routeId, inboundRouteChanges, xElasticEmailImpersonateAs);
    Debug.Write("Status Code: " + response.StatusCode);
    Debug.Write("Response Headers: " + response.Headers);
    Debug.Write("Response Body: " + response.Data);
}
catch (ApiException e)
{
    Debug.Print("Exception when calling InboundRoutesApi.InboundroutesByRouteidPatchWithHttpInfo: " + e.Message);
    Debug.Print("Status Code: " + e.ErrorCode);
    Debug.Print(e.StackTrace);
}
```

### Parameters

| Name | Type | Description | Notes |
|------|------|-------------|-------|
| **routeId** | **string** | Identifier of the route (a UUID), as returned when it was added. |  |
| **inboundRouteChanges** | [**InboundRouteChanges**](InboundRouteChanges.md) | Values to change |  |
| **xElasticEmailImpersonateAs** | **string** | Email of a sub-account of the API key&#39;s account. The call then acts on that sub-account, as if made with its own key: for example, an email is sent from the sub-account. Leave it out to act on the key&#39;s own account. | [optional]  |

### Return type

[**InboundRouteDetailsApi5Envelope**](InboundRouteDetailsApi5Envelope.md)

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

<a id="inboundroutesget"></a>
# **InboundroutesGet**
> InboundRouteDetailsListApi5Envelope InboundroutesGet (int? limit = null, int? offset = null, string xElasticEmailImpersonateAs = null)

List Inbound Routes

Returns the account's inbound routes in the order they run. For each email, every route whose filter matches runs, first to last, until a matching Stop route ends the run; so a Stop route placed first keeps the routes after it from ever seeing what it matches. Whether anything stops a route from receiving mail is answered for one route at a time. Required Access Level: ViewSettings

### Example
```csharp
using System.Collections.Generic;
using System.Diagnostics;
using ElasticEmail.Api;
using ElasticEmail.Client;
using ElasticEmail.Model;

namespace Example
{
    public class InboundroutesGetExample
    {
        public static void Main()
        {
            Configuration config = new Configuration();
            config.BasePath = "https://api.elasticemail.com/v5";
            // Configure API key authorization: apikey
            config.AddApiKey("X-Auth-Token", "YOUR_API_KEY");
            // Uncomment below to setup prefix (e.g. Bearer) for API key, if needed
            // config.AddApiKeyPrefix("X-Auth-Token", "Bearer");

            var apiInstance = new InboundRoutesApi(config);
            var limit = 50;  // int? | How many routes to return. (optional)  (default to 50)
            var offset = 0;  // int? | How many routes to skip. (optional)  (default to 0)
            var xElasticEmailImpersonateAs = "xElasticEmailImpersonateAs_example";  // string | Email of a sub-account of the API key's account. The call then acts on that sub-account, as if made with its own key: for example, an email is sent from the sub-account. Leave it out to act on the key's own account. (optional) 

            try
            {
                // List Inbound Routes
                InboundRouteDetailsListApi5Envelope result = apiInstance.InboundroutesGet(limit, offset, xElasticEmailImpersonateAs);
                Debug.WriteLine(result);
            }
            catch (ApiException  e)
            {
                Debug.Print("Exception when calling InboundRoutesApi.InboundroutesGet: " + e.Message);
                Debug.Print("Status Code: " + e.ErrorCode);
                Debug.Print(e.StackTrace);
            }
        }
    }
}
```

#### Using the InboundroutesGetWithHttpInfo variant
This returns an ApiResponse object which contains the response data, status code and headers.

```csharp
try
{
    // List Inbound Routes
    ApiResponse<InboundRouteDetailsListApi5Envelope> response = apiInstance.InboundroutesGetWithHttpInfo(limit, offset, xElasticEmailImpersonateAs);
    Debug.Write("Status Code: " + response.StatusCode);
    Debug.Write("Response Headers: " + response.Headers);
    Debug.Write("Response Body: " + response.Data);
}
catch (ApiException e)
{
    Debug.Print("Exception when calling InboundRoutesApi.InboundroutesGetWithHttpInfo: " + e.Message);
    Debug.Print("Status Code: " + e.ErrorCode);
    Debug.Print(e.StackTrace);
}
```

### Parameters

| Name | Type | Description | Notes |
|------|------|-------------|-------|
| **limit** | **int?** | How many routes to return. | [optional] [default to 50] |
| **offset** | **int?** | How many routes to skip. | [optional] [default to 0] |
| **xElasticEmailImpersonateAs** | **string** | Email of a sub-account of the API key&#39;s account. The call then acts on that sub-account, as if made with its own key: for example, an email is sent from the sub-account. Leave it out to act on the key&#39;s own account. | [optional]  |

### Return type

[**InboundRouteDetailsListApi5Envelope**](InboundRouteDetailsListApi5Envelope.md)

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

<a id="inboundroutesorderput"></a>
# **InboundroutesOrderPut**
> InboundRouteDetailsListApi5Envelope InboundroutesOrderPut (InboundRouteOrder inboundRouteOrder, string xElasticEmailImpersonateAs = null)

Change Inbound Route Order

Sets the order the account's inbound routes run in, and returns them in that order. Send the ids of all the routes, each once, first to run first. For each email, every route whose filter matches runs in this order until a matching Stop route ends the run, so put a Stop route after the routes that should still see what it matches. Required Access Level: ModifySettings

### Example
```csharp
using System.Collections.Generic;
using System.Diagnostics;
using ElasticEmail.Api;
using ElasticEmail.Client;
using ElasticEmail.Model;

namespace Example
{
    public class InboundroutesOrderPutExample
    {
        public static void Main()
        {
            Configuration config = new Configuration();
            config.BasePath = "https://api.elasticemail.com/v5";
            // Configure API key authorization: apikey
            config.AddApiKey("X-Auth-Token", "YOUR_API_KEY");
            // Uncomment below to setup prefix (e.g. Bearer) for API key, if needed
            // config.AddApiKeyPrefix("X-Auth-Token", "Bearer");

            var apiInstance = new InboundRoutesApi(config);
            var inboundRouteOrder = new InboundRouteOrder(); // InboundRouteOrder | The new order
            var xElasticEmailImpersonateAs = "xElasticEmailImpersonateAs_example";  // string | Email of a sub-account of the API key's account. The call then acts on that sub-account, as if made with its own key: for example, an email is sent from the sub-account. Leave it out to act on the key's own account. (optional) 

            try
            {
                // Change Inbound Route Order
                InboundRouteDetailsListApi5Envelope result = apiInstance.InboundroutesOrderPut(inboundRouteOrder, xElasticEmailImpersonateAs);
                Debug.WriteLine(result);
            }
            catch (ApiException  e)
            {
                Debug.Print("Exception when calling InboundRoutesApi.InboundroutesOrderPut: " + e.Message);
                Debug.Print("Status Code: " + e.ErrorCode);
                Debug.Print(e.StackTrace);
            }
        }
    }
}
```

#### Using the InboundroutesOrderPutWithHttpInfo variant
This returns an ApiResponse object which contains the response data, status code and headers.

```csharp
try
{
    // Change Inbound Route Order
    ApiResponse<InboundRouteDetailsListApi5Envelope> response = apiInstance.InboundroutesOrderPutWithHttpInfo(inboundRouteOrder, xElasticEmailImpersonateAs);
    Debug.Write("Status Code: " + response.StatusCode);
    Debug.Write("Response Headers: " + response.Headers);
    Debug.Write("Response Body: " + response.Data);
}
catch (ApiException e)
{
    Debug.Print("Exception when calling InboundRoutesApi.InboundroutesOrderPutWithHttpInfo: " + e.Message);
    Debug.Print("Status Code: " + e.ErrorCode);
    Debug.Print(e.StackTrace);
}
```

### Parameters

| Name | Type | Description | Notes |
|------|------|-------------|-------|
| **inboundRouteOrder** | [**InboundRouteOrder**](InboundRouteOrder.md) | The new order |  |
| **xElasticEmailImpersonateAs** | **string** | Email of a sub-account of the API key&#39;s account. The call then acts on that sub-account, as if made with its own key: for example, an email is sent from the sub-account. Leave it out to act on the key&#39;s own account. | [optional]  |

### Return type

[**InboundRouteDetailsListApi5Envelope**](InboundRouteDetailsListApi5Envelope.md)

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

<a id="inboundroutespost"></a>
# **InboundroutesPost**
> InboundRouteDetailsApi5Envelope InboundroutesPost (InboundRouteToAdd inboundRouteToAdd, string xElasticEmailImpersonateAs = null)

Add Inbound Route

Adds an inbound route, which runs after the account's existing routes. An EmailAddress route's domain must be one of the account's domains, and starts receiving mail once its MX record leads to Elastic Email; the response says when it does not yet, with the record to publish, and how to send a test email through the route. An account has at most 25 routes, with unique names. Required Access Level: ModifySettings

### Example
```csharp
using System.Collections.Generic;
using System.Diagnostics;
using ElasticEmail.Api;
using ElasticEmail.Client;
using ElasticEmail.Model;

namespace Example
{
    public class InboundroutesPostExample
    {
        public static void Main()
        {
            Configuration config = new Configuration();
            config.BasePath = "https://api.elasticemail.com/v5";
            // Configure API key authorization: apikey
            config.AddApiKey("X-Auth-Token", "YOUR_API_KEY");
            // Uncomment below to setup prefix (e.g. Bearer) for API key, if needed
            // config.AddApiKeyPrefix("X-Auth-Token", "Bearer");

            var apiInstance = new InboundRoutesApi(config);
            var inboundRouteToAdd = new InboundRouteToAdd(); // InboundRouteToAdd | Route to add
            var xElasticEmailImpersonateAs = "xElasticEmailImpersonateAs_example";  // string | Email of a sub-account of the API key's account. The call then acts on that sub-account, as if made with its own key: for example, an email is sent from the sub-account. Leave it out to act on the key's own account. (optional) 

            try
            {
                // Add Inbound Route
                InboundRouteDetailsApi5Envelope result = apiInstance.InboundroutesPost(inboundRouteToAdd, xElasticEmailImpersonateAs);
                Debug.WriteLine(result);
            }
            catch (ApiException  e)
            {
                Debug.Print("Exception when calling InboundRoutesApi.InboundroutesPost: " + e.Message);
                Debug.Print("Status Code: " + e.ErrorCode);
                Debug.Print(e.StackTrace);
            }
        }
    }
}
```

#### Using the InboundroutesPostWithHttpInfo variant
This returns an ApiResponse object which contains the response data, status code and headers.

```csharp
try
{
    // Add Inbound Route
    ApiResponse<InboundRouteDetailsApi5Envelope> response = apiInstance.InboundroutesPostWithHttpInfo(inboundRouteToAdd, xElasticEmailImpersonateAs);
    Debug.Write("Status Code: " + response.StatusCode);
    Debug.Write("Response Headers: " + response.Headers);
    Debug.Write("Response Body: " + response.Data);
}
catch (ApiException e)
{
    Debug.Print("Exception when calling InboundRoutesApi.InboundroutesPostWithHttpInfo: " + e.Message);
    Debug.Print("Status Code: " + e.ErrorCode);
    Debug.Print(e.StackTrace);
}
```

### Parameters

| Name | Type | Description | Notes |
|------|------|-------------|-------|
| **inboundRouteToAdd** | [**InboundRouteToAdd**](InboundRouteToAdd.md) | Route to add |  |
| **xElasticEmailImpersonateAs** | **string** | Email of a sub-account of the API key&#39;s account. The call then acts on that sub-account, as if made with its own key: for example, an email is sent from the sub-account. Leave it out to act on the key&#39;s own account. | [optional]  |

### Return type

[**InboundRouteDetailsApi5Envelope**](InboundRouteDetailsApi5Envelope.md)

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

