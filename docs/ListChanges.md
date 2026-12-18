# ElasticEmail.Model.ListChanges
Changes to a list. A field left out, or sent as null, keeps its current value.

## Properties

Name | Type | Description | Notes
------------ | ------------- | ------------- | -------------
**Name** | **string** | New name, as for a new list. Left out or null keeps the current one; a blank name is refused. A list cannot be renamed while a segment&#39;s rule names it, nor to a name that differs from its own only in letter case. | [optional] 
**AllowUnsubscribe** | **bool?** | Whether the unsubscribe page lets a recipient leave only this list. Left out or null keeps the current value. | [optional] 

[[Back to Model list]](../README.md#documentation-for-models) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to README]](../README.md)

