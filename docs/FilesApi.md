# ElasticEmail.Api.FilesApi

All URIs are relative to *https://api.elasticemail.com/v5*

| Method | HTTP request | Description |
|--------|--------------|-------------|
| [**FilesByNameDelete**](FilesApi.md#filesbynamedelete) | **DELETE** /files/{name} | Delete File |
| [**FilesByNameGet**](FilesApi.md#filesbynameget) | **GET** /files/{name} | Download File |
| [**FilesByNameInfoGet**](FilesApi.md#filesbynameinfoget) | **GET** /files/{name}/info | Load File Details |
| [**FilesGet**](FilesApi.md#filesget) | **GET** /files | List Files |
| [**FilesPost**](FilesApi.md#filespost) | **POST** /files | Upload File |

<a id="filesbynamedelete"></a>
# **FilesByNameDelete**
> Api5Envelope FilesByNameDelete (string name, string xElasticEmailImpersonateAs = null)

Delete File

Permanently deletes all of the account's files with the given name, including any historical duplicates. Required Access Level: ModifyFiles

### Example
```csharp
using System.Collections.Generic;
using System.Diagnostics;
using ElasticEmail.Api;
using ElasticEmail.Client;
using ElasticEmail.Model;

namespace Example
{
    public class FilesByNameDeleteExample
    {
        public static void Main()
        {
            Configuration config = new Configuration();
            config.BasePath = "https://api.elasticemail.com/v5";
            // Configure API key authorization: apikey
            config.AddApiKey("X-Auth-Token", "YOUR_API_KEY");
            // Uncomment below to setup prefix (e.g. Bearer) for API key, if needed
            // config.AddApiKeyPrefix("X-Auth-Token", "Bearer");

            var apiInstance = new FilesApi(config);
            var name = "name_example";  // string | Name of the files to delete. Every file with this name on the account is removed.
            var xElasticEmailImpersonateAs = "xElasticEmailImpersonateAs_example";  // string | Email of a sub-account of the API key's account. The call then acts on that sub-account, as if made with its own key: for example, an email is sent from the sub-account. Leave it out to act on the key's own account. (optional) 

            try
            {
                // Delete File
                Api5Envelope result = apiInstance.FilesByNameDelete(name, xElasticEmailImpersonateAs);
                Debug.WriteLine(result);
            }
            catch (ApiException  e)
            {
                Debug.Print("Exception when calling FilesApi.FilesByNameDelete: " + e.Message);
                Debug.Print("Status Code: " + e.ErrorCode);
                Debug.Print(e.StackTrace);
            }
        }
    }
}
```

#### Using the FilesByNameDeleteWithHttpInfo variant
This returns an ApiResponse object which contains the response data, status code and headers.

```csharp
try
{
    // Delete File
    ApiResponse<Api5Envelope> response = apiInstance.FilesByNameDeleteWithHttpInfo(name, xElasticEmailImpersonateAs);
    Debug.Write("Status Code: " + response.StatusCode);
    Debug.Write("Response Headers: " + response.Headers);
    Debug.Write("Response Body: " + response.Data);
}
catch (ApiException e)
{
    Debug.Print("Exception when calling FilesApi.FilesByNameDeleteWithHttpInfo: " + e.Message);
    Debug.Print("Status Code: " + e.ErrorCode);
    Debug.Print(e.StackTrace);
}
```

### Parameters

| Name | Type | Description | Notes |
|------|------|-------------|-------|
| **name** | **string** | Name of the files to delete. Every file with this name on the account is removed. |  |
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

<a id="filesbynameget"></a>
# **FilesByNameGet**
> System.IO.Stream FilesByNameGet (string name, string xElasticEmailImpersonateAs = null)

Download File

Downloads the file bytes. Errors are returned as problem responses instead of file content. Required Access Level: ViewFiles

### Example
```csharp
using System.Collections.Generic;
using System.Diagnostics;
using ElasticEmail.Api;
using ElasticEmail.Client;
using ElasticEmail.Model;

namespace Example
{
    public class FilesByNameGetExample
    {
        public static void Main()
        {
            Configuration config = new Configuration();
            config.BasePath = "https://api.elasticemail.com/v5";
            // Configure API key authorization: apikey
            config.AddApiKey("X-Auth-Token", "YOUR_API_KEY");
            // Uncomment below to setup prefix (e.g. Bearer) for API key, if needed
            // config.AddApiKeyPrefix("X-Auth-Token", "Bearer");

            var apiInstance = new FilesApi(config);
            var name = "name_example";  // string | Name of the file to download.
            var xElasticEmailImpersonateAs = "xElasticEmailImpersonateAs_example";  // string | Email of a sub-account of the API key's account. The call then acts on that sub-account, as if made with its own key: for example, an email is sent from the sub-account. Leave it out to act on the key's own account. (optional) 

            try
            {
                // Download File
                System.IO.Stream result = apiInstance.FilesByNameGet(name, xElasticEmailImpersonateAs);
                Debug.WriteLine(result);
            }
            catch (ApiException  e)
            {
                Debug.Print("Exception when calling FilesApi.FilesByNameGet: " + e.Message);
                Debug.Print("Status Code: " + e.ErrorCode);
                Debug.Print(e.StackTrace);
            }
        }
    }
}
```

#### Using the FilesByNameGetWithHttpInfo variant
This returns an ApiResponse object which contains the response data, status code and headers.

```csharp
try
{
    // Download File
    ApiResponse<System.IO.Stream> response = apiInstance.FilesByNameGetWithHttpInfo(name, xElasticEmailImpersonateAs);
    Debug.Write("Status Code: " + response.StatusCode);
    Debug.Write("Response Headers: " + response.Headers);
    Debug.Write("Response Body: " + response.Data);
}
catch (ApiException e)
{
    Debug.Print("Exception when calling FilesApi.FilesByNameGetWithHttpInfo: " + e.Message);
    Debug.Print("Status Code: " + e.ErrorCode);
    Debug.Print(e.StackTrace);
}
```

### Parameters

| Name | Type | Description | Notes |
|------|------|-------------|-------|
| **name** | **string** | Name of the file to download. |  |
| **xElasticEmailImpersonateAs** | **string** | Email of a sub-account of the API key&#39;s account. The call then acts on that sub-account, as if made with its own key: for example, an email is sent from the sub-account. Leave it out to act on the key&#39;s own account. | [optional]  |

### Return type

**System.IO.Stream**

### Authorization

[apikey](../README.md#apikey)

### HTTP request headers

 - **Content-Type**: Not defined
 - **Accept**: application/*, application/problem+json


### HTTP response details
| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **200** | OK |  -  |
| **0** | The call could not be completed. See &#x60;code&#x60; for the reason and &#x60;type&#x60; for its documentation. |  -  |

[[Back to top]](#) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to Model list]](../README.md#documentation-for-models) [[Back to README]](../README.md)

<a id="filesbynameinfoget"></a>
# **FilesByNameInfoGet**
> StoredFileApi5Envelope FilesByNameInfoGet (string name, string xElasticEmailImpersonateAs = null)

Load File Details

Returns metadata for a file owned by the account. Required Access Level: ViewFiles

### Example
```csharp
using System.Collections.Generic;
using System.Diagnostics;
using ElasticEmail.Api;
using ElasticEmail.Client;
using ElasticEmail.Model;

namespace Example
{
    public class FilesByNameInfoGetExample
    {
        public static void Main()
        {
            Configuration config = new Configuration();
            config.BasePath = "https://api.elasticemail.com/v5";
            // Configure API key authorization: apikey
            config.AddApiKey("X-Auth-Token", "YOUR_API_KEY");
            // Uncomment below to setup prefix (e.g. Bearer) for API key, if needed
            // config.AddApiKeyPrefix("X-Auth-Token", "Bearer");

            var apiInstance = new FilesApi(config);
            var name = "name_example";  // string | Name of the file.
            var xElasticEmailImpersonateAs = "xElasticEmailImpersonateAs_example";  // string | Email of a sub-account of the API key's account. The call then acts on that sub-account, as if made with its own key: for example, an email is sent from the sub-account. Leave it out to act on the key's own account. (optional) 

            try
            {
                // Load File Details
                StoredFileApi5Envelope result = apiInstance.FilesByNameInfoGet(name, xElasticEmailImpersonateAs);
                Debug.WriteLine(result);
            }
            catch (ApiException  e)
            {
                Debug.Print("Exception when calling FilesApi.FilesByNameInfoGet: " + e.Message);
                Debug.Print("Status Code: " + e.ErrorCode);
                Debug.Print(e.StackTrace);
            }
        }
    }
}
```

#### Using the FilesByNameInfoGetWithHttpInfo variant
This returns an ApiResponse object which contains the response data, status code and headers.

```csharp
try
{
    // Load File Details
    ApiResponse<StoredFileApi5Envelope> response = apiInstance.FilesByNameInfoGetWithHttpInfo(name, xElasticEmailImpersonateAs);
    Debug.Write("Status Code: " + response.StatusCode);
    Debug.Write("Response Headers: " + response.Headers);
    Debug.Write("Response Body: " + response.Data);
}
catch (ApiException e)
{
    Debug.Print("Exception when calling FilesApi.FilesByNameInfoGetWithHttpInfo: " + e.Message);
    Debug.Print("Status Code: " + e.ErrorCode);
    Debug.Print(e.StackTrace);
}
```

### Parameters

| Name | Type | Description | Notes |
|------|------|-------------|-------|
| **name** | **string** | Name of the file. |  |
| **xElasticEmailImpersonateAs** | **string** | Email of a sub-account of the API key&#39;s account. The call then acts on that sub-account, as if made with its own key: for example, an email is sent from the sub-account. Leave it out to act on the key&#39;s own account. | [optional]  |

### Return type

[**StoredFileApi5Envelope**](StoredFileApi5Envelope.md)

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

<a id="filesget"></a>
# **FilesGet**
> StoredFileListApi5Envelope FilesGet (int? limit = null, int? offset = null, string xElasticEmailImpersonateAs = null)

List Files

Returns a page of files owned by the account, ordered by creation ID ascending. Required Access Level: ViewFiles

### Example
```csharp
using System.Collections.Generic;
using System.Diagnostics;
using ElasticEmail.Api;
using ElasticEmail.Client;
using ElasticEmail.Model;

namespace Example
{
    public class FilesGetExample
    {
        public static void Main()
        {
            Configuration config = new Configuration();
            config.BasePath = "https://api.elasticemail.com/v5";
            // Configure API key authorization: apikey
            config.AddApiKey("X-Auth-Token", "YOUR_API_KEY");
            // Uncomment below to setup prefix (e.g. Bearer) for API key, if needed
            // config.AddApiKeyPrefix("X-Auth-Token", "Bearer");

            var apiInstance = new FilesApi(config);
            var limit = 50;  // int? | Maximum number of files to return. (optional)  (default to 50)
            var offset = 0;  // int? | Number of files to skip. (optional)  (default to 0)
            var xElasticEmailImpersonateAs = "xElasticEmailImpersonateAs_example";  // string | Email of a sub-account of the API key's account. The call then acts on that sub-account, as if made with its own key: for example, an email is sent from the sub-account. Leave it out to act on the key's own account. (optional) 

            try
            {
                // List Files
                StoredFileListApi5Envelope result = apiInstance.FilesGet(limit, offset, xElasticEmailImpersonateAs);
                Debug.WriteLine(result);
            }
            catch (ApiException  e)
            {
                Debug.Print("Exception when calling FilesApi.FilesGet: " + e.Message);
                Debug.Print("Status Code: " + e.ErrorCode);
                Debug.Print(e.StackTrace);
            }
        }
    }
}
```

#### Using the FilesGetWithHttpInfo variant
This returns an ApiResponse object which contains the response data, status code and headers.

```csharp
try
{
    // List Files
    ApiResponse<StoredFileListApi5Envelope> response = apiInstance.FilesGetWithHttpInfo(limit, offset, xElasticEmailImpersonateAs);
    Debug.Write("Status Code: " + response.StatusCode);
    Debug.Write("Response Headers: " + response.Headers);
    Debug.Write("Response Body: " + response.Data);
}
catch (ApiException e)
{
    Debug.Print("Exception when calling FilesApi.FilesGetWithHttpInfo: " + e.Message);
    Debug.Print("Status Code: " + e.ErrorCode);
    Debug.Print(e.StackTrace);
}
```

### Parameters

| Name | Type | Description | Notes |
|------|------|-------------|-------|
| **limit** | **int?** | Maximum number of files to return. | [optional] [default to 50] |
| **offset** | **int?** | Number of files to skip. | [optional] [default to 0] |
| **xElasticEmailImpersonateAs** | **string** | Email of a sub-account of the API key&#39;s account. The call then acts on that sub-account, as if made with its own key: for example, an email is sent from the sub-account. Leave it out to act on the key&#39;s own account. | [optional]  |

### Return type

[**StoredFileListApi5Envelope**](StoredFileListApi5Envelope.md)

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

<a id="filespost"></a>
# **FilesPost**
> StoredFileApi5Envelope FilesPost (System.IO.Stream body, string contentDisposition = null, int? expiresAfterDays = null, string xElasticEmailImpersonateAs = null)

Upload File

Uploads one file sent as the raw request body, with its name in Content-Disposition. Send the file's raw bytes as the whole body, not JSON or multipart, with the file's own Content-Type (such as application/pdf, or application/octet-stream) and its name in a Content-Disposition header; give the operation's other values as query parameters. A file that is itself JSON goes as application/octet-stream, since a JSON body is taken for a mistake, such as base64 in JSON. Required Access Level: ModifyFiles

### Example
```csharp
using System.Collections.Generic;
using System.Diagnostics;
using ElasticEmail.Api;
using ElasticEmail.Client;
using ElasticEmail.Model;

namespace Example
{
    public class FilesPostExample
    {
        public static void Main()
        {
            Configuration config = new Configuration();
            config.BasePath = "https://api.elasticemail.com/v5";
            // Configure API key authorization: apikey
            config.AddApiKey("X-Auth-Token", "YOUR_API_KEY");
            // Uncomment below to setup prefix (e.g. Bearer) for API key, if needed
            // config.AddApiKeyPrefix("X-Auth-Token", "Bearer");

            var apiInstance = new FilesApi(config);
            var body = new System.IO.MemoryStream(System.IO.File.ReadAllBytes("/path/to/file.txt"));  // System.IO.Stream | Send the file's raw bytes as the whole body, not JSON or multipart, with the file's own Content-Type (such as application/pdf, or application/octet-stream) and its name in a Content-Disposition header; give the operation's other values as query parameters. A file that is itself JSON goes as application/octet-stream, since a JSON body is taken for a mistake, such as base64 in JSON. File sent as the whole body, with its name in Content-Disposition.
            var contentDisposition = "contentDisposition_example";  // string | The file's name, as attachment; filename=\"name.ext\" (or filename*= for a non-ASCII name). (optional) 
            var expiresAfterDays = 35;  // int? | Days to retain the file; defaults to 35. A value of zero or less means no expiry. (optional)  (default to 35)
            var xElasticEmailImpersonateAs = "xElasticEmailImpersonateAs_example";  // string | Email of a sub-account of the API key's account. The call then acts on that sub-account, as if made with its own key: for example, an email is sent from the sub-account. Leave it out to act on the key's own account. (optional) 

            try
            {
                // Upload File
                StoredFileApi5Envelope result = apiInstance.FilesPost(body, contentDisposition, expiresAfterDays, xElasticEmailImpersonateAs);
                Debug.WriteLine(result);
            }
            catch (ApiException  e)
            {
                Debug.Print("Exception when calling FilesApi.FilesPost: " + e.Message);
                Debug.Print("Status Code: " + e.ErrorCode);
                Debug.Print(e.StackTrace);
            }
        }
    }
}
```

#### Using the FilesPostWithHttpInfo variant
This returns an ApiResponse object which contains the response data, status code and headers.

```csharp
try
{
    // Upload File
    ApiResponse<StoredFileApi5Envelope> response = apiInstance.FilesPostWithHttpInfo(body, contentDisposition, expiresAfterDays, xElasticEmailImpersonateAs);
    Debug.Write("Status Code: " + response.StatusCode);
    Debug.Write("Response Headers: " + response.Headers);
    Debug.Write("Response Body: " + response.Data);
}
catch (ApiException e)
{
    Debug.Print("Exception when calling FilesApi.FilesPostWithHttpInfo: " + e.Message);
    Debug.Print("Status Code: " + e.ErrorCode);
    Debug.Print(e.StackTrace);
}
```

### Parameters

| Name | Type | Description | Notes |
|------|------|-------------|-------|
| **body** | **System.IO.Stream****System.IO.Stream** | Send the file&#39;s raw bytes as the whole body, not JSON or multipart, with the file&#39;s own Content-Type (such as application/pdf, or application/octet-stream) and its name in a Content-Disposition header; give the operation&#39;s other values as query parameters. A file that is itself JSON goes as application/octet-stream, since a JSON body is taken for a mistake, such as base64 in JSON. File sent as the whole body, with its name in Content-Disposition. |  |
| **contentDisposition** | **string** | The file&#39;s name, as attachment; filename&#x3D;\&quot;name.ext\&quot; (or filename*&#x3D; for a non-ASCII name). | [optional]  |
| **expiresAfterDays** | **int?** | Days to retain the file; defaults to 35. A value of zero or less means no expiry. | [optional] [default to 35] |
| **xElasticEmailImpersonateAs** | **string** | Email of a sub-account of the API key&#39;s account. The call then acts on that sub-account, as if made with its own key: for example, an email is sent from the sub-account. Leave it out to act on the key&#39;s own account. | [optional]  |

### Return type

[**StoredFileApi5Envelope**](StoredFileApi5Envelope.md)

### Authorization

[apikey](../README.md#apikey)

### HTTP request headers

 - **Content-Type**: application/octet-stream
 - **Accept**: application/json, application/problem+json


### HTTP response details
| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **201** | Created |  * Location -  <br>  |
| **0** | The call could not be completed. See &#x60;code&#x60; for the reason and &#x60;type&#x60; for its documentation. |  -  |

[[Back to top]](#) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to Model list]](../README.md#documentation-for-models) [[Back to README]](../README.md)

