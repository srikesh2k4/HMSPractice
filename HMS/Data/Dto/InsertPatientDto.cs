using HMS.Model;
namespace HMS.Data.Dto;
public class InsertPatientDto
{
    public required string PatientName {get; set; }
    public int Age {get; set; }
    public required string Gender {get; set; }
    public required string Phone {get; set; }
    public string Email { get; set; } = string.Empty;
    public string Address { get; set; } = string.Empty;
}