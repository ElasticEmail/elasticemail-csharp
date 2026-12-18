# ElasticEmail.Model.MergeFileEmail
An email sent separately to each recipient listed in a CSV file that is sent with it.

## Properties

Name | Type | Description | Notes
------------ | ------------- | ------------- | -------------
**MergeFileName** | **string** | File name of the &#39;files&#39; part that holds the recipients: a CSV with a header row, the email address in the first column, and one column per merge field used in the content as {name}. Every other file is attached. | 
**Content** | [**EmailContent**](EmailContent.md) |  | 
**Options** | [**EmailOptions**](EmailOptions.md) |  | [optional] 

[[Back to Model list]](../README.md#documentation-for-models) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to README]](../README.md)

