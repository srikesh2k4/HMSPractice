using HMS.Data.Dto;
using Microsoft.AspNetCore.Mvc;

namespace HMS.Controller.Interfaces;

public interface IBillController
{
    public Task<IActionResult> Insert_Bill(InsertBillDto insertBillDto);
    public Task<IActionResult> Display_All_Bills(int patientId);
    public Task<IActionResult> Display_Bill_By_BillId(int patientId, int billId);
    public Task<IActionResult> Update_Bill(int patientId, int billId, UpdateBillDto updateBillDto);
    public Task<IActionResult> Delete_Bill(int patientId, int billId);
}