# ElasticEmail.Model.BillingDetails
Current account balance, pricing, and automatic credit settings.

## Properties

Name | Type | Description | Notes
------------ | ------------- | ------------- | -------------
**Credit** | **decimal** | Current credit in Account for Pay as you go plans.  | [optional] 
**EmailCredits** | **int** | Amount of email credits | [optional] 
**PricePerEmail** | **decimal** | Amount of emails sent from this Account | [optional] 
**AccountPaymentUrl** | **string** | URL for making payments. | [optional] 
**AutoCreditStatus** | **string** | Status of automatic payments configuration. | [optional] 
**AutoCreditLevel** | **decimal** | When AutoCreditStatus is Enabled, the credit level that triggers the credit to be recharged. | [optional] 
**AutoCreditAmount** | **decimal** | When AutoCreditStatus is Enabled, the amount of credit to be recharged. | [optional] 

[[Back to Model list]](../README.md#documentation-for-models) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to README]](../README.md)

