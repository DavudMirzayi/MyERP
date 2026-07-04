namespace MyERP.Infrastructure.Shared.Calendar
{
	public interface IPersianCalendarService
	{
		PersianDate GetToday();
		PersianDate ConvertToPersian(DateTime gregorianDate);
		DateTime ConvertToGregorian(PersianDate persianDate);
		DateTime ConvertToGregorian(int year, int month, int day);
	//	(int year, int month, int day) ConvertToPersian(DateTime date);
		bool IsPersianLeapYear(int year);
		int GetDaysInPersianMonth(int year, int month);
		string GetPersianMonthName(int month);
		string GetPersianDayOfWeekName(DayOfWeek dayOfWeek);
	}
}
