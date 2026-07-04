
namespace MyERP.BuildingBlocks.Application.Abstractions.Notifications
{

    /// <summary>
    /// اینترفیس سرویس ارسال پیامک.
    /// پیاده‌سازی‌های مختلف (Kavenegar, Melipayamak, Farazsms) در Infrastructure قرار می‌گیرند.
    /// </summary>
    public interface ISmsService
    {
        /// <summary>
        /// ارسال پیامک ساده.
        /// </summary>
        Task SendAsync(string phoneNumber, string message, CancellationToken cancellationToken = default);
        
        /// <summary>
        /// ارسال پیامک OTP (کد تأیید).
        /// </summary>
        Task SendOtpAsync(string phoneNumber, string otp, CancellationToken cancellationToken = default);

        //Task<SmsResult> SendOtpAsync(string to, string token, string? template = null, CancellationToken cancellationToken = default);
        //Task<IEnumerable<SmsResult>> SendBulkAsync(IEnumerable<(string To, string Message)> messages, CancellationToken cancellationToken = default);
    }

    //public sealed record SmsResult(bool IsSuccess, string? MessageId = null, string? Error = null);



}
