#:package ElasticEmail@5.0.0

// Loads the details of the campaign "hello campaign".
// Required API key access level: ViewCampaigns
// Run: dotnet run loadCampaign.cs

using ElasticEmail.Api;
using ElasticEmail.Client;
using ElasticEmail.Model;

var apiKey = Environment.GetEnvironmentVariable("ELASTICEMAIL_API_KEY");
if (string.IsNullOrEmpty(apiKey))
{
    Console.Error.WriteLine("Set the ELASTICEMAIL_API_KEY environment variable to your Elastic Email API key.");
    return 1;
}

var config = new Configuration();
config.BasePath = "https://api.elasticemail.com/v5";
config.ApiKey.Add("X-Auth-Token", apiKey);

var campaigns = new CampaignsApi(config);

var name = "hello campaign";

try
{
    CampaignDetailsApi5Envelope result = await campaigns.CampaignsByCampaignnameGetAsync(name);
    Console.WriteLine(result.Data.ToJson());
    return 0;
}
catch (ApiException e)
{
    Console.Error.WriteLine($"Elastic Email API error {e.ErrorCode}: {e.Message}");
    return 1;
}
