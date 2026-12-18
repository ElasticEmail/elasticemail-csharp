#:package ElasticEmail@5.0.0

// Sends a transactional email with invoice.pdf (from the current folder) attached.
// Passes an Idempotency-Key so a retry can't send the email twice.
// Required API key access level: SendHttp
// Run: dotnet run sendTransactionalEmailsWithAttachment.cs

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

var emails = new EmailsApi(config);

var attachmentPath = "invoice.pdf";
if (!File.Exists(attachmentPath))
{
    Console.Error.WriteLine($"Attachment not found: {Path.GetFullPath(attachmentPath)}");
    return 1;
}
await using var attachment = File.OpenRead(attachmentPath);

var message = new TransactionalEmail(
    recipients: new TransactionalEmailRecipients(to: new List<string> { "johnsmith@domain.com" }),
    content: new EmailContent(
        from: "myemail@domain.com",
        replyTo: "myemail@domain.com",
        subject: "Example transactional email with attachment",
        body: new List<EmailBodyPart>
        {
            new EmailBodyPart(EmailBodyType.Html, "<strong>Your invoice is attached.</strong>", "utf-8"),
            new EmailBodyPart(EmailBodyType.PlainText, "Your invoice is attached.", "utf-8")
        }
    )
);

var idempotencyKey = Guid.NewGuid().ToString();

try
{
    EmailSendResult result = (await emails.EmailsTransactionalWithAttachmentsPostAsync(
        message, new List<Stream> { attachment }, idempotencyKey)).Data;
    Console.WriteLine($"Sent. TransactionID: {result.TransactionId}, MessageID: {result.MessageId}, Idempotency-Key: {idempotencyKey}");
    return 0;
}
catch (ApiException e)
{
    Console.Error.WriteLine($"Elastic Email API error {e.ErrorCode}: {e.Message}");
    return 1;
}
