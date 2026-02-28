namespace HMS.Data.Dto;

public class InsertBillDto
{
    public int PatientId { get; set; }
    public DateTime BillDate { get; set; }
    public decimal Amount { get; set; }
    public required string Status { get; set; } 
}