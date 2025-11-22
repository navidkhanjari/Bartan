using System;
using CoreLayer.Utilities;

namespace CoreLayer.Software
{
	public abstract class Log
	{
		#region (Methods)
		#region (Add)
		private static bool Add(LogType Type, string Text)
		{
			string Date = DateTime.Now.ToShamsi();

			switch (Type)
			{
				case LogType.Warning:
					Serilog.Log.Warning($"[{Date}] - {Text}");
					break;
				case LogType.Information:
					Serilog.Log.Information($"[{Date}] - {Text}");
					break;
				case LogType.Error:
					Serilog.Log.Error($"[{Date}] - {Text}");
					break;
			}

			return true;
		}
		#endregion

		#region (Add Error)
		public static bool AddError(string Text)
		{
			return Add(LogType.Error, Text);
		}
		#endregion

		#region (Add Information)
		public static bool AddInformation(string Text)
		{
			return Add(LogType.Information, Text);
		}
		#endregion

		#region (Add Warring)
		public static bool AddWarring(string Text)
		{
			return Add(LogType.Warning, Text);
		}
		#endregion
		#endregion
	}
}
