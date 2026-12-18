# ElasticEmail.Api.ContactsApi

All URIs are relative to *https://api.elasticemail.com/v5*

| Method | HTTP request | Description |
|--------|--------------|-------------|
| [**ContactsByEmailDelete**](ContactsApi.md#contactsbyemaildelete) | **DELETE** /contacts/{email} | Delete Contact |
| [**ContactsByEmailGet**](ContactsApi.md#contactsbyemailget) | **GET** /contacts/{email} | Get Contact |
| [**ContactsByEmailHistoryGet**](ContactsApi.md#contactsbyemailhistoryget) | **GET** /contacts/{email}/history | Load Contact History |
| [**ContactsByEmailPatch**](ContactsApi.md#contactsbyemailpatch) | **PATCH** /contacts/{email} | Update Contact |
| [**ContactsDeleteByRulePost**](ContactsApi.md#contactsdeletebyrulepost) | **POST** /contacts/delete/by-rule | Delete Contacts by Rule |
| [**ContactsDeletePost**](ContactsApi.md#contactsdeletepost) | **POST** /contacts/delete | Delete Contacts |
| [**ContactsExportAllPost**](ContactsApi.md#contactsexportallpost) | **POST** /contacts/export/all | Export All Contacts |
| [**ContactsExportByIdStatusGet**](ContactsApi.md#contactsexportbyidstatusget) | **GET** /contacts/export/{id}/status | Get Contact Export Status |
| [**ContactsExportByRulePost**](ContactsApi.md#contactsexportbyrulepost) | **POST** /contacts/export/by-rule | Export Contacts by Rule |
| [**ContactsExportPost**](ContactsApi.md#contactsexportpost) | **POST** /contacts/export | Export Contacts |
| [**ContactsGet**](ContactsApi.md#contactsget) | **GET** /contacts | List Contacts |
| [**ContactsImportFromUrlPost**](ContactsApi.md#contactsimportfromurlpost) | **POST** /contacts/import/from-url | Import Contacts from URL |
| [**ContactsImportPost**](ContactsApi.md#contactsimportpost) | **POST** /contacts/import | Import Contacts |
| [**ContactsPost**](ContactsApi.md#contactspost) | **POST** /contacts | Add Contacts |

<a id="contactsbyemaildelete"></a>
# **ContactsByEmailDelete**
> ContactDetailsApi5Envelope ContactsByEmailDelete (string email, string xElasticEmailImpersonateAs = null)

Delete Contact

Deletes a contact and returns it as it was. The contact leaves its automations, and email still waiting to be sent to it is cancelled. Required Access Level: ModifyContacts

### Example
```csharp
using System.Collections.Generic;
using System.Diagnostics;
using ElasticEmail.Api;
using ElasticEmail.Client;
using ElasticEmail.Model;

namespace Example
{
    public class ContactsByEmailDeleteExample
    {
        public static void Main()
        {
            Configuration config = new Configuration();
            config.BasePath = "https://api.elasticemail.com/v5";
            // Configure API key authorization: apikey
            config.AddApiKey("X-Auth-Token", "YOUR_API_KEY");
            // Uncomment below to setup prefix (e.g. Bearer) for API key, if needed
            // config.AddApiKeyPrefix("X-Auth-Token", "Bearer");

            var apiInstance = new ContactsApi(config);
            var email = "email_example";  // string | The contact's email address.
            var xElasticEmailImpersonateAs = "xElasticEmailImpersonateAs_example";  // string | Email of a sub-account of the API key's account. The call then acts on that sub-account, as if made with its own key: for example, an email is sent from the sub-account. Leave it out to act on the key's own account. (optional) 

            try
            {
                // Delete Contact
                ContactDetailsApi5Envelope result = apiInstance.ContactsByEmailDelete(email, xElasticEmailImpersonateAs);
                Debug.WriteLine(result);
            }
            catch (ApiException  e)
            {
                Debug.Print("Exception when calling ContactsApi.ContactsByEmailDelete: " + e.Message);
                Debug.Print("Status Code: " + e.ErrorCode);
                Debug.Print(e.StackTrace);
            }
        }
    }
}
```

#### Using the ContactsByEmailDeleteWithHttpInfo variant
This returns an ApiResponse object which contains the response data, status code and headers.

```csharp
try
{
    // Delete Contact
    ApiResponse<ContactDetailsApi5Envelope> response = apiInstance.ContactsByEmailDeleteWithHttpInfo(email, xElasticEmailImpersonateAs);
    Debug.Write("Status Code: " + response.StatusCode);
    Debug.Write("Response Headers: " + response.Headers);
    Debug.Write("Response Body: " + response.Data);
}
catch (ApiException e)
{
    Debug.Print("Exception when calling ContactsApi.ContactsByEmailDeleteWithHttpInfo: " + e.Message);
    Debug.Print("Status Code: " + e.ErrorCode);
    Debug.Print(e.StackTrace);
}
```

### Parameters

| Name | Type | Description | Notes |
|------|------|-------------|-------|
| **email** | **string** | The contact&#39;s email address. |  |
| **xElasticEmailImpersonateAs** | **string** | Email of a sub-account of the API key&#39;s account. The call then acts on that sub-account, as if made with its own key: for example, an email is sent from the sub-account. Leave it out to act on the key&#39;s own account. | [optional]  |

### Return type

[**ContactDetailsApi5Envelope**](ContactDetailsApi5Envelope.md)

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

<a id="contactsbyemailget"></a>
# **ContactsByEmailGet**
> ContactDetailsApi5Envelope ContactsByEmailGet (string email, string xElasticEmailImpersonateAs = null)

Get Contact

Returns one contact, with the reasons its status stops marketing or transactional email, if it does. Required Access Level: ViewContacts

### Example
```csharp
using System.Collections.Generic;
using System.Diagnostics;
using ElasticEmail.Api;
using ElasticEmail.Client;
using ElasticEmail.Model;

namespace Example
{
    public class ContactsByEmailGetExample
    {
        public static void Main()
        {
            Configuration config = new Configuration();
            config.BasePath = "https://api.elasticemail.com/v5";
            // Configure API key authorization: apikey
            config.AddApiKey("X-Auth-Token", "YOUR_API_KEY");
            // Uncomment below to setup prefix (e.g. Bearer) for API key, if needed
            // config.AddApiKeyPrefix("X-Auth-Token", "Bearer");

            var apiInstance = new ContactsApi(config);
            var email = "email_example";  // string | The contact's email address.
            var xElasticEmailImpersonateAs = "xElasticEmailImpersonateAs_example";  // string | Email of a sub-account of the API key's account. The call then acts on that sub-account, as if made with its own key: for example, an email is sent from the sub-account. Leave it out to act on the key's own account. (optional) 

            try
            {
                // Get Contact
                ContactDetailsApi5Envelope result = apiInstance.ContactsByEmailGet(email, xElasticEmailImpersonateAs);
                Debug.WriteLine(result);
            }
            catch (ApiException  e)
            {
                Debug.Print("Exception when calling ContactsApi.ContactsByEmailGet: " + e.Message);
                Debug.Print("Status Code: " + e.ErrorCode);
                Debug.Print(e.StackTrace);
            }
        }
    }
}
```

#### Using the ContactsByEmailGetWithHttpInfo variant
This returns an ApiResponse object which contains the response data, status code and headers.

```csharp
try
{
    // Get Contact
    ApiResponse<ContactDetailsApi5Envelope> response = apiInstance.ContactsByEmailGetWithHttpInfo(email, xElasticEmailImpersonateAs);
    Debug.Write("Status Code: " + response.StatusCode);
    Debug.Write("Response Headers: " + response.Headers);
    Debug.Write("Response Body: " + response.Data);
}
catch (ApiException e)
{
    Debug.Print("Exception when calling ContactsApi.ContactsByEmailGetWithHttpInfo: " + e.Message);
    Debug.Print("Status Code: " + e.ErrorCode);
    Debug.Print(e.StackTrace);
}
```

### Parameters

| Name | Type | Description | Notes |
|------|------|-------------|-------|
| **email** | **string** | The contact&#39;s email address. |  |
| **xElasticEmailImpersonateAs** | **string** | Email of a sub-account of the API key&#39;s account. The call then acts on that sub-account, as if made with its own key: for example, an email is sent from the sub-account. Leave it out to act on the key&#39;s own account. | [optional]  |

### Return type

[**ContactDetailsApi5Envelope**](ContactDetailsApi5Envelope.md)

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

<a id="contactsbyemailhistoryget"></a>
# **ContactsByEmailHistoryGet**
> ContactHistoryEventListApi5Envelope ContactsByEmailHistoryGet (string email, int? limit = null, int? offset = null, string xElasticEmailImpersonateAs = null)

Load Contact History

Returns a contact's history, newest first: opens, clicks, bounces, unsubscribes, status changes and the like. The account keeps it only while its contact history option is on. Required Access Level: ViewContacts

### Example
```csharp
using System.Collections.Generic;
using System.Diagnostics;
using ElasticEmail.Api;
using ElasticEmail.Client;
using ElasticEmail.Model;

namespace Example
{
    public class ContactsByEmailHistoryGetExample
    {
        public static void Main()
        {
            Configuration config = new Configuration();
            config.BasePath = "https://api.elasticemail.com/v5";
            // Configure API key authorization: apikey
            config.AddApiKey("X-Auth-Token", "YOUR_API_KEY");
            // Uncomment below to setup prefix (e.g. Bearer) for API key, if needed
            // config.AddApiKeyPrefix("X-Auth-Token", "Bearer");

            var apiInstance = new ContactsApi(config);
            var email = "email_example";  // string | The contact's email address.
            var limit = 50;  // int? | How many events to return. (optional)  (default to 50)
            var offset = 0;  // int? | How many events to skip. (optional)  (default to 0)
            var xElasticEmailImpersonateAs = "xElasticEmailImpersonateAs_example";  // string | Email of a sub-account of the API key's account. The call then acts on that sub-account, as if made with its own key: for example, an email is sent from the sub-account. Leave it out to act on the key's own account. (optional) 

            try
            {
                // Load Contact History
                ContactHistoryEventListApi5Envelope result = apiInstance.ContactsByEmailHistoryGet(email, limit, offset, xElasticEmailImpersonateAs);
                Debug.WriteLine(result);
            }
            catch (ApiException  e)
            {
                Debug.Print("Exception when calling ContactsApi.ContactsByEmailHistoryGet: " + e.Message);
                Debug.Print("Status Code: " + e.ErrorCode);
                Debug.Print(e.StackTrace);
            }
        }
    }
}
```

#### Using the ContactsByEmailHistoryGetWithHttpInfo variant
This returns an ApiResponse object which contains the response data, status code and headers.

```csharp
try
{
    // Load Contact History
    ApiResponse<ContactHistoryEventListApi5Envelope> response = apiInstance.ContactsByEmailHistoryGetWithHttpInfo(email, limit, offset, xElasticEmailImpersonateAs);
    Debug.Write("Status Code: " + response.StatusCode);
    Debug.Write("Response Headers: " + response.Headers);
    Debug.Write("Response Body: " + response.Data);
}
catch (ApiException e)
{
    Debug.Print("Exception when calling ContactsApi.ContactsByEmailHistoryGetWithHttpInfo: " + e.Message);
    Debug.Print("Status Code: " + e.ErrorCode);
    Debug.Print(e.StackTrace);
}
```

### Parameters

| Name | Type | Description | Notes |
|------|------|-------------|-------|
| **email** | **string** | The contact&#39;s email address. |  |
| **limit** | **int?** | How many events to return. | [optional] [default to 50] |
| **offset** | **int?** | How many events to skip. | [optional] [default to 0] |
| **xElasticEmailImpersonateAs** | **string** | Email of a sub-account of the API key&#39;s account. The call then acts on that sub-account, as if made with its own key: for example, an email is sent from the sub-account. Leave it out to act on the key&#39;s own account. | [optional]  |

### Return type

[**ContactHistoryEventListApi5Envelope**](ContactHistoryEventListApi5Envelope.md)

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

<a id="contactsbyemailpatch"></a>
# **ContactsByEmailPatch**
> ContactDetailsApi5Envelope ContactsByEmailPatch (string email, ContactChanges contactChanges, string xElasticEmailImpersonateAs = null)

Update Contact

Changes a contact's first name, last name or custom field values. Only the fields given change: a field left out keeps its value, and an empty value clears it. Custom fields the account does not have are ignored, and a note names them. The status and consent do not change here. Required Access Level: ModifyContacts

### Example
```csharp
using System.Collections.Generic;
using System.Diagnostics;
using ElasticEmail.Api;
using ElasticEmail.Client;
using ElasticEmail.Model;

namespace Example
{
    public class ContactsByEmailPatchExample
    {
        public static void Main()
        {
            Configuration config = new Configuration();
            config.BasePath = "https://api.elasticemail.com/v5";
            // Configure API key authorization: apikey
            config.AddApiKey("X-Auth-Token", "YOUR_API_KEY");
            // Uncomment below to setup prefix (e.g. Bearer) for API key, if needed
            // config.AddApiKeyPrefix("X-Auth-Token", "Bearer");

            var apiInstance = new ContactsApi(config);
            var email = "email_example";  // string | The contact's email address.
            var contactChanges = new ContactChanges(); // ContactChanges | The fields to change.
            var xElasticEmailImpersonateAs = "xElasticEmailImpersonateAs_example";  // string | Email of a sub-account of the API key's account. The call then acts on that sub-account, as if made with its own key: for example, an email is sent from the sub-account. Leave it out to act on the key's own account. (optional) 

            try
            {
                // Update Contact
                ContactDetailsApi5Envelope result = apiInstance.ContactsByEmailPatch(email, contactChanges, xElasticEmailImpersonateAs);
                Debug.WriteLine(result);
            }
            catch (ApiException  e)
            {
                Debug.Print("Exception when calling ContactsApi.ContactsByEmailPatch: " + e.Message);
                Debug.Print("Status Code: " + e.ErrorCode);
                Debug.Print(e.StackTrace);
            }
        }
    }
}
```

#### Using the ContactsByEmailPatchWithHttpInfo variant
This returns an ApiResponse object which contains the response data, status code and headers.

```csharp
try
{
    // Update Contact
    ApiResponse<ContactDetailsApi5Envelope> response = apiInstance.ContactsByEmailPatchWithHttpInfo(email, contactChanges, xElasticEmailImpersonateAs);
    Debug.Write("Status Code: " + response.StatusCode);
    Debug.Write("Response Headers: " + response.Headers);
    Debug.Write("Response Body: " + response.Data);
}
catch (ApiException e)
{
    Debug.Print("Exception when calling ContactsApi.ContactsByEmailPatchWithHttpInfo: " + e.Message);
    Debug.Print("Status Code: " + e.ErrorCode);
    Debug.Print(e.StackTrace);
}
```

### Parameters

| Name | Type | Description | Notes |
|------|------|-------------|-------|
| **email** | **string** | The contact&#39;s email address. |  |
| **contactChanges** | [**ContactChanges**](ContactChanges.md) | The fields to change. |  |
| **xElasticEmailImpersonateAs** | **string** | Email of a sub-account of the API key&#39;s account. The call then acts on that sub-account, as if made with its own key: for example, an email is sent from the sub-account. Leave it out to act on the key&#39;s own account. | [optional]  |

### Return type

[**ContactDetailsApi5Envelope**](ContactDetailsApi5Envelope.md)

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

<a id="contactsdeletebyrulepost"></a>
# **ContactsDeleteByRulePost**
> ContactsDeletedApi5Envelope ContactsDeleteByRulePost (ContactSelectionByRule contactSelectionByRule, string xElasticEmailImpersonateAs = null)

Delete Contacts by Rule

Deletes the contacts that match a rule, and returns how many it deleted. The rule needs at least one complete condition; no operation deletes every contact. Deleted contacts leave their automations, but email already waiting to be sent to them is still sent; delete contacts by address to cancel it. Required Access Level: ModifyContacts

### Example
```csharp
using System.Collections.Generic;
using System.Diagnostics;
using ElasticEmail.Api;
using ElasticEmail.Client;
using ElasticEmail.Model;

namespace Example
{
    public class ContactsDeleteByRulePostExample
    {
        public static void Main()
        {
            Configuration config = new Configuration();
            config.BasePath = "https://api.elasticemail.com/v5";
            // Configure API key authorization: apikey
            config.AddApiKey("X-Auth-Token", "YOUR_API_KEY");
            // Uncomment below to setup prefix (e.g. Bearer) for API key, if needed
            // config.AddApiKeyPrefix("X-Auth-Token", "Bearer");

            var apiInstance = new ContactsApi(config);
            var contactSelectionByRule = new ContactSelectionByRule(); // ContactSelectionByRule | The rule that selects the contacts to delete.
            var xElasticEmailImpersonateAs = "xElasticEmailImpersonateAs_example";  // string | Email of a sub-account of the API key's account. The call then acts on that sub-account, as if made with its own key: for example, an email is sent from the sub-account. Leave it out to act on the key's own account. (optional) 

            try
            {
                // Delete Contacts by Rule
                ContactsDeletedApi5Envelope result = apiInstance.ContactsDeleteByRulePost(contactSelectionByRule, xElasticEmailImpersonateAs);
                Debug.WriteLine(result);
            }
            catch (ApiException  e)
            {
                Debug.Print("Exception when calling ContactsApi.ContactsDeleteByRulePost: " + e.Message);
                Debug.Print("Status Code: " + e.ErrorCode);
                Debug.Print(e.StackTrace);
            }
        }
    }
}
```

#### Using the ContactsDeleteByRulePostWithHttpInfo variant
This returns an ApiResponse object which contains the response data, status code and headers.

```csharp
try
{
    // Delete Contacts by Rule
    ApiResponse<ContactsDeletedApi5Envelope> response = apiInstance.ContactsDeleteByRulePostWithHttpInfo(contactSelectionByRule, xElasticEmailImpersonateAs);
    Debug.Write("Status Code: " + response.StatusCode);
    Debug.Write("Response Headers: " + response.Headers);
    Debug.Write("Response Body: " + response.Data);
}
catch (ApiException e)
{
    Debug.Print("Exception when calling ContactsApi.ContactsDeleteByRulePostWithHttpInfo: " + e.Message);
    Debug.Print("Status Code: " + e.ErrorCode);
    Debug.Print(e.StackTrace);
}
```

### Parameters

| Name | Type | Description | Notes |
|------|------|-------------|-------|
| **contactSelectionByRule** | [**ContactSelectionByRule**](ContactSelectionByRule.md) | The rule that selects the contacts to delete. |  |
| **xElasticEmailImpersonateAs** | **string** | Email of a sub-account of the API key&#39;s account. The call then acts on that sub-account, as if made with its own key: for example, an email is sent from the sub-account. Leave it out to act on the key&#39;s own account. | [optional]  |

### Return type

[**ContactsDeletedApi5Envelope**](ContactsDeletedApi5Envelope.md)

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

<a id="contactsdeletepost"></a>
# **ContactsDeletePost**
> ContactDeletionsApi5Envelope ContactsDeletePost (ContactSelectionByEmails contactSelectionByEmails, string xElasticEmailImpersonateAs = null)

Delete Contacts

Deletes contacts by address, up to 1,000. The response says, for each address, whether its contact was deleted or does not exist. Deleted contacts leave their automations. Email still waiting to be sent to every address given is cancelled, whether or not the account has a contact with it. No operation deletes every contact. Required Access Level: ModifyContacts

### Example
```csharp
using System.Collections.Generic;
using System.Diagnostics;
using ElasticEmail.Api;
using ElasticEmail.Client;
using ElasticEmail.Model;

namespace Example
{
    public class ContactsDeletePostExample
    {
        public static void Main()
        {
            Configuration config = new Configuration();
            config.BasePath = "https://api.elasticemail.com/v5";
            // Configure API key authorization: apikey
            config.AddApiKey("X-Auth-Token", "YOUR_API_KEY");
            // Uncomment below to setup prefix (e.g. Bearer) for API key, if needed
            // config.AddApiKeyPrefix("X-Auth-Token", "Bearer");

            var apiInstance = new ContactsApi(config);
            var contactSelectionByEmails = new ContactSelectionByEmails(); // ContactSelectionByEmails | Addresses of the contacts to delete.
            var xElasticEmailImpersonateAs = "xElasticEmailImpersonateAs_example";  // string | Email of a sub-account of the API key's account. The call then acts on that sub-account, as if made with its own key: for example, an email is sent from the sub-account. Leave it out to act on the key's own account. (optional) 

            try
            {
                // Delete Contacts
                ContactDeletionsApi5Envelope result = apiInstance.ContactsDeletePost(contactSelectionByEmails, xElasticEmailImpersonateAs);
                Debug.WriteLine(result);
            }
            catch (ApiException  e)
            {
                Debug.Print("Exception when calling ContactsApi.ContactsDeletePost: " + e.Message);
                Debug.Print("Status Code: " + e.ErrorCode);
                Debug.Print(e.StackTrace);
            }
        }
    }
}
```

#### Using the ContactsDeletePostWithHttpInfo variant
This returns an ApiResponse object which contains the response data, status code and headers.

```csharp
try
{
    // Delete Contacts
    ApiResponse<ContactDeletionsApi5Envelope> response = apiInstance.ContactsDeletePostWithHttpInfo(contactSelectionByEmails, xElasticEmailImpersonateAs);
    Debug.Write("Status Code: " + response.StatusCode);
    Debug.Write("Response Headers: " + response.Headers);
    Debug.Write("Response Body: " + response.Data);
}
catch (ApiException e)
{
    Debug.Print("Exception when calling ContactsApi.ContactsDeletePostWithHttpInfo: " + e.Message);
    Debug.Print("Status Code: " + e.ErrorCode);
    Debug.Print(e.StackTrace);
}
```

### Parameters

| Name | Type | Description | Notes |
|------|------|-------------|-------|
| **contactSelectionByEmails** | [**ContactSelectionByEmails**](ContactSelectionByEmails.md) | Addresses of the contacts to delete. |  |
| **xElasticEmailImpersonateAs** | **string** | Email of a sub-account of the API key&#39;s account. The call then acts on that sub-account, as if made with its own key: for example, an email is sent from the sub-account. Leave it out to act on the key&#39;s own account. | [optional]  |

### Return type

[**ContactDeletionsApi5Envelope**](ContactDeletionsApi5Envelope.md)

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

<a id="contactsexportallpost"></a>
# **ContactsExportAllPost**
> ContactExportApi5Envelope ContactsExportAllPost (ContactExportFileFormat? fileFormat = null, ContactExportCompressionFormat? compressionFormat = null, string fileName = null, string xElasticEmailImpersonateAs = null)

Export All Contacts

Starts an export of every contact on the account to a file. Poll the export's status until it is Ready, then download the file. Required Access Level: Export

### Example
```csharp
using System.Collections.Generic;
using System.Diagnostics;
using ElasticEmail.Api;
using ElasticEmail.Client;
using ElasticEmail.Model;

namespace Example
{
    public class ContactsExportAllPostExample
    {
        public static void Main()
        {
            Configuration config = new Configuration();
            config.BasePath = "https://api.elasticemail.com/v5";
            // Configure API key authorization: apikey
            config.AddApiKey("X-Auth-Token", "YOUR_API_KEY");
            // Uncomment below to setup prefix (e.g. Bearer) for API key, if needed
            // config.AddApiKeyPrefix("X-Auth-Token", "Bearer");

            var apiInstance = new ContactsApi(config);
            var fileFormat = (ContactExportFileFormat) "Csv";  // ContactExportFileFormat? | The file's format. (optional) 
            var compressionFormat = (ContactExportCompressionFormat) "None";  // ContactExportCompressionFormat? | The file's compression. (optional) 
            var fileName = "fileName_example";  // string | The file's name; the format's extension is added when missing. contacts.csv, for example, when left out. (optional) 
            var xElasticEmailImpersonateAs = "xElasticEmailImpersonateAs_example";  // string | Email of a sub-account of the API key's account. The call then acts on that sub-account, as if made with its own key: for example, an email is sent from the sub-account. Leave it out to act on the key's own account. (optional) 

            try
            {
                // Export All Contacts
                ContactExportApi5Envelope result = apiInstance.ContactsExportAllPost(fileFormat, compressionFormat, fileName, xElasticEmailImpersonateAs);
                Debug.WriteLine(result);
            }
            catch (ApiException  e)
            {
                Debug.Print("Exception when calling ContactsApi.ContactsExportAllPost: " + e.Message);
                Debug.Print("Status Code: " + e.ErrorCode);
                Debug.Print(e.StackTrace);
            }
        }
    }
}
```

#### Using the ContactsExportAllPostWithHttpInfo variant
This returns an ApiResponse object which contains the response data, status code and headers.

```csharp
try
{
    // Export All Contacts
    ApiResponse<ContactExportApi5Envelope> response = apiInstance.ContactsExportAllPostWithHttpInfo(fileFormat, compressionFormat, fileName, xElasticEmailImpersonateAs);
    Debug.Write("Status Code: " + response.StatusCode);
    Debug.Write("Response Headers: " + response.Headers);
    Debug.Write("Response Body: " + response.Data);
}
catch (ApiException e)
{
    Debug.Print("Exception when calling ContactsApi.ContactsExportAllPostWithHttpInfo: " + e.Message);
    Debug.Print("Status Code: " + e.ErrorCode);
    Debug.Print(e.StackTrace);
}
```

### Parameters

| Name | Type | Description | Notes |
|------|------|-------------|-------|
| **fileFormat** | **ContactExportFileFormat?** | The file&#39;s format. | [optional]  |
| **compressionFormat** | **ContactExportCompressionFormat?** | The file&#39;s compression. | [optional]  |
| **fileName** | **string** | The file&#39;s name; the format&#39;s extension is added when missing. contacts.csv, for example, when left out. | [optional]  |
| **xElasticEmailImpersonateAs** | **string** | Email of a sub-account of the API key&#39;s account. The call then acts on that sub-account, as if made with its own key: for example, an email is sent from the sub-account. Leave it out to act on the key&#39;s own account. | [optional]  |

### Return type

[**ContactExportApi5Envelope**](ContactExportApi5Envelope.md)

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

<a id="contactsexportbyidstatusget"></a>
# **ContactsExportByIdStatusGet**
> ContactExportStatusApi5Envelope ContactsExportByIdStatusGet (Guid id, string xElasticEmailImpersonateAs = null)

Get Contact Export Status

Returns where a contact export is. Its file can be downloaded once it is Ready. Required Access Level: Export

### Example
```csharp
using System.Collections.Generic;
using System.Diagnostics;
using ElasticEmail.Api;
using ElasticEmail.Client;
using ElasticEmail.Model;

namespace Example
{
    public class ContactsExportByIdStatusGetExample
    {
        public static void Main()
        {
            Configuration config = new Configuration();
            config.BasePath = "https://api.elasticemail.com/v5";
            // Configure API key authorization: apikey
            config.AddApiKey("X-Auth-Token", "YOUR_API_KEY");
            // Uncomment below to setup prefix (e.g. Bearer) for API key, if needed
            // config.AddApiKeyPrefix("X-Auth-Token", "Bearer");

            var apiInstance = new ContactsApi(config);
            var id = "id_example";  // Guid | The export's id, as the export operation returned it.
            var xElasticEmailImpersonateAs = "xElasticEmailImpersonateAs_example";  // string | Email of a sub-account of the API key's account. The call then acts on that sub-account, as if made with its own key: for example, an email is sent from the sub-account. Leave it out to act on the key's own account. (optional) 

            try
            {
                // Get Contact Export Status
                ContactExportStatusApi5Envelope result = apiInstance.ContactsExportByIdStatusGet(id, xElasticEmailImpersonateAs);
                Debug.WriteLine(result);
            }
            catch (ApiException  e)
            {
                Debug.Print("Exception when calling ContactsApi.ContactsExportByIdStatusGet: " + e.Message);
                Debug.Print("Status Code: " + e.ErrorCode);
                Debug.Print(e.StackTrace);
            }
        }
    }
}
```

#### Using the ContactsExportByIdStatusGetWithHttpInfo variant
This returns an ApiResponse object which contains the response data, status code and headers.

```csharp
try
{
    // Get Contact Export Status
    ApiResponse<ContactExportStatusApi5Envelope> response = apiInstance.ContactsExportByIdStatusGetWithHttpInfo(id, xElasticEmailImpersonateAs);
    Debug.Write("Status Code: " + response.StatusCode);
    Debug.Write("Response Headers: " + response.Headers);
    Debug.Write("Response Body: " + response.Data);
}
catch (ApiException e)
{
    Debug.Print("Exception when calling ContactsApi.ContactsExportByIdStatusGetWithHttpInfo: " + e.Message);
    Debug.Print("Status Code: " + e.ErrorCode);
    Debug.Print(e.StackTrace);
}
```

### Parameters

| Name | Type | Description | Notes |
|------|------|-------------|-------|
| **id** | **Guid** | The export&#39;s id, as the export operation returned it. |  |
| **xElasticEmailImpersonateAs** | **string** | Email of a sub-account of the API key&#39;s account. The call then acts on that sub-account, as if made with its own key: for example, an email is sent from the sub-account. Leave it out to act on the key&#39;s own account. | [optional]  |

### Return type

[**ContactExportStatusApi5Envelope**](ContactExportStatusApi5Envelope.md)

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

<a id="contactsexportbyrulepost"></a>
# **ContactsExportByRulePost**
> ContactExportApi5Envelope ContactsExportByRulePost (ContactSelectionByRule contactSelectionByRule, ContactExportFileFormat? fileFormat = null, ContactExportCompressionFormat? compressionFormat = null, string fileName = null, string xElasticEmailImpersonateAs = null)

Export Contacts by Rule

Starts an export of the contacts that match a rule to a file. The rule needs at least one complete condition; to export every contact, use the operation for all contacts. Poll the export's status until it is Ready, then download the file. Required Access Level: Export

### Example
```csharp
using System.Collections.Generic;
using System.Diagnostics;
using ElasticEmail.Api;
using ElasticEmail.Client;
using ElasticEmail.Model;

namespace Example
{
    public class ContactsExportByRulePostExample
    {
        public static void Main()
        {
            Configuration config = new Configuration();
            config.BasePath = "https://api.elasticemail.com/v5";
            // Configure API key authorization: apikey
            config.AddApiKey("X-Auth-Token", "YOUR_API_KEY");
            // Uncomment below to setup prefix (e.g. Bearer) for API key, if needed
            // config.AddApiKeyPrefix("X-Auth-Token", "Bearer");

            var apiInstance = new ContactsApi(config);
            var contactSelectionByRule = new ContactSelectionByRule(); // ContactSelectionByRule | The rule that selects the contacts to export.
            var fileFormat = (ContactExportFileFormat) "Csv";  // ContactExportFileFormat? | The file's format. (optional) 
            var compressionFormat = (ContactExportCompressionFormat) "None";  // ContactExportCompressionFormat? | The file's compression. (optional) 
            var fileName = "fileName_example";  // string | The file's name; the format's extension is added when missing. contacts.csv, for example, when left out. (optional) 
            var xElasticEmailImpersonateAs = "xElasticEmailImpersonateAs_example";  // string | Email of a sub-account of the API key's account. The call then acts on that sub-account, as if made with its own key: for example, an email is sent from the sub-account. Leave it out to act on the key's own account. (optional) 

            try
            {
                // Export Contacts by Rule
                ContactExportApi5Envelope result = apiInstance.ContactsExportByRulePost(contactSelectionByRule, fileFormat, compressionFormat, fileName, xElasticEmailImpersonateAs);
                Debug.WriteLine(result);
            }
            catch (ApiException  e)
            {
                Debug.Print("Exception when calling ContactsApi.ContactsExportByRulePost: " + e.Message);
                Debug.Print("Status Code: " + e.ErrorCode);
                Debug.Print(e.StackTrace);
            }
        }
    }
}
```

#### Using the ContactsExportByRulePostWithHttpInfo variant
This returns an ApiResponse object which contains the response data, status code and headers.

```csharp
try
{
    // Export Contacts by Rule
    ApiResponse<ContactExportApi5Envelope> response = apiInstance.ContactsExportByRulePostWithHttpInfo(contactSelectionByRule, fileFormat, compressionFormat, fileName, xElasticEmailImpersonateAs);
    Debug.Write("Status Code: " + response.StatusCode);
    Debug.Write("Response Headers: " + response.Headers);
    Debug.Write("Response Body: " + response.Data);
}
catch (ApiException e)
{
    Debug.Print("Exception when calling ContactsApi.ContactsExportByRulePostWithHttpInfo: " + e.Message);
    Debug.Print("Status Code: " + e.ErrorCode);
    Debug.Print(e.StackTrace);
}
```

### Parameters

| Name | Type | Description | Notes |
|------|------|-------------|-------|
| **contactSelectionByRule** | [**ContactSelectionByRule**](ContactSelectionByRule.md) | The rule that selects the contacts to export. |  |
| **fileFormat** | **ContactExportFileFormat?** | The file&#39;s format. | [optional]  |
| **compressionFormat** | **ContactExportCompressionFormat?** | The file&#39;s compression. | [optional]  |
| **fileName** | **string** | The file&#39;s name; the format&#39;s extension is added when missing. contacts.csv, for example, when left out. | [optional]  |
| **xElasticEmailImpersonateAs** | **string** | Email of a sub-account of the API key&#39;s account. The call then acts on that sub-account, as if made with its own key: for example, an email is sent from the sub-account. Leave it out to act on the key&#39;s own account. | [optional]  |

### Return type

[**ContactExportApi5Envelope**](ContactExportApi5Envelope.md)

### Authorization

[apikey](../README.md#apikey)

### HTTP request headers

 - **Content-Type**: application/json
 - **Accept**: application/json, application/problem+json


### HTTP response details
| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **202** | Accepted |  * Location -  <br>  |
| **0** | The call could not be completed. See &#x60;code&#x60; for the reason and &#x60;type&#x60; for its documentation. |  -  |

[[Back to top]](#) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to Model list]](../README.md#documentation-for-models) [[Back to README]](../README.md)

<a id="contactsexportpost"></a>
# **ContactsExportPost**
> ContactExportApi5Envelope ContactsExportPost (ContactSelectionByEmails contactSelectionByEmails, ContactExportFileFormat? fileFormat = null, ContactExportCompressionFormat? compressionFormat = null, string fileName = null, string xElasticEmailImpersonateAs = null)

Export Contacts

Starts an export of contacts given by address, up to 1,000, to a file. Poll the export's status until it is Ready, then download the file. Required Access Level: Export

### Example
```csharp
using System.Collections.Generic;
using System.Diagnostics;
using ElasticEmail.Api;
using ElasticEmail.Client;
using ElasticEmail.Model;

namespace Example
{
    public class ContactsExportPostExample
    {
        public static void Main()
        {
            Configuration config = new Configuration();
            config.BasePath = "https://api.elasticemail.com/v5";
            // Configure API key authorization: apikey
            config.AddApiKey("X-Auth-Token", "YOUR_API_KEY");
            // Uncomment below to setup prefix (e.g. Bearer) for API key, if needed
            // config.AddApiKeyPrefix("X-Auth-Token", "Bearer");

            var apiInstance = new ContactsApi(config);
            var contactSelectionByEmails = new ContactSelectionByEmails(); // ContactSelectionByEmails | Addresses of the contacts to export.
            var fileFormat = (ContactExportFileFormat) "Csv";  // ContactExportFileFormat? | The file's format. (optional) 
            var compressionFormat = (ContactExportCompressionFormat) "None";  // ContactExportCompressionFormat? | The file's compression. (optional) 
            var fileName = "fileName_example";  // string | The file's name; the format's extension is added when missing. contacts.csv, for example, when left out. (optional) 
            var xElasticEmailImpersonateAs = "xElasticEmailImpersonateAs_example";  // string | Email of a sub-account of the API key's account. The call then acts on that sub-account, as if made with its own key: for example, an email is sent from the sub-account. Leave it out to act on the key's own account. (optional) 

            try
            {
                // Export Contacts
                ContactExportApi5Envelope result = apiInstance.ContactsExportPost(contactSelectionByEmails, fileFormat, compressionFormat, fileName, xElasticEmailImpersonateAs);
                Debug.WriteLine(result);
            }
            catch (ApiException  e)
            {
                Debug.Print("Exception when calling ContactsApi.ContactsExportPost: " + e.Message);
                Debug.Print("Status Code: " + e.ErrorCode);
                Debug.Print(e.StackTrace);
            }
        }
    }
}
```

#### Using the ContactsExportPostWithHttpInfo variant
This returns an ApiResponse object which contains the response data, status code and headers.

```csharp
try
{
    // Export Contacts
    ApiResponse<ContactExportApi5Envelope> response = apiInstance.ContactsExportPostWithHttpInfo(contactSelectionByEmails, fileFormat, compressionFormat, fileName, xElasticEmailImpersonateAs);
    Debug.Write("Status Code: " + response.StatusCode);
    Debug.Write("Response Headers: " + response.Headers);
    Debug.Write("Response Body: " + response.Data);
}
catch (ApiException e)
{
    Debug.Print("Exception when calling ContactsApi.ContactsExportPostWithHttpInfo: " + e.Message);
    Debug.Print("Status Code: " + e.ErrorCode);
    Debug.Print(e.StackTrace);
}
```

### Parameters

| Name | Type | Description | Notes |
|------|------|-------------|-------|
| **contactSelectionByEmails** | [**ContactSelectionByEmails**](ContactSelectionByEmails.md) | Addresses of the contacts to export. |  |
| **fileFormat** | **ContactExportFileFormat?** | The file&#39;s format. | [optional]  |
| **compressionFormat** | **ContactExportCompressionFormat?** | The file&#39;s compression. | [optional]  |
| **fileName** | **string** | The file&#39;s name; the format&#39;s extension is added when missing. contacts.csv, for example, when left out. | [optional]  |
| **xElasticEmailImpersonateAs** | **string** | Email of a sub-account of the API key&#39;s account. The call then acts on that sub-account, as if made with its own key: for example, an email is sent from the sub-account. Leave it out to act on the key&#39;s own account. | [optional]  |

### Return type

[**ContactExportApi5Envelope**](ContactExportApi5Envelope.md)

### Authorization

[apikey](../README.md#apikey)

### HTTP request headers

 - **Content-Type**: application/json
 - **Accept**: application/json, application/problem+json


### HTTP response details
| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **202** | Accepted |  * Location -  <br>  |
| **0** | The call could not be completed. See &#x60;code&#x60; for the reason and &#x60;type&#x60; for its documentation. |  -  |

[[Back to top]](#) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to Model list]](../README.md#documentation-for-models) [[Back to README]](../README.md)

<a id="contactsget"></a>
# **ContactsGet**
> ContactDetailsListApi5Envelope ContactsGet (int? limit = null, int? offset = null, string xElasticEmailImpersonateAs = null)

List Contacts

Returns the account's contacts, newest first. Each contact says why its status stops marketing or transactional email, if it does. Pages reach 100,000 contacts deep (offset + limit); export the contacts to read further. Required Access Level: ViewContacts

### Example
```csharp
using System.Collections.Generic;
using System.Diagnostics;
using ElasticEmail.Api;
using ElasticEmail.Client;
using ElasticEmail.Model;

namespace Example
{
    public class ContactsGetExample
    {
        public static void Main()
        {
            Configuration config = new Configuration();
            config.BasePath = "https://api.elasticemail.com/v5";
            // Configure API key authorization: apikey
            config.AddApiKey("X-Auth-Token", "YOUR_API_KEY");
            // Uncomment below to setup prefix (e.g. Bearer) for API key, if needed
            // config.AddApiKeyPrefix("X-Auth-Token", "Bearer");

            var apiInstance = new ContactsApi(config);
            var limit = 50;  // int? | How many contacts to return. (optional)  (default to 50)
            var offset = 0;  // int? | How many contacts to skip. offset + limit can be at most 100,000. (optional)  (default to 0)
            var xElasticEmailImpersonateAs = "xElasticEmailImpersonateAs_example";  // string | Email of a sub-account of the API key's account. The call then acts on that sub-account, as if made with its own key: for example, an email is sent from the sub-account. Leave it out to act on the key's own account. (optional) 

            try
            {
                // List Contacts
                ContactDetailsListApi5Envelope result = apiInstance.ContactsGet(limit, offset, xElasticEmailImpersonateAs);
                Debug.WriteLine(result);
            }
            catch (ApiException  e)
            {
                Debug.Print("Exception when calling ContactsApi.ContactsGet: " + e.Message);
                Debug.Print("Status Code: " + e.ErrorCode);
                Debug.Print(e.StackTrace);
            }
        }
    }
}
```

#### Using the ContactsGetWithHttpInfo variant
This returns an ApiResponse object which contains the response data, status code and headers.

```csharp
try
{
    // List Contacts
    ApiResponse<ContactDetailsListApi5Envelope> response = apiInstance.ContactsGetWithHttpInfo(limit, offset, xElasticEmailImpersonateAs);
    Debug.Write("Status Code: " + response.StatusCode);
    Debug.Write("Response Headers: " + response.Headers);
    Debug.Write("Response Body: " + response.Data);
}
catch (ApiException e)
{
    Debug.Print("Exception when calling ContactsApi.ContactsGetWithHttpInfo: " + e.Message);
    Debug.Print("Status Code: " + e.ErrorCode);
    Debug.Print(e.StackTrace);
}
```

### Parameters

| Name | Type | Description | Notes |
|------|------|-------------|-------|
| **limit** | **int?** | How many contacts to return. | [optional] [default to 50] |
| **offset** | **int?** | How many contacts to skip. offset + limit can be at most 100,000. | [optional] [default to 0] |
| **xElasticEmailImpersonateAs** | **string** | Email of a sub-account of the API key&#39;s account. The call then acts on that sub-account, as if made with its own key: for example, an email is sent from the sub-account. Leave it out to act on the key&#39;s own account. | [optional]  |

### Return type

[**ContactDetailsListApi5Envelope**](ContactDetailsListApi5Envelope.md)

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

<a id="contactsimportfromurlpost"></a>
# **ContactsImportFromUrlPost**
> ContactImportApi5Envelope ContactsImportFromUrlPost (ContactImportFromUrl contactImportFromUrl, string xElasticEmailImpersonateAs = null)

Import Contacts from URL

Imports contacts from a CSV file, or from a ZIP archive holding one, that the service downloads from a public http or https URL, in the background. The file needs an Email column; its other columns that match contact fields are saved too. Required Access Level: ModifyContacts

### Example
```csharp
using System.Collections.Generic;
using System.Diagnostics;
using ElasticEmail.Api;
using ElasticEmail.Client;
using ElasticEmail.Model;

namespace Example
{
    public class ContactsImportFromUrlPostExample
    {
        public static void Main()
        {
            Configuration config = new Configuration();
            config.BasePath = "https://api.elasticemail.com/v5";
            // Configure API key authorization: apikey
            config.AddApiKey("X-Auth-Token", "YOUR_API_KEY");
            // Uncomment below to setup prefix (e.g. Bearer) for API key, if needed
            // config.AddApiKeyPrefix("X-Auth-Token", "Bearer");

            var apiInstance = new ContactsApi(config);
            var contactImportFromUrl = new ContactImportFromUrl(); // ContactImportFromUrl | Where to download the file from, and the list to add its contacts to.
            var xElasticEmailImpersonateAs = "xElasticEmailImpersonateAs_example";  // string | Email of a sub-account of the API key's account. The call then acts on that sub-account, as if made with its own key: for example, an email is sent from the sub-account. Leave it out to act on the key's own account. (optional) 

            try
            {
                // Import Contacts from URL
                ContactImportApi5Envelope result = apiInstance.ContactsImportFromUrlPost(contactImportFromUrl, xElasticEmailImpersonateAs);
                Debug.WriteLine(result);
            }
            catch (ApiException  e)
            {
                Debug.Print("Exception when calling ContactsApi.ContactsImportFromUrlPost: " + e.Message);
                Debug.Print("Status Code: " + e.ErrorCode);
                Debug.Print(e.StackTrace);
            }
        }
    }
}
```

#### Using the ContactsImportFromUrlPostWithHttpInfo variant
This returns an ApiResponse object which contains the response data, status code and headers.

```csharp
try
{
    // Import Contacts from URL
    ApiResponse<ContactImportApi5Envelope> response = apiInstance.ContactsImportFromUrlPostWithHttpInfo(contactImportFromUrl, xElasticEmailImpersonateAs);
    Debug.Write("Status Code: " + response.StatusCode);
    Debug.Write("Response Headers: " + response.Headers);
    Debug.Write("Response Body: " + response.Data);
}
catch (ApiException e)
{
    Debug.Print("Exception when calling ContactsApi.ContactsImportFromUrlPostWithHttpInfo: " + e.Message);
    Debug.Print("Status Code: " + e.ErrorCode);
    Debug.Print(e.StackTrace);
}
```

### Parameters

| Name | Type | Description | Notes |
|------|------|-------------|-------|
| **contactImportFromUrl** | [**ContactImportFromUrl**](ContactImportFromUrl.md) | Where to download the file from, and the list to add its contacts to. |  |
| **xElasticEmailImpersonateAs** | **string** | Email of a sub-account of the API key&#39;s account. The call then acts on that sub-account, as if made with its own key: for example, an email is sent from the sub-account. Leave it out to act on the key&#39;s own account. | [optional]  |

### Return type

[**ContactImportApi5Envelope**](ContactImportApi5Envelope.md)

### Authorization

[apikey](../README.md#apikey)

### HTTP request headers

 - **Content-Type**: application/json
 - **Accept**: application/json, application/problem+json


### HTTP response details
| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **202** | Accepted |  * Location -  <br>  |
| **0** | The call could not be completed. See &#x60;code&#x60; for the reason and &#x60;type&#x60; for its documentation. |  -  |

[[Back to top]](#) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to Model list]](../README.md#documentation-for-models) [[Back to README]](../README.md)

<a id="contactsimportpost"></a>
# **ContactsImportPost**
> ContactImportApi5Envelope ContactsImportPost (System.IO.Stream body, string contentDisposition = null, string listName = null, string encodingName = null, string xElasticEmailImpersonateAs = null)

Import Contacts

Imports contacts from a CSV file, or from a ZIP archive holding one, sent as the raw request body with its name in Content-Disposition, such as attachment; filename=\"contacts.csv\". The file needs an Email column; its other columns that match contact fields are saved too. The contacts are saved before the response. Send the file's raw bytes as the whole body, not JSON or multipart, with the file's own Content-Type (such as application/pdf, or application/octet-stream) and its name in a Content-Disposition header; give the operation's other values as query parameters. A file that is itself JSON goes as application/octet-stream, since a JSON body is taken for a mistake, such as base64 in JSON. Required Access Level: ModifyContacts

### Example
```csharp
using System.Collections.Generic;
using System.Diagnostics;
using ElasticEmail.Api;
using ElasticEmail.Client;
using ElasticEmail.Model;

namespace Example
{
    public class ContactsImportPostExample
    {
        public static void Main()
        {
            Configuration config = new Configuration();
            config.BasePath = "https://api.elasticemail.com/v5";
            // Configure API key authorization: apikey
            config.AddApiKey("X-Auth-Token", "YOUR_API_KEY");
            // Uncomment below to setup prefix (e.g. Bearer) for API key, if needed
            // config.AddApiKeyPrefix("X-Auth-Token", "Bearer");

            var apiInstance = new ContactsApi(config);
            var body = new System.IO.MemoryStream(System.IO.File.ReadAllBytes("/path/to/file.txt"));  // System.IO.Stream | Send the file's raw bytes as the whole body, not JSON or multipart, with the file's own Content-Type (such as application/pdf, or application/octet-stream) and its name in a Content-Disposition header; give the operation's other values as query parameters. A file that is itself JSON goes as application/octet-stream, since a JSON body is taken for a mistake, such as base64 in JSON. The file to import, sent as the whole body.
            var contentDisposition = "contentDisposition_example";  // string | The file's name, as attachment; filename=\"name.ext\" (or filename*= for a non-ASCII name). (optional) 
            var listName = "listName_example";  // string | The exact name of an existing list to add the contacts to. Leave out to add them to no list. (optional) 
            var encodingName = "encodingName_example";  // string | The file's text encoding, such as utf-8 or iso-8859-1; utf-8 when left out. (optional) 
            var xElasticEmailImpersonateAs = "xElasticEmailImpersonateAs_example";  // string | Email of a sub-account of the API key's account. The call then acts on that sub-account, as if made with its own key: for example, an email is sent from the sub-account. Leave it out to act on the key's own account. (optional) 

            try
            {
                // Import Contacts
                ContactImportApi5Envelope result = apiInstance.ContactsImportPost(body, contentDisposition, listName, encodingName, xElasticEmailImpersonateAs);
                Debug.WriteLine(result);
            }
            catch (ApiException  e)
            {
                Debug.Print("Exception when calling ContactsApi.ContactsImportPost: " + e.Message);
                Debug.Print("Status Code: " + e.ErrorCode);
                Debug.Print(e.StackTrace);
            }
        }
    }
}
```

#### Using the ContactsImportPostWithHttpInfo variant
This returns an ApiResponse object which contains the response data, status code and headers.

```csharp
try
{
    // Import Contacts
    ApiResponse<ContactImportApi5Envelope> response = apiInstance.ContactsImportPostWithHttpInfo(body, contentDisposition, listName, encodingName, xElasticEmailImpersonateAs);
    Debug.Write("Status Code: " + response.StatusCode);
    Debug.Write("Response Headers: " + response.Headers);
    Debug.Write("Response Body: " + response.Data);
}
catch (ApiException e)
{
    Debug.Print("Exception when calling ContactsApi.ContactsImportPostWithHttpInfo: " + e.Message);
    Debug.Print("Status Code: " + e.ErrorCode);
    Debug.Print(e.StackTrace);
}
```

### Parameters

| Name | Type | Description | Notes |
|------|------|-------------|-------|
| **body** | **System.IO.Stream****System.IO.Stream** | Send the file&#39;s raw bytes as the whole body, not JSON or multipart, with the file&#39;s own Content-Type (such as application/pdf, or application/octet-stream) and its name in a Content-Disposition header; give the operation&#39;s other values as query parameters. A file that is itself JSON goes as application/octet-stream, since a JSON body is taken for a mistake, such as base64 in JSON. The file to import, sent as the whole body. |  |
| **contentDisposition** | **string** | The file&#39;s name, as attachment; filename&#x3D;\&quot;name.ext\&quot; (or filename*&#x3D; for a non-ASCII name). | [optional]  |
| **listName** | **string** | The exact name of an existing list to add the contacts to. Leave out to add them to no list. | [optional]  |
| **encodingName** | **string** | The file&#39;s text encoding, such as utf-8 or iso-8859-1; utf-8 when left out. | [optional]  |
| **xElasticEmailImpersonateAs** | **string** | Email of a sub-account of the API key&#39;s account. The call then acts on that sub-account, as if made with its own key: for example, an email is sent from the sub-account. Leave it out to act on the key&#39;s own account. | [optional]  |

### Return type

[**ContactImportApi5Envelope**](ContactImportApi5Envelope.md)

### Authorization

[apikey](../README.md#apikey)

### HTTP request headers

 - **Content-Type**: application/octet-stream
 - **Accept**: application/json, application/problem+json


### HTTP response details
| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **202** | Accepted |  * Location -  <br>  |
| **0** | The call could not be completed. See &#x60;code&#x60; for the reason and &#x60;type&#x60; for its documentation. |  -  |

[[Back to top]](#) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to Model list]](../README.md#documentation-for-models) [[Back to README]](../README.md)

<a id="contactspost"></a>
# **ContactsPost**
> ContactAdditionsApi5Envelope ContactsPost (ContactsToAdd contactsToAdd, string xElasticEmailImpersonateAs = null)

Add Contacts

Adds up to 1,000 contacts, or updates the account's contacts that already have these addresses, and returns once they are saved. The response gives each contact as stored, and says whether it was created, updated, or kept the status it had: an existing contact's status changes only from Active, Engaged or Transactional to a status that stops some email, and a deleted contact comes back under the same rule. As in v4, an existing contact is replaced with the values given: its names, custom fields and consent that the request leaves out are cleared. To change only some fields of a contact, update it instead. Engaged, Bounced and NotConfirmed are refused for every contact, and so is an address the contact database would take for a stored contact's address with other accents. Custom fields the account does not have are ignored, and a note names them. A custom-field value its field cannot hold (one of the wrong type, or one too long) is refused when one contact is sent; when more are sent it is stored blank, or cut to the field's length, as in v4, and the response gives the contact as stored. Contacts that join a list start its on-add campaigns and automations. On an account that sells paid newsletters, an existing contact left with the status Transactional, Inactive, Unsubscribed or Abuse, given or kept, has its paid subscriptions cancelled. Required Access Level: ModifyContacts

### Example
```csharp
using System.Collections.Generic;
using System.Diagnostics;
using ElasticEmail.Api;
using ElasticEmail.Client;
using ElasticEmail.Model;

namespace Example
{
    public class ContactsPostExample
    {
        public static void Main()
        {
            Configuration config = new Configuration();
            config.BasePath = "https://api.elasticemail.com/v5";
            // Configure API key authorization: apikey
            config.AddApiKey("X-Auth-Token", "YOUR_API_KEY");
            // Uncomment below to setup prefix (e.g. Bearer) for API key, if needed
            // config.AddApiKeyPrefix("X-Auth-Token", "Bearer");

            var apiInstance = new ContactsApi(config);
            var contactsToAdd = new ContactsToAdd(); // ContactsToAdd | The contacts to add, and the lists to add them to.
            var xElasticEmailImpersonateAs = "xElasticEmailImpersonateAs_example";  // string | Email of a sub-account of the API key's account. The call then acts on that sub-account, as if made with its own key: for example, an email is sent from the sub-account. Leave it out to act on the key's own account. (optional) 

            try
            {
                // Add Contacts
                ContactAdditionsApi5Envelope result = apiInstance.ContactsPost(contactsToAdd, xElasticEmailImpersonateAs);
                Debug.WriteLine(result);
            }
            catch (ApiException  e)
            {
                Debug.Print("Exception when calling ContactsApi.ContactsPost: " + e.Message);
                Debug.Print("Status Code: " + e.ErrorCode);
                Debug.Print(e.StackTrace);
            }
        }
    }
}
```

#### Using the ContactsPostWithHttpInfo variant
This returns an ApiResponse object which contains the response data, status code and headers.

```csharp
try
{
    // Add Contacts
    ApiResponse<ContactAdditionsApi5Envelope> response = apiInstance.ContactsPostWithHttpInfo(contactsToAdd, xElasticEmailImpersonateAs);
    Debug.Write("Status Code: " + response.StatusCode);
    Debug.Write("Response Headers: " + response.Headers);
    Debug.Write("Response Body: " + response.Data);
}
catch (ApiException e)
{
    Debug.Print("Exception when calling ContactsApi.ContactsPostWithHttpInfo: " + e.Message);
    Debug.Print("Status Code: " + e.ErrorCode);
    Debug.Print(e.StackTrace);
}
```

### Parameters

| Name | Type | Description | Notes |
|------|------|-------------|-------|
| **contactsToAdd** | [**ContactsToAdd**](ContactsToAdd.md) | The contacts to add, and the lists to add them to. |  |
| **xElasticEmailImpersonateAs** | **string** | Email of a sub-account of the API key&#39;s account. The call then acts on that sub-account, as if made with its own key: for example, an email is sent from the sub-account. Leave it out to act on the key&#39;s own account. | [optional]  |

### Return type

[**ContactAdditionsApi5Envelope**](ContactAdditionsApi5Envelope.md)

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

