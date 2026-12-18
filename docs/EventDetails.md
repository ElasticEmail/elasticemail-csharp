# ElasticEmail.Model.EventDetails
One delivery or engagement event recorded for a recipient.

## Properties

Name | Type | Description | Notes
------------ | ------------- | ------------- | -------------
**TransactionId** | **string** | Transaction identifier of the send that produced this event. | 
**MessageId** | **string** | Message identifier for the recipient that produced this event. | 
**From** | **string** | Sender email address, when retained in the delivery log. | 
**To** | **string** | Recipient email address, when retained in the delivery log. | 
**Subject** | **string** | Email subject, when retained in the delivery log. | 
**Type** | **EventType** |  | 
**Date** | **DateTime** | UTC timestamp at which the event was recorded. | 
**ChannelName** | **string** | Name of the channel that sent the message, when one was recorded. | 
**MessageCategory** | **EventMessageCategory** |  | [optional] 
**NextTryOn** | **DateTime?** | UTC timestamp at which a temporarily failed delivery will be retried. | [optional] 
**Message** | **string** | Error or bounce detail, when the event includes one. | 
**IpAddress** | **string** | Sending IP address, when the event records one. | 
**PoolName** | **string** | Name of the sending IP pool, when the event records one. | 

[[Back to Model list]](../README.md#documentation-for-models) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to README]](../README.md)

