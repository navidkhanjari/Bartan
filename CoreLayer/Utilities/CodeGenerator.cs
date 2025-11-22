using System;

namespace CoreLayer.Utilities
{
	public class CodeGenerator
	{
		public static string GenerateUniqueCode()
		{
			return Guid.NewGuid().ToString().Replace("-", "");
		}

		public static string GenerateRandomFourDigitCode()
		{
			var random = new Random();
			return random.Next(1000, 10000).ToString(); // شامل عدد 1000 تا 9999
		}
	}

}


