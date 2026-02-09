namespace CcmApp.Models;

public class PatientCreateVM
{
    public string FirstName { get; set; } = "";
    public string LastName { get; set; } = "";
    public DateTime? Dob { get; set; }

    public string? MedicareId { get; set; }
    public string? Phone { get; set; }
    public string? Address1 { get; set; }
    public string? City { get; set; }
    public string? State { get; set; }
    public string? Zip { get; set; }

    public string Status { get; set; } = "Active";
}
