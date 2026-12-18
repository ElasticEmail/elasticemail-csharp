#:package ElasticEmail@5.0.0

// Creates the list "Best contacts" with one existing contact in it.
// Required API key access level: ModifyContacts
// Run: dotnet run addList.cs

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

var lists = new ListsApi(config);

var listPayload = new ListToAdd(
    name: "Best contacts",
    allowUnsubscribe: true,
    emails: new List<string> { "johnsmith@domain.com" }
);

try
{
    ListContactChangesApi5Envelope result = await lists.ListsPostAsync(listPayload);
    Console.WriteLine(result.Data.ToJson());
    return 0;
}
catch (ApiException e)
{
    Console.Error.WriteLine($"Elastic Email API error {e.ErrorCode}: {e.Message}");
    return 1;
}
