# ElasticEmail.Model.VerificationFile
A verification file and its current state.

## Properties

Name | Type | Description | Notes
------------ | ------------- | ------------- | -------------
**Id** | **Guid** | Identifier used by the file operations. | 
**FileName** | **string** | Original file name. | 
**Source** | **string** | Extension of the uploaded file, without the dot. | 
**State** | **VerificationFileState** |  | 
**Upload** | [**VerificationFileUpload**](VerificationFileUpload.md) |  | [optional] 
**DateAdded** | **DateTime** | UTC time at which the file was uploaded. | 

[[Back to Model list]](../README.md#documentation-for-models) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to README]](../README.md)

