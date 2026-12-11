#:package ElasticEmail@4.5.1

// Loads delivery statistics for your account for November 2026.
// Required API key access level: ViewReports
// Run: dotnet run loadStatistics.cs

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
config.BasePath = "https://api.elasticemail.com/v4";
config.ApiKey.Add("X-ElasticEmail-ApiKey", apiKey);

var statistics = new StatisticsApi(config);

var from = new DateTime(2026, 11, 1);
var to = new DateTime(2026, 11, 30); // optional, defaults to now

try
{
    LogStatusSummary result = await statistics.StatisticsGetAsync(from, to);
    Console.WriteLine("Statistics from 2026-11-01 to 2026-11-30");
    Console.WriteLine($"Recipients: {result.Recipients}");
    Console.WriteLine($"Delivered: {result.Delivered}");
    Console.WriteLine($"Opened: {result.Opened}");
    Console.WriteLine($"Clicked: {result.Clicked}");
    Console.WriteLine($"Bounced: {result.Bounced}");
    Console.WriteLine($"Unsubscribed: {result.Unsubscribed}");
    return 0;
}
catch (ApiException e)
{
    Console.Error.WriteLine($"Elastic Email API error {e.ErrorCode}: {e.Message}");
    return 1;
}
