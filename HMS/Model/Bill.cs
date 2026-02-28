namespace HMS.Model;

public class Bill
{
    public int BillId { get; set; }
    public int PatientId { get; set; }
    public DateTime BillDate { get; set; }
    public decimal Amount { get; set; }
    public required string Status { get; set; }
}