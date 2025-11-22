using System.ComponentModel.DataAnnotations;

namespace DataLayer.Entities.LeadBox;

public class LeadBoxRequest
{
    [Key]
    public int Id { get; set; }

    public string? FullName { get; set; } 
    public string? PhoneNumber { get; set; }

    public string? PageUrl { get; set; }

    public string? Description { get; set; }
    public string? AdditionalProp1 { get; set; }
    public string? AdditionalProp2 { get; set; }

    public LeadBoxStatusType LeadBoxStatusType { get; set; } = LeadBoxStatusType.UnRead;

    public DateTime CreateDate { get; set; } = DateTime.Now;
}

public enum LeadBoxStatusType
{
	[Display(Name = "خوانده نشده")]
	UnRead,
	[Display(Name = "درحال بررسی")]
	IsWorking,
	[Display(Name = "بررسی شده")]
	Done,
}

public enum LeadBoxType
{
	[Display(Name = "تماس با ما")]
	ConatctUs,
}