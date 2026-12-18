# ElasticEmail.Api.SubAccountsApi

All URIs are relative to *https://api.elasticemail.com/v5*

| Method | HTTP request | Description |
|--------|--------------|-------------|
| [**SubaccountsByEmailCreditsPatch**](SubAccountsApi.md#subaccountsbyemailcreditspatch) | **PATCH** /subaccounts/{email}/credits | Change Subaccount Credits |
| [**SubaccountsByEmailDelete**](SubAccountsApi.md#subaccountsbyemaildelete) | **DELETE** /subaccounts/{email} | Request Subaccount Deletion |
| [**SubaccountsByEmailGet**](SubAccountsApi.md#subaccountsbyemailget) | **GET** /subaccounts/{email} | Load Subaccount |
| [**SubaccountsByEmailSettingsEmailPatch**](SubAccountsApi.md#subaccountsbyemailsettingsemailpatch) | **PATCH** /subaccounts/{email}/settings/email | Update Subaccount Email Settings |
| [**SubaccountsGet**](SubAccountsApi.md#subaccountsget) | **GET** /subaccounts | List Subaccounts |
| [**SubaccountsPost**](SubAccountsApi.md#subaccountspost) | **POST** /subaccounts | Add Subaccount |

<a id="subaccountsbyemailcreditspatch"></a>
# **SubaccountsByEmailCreditsPatch**
> Api5Envelope SubaccountsByEmailCreditsPatch (string email, CreditChange creditChange, string idempotencyKey = null, string xElasticEmailImpersonateAs = null)

Change Subaccount Credits

Adds or subtracts email credits. When idempotency is enabled, an Idempotency-Key replays the response to a completed matching request. If the result is not confirmed, check the balance before attempting the change again. Required Access Level: ModifySubAccounts

### Example
```csharp
using System.Collections.Generic;
using System.Diagnostics;
using ElasticEmail.Api;
using ElasticEmail.Client;
using ElasticEmail.Model;

namespace Example
{
    public class SubaccountsByEmailCreditsPatchExample
    {
        public static void Main()
        {
            Configuration config = new Configuration();
            config.BasePath = "https://api.elasticemail.com/v5";
            // Configure API key authorization: apikey
            config.AddApiKey("X-Auth-Token", "YOUR_API_KEY");
            // Uncomment below to setup prefix (e.g. Bearer) for API key, if needed
            // config.AddApiKeyPrefix("X-Auth-Token", "Bearer");

            var apiInstance = new SubAccountsApi(config);
            var email = "email_example";  // string | The subaccount's email address.
            var creditChange = new CreditChange(); // CreditChange | The credit adjustment and optional note.
            var idempotencyKey = 6f1c2a7e-3b4d-4e8f-9a1b-2c3d4e5f6a7b;  // string | Makes a retry of this request safe. A repeated request with the same key and the same body gets the stored response of the first one and is not executed again. Generate a new key, e.g. a UUID v4, for each request and reuse it only to retry that request. Keys are scoped to the account and kept for 24 hours after the first request. (optional) 
            var xElasticEmailImpersonateAs = "xElasticEmailImpersonateAs_example";  // string | Email of a sub-account of the API key's account. The call then acts on that sub-account, as if made with its own key: for example, an email is sent from the sub-account. Leave it out to act on the key's own account. (optional) 

            try
            {
                // Change Subaccount Credits
                Api5Envelope result = apiInstance.SubaccountsByEmailCreditsPatch(email, creditChange, idempotencyKey, xElasticEmailImpersonateAs);
                Debug.WriteLine(result);
            }
            catch (ApiException  e)
            {
                Debug.Print("Exception when calling SubAccountsApi.SubaccountsByEmailCreditsPatch: " + e.Message);
                Debug.Print("Status Code: " + e.ErrorCode);
                Debug.Print(e.StackTrace);
            }
        }
    }
}
```

#### Using the SubaccountsByEmailCreditsPatchWithHttpInfo variant
This returns an ApiResponse object which contains the response data, status code and headers.

```csharp
try
{
    // Change Subaccount Credits
    ApiResponse<Api5Envelope> response = apiInstance.SubaccountsByEmailCreditsPatchWithHttpInfo(email, creditChange, idempotencyKey, xElasticEmailImpersonateAs);
    Debug.Write("Status Code: " + response.StatusCode);
    Debug.Write("Response Headers: " + response.Headers);
    Debug.Write("Response Body: " + response.Data);
}
catch (ApiException e)
{
    Debug.Print("Exception when calling SubAccountsApi.SubaccountsByEmailCreditsPatchWithHttpInfo: " + e.Message);
    Debug.Print("Status Code: " + e.ErrorCode);
    Debug.Print(e.StackTrace);
}
```

### Parameters

| Name | Type | Description | Notes |
|------|------|-------------|-------|
| **email** | **string** | The subaccount&#39;s email address. |  |
| **creditChange** | [**CreditChange**](CreditChange.md) | The credit adjustment and optional note. |  |
| **idempotencyKey** | **string** | Makes a retry of this request safe. A repeated request with the same key and the same body gets the stored response of the first one and is not executed again. Generate a new key, e.g. a UUID v4, for each request and reuse it only to retry that request. Keys are scoped to the account and kept for 24 hours after the first request. | [optional]  |
| **xElasticEmailImpersonateAs** | **string** | Email of a sub-account of the API key&#39;s account. The call then acts on that sub-account, as if made with its own key: for example, an email is sent from the sub-account. Leave it out to act on the key&#39;s own account. | [optional]  |

### Return type

[**Api5Envelope**](Api5Envelope.md)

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

<a id="subaccountsbyemaildelete"></a>
# **SubaccountsByEmailDelete**
> Api5Envelope SubaccountsByEmailDelete (string email, string xElasticEmailImpersonateAs = null)

Request Subaccount Deletion

Sends a deletion confirmation email for a subaccount belonging to the caller. The subaccount is not deleted by this request; deletion requires confirmation through the email. Required Access Level: ModifySubAccounts

### Example
```csharp
using System.Collections.Generic;
using System.Diagnostics;
using ElasticEmail.Api;
using ElasticEmail.Client;
using ElasticEmail.Model;

namespace Example
{
    public class SubaccountsByEmailDeleteExample
    {
        public static void Main()
        {
            Configuration config = new Configuration();
            config.BasePath = "https://api.elasticemail.com/v5";
            // Configure API key authorization: apikey
            config.AddApiKey("X-Auth-Token", "YOUR_API_KEY");
            // Uncomment below to setup prefix (e.g. Bearer) for API key, if needed
            // config.AddApiKeyPrefix("X-Auth-Token", "Bearer");

            var apiInstance = new SubAccountsApi(config);
            var email = "email_example";  // string | The subaccount's email address.
            var xElasticEmailImpersonateAs = "xElasticEmailImpersonateAs_example";  // string | Email of a sub-account of the API key's account. The call then acts on that sub-account, as if made with its own key: for example, an email is sent from the sub-account. Leave it out to act on the key's own account. (optional) 

            try
            {
                // Request Subaccount Deletion
                Api5Envelope result = apiInstance.SubaccountsByEmailDelete(email, xElasticEmailImpersonateAs);
                Debug.WriteLine(result);
            }
            catch (ApiException  e)
            {
                Debug.Print("Exception when calling SubAccountsApi.SubaccountsByEmailDelete: " + e.Message);
                Debug.Print("Status Code: " + e.ErrorCode);
                Debug.Print(e.StackTrace);
            }
        }
    }
}
```

#### Using the SubaccountsByEmailDeleteWithHttpInfo variant
This returns an ApiResponse object which contains the response data, status code and headers.

```csharp
try
{
    // Request Subaccount Deletion
    ApiResponse<Api5Envelope> response = apiInstance.SubaccountsByEmailDeleteWithHttpInfo(email, xElasticEmailImpersonateAs);
    Debug.Write("Status Code: " + response.StatusCode);
    Debug.Write("Response Headers: " + response.Headers);
    Debug.Write("Response Body: " + response.Data);
}
catch (ApiException e)
{
    Debug.Print("Exception when calling SubAccountsApi.SubaccountsByEmailDeleteWithHttpInfo: " + e.Message);
    Debug.Print("Status Code: " + e.ErrorCode);
    Debug.Print(e.StackTrace);
}
```

### Parameters

| Name | Type | Description | Notes |
|------|------|-------------|-------|
| **email** | **string** | The subaccount&#39;s email address. |  |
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

<a id="subaccountsbyemailget"></a>
# **SubaccountsByEmailGet**
> SubaccountDetailsApi5Envelope SubaccountsByEmailGet (string email, string xElasticEmailImpersonateAs = null)

Load Subaccount

Returns a subaccount belonging to the caller. API keys are not included. Required Access Level: ViewSubAccounts

### Example
```csharp
using System.Collections.Generic;
using System.Diagnostics;
using ElasticEmail.Api;
using ElasticEmail.Client;
using ElasticEmail.Model;

namespace Example
{
    public class SubaccountsByEmailGetExample
    {
        public static void Main()
        {
            Configuration config = new Configuration();
            config.BasePath = "https://api.elasticemail.com/v5";
            // Configure API key authorization: apikey
            config.AddApiKey("X-Auth-Token", "YOUR_API_KEY");
            // Uncomment below to setup prefix (e.g. Bearer) for API key, if needed
            // config.AddApiKeyPrefix("X-Auth-Token", "Bearer");

            var apiInstance = new SubAccountsApi(config);
            var email = "email_example";  // string | The subaccount's email address.
            var xElasticEmailImpersonateAs = "xElasticEmailImpersonateAs_example";  // string | Email of a sub-account of the API key's account. The call then acts on that sub-account, as if made with its own key: for example, an email is sent from the sub-account. Leave it out to act on the key's own account. (optional) 

            try
            {
                // Load Subaccount
                SubaccountDetailsApi5Envelope result = apiInstance.SubaccountsByEmailGet(email, xElasticEmailImpersonateAs);
                Debug.WriteLine(result);
            }
            catch (ApiException  e)
            {
                Debug.Print("Exception when calling SubAccountsApi.SubaccountsByEmailGet: " + e.Message);
                Debug.Print("Status Code: " + e.ErrorCode);
                Debug.Print(e.StackTrace);
            }
        }
    }
}
```

#### Using the SubaccountsByEmailGetWithHttpInfo variant
This returns an ApiResponse object which contains the response data, status code and headers.

```csharp
try
{
    // Load Subaccount
    ApiResponse<SubaccountDetailsApi5Envelope> response = apiInstance.SubaccountsByEmailGetWithHttpInfo(email, xElasticEmailImpersonateAs);
    Debug.Write("Status Code: " + response.StatusCode);
    Debug.Write("Response Headers: " + response.Headers);
    Debug.Write("Response Body: " + response.Data);
}
catch (ApiException e)
{
    Debug.Print("Exception when calling SubAccountsApi.SubaccountsByEmailGetWithHttpInfo: " + e.Message);
    Debug.Print("Status Code: " + e.ErrorCode);
    Debug.Print(e.StackTrace);
}
```

### Parameters

| Name | Type | Description | Notes |
|------|------|-------------|-------|
| **email** | **string** | The subaccount&#39;s email address. |  |
| **xElasticEmailImpersonateAs** | **string** | Email of a sub-account of the API key&#39;s account. The call then acts on that sub-account, as if made with its own key: for example, an email is sent from the sub-account. Leave it out to act on the key&#39;s own account. | [optional]  |

### Return type

[**SubaccountDetailsApi5Envelope**](SubaccountDetailsApi5Envelope.md)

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

<a id="subaccountsbyemailsettingsemailpatch"></a>
# **SubaccountsByEmailSettingsEmailPatch**
> SubaccountDetailsApi5Envelope SubaccountsByEmailSettingsEmailPatch (string email, EmailSettingsChanges emailSettingsChanges, string xElasticEmailImpersonateAs = null)

Update Subaccount Email Settings

Changes selected email settings. Omitted or null fields keep their current values. Required Access Level: ModifySubAccounts

### Example
```csharp
using System.Collections.Generic;
using System.Diagnostics;
using ElasticEmail.Api;
using ElasticEmail.Client;
using ElasticEmail.Model;

namespace Example
{
    public class SubaccountsByEmailSettingsEmailPatchExample
    {
        public static void Main()
        {
            Configuration config = new Configuration();
            config.BasePath = "https://api.elasticemail.com/v5";
            // Configure API key authorization: apikey
            config.AddApiKey("X-Auth-Token", "YOUR_API_KEY");
            // Uncomment below to setup prefix (e.g. Bearer) for API key, if needed
            // config.AddApiKeyPrefix("X-Auth-Token", "Bearer");

            var apiInstance = new SubAccountsApi(config);
            var email = "email_example";  // string | The subaccount's email address.
            var emailSettingsChanges = new EmailSettingsChanges(); // EmailSettingsChanges | The settings to change.
            var xElasticEmailImpersonateAs = "xElasticEmailImpersonateAs_example";  // string | Email of a sub-account of the API key's account. The call then acts on that sub-account, as if made with its own key: for example, an email is sent from the sub-account. Leave it out to act on the key's own account. (optional) 

            try
            {
                // Update Subaccount Email Settings
                SubaccountDetailsApi5Envelope result = apiInstance.SubaccountsByEmailSettingsEmailPatch(email, emailSettingsChanges, xElasticEmailImpersonateAs);
                Debug.WriteLine(result);
            }
            catch (ApiException  e)
            {
                Debug.Print("Exception when calling SubAccountsApi.SubaccountsByEmailSettingsEmailPatch: " + e.Message);
                Debug.Print("Status Code: " + e.ErrorCode);
                Debug.Print(e.StackTrace);
            }
        }
    }
}
```

#### Using the SubaccountsByEmailSettingsEmailPatchWithHttpInfo variant
This returns an ApiResponse object which contains the response data, status code and headers.

```csharp
try
{
    // Update Subaccount Email Settings
    ApiResponse<SubaccountDetailsApi5Envelope> response = apiInstance.SubaccountsByEmailSettingsEmailPatchWithHttpInfo(email, emailSettingsChanges, xElasticEmailImpersonateAs);
    Debug.Write("Status Code: " + response.StatusCode);
    Debug.Write("Response Headers: " + response.Headers);
    Debug.Write("Response Body: " + response.Data);
}
catch (ApiException e)
{
    Debug.Print("Exception when calling SubAccountsApi.SubaccountsByEmailSettingsEmailPatchWithHttpInfo: " + e.Message);
    Debug.Print("Status Code: " + e.ErrorCode);
    Debug.Print(e.StackTrace);
}
```

### Parameters

| Name | Type | Description | Notes |
|------|------|-------------|-------|
| **email** | **string** | The subaccount&#39;s email address. |  |
| **emailSettingsChanges** | [**EmailSettingsChanges**](EmailSettingsChanges.md) | The settings to change. |  |
| **xElasticEmailImpersonateAs** | **string** | Email of a sub-account of the API key&#39;s account. The call then acts on that sub-account, as if made with its own key: for example, an email is sent from the sub-account. Leave it out to act on the key&#39;s own account. | [optional]  |

### Return type

[**SubaccountDetailsApi5Envelope**](SubaccountDetailsApi5Envelope.md)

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

<a id="subaccountsget"></a>
# **SubaccountsGet**
> SubaccountDetailsListApi5Envelope SubaccountsGet (int? limit = null, int? offset = null, string xElasticEmailImpersonateAs = null)

List Subaccounts

Returns a page of the caller's subaccounts without API keys. Required Access Level: ViewSubAccounts

### Example
```csharp
using System.Collections.Generic;
using System.Diagnostics;
using ElasticEmail.Api;
using ElasticEmail.Client;
using ElasticEmail.Model;

namespace Example
{
    public class SubaccountsGetExample
    {
        public static void Main()
        {
            Configuration config = new Configuration();
            config.BasePath = "https://api.elasticemail.com/v5";
            // Configure API key authorization: apikey
            config.AddApiKey("X-Auth-Token", "YOUR_API_KEY");
            // Uncomment below to setup prefix (e.g. Bearer) for API key, if needed
            // config.AddApiKeyPrefix("X-Auth-Token", "Bearer");

            var apiInstance = new SubAccountsApi(config);
            var limit = 50;  // int? | The maximum number of subaccounts to return. (optional)  (default to 50)
            var offset = 0;  // int? | The number of subaccounts to skip. (optional)  (default to 0)
            var xElasticEmailImpersonateAs = "xElasticEmailImpersonateAs_example";  // string | Email of a sub-account of the API key's account. The call then acts on that sub-account, as if made with its own key: for example, an email is sent from the sub-account. Leave it out to act on the key's own account. (optional) 

            try
            {
                // List Subaccounts
                SubaccountDetailsListApi5Envelope result = apiInstance.SubaccountsGet(limit, offset, xElasticEmailImpersonateAs);
                Debug.WriteLine(result);
            }
            catch (ApiException  e)
            {
                Debug.Print("Exception when calling SubAccountsApi.SubaccountsGet: " + e.Message);
                Debug.Print("Status Code: " + e.ErrorCode);
                Debug.Print(e.StackTrace);
            }
        }
    }
}
```

#### Using the SubaccountsGetWithHttpInfo variant
This returns an ApiResponse object which contains the response data, status code and headers.

```csharp
try
{
    // List Subaccounts
    ApiResponse<SubaccountDetailsListApi5Envelope> response = apiInstance.SubaccountsGetWithHttpInfo(limit, offset, xElasticEmailImpersonateAs);
    Debug.Write("Status Code: " + response.StatusCode);
    Debug.Write("Response Headers: " + response.Headers);
    Debug.Write("Response Body: " + response.Data);
}
catch (ApiException e)
{
    Debug.Print("Exception when calling SubAccountsApi.SubaccountsGetWithHttpInfo: " + e.Message);
    Debug.Print("Status Code: " + e.ErrorCode);
    Debug.Print(e.StackTrace);
}
```

### Parameters

| Name | Type | Description | Notes |
|------|------|-------------|-------|
| **limit** | **int?** | The maximum number of subaccounts to return. | [optional] [default to 50] |
| **offset** | **int?** | The number of subaccounts to skip. | [optional] [default to 0] |
| **xElasticEmailImpersonateAs** | **string** | Email of a sub-account of the API key&#39;s account. The call then acts on that sub-account, as if made with its own key: for example, an email is sent from the sub-account. Leave it out to act on the key&#39;s own account. | [optional]  |

### Return type

[**SubaccountDetailsListApi5Envelope**](SubaccountDetailsListApi5Envelope.md)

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

<a id="subaccountspost"></a>
# **SubaccountsPost**
> SubaccountCreatedApi5Envelope SubaccountsPost (SubaccountToAdd subaccountToAdd, string xElasticEmailImpersonateAs = null)

Add Subaccount

Creates a subaccount and returns its newly created default API key. The key normally expires after 48 hours; the parent account's settings can change that expiry. API v5 does not provide a later key retrieval operation, but legacy API operations may still return the same key. The new API key is limited to access levels held by the calling key. Creation also creates SMTP credentials and requires the caller to hold SendHttp. Required Access Level: ModifySubAccounts

### Example
```csharp
using System.Collections.Generic;
using System.Diagnostics;
using ElasticEmail.Api;
using ElasticEmail.Client;
using ElasticEmail.Model;

namespace Example
{
    public class SubaccountsPostExample
    {
        public static void Main()
        {
            Configuration config = new Configuration();
            config.BasePath = "https://api.elasticemail.com/v5";
            // Configure API key authorization: apikey
            config.AddApiKey("X-Auth-Token", "YOUR_API_KEY");
            // Uncomment below to setup prefix (e.g. Bearer) for API key, if needed
            // config.AddApiKeyPrefix("X-Auth-Token", "Bearer");

            var apiInstance = new SubAccountsApi(config);
            var subaccountToAdd = new SubaccountToAdd(); // SubaccountToAdd | The subaccount to create.
            var xElasticEmailImpersonateAs = "xElasticEmailImpersonateAs_example";  // string | Email of a sub-account of the API key's account. The call then acts on that sub-account, as if made with its own key: for example, an email is sent from the sub-account. Leave it out to act on the key's own account. (optional) 

            try
            {
                // Add Subaccount
                SubaccountCreatedApi5Envelope result = apiInstance.SubaccountsPost(subaccountToAdd, xElasticEmailImpersonateAs);
                Debug.WriteLine(result);
            }
            catch (ApiException  e)
            {
                Debug.Print("Exception when calling SubAccountsApi.SubaccountsPost: " + e.Message);
                Debug.Print("Status Code: " + e.ErrorCode);
                Debug.Print(e.StackTrace);
            }
        }
    }
}
```

#### Using the SubaccountsPostWithHttpInfo variant
This returns an ApiResponse object which contains the response data, status code and headers.

```csharp
try
{
    // Add Subaccount
    ApiResponse<SubaccountCreatedApi5Envelope> response = apiInstance.SubaccountsPostWithHttpInfo(subaccountToAdd, xElasticEmailImpersonateAs);
    Debug.Write("Status Code: " + response.StatusCode);
    Debug.Write("Response Headers: " + response.Headers);
    Debug.Write("Response Body: " + response.Data);
}
catch (ApiException e)
{
    Debug.Print("Exception when calling SubAccountsApi.SubaccountsPostWithHttpInfo: " + e.Message);
    Debug.Print("Status Code: " + e.ErrorCode);
    Debug.Print(e.StackTrace);
}
```

### Parameters

| Name | Type | Description | Notes |
|------|------|-------------|-------|
| **subaccountToAdd** | [**SubaccountToAdd**](SubaccountToAdd.md) | The subaccount to create. |  |
| **xElasticEmailImpersonateAs** | **string** | Email of a sub-account of the API key&#39;s account. The call then acts on that sub-account, as if made with its own key: for example, an email is sent from the sub-account. Leave it out to act on the key&#39;s own account. | [optional]  |

### Return type

[**SubaccountCreatedApi5Envelope**](SubaccountCreatedApi5Envelope.md)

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

