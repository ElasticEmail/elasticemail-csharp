# ElasticEmail.Model.ListToAdd
A new list.

## Properties

Name | Type | Description | Notes
------------ | ------------- | ------------- | -------------
**Name** | **string** | Name for the list, at most 128 characters, without an apostrophe, slash, backslash, newline or tab. It must not be the name of another list or segment on the account, nor &#39;All Contacts&#39;, the built-in segment of every contact. | 
**AllowUnsubscribe** | **bool?** | Whether the unsubscribe page lets a recipient leave only this list, rather than unsubscribe from all email. Left out, it does not. | [optional] 
**Emails** | **List&lt;string&gt;** | Addresses of existing contacts to put on the list, at most 1,000. Left out or empty creates an empty list. | [optional] 

[[Back to Model list]](../README.md#documentation-for-models) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to README]](../README.md)

