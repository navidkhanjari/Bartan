using System;
using System.Security.Cryptography;
using System.Text;

namespace CoreLayer.Utilities.Security
{
	public class Hash
	{
		#region (Encode To Md5)
		public static string EncodeToMd5(string Password)
		{
			byte[] OriginalBytes;
			byte[] EncodedBytes;

			MD5 md5;
			md5 = new MD5CryptoServiceProvider();

			OriginalBytes = Encoding.Default.GetBytes(Password);
			EncodedBytes = md5.ComputeHash(OriginalBytes);

			return BitConverter.ToString(EncodedBytes);
		}
		#endregion

		public static string DecodeFromMd5(string Password)
		{
			var data = Convert.FromBase64String(Password);
			using (var md5 = new MD5CryptoServiceProvider())
			{
				var keys = md5.ComputeHash(Encoding.UTF8.GetBytes(Password));

				using (var tripDes = new TripleDESCryptoServiceProvider()
				{
					Key = keys,
					Mode = CipherMode.ECB,
					Padding = PaddingMode.PKCS7
				})
				{
					var transform = tripDes.CreateDecryptor();
					var results = transform.TransformFinalBlock(data, 0, data.Length);
					return Encoding.UTF8.GetString(results);
				}
			}
		}

	}
}
