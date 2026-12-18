# ElasticEmail.Api.StatisticsApi

All URIs are relative to *https://api.elasticemail.com/v5*

| Method | HTTP request | Description |
|--------|--------------|-------------|
| [**StatisticsCampaignsByNameGet**](StatisticsApi.md#statisticscampaignsbynameget) | **GET** /statistics/campaigns/{name} | Load Campaign Statistics |
| [**StatisticsCampaignsGet**](StatisticsApi.md#statisticscampaignsget) | **GET** /statistics/campaigns | List Campaign Statistics |
| [**StatisticsChannelsByNameGet**](StatisticsApi.md#statisticschannelsbynameget) | **GET** /statistics/channels/{name} | Load Channel Statistics |
| [**StatisticsChannelsGet**](StatisticsApi.md#statisticschannelsget) | **GET** /statistics/channels | List Channel Statistics |
| [**StatisticsGet**](StatisticsApi.md#statisticsget) | **GET** /statistics | Load Account Statistics |

<a id="statisticscampaignsbynameget"></a>
# **StatisticsCampaignsByNameGet**
> ChannelStatisticsSummaryApi5Envelope StatisticsCampaignsByNameGet (string name, string xElasticEmailImpersonateAs = null)

Load Campaign Statistics

Returns delivery and engagement totals for one campaign. Required Access Level: ViewChannels

### Example
```csharp
using System.Collections.Generic;
using System.Diagnostics;
using ElasticEmail.Api;
using ElasticEmail.Client;
using ElasticEmail.Model;

namespace Example
{
    public class StatisticsCampaignsByNameGetExample
    {
        public static void Main()
        {
            Configuration config = new Configuration();
            config.BasePath = "https://api.elasticemail.com/v5";
            // Configure API key authorization: apikey
            config.AddApiKey("X-Auth-Token", "YOUR_API_KEY");
            // Uncomment below to setup prefix (e.g. Bearer) for API key, if needed
            // config.AddApiKeyPrefix("X-Auth-Token", "Bearer");

            var apiInstance = new StatisticsApi(config);
            var name = "name_example";  // string | Name of the campaign to retrieve.
            var xElasticEmailImpersonateAs = "xElasticEmailImpersonateAs_example";  // string | Email of a sub-account of the API key's account. The call then acts on that sub-account, as if made with its own key: for example, an email is sent from the sub-account. Leave it out to act on the key's own account. (optional) 

            try
            {
                // Load Campaign Statistics
                ChannelStatisticsSummaryApi5Envelope result = apiInstance.StatisticsCampaignsByNameGet(name, xElasticEmailImpersonateAs);
                Debug.WriteLine(result);
            }
            catch (ApiException  e)
            {
                Debug.Print("Exception when calling StatisticsApi.StatisticsCampaignsByNameGet: " + e.Message);
                Debug.Print("Status Code: " + e.ErrorCode);
                Debug.Print(e.StackTrace);
            }
        }
    }
}
```

#### Using the StatisticsCampaignsByNameGetWithHttpInfo variant
This returns an ApiResponse object which contains the response data, status code and headers.

```csharp
try
{
    // Load Campaign Statistics
    ApiResponse<ChannelStatisticsSummaryApi5Envelope> response = apiInstance.StatisticsCampaignsByNameGetWithHttpInfo(name, xElasticEmailImpersonateAs);
    Debug.Write("Status Code: " + response.StatusCode);
    Debug.Write("Response Headers: " + response.Headers);
    Debug.Write("Response Body: " + response.Data);
}
catch (ApiException e)
{
    Debug.Print("Exception when calling StatisticsApi.StatisticsCampaignsByNameGetWithHttpInfo: " + e.Message);
    Debug.Print("Status Code: " + e.ErrorCode);
    Debug.Print(e.StackTrace);
}
```

### Parameters

| Name | Type | Description | Notes |
|------|------|-------------|-------|
| **name** | **string** | Name of the campaign to retrieve. |  |
| **xElasticEmailImpersonateAs** | **string** | Email of a sub-account of the API key&#39;s account. The call then acts on that sub-account, as if made with its own key: for example, an email is sent from the sub-account. Leave it out to act on the key&#39;s own account. | [optional]  |

### Return type

[**ChannelStatisticsSummaryApi5Envelope**](ChannelStatisticsSummaryApi5Envelope.md)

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

<a id="statisticscampaignsget"></a>
# **StatisticsCampaignsGet**
> ChannelStatisticsSummaryListApi5Envelope StatisticsCampaignsGet (int? limit = null, int? offset = null, string xElasticEmailImpersonateAs = null)

List Campaign Statistics

Returns statistics for the account's campaigns. Follow the page.next operation when page.has_more is true. Required Access Level: ViewChannels

### Example
```csharp
using System.Collections.Generic;
using System.Diagnostics;
using ElasticEmail.Api;
using ElasticEmail.Client;
using ElasticEmail.Model;

namespace Example
{
    public class StatisticsCampaignsGetExample
    {
        public static void Main()
        {
            Configuration config = new Configuration();
            config.BasePath = "https://api.elasticemail.com/v5";
            // Configure API key authorization: apikey
            config.AddApiKey("X-Auth-Token", "YOUR_API_KEY");
            // Uncomment below to setup prefix (e.g. Bearer) for API key, if needed
            // config.AddApiKeyPrefix("X-Auth-Token", "Bearer");

            var apiInstance = new StatisticsApi(config);
            var limit = 50;  // int? | How many campaign statistics to return. (optional)  (default to 50)
            var offset = 0;  // int? | How many campaign statistics to skip. (optional)  (default to 0)
            var xElasticEmailImpersonateAs = "xElasticEmailImpersonateAs_example";  // string | Email of a sub-account of the API key's account. The call then acts on that sub-account, as if made with its own key: for example, an email is sent from the sub-account. Leave it out to act on the key's own account. (optional) 

            try
            {
                // List Campaign Statistics
                ChannelStatisticsSummaryListApi5Envelope result = apiInstance.StatisticsCampaignsGet(limit, offset, xElasticEmailImpersonateAs);
                Debug.WriteLine(result);
            }
            catch (ApiException  e)
            {
                Debug.Print("Exception when calling StatisticsApi.StatisticsCampaignsGet: " + e.Message);
                Debug.Print("Status Code: " + e.ErrorCode);
                Debug.Print(e.StackTrace);
            }
        }
    }
}
```

#### Using the StatisticsCampaignsGetWithHttpInfo variant
This returns an ApiResponse object which contains the response data, status code and headers.

```csharp
try
{
    // List Campaign Statistics
    ApiResponse<ChannelStatisticsSummaryListApi5Envelope> response = apiInstance.StatisticsCampaignsGetWithHttpInfo(limit, offset, xElasticEmailImpersonateAs);
    Debug.Write("Status Code: " + response.StatusCode);
    Debug.Write("Response Headers: " + response.Headers);
    Debug.Write("Response Body: " + response.Data);
}
catch (ApiException e)
{
    Debug.Print("Exception when calling StatisticsApi.StatisticsCampaignsGetWithHttpInfo: " + e.Message);
    Debug.Print("Status Code: " + e.ErrorCode);
    Debug.Print(e.StackTrace);
}
```

### Parameters

| Name | Type | Description | Notes |
|------|------|-------------|-------|
| **limit** | **int?** | How many campaign statistics to return. | [optional] [default to 50] |
| **offset** | **int?** | How many campaign statistics to skip. | [optional] [default to 0] |
| **xElasticEmailImpersonateAs** | **string** | Email of a sub-account of the API key&#39;s account. The call then acts on that sub-account, as if made with its own key: for example, an email is sent from the sub-account. Leave it out to act on the key&#39;s own account. | [optional]  |

### Return type

[**ChannelStatisticsSummaryListApi5Envelope**](ChannelStatisticsSummaryListApi5Envelope.md)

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

<a id="statisticschannelsbynameget"></a>
# **StatisticsChannelsByNameGet**
> ChannelStatisticsSummaryApi5Envelope StatisticsChannelsByNameGet (string name, string xElasticEmailImpersonateAs = null)

Load Channel Statistics

Returns delivery and engagement totals for one named channel. Required Access Level: ViewChannels

### Example
```csharp
using System.Collections.Generic;
using System.Diagnostics;
using ElasticEmail.Api;
using ElasticEmail.Client;
using ElasticEmail.Model;

namespace Example
{
    public class StatisticsChannelsByNameGetExample
    {
        public static void Main()
        {
            Configuration config = new Configuration();
            config.BasePath = "https://api.elasticemail.com/v5";
            // Configure API key authorization: apikey
            config.AddApiKey("X-Auth-Token", "YOUR_API_KEY");
            // Uncomment below to setup prefix (e.g. Bearer) for API key, if needed
            // config.AddApiKeyPrefix("X-Auth-Token", "Bearer");

            var apiInstance = new StatisticsApi(config);
            var name = "name_example";  // string | Name of the channel to retrieve.
            var xElasticEmailImpersonateAs = "xElasticEmailImpersonateAs_example";  // string | Email of a sub-account of the API key's account. The call then acts on that sub-account, as if made with its own key: for example, an email is sent from the sub-account. Leave it out to act on the key's own account. (optional) 

            try
            {
                // Load Channel Statistics
                ChannelStatisticsSummaryApi5Envelope result = apiInstance.StatisticsChannelsByNameGet(name, xElasticEmailImpersonateAs);
                Debug.WriteLine(result);
            }
            catch (ApiException  e)
            {
                Debug.Print("Exception when calling StatisticsApi.StatisticsChannelsByNameGet: " + e.Message);
                Debug.Print("Status Code: " + e.ErrorCode);
                Debug.Print(e.StackTrace);
            }
        }
    }
}
```

#### Using the StatisticsChannelsByNameGetWithHttpInfo variant
This returns an ApiResponse object which contains the response data, status code and headers.

```csharp
try
{
    // Load Channel Statistics
    ApiResponse<ChannelStatisticsSummaryApi5Envelope> response = apiInstance.StatisticsChannelsByNameGetWithHttpInfo(name, xElasticEmailImpersonateAs);
    Debug.Write("Status Code: " + response.StatusCode);
    Debug.Write("Response Headers: " + response.Headers);
    Debug.Write("Response Body: " + response.Data);
}
catch (ApiException e)
{
    Debug.Print("Exception when calling StatisticsApi.StatisticsChannelsByNameGetWithHttpInfo: " + e.Message);
    Debug.Print("Status Code: " + e.ErrorCode);
    Debug.Print(e.StackTrace);
}
```

### Parameters

| Name | Type | Description | Notes |
|------|------|-------------|-------|
| **name** | **string** | Name of the channel to retrieve. |  |
| **xElasticEmailImpersonateAs** | **string** | Email of a sub-account of the API key&#39;s account. The call then acts on that sub-account, as if made with its own key: for example, an email is sent from the sub-account. Leave it out to act on the key&#39;s own account. | [optional]  |

### Return type

[**ChannelStatisticsSummaryApi5Envelope**](ChannelStatisticsSummaryApi5Envelope.md)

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

<a id="statisticschannelsget"></a>
# **StatisticsChannelsGet**
> ChannelStatisticsSummaryListApi5Envelope StatisticsChannelsGet (int? limit = null, int? offset = null, string xElasticEmailImpersonateAs = null)

List Channel Statistics

Returns statistics for the account's active non-campaign channels. Follow the page.next operation when page.has_more is true. Required Access Level: ViewChannels

### Example
```csharp
using System.Collections.Generic;
using System.Diagnostics;
using ElasticEmail.Api;
using ElasticEmail.Client;
using ElasticEmail.Model;

namespace Example
{
    public class StatisticsChannelsGetExample
    {
        public static void Main()
        {
            Configuration config = new Configuration();
            config.BasePath = "https://api.elasticemail.com/v5";
            // Configure API key authorization: apikey
            config.AddApiKey("X-Auth-Token", "YOUR_API_KEY");
            // Uncomment below to setup prefix (e.g. Bearer) for API key, if needed
            // config.AddApiKeyPrefix("X-Auth-Token", "Bearer");

            var apiInstance = new StatisticsApi(config);
            var limit = 50;  // int? | How many channel statistics to return. (optional)  (default to 50)
            var offset = 0;  // int? | How many channel statistics to skip. (optional)  (default to 0)
            var xElasticEmailImpersonateAs = "xElasticEmailImpersonateAs_example";  // string | Email of a sub-account of the API key's account. The call then acts on that sub-account, as if made with its own key: for example, an email is sent from the sub-account. Leave it out to act on the key's own account. (optional) 

            try
            {
                // List Channel Statistics
                ChannelStatisticsSummaryListApi5Envelope result = apiInstance.StatisticsChannelsGet(limit, offset, xElasticEmailImpersonateAs);
                Debug.WriteLine(result);
            }
            catch (ApiException  e)
            {
                Debug.Print("Exception when calling StatisticsApi.StatisticsChannelsGet: " + e.Message);
                Debug.Print("Status Code: " + e.ErrorCode);
                Debug.Print(e.StackTrace);
            }
        }
    }
}
```

#### Using the StatisticsChannelsGetWithHttpInfo variant
This returns an ApiResponse object which contains the response data, status code and headers.

```csharp
try
{
    // List Channel Statistics
    ApiResponse<ChannelStatisticsSummaryListApi5Envelope> response = apiInstance.StatisticsChannelsGetWithHttpInfo(limit, offset, xElasticEmailImpersonateAs);
    Debug.Write("Status Code: " + response.StatusCode);
    Debug.Write("Response Headers: " + response.Headers);
    Debug.Write("Response Body: " + response.Data);
}
catch (ApiException e)
{
    Debug.Print("Exception when calling StatisticsApi.StatisticsChannelsGetWithHttpInfo: " + e.Message);
    Debug.Print("Status Code: " + e.ErrorCode);
    Debug.Print(e.StackTrace);
}
```

### Parameters

| Name | Type | Description | Notes |
|------|------|-------------|-------|
| **limit** | **int?** | How many channel statistics to return. | [optional] [default to 50] |
| **offset** | **int?** | How many channel statistics to skip. | [optional] [default to 0] |
| **xElasticEmailImpersonateAs** | **string** | Email of a sub-account of the API key&#39;s account. The call then acts on that sub-account, as if made with its own key: for example, an email is sent from the sub-account. Leave it out to act on the key&#39;s own account. | [optional]  |

### Return type

[**ChannelStatisticsSummaryListApi5Envelope**](ChannelStatisticsSummaryListApi5Envelope.md)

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

<a id="statisticsget"></a>
# **StatisticsGet**
> StatisticsSummaryApi5Envelope StatisticsGet (DateTime from, DateTime? to = null, string xElasticEmailImpersonateAs = null)

Load Account Statistics

Returns aggregate account statistics for whole UTC calendar days from from through to, inclusive. When to is omitted, the range ends on the current UTC day. Required Access Level: ViewReports

### Example
```csharp
using System.Collections.Generic;
using System.Diagnostics;
using ElasticEmail.Api;
using ElasticEmail.Client;
using ElasticEmail.Model;

namespace Example
{
    public class StatisticsGetExample
    {
        public static void Main()
        {
            Configuration config = new Configuration();
            config.BasePath = "https://api.elasticemail.com/v5";
            // Configure API key authorization: apikey
            config.AddApiKey("X-Auth-Token", "YOUR_API_KEY");
            // Uncomment below to setup prefix (e.g. Bearer) for API key, if needed
            // config.AddApiKeyPrefix("X-Auth-Token", "Bearer");

            var apiInstance = new StatisticsApi(config);
            var from = DateTime.Parse("2013-10-20T19:20:30+01:00");  // DateTime | UTC date and time. Its UTC calendar day is included as the first day in the range.
            var to = DateTime.Parse("2013-10-20T19:20:30+01:00");  // DateTime? | Optional UTC date and time. Its UTC calendar day is included as the last day in the range; it must be later than from. (optional) 
            var xElasticEmailImpersonateAs = "xElasticEmailImpersonateAs_example";  // string | Email of a sub-account of the API key's account. The call then acts on that sub-account, as if made with its own key: for example, an email is sent from the sub-account. Leave it out to act on the key's own account. (optional) 

            try
            {
                // Load Account Statistics
                StatisticsSummaryApi5Envelope result = apiInstance.StatisticsGet(from, to, xElasticEmailImpersonateAs);
                Debug.WriteLine(result);
            }
            catch (ApiException  e)
            {
                Debug.Print("Exception when calling StatisticsApi.StatisticsGet: " + e.Message);
                Debug.Print("Status Code: " + e.ErrorCode);
                Debug.Print(e.StackTrace);
            }
        }
    }
}
```

#### Using the StatisticsGetWithHttpInfo variant
This returns an ApiResponse object which contains the response data, status code and headers.

```csharp
try
{
    // Load Account Statistics
    ApiResponse<StatisticsSummaryApi5Envelope> response = apiInstance.StatisticsGetWithHttpInfo(from, to, xElasticEmailImpersonateAs);
    Debug.Write("Status Code: " + response.StatusCode);
    Debug.Write("Response Headers: " + response.Headers);
    Debug.Write("Response Body: " + response.Data);
}
catch (ApiException e)
{
    Debug.Print("Exception when calling StatisticsApi.StatisticsGetWithHttpInfo: " + e.Message);
    Debug.Print("Status Code: " + e.ErrorCode);
    Debug.Print(e.StackTrace);
}
```

### Parameters

| Name | Type | Description | Notes |
|------|------|-------------|-------|
| **from** | **DateTime** | UTC date and time. Its UTC calendar day is included as the first day in the range. |  |
| **to** | **DateTime?** | Optional UTC date and time. Its UTC calendar day is included as the last day in the range; it must be later than from. | [optional]  |
| **xElasticEmailImpersonateAs** | **string** | Email of a sub-account of the API key&#39;s account. The call then acts on that sub-account, as if made with its own key: for example, an email is sent from the sub-account. Leave it out to act on the key&#39;s own account. | [optional]  |

### Return type

[**StatisticsSummaryApi5Envelope**](StatisticsSummaryApi5Envelope.md)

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

