using System.ComponentModel.DataAnnotations.Schema;

namespace DataLayer.Entities.Configs
{
	[Table("Configs", Schema = "Configs")]
	public class Config : Entity
	{
        #region ( ContactUs Page )
        public string? ContactUsPageFormTitle { get; set; }
        public string? ContactUsPageFormSubTitle { get; set; }

        public string? ContactUsMetaTitle { get; set; }
        public string? ContactUsMetaDescription { get; set; }
        public bool? ContactUsIndexPage { get; set; }
        public bool? ContactUsFollow { get; set; }
        #endregion

        #region ( Shared Cofig )
        public string? Address { get; set; }
        public string? TellPhone { get; set; }
        public string? PhoneNumber { get; set; }
        public string? WorkDateTime { get; set; }
        public string? MapLocation { get; set; }
		#endregion
	}
}
