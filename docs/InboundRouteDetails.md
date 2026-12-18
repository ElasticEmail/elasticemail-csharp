# ElasticEmail.Model.InboundRouteDetails
An inbound route: which mail it matches, and what is done with it.

## Properties

Name | Type | Description | Notes
------------ | ------------- | ------------- | -------------
**Id** | **string** | Identifier of the route, a UUID, used in its path. | 
**Name** | **string** | Name the route is listed under, unique on the account. | 
**FilterType** | **InboundFilterType** |  | 
**Filter** | **string** | Pattern the recipient address or subject is matched against, ignoring case. See FilterType for the patterns. | 
**Action** | **InboundAction** |  | 
**Destination** | **string** | Email address mail is forwarded to (ForwardToEmail) or URL it is posted to (NotifyViaHttp, NotifyViaHttpRaw). Absent for Stop. | [optional] 
**Position** | **int** | Where the route runs among the account&#39;s routes, 1 being first. Every route whose filter matches runs, in this order, until a matching Stop route ends the run. | 

[[Back to Model list]](../README.md#documentation-for-models) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to README]](../README.md)

