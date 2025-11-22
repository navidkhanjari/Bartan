using CoreLayer.Utilities;
using Microsoft.AspNetCore.Http;
using System;
using System.IO;

namespace CoreLayer.Utilities
{
	public static class UploadImage
	{
		//public static void AddImageToServer(this IFormFile Image, string FileName, string OrginalPath, int? Width, int? Height, string ThumbPath = null, string DeleteFileName = null)
		//{
		//	try
		//	{
		//		if (Image != null && Image.IsImage())
		//		{
		//			if (!Directory.Exists(OrginalPath))
		//				Directory.CreateDirectory(OrginalPath);

		//			if (!string.IsNullOrEmpty(DeleteFileName))
		//			{
		//				if (File.Exists(OrginalPath + DeleteFileName))
		//					File.Delete(OrginalPath + DeleteFileName);

		//				if (!string.IsNullOrEmpty(ThumbPath))
		//				{
		//					if (File.Exists(ThumbPath + DeleteFileName))
		//						File.Delete(ThumbPath + DeleteFileName);
		//				}
		//			}

		//			string OriginPath = OrginalPath + FileName;

		//			using (var stream = new FileStream(OriginPath, FileMode.Create))
		//			{
		//				if (!Directory.Exists(OriginPath)) Image.CopyTo(stream);
		//			}

		//			if (!string.IsNullOrEmpty(ThumbPath))
		//			{
		//				if (!Directory.Exists(ThumbPath))
		//					Directory.CreateDirectory(ThumbPath);
		//			}
		//		}
		//	}
		//	catch (Exception Exception)
		//	{
		//		#region  (Run Time Error)
		//		Software.Log.AddError(Exception.Message);
		//		#endregion
		//	}
		//}

        public static void AddImageToServer(this IFormFile file, string fileName, string originSavePath,  int? resizeWidth = null, int? resizeHeight = null, string? thumbSavePath = null, string? deleteFileName = null)
        {
            try
            {
                        
				#region  ( Create Save Path Directory )
                if (!Directory.Exists(originSavePath)) Directory.CreateDirectory(originSavePath);
				                #endregion

                #region  ( Delete Old File )
                if (!string.IsNullOrEmpty(deleteFileName))
                {
                    var fullPath = originSavePath + deleteFileName;

                     
					if (File.Exists(fullPath)) File.Delete(fullPath);

                    var fullThumbPath = thumbSavePath + deleteFileName;

                         
					if (!string.IsNullOrEmpty(thumbSavePath))
                    {
                        if (File.Exists(fullThumbPath)) File.Delete(fullThumbPath);
                    }
                }
                #endregion

                #region  ( Create Current File )
                var originPath = originSavePath + fileName;

                using (var stream = new FileStream(originPath, FileMode.Create))
                {
                    if (!Directory.Exists(originPath)) file.CopyTo(stream);
                }

               
                #endregion
            }
            catch
            {
                throw new FileLoadException();
            }
        }

        public static string SaveFileAndReturnName(IFormFile File, string SavePath)
		{
			if (File == null)
			{
				Software.Log.AddError("File Is Null");

				throw new Exception("File Is Null");
			}

			var FileName = Guid.NewGuid().ToString("N") + Path.GetExtension(File.FileName);

			File.AddImageToServer(FileName, SavePath, 200, 200);

			return FileName;
		}
	}
}
