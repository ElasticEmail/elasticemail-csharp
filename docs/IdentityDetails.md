# ElasticEmail.Model.IdentityDetails
Public identity and lifecycle state of the account.

## Properties

Name | Type | Description | Notes
------------ | ------------- | ------------- | -------------
**PublicAccountID** | **string** | Public key for limited access to your Account such as contact/add so you can use it safely on public websites. | [optional] 
**IsSub** | **bool** | True, if Account is a Sub-Account. Otherwise, false | [optional] 
**IsUser** | **bool** |  | [optional] 
**SubAccountsCount** | **long?** | The number of Sub-Accounts this Account has. | [optional] 
**StatusNumber** | **int** | Number of status: 1 - Active | [optional] 
**StatusFormatted** | **string** | Account status: Active | [optional] 
**DateCreated** | **DateTime** | Creation date. | [optional] 

[[Back to Model list]](../README.md#documentation-for-models) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to README]](../README.md)

