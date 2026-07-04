namespace MyERP.Infrastructure.Shared.Notifications.Email.Providers
{

    public sealed class SmtpEmailProvider : IEmailProvider
    {
        //private readonly IFluentEmailFactory _fluentEmailFactory;
        //private readonly ILogger<SmtpEmailProvider> _logger;

        //public string ProviderName => "Smtp";

        //public SmtpEmailProvider(IFluentEmailFactory fluentEmailFactory, ILogger<SmtpEmailProvider> logger)
        //{
        //    _fluentEmailFactory = fluentEmailFactory;
        //    _logger = logger;
        //}

        //public async Task<EmailSendResult> SendAsync(EmailMessage message, CancellationToken cancellationToken = default)
        //{
        //    try
        //    {
        //        var email = _fluentEmailFactory.Create()
        //            .To(message.To)
        //            .Subject(message.Subject);

        //        if (message.IsHtml)
        //            email.Body(message.Body, isHtml: true);
        //        else
        //            email.PlaintextAlternativeBody(message.Body);

        //        if (!string.IsNullOrWhiteSpace(message.Cc))
        //            email.CC(message.Cc);

        //        if (!string.IsNullOrWhiteSpace(message.Bcc))
        //            email.BCC(message.Bcc);

        //        if (message.Attachments is not null)
        //            foreach (var attachment in message.Attachments)
        //                email.Attach(new FluentEmail.Core.Models.Attachment
        //                {
        //                    Filename = attachment.FileName,
        //                    Data = attachment.Content,
        //                    ContentType = attachment.ContentType
        //                });

        //        var result = await email.SendAsync(cancellationToken);

        //        return result.Successful
        //            ? new EmailSendResult(true)
        //            : new EmailSendResult(false, Error: string.Join(", ", result.ErrorMessages));
        //    }
        //    catch (Exception ex)
        //    {
        //        _logger.LogError(ex, "SMTP send failed to {To}", message.To);
        //        return new EmailSendResult(false, Error: ex.Message);
        //    }
        //}
        public string ProviderName => throw new NotImplementedException();

        public Task<EmailSendResult> SendAsync(EmailMessage message, CancellationToken cancellationToken = default)
        {
            throw new NotImplementedException();
        }
    }

}
