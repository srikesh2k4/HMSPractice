using HMS.Data.Dto;

namespace HMS.Data.Interfaces;

public interface IBillRepository
{
    public Task<int> Insert_Bill(InsertBillDto insertBillDto);
    public Task<List<BillDisplayDto>> Display_All_Bills(int patientId);
    public Task<List<BillDisplayDto>> Display_Bill_By_BillId(int patientId, int billId);
    public Task<bool> Update_Bill(int patientId, int billId, UpdateBillDto updateBillDto);
    public Task<bool> Delete_Bill(int patientId, int billId);
}