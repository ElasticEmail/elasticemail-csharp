# ElasticEmail.Model.EmailTransactionRecipients
The addresses of a send's recipients, by what has happened to them.

## Properties

Name | Type | Description | Notes
------------ | ------------- | ------------- | -------------
**Pending** | **List&lt;string&gt;** | Recipients still waiting to be sent or retried. | 
**Delivered** | **List&lt;string&gt;** | Recipients that were delivered. | 
**Opened** | **List&lt;string&gt;** | Recipients that opened the email. | 
**Clicked** | **List&lt;string&gt;** | Recipients that clicked a link. | 
**Unsubscribed** | **List&lt;string&gt;** | Recipients that unsubscribed. | 
**AbuseReports** | **List&lt;string&gt;** | Recipients that reported the email as spam. | 

[[Back to Model list]](../README.md#documentation-for-models) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to README]](../README.md)

