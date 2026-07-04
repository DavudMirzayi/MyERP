using MyERP.BuildingBlocks.Domain.Primitives;
using System.Globalization;

namespace MyERP.Infrastructure.Shared.Calendar
{
	public class PersianDate : ValueObject
	{
		public int Year { get; }
		public int Month { get; }
		public int Day { get; }

		public PersianDate(int year, int month, int day)
		{
			if (!IsValid(year, month, day))
				throw new ArgumentException("Invalid Persian date");

			Year = year;
			Month = month;
			Day = day;
		}

		public static PersianDate Today
		{
			get
			{
				var pc = new PersianCalendar();
				var today = DateTime.Today;
				return new PersianDate(
					pc.GetYear(today),
					pc.GetMonth(today),
					pc.GetDayOfMonth(today)
				);
			}
		}

		public static PersianDate FromDateTime(DateTime dateTime)
		{
			var pc = new PersianCalendar();
			return new PersianDate(
				pc.GetYear(dateTime),
				pc.GetMonth(dateTime),
				pc.GetDayOfMonth(dateTime)
			);
		}

		public DateTime ToDateTime()
		{
			var pc = new PersianCalendar();
			return pc.ToDateTime(Year, Month, Day, 0, 0, 0, 0);
		}

		public static bool IsValid(int year, int month, int day)
		{
			if (year < 1 || month < 1 || month > 12 || day < 1)
				return false;

			if (month <= 6 && day > 31)
				return false;

			if (month >= 7 && month <= 11 && day > 30)
				return false;

			// ماه اسفند
			if (month == 12)
			{
				var pc = new PersianCalendar();
				var daysInMonth = pc.GetDaysInMonth(year, month);
				return day <= daysInMonth;
			}

			return true;
		}

		public PersianDate AddDays(int days)
		{
			var dateTime = ToDateTime();
			return FromDateTime(dateTime.AddDays(days));
		}

		public PersianDate AddMonths(int months)
		{
			var pc = new PersianCalendar();
			var dateTime = ToDateTime();
			var newDateTime = pc.AddMonths(dateTime, months);
			return FromDateTime(newDateTime);
		}

		public PersianDate AddYears(int years)
		{
			var pc = new PersianCalendar();
			var dateTime = ToDateTime();
			var newDateTime = pc.AddYears(dateTime, years);
			return FromDateTime(newDateTime);
		}

		public override string ToString()
		{
			return $"{Year:0000}/{Month:00}/{Day:00}";
		}

		public string ToString(string format)
		{
			return ToString().Replace("/", format);
		}

		protected override IEnumerable<object> GetEqualityComponents()
		{
			yield return Year;
			yield return Month;
			yield return Day;
		}


	}

}
