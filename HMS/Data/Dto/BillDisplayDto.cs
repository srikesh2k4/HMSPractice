namespace HMS.Data.Dto;

public class BillDisplayDto
{
    public int PatientID { get; set; }
    public required string PatientName {get; set; }
    public int Age {get; set; }
    public DateTime BillDate { get; set; }    
    public string Email { get; set; } = string.Empty;
    public decimal Amount { get; set; }
    public required string Status { get; set; }
    public int BillID { get; set; }
}