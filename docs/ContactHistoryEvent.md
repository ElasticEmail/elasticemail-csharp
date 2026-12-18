# ElasticEmail.Model.ContactHistoryEvent
One event of a contact's history.

## Properties

Name | Type | Description | Notes
------------ | ------------- | ------------- | -------------
**EventType** | **ContactHistoryEventType** |  | 
**EventDate** | **DateTime** | When it happened. | 
**ChannelName** | **string** | The name of the channel or campaign of the email the event concerns, when there is one. | [optional] 
**TemplateName** | **string** | The name of the template of the email the event concerns, when it is known. | [optional] 
**IPAddress** | **string** | The IP address the event came from, when recorded. | [optional] 
**Country** | **string** | The country the event came from, when known. | [optional] 
**Data** | **string** | More about the event, when recorded. | [optional] 

[[Back to Model list]](../README.md#documentation-for-models) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to README]](../README.md)

