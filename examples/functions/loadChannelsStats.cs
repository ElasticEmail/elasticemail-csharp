#:package ElasticEmail@5.0.0

// Loads delivery statistics for each channel, up to 100 at a time.
// Required API key access level: ViewChannels
// Run: dotnet run loadChannelsStats.cs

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

var statistics = new StatisticsApi(config);

try
{
    ChannelStatisticsSummaryListApi5Envelope result = await statistics.StatisticsChannelsGetAsync(limit: 100, offset: 0);
    foreach (var channel in result.Data)
    {
        Console.WriteLine($"{channel.ChannelName}: {channel.Recipients} recipients, {channel.Delivered} delivered, {channel.Opened} opened, {channel.Clicked} clicked");
    }
    return 0;
}
catch (ApiException e)
{
    Console.Error.WriteLine($"Elastic Email API error {e.ErrorCode}: {e.Message}");
    return 1;
}
