# ElasticEmail.Model.MessageEventHistory
All events recorded for one message, together with whether the account's retained log partition contains its complete history.

## Properties

Name | Type | Description | Notes
------------ | ------------- | ------------- | -------------
**MessageId** | **string** | The message identifier that was read. | 
**TransactionId** | **string** | The transaction that sent this message, when retained event records identify it. | [optional] 
**Events** | [**List&lt;MessageEvent&gt;**](MessageEvent.md) | Every retained public event for this recipient, in chronological order. | 
**EventHorizon** | [**EventHorizon**](EventHorizon.md) |  | 

[[Back to Model list]](../README.md#documentation-for-models) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to README]](../README.md)

