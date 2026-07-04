using MyERP.BuildingBlocks.Domain.Primitives;
using System.Globalization;

namespace MyERP.Infrastructure.Shared.Calendar
{
    public class BusinessDate : ValueObject
    {
        public PersianDate Date { get; }
        public bool IsHoliday { get; }
        public string? HolidayDescription { get; }

        public BusinessDate(PersianDate date, bool isHoliday = false, string? holidayDescription = null)
        {
            Date = date ?? throw new ArgumentNullException(nameof(date));
            IsHoliday = isHoliday;
            HolidayDescription = holidayDescription;
        }

        public bool IsWorkingDay => !IsHoliday && (int)Date.ToDateTime().DayOfWeek switch
        {
            5 => false, // جمعه
            6 => false, // شنبه
            _ => true
        };

        public override string ToString()
        {
            var dayName = Date.ToDateTime().ToString("dddd", new CultureInfo("fa-IR"));
            return $"{Date} ({dayName}) {(IsHoliday ? "(تعطیل)" : "")}";
        }

        protected override IEnumerable<object> GetEqualityComponents()
        {
            yield return Date;
            yield return IsHoliday;
            yield return HolidayDescription ?? string.Empty;
        }
    }

}
