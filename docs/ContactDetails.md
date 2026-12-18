# ElasticEmail.Model.ContactDetails
A contact.

## Properties

Name | Type | Description | Notes
------------ | ------------- | ------------- | -------------
**Email** | **string** | The contact&#39;s email address. | 
**Status** | **ContactStatus** |  | 
**MarketingBlockedReason** | **string** | Why the contact&#39;s status stops marketing email, such as campaigns and automations; null when it does not. Only the status is considered here. When an email is sent, it can also be stopped by the account&#39;s block list, its plan, a remediation or the contact&#39;s score. | [optional] 
**TransactionalBlockedReason** | **string** | Why the contact&#39;s status stops transactional email; null when it does not. Only the status is considered here, as for marketing email. | [optional] 
**FirstName** | **string** | The contact&#39;s first name. | [optional] 
**LastName** | **string** | The contact&#39;s last name. | [optional] 
**CustomFields** | [**List&lt;ContactCustomField&gt;**](ContactCustomField.md) | The contact&#39;s values for the account&#39;s custom contact fields. | [optional] 
**Consent** | [**ContactConsent**](ContactConsent.md) |  | [optional] 
**Source** | **ContactSource** |  | 
**SourceInfo** | **string** | More about where the contact was added from, when recorded. | [optional] 
**DateAdded** | **DateTime?** | When the contact was added. | [optional] 
**DateUpdated** | **DateTime?** | When the contact was last changed. | [optional] 
**StatusChangeDate** | **DateTime?** | When the contact&#39;s status last changed. | [optional] 
**Activity** | [**ContactActivity**](ContactActivity.md) |  | [optional] 

[[Back to Model list]](../README.md#documentation-for-models) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to README]](../README.md)

