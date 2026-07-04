namespace MyERP.Infrastructure.Shared.Notifications.Email.Providers
{
    public interface IEmailProvider
    {
        string ProviderName { get; }
        Task<EmailSendResult> SendAsync(EmailMessage message, CancellationToken cancellationToken = default);
    }

    public record EmailMessage(
        string To,
        string Subject,
        string Body,
        bool IsHtml = true,
        string? Cc = null,
        string? Bcc = null,
        IReadOnlyList<EmailAttachment>? Attachments = null
    );

    public record EmailAttachment(
        string FileName,
        Stream Content,
        string ContentType
    );

    public record EmailSendResult(
        bool IsSuccess,
        string? MessageId = null,
        string? Error = null
    );


}
