# ElasticEmail.Model.EmailSendResult
A send that was accepted. Whether it reached its recipients is known later: follow the status operation.

## Properties

Name | Type | Description | Notes
------------ | ------------- | ------------- | -------------
**TransactionId** | **string** | Identifies the send; read what happened to it with the status operation. | 
**MessageId** | **string** | Identifies the email itself, when the send has exactly one recipient; absent otherwise. | [optional] 

[[Back to Model list]](../README.md#documentation-for-models) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to README]](../README.md)

