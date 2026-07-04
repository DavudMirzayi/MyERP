using System;
using System.Collections.Generic;
using System.Text;

namespace MyERP.Infrastructure.Shared.Notifications.Sms.Providers
{

    public interface ISmsProvider
    {
        string ProviderName { get; }
        Task<SmsResult> SendAsync(string to, string message, CancellationToken cancellationToken = default);
        Task<SmsResult> SendOtpAsync(string to, string token, string? template = null, CancellationToken cancellationToken = default);
        Task<IEnumerable<SmsResult>> SendBulkAsync(IEnumerable<(string To, string Message)> messages, CancellationToken cancellationToken = default);
    }

    public record SmsResult(bool IsSuccess, string? MessageId = null, string? Error = null);

}
