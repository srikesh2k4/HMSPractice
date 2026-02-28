namespace HMS.Data.Dto;

public class UpdateBillDto
{
    public DateTime BillDate { get; set; }
    public decimal Amount { get; set; }
    public required string Status { get; set; }
}