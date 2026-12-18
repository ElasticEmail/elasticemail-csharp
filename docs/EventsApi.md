# ElasticEmail.Api.EventsApi

All URIs are relative to *https://api.elasticemail.com/v5*

| Method | HTTP request | Description |
|--------|--------------|-------------|
| [**EventsByTransactionidGet**](EventsApi.md#eventsbytransactionidget) | **GET** /events/{transactionId} | List Transaction Events |
| [**EventsChannelsByNameExportPost**](EventsApi.md#eventschannelsbynameexportpost) | **POST** /events/channels/{name}/export | Export Channel Events |
| [**EventsChannelsByNameGet**](EventsApi.md#eventschannelsbynameget) | **GET** /events/channels/{name} | List Channel Events |
| [**EventsChannelsExportByIdStatusGet**](EventsApi.md#eventschannelsexportbyidstatusget) | **GET** /events/channels/export/{id}/status | Get Channel Event Export Status |
| [**EventsExportByIdStatusGet**](EventsApi.md#eventsexportbyidstatusget) | **GET** /events/export/{id}/status | Get Event Export Status |
| [**EventsExportPost**](EventsApi.md#eventsexportpost) | **POST** /events/export | Export Events |
| [**EventsGet**](EventsApi.md#eventsget) | **GET** /events | List Events |
| [**EventsMessagesByMsgidGet**](EventsApi.md#eventsmessagesbymsgidget) | **GET** /events/messages/{msgid} | Load Message Event History |

<a id="eventsbytransactionidget"></a>
# **EventsByTransactionidGet**
> EventDetailsListApi5Envelope EventsByTransactionidGet (string transactionId, DateTime? from = null, DateTime? to = null, EventOrderBy? orderBy = null, int? limit = null, int? offset = null, string xElasticEmailImpersonateAs = null)

List Transaction Events

Returns a page of delivery and engagement events for one transaction. Follow the page.next operation when page.has_more is true. Required Access Level: ViewReports

### Example
```csharp
using System.Collections.Generic;
using System.Diagnostics;
using ElasticEmail.Api;
using ElasticEmail.Client;
using ElasticEmail.Model;

namespace Example
{
    public class EventsByTransactionidGetExample
    {
        public static void Main()
        {
            Configuration config = new Configuration();
            config.BasePath = "https://api.elasticemail.com/v5";
            // Configure API key authorization: apikey
            config.AddApiKey("X-Auth-Token", "YOUR_API_KEY");
            // Uncomment below to setup prefix (e.g. Bearer) for API key, if needed
            // config.AddApiKeyPrefix("X-Auth-Token", "Bearer");

            var apiInstance = new EventsApi(config);
            var transactionId = "transactionId_example";  // string | Transaction identifier returned when the email was sent.
            var from = DateTime.Parse("2013-10-20T19:20:30+01:00");  // DateTime? | Inclusive RFC 3339 UTC timestamp ending in Z at which to start the range. (optional) 
            var to = DateTime.Parse("2013-10-20T19:20:30+01:00");  // DateTime? | Inclusive RFC 3339 UTC timestamp ending in Z at which to end the range. (optional) 
            var orderBy = (EventOrderBy) "DateDescending";  // EventOrderBy? | Ordering for event timestamps. (optional) 
            var limit = 50;  // int? | How many events to return. (optional)  (default to 50)
            var offset = 0;  // int? | How many matching events to skip. (optional)  (default to 0)
            var xElasticEmailImpersonateAs = "xElasticEmailImpersonateAs_example";  // string | Email of a sub-account of the API key's account. The call then acts on that sub-account, as if made with its own key: for example, an email is sent from the sub-account. Leave it out to act on the key's own account. (optional) 

            try
            {
                // List Transaction Events
                EventDetailsListApi5Envelope result = apiInstance.EventsByTransactionidGet(transactionId, from, to, orderBy, limit, offset, xElasticEmailImpersonateAs);
                Debug.WriteLine(result);
            }
            catch (ApiException  e)
            {
                Debug.Print("Exception when calling EventsApi.EventsByTransactionidGet: " + e.Message);
                Debug.Print("Status Code: " + e.ErrorCode);
                Debug.Print(e.StackTrace);
            }
        }
    }
}
```

#### Using the EventsByTransactionidGetWithHttpInfo variant
This returns an ApiResponse object which contains the response data, status code and headers.

```csharp
try
{
    // List Transaction Events
    ApiResponse<EventDetailsListApi5Envelope> response = apiInstance.EventsByTransactionidGetWithHttpInfo(transactionId, from, to, orderBy, limit, offset, xElasticEmailImpersonateAs);
    Debug.Write("Status Code: " + response.StatusCode);
    Debug.Write("Response Headers: " + response.Headers);
    Debug.Write("Response Body: " + response.Data);
}
catch (ApiException e)
{
    Debug.Print("Exception when calling EventsApi.EventsByTransactionidGetWithHttpInfo: " + e.Message);
    Debug.Print("Status Code: " + e.ErrorCode);
    Debug.Print(e.StackTrace);
}
```

### Parameters

| Name | Type | Description | Notes |
|------|------|-------------|-------|
| **transactionId** | **string** | Transaction identifier returned when the email was sent. |  |
| **from** | **DateTime?** | Inclusive RFC 3339 UTC timestamp ending in Z at which to start the range. | [optional]  |
| **to** | **DateTime?** | Inclusive RFC 3339 UTC timestamp ending in Z at which to end the range. | [optional]  |
| **orderBy** | **EventOrderBy?** | Ordering for event timestamps. | [optional]  |
| **limit** | **int?** | How many events to return. | [optional] [default to 50] |
| **offset** | **int?** | How many matching events to skip. | [optional] [default to 0] |
| **xElasticEmailImpersonateAs** | **string** | Email of a sub-account of the API key&#39;s account. The call then acts on that sub-account, as if made with its own key: for example, an email is sent from the sub-account. Leave it out to act on the key&#39;s own account. | [optional]  |

### Return type

[**EventDetailsListApi5Envelope**](EventDetailsListApi5Envelope.md)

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

<a id="eventschannelsbynameexportpost"></a>
# **EventsChannelsByNameExportPost**
> EventExportApi5Envelope EventsChannelsByNameExportPost (string name, List<EventType> eventTypes = null, DateTime? from = null, DateTime? to = null, EventExportFileFormat? fileFormat = null, EventExportCompressionFormat? compressionFormat = null, string fileName = null, string xElasticEmailImpersonateAs = null)

Export Channel Events

Starts an asynchronous export of delivery and engagement events for one channel. Poll the returned status operation until the export is Ready. Required Access Level: Export

### Example
```csharp
using System.Collections.Generic;
using System.Diagnostics;
using ElasticEmail.Api;
using ElasticEmail.Client;
using ElasticEmail.Model;

namespace Example
{
    public class EventsChannelsByNameExportPostExample
    {
        public static void Main()
        {
            Configuration config = new Configuration();
            config.BasePath = "https://api.elasticemail.com/v5";
            // Configure API key authorization: apikey
            config.AddApiKey("X-Auth-Token", "YOUR_API_KEY");
            // Uncomment below to setup prefix (e.g. Bearer) for API key, if needed
            // config.AddApiKeyPrefix("X-Auth-Token", "Bearer");

            var apiInstance = new EventsApi(config);
            var name = "name_example";  // string | Name of the channel whose events are exported.
            var eventTypes = new List<EventType>(); // List<EventType> | Event types to include. Omit to include every public event type. (optional) 
            var from = DateTime.Parse("2013-10-20T19:20:30+01:00");  // DateTime? | Inclusive RFC 3339 UTC timestamp ending in Z at which to start the range. (optional) 
            var to = DateTime.Parse("2013-10-20T19:20:30+01:00");  // DateTime? | Inclusive RFC 3339 UTC timestamp ending in Z at which to end the range. (optional) 
            var fileFormat = (EventExportFileFormat) "Csv";  // EventExportFileFormat? | Format of the generated export file. (optional) 
            var compressionFormat = (EventExportCompressionFormat) "None";  // EventExportCompressionFormat? | Compression applied to the generated export file. (optional) 
            var fileName = "fileName_example";  // string | Optional name for the generated export file. (optional) 
            var xElasticEmailImpersonateAs = "xElasticEmailImpersonateAs_example";  // string | Email of a sub-account of the API key's account. The call then acts on that sub-account, as if made with its own key: for example, an email is sent from the sub-account. Leave it out to act on the key's own account. (optional) 

            try
            {
                // Export Channel Events
                EventExportApi5Envelope result = apiInstance.EventsChannelsByNameExportPost(name, eventTypes, from, to, fileFormat, compressionFormat, fileName, xElasticEmailImpersonateAs);
                Debug.WriteLine(result);
            }
            catch (ApiException  e)
            {
                Debug.Print("Exception when calling EventsApi.EventsChannelsByNameExportPost: " + e.Message);
                Debug.Print("Status Code: " + e.ErrorCode);
                Debug.Print(e.StackTrace);
            }
        }
    }
}
```

#### Using the EventsChannelsByNameExportPostWithHttpInfo variant
This returns an ApiResponse object which contains the response data, status code and headers.

```csharp
try
{
    // Export Channel Events
    ApiResponse<EventExportApi5Envelope> response = apiInstance.EventsChannelsByNameExportPostWithHttpInfo(name, eventTypes, from, to, fileFormat, compressionFormat, fileName, xElasticEmailImpersonateAs);
    Debug.Write("Status Code: " + response.StatusCode);
    Debug.Write("Response Headers: " + response.Headers);
    Debug.Write("Response Body: " + response.Data);
}
catch (ApiException e)
{
    Debug.Print("Exception when calling EventsApi.EventsChannelsByNameExportPostWithHttpInfo: " + e.Message);
    Debug.Print("Status Code: " + e.ErrorCode);
    Debug.Print(e.StackTrace);
}
```

### Parameters

| Name | Type | Description | Notes |
|------|------|-------------|-------|
| **name** | **string** | Name of the channel whose events are exported. |  |
| **eventTypes** | [**List&lt;EventType&gt;**](EventType.md) | Event types to include. Omit to include every public event type. | [optional]  |
| **from** | **DateTime?** | Inclusive RFC 3339 UTC timestamp ending in Z at which to start the range. | [optional]  |
| **to** | **DateTime?** | Inclusive RFC 3339 UTC timestamp ending in Z at which to end the range. | [optional]  |
| **fileFormat** | **EventExportFileFormat?** | Format of the generated export file. | [optional]  |
| **compressionFormat** | **EventExportCompressionFormat?** | Compression applied to the generated export file. | [optional]  |
| **fileName** | **string** | Optional name for the generated export file. | [optional]  |
| **xElasticEmailImpersonateAs** | **string** | Email of a sub-account of the API key&#39;s account. The call then acts on that sub-account, as if made with its own key: for example, an email is sent from the sub-account. Leave it out to act on the key&#39;s own account. | [optional]  |

### Return type

[**EventExportApi5Envelope**](EventExportApi5Envelope.md)

### Authorization

[apikey](../README.md#apikey)

### HTTP request headers

 - **Content-Type**: Not defined
 - **Accept**: application/json, application/problem+json


### HTTP response details
| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **202** | Accepted |  * Location -  <br>  |
| **0** | The call could not be completed. See &#x60;code&#x60; for the reason and &#x60;type&#x60; for its documentation. |  -  |

[[Back to top]](#) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to Model list]](../README.md#documentation-for-models) [[Back to README]](../README.md)

<a id="eventschannelsbynameget"></a>
# **EventsChannelsByNameGet**
> EventDetailsListApi5Envelope EventsChannelsByNameGet (string name, List<EventType> eventTypes = null, DateTime? from = null, DateTime? to = null, EventOrderBy? orderBy = null, int? limit = null, int? offset = null, string xElasticEmailImpersonateAs = null)

List Channel Events

Returns a page of delivery and engagement events for one channel. Follow the page.next operation when page.has_more is true. Required Access Level: ViewReports

### Example
```csharp
using System.Collections.Generic;
using System.Diagnostics;
using ElasticEmail.Api;
using ElasticEmail.Client;
using ElasticEmail.Model;

namespace Example
{
    public class EventsChannelsByNameGetExample
    {
        public static void Main()
        {
            Configuration config = new Configuration();
            config.BasePath = "https://api.elasticemail.com/v5";
            // Configure API key authorization: apikey
            config.AddApiKey("X-Auth-Token", "YOUR_API_KEY");
            // Uncomment below to setup prefix (e.g. Bearer) for API key, if needed
            // config.AddApiKeyPrefix("X-Auth-Token", "Bearer");

            var apiInstance = new EventsApi(config);
            var name = "name_example";  // string | Name of the channel whose events are returned.
            var eventTypes = new List<EventType>(); // List<EventType> | Event types to include. Omit to include every public event type. (optional) 
            var from = DateTime.Parse("2013-10-20T19:20:30+01:00");  // DateTime? | Inclusive RFC 3339 UTC timestamp ending in Z at which to start the range. (optional) 
            var to = DateTime.Parse("2013-10-20T19:20:30+01:00");  // DateTime? | Inclusive RFC 3339 UTC timestamp ending in Z at which to end the range. (optional) 
            var orderBy = (EventOrderBy) "DateDescending";  // EventOrderBy? | Ordering for event timestamps. (optional) 
            var limit = 50;  // int? | How many events to return. (optional)  (default to 50)
            var offset = 0;  // int? | How many matching events to skip. (optional)  (default to 0)
            var xElasticEmailImpersonateAs = "xElasticEmailImpersonateAs_example";  // string | Email of a sub-account of the API key's account. The call then acts on that sub-account, as if made with its own key: for example, an email is sent from the sub-account. Leave it out to act on the key's own account. (optional) 

            try
            {
                // List Channel Events
                EventDetailsListApi5Envelope result = apiInstance.EventsChannelsByNameGet(name, eventTypes, from, to, orderBy, limit, offset, xElasticEmailImpersonateAs);
                Debug.WriteLine(result);
            }
            catch (ApiException  e)
            {
                Debug.Print("Exception when calling EventsApi.EventsChannelsByNameGet: " + e.Message);
                Debug.Print("Status Code: " + e.ErrorCode);
                Debug.Print(e.StackTrace);
            }
        }
    }
}
```

#### Using the EventsChannelsByNameGetWithHttpInfo variant
This returns an ApiResponse object which contains the response data, status code and headers.

```csharp
try
{
    // List Channel Events
    ApiResponse<EventDetailsListApi5Envelope> response = apiInstance.EventsChannelsByNameGetWithHttpInfo(name, eventTypes, from, to, orderBy, limit, offset, xElasticEmailImpersonateAs);
    Debug.Write("Status Code: " + response.StatusCode);
    Debug.Write("Response Headers: " + response.Headers);
    Debug.Write("Response Body: " + response.Data);
}
catch (ApiException e)
{
    Debug.Print("Exception when calling EventsApi.EventsChannelsByNameGetWithHttpInfo: " + e.Message);
    Debug.Print("Status Code: " + e.ErrorCode);
    Debug.Print(e.StackTrace);
}
```

### Parameters

| Name | Type | Description | Notes |
|------|------|-------------|-------|
| **name** | **string** | Name of the channel whose events are returned. |  |
| **eventTypes** | [**List&lt;EventType&gt;**](EventType.md) | Event types to include. Omit to include every public event type. | [optional]  |
| **from** | **DateTime?** | Inclusive RFC 3339 UTC timestamp ending in Z at which to start the range. | [optional]  |
| **to** | **DateTime?** | Inclusive RFC 3339 UTC timestamp ending in Z at which to end the range. | [optional]  |
| **orderBy** | **EventOrderBy?** | Ordering for event timestamps. | [optional]  |
| **limit** | **int?** | How many events to return. | [optional] [default to 50] |
| **offset** | **int?** | How many matching events to skip. | [optional] [default to 0] |
| **xElasticEmailImpersonateAs** | **string** | Email of a sub-account of the API key&#39;s account. The call then acts on that sub-account, as if made with its own key: for example, an email is sent from the sub-account. Leave it out to act on the key&#39;s own account. | [optional]  |

### Return type

[**EventDetailsListApi5Envelope**](EventDetailsListApi5Envelope.md)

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

<a id="eventschannelsexportbyidstatusget"></a>
# **EventsChannelsExportByIdStatusGet**
> EventExportStatusApi5Envelope EventsChannelsExportByIdStatusGet (Guid id, string xElasticEmailImpersonateAs = null)

Get Channel Event Export Status

Returns the current status of a channel event export. Required Access Level: Export

### Example
```csharp
using System.Collections.Generic;
using System.Diagnostics;
using ElasticEmail.Api;
using ElasticEmail.Client;
using ElasticEmail.Model;

namespace Example
{
    public class EventsChannelsExportByIdStatusGetExample
    {
        public static void Main()
        {
            Configuration config = new Configuration();
            config.BasePath = "https://api.elasticemail.com/v5";
            // Configure API key authorization: apikey
            config.AddApiKey("X-Auth-Token", "YOUR_API_KEY");
            // Uncomment below to setup prefix (e.g. Bearer) for API key, if needed
            // config.AddApiKeyPrefix("X-Auth-Token", "Bearer");

            var apiInstance = new EventsApi(config);
            var id = "id_example";  // Guid | Export identifier returned when the export was started.
            var xElasticEmailImpersonateAs = "xElasticEmailImpersonateAs_example";  // string | Email of a sub-account of the API key's account. The call then acts on that sub-account, as if made with its own key: for example, an email is sent from the sub-account. Leave it out to act on the key's own account. (optional) 

            try
            {
                // Get Channel Event Export Status
                EventExportStatusApi5Envelope result = apiInstance.EventsChannelsExportByIdStatusGet(id, xElasticEmailImpersonateAs);
                Debug.WriteLine(result);
            }
            catch (ApiException  e)
            {
                Debug.Print("Exception when calling EventsApi.EventsChannelsExportByIdStatusGet: " + e.Message);
                Debug.Print("Status Code: " + e.ErrorCode);
                Debug.Print(e.StackTrace);
            }
        }
    }
}
```

#### Using the EventsChannelsExportByIdStatusGetWithHttpInfo variant
This returns an ApiResponse object which contains the response data, status code and headers.

```csharp
try
{
    // Get Channel Event Export Status
    ApiResponse<EventExportStatusApi5Envelope> response = apiInstance.EventsChannelsExportByIdStatusGetWithHttpInfo(id, xElasticEmailImpersonateAs);
    Debug.Write("Status Code: " + response.StatusCode);
    Debug.Write("Response Headers: " + response.Headers);
    Debug.Write("Response Body: " + response.Data);
}
catch (ApiException e)
{
    Debug.Print("Exception when calling EventsApi.EventsChannelsExportByIdStatusGetWithHttpInfo: " + e.Message);
    Debug.Print("Status Code: " + e.ErrorCode);
    Debug.Print(e.StackTrace);
}
```

### Parameters

| Name | Type | Description | Notes |
|------|------|-------------|-------|
| **id** | **Guid** | Export identifier returned when the export was started. |  |
| **xElasticEmailImpersonateAs** | **string** | Email of a sub-account of the API key&#39;s account. The call then acts on that sub-account, as if made with its own key: for example, an email is sent from the sub-account. Leave it out to act on the key&#39;s own account. | [optional]  |

### Return type

[**EventExportStatusApi5Envelope**](EventExportStatusApi5Envelope.md)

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

<a id="eventsexportbyidstatusget"></a>
# **EventsExportByIdStatusGet**
> EventExportStatusApi5Envelope EventsExportByIdStatusGet (Guid id, string xElasticEmailImpersonateAs = null)

Get Event Export Status

Returns the current status of an account event export. Required Access Level: Export

### Example
```csharp
using System.Collections.Generic;
using System.Diagnostics;
using ElasticEmail.Api;
using ElasticEmail.Client;
using ElasticEmail.Model;

namespace Example
{
    public class EventsExportByIdStatusGetExample
    {
        public static void Main()
        {
            Configuration config = new Configuration();
            config.BasePath = "https://api.elasticemail.com/v5";
            // Configure API key authorization: apikey
            config.AddApiKey("X-Auth-Token", "YOUR_API_KEY");
            // Uncomment below to setup prefix (e.g. Bearer) for API key, if needed
            // config.AddApiKeyPrefix("X-Auth-Token", "Bearer");

            var apiInstance = new EventsApi(config);
            var id = "id_example";  // Guid | Export identifier returned when the export was started.
            var xElasticEmailImpersonateAs = "xElasticEmailImpersonateAs_example";  // string | Email of a sub-account of the API key's account. The call then acts on that sub-account, as if made with its own key: for example, an email is sent from the sub-account. Leave it out to act on the key's own account. (optional) 

            try
            {
                // Get Event Export Status
                EventExportStatusApi5Envelope result = apiInstance.EventsExportByIdStatusGet(id, xElasticEmailImpersonateAs);
                Debug.WriteLine(result);
            }
            catch (ApiException  e)
            {
                Debug.Print("Exception when calling EventsApi.EventsExportByIdStatusGet: " + e.Message);
                Debug.Print("Status Code: " + e.ErrorCode);
                Debug.Print(e.StackTrace);
            }
        }
    }
}
```

#### Using the EventsExportByIdStatusGetWithHttpInfo variant
This returns an ApiResponse object which contains the response data, status code and headers.

```csharp
try
{
    // Get Event Export Status
    ApiResponse<EventExportStatusApi5Envelope> response = apiInstance.EventsExportByIdStatusGetWithHttpInfo(id, xElasticEmailImpersonateAs);
    Debug.Write("Status Code: " + response.StatusCode);
    Debug.Write("Response Headers: " + response.Headers);
    Debug.Write("Response Body: " + response.Data);
}
catch (ApiException e)
{
    Debug.Print("Exception when calling EventsApi.EventsExportByIdStatusGetWithHttpInfo: " + e.Message);
    Debug.Print("Status Code: " + e.ErrorCode);
    Debug.Print(e.StackTrace);
}
```

### Parameters

| Name | Type | Description | Notes |
|------|------|-------------|-------|
| **id** | **Guid** | Export identifier returned when the export was started. |  |
| **xElasticEmailImpersonateAs** | **string** | Email of a sub-account of the API key&#39;s account. The call then acts on that sub-account, as if made with its own key: for example, an email is sent from the sub-account. Leave it out to act on the key&#39;s own account. | [optional]  |

### Return type

[**EventExportStatusApi5Envelope**](EventExportStatusApi5Envelope.md)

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

<a id="eventsexportpost"></a>
# **EventsExportPost**
> EventExportApi5Envelope EventsExportPost (List<EventType> eventTypes = null, DateTime? from = null, DateTime? to = null, EventExportFileFormat? fileFormat = null, EventExportCompressionFormat? compressionFormat = null, string fileName = null, string xElasticEmailImpersonateAs = null)

Export Events

Starts an asynchronous export of account delivery and engagement events. Poll the returned status operation until the export is Ready. Required Access Level: Export

### Example
```csharp
using System.Collections.Generic;
using System.Diagnostics;
using ElasticEmail.Api;
using ElasticEmail.Client;
using ElasticEmail.Model;

namespace Example
{
    public class EventsExportPostExample
    {
        public static void Main()
        {
            Configuration config = new Configuration();
            config.BasePath = "https://api.elasticemail.com/v5";
            // Configure API key authorization: apikey
            config.AddApiKey("X-Auth-Token", "YOUR_API_KEY");
            // Uncomment below to setup prefix (e.g. Bearer) for API key, if needed
            // config.AddApiKeyPrefix("X-Auth-Token", "Bearer");

            var apiInstance = new EventsApi(config);
            var eventTypes = new List<EventType>(); // List<EventType> | Event types to include. Omit to include every public event type. (optional) 
            var from = DateTime.Parse("2013-10-20T19:20:30+01:00");  // DateTime? | Inclusive RFC 3339 UTC timestamp ending in Z at which to start the range. (optional) 
            var to = DateTime.Parse("2013-10-20T19:20:30+01:00");  // DateTime? | Inclusive RFC 3339 UTC timestamp ending in Z at which to end the range. (optional) 
            var fileFormat = (EventExportFileFormat) "Csv";  // EventExportFileFormat? | Format of the generated export file. (optional) 
            var compressionFormat = (EventExportCompressionFormat) "None";  // EventExportCompressionFormat? | Compression applied to the generated export file. (optional) 
            var fileName = "fileName_example";  // string | Optional name for the generated export file. (optional) 
            var xElasticEmailImpersonateAs = "xElasticEmailImpersonateAs_example";  // string | Email of a sub-account of the API key's account. The call then acts on that sub-account, as if made with its own key: for example, an email is sent from the sub-account. Leave it out to act on the key's own account. (optional) 

            try
            {
                // Export Events
                EventExportApi5Envelope result = apiInstance.EventsExportPost(eventTypes, from, to, fileFormat, compressionFormat, fileName, xElasticEmailImpersonateAs);
                Debug.WriteLine(result);
            }
            catch (ApiException  e)
            {
                Debug.Print("Exception when calling EventsApi.EventsExportPost: " + e.Message);
                Debug.Print("Status Code: " + e.ErrorCode);
                Debug.Print(e.StackTrace);
            }
        }
    }
}
```

#### Using the EventsExportPostWithHttpInfo variant
This returns an ApiResponse object which contains the response data, status code and headers.

```csharp
try
{
    // Export Events
    ApiResponse<EventExportApi5Envelope> response = apiInstance.EventsExportPostWithHttpInfo(eventTypes, from, to, fileFormat, compressionFormat, fileName, xElasticEmailImpersonateAs);
    Debug.Write("Status Code: " + response.StatusCode);
    Debug.Write("Response Headers: " + response.Headers);
    Debug.Write("Response Body: " + response.Data);
}
catch (ApiException e)
{
    Debug.Print("Exception when calling EventsApi.EventsExportPostWithHttpInfo: " + e.Message);
    Debug.Print("Status Code: " + e.ErrorCode);
    Debug.Print(e.StackTrace);
}
```

### Parameters

| Name | Type | Description | Notes |
|------|------|-------------|-------|
| **eventTypes** | [**List&lt;EventType&gt;**](EventType.md) | Event types to include. Omit to include every public event type. | [optional]  |
| **from** | **DateTime?** | Inclusive RFC 3339 UTC timestamp ending in Z at which to start the range. | [optional]  |
| **to** | **DateTime?** | Inclusive RFC 3339 UTC timestamp ending in Z at which to end the range. | [optional]  |
| **fileFormat** | **EventExportFileFormat?** | Format of the generated export file. | [optional]  |
| **compressionFormat** | **EventExportCompressionFormat?** | Compression applied to the generated export file. | [optional]  |
| **fileName** | **string** | Optional name for the generated export file. | [optional]  |
| **xElasticEmailImpersonateAs** | **string** | Email of a sub-account of the API key&#39;s account. The call then acts on that sub-account, as if made with its own key: for example, an email is sent from the sub-account. Leave it out to act on the key&#39;s own account. | [optional]  |

### Return type

[**EventExportApi5Envelope**](EventExportApi5Envelope.md)

### Authorization

[apikey](../README.md#apikey)

### HTTP request headers

 - **Content-Type**: Not defined
 - **Accept**: application/json, application/problem+json


### HTTP response details
| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **202** | Accepted |  * Location -  <br>  |
| **0** | The call could not be completed. See &#x60;code&#x60; for the reason and &#x60;type&#x60; for its documentation. |  -  |

[[Back to top]](#) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to Model list]](../README.md#documentation-for-models) [[Back to README]](../README.md)

<a id="eventsget"></a>
# **EventsGet**
> EventDetailsListApi5Envelope EventsGet (List<EventType> eventTypes = null, DateTime? from = null, DateTime? to = null, EventOrderBy? orderBy = null, int? limit = null, int? offset = null, string xElasticEmailImpersonateAs = null)

List Events

Returns a page of delivery and engagement events for the account. Follow the page.next operation when page.has_more is true. Required Access Level: ViewReports

### Example
```csharp
using System.Collections.Generic;
using System.Diagnostics;
using ElasticEmail.Api;
using ElasticEmail.Client;
using ElasticEmail.Model;

namespace Example
{
    public class EventsGetExample
    {
        public static void Main()
        {
            Configuration config = new Configuration();
            config.BasePath = "https://api.elasticemail.com/v5";
            // Configure API key authorization: apikey
            config.AddApiKey("X-Auth-Token", "YOUR_API_KEY");
            // Uncomment below to setup prefix (e.g. Bearer) for API key, if needed
            // config.AddApiKeyPrefix("X-Auth-Token", "Bearer");

            var apiInstance = new EventsApi(config);
            var eventTypes = new List<EventType>(); // List<EventType> | Event types to include. Omit to include every public event type. (optional) 
            var from = DateTime.Parse("2013-10-20T19:20:30+01:00");  // DateTime? | Inclusive RFC 3339 UTC timestamp ending in Z at which to start the range. (optional) 
            var to = DateTime.Parse("2013-10-20T19:20:30+01:00");  // DateTime? | Inclusive RFC 3339 UTC timestamp ending in Z at which to end the range. (optional) 
            var orderBy = (EventOrderBy) "DateDescending";  // EventOrderBy? | Ordering for event timestamps. (optional) 
            var limit = 50;  // int? | How many events to return. (optional)  (default to 50)
            var offset = 0;  // int? | How many matching events to skip. (optional)  (default to 0)
            var xElasticEmailImpersonateAs = "xElasticEmailImpersonateAs_example";  // string | Email of a sub-account of the API key's account. The call then acts on that sub-account, as if made with its own key: for example, an email is sent from the sub-account. Leave it out to act on the key's own account. (optional) 

            try
            {
                // List Events
                EventDetailsListApi5Envelope result = apiInstance.EventsGet(eventTypes, from, to, orderBy, limit, offset, xElasticEmailImpersonateAs);
                Debug.WriteLine(result);
            }
            catch (ApiException  e)
            {
                Debug.Print("Exception when calling EventsApi.EventsGet: " + e.Message);
                Debug.Print("Status Code: " + e.ErrorCode);
                Debug.Print(e.StackTrace);
            }
        }
    }
}
```

#### Using the EventsGetWithHttpInfo variant
This returns an ApiResponse object which contains the response data, status code and headers.

```csharp
try
{
    // List Events
    ApiResponse<EventDetailsListApi5Envelope> response = apiInstance.EventsGetWithHttpInfo(eventTypes, from, to, orderBy, limit, offset, xElasticEmailImpersonateAs);
    Debug.Write("Status Code: " + response.StatusCode);
    Debug.Write("Response Headers: " + response.Headers);
    Debug.Write("Response Body: " + response.Data);
}
catch (ApiException e)
{
    Debug.Print("Exception when calling EventsApi.EventsGetWithHttpInfo: " + e.Message);
    Debug.Print("Status Code: " + e.ErrorCode);
    Debug.Print(e.StackTrace);
}
```

### Parameters

| Name | Type | Description | Notes |
|------|------|-------------|-------|
| **eventTypes** | [**List&lt;EventType&gt;**](EventType.md) | Event types to include. Omit to include every public event type. | [optional]  |
| **from** | **DateTime?** | Inclusive RFC 3339 UTC timestamp ending in Z at which to start the range. | [optional]  |
| **to** | **DateTime?** | Inclusive RFC 3339 UTC timestamp ending in Z at which to end the range. | [optional]  |
| **orderBy** | **EventOrderBy?** | Ordering for event timestamps. | [optional]  |
| **limit** | **int?** | How many events to return. | [optional] [default to 50] |
| **offset** | **int?** | How many matching events to skip. | [optional] [default to 0] |
| **xElasticEmailImpersonateAs** | **string** | Email of a sub-account of the API key&#39;s account. The call then acts on that sub-account, as if made with its own key: for example, an email is sent from the sub-account. Leave it out to act on the key&#39;s own account. | [optional]  |

### Return type

[**EventDetailsListApi5Envelope**](EventDetailsListApi5Envelope.md)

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

<a id="eventsmessagesbymsgidget"></a>
# **EventsMessagesByMsgidGet**
> MessageEventHistoryApi5Envelope EventsMessagesByMsgidGet (string msgid, string xElasticEmailImpersonateAs = null)

Load Message Event History

Returns the complete retained event history for one message ID. When the retained partition exists but no event has arrived yet, the response is Pending and its poll tells the caller how to wait. A false EventHorizon.HistoryComplete means delivery is still pending or the message's log partition has expired; inspect EventHorizon.Detail to distinguish them. Required Access Level: ViewReports

### Example
```csharp
using System.Collections.Generic;
using System.Diagnostics;
using ElasticEmail.Api;
using ElasticEmail.Client;
using ElasticEmail.Model;

namespace Example
{
    public class EventsMessagesByMsgidGetExample
    {
        public static void Main()
        {
            Configuration config = new Configuration();
            config.BasePath = "https://api.elasticemail.com/v5";
            // Configure API key authorization: apikey
            config.AddApiKey("X-Auth-Token", "YOUR_API_KEY");
            // Uncomment below to setup prefix (e.g. Bearer) for API key, if needed
            // config.AddApiKeyPrefix("X-Auth-Token", "Bearer");

            var apiInstance = new EventsApi(config);
            var msgid = "msgid_example";  // string | Message identifier returned when the email was sent.
            var xElasticEmailImpersonateAs = "xElasticEmailImpersonateAs_example";  // string | Email of a sub-account of the API key's account. The call then acts on that sub-account, as if made with its own key: for example, an email is sent from the sub-account. Leave it out to act on the key's own account. (optional) 

            try
            {
                // Load Message Event History
                MessageEventHistoryApi5Envelope result = apiInstance.EventsMessagesByMsgidGet(msgid, xElasticEmailImpersonateAs);
                Debug.WriteLine(result);
            }
            catch (ApiException  e)
            {
                Debug.Print("Exception when calling EventsApi.EventsMessagesByMsgidGet: " + e.Message);
                Debug.Print("Status Code: " + e.ErrorCode);
                Debug.Print(e.StackTrace);
            }
        }
    }
}
```

#### Using the EventsMessagesByMsgidGetWithHttpInfo variant
This returns an ApiResponse object which contains the response data, status code and headers.

```csharp
try
{
    // Load Message Event History
    ApiResponse<MessageEventHistoryApi5Envelope> response = apiInstance.EventsMessagesByMsgidGetWithHttpInfo(msgid, xElasticEmailImpersonateAs);
    Debug.Write("Status Code: " + response.StatusCode);
    Debug.Write("Response Headers: " + response.Headers);
    Debug.Write("Response Body: " + response.Data);
}
catch (ApiException e)
{
    Debug.Print("Exception when calling EventsApi.EventsMessagesByMsgidGetWithHttpInfo: " + e.Message);
    Debug.Print("Status Code: " + e.ErrorCode);
    Debug.Print(e.StackTrace);
}
```

### Parameters

| Name | Type | Description | Notes |
|------|------|-------------|-------|
| **msgid** | **string** | Message identifier returned when the email was sent. |  |
| **xElasticEmailImpersonateAs** | **string** | Email of a sub-account of the API key&#39;s account. The call then acts on that sub-account, as if made with its own key: for example, an email is sent from the sub-account. Leave it out to act on the key&#39;s own account. | [optional]  |

### Return type

[**MessageEventHistoryApi5Envelope**](MessageEventHistoryApi5Envelope.md)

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

