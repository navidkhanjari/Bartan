using System;
using System.Linq;

namespace CoreLayer.Utilities
{
	public static class TextHelper
	{
		public static string SyncProductTypeName(this string value)
		{
			return value
				.Replace("Shoes", "کفش")
				.Replace("Accessories", "اکسسوری")
				.Replace("Dress", "پوشاک");

		}
		public static string SyncShippingTypeName(this string value)
		{
			return value
				.Replace("Tipax", "تیپاکس")
				.Replace("Post", "پست")
				.Replace("Other", "در توضیحات سفارش");

		}
		public static string ToSlug(this string value)
		{
			return value.Trim().ToLower()
				.Replace("~", "")
				.Replace("@", "")
				.Replace("#", "")
				.Replace("$", "")
				.Replace("%", "")
				.Replace("^", "")
				.Replace("&", "")
				.Replace("*", "")
				.Replace("(", "")
				.Replace(")", "")
				.Replace("+", "")
				.Replace(" ", "-")
				.Replace(">", "")
				.Replace("<", "")
				.Replace(@"\", "")
				.Replace("/", "");
		}

		public static string SlugToText(this string value)
		{
			return value.Trim().ToLower()
			   .Replace("-", " ")
			   .Replace("+", " ");
		}


		//This Method For Add Item Conut In OrderDetails
		public static int GetItemCount(this string value)
		{
			string newValue = value.Replace("(", ",").Replace(")", ",");

			string[] values = newValue.Split(',');

			return Convert.ToInt32(values[1]);
		}

		public static string GetItemColorName(this string value)
		{
			string newValue = value.Replace("(", ",").Replace(")", ",");

			string[] values = newValue.Split(',');

			return values[2];
		}

		public static string GetItemSize(this string value)
		{
			string newValue = value.Replace("(", ",").Replace(")", ",");

			string[] values = newValue.Split(',');

			return values[0];
		}

		public static string ReplaceNewItemCount(this string value, int count)
		{
			string replacedValue = value.Replace("(", ",").Replace(")", ",");

			string[] values = replacedValue.Split(',');

			string newValue = $"{values[0]}({count}){values[2]},";

			return newValue;
		}

		public static string RandomString(int Length = 6)
		{
			const string Chars = "0123456789aAbBcCdDeE";

			Random Random = new Random();

			return new string(Enumerable.Repeat(Chars, Length)
			   .Select(s => s[Random.Next(s.Length)]).ToArray());
		}
	}
}
