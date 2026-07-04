using System;
using System.Collections.Generic;
using System.Text;

namespace MyERP.Infrastructure.Shared.Notifications.Sms
{

    public sealed class SmsSettings
    {
        public const string SectionName = "Sms";

        public string Provider { get; init; } = "Kavenegar"; // Kavenegar | Melipayamak | FarazSms
        public string ApiKey { get; init; } = string.Empty;
        public string Sender { get; init; } = string.Empty;
        public string OtpTemplate { get; init; } = "verify";
    }

}
