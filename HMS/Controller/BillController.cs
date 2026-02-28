using HMS.Controller.Interfaces;
using HMS.Data.Dto;
using HMS.Data.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace HMS.Controller;

[ApiController]
[Route("/api/[controller]")]
public class BillController(IBillRepository billRepository):ControllerBase,IBillController
{
    [HttpPost]
    public async Task<IActionResult> Insert_Bill(InsertBillDto insertBillDto)
    {
      var newBillId =  await billRepository.Insert_Bill(insertBillDto);
       return StatusCode(201, new
       {
            Message = "Successfully Added Bill",
            NewBillId = newBillId
       });
    }

    [HttpGet]
    [Route("{patientId:int}")]
    public async Task<IActionResult> Display_All_Bills(int patientId)
    {
        var bill = await billRepository.Display_All_Bills(patientId);
        return StatusCode(200, bill);
    }

    [HttpGet]
    [Route("{patientId:int}/{billId:int}")]
    public async Task<IActionResult> Display_Bill_By_BillId(int patientId, int billId)
    {
        var bill = await billRepository.Display_Bill_By_BillId(patientId, billId);
        return StatusCode(200, bill);
    }

    [HttpPut]
    [Route("{patientId:int}/{billId:int}")]
    public async Task<IActionResult> Update_Bill(int patientId, int billId, UpdateBillDto updateBillDto)
    {
        var updated = await billRepository.Update_Bill(patientId, billId, updateBillDto);
        if (!updated)
        {
            return NotFound();
        }
        return StatusCode(200, new
        {
            Message = "Successfully Update"
        });
    }

    [HttpDelete]
    [Route("{patientId:int}/{billId:int}")]
    public async Task<IActionResult> Delete_Bill(int patientId, int billId)
    {
        var deleted = await billRepository.Delete_Bill(patientId, billId);
        if (!deleted)
        {
            return NotFound();
        }
        return StatusCode(200, new
        {
            Message = "Successfully Delete"
        });
    }
}