using System;
using System.Collections.Generic;
using System.Text;

namespace MyERP.Infrastructure.Shared.Notifications.Email
{

    public sealed class EmailOptions
    {
        public const string SectionName = "Email";

        public string Provider { get; init; } = "Smtp"; // Smtp | SendGrid | Mailgun
        public string From { get; init; } = string.Empty;
        public string FromName { get; init; } = string.Empty;

        public SmtpOptions Smtp { get; init; } = new();
        public SendGridOptions SendGrid { get; init; } = new();
        public MailgunOptions Mailgun { get; init; } = new();
    }

    public sealed class SmtpOptions
    {
        public string Host { get; init; } = string.Empty;
        public int Port { get; init; } = 587;
        public string Username { get; init; } = string.Empty;
        public string Password { get; init; } = string.Empty;
        public bool EnableSsl { get; init; } = true;
    }

    public sealed class SendGridOptions
    {
        public string ApiKey { get; init; } = string.Empty;
        public string FromEmail { get; init; } = string.Empty;
        public string FromName { get; init; } = string.Empty;
    }

    public sealed class MailgunOptions
    {
        public string ApiKey { get; init; } = string.Empty;
        public string Domain { get; init; } = string.Empty;
        public string FromEmail { get; init; } = string.Empty;
        public string FromName { get; init; } = string.Empty;
    }

    // Options/SmsOptions.cs
    public sealed class SmsOptions
    {
        public const string SectionName = "Sms";

        public string Provider { get; init; } = "Kavenegar"; // Kavenegar | MeliPayamak | FarazSms
        public string ApiKey { get; init; } = string.Empty;
        public string Sender { get; init; } = string.Empty;
        public string OtpTemplate { get; init; } = "verify";
        public string Username { get; init; } = string.Empty;
        public string Password { get; init; } = string.Empty;
    }

}
