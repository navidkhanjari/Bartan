using System;
using System.Globalization;

namespace CoreLayer.Utilities
{
	public static class DateConvertor
	{
		public static string ToShamsi(this DateTime value)
		{
			PersianCalendar PersianCalendar = new PersianCalendar();

			return PersianCalendar.GetYear(value) + "/" + PersianCalendar.GetMonth(value).ToString("00") + "/" + PersianCalendar.GetDayOfMonth(value).ToString("00");
		}

		public static string ToShamsi(this DateTime? value)
		{
			PersianCalendar PersianCalendar = new PersianCalendar();

			return PersianCalendar.GetYear((DateTime)value) + "/" + PersianCalendar.GetMonth((DateTime)value).ToString("00") + "/" + PersianCalendar.GetDayOfMonth((DateTime)value).ToString("00");
		}

		public static DateTime? ToDateTime(this string value)
		{
			if (value == null)
			{
				return null;
			}

			try
			{
				PersianCalendar PersianCalendar = new PersianCalendar();

				string[] Date = value.Split('/');

				int Year = Convert.ToInt32(Date[0]);
				int Month = Convert.ToInt32(Date[1]);
				int Day = Convert.ToInt32(Date[2]);

				DateTime DateTime = new DateTime(Year, Month, Day, PersianCalendar);

				return DateTime;
			}
			catch
			{
				return null;
			}
		}
	}
}
