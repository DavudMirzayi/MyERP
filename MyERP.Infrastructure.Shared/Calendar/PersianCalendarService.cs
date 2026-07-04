using System.Globalization;

namespace MyERP.Infrastructure.Shared.Calendar
{
        public class PersianCalendarService : IPersianCalendarService
        {
            private static readonly PersianCalendar PersianCalendar = new();

            public PersianDate GetToday() => ConvertToPersian(DateTime.Now);

            public PersianDate ConvertToPersian(DateTime gregorianDate)
            {
                return new PersianDate(
                    PersianCalendar.GetYear(gregorianDate),
                    PersianCalendar.GetMonth(gregorianDate),
                    PersianCalendar.GetDayOfMonth(gregorianDate)
                );
            }

            public DateTime ConvertToGregorian(PersianDate persianDate)
            {
                return PersianCalendar.ToDateTime(
                    persianDate.Year,
                    persianDate.Month,
                    persianDate.Day,
                    0, 0, 0, 0);
            }

            public DateTime ConvertToGregorian(int year, int month, int day)
            {
                return PersianCalendar.ToDateTime(year, month, day, 0, 0, 0, 0);
            }

            public bool IsPersianLeapYear(int year)
            {
                var leapYears = new[] { 1, 5, 9, 13, 17, 22, 26, 30 };
                return leapYears.Contains(year % 33);
            }

            public int GetDaysInPersianMonth(int year, int month)
            {
                if (month < 1 || month > 12)
                    throw new ArgumentOutOfRangeException(nameof(month));

                if (month <= 6) return 31;
                if (month <= 11) return 30;
                return IsPersianLeapYear(year) ? 30 : 29;
            }

            public string GetPersianMonthName(int month)
            {
                return month switch
                {
                    1 => "فروردین",
                    2 => "اردیبهشت",
                    3 => "خرداد",
                    4 => "تیر",
                    5 => "مرداد",
                    6 => "شهریور",
                    7 => "مهر",
                    8 => "آبان",
                    9 => "آذر",
                    10 => "دی",
                    11 => "بهمن",
                    12 => "اسفند",
                    _ => throw new ArgumentOutOfRangeException(nameof(month))
                };
            }

            public string GetPersianDayOfWeekName(DayOfWeek dayOfWeek)
            {
                return dayOfWeek switch
                {
                    DayOfWeek.Saturday => "شنبه",
                    DayOfWeek.Sunday => "یکشنبه",
                    DayOfWeek.Monday => "دوشنبه",
                    DayOfWeek.Tuesday => "سه‌شنبه",
                    DayOfWeek.Wednesday => "چهارشنبه",
                    DayOfWeek.Thursday => "پنجشنبه",
                    DayOfWeek.Friday => "جمعه",
                    _ => throw new ArgumentOutOfRangeException(nameof(dayOfWeek))
                };
            }

            // ─── متدهای کمکی برای ERP ───
            public PersianDate GetStartOfYear(int year) => new(year, 1, 1);
            public PersianDate GetEndOfYear(int year) => new(year, 12, GetDaysInPersianMonth(year, 12));

            public int GetQuarter(int month) => (month - 1) / 3 + 1; // ۱=بهار، ۲=تابستان، ۳=پاییز، ۴=زمستان

            public PersianDate AddDays(PersianDate persianDate, int days)
            {
                var gregorian = ConvertToGregorian(persianDate);
                return ConvertToPersian(gregorian.AddDays(days));
            }

            public PersianDate AddMonths(PersianDate persianDate, int months)
            {
                int newMonth = persianDate.Month + months;
                int newYear = persianDate.Year;
                while (newMonth > 12) { newMonth -= 12; newYear++; }
                while (newMonth < 1) { newMonth += 12; newYear--; }

                int maxDay = GetDaysInPersianMonth(newYear, newMonth);
                int newDay = Math.Min(persianDate.Day, maxDay);
                return new PersianDate(newYear, newMonth, newDay);
            }

  
        }

}
