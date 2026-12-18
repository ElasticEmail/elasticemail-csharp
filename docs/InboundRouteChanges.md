# ElasticEmail.Model.InboundRouteChanges
Changes to an inbound route. Every field is optional: a field left out, or sent as null, keeps its current value. The route is checked as a whole after the change, as if it were added.

## Properties

Name | Type | Description | Notes
------------ | ------------- | ------------- | -------------
**Name** | **string** | New name, at most 255 characters. Left out or null keeps the current one; a blank name is refused. | [optional] 
**FilterType** | **InboundFilterType** |  | [optional] 
**Filter** | **string** | New pattern, as InboundRouteToAdd describes. Left out or null keeps the current one. | [optional] 
**Action** | **InboundAction** |  | [optional] 
**Destination** | **string** | New destination, as InboundRouteToAdd describes. Left out or null keeps the current one where it suits the action: an email address for ForwardToEmail, a URL for NotifyViaHttp and NotifyViaHttpRaw. | [optional] 

[[Back to Model list]](../README.md#documentation-for-models) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to README]](../README.md)

