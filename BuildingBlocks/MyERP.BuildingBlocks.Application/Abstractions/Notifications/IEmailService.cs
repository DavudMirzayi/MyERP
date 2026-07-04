namespace MyERP.BuildingBlocks.Application.Abstractions.Notifications
{

    /// <summary>
    /// اینترفیس سرویس ارسال ایمیل.
    /// پیاده‌سازی‌های مختلف (SendGrid, SMTP, Mailgun) در Infrastructure قرار می‌گیرند.
    /// </summary>
    public interface IEmailService
    {
        /// <summary>
        /// ارسال ایمیل ساده با متن Plain Text یا HTML.
        /// </summary>
        Task SendAsync(string to, string subject, string body, bool isHtml = false, CancellationToken cancellationToken = default);

        /// <summary>
        /// ارسال ایمیل بر اساس Template از پیش تعریف‌شده.
        /// </summary>
        Task SendTemplatedAsync(string to, string templateId, object templateData, CancellationToken cancellationToken = default);
    }

    //public sealed record EmailMessage(string To, string Subject, string Body, bool IsHtml = true, IEnumerable<string>? Cc = null, IEnumerable<EmailAttachment>? Attachments = null);

    //public sealed record EmailAttachment(string FileName, byte[] Content, string ContentType );
}
