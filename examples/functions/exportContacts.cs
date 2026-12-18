#:package ElasticEmail@5.0.0

// Exports all contacts to a CSV file and prints the download link.
// Required API key access level: Export
// Run: dotnet run exportContacts.cs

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

var contacts = new ContactsApi(config);

try
{
    ContactExportApi5Envelope result = await contacts.ContactsExportAllPostAsync(
        fileFormat: ContactExportFileFormat.Csv,
        compressionFormat: ContactExportCompressionFormat.None,
        fileName: "exported.csv"
    );
    Console.WriteLine($"Export ID: {result.Data.Id}");
    Console.WriteLine($"Download link: {result.Data.DownloadUrl}");
    return 0;
}
catch (ApiException e)
{
    Console.Error.WriteLine($"Elastic Email API error {e.ErrorCode}: {e.Message}");
    return 1;
}
