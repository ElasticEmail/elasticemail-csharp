# ElasticEmail.Model.ContactToAdd
A contact to add, or to update when the account already has a contact with this address.

## Properties

Name | Type | Description | Notes
------------ | ------------- | ------------- | -------------
**Email** | **string** | The contact&#39;s email address. | 
**Status** | **ContactStatus** |  | [optional] 
**FirstName** | **string** | The contact&#39;s first name. | [optional] 
**LastName** | **string** | The contact&#39;s last name. | [optional] 
**CustomFields** | [**List&lt;ContactCustomField&gt;**](ContactCustomField.md) | Values for the account&#39;s custom contact fields. Fields the account does not have are ignored. | [optional] 
**Consent** | [**ContactConsent**](ContactConsent.md) |  | [optional] 

[[Back to Model list]](../README.md#documentation-for-models) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to README]](../README.md)

