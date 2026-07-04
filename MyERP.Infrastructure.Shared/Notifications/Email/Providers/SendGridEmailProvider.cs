using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using MyERP.Infrastructure.Shared.Notifications.Email;

namespace MyERP.Infrastructure.Shared.Notifications.Email.Providers
{

    public sealed class SendGridEmailProvider : IEmailProvider
    {
     //   private readonly SendGridClient _client;
        private readonly SendGridOptions _options;
        private readonly ILogger<SendGridEmailProvider> _logger;

        public string ProviderName => "SendGrid";

        public SendGridEmailProvider(IOptions<SendGridOptions> options, ILogger<SendGridEmailProvider> logger)
        {
            _options = options.Value;
          //  _client = new SendGridClient(_options.ApiKey);
            _logger = logger;
        }

        public Task<EmailSendResult> SendAsync(EmailMessage message, CancellationToken cancellationToken = default)
        {
            throw new NotImplementedException();
        }

        //public async Task<EmailSendResult> SendAsync(EmailMessage message, CancellationToken cancellationToken = default)
        //{
        //    try
        //    {
        //        var msg = new SendGridMessage
        //        {
        //            From = new EmailAddress(_options.FromEmail, _options.FromName),
        //            Subject = message.Subject,
        //            HtmlContent = message.IsHtml ? message.Body : null,
        //            PlainTextContent = !message.IsHtml ? message.Body : null
        //        };

        //        msg.AddTo(new EmailAddress(message.To));

        //        if (!string.IsNullOrWhiteSpace(message.Cc))
        //            msg.AddCc(new EmailAddress(message.Cc));

        //        if (message.Attachments is not null)
        //            foreach (var attachment in message.Attachments)
        //            {
        //                using var ms = new MemoryStream();
        //                await attachment.Content.CopyToAsync(ms, cancellationToken);
        //                msg.AddAttachment(attachment.FileName, Convert.ToBase64String(ms.ToArray()), attachment.ContentType);
        //            }

        //        var response = await _client.SendEmailAsync(msg, cancellationToken);

        //        return response.IsSuccessStatusCode
        //            ? new EmailSendResult(true, response.Headers.GetValues("X-Message-Id").FirstOrDefault())
        //            : new EmailSendResult(false, Error: $"StatusCode: {response.StatusCode}");
        //    }
        //    catch (Exception ex)
        //    {
        //        _logger.LogError(ex, "SendGrid send failed to {To}", message.To);
        //        return new EmailSendResult(false, Error: ex.Message);
        //    }
        //}
    }


}
