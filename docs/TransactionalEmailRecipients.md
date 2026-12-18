# ElasticEmail.Model.TransactionalEmailRecipients
The recipients of a transactional email. To, CC and BCC together may hold at most 50 addresses.

## Properties

Name | Type | Description | Notes
------------ | ------------- | ------------- | -------------
**To** | **List&lt;string&gt;** | Addresses the email is sent to, e.g. anna@example.org. At least one is required. | 
**CC** | **List&lt;string&gt;** | Addresses copied in, visible to every recipient. | [optional] 
**BCC** | **List&lt;string&gt;** | Addresses copied in without the other recipients seeing them. | [optional] 

[[Back to Model list]](../README.md#documentation-for-models) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to README]](../README.md)

