# ElasticEmail.Model.MessageEvent
One recorded delivery or engagement event.

## Properties

Name | Type | Description | Notes
------------ | ------------- | ------------- | -------------
**Type** | **EventType** |  | 
**Date** | **DateTime** | UTC time at which the event was recorded. | 
**NextTryOn** | **DateTime?** | UTC time at which a temporarily failed delivery will be retried. | [optional] 
**Message** | **string** | Error or bounce detail when the event includes one. | [optional] 
**To** | **string** | Recipient address associated with the event. | [optional] 
**MessageCategory** | **EventMessageCategory** |  | [optional] 
**IpAddress** | **string** | Sending IP address, when the event records one. | [optional] 
**PoolName** | **string** | Name of the sending pool, when the event records one. | [optional] 

[[Back to Model list]](../README.md#documentation-for-models) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to README]](../README.md)

