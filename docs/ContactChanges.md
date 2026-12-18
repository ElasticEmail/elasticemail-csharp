# ElasticEmail.Model.ContactChanges
Changes to a contact. Only the fields given change.

## Properties

Name | Type | Description | Notes
------------ | ------------- | ------------- | -------------
**FirstName** | **string** | The contact&#39;s new first name; an empty value clears it. Leave out to keep it. | [optional] 
**LastName** | **string** | The contact&#39;s new last name; an empty value clears it. Leave out to keep it. | [optional] 
**CustomFields** | [**List&lt;ContactCustomField&gt;**](ContactCustomField.md) | New values for some of the account&#39;s custom contact fields; an empty value clears one. Fields left out keep their values, and fields the account does not have are ignored. | [optional] 

[[Back to Model list]](../README.md#documentation-for-models) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to README]](../README.md)

