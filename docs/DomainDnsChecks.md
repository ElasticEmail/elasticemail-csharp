# ElasticEmail.Model.DomainDnsChecks
Result of the latest DNS record checks.

## Properties

Name | Type | Description | Notes
------------ | ------------- | ------------- | -------------
**Spf** | **bool** | Whether a valid SPF record including Elastic Email was found. | 
**Dkim** | **bool** | Whether a valid DKIM record was found. | 
**Mx** | **bool** | Whether the domain has a valid MX record. | 
**Dmarc** | **bool** | Whether a valid DMARC record was found. | 

[[Back to Model list]](../README.md#documentation-for-models) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to README]](../README.md)

