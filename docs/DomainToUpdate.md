# ElasticEmail.Model.DomainToUpdate
Changes to a domain's bounce handling and tracking certificate.

## Properties

Name | Type | Description | Notes
------------ | ------------- | ------------- | -------------
**UsesVerp** | **bool?** | Whether bounces for this domain are returned to a VERP address rather than the sender. | [optional] 
**CustomBouncesDomain** | **string** | Domain that bounces are addressed to, e.g. bounces.example.com. Null leaves it unset. | [optional] 
**IsCustomBouncesDomainDefault** | **bool?** | Whether the custom bounces domain is used by default. | [optional] 
**CertificateStatus** | **DomainCertificateStatus** |  | [optional] 

[[Back to Model list]](../README.md#documentation-for-models) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to README]](../README.md)

